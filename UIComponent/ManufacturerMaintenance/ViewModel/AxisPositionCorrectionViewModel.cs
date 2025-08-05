using Maxwell.SemiFramework.Data;
using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.Data.DirectView;
using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.CommonAction;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MaxWellGeneralLog.Extension;
using MwFramework.Device;
using MwFramework.Device.Model;
using MwFramework.Device.Motion;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.BLL.Vision;
using MXSDC2023.Common;
using MXSDC2023.Device;
using MXSDC2023.Device.BBD;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.Vision;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using System.Xml;

namespace MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel
{
    /// <summary>
    /// 轴位置修正VM
    /// </summary>
    public class AxisPositionCorrectionViewModel:Screen, IPage, IInjectionAware, IHandle<BladeCalibResultEventArgs>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="router">路由</param>
        public AxisPositionCorrectionViewModel(IParameterManager parameterFile)
        {
            _sdcManager = SDCManager.Instance;
            _thetaAdjust = new ThetaAdjustAction(parameterFile, false);
            motion = (AxisCalibMotion)TaskManager.Instance.GetIntance(typeof(AxisCalibMotion));
            _deviceManager = DeviceManager.Instance;
            _visionManager = IoC.Get<VisionManager>();
            _cutHelper = IoC.Get<CutHelper>();
            _semiMotion = IoC.Get<SemiMotion>();
        }

        #region Private Fields

        /// <summary>
        /// 算法管理器
        /// </summary>
        private VisionManager _visionManager = null;

        /// <summary>
        /// 流程对象
        /// </summary>
        private AxisCalibMotion motion;

        /// <summary>
        /// 业务对象
        /// </summary>
        private SDCManager _sdcManager;

        /// <summary>
        /// 角度调整
        /// </summary>
        private ThetaAdjustAction _thetaAdjust;

        /// <summary>
        /// 转低/高倍镜 true:低 false:高
        /// </summary>
        private bool _toLowCamera = false;

        /// <summary>
        /// 指示轴是否在移动中
        /// </summary>
        private bool _isMoving;

        /// <summary>
        /// 设备管理
        /// </summary>
        private DeviceManager _deviceManager;

        private BladeCalibParameterItem parameter;

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator eventAggregator;

        /// <summary>
        /// 切割辅助
        /// </summary>
        private CutHelper _cutHelper = null;

        /// <summary>
        /// Y1Y2的距离
        /// </summary>
        private double y1y2OriginalDistance;

        /// <summary>
        /// Y2相机到刀的距离
        /// </summary>
        private double bladeToCameraOffsetY2;

        /// <summary>
        /// 组合轴移动相关
        /// </summary>
        private SemiMotion _semiMotion;

        private bool isModeChanging = false;
        private bool _pageEnable = true;

        #endregion

        #region Public Properties

        /// <summary>
        /// UI参数
        /// </summary>
        public BladeCalibParameterItem Parameter
        {
            get
            {
                return parameter;
            }

            set
            {
                parameter = value;
                OnPropertyChanged(nameof(Parameter));
            }
        }

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        /// <summary>
        /// Vm名称
        /// </summary>
        public string Name { get; set; } = "AxisPositionCorrection";

        /// <summary>
        /// 页面使能
        /// </summary>
        public bool PageEnable
        {
            get => _pageEnable;
            set
            {
                _pageEnable = value;
                NotifyOfPropertyChange(nameof(PageEnable));
            }
        }

        public Sodron_BBDDevice BBDDevice { get { return SDCManager.Instance.DeviceManager.BBDControler; } }

        #endregion

        #region Public Methods

        /// <summary>
        /// 界面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            CameraVision.focusType = FocusType.Normal;
            /*todo:确认是否需要Clone与参数修改记录,旧版本无*/
            Parameter = _sdcManager.ParamterManager.Parameter.BladeCalibParameter.Item;
            y1y2OriginalDistance = _sdcManager.ParamterManager.Parameter.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2;
            bladeToCameraOffsetY2 = _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY2;

