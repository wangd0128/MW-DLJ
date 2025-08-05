using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Data.Vision;
using Maxwell.SemiFramework.Models.CommonAction;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.ControlCanvas.DrawingControl;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Vision;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.ProcessData;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;


namespace MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel
{
    public class AccuracyVerifyViewModel : Screen, IPage, IInjectionAware, IHandle<RefreshAccuracyPatternResultEventArgs>
    {
        #region Fields

        private SDCManager _sdcManager = null;
        private SDCParameter _paramManager;
        private ProcessTempData _processTempData;
        private IEventAggregator _eventAggregator;
        private DelegateBase _xStraightnessVerifyTask;
        private DelegateBase _yPosAccuracyCompensateCalibTask;
        private DelegateBase _yPosAccuracyVerifyTask;
        private DelegateBase _yRepeatabilityAccuracyVerifyTask;
        private DelegateBase _cutYCameraYRelationshipCalibTask;
        private DelegateBase _cutAccuracyMeasurementTask;
        private ThetaAdjustAction _thetaAdjustAction;
        private AutoThetaAdjustAction _autoThetaAdjustAction;
        private string _contentKey = "XStraightnessVerify";
        /// <summary>
        /// 角度调整中
        /// </summary>
        private bool _isRunning = false;
        /// <summary>
        /// 低倍相机
        /// </summary>
        private HardwareDevice _lowAngleCCD;
        /// <summary>
        /// 高倍相机
        /// </summary>
        private HardwareDevice _highAngleCCD;
        private XStraightnessVerifyItem _xStraightnessVerifyItem = new XStraightnessVerifyItem();
        private YPosAccuracyVerifyItem _yPosAccuracyVerifyItem = new YPosAccuracyVerifyItem();
        private YRepeatabilityAccuracyVerifyItem _yRepeatabilityAccuracyVerifyItem = new YRepeatabilityAccuracyVerifyItem();
        private YPosAccuracyCompensateCalibItem _yPosAccuracyCompensateCalibItem = new YPosAccuracyCompensateCalibItem();
        private CutYCameraYRelationshipCalibItem _cutYCameraYRelationshipCalibItem = new CutYCameraYRelationshipCalibItem();
        private CutAccuracyMeasurementItem _cutAccuracyMeasurementItem = new CutAccuracyMeasurementItem();
        private double _cameraTempData = 0;
        private bool _isLoadLastBladeData = false;

        #endregion

        #region Porpertys

        public string Name { get; set; } = "AccuracyVerify";

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        /// <summary>
        /// 页面显示资源键
        /// </summary>
        public string ContentKey
        {
            get => _contentKey;
            set
            {
                _contentKey = value;
                OnPropertyChanged(nameof(ContentKey));
            }
        }

        /// <summary>
        /// X轴直线度验证参数
        /// </summary>
        public XStraightnessVerifyItem XStraightnessVerifyItem
        {
            get => _xStraightnessVerifyItem;
            set
            {
                _xStraightnessVerifyItem = value;
                OnPropertyChanged(nameof(XStraightnessVerifyItem));
            }
        }

        /// <summary>
        /// Y轴定位精度补偿标定参数
        /// </summary>
        public YPosAccuracyCompensateCalibItem YPosAccuracyCompensateCalibItem
        {
            get => _yPosAccuracyCompensateCalibItem;
            set
            {
                _yPosAccuracyCompensateCalibItem = value;
                OnPropertyChanged(nameof(YPosAccuracyCompensateCalibItem));
            }
        }

        /// <summary>
        /// Y轴定位精度验证参数
        /// </summary>
        public YPosAccuracyVerifyItem YPosAccuracyVerifyItem
        {
            get => _yPosAccuracyVerifyItem;
            set
            {
                _yPosAccuracyVerifyItem = value;
                OnPropertyChanged(nameof(YPosAccuracyVerifyItem));
            }
        }

        /// <summary>
        /// Y轴重复性精度验证参数
        /// </summary>
        public YRepeatabilityAccuracyVerifyItem YRepeatabilityAccuracyVerifyItem
        {
            get => _yRepeatabilityAccuracyVerifyItem;
            set
            {
                _yRepeatabilityAccuracyVerifyItem = value;
                OnPropertyChanged(nameof(YRepeatabilityAccuracyVerifyItem));
            }
        }

