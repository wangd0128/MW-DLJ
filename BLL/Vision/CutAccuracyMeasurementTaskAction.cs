using Maxwell.SemiFramework.Data.Vision;
using Maxwell.SemiFramework.Models.Helper;
using MwFramework.Device.Model;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MXSDC2023.Common;
using Stylet;
using MXSDC2023.Models.ProcessData;
using MwFramework.AlarmManager.Extends;
using System.Windows;

namespace MXSDC2023.BLL.Vision
{
    /// <summary>
    /// 切割精度测量
    /// </summary>
    public class CutAccuracyMeasurementTaskAction : DelegateBase
    {
        private SDCManager _sdcManager = null;
        private IEventAggregator _eventAggregator = null;
        private ProcessTempData _processTempData;
        private CutAccuracyMeasurementItem _inputData;

        /// <summary>
        /// 构造函数
        /// </summary>
        public CutAccuracyMeasurementTaskAction()
        {
            _sdcManager = SDCManager.Instance;
            _eventAggregator = IoC.Get<IEventAggregator>();
            _processTempData = IoC.Get<ProcessTempData>();
        }

        /// <summary>
        /// 开始前检查
        /// </summary>
        /// <param name="state">输入参数</param>
        /// <returns>是否通过检查</returns>
        public override bool Check(object state)
        {
            _inputData = state as CutAccuracyMeasurementItem;
            return true;
        }

