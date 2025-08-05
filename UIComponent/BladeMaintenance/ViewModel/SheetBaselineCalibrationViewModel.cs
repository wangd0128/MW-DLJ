using Maxwell.SemiFramework.Data.DirectView;
using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using Stylet;
using StyletIoC;
using System;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 胶膜基准线校准
    /// </summary>
    public class SheetBaselineCalibrationViewModel : Screen, IPage, IInjectionAware
    {
        /// <summary>
        /// 胶膜基准线启动处理中标识
        /// </summary>
        private bool _isStartTaskHandling = false;

        /// <summary>
        /// 界面二次判断辅助处理信号量
        /// </summary>
        private AutoResetEventEx<bool> _waitForSecondConfirm = new AutoResetEventEx<bool>(false);

        private Action _baseLineCallBack = null;

        /// <summary>
        /// 任务流程
        /// </summary>
        private BladeCalibMotion _motion;

        /// <summary>
        /// 运动控制
        /// </summary>
        private SemiMotion _semiMotion;

        /// <summary>
        /// 转低/高倍镜
        /// </summary>
        private bool _toLowCamera = false;

        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "SheetBaselineCalibration";

        /// <summary>
        /// 业务入口
        /// </summary>
        private SDCManager _sdcManager;

        /// <summary>
        /// 参数
        /// </summary>
        public SDCParameter SDCParameter { get => SDCManager.Instance.ParamterManager.Parameter; }

        /// <summary>
        /// 切入源界面名
        /// </summary>
        private string _enterPage;

        private bool _enablePage = true;

        /// <summary>
        /// 设备管理
        /// </summary>
        private DeviceManager _deviceManager;

        /// <summary>
        /// 刀片信息管理
        /// </summary>
        private BladeManager _bladeManager = null;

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

        private SheetBaseLineCalibParameterItem _parameter = null;

        /// <summary>
        /// 参数
        /// </summary>
        public SheetBaseLineCalibParameterItem Parameter
        {
            get => _parameter;
            set
            {
                _parameter = value;
                NotifyOfPropertyChange();
            }
        }

        private ParamThresholdSettingItem _thresholdSettingParam;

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

        /// <summary>
        /// initialize function
        /// </summary>
        public SheetBaselineCalibrationViewModel()
        {
            _deviceManager = DeviceManager.Instance;
            _bladeManager = BladeManager.Instance;
            _sdcManager = SDCManager.Instance;
            _motion = (BladeCalibMotion)TaskManager.Instance.GetIntance(typeof(BladeCalibMotion));
            _semiMotion = IoC.Get<SemiMotion>();
        }

        /// <summary>
        /// 后台获取页面加载时机
        /// </summary>
        protected override void OnViewLoaded()
        {
            Parameter = _sdcManager.ParamterManager.Parameter.BaselineCalibrationParameter.SheetBaseLineItem.Clone() as SheetBaseLineCalibParameterItem;
            ThresholdSettingParam = _sdcManager.ParamterManager.Parameter.ParamThresholdSettingParam.Item;
            SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(this.CameraVision.Device.Camera.Id, FocusType.SheetBaseLine, false, false);

            RouterHelper.FootVM.NoShowToolBox();

            base.OnViewLoaded();
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnSaveClick()
        {
            try
            {
                if (!DeviceManager.Instance.PLCControler.IsPlcConnected)
                {
                    throw new Exception("PLC断开连接，无法保存！");
                }

                _sdcManager.ParamterManager.Parameter.BaselineCalibrationParameter.SheetBaseLineItem.UpdatePartParameter(Parameter);
                _sdcManager.ParamterManager.Parameter.BaselineCalibrationParameter.Write();

                LogService.LogInfoProcess($"DMW,胶膜基准线校准,OK");

                SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(_deviceManager.Camera_Hight.Id, FocusType.SheetBaseLine, false, false);
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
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
                CameraVision.Device = hardwareDevice;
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
        /// 倍率切换
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnCameraChangeClick(object sender, RoutedEventArgs e)
        {
            try
            {
                _sdcManager.IsPreventAxisControl = true;
                EnablePage = false;
                LogService.LogShowString("【胶膜基准线】倍率切换开始！");
                string sourceCameraId = string.Empty;
                string targetCameraId = string.Empty;
                if (_toLowCamera)
                {
                    CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
                    targetCameraId = _sdcManager.DeviceManager.Camera_Low.Id;
                    sourceCameraId = _sdcManager.DeviceManager.Camera_Hight.Id;
                }
                else
                {
                    CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
                    sourceCameraId = _sdcManager.DeviceManager.Camera_Low.Id;
                    targetCameraId = _sdcManager.DeviceManager.Camera_Hight.Id;
                }

                await TaskHelper.TaskRunWithoutToken("SafeChangeCamera",
                () =>
                {
                    try
                    {
                        SemiFrameManager.Instance.SafeMotorMotion.SyncSafeChangeCamera(sourceCameraId, targetCameraId, false, FocusType.SheetBaseLine);

                        _toLowCamera = !_toLowCamera;

                        LogService.LogShowString("【胶膜基准线】倍率切换结束！");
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
                _sdcManager.IsPreventAxisControl = false;
            }
        }

        /// <summary>
        /// 光量
        /// </summary>
        public void LightAdjustmentCmd()
        {
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, FocusType.SheetBaseLine);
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

            RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVision.Device, false, FocusType.SheetBaseLine);
        }

        /// <summary>
        /// 开始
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

            TaskHelper.TaskRunWithoutToken("SheetBaselineCalibStart", () =>
            {
                _isStartTaskHandling = true;

                _waitForSecondConfirm.Reset();

                if (Check())
                {
                    try
                    {
                        _sdcManager.IsPreventAxisControl = true;
                        EnablePage = false;

                        //判断当前是否处于流程运行中
                        if (_sdcManager.ProcessData.OperationType == ProcessOpType.StandBy)
                        {
                            IoC.Get<ProcessTempData>().OnCutHandle.Reset();
                        }

                        AlignMaintanceState alignMaintanceState = new AlignMaintanceState();
                        var applyParam = _sdcManager.ParamterManager.Parameter.BaselineCalibrationParameter.SheetBaseLineItem;

                        _sdcManager.ParamterManager.Parameter.BaselineCalibrationParameter.SheetBaseLineItem.SelectAxis = Parameter.SelectAxis;
                        _sdcManager.ParamterManager.Parameter.BaselineCalibrationParameter.Write();

                        alignMaintanceState.IsAdhesiveFilm = true;
                        alignMaintanceState.MainAxisType = Parameter.SelectAxis;
                        alignMaintanceState.CutMethod = Parameter.SelectAxis == Models.EnumType.MainAxis.Z1 ? Models.EnumType.CutMethod.Z1 : Models.EnumType.CutMethod.Z2;

                        alignMaintanceState.SpindleRevZ1 = (float)applyParam.SpinnerSpeedZ1;
                        alignMaintanceState.SpindleRevZ2 = (float)applyParam.SpinnerSpeedZ2;
                        alignMaintanceState.CutSpeed = (float)applyParam.CutSpeed;
                        alignMaintanceState.Z1BladeHeight = (float)applyParam.Z1Height;
                        alignMaintanceState.Z2BladeHeight = (float)applyParam.Z2Height;

                        IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                        TaskManager.Instance.AsyncStart(_motion, alignMaintanceState).Wait();
                        var motionOutput = _motion.GetOutput();

                        if (IoC.Get<ProcessTempData>().OnCutHandle.WaitOne(10))
                        {
                            _sdcManager.ProcessEnter.SetClearCutDataSignal();
                        }

                        if (motionOutput.IsCutFinish && !DeviceManager.Instance.PLCControler.IsAlarm())
                        {
                            MoveToCutLine(motionOutput.CameraPoint);
                            RouterHelper.Jump(RouterHelper.SheetBaselineCalibStart, motionOutput.CameraPoint, _baseLineCallBack);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogService.LogShowString(ex.Message);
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
            //if (currentPos.Y > maxY || currentPos.Y < minY)
            //{
            //    LogService.LogShowString($"选取Y位置超限:{currentPos.Y:f5},极限位置:{minY:f5},{maxY:f5},请重新选中切割位置");
            //    return false;
            //}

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

            if(!IsProcessEnableAfterSTChangeCheck())
            {
                return false;
            }

            //判断测高状态是否正确完成
            if (applyParam.SelectAxis == MainAxis.Z1)
            {
                if (SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsZ1SetUpVoltageError)
                {
                    LogService.LogShowString("Z1测高时电压波动过大，请重新进行测高动作！");
                    return false;
                }

                if (SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsZ1SetUpBladeDiameterError)
                {
                    LogService.LogShowString("Z1直径允许误差值超出上限，请重新进行测高动作！");
                    return false;
                }
            }
            else
            {
                if (SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsZ2SetUpVoltageError)
                {
                    LogService.LogShowString("Z2测高时电压波动过大，请重新进行测高动作！");
                    return false;
                }

                if (SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsZ2SetUpBladeDiameterError)
                {
                    LogService.LogShowString("Z2直径允许误差值超出上限，请重新进行测高动作！");
                    return false;
                }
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
        /// 返回
        /// </summary>
        public void GoBack()
        {
            _baseLineCallBack = null;

            _waitForSecondConfirm.Set(false);
            LogService.LogShowString("设备运转正常", false);
            _waitForSecondConfirm.Reset();

            RouterHelper.Jump(_enterPage);
        }

        /// <summary>
        /// 界面切入时触发事件
        /// </summary>
        /// <param name="args">传入参数</param>
        public void BeforePush(params object[] args)
        {
            if (args != null)
            {
                if (args.Length >= 1)
                {
                    _enterPage = args[0].ToString();
                }

                if (args.Length >= 2)
                {
                    _baseLineCallBack = args[1] as Action;
                }
            }
            CameraVision.focusType = FocusType.SheetBaseLine;

          
        }

        /// <summary>
        /// 切割完成后需要将相机移动到切痕中心
        /// </summary>
        /// <param name="cutlinePoint">切割中心的相机坐标</param>
        /// <param name="axisZPos">相机下Z轴位置</param>
        private void MoveToCutLine(Point cutlinePoint)
        {
            try
            {                    
                //计算焦距
                RecipeInfoItem recipeInfo = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;
                double focus = SDCManager.Instance.ParamterManager.Parameter.VisionSetting.HighItem.CameraFocus - Parameter.TapeThickness;

                IAxis axisX = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
                IAxis axisY = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);
                IAxis axisZ = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Z_1);

                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, cutlinePoint.X, false);
                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, cutlinePoint.Y, false);
                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisZ, focus, false);

                axisX.WaitPosition(60 * 1000);
                axisY.WaitPosition(60 * 1000);
                axisZ.WaitPosition(60 * 1000);

                //将当前相机切换为精定位相机
                CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
            }
            catch (Exception ex)
            {
                LogService.LogShowString($"{ex.Message}");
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

        /// <summary>
        /// 二次确认结果
        /// </summary>
        /// <param name="confirmMsg">确认信息</param>
        /// <returns>确认结果</returns>
        private bool SecondConfirm(string confirmMsg)
        {
            LogService.LogShowString($"{confirmMsg}，Start:强制跳过；Exit:重新确认");

            _waitForSecondConfirm.WaitOne(out bool handleResult);

            return handleResult;
        }
    }
}