        /// <summary>
        /// 切割刀轮Y轴与相机Y轴关系标定参数
        /// </summary>
        public CutYCameraYRelationshipCalibItem CutYCameraYRelationshipCalibItem
        {
            get => _cutYCameraYRelationshipCalibItem;
            set
            {
                _cutYCameraYRelationshipCalibItem = value;
                OnPropertyChanged(nameof(CutYCameraYRelationshipCalibItem));
            }
        }

        /// <summary>
        /// 切割精度测量参数
        /// </summary>
        public CutAccuracyMeasurementItem CutAccuracyMeasurementItem
        {
            get => _cutAccuracyMeasurementItem;
            set
            {
                _cutAccuracyMeasurementItem = value;
                OnPropertyChanged(nameof(CutAccuracyMeasurementItem));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="parameterFile">参数</param>
        public AccuracyVerifyViewModel(IParameterManager parameterFile)
        {
            _sdcManager = SDCManager.Instance;
            _paramManager = _sdcManager.ParamterManager.Parameter;
            _processTempData = IoC.Get<ProcessTempData>();
            _eventAggregator = IoC.Get<IEventAggregator>();

            // 具体动作
            _xStraightnessVerifyTask = (DelegateBase)TaskManager.Instance.GetIntance(typeof(XStraightnessVerifyAction));
            _yPosAccuracyCompensateCalibTask = (DelegateBase)TaskManager.Instance.GetIntance(typeof(YPosAccuracyCompensateCalibAction));
            _yPosAccuracyVerifyTask = (DelegateBase)TaskManager.Instance.GetIntance(typeof(YPosAccuracyVerifyAction));
            _yRepeatabilityAccuracyVerifyTask = (DelegateBase)TaskManager.Instance.GetIntance(typeof(YRepeatabilityAccuracyVerifyAction));
            _cutYCameraYRelationshipCalibTask = (DelegateBase)TaskManager.Instance.GetIntance(typeof(CutYCameraYRelationshipCalibAction));
            _cutAccuracyMeasurementTask = (DelegateBase)TaskManager.Instance.GetIntance(typeof(CutAccuracyMeasurementTaskAction));

            // 倍率切换
            _thetaAdjustAction = new ThetaAdjustAction(parameterFile, false);
            _thetaAdjustAction.RefreshRunningStatus -= ThetaAdjust_RefreshRunningStatus;
            _thetaAdjustAction.RefreshRunningStatus += ThetaAdjust_RefreshRunningStatus;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            ContentKey = "XStraightnessVerify";

            //初始化操作低倍
            _thetaAdjustAction.ResetData();
            _thetaAdjustAction.InitialData(CameraVision.Device);
            _autoThetaAdjustAction = TaskManager.Instance.GetIntance(typeof(AutoThetaAdjustAction)) as AutoThetaAdjustAction;
            _lowAngleCCD = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
            _highAngleCCD = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);

            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);
        }

        /// <summary>
        /// 注入触发事件
        /// </summary>
        public void ParametersInjected()
        {
            if (CameraVision.Device is null)
            {
                //初始化操作低倍
                var hardwareDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
                CameraVision.Device = hardwareDevice;
            }
        }

        /// <summary>
        /// 倍率切换
        /// </summary>
        public void ChangeCamera()
        {
            if (_isRunning)
            {
                return;
            }

            //相机切换线程
            TaskHelper.TaskRunWithoutToken("CameraChange", () =>
            {
                _isRunning = true;

                HardwareDevice sourceDevice = _lowAngleCCD;
                HardwareDevice targetDevice = _highAngleCCD;

                if (CameraVision.Device == _lowAngleCCD)
                {
                    sourceDevice = _lowAngleCCD;
                    targetDevice = _highAngleCCD;
                }
                else
                {
                    sourceDevice = _highAngleCCD;
                    targetDevice = _lowAngleCCD;
                }

                try
                {
                    CameraVision.Device = targetDevice;

                    SemiFrameManager.Instance.SafeMotorMotion.SyncSafeChangeCamera(sourceDevice.Camera.Id, targetDevice.Camera.Id);

                    _thetaAdjustAction.InitialData(CameraVision.Device);
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);

                    CameraVision.Device = sourceDevice;
                }
                finally
                {
                    _isRunning = false;
                }
            });
        }

        /// <summary>
        /// 基准线缩小开始
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void ReduceBaseLineStart(object sender, MouseButtonEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.DecreaseBaseLine();
        }

        /// <summary>
        /// 基准放大开始
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void IncreaseBaseLineStart(object sender, MouseButtonEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.IncreaseBaseLineWidth();
        }

