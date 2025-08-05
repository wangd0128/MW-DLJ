using Maxwell.SemiFramework.Data.Vision;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MwFramework.AlarmManager.Extends;
using MwFramework.Device;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel;
using SDCAccuracyVerification;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Point = MwAlgorithmParam.MwBaseParam.Point;

namespace MXSDC2023.BLL.Vision
{
    /// <summary>
    /// Y轴重复性精度验证
    /// </summary>
    public class YRepeatabilityAccuracyVerifyAction : DelegateBase
    {
        #region Fields

        private SDCManager _sdcManager = null;
        private IEventAggregator _eventAggregator = null;
        private ProcessTempData _processTempData;
        private YRepeatabilityAccuracyVerifyItem _inputData;

        #endregion

        #region Porpertys


        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public YRepeatabilityAccuracyVerifyAction()
        {
            _sdcManager = SDCManager.Instance;
            _eventAggregator = IoC.Get<IEventAggregator>();
            _processTempData = IoC.Get<ProcessTempData>();
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 开始前检查
        /// </summary>
        /// <param name="state">输入参数</param>
        /// <returns>是否通过检查</returns>
        public override bool Check(object state)
        {
            _inputData = state as YRepeatabilityAccuracyVerifyItem;

            return true;
        }

        /// <summary>
        /// 开始
        /// </summary>
        /// <param name="state">输入参数</param>
        public override void Do(object state)
        {
            // 晶圆中心
            var centerPos = Algorithm.Instance.GetPlateRotateCenterRealPos();

            var axisX = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
            var axisY = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

            List<double> diffList = new List<double>();
            Point startPos = new Point(axisX.State.ActualPos, axisY.State.ActualPos);
            double firstPos = 0;

            Application.Current.Dispatcher.Invoke(() =>
            {
                _inputData.DiffList.Clear();
            });

            for (int i = 0; i < _inputData.SetTimes; i++)
            {
                // Y轴返回原点
                var originPos = _sdcManager.DeviceManager.AxisMotion.GetAxisHomePos(AxisName.Axis_Y_1);
                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, originPos, false);
                axisY.WaitPosition(60 * 1000);
                // 移动到Y0
                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, startPos.Y, false);
                axisY.WaitPosition(60 * 1000);
                // 记录特征点到切割道距离
                if (Pattern(out ImageIdentificationResult result))
                {
                    // 计算当前特征点到切割道中心的间距YOffset
                    if (i == 0)
                    {
                        firstPos = result.RulerCenter.Y;
                        continue;
                    }
                    var diff = result.RulerCenter.Y - firstPos;

                    diffList.Add(diff);

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        _inputData.DiffList.Add(diff);
                    });

                    Thread.Sleep(500);
                }
            }

            // 计算所有距离统计均方差(um)
            _inputData.DiffResult = diffList.Sum(x => Math.Pow(x - diffList.Average(), 2)) / diffList.Count();

            // 保存点集
            FileHelper.WriteDataCSV("D:\\AccuracyVerification", "YRepeatabilityAccuracyVerify.csv", this.GetWriteData());

            LogService.LogShowString("验证完成！");
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 获取保存数据
        /// </summary>
        /// <returns>数据字符串</returns>
        private List<string> GetWriteData()
        {
            List<string> res = new List<string>();
            try
            {
                List<string> temp = new List<string>();
                string data = string.Empty;

                var keysStr = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                foreach (var diff in _inputData.DiffList)
                {
                    keysStr += $",{diff}\n";
                }
                res.Add(keysStr);

                return res;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return null;
            }
        }

        /// <summary>
        /// 模版匹配
        /// </summary>
        /// <param name="result">结果</param>
        /// <returns>是否匹配成功</returns>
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

                System.Windows.Point currentPos = new System.Windows.Point(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X).GetPositionImmediate(), _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1).GetPositionImmediate());
                IRecipeService recipeService = IoC.Get<IRecipeService>();

                var _highAngleCHInfoItem = _sdcManager.ParamterManager.Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == _processTempData.UIShowChannel);
                string modelPath = recipeService.CurApplyRecipePath + _highAngleCHInfoItem.ModelFileName;

                //调用算法接口识别图像
                if (!Algorithm.Instance.PatternModel(image, _sdcManager.DeviceManager.Camera_Hight.Id, modelPath, currentPos, out result))
                {
                    LogService.LogShowString("高倍角度模板识别异常");
                    return false;
                }

                //将图片刷新至界面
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

        #endregion

        #region Destruct Function

        #endregion
    }

    /// <summary>
    /// Y轴重复性精度验证参数
    /// </summary>
    public class YRepeatabilityAccuracyVerifyItem : PropertyChangedBase, IParameterItem
    {
        private ObservableCollectionExtension<double> _diffList = new ObservableCollectionExtension<double>();

        /// <summary>
        /// 差值集合
        /// </summary>
        public ObservableCollectionExtension<double> DiffList
        {
            get => _diffList;
            set
            {
                _diffList = value;
                OnPropertyChanged(nameof(DiffList));
            }
        }

        private int _setTime = 20;

        /// <summary>
        /// 设置重复次数
        /// </summary>
        public int SetTimes
        {
            get => _setTime;
            set
            {
                _setTime = value;
                OnPropertyChanged(nameof(SetTimes));
            }
        }

        private double _diffResult;

        /// <summary>
        /// 均方差
        /// </summary>
        public double DiffResult
        {
            get => _diffResult;
            set
            {
                _diffResult = value;
                OnPropertyChanged(nameof(DiffResult));
            }
        }

        public YRepeatabilityAccuracyVerifyItem()
        {
            
        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as YRepeatabilityAccuracyVerifyItem;
        }
    }
}