        /// <summary>
        /// 开始
        /// </summary>
        /// <param name="state">输入参数</param>
        public override void Do(object state)
        {
            // 获取当前轴位置（切割道位置）
            var axisY = _sdcManager.DeviceManager.GetAxisByName(_inputData.SelectedAxis);

            // 识别模版
            if (Pattern(out ImageIdentificationResult result))
            {
                // 记录标准偏差
                if (_inputData.IsStandardDiffRecord)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        _inputData.TheoryCutLineTargetDistance = result.RulerCenter.Y - axisY.State.ActualPos;
                        _inputData.IsStandardDiffRecord = false;
                    });
                }
                else // 记录实际偏差及差值
                {
                    var index = _inputData.ResultList.Count();
                    var actualDiff = result.RulerCenter.Y - axisY.State.ActualPos;
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        // 计算差值（测量差-标准差）
                        _inputData.ResultList.Add(new CutAccuracyMeasureResultItem(index, actualDiff, actualDiff - _inputData.TheoryCutLineTargetDistance));
                    });
                }
            }
        }

        /// <summary>
        /// 识别模版
        /// </summary>
        /// <param name="result">结果</param>
        /// <returns>是否识别成功</returns>
        private bool Pattern(out ImageIdentificationResult result)
        {
            CameraData image = null;
            result = null;

            try
            {
                image = _sdcManager.DeviceManager.Camera_Hight.Camera.SnapImage();

                if (image == null)
                {
                    //相机自动重连
                    if (!CamReConnect())
                    {
                        LogService.LogShowString(_sdcManager.DeviceManager.Camera_Hight.Name + " 重连异常");
                        return false;
                    }

                    image = _sdcManager.DeviceManager.Camera_Hight.Camera.SnapImage();
                }

                System.Windows.Point currentPos = new System.Windows.Point(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X).GetPositionImmediate(), _sdcManager.DeviceManager.GetAxisByName(_inputData.SelectedAxis).GetPositionImmediate());
                IRecipeService recipeService = IoC.Get<IRecipeService>();

                var _highAngleCHInfoItem = _sdcManager.ParamterManager.Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == _processTempData.UIShowChannel);
                string modelPath = recipeService.CurApplyRecipePath + _highAngleCHInfoItem.ModelFileName;

                //调用算法接口识别图像
                if (!Algorithm.Instance.PatternModel(image, _sdcManager.DeviceManager.Camera_Hight.Id, modelPath, currentPos, out result))
                {
                    LogService.LogShowString("高倍角度模板识别异常");
                    return false;
                }

                _eventAggregator?.Publish(new RefreshAccuracyPatternResultEventArgs(result));

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
            finally
            {
                image?.Dispose();
            }
        }

        /// <summary>
        /// 相机重连
        /// </summary>
        private bool CamReConnect()
        {
            try
            {
                DriverLibResult res = DriverLibResult.DriverLibNoError;
                var highCamera = _sdcManager.DeviceManager.Camera_Hight.Camera.Camera;
                if (highCamera.IsOpen)
                {
                    res = highCamera.Close();

                    if (res != DriverLibResult.DriverLibNoError)
                    {
                        LogService.LogShowString(highCamera.CameraInfo.CameraName + " Close 异常，ErrorCode:" + res.ToString());
                        return false;
                    }

                    Thread.Sleep(200);
                }
                res = highCamera.ReOpen();

                if (res != DriverLibResult.DriverLibNoError)
                {
                    LogService.LogShowString(highCamera.CameraInfo.CameraName + " ReOpen 异常，ErrorCode:" + res.ToString());
                    return false;
                }
                else
                {
                    LogService.LogShowString(highCamera.CameraInfo.CameraName + " 初始化成功");
                }

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
        }
    }

    /// <summary>
    /// 切割精度测量参数
    /// </summary>
    public class CutAccuracyMeasurementItem : PropertyChangedBase
    {
        private double _theoryCutLineTargetDistance = 0;
        /// <summary>
        /// 标准差值
        /// </summary>
        public double TheoryCutLineTargetDistance
        {
            get => _theoryCutLineTargetDistance;
            set
            {
                _theoryCutLineTargetDistance = value;
                OnPropertyChanged(nameof(TheoryCutLineTargetDistance));
            }
        }

        private bool _isStandardDiffRecord = false;
        /// <summary>
        /// 标准差值是否记录
        /// </summary>
        public bool IsStandardDiffRecord
        {
            get => _isStandardDiffRecord;
            set
            {
                _isStandardDiffRecord = value;
                OnPropertyChanged(nameof(IsStandardDiffRecord));
            }
        }

        private AxisName _selectedAxis = AxisName.Axis_Y_1;
        /// <summary>
        /// 切割轴
        /// </summary>
        public AxisName SelectedAxis
        {
            get => _selectedAxis;
            set
            {
                _selectedAxis = value;
                OnPropertyChanged(nameof(SelectedAxis));
            }
        }

        private double _firstBladePos = 0;
        /// <summary>
        /// 首刀位置
        /// </summary>
        public double FirstBladePos
        {
            get => _firstBladePos;
            set
            {
                _firstBladePos = value;
                OnPropertyChanged(nameof(FirstBladePos));
            }
        }

        private ObservableCollectionExtension<CutAccuracyMeasureResultItem> _resultList = new ObservableCollectionExtension<CutAccuracyMeasureResultItem>();
        /// <summary>
        /// 结果集合
        /// </summary>
        public ObservableCollectionExtension<CutAccuracyMeasureResultItem> ResultList
        {
            get => _resultList;
            set
            {
                _resultList = value;
                OnPropertyChanged(nameof(ResultList));
            }
        }
    }

    /// <summary>
    /// 结果数据类型
    /// </summary>
    public class CutAccuracyMeasureResultItem
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 实际切割道到特征点距离
        /// </summary>
        public double ActualDiff { get; set; }

        /// <summary>
        /// 实际切割道到特征点距离和标准距离的差值
        /// </summary>
        public double Diff { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CutAccuracyMeasureResultItem()
        {
            
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="index">序号</param>
        /// <param name="actualDiff">实际切割道到特征点距离</param>
        /// <param name="diff">实际切割道到特征点距离和标准距离的差值</param>
        public CutAccuracyMeasureResultItem(int index, double actualDiff, double diff)
        {
            Index = index;
            ActualDiff = actualDiff;
            Diff = diff;
        }
    }
}
