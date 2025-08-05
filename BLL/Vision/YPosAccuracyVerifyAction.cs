using LiveCharts;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Data.Vision;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MwFramework.AlarmManager.Extends;
using MwFramework.Controls.Components;
using MwFramework.Controls.PatternTemplate.View;
using MwFramework.Device;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel;
using SDCAccuracyVerification;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using static System.Windows.Forms.AxHost;
using Point = MwAlgorithmParam.MwBaseParam.Point;

namespace MXSDC2023.BLL.Vision
{
    /// <summary>
    /// Y轴定位精度验证
    /// </summary>
    public class YPosAccuracyVerifyAction : DelegateBase
    {
        #region Fields

        private SDCManager _sdcManager = null;
        private IEventAggregator _eventAggregator = null;
        private AccuracyVerification _accuracyVerification;
        private ProcessTempData _processTempData;
        private YPosAccuracyVerifyItem _inputData;
        private List<double> _offsetList = new List<double>();

        #endregion

        #region Porpertys


        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public YPosAccuracyVerifyAction()
        {
            _sdcManager = SDCManager.Instance;
            _eventAggregator = IoC.Get<IEventAggregator>();
            _accuracyVerification = new AccuracyVerification();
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
            _inputData = state as YPosAccuracyVerifyItem;
            return true;
        }

        /// <summary>
        /// 开始
        /// </summary>
        /// <param name="state">输入参数</param>
        public override void Do(object state)
        {
            // 起始点应在切割道上
            var axisX = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
            var axisY = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);
            Point startPoint = new Point(axisX.State.ActualPos, axisY.State.ActualPos);
            // 根据当前位置生成切割道（视野中心移动到切割道上）
            double step = 0;
            if (_processTempData.UIShowChannel == EChannelType.CH1)
            {
                step = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index;
            }
            else
            {
                step = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index;
            }

            // 通过die间距得到后续特征点
            List<double> yPoints = new List<double>();
            // 页面设置推导点数量
            var rotateCenter = Algorithm.Instance.GetPlateRotateCenterRealPos();
            var radius = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.ODiameter / 2;
            double startY = rotateCenter.Y - radius;
            double endY = rotateCenter.Y + radius;
            var y = startPoint.Y;
            while (y > startY)
            {
                y -= step;
                yPoints.Add(y);
            }
            y = startPoint.Y;
            while (y < endY)
            {
                y += step;
                yPoints.Add(y);
            }

            yPoints = yPoints.OrderBy(s => s).ToList();

            _offsetList.Clear();
            Application.Current.Dispatcher.Invoke(() =>
            {
                _inputData.OffsetList.Clear();
            });

            double firstOffset = 0;
            int index = 0;

            // 获得真实Y轴坐标
            _accuracyVerification.Load("D:\\AccuracyVerification");

            foreach (var point in yPoints)
            {
                // 移动
                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, point, false);
                axisY.WaitPosition(60 * 1000);
                if (Pattern(out ImageIdentificationResult result))
                {
                    // 计算当前特征点到切割道中心的间距YOffset
                    var targetPos = result.RulerCenter;
                    var offset = point - targetPos.Y;

                    if (index == 0)
                    {
                        firstOffset = offset;
                        index++;
                        continue;
                    }
                    // 减去标准偏差（配方），暂定为第0个
                    var temp = offset - firstOffset;
                    _offsetList.Add(temp);

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        _inputData.OffsetList.Add(temp);
                    });

                    Thread.Sleep(500);
                }
            }

            // 根据YOffsetList进行计算
            _accuracyVerification.CalAxisPrecision(_offsetList, out double mean, out double sigmaSquare, out double sigma3);
            _inputData.Mean = mean;
            _inputData.SigmaSquare = sigmaSquare;
            _inputData.Sigma3 = sigma3;

            // 保存点集
            FileHelper.WriteDataCSV("D:\\AccuracyVerification", "YPosAccuracyVerify.csv", this.GetWriteData());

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
                foreach (var offset in _offsetList)
                {
                    keysStr += $",{offset}\n";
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
                CheckCancel();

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
    /// Y轴定位精度验证参数
    /// </summary>
    public class YPosAccuracyVerifyItem : PropertyChangedBase, IParameterItem
    {
        private ObservableCollectionExtension<double> _offsetList = new ObservableCollectionExtension<double>();

        /// <summary>
        /// 偏差集合
        /// </summary>
        public ObservableCollectionExtension<double> OffsetList
        {
            get => _offsetList;
            set
            {
                _offsetList = value;
                OnPropertyChanged(nameof(OffsetList));
            }
        }

        private double _mean;

        /// <summary>
        /// 均值
        /// </summary>
        public double Mean
        {
            get => _mean;
            set
            {
                _mean = value;
                OnPropertyChanged(nameof(Mean));
            }
        }

        private double _sigmaSquare;

        /// <summary>
        /// 方差
        /// </summary>
        public double SigmaSquare
        {
            get => _sigmaSquare;
            set
            {
                _sigmaSquare = value;
                OnPropertyChanged(nameof(SigmaSquare));
            }
        }

        private double _sigma3;

        /// <summary>
        /// 3sigma
        /// </summary>
        public double Sigma3
        {
            get => _sigma3;
            set
            {
                _sigma3 = value;
                OnPropertyChanged(nameof(Sigma3));
            }
        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as YPosAccuracyVerifyItem;
        }
    }
}
