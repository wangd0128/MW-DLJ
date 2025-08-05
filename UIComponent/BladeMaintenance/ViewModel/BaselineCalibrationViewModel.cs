using Maxwell.SemiFramework.Data.DirectView;
using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Models.CommonAction;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellControl.Tools;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Device;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using Stylet;
using StyletIoC;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 基准线校准VM
    /// </summary>
    public class BaselineCalibrationViewModel : Screen, IPage, IInjectionAware
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "BaselineCalibration";

        /// <summary>
        /// 构造器
        /// </summary>
        /// <param name="router">路由</param>
        /// <param name="parameterFile">平台参数</param>
        public BaselineCalibrationViewModel(IParameterManager parameterFile)
        {
            _bladeManager = BladeManager.Instance;
            _motion = (BladeCalibMotion)TaskManager.Instance.GetIntance(typeof(BladeCalibMotion));
            _deviceManager = DeviceManager.Instance;
            _sdcManager = SDCManager.Instance;
            _processTempData = IoC.Get<ProcessTempData>();
            _safeAxisMotion = IoC.Get<SafeAxisMotion>();
            _groupService = (GroupService)IoC.Get<IGroupService>();

            _thetaAdjust = new ThetaAdjustAction(parameterFile, false);
            _thetaAdjust.RefreshRunningStatus += ThetaAdjust_RefreshRunningStatus;
        }

        #region Private Fields

        /// <summary>
        /// UI参数
        /// </summary>
        private BaselineCalibrationParameterItem _param;

        /// <summary>
        /// 刀片信息管理
        /// </summary>
        private BladeManager _bladeManager = null;

        /// <summary>
        /// 任务流程
        /// </summary>
        private BladeCalibMotion _motion;

        /// <summary>
        /// 设备管理
        /// </summary>
        private DeviceManager _deviceManager;

        private ProcessTempData _processTempData;

        /// <summary>
        /// 业务对象
        /// </summary>
        private SDCManager _sdcManager;

        /// <summary>
        /// 角度调整
        /// </summary>
        private ThetaAdjustAction _thetaAdjust;

        /// <summary>
        /// 角度调整中
        /// </summary>
        private bool _thetaAdjustRunning = false;

        /// <summary>
        /// 转低/高倍镜
        /// </summary>
        private bool _toLowCamera = false;

        /// <summary>
        /// 轴移动
        /// </summary>
        private SafeAxisMotion _safeAxisMotion;

        /// <summary>
        /// 基准线启动处理中标识
        /// </summary>
        private bool _isStartTaskHandling = false;

        /// <summary>
        /// 界面二次判断辅助处理信号量
        /// </summary>
        private AutoResetEventEx<bool> _waitForSecondConfirm = new AutoResetEventEx<bool>(false);

        private GroupService _groupService;

        private string _sourcePageName = string.Empty;
        private object _jumpContext = null;

        private ParamThresholdSettingItem _thresholdSettingParam;

        #endregion

        #region Properties
        private bool _enablePage = true;

        /// <summary>
        /// 当前页面是否启用
        /// </summary>
        public bool EnablePage
        {
            get => _enablePage;
            set
            {
                _enablePage = value;
                NotifyOfPropertyChange(nameof(EnablePage));
            }
        }

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        /// <summary>
        /// 基准线校准参数（UI参数）
        /// </summary>
        public BaselineCalibrationParameterItem Param
        {
            get
            {
                return _param;
            }

            set
            {
                _param = value;
                OnPropertyChanged(nameof(Param));
            }
        }

        /// <summary>
        /// 参数辅助
        /// </summary>
        public ParameterHelper ParameterHelper { get; set; } = new ParameterHelper();

        /// <summary>
        /// 参数
        /// </summary>
        public SDCParameter SDCParameter { get => SDCManager.Instance.ParamterManager.Parameter; }

        /// <summary>
        /// 参数阈值
        /// </summary>
        public ParamThresholdSettingItem ThresholdSettingParam
        {
            get => _thresholdSettingParam;
            set
            {
                _thresholdSettingParam = value;
                OnPropertyChanged(nameof(ThresholdSettingParam));
            }
        }

        #endregion

        #region public Bind Method

        /// <summary>
        /// 界面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            Param = (BaselineCalibrationParameterItem)SDCParameter.BaselineCalibrationParameter.BaseLineItem.Clone();
            ThresholdSettingParam = SDCParameter.ParamThresholdSettingParam.Item;
            if (CameraVision.Device == null)
            {
                _toLowCamera = true;
                CameraVision.Device = _deviceManager.GetLowHighDeviceGroup(false);
                SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(_deviceManager.Camera_Hight.Id, FocusType.BaseLine, false, false);
            }
            else
            {
                SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(CameraVision.Device.Camera.Id, FocusType.BaseLine, false, false);

            }
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 胶膜校准
        /// </summary>
        public void SheetBaselineCalibrationCmd()
        {
            var isWork = SDCParameter.FunctionSelectParameter.Item.TapeCutHairlineAdjustIsWork;
            if (!isWork)
            {
                return;
            }

            RouterHelper.Jump(RouterHelper.SheetBaselineCalib, RouterHelper.BaselineCalib);
        }

        /// <summary>
        /// 光量
        /// </summary>
        public void LightAdjustmentCmd()
        {
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, FocusType.BaseLine);
        }

        /// <summary>
        /// 对焦
        /// </summary>
        public void FocusAdjustmentCmd()
        {
            if (CameraVision.Device == _sdcManager.DeviceManager.GetLowHighDeviceGroup(true))
            {
                LogService.LogShowString("当前观测相机为粗定位相机，无法进行对焦动作");
                return;
            }

            RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVision.Device, false, FocusType.BaseLine);
        }

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            if (args != null)
            {
                if (args.Length > 0)
                {
                    _sourcePageName = args[0].ToString();
                }

                if (args.Length > 1)
                {
                    _jumpContext = args[1];
                }
            }

            _thetaAdjust.ResetData(false);

            CameraVision.focusType = FocusType.BaseLine;
            CameraVision.Device = null;
            //SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(_deviceManager.Camera_Hight.Id, FocusType.BaseLine, false, false);
        }

        /// <summary>
        /// 运行基准线切割
        /// </summary>
        public void StartCmd()
        {
            if (_isStartTaskHandling)
            {
                if (_waitForSecondConfirm.IsAlive)
                {
                    if (!_waitForSecondConfirm.WaitOne(0, out _))
                    {
                        //此时认为流程处于二次处理确认过程中
                        _waitForSecondConfirm.Set(true);

                        return;
                    }
                }
                else
                {
                    return;
                }
            }

            TaskHelper.TaskRunWithoutToken("BaselineCalibStart", () =>
            {
                _isStartTaskHandling = true;

                _waitForSecondConfirm.Reset();

                if (Check())
                {
                    try
                    {
                        _sdcManager.IsPreventAxisControl = true;
                        EnablePage = false;
                        LogService.LogShowString("【基准线校准】开始执行！");
                        UpdateSelectAxis();
                        if (_sourcePageName == RouterHelper.BladeMaintHome)
                        {
                            IoC.Get<ProcessTempData>().OnCutHandle.Reset();
                        }
                        IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                        TaskManager.Instance.AsyncStart(_motion, GetInput()).Wait();
                        var motionOutput = _motion.GetOutput();

                        if (IoC.Get<ProcessTempData>().OnCutHandle.WaitOne(10))
                        {
                            _sdcManager.ProcessEnter.SetClearCutDataSignal();
                        }

                        LogService.LogShowString("【基准线校准】执行结束！");

                        if (motionOutput.IsCutFinish && !_deviceManager.PLCControler.IsAlarm())
                        {
                            MoveToCutLine(motionOutput.CameraPoint);
                            RouterHelper.Jump(RouterHelper.BaselineCalibStart, motionOutput.CameraPoint, _sourcePageName, _jumpContext);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogService.LogInfoException(ex, false);
                    }
                    finally
                    {
                        EnablePage = true;
                        _sdcManager.IsPreventAxisControl = false;
                        IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
                    }
                }

                _isStartTaskHandling = false;
            });
        }

        /// <summary>
        /// 返回
        /// </summary>
        public void GoBack()
        {
            _thetaAdjust.ResetData();
            CameraVision.focusType = FocusType.Normal;

            _waitForSecondConfirm.Set(false);
            LogService.LogShowString("设备运转正常", false);
            _waitForSecondConfirm.Reset();

            if (!string.IsNullOrEmpty(_sourcePageName) && _sourcePageName.Equals("BladeBreakageHandle"))
            {
                RouterHelper.Push(RouterHelper.BladeBreakHandle, _jumpContext);
            }
            else if (!string.IsNullOrEmpty(_sourcePageName) && _sourcePageName.Equals("BladeExpiredHandle"))
            {
                RouterHelper.Push(RouterHelper.BladeExpiredHandle, _jumpContext);
            }
            else
            {
                RouterHelper.Jump(_sourcePageName);
            }
        }

        /// <summary>
        /// 参数保存事件
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">路由参数</param>
        public void BtnSave()
        {
            try
            {
                if (!DeviceManager.Instance.PLCControler.IsPlcConnected)
                {
                    throw new Exception("PLC断开连接，无法保存！");
                }

                SDCParameter.BaselineCalibrationParameter.BaseLineItem.UpdatePartParameter(_param);
                this.SDCParameter.BaselineCalibrationParameter.Write();
                ParameterHelper.RaiseValueAccept();

                SDCParameter.UpdateParameter(SDCParameter.BaselineCalibrationParameter);
                LogService.LogInfoProcess($"DMW,基准线校准,OK");

                SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(_deviceManager.Camera_Hight.Id, FocusType.BaseLine, false, false);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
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
        /// 基准线放大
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
        /// Theta角度
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnThetaAlignClick(object sender, RoutedEventArgs e)
        {
            try
            {
                _thetaAdjust.ThetaAdjust();
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 倍率切换
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnCameraChangeClick(object sender, RoutedEventArgs e)
        {
            try
            {
                EnablePage = false;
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
                        SemiFrameManager.Instance.SafeMotorMotion.SyncSafeChangeCamera(sourceCameraId, targetCameraId, false, FocusType.BaseLine);

                        _toLowCamera = !_toLowCamera;

                        LogService.LogShowString("相机切换完成");
                    }
                    catch (Exception ex)
                    {
                        LogService.LogShowString(ex.Message);

                        CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(!_toLowCamera);
                    }
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                EnablePage = true;
            }
        }
        #endregion

        #region private Logic Method

        /// <summary>
        /// 选中轴区分其他界面参数,点击开始后需要直接更新到应用参数，无需保存
        /// </summary>
        private void UpdateSelectAxis()
        {
            if (Param.SelectAxis != SDCParameter.BaselineCalibrationParameter.BaseLineItem.SelectAxis)
            {
                SDCParameter.BaselineCalibrationParameter.BaseLineItem.SelectAxis = Param.SelectAxis;
                SDCParameter.BaselineCalibrationParameter.Write();
                LogService.LogDebugInfo($"当前选中轴:{SDCParameter.BaselineCalibrationParameter.BaseLineItem.SelectAxis},进行基准线切割!");
            }
        }

        /// <summary>
        /// 角度调整状态变化
        /// </summary>
        /// <param name="value">运行中/结束运行</param>
        private void ThetaAdjust_RefreshRunningStatus(bool value)
        {
            _thetaAdjustRunning = value;
        }

        /// <summary>
        /// UI参数转为流程运行参数
        /// </summary>
        /// <returns>基准线流程输入参数</returns>
        private AlignMaintanceState GetInput()
        {
            /*每次基准线切割都需要重新实例化输入参数,防止赋值导致的参数残留*/
            AlignMaintanceState alignMaintanceState = new AlignMaintanceState();
            var applyParam = SDCParameter.BaselineCalibrationParameter.BaseLineItem;
            alignMaintanceState.IsAdhesiveFilm = false;
            alignMaintanceState.MainAxisType = applyParam.SelectAxis;
            alignMaintanceState.CutMethod = applyParam.SelectAxis == Models.EnumType.MainAxis.Z1 ? Models.EnumType.CutMethod.Z1 : Models.EnumType.CutMethod.Z2;
            alignMaintanceState.SpindleRevZ1 = (float)applyParam.SpinnerSpeedZ1;
            alignMaintanceState.SpindleRevZ2 = (float)applyParam.SpinnerSpeedZ2;
            alignMaintanceState.CutSpeed = (float)applyParam.CutSpeed;
            alignMaintanceState.Z1BladeHeight = (float)applyParam.Z1Height;
            alignMaintanceState.Z2BladeHeight = (float)applyParam.Z2Height;
            alignMaintanceState.ODiameter = applyParam.XLength;
            return alignMaintanceState;
        }

        /// <summary>
        /// 流程执行前状态检测
        /// </summary>
        /// <returns>流程状态满足？</returns>
        private bool Check()
        {
            double bladeLimit = 0;
            var applyParam = (BaselineCalibrationParameterItem)SDCParameter.BaselineCalibrationParameter.BaseLineItem;

            /*检查逻辑*/
            if (!_motion.IsFinish)
            {
                LogService.LogShowString("基准线切割流程执行中!");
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

            if (!_deviceManager.PLCControler.IsCutSafeState(true))
            {
                LogService.LogShowString("切割安全门打开，请关闭后重试!");
                return false;
            }

            if (applyParam.SelectAxis == Models.EnumType.MainAxis.Z1 && !SDCParameter.FunctionSelectParameter.Item.Axis_Main_1IsWork)
            {
                LogService.LogShowString("主轴1状态未开启");
                return false;
            }

            if (applyParam.SelectAxis == Models.EnumType.MainAxis.Z2 && !SDCParameter.FunctionSelectParameter.Item.Axis_Main_2IsWork)
            {
                LogService.LogShowString("主轴2状态未开启");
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

            /*基准线选取位置防呆*/
            Point waferCenter_Real = Algorithm.Instance.GetPlateRotateCenterRealPos();
            var currentPos = GetCurrentPosition();
            var minY = waferCenter_Real.Y - applyParam.XLength / 2.0;
            var maxY = waferCenter_Real.Y + applyParam.XLength / 2.0;
            if (currentPos.Y > maxY || currentPos.Y < minY)
            {
                LogService.LogShowString($"选取Y位置超限:{currentPos.Y:f5},极限位置:{minY:f5},{maxY:f5},请重新选中切割位置");
                return false;
            }

            /*刀片状态检查，motion中存在部分此检查，未检测磨耗量*/
            if (applyParam.SelectAxis == Models.EnumType.MainAxis.Z1)
            {
                bladeLimit = applyParam.Thickness + applyParam.TapeThickness + SDCParameter.BladeSetupParameter.SetupParameter.ClearanceBetweenFlangeAndSurface - applyParam.Z1Height;
            }
            else
            {
                bladeLimit = applyParam.Thickness + applyParam.TapeThickness + SDCParameter.BladeSetupParameter.SetupParameter.ClearanceBetweenFlangeAndSurface - applyParam.Z2Height;
            }

            if (!_bladeManager.CanBladeAxisUse(applyParam.SelectAxis, bladeLimit, SecondConfirm))
            {
                return false;
            }

            if (!IsProcessEnableAfterSTChangeCheck())
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 获取当前位置
        /// </summary>
        /// <returns>当前切割位置</returns>
        private Point GetCurrentPosition()
        {
            double x = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_X));
            double y = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_Y_1));
            return new Point(x, y);
        }

        /// <summary>
        /// 切割完成后需要将相机移动到切痕中心
        /// </summary>
        /// <param name="cutlinePoint">切割中心的相机坐标</param>
        private Task MoveToCutLine(Point cutlinePoint)
        {
            return TaskHelper.TaskRunWithoutToken("MoveToCutLine",() =>
            {
                try
                {
                    //计算焦距
                    RecipeInfoItem recipeInfo = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;
                    double focus = SDCManager.Instance.ParamterManager.Parameter.VisionSetting.HighItem.CameraFocus - Param.Thickness - Param.TapeThickness;

                    IAxis axisX = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
                    IAxis axisY = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);
                    IAxis axisZ = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Z_1);

                    _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, cutlinePoint.X, true);
                    _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, cutlinePoint.Y, true);
                    _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisZ, focus, true);
                }
                catch (Exception ex)
                {
                    LogService.LogShowString($"{ex.Message}");
                }
            });
        }

        /// <summary>
        /// 图像控件加载触发
        /// </summary>
        public void ParametersInjected()
        {
            if (CameraVision.Device is null)
            {
                //初始化操作低倍
                var hardwareDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
                _thetaAdjust.InitialData(hardwareDevice);
                CameraVision.Device = hardwareDevice;
            }
        }

        /// <summary>
        /// 加工盘破真空后相关操作是否执行过
        /// </summary>
        /// <returns>
        /// true : 允许加工
        /// <br/>
        /// false: 禁止加工
        /// </returns>
        private bool IsProcessEnableAfterSTChangeCheck()
        {
            RecipeInfoItem recipeInfoItem = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;

            bool isNeedStageFocus = SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.IsNeedStageFocus;
            bool isNeedSensorSetupZ1 = SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.Z1SetupInformation.IsNeedSensorSetup;
            bool isNeedSensorSetupZ2 = SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.Z2SetupInformation.IsNeedSensorSetup;

            if (isNeedStageFocus || isNeedSensorSetupZ1 || isNeedSensorSetupZ2)
            {
                StringBuilder showStringBuilder = new StringBuilder();

                if (isNeedStageFocus)
                {
                    if (showStringBuilder.Length != 0)
                    {
                        showStringBuilder.Append("、");
                    }

                    showStringBuilder.Append("焦距维护");
                }

                if (isNeedSensorSetupZ1)
                {
                    if (showStringBuilder.Length != 0)
                    {
                        showStringBuilder.Append("、");
                    }

                    showStringBuilder.Append("Z1传感器位置校准");
                }

                if (isNeedSensorSetupZ2)
                {
                    if (showStringBuilder.Length != 0)
                    {
                        showStringBuilder.Append("、");
                    }

                    showStringBuilder.Append("Z2传感器位置校准");
                }

                if (!SecondConfirm($"加工盘真空破后需要执行{showStringBuilder}"))
                {
                    return false;
                }

                return true;
            }
            else
            {
                return true;
            }
        }

        private bool SecondConfirm(string confirmMsg)
        {
            string info = $"{confirmMsg}，Start:强制跳过；Exit:重新确认";

            LogService.LogShowString(info);

            _waitForSecondConfirm.WaitOne(out bool handleResult);

            return handleResult;
        }
        #endregion
    }
}