            _thetaAdjust.ResetData();

            SwitchMode(WorkModel.Enable);

            Register();
           // CameraVision.Device = SemiFrameManager.Instance.DeviceConfig.GetHighAngleCCD(); 
            SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(CameraVision.Device.Camera.Id, CameraVision.focusType);


            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面注销
        /// </summary>
        public void ViewUnload()
        {
           Disregister();
        }

        /// <summary>
        /// 开始流程
        /// </summary>
        public async void BtnStart()
        {
            if (Check())
            {
                try
                {
                    IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                    CameraVision.Device = SemiFrameManager.Instance.DeviceConfig.GetHighAngleCCD();
                    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(CameraVision.Device.Camera.Id, CameraVision.focusType);
                    Parameter.SelectedItem.PositionList.Clear();
                    await TaskManager.Instance.AsyncStart(motion, Parameter.SelectedItem.MainAxisType);
                }
                catch(Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
                }
            }
        }

        /// <summary>
        /// 中止流程
        /// </summary>
        public void BtnStop()
        {
            if (motion.IsFinish)
            {
                LogService.LogShowString("流程未运行,无法中止");
                return;
            }

            if (MaxwellControl.Controls.MessageBox.Show("是否确认停止轴修正流程?", null, "确认", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Cancel) != MessageBoxResult.Yes)
            {
                return;
            }

            motion.Cancel();
        }