        /// <summary>
        /// 基准线调整停止
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void StopAdBaseLineMouseUp(object sender, MouseButtonEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.TerminateChangeBaseLine();
        }

        /// <summary>
        /// 基准线调整停止
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void StopAdBaseLineMouseLeave(object sender, MouseEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.TerminateChangeBaseLine();
        }

        /// <summary>
        /// 手动拉直（TODO:先粗相机后精相机
        /// </summary>
        public void ThetaAdjust()
        {
            _thetaAdjustAction.ThetaAdjust();
        }

        public void AutoThetaAdjust()
        {
            TaskManager.Instance.AsyncStart(_autoThetaAdjustAction, null);
        }

        /// <summary>
        /// 页面模板识别框刷新
        /// </summary>
        /// <param name="message">参数</param>
        public void Handle(RefreshAccuracyPatternResultEventArgs message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                CameraVision.Shapes.Clear();
                if (message.ImageResult != null)
                {
                    if (message.ImageResult.Rectangle != null)
                    {
                        // 画模版识别框
                        CameraVision.Shapes.Add(new RectShapeDrawing()
                        {
                            X = message.ImageResult.Rectangle.StartPoint.X,
                            Y = message.ImageResult.Rectangle.StartPoint.Y,
                            X1 = message.ImageResult.Rectangle.EndPoint.X,
                            Y1 = message.ImageResult.Rectangle.EndPoint.Y,
                        });
                        // 画中心点
                        var centerPoint = new Point()
                        {
                            X = message.ImageResult.Rectangle.StartPoint.X + (message.ImageResult.Rectangle.EndPoint.X - message.ImageResult.Rectangle.StartPoint.X) / 2,
                            Y = message.ImageResult.Rectangle.StartPoint.Y + (message.ImageResult.Rectangle.EndPoint.Y - message.ImageResult.Rectangle.StartPoint.Y) / 2,
                        };
                        CameraVision.Shapes.Add(new LineShapeDrawing()
                        {
                            X = centerPoint.X - 10,
                            Y = centerPoint.Y,
                            X1 = centerPoint.X + 10,
                            Y1 = centerPoint.Y,
                        });
                        CameraVision.Shapes.Add(new LineShapeDrawing()
                        {
                            X = centerPoint.X,
                            Y = centerPoint.Y - 10,
                            X1 = centerPoint.X,
                            Y1 = centerPoint.Y + 10,
                        });
                    }
                }
            });
        }

        #region X轴直线度验证

        /// <summary>
        /// X轴直线度验证
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void XStraightnessVerify(object sender, RoutedEventArgs e)
        {
            ContentKey = "XStraightnessVerify";
        }

        /// <summary>
        /// 开始
        /// </summary>
        public void XStraightnessVerifyStart()
        {
            TaskManager.Instance.AsyncStart(_xStraightnessVerifyTask, XStraightnessVerifyItem);
        }

        /// <summary>
        /// 结束
        /// </summary>
        public void XStraightnessVerifyEnd()
        {
            try
            {
                _xStraightnessVerifyTask.Cancel();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #endregion

        #region Y轴定位精度补偿标定

        /// <summary>
        /// Y轴定位精度补偿标定
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void YPosAccuracyCompensateCalib(object sender, RoutedEventArgs e)
        {
            ContentKey = "YPosAccuracyCompensateCalib";
        }

        /// <summary>
        /// 开始
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void YPosAccuracyCompensateCalibStart(object sender, RoutedEventArgs e)
        {
            TaskManager.Instance.AsyncStart(_yPosAccuracyCompensateCalibTask, YPosAccuracyCompensateCalibItem);
        }

        /// <summary>
        /// 结束
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void YPosAccuracyCompensateCalibEnd(object sender, RoutedEventArgs e)
        {
            try
            {
                _yPosAccuracyCompensateCalibTask.Cancel();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #endregion

        #region Y轴定位精度验证

        /// <summary>
        /// Y轴定位精度验证
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void YPosAccuracyVerify(object sender, RoutedEventArgs e)
        {
            ContentKey = "YPosAccuracyVerify";
        }

        /// <summary>
        /// 开始
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void YPosAccuracyVerifyStart(object sender, RoutedEventArgs e)
        {
            TaskManager.Instance.AsyncStart(_yPosAccuracyVerifyTask, YPosAccuracyVerifyItem);
        }

        /// <summary>
        /// 结束
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void YPosAccuracyVerifyEnd(object sender, RoutedEventArgs e)
        {
            try
            {
                _yPosAccuracyVerifyTask.Cancel();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #endregion

        #region Y轴重复性精度验证

        /// <summary>
        /// Y轴重复性精度验证
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void YRepeatabilityAccuracyVerify(object sender, RoutedEventArgs e)
        {
            ContentKey = "YRepeatabilityAccuracyVerify";
        }

        /// <summary>
        /// 开始
        /// </summary>
        public void YRepeatabilityAccuracyVerifyStart()
        {
            TaskManager.Instance.AsyncStart(_yRepeatabilityAccuracyVerifyTask, YRepeatabilityAccuracyVerifyItem);
        }

        /// <summary>
        /// 结束
        /// </summary>
        public void YRepeatabilityAccuracyVerifyEnd()
        {
            try
            {
                _yRepeatabilityAccuracyVerifyTask.Cancel();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #endregion

        #region 切割刀轮Y轴与相机Y轴关系标定

        /// <summary>
        /// 切割刀轮Y轴与相机Y轴关系标定
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void CutYCameraYRelationshipCalib(object sender, RoutedEventArgs e)
        {
            try
            {
                ContentKey = "CutYCameraYRelationshipCalib";

                // 加载上次本地保存的结果
                var fileData = FileHelper.ReadXML<CutYCameraYRelationshipCalibItem>("D:\\AccuracyVerification\\BladeCameraCalibResult.xml");
                if (fileData != null)
                {
                    CutYCameraYRelationshipCalibItem.DataList = fileData.DataList;
                }
                else
                {
                    CutYCameraYRelationshipCalibItem.DataList.Clear();
                }
                
                _isLoadLastBladeData = true;

                _cameraTempData = 0;

                if (_sdcManager.CutHelper.CutCmdData.Count > 0)
                {
                    var data = _sdcManager.CutHelper.CutCmdData[0];
                    if (_sdcManager.ProcessData.CutMethod == CutMethod.Z1)
                    {
                        CutYCameraYRelationshipCalibItem.FirstBladePos = data.Z1Info.Y;
                        CutYCameraYRelationshipCalibItem.SelectedAxis = AxisName.Axis_Y_1;
                    }
                    else if (_sdcManager.ProcessData.CutMethod == CutMethod.Z2)
                    {
                        CutYCameraYRelationshipCalibItem.FirstBladePos = data.Z2Info.Y;
                        CutYCameraYRelationshipCalibItem.SelectedAxis = AxisName.Axis_Y_2;
                    }
                }
                else // _sdcManager.CutHelper.CutCmdData没有值时，拿到文件上次存储的刀的位置
                {
                    var result = FileHelper.ReadDataCSV("D:\\AccuracyVerification", "BladeCameraCalibBlade.csv");
                    if (double.TryParse(result[result.Count - 1].Split(',')[2], out double data))
                    {
                        CutYCameraYRelationshipCalibItem.FirstBladePos = data;
                    }
                    if (Enum.TryParse(result[result.Count - 1].Split(',')[1], out AxisName axis))
                    {
                        CutYCameraYRelationshipCalibItem.SelectedAxis = axis;
                    }
                }

                double moveX = Algorithm.Instance.GetPlateRotateCenterRealPos().X;
                double moveY = 0;
                // 根据刀的位置计算相机位置
                if (CutYCameraYRelationshipCalibItem.SelectedAxis == AxisName.Axis_Y_1)
                {
                    moveY = CutYCameraYRelationshipCalibItem.FirstBladePos - _paramManager.OffsetParameter.BladeToCameraOffsetY1;
                }
                else
                {
                    moveY = _paramManager.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - CutYCameraYRelationshipCalibItem.FirstBladePos + _paramManager.OffsetParameter.BladeToCameraOffsetY2;
                }

                // 移动到第一条切痕中心
                var axisX = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
                var axisY = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, moveX, false);
                axisX.WaitPosition(60 * 1000);

                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, moveY, false);
                axisY.WaitPosition(60 * 1000);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 获取当前轴位置
        /// </summary>
        public void CutYCameraYRelationshipCalibGetCurrentPos()
        {
            try
            {
                if (_isLoadLastBladeData)
                {
                    CutYCameraYRelationshipCalibItem.DataList.Clear();
                    _isLoadLastBladeData = false;
                }

                var axisY = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);
                var axisYPos = axisY.State.ActualPos;
                var count = CutYCameraYRelationshipCalibItem.DataList.Count();

                // 获取步进
                double index = 0;
                if (_processTempData.UIShowChannel == EChannelType.CH1)
                {
                    index = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index;
                }
                else
                {
                    index = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index;
                }

                if (_cameraTempData == 0)
                {
                    _cameraTempData = axisYPos;
                }
                else
                {
                    double diff = 0;
                    double cameraPos = 0;
                    double sensorPos = 0;
                    if (CutYCameraYRelationshipCalibItem.SelectedAxis == AxisName.Axis_Y_1)
                    {
                        _cameraTempData += index;
                        diff = _cameraTempData - axisYPos;
                        cameraPos = _cameraTempData + _paramManager.OffsetParameter.BladeToCameraOffsetY1;
                        sensorPos = axisYPos + _paramManager.OffsetParameter.BladeToCameraOffsetY1;
                    }
                    else
                    {
                        _cameraTempData -= index;
                        diff = axisYPos - _cameraTempData;
                        cameraPos = _paramManager.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - _cameraTempData + _paramManager.OffsetParameter.BladeToCameraOffsetY2;
                        sensorPos = _paramManager.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - axisYPos + _paramManager.OffsetParameter.BladeToCameraOffsetY2;
                    }

                    CutYCameraYRelationshipCalibItem.DataList.Add(new BladeCameraCalibItem(count, cameraPos, sensorPos, diff));
                }

                double movePos = 0;
                if (CutYCameraYRelationshipCalibItem.SelectedAxis == AxisName.Axis_Y_1)
                {
                    movePos = _cameraTempData + index;
                }
                else
                {
                    movePos = _cameraTempData - index;
                }

                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, movePos, false);
                axisY.WaitPosition(60 * 1000);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        public void CutYCameraYRelationshipCalibSaveBladeData()
        {
            try
            {
                FileHelper.WriteDataCSV("D:\\AccuracyVerification", "BladeCameraCalibBlade.csv", this.GetWriteBladeData());
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 存储数据
        /// </summary>
        public void CutYCameraYRelationshipCalibSaveData()
        {
            TaskManager.Instance.AsyncStart(_cutYCameraYRelationshipCalibTask, CutYCameraYRelationshipCalibItem);
        }

        #endregion

        #region 切割精度测量

        public void CutAccuracyMeasurement(object sender, RoutedEventArgs e)
        {
            try
            {
                ContentKey = "CutAccuracyMeasurement";

                CutAccuracyMeasurementItem.ResultList.Clear();
                CutAccuracyMeasurementItem.IsStandardDiffRecord = false;

                var result = FileHelper.ReadDataCSV("D:\\AccuracyVerification", "CutAccuracyMeasurement.csv");
                if (_sdcManager.CutHelper.CutCmdData.Count > 0)
                {
                    var data = _sdcManager.CutHelper.CutCmdData[0];
                    if (_sdcManager.ProcessData.CutMethod == CutMethod.Z1)
                    {
                        CutAccuracyMeasurementItem.FirstBladePos = data.Z1Info.Y;
                        CutAccuracyMeasurementItem.SelectedAxis = AxisName.Axis_Y_1;
                    }
                    else if (_sdcManager.ProcessData.CutMethod == CutMethod.Z2)
                    {
                        CutAccuracyMeasurementItem.FirstBladePos = data.Z2Info.Y;
                        CutAccuracyMeasurementItem.SelectedAxis = AxisName.Axis_Y_2;
                    }
                }
                else // _sdcManager.CutHelper.CutCmdData没有值时，拿到文件上次存储的刀的位置
                {
                    // 首刀点
                    if (double.TryParse(result[result.Count - 1].Split(',')[3], out double pos))
                    {
                        CutAccuracyMeasurementItem.FirstBladePos = pos;
                    }
                    // 轴
                    if (Enum.TryParse(result[result.Count - 1].Split(',')[1], out AxisName axis))
                    {
                        CutAccuracyMeasurementItem.SelectedAxis = axis;
                    }
                }

                // 标准差值
                if (double.TryParse(result[result.Count - 1].Split(',')[2], out double diff))
                {
                    CutAccuracyMeasurementItem.TheoryCutLineTargetDistance = diff;
                }

                double moveX = Algorithm.Instance.GetPlateRotateCenterRealPos().X;
                double moveY = 0;
                if (CutAccuracyMeasurementItem.SelectedAxis == AxisName.Axis_Y_1)
                {
                    moveY = CutAccuracyMeasurementItem.FirstBladePos - _paramManager.OffsetParameter.BladeToCameraOffsetY1;
                }
                else
                {
                    moveY = _paramManager.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - CutAccuracyMeasurementItem.FirstBladePos + _paramManager.OffsetParameter.BladeToCameraOffsetY2;
                }

                // 移动到第一条切痕中心
                var axisX = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
                var axisY = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, moveX, false);
                axisX.WaitPosition(60 * 1000);

                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, moveY, false);
                axisY.WaitPosition(60 * 1000);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        public void SetStandardDiff()
        {
            CutAccuracyMeasurementItem.IsStandardDiffRecord = true;
            TaskManager.Instance.AsyncStart(_cutAccuracyMeasurementTask, CutAccuracyMeasurementItem);
        }

        private bool _isTaskRunning = false;

        public async void CutAccuracyMeasurementGetCurrentPos()
        {
            try
            {
                if (_isTaskRunning)
                {
                    LogService.LogShowString("正在运行中，请稍后...");
                    return;
                }

                _isTaskRunning = true;

                // 识别模版记录差值
                await TaskManager.Instance.AsyncStart(_cutAccuracyMeasurementTask, CutAccuracyMeasurementItem);

                // 移动到下条切割道
                var axisY = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);
                var axisYPos = axisY.State.ActualPos;

                // 获取步进
                double index = 0;
                if (_processTempData.UIShowChannel == EChannelType.CH1)
                {
                    index = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index;
                }
                else
                {
                    index = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index;
                }

                double movePos = 0;
                if (CutAccuracyMeasurementItem.SelectedAxis == AxisName.Axis_Y_1)
                {
                    movePos = axisYPos + index;
                }
                else
                {
                    movePos = axisYPos - index;
                }

                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, movePos, false);
                axisY.WaitPosition(60 * 1000);

                _isTaskRunning = false;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        public void CutAccuracyMeasurementSaveData()
        {
            try
            {
                FileHelper.WriteDataCSV("D:\\AccuracyVerification", "CutAccuracyMeasurement.csv", this.GetWriteMeasureData());
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #endregion

        #region 页面跳转

        /// <summary>
        /// 返回上一页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Goback(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.MFRMaintHome);
        }

        #endregion

        #endregion

        #region Private Function

        /// <summary>
        /// 角度调整状态变化
        /// </summary>
        /// <param name="value">运行中/结束运行</param>
        private void ThetaAdjust_RefreshRunningStatus(bool value)
        {
            _isRunning = value;
        }

        /// <summary>
        /// 获取保存的刀片数据
        /// </summary>
        /// <returns>数据字符串</returns>
        private List<string> GetWriteBladeData()
        {
            List<string> res = new List<string>();
            try
            {
                var keysStr = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                keysStr += $",{CutYCameraYRelationshipCalibItem.SelectedAxis.ToString()}";
                keysStr += $",{CutYCameraYRelationshipCalibItem.FirstBladePos}\n";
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
        /// 获取保存的切割精度测量数据
        /// </summary>
        /// <returns>数据字符串</returns>
        private List<string> GetWriteMeasureData()
        {
            List<string> res = new List<string>();
            try
            {
                var keysStr = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                keysStr += $",{CutAccuracyMeasurementItem.SelectedAxis.ToString()}" + 
                    $",{CutAccuracyMeasurementItem.TheoryCutLineTargetDistance}" + 
                    $",{CutAccuracyMeasurementItem.FirstBladePos}";
                for (int i = 0; i < CutAccuracyMeasurementItem.ResultList.Count; i++)
                {
                    var actualDiff = CutAccuracyMeasurementItem.ResultList[i].ActualDiff;
                    var diff = CutAccuracyMeasurementItem.ResultList[i].Diff;
                    if (i == 0)
                    {
                        keysStr += $",{actualDiff},{diff}\n";
                    }
                    else
                    {
                        keysStr += $",,,,{actualDiff},{diff}\n";
                    }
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

        #endregion

        #region Destruct Function

        /// <summary>
        /// 析构函数
        /// </summary>
        ~AccuracyVerifyViewModel()
        {
            _eventAggregator.Unsubscribe(this);
        }

        #endregion
    }

    /// <summary>
    /// 刷新匹配模版框事件
    /// </summary>
    public class RefreshAccuracyPatternResultEventArgs : HandleEventArgs
    {
        public ImageIdentificationResult ImageResult { get; set; }

        public RefreshAccuracyPatternResultEventArgs(ImageIdentificationResult imageResult)
        {
            ImageResult = imageResult;
        }
    }
}