        /// <summary>
        /// 开始测试
        /// </summary>
        public void BtnTest()
        {
            try
            {
                if (!_toLowCamera)
                {
                    LogService.LogShowString("请先选中精相机");
                    return;
                }

                /*todo:界面无连续采集按钮,暂留此判断做测试*/
                if (!_deviceManager.Camera_Hight.Camera.IsGrabbing)
                {
                    LogService.LogShowString("请打开相机连续采集");
                    return;
                }

                KerfCheckResult inspectResult = null;
                CameraData resultImg = null;
                CameraData imge = null;
                try
                {
                    #region 采图
                    MwCameraExtend highCCD = _deviceManager.Camera_Hight;

                    if (!highCCD.Camera.IsGrabbing)
                    {
                        highCCD.Camera.StartGrabbing();
                    }

                    Thread.Sleep(100);

                    imge = highCCD.Camera.SnapImage();

                    //相机重连
                    if (imge is null)
                    {
                        _deviceManager.HighCameraReConnect();

                        Thread.Sleep(100);

                        imge = highCCD.Camera.SnapImage();
                    }
                    #endregion

                    var x = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_X));
                    var y = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_Y_1));
                    Point currentPoint = new Point(x, y);
                    var mainAxisType = Parameter.SelectedItem.MainAxisType;
                    var bladeKerfCheckParameter = _sdcManager.ParamterManager.Parameter.KerfCheckItem.GetKerfCheckParameter(mainAxisType);
                    var parameter = _sdcManager.ParamterManager.Parameter.KerfCheckItem;
                    var bladeThickness = mainAxisType == MainAxis.Z1 ? BladeManager.Instance.Z1BladeInfoItem.BladeThickness : BladeManager.Instance.Z2BladeInfoItem.BladeThickness;
                    var sensitivity = mainAxisType == MainAxis.Z1 ? parameter.Z1Sensitivity : parameter.Z2Sensitivity;
                    if (_visionManager.KerCheck_ReturnImg(imge, highCCD.Id, mainAxisType, currentPoint.X, currentPoint.Y, bladeKerfCheckParameter, parameter.Yoffset, sensitivity, bladeThickness,
                                                null, null, null, null, null, out inspectResult, out resultImg))
                    {
                        if (inspectResult == null)
                        {
                            LogService.LogShowString("识别失败，结果为空");
                            return;
                        }
                    }
                    else
                    {
                        inspectResult = null;
                        LogService.LogShowString("识别失败");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    imge?.Dispose();
                }

                CameraVision.SetImage(resultImg);
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 移动到首刀位置
        /// </summary>
        public async void BtnMoveToFirstBlade()
        {
            try
            {
                if (_isMoving)
                {
                    LogService.LogShowString("移动中,请耐心等待移动完成!");
                    return;
                }

                _isMoving = true;
                if (MaxwellControl.Controls.MessageBox.Show("是否移动到首刀位置", null, "确认", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Cancel) != MessageBoxResult.Yes)
                {
                    return;
                }
                var channelCutlineData = _cutHelper.CutPosData.GetCHCutlineData(EChannelType.CH1);
                var channelCutlineList = _cutHelper.CutPosData.GetCHCutlineData(EChannelType.CH1).Cutlines;
                if (channelCutlineList == null)
                {
                    LogService.LogShowString("切割数据未生成");
                    return;
                }

                if (channelCutlineList.Count == 0)
                {
                    LogService.LogShowString("切割数据未生成");
                    return;
                }
                //CutLineItem cutline = SDCManager.Instance.CutHelper.GetCutLineItem(EChannelType.CH1, channelCutlineData.FirstLineY);
                //CutLineItem cutline = channelCutlineList[0];
                Point midRealPoint = new Point(channelCutlineData.FirstLineX, channelCutlineData.FirstLineY);
                Point midRulerPointInHigh = Algorithm.Instance.GetRealByRuler(DeviceManager.Instance.Camera_Hight.Camera.DeviceName, midRealPoint);
                //低倍
                if (!_toLowCamera) 
                {
                    midRulerPointInHigh = Algorithm.Instance.GetRulerByReal(DeviceManager.Instance.Camera_Low.Camera.DeviceName, midRealPoint);
                }

                await TaskHelper.TaskRunWithoutToken("MoveToMidRulerPointInHigh",() =>
                {
                    try
                    {
                        _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_X), midRulerPointInHigh.X, true);
                        _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Y_1), midRulerPointInHigh.Y, true);
                    }
                    catch (Exception ex)
                    {
                        LogService.LogInfoException(ex, true);
                    }
                });
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
            finally
            {
                _isMoving = false;
            }
        }

        /// <summary>
        /// 每条刀痕KerfCheck结果接收
        /// </summary>
        /// <param name="message">Kerf结果</param>
        public void Handle(BladeCalibResultEventArgs message)
        {
            try
            {
                double position = message.Position;

                if (Parameter.SelectedItem.MainAxisType == MainAxis.Z1)
                {
                    position = message.Position;
                }
                else if (Parameter.SelectedItem.MainAxisType == MainAxis.Z2)
                {
                    double y2Pos = y1y2OriginalDistance - message.Position + bladeToCameraOffsetY2;

                    IAxisCalib axisCalib = _deviceManager.GetAxisByName(AxisName.Axis_Y_1).Parent.CalibInstance;
                    axisCalib.GetCmdPosition((int)AxisName.Axis_Y_2, y2Pos, out position);
                }

                App.Current.Dispatcher.Invoke(() =>
                {
                    Parameter.SelectedItem.PositionList.Add(new PositionItem(message.Index, position, message.Offset));
                });
            }
            catch (Exception ex)
            {
                LogService.LogInfoOperation(ex.ToString());
            }
        }

        /// <summary>
        /// 硬件初始化
        /// </summary>
        public void ParametersInjected()
        {
            if (CameraVision.Device is null)
            {
                //初始化操作低倍
                var hardwareDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
                _thetaAdjust.ResetData();
                _thetaAdjust.InitialData(hardwareDevice);
                CameraVision.Device = hardwareDevice;
            }
        }

        /// <summary>
        /// 倍率切换
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnCameraChangeClick()
        {
            if (_isMoving)
            {
                return;
            }
            _isMoving = true;
            string sourceCameraId = string.Empty;
            string targetCameraId = string.Empty;
            if (_toLowCamera)
            {
                CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
                _thetaAdjust.InitialData(_sdcManager.DeviceManager.GetLowHighDeviceGroup(true));
                targetCameraId = _sdcManager.DeviceManager.Camera_Low.Id;
                sourceCameraId = _sdcManager.DeviceManager.Camera_Hight.Id;
            }
            else
            {
                CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
                _thetaAdjust.InitialData(_sdcManager.DeviceManager.GetLowHighDeviceGroup(false));
                sourceCameraId = _sdcManager.DeviceManager.Camera_Low.Id;
                targetCameraId = _sdcManager.DeviceManager.Camera_Hight.Id;
            }

            TaskHelper.TaskRunWithoutToken("SafeChangeCamera",
            () =>
            {
                try
                {
                    SemiFrameManager.Instance.SafeMotorMotion.SyncSafeChangeCamera(sourceCameraId, targetCameraId);

                    _toLowCamera = !_toLowCamera;
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);

                    CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(!_toLowCamera);
                }
                finally
                {
                    _isMoving = false;
                }
            });
        }

        /// <summary>
        /// 光量
        /// </summary>
        public void LightAdjustmentCmd()
        {
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, FocusType.Normal);
        }
        /// <summary>
        /// 返回制造商维护页面
        /// </summary>
        public void Goback()
        {
            if (!motion.IsFinish)
            {

                motion.Cancel();
            }

            _thetaAdjust.ResetData();

            RouterHelper.Jump(RouterHelper.MFRMaintHome);
        }

        /// <summary>
        /// 保存
        /// </summary>
        public void BtnSave()
        {
            try
            {
                if (MaxwellControl.Controls.MessageBox.Show("是否保存", null, "确认", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Cancel) != MessageBoxResult.Yes)
                {
                    return;
                }
                _sdcManager.ParamterManager.Parameter.BladeCalibParameter.Write();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 补偿
        /// </summary>
        public void BtnOffset()
        {
            try
            {
                if (MaxwellControl.Controls.MessageBox.Show("是否补偿激光干涉仪数据", null, "确认", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Cancel) != MessageBoxResult.Yes)
                {
                    return;
                }

                //备份文件
                if (!Directory.Exists(@"D:\AxisCorrection"))
                {
                    Directory.CreateDirectory(@"D:\AxisCorrection");
                }

                string dateTimeNow = DateTime.Now.ToString("yyyy.MM.dd-HH.mm.ss");
                string path = AppDomain.CurrentDomain.BaseDirectory + @"Configuration\Card\Calib\Omron\Axis09Correction.txt";
                string backPath = @"D:\AxisCorrection\Axis9Correction_" + dateTimeNow + ".txt";

                if (Parameter.SelectedItem.MainAxisType == MainAxis.Z2)
                {
                    path = AppDomain.CurrentDomain.BaseDirectory + @"Configuration\Card\Calib\Omron\Axis10Correction.txt";
                    backPath = @"D:\AxisCorrection\Axis10Correction_" + dateTimeNow + ".txt";
                }

                if (!File.Exists(path))
                {
                    LogService.LogShowString("激光干涉仪数据补偿文件不存在");
                    return;
                }

                File.Copy(path, backPath, true);

                List<PositionItem> filePositionItemList = new List<PositionItem>();
                string[] linesText;

                // 使用 using 语句自动管理 FileStream 和 StreamWriter 的资源释放
                using (StreamReader sr = new StreamReader(path, Encoding.Default))
                {
                    string allText = sr.ReadToEnd();
                    linesText = allText.Split('\n');
                    if (linesText == null || linesText.Length == 0)
                    {
                        LogService.LogShowString("激光干涉仪数据补偿文件数据异常");
                        return;
                    }

                    int startIndex = 0;
                    for (int i = 0; i < linesText.Length; i++)
                    {
                        string txt = linesText[i];
                        if (txt.Trim() == "[AXIS_POSITOIN]")
                        {
                            startIndex = i + 1;
                        }
                    }

                    for (int i = startIndex; i < linesText.Length; i++)
                    {

                        string txt = linesText[i].Trim();
                        if (txt == "")
                        {
                            continue;
                        }
                        string[] txtArray = txt.Split('=');
                        if (txtArray.Length > 1 && txtArray[0].Contains("X["))
                        {
                            int index = 0;
                            double position = 0.0;
                            double offset = 0.0;

                            string temp = txtArray[0].Substring(2);
                            string temp1 = temp.Substring(0, temp.Length - 1);

                            if (!int.TryParse(temp1, out index))
                            {
                                LogService.LogShowString("激光干涉仪数据补偿文件数据异常");
                                return;
                            }
                            string[] txtArray1 = txtArray[1].Split('#');
                            if (txtArray1.Length > 1)
                            {
                                if (!double.TryParse(txtArray1[0], out position))
                                {
                                    LogService.LogShowString("激光干涉仪数据补偿文件数据异常");
                                    return;
                                }
                                if (!double.TryParse(txtArray1[1], out offset))
                                {
                                    LogService.LogShowString("激光干涉仪数据补偿文件数据异常");
                                    return;
                                }
                                filePositionItemList.Add(new PositionItem(index, position, offset));
                            }
                            else
                            {
                                LogService.LogShowString("激光干涉仪数据补偿文件数据异常");
                                return;
                            }
                        }
                        else
                        {
                            LogService.LogShowString("激光干涉仪数据补偿文件数据异常");
                            return;
                        }
                    }
                }

                //补偿数据
                for (int i = 0; i < filePositionItemList.Count; i++)
                {
                    if (GetOffset(filePositionItemList[i].Position, Parameter.SelectedItem.PositionList, out double offset))
                    {
                        if (Parameter.SelectedItem.MainAxisType == MainAxis.Z1)
                        {
                            filePositionItemList[i].Offset += offset;
                        }
                        else if (Parameter.SelectedItem.MainAxisType == MainAxis.Z2)
                        {
                            filePositionItemList[i].Offset += offset;
                        }
                    }
                }

                //保存数据
                string newAllText = "";
                for (int i = 0; i < linesText.Length; i++)
                {
                    string txt = linesText[i];
                    newAllText += txt + "\n";
                    if (txt.Trim() == "[AXIS_POSITOIN]")
                    {
                        break;
                    }
                }
                for (int i = 0; i < filePositionItemList.Count; i++)
                {
                    newAllText += string.Format("X[{0}]={1}#{2}\r\n", filePositionItemList[i].Index, filePositionItemList[i].Position, filePositionItemList[i].Offset);
                }

                string newPath = AppDomain.CurrentDomain.BaseDirectory + @"Configuration\Card\Calib\Omron\Axis9CorrectionNew.txt";

                if (Parameter.SelectedItem.MainAxisType == MainAxis.Z2)
                {
                    newPath = AppDomain.CurrentDomain.BaseDirectory + @"Configuration\Card\Calib\Omron\Axis10CorrectionNew.txt";
                }

                Common.FileHelper.WriteTXT(newPath, newAllText);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }

        }

        /// <summary>
        /// 移动到台盘中心
        /// </summary>
        public void BtnMoveToStageCenter()
        {
            try
            {
                TaskHelper.TaskRunWithoutToken("MoveToStageCenter",
                    () =>
                    {
                        try
                        {
                            _semiMotion.MoveToStageCenter(CameraVision.Device.Camera.Id);
                        }
                        catch (Exception ex)
                        {
                            LogService.LogInfoException(ex, true);
                        }
                    });
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 獲取事件聚合器
        /// </summary>
        /// <returns>事件聚合器</returns>
        private IEventAggregator GetIEventAggregator()
        {
            if (eventAggregator == null)
            {
                eventAggregator = IoC.Get<IEventAggregator>();
            }

            return eventAggregator;
        }

        /// <summary>
        /// 事件註冊
        /// </summary>
        private void Register()
        {
            GetIEventAggregator().Unsubscribe(this);
            GetIEventAggregator().Subscribe(this);
        }

        /// <summary>
        /// 事件註銷
        /// </summary>
        private void Disregister()
        {
            GetIEventAggregator().Unsubscribe(this);
        }

        /// <summary>
        /// 检查
        /// </summary>
        /// <returns>检测结果</returns>
        private bool Check()
        {
            /*检查逻辑*/
            if (!motion.IsFinish)
            {
                LogService.LogShowString("标定执行中请稍后!");
                return false;
            }

            if (_deviceManager.PLCControler.IsAlarmOrWarning())
            {
                LogService.LogShowString("请先清除报警!");
                return false;
            }

            if (!_deviceManager.PLCControler.IsStageLockOn())
            {
                LogService.LogShowString("加工盘未吸真空");
                return false;
            }

            if (!_deviceManager.PLCControler.IsStageVacuumOn())
            {
                LogService.LogShowString("加工物未吸真空");
                return false;
            }

            if (!_deviceManager.PLCControler.IsSystemInitialized())
            {
                LogService.LogShowString("系统未初始化");
                return false;
            }

            if (!_toLowCamera)
            {
                LogService.LogShowString("请切换到精相机后再执行校准");
                return false;
            }

            if (MaxwellControl.Controls.MessageBox.Show("是否开始", null, "确认", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Cancel) != MessageBoxResult.Yes)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 获取补偿
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="positionItemList">位置集</param>
        /// <param name="offset">补偿</param>
        /// <returns>是否成功</returns>
        public bool GetOffset(double position, ObservableCollectionExtension<PositionItem> positionItemList, out double offset)
        {
            offset = 0.0;
            if (positionItemList.Count == 0)
                return false;
            if (Math.Abs(position - positionItemList[0].Position) < 0.001) 
            {
                offset = positionItemList[0].Offset;
                return true;
            }
            bool flag_1 = position - positionItemList[0].Position > 0;
            bool flag_2 = false;
            int index = 0;
            for (int i = 0; i < positionItemList.Count; i++)
            {
                if (Math.Abs(position - positionItemList[i].Position) < 0.001)
                {
                    offset = positionItemList[i].Offset;
                    return true;
                }
                flag_2 = position - positionItemList[i].Position > 0;
                if (flag_1 ^ flag_2)
                {
                    index = i;
                    break;
                }
                if (i == positionItemList.Count - 1)
                {
                    return false;
                }
            }
            double x1 = positionItemList[index - 1].Position;
            double y1 = positionItemList[index - 1].Offset;
            double x2 = positionItemList[index].Position;
            double y2 = positionItemList[index].Offset;
            double k = 0.0;
            double b = 0.0;
            LinearFit(x1, y1, x2, y2, out k, out b);
            offset = k * position + b;
            return true;

        }

        /// <summary>
        /// 线性拟合
        /// </summary>
        /// <param name="x1">x1</param>
        /// <param name="y1">y1</param>
        /// <param name="x2">x2</param>
        /// <param name="y2">y2</param>
        /// <param name="k">k</param>
        /// <param name="b">b</param>
        private void LinearFit(double x1, double y1, double x2, double y2, out double k, out double b)
        {
            k = 0.0;
            b = 0.0;

            k = (y2 - y1) / (x2 - x1);
            b = y2 - k * x2;
        }

        /// <summary>
        /// 切换模式
        /// </summary>
        /// <param name="modelIndex">模式</param>
        private async void SwitchMode(WorkModel modelIndex)
        {
            if (this.isModeChanging)
            {
                return;
            }

            try
            {
                await TaskHelper.TaskRunWithoutToken("SwitchMode", () =>
                {
                    PageEnable = false;
                    this.isModeChanging = true;
                    this.BBDDevice.SwitchModel(modelIndex, 10);
                },
                () =>
                {
                    this.isModeChanging = false;
                    PageEnable = true;
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        #endregion
    }
}
