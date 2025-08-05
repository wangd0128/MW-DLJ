using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.DFTComponent.DataParse;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Permission;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.TargetKerf;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.UIHelper;
using Stylet;
using StyletIoC;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MXSDC2023.UIComponent.ProcessOperation.Pause.ViewModel
{
    /// <summary>
    /// 切割暂停界面
    /// </summary>
    public class CutPauseViewModel : PauseModifyViewModelBase, IPage, IInjectionAware
    {
        #region Fields

        /// <summary>
        /// 移动到目标位置
        /// </summary>
        private MoveToTargetPointAction _moveToTarget = new MoveToTargetPointAction();

        private IProjectManager _projectManager = null;

        private BladeInfoParameterItem _bladeInfoItem;

        /// <summary>
        /// 轴切换点击次数，在不可以切换时计数
        /// </summary>
        private int _clicknum = 0;

        /// <summary>
        /// X轴进界面时位置
        /// </summary>
        private double _axisXpos = 0;

        /// <summary>
        /// Y1轴进界面时位置
        /// </summary>
        private double _axisY1pos = 0;

        /// <summary>
        /// 相机标记
        /// </summary>
        private bool _isLowCamera = false;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "CutPauseView";

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        /// <summary>
        /// 基准线辅助
        /// </summary>
        [Inject]
        public BaseLineUIHelper BaseLineHelper { get; set; }

        /// <summary>
        /// 流程状态
        /// </summary>
        public ProcessTempData ProcessData { get => _sdcManager.ProcessData; }


        /// <summary>
        /// 刀片管理
        /// </summary>
        public BladeManager BladeManager
        {
            get => _sdcManager.BladeManager;
        }

        /// <summary>
        /// 刀片状况
        /// </summary>
        public BladeInfoParameterItem BladeInfoItem
        {
            get { return _bladeInfoItem; }
            set
            {
                if (_bladeInfoItem != value)
                {
                    _bladeInfoItem = value;
                    OnPropertyChanged(nameof(BladeInfoItem));
                }
            }
        }

        /// <summary>
        /// 预切割
        /// </summary>
        public PreCutManager PreCutManager { get => _sdcManager.PreCutManager; }

        private PreCutState _preCutState;

        /// <summary>
        /// 预切割参数
        /// </summary>
        public PreCutState PreCutStateData
        {
            get { return _preCutState; }
            set
            {
                if (_preCutState != value)
                {
                    _preCutState = value;
                    OnPropertyChanged(nameof(PreCutStateData));
                }
            }
        }

        private double _z1HeightOffset = 0;

        /// <summary>
        /// Z1刀高调整量
        /// </summary>
        public double Z1HeightOffset
        {
            get => _z1HeightOffset;
            set
            {
                _z1HeightOffset = value;
                OnPropertyChanged(nameof(Z1HeightOffset));

                if (CutMethod == CutMethod.Dual)
                {
                    Z2HeightOffset = _z1HeightOffset;
                }
            }
        }

        private double _z2HeightOffset = 0;

        /// <summary>
        /// Z2刀高调整量
        /// </summary>
        public double Z2HeightOffset
        {
            get => _z2HeightOffset;
            set
            {
                _z2HeightOffset = value;
                OnPropertyChanged(nameof(Z2HeightOffset));
            }
        }

        private double _cutSpeedSet = 0.1;
        /// <summary>
        /// 进刀速度设定值
        /// </summary>
        public double CutSpeedSet
        {
            get => _cutSpeedSet;
            set
            {
                _cutSpeedSet = value;
                OnPropertyChanged(nameof(CutSpeedSet));
            }
        }

        private double _cutSpeed = 0;
        /// <summary>
        /// 切割速度
        /// </summary>
        public double CutSpeed
        {
            get => _cutSpeed;
            set
            {
                _cutSpeed = value;
                OnPropertyChanged(nameof(CutSpeed));
            }
        }

        private double _z1Height = 0;

        /// <summary>
        /// Z1刀高
        /// </summary>
        public double Z1Height
        {
            get => _z1Height;
            set
            {
                _z1Height = value;
                OnPropertyChanged(nameof(Z1Height));
            }
        }

        private double _z2Height = 0;

        /// <summary>
        /// Z2刀高
        /// </summary>
        public double Z2Height
        {
            get => _z2Height;
            set
            {
                _z2Height = value;
                OnPropertyChanged(nameof(Z2Height));
            }
        }

        private CutMethod _cutMethod = CutMethod.Dual;
        /// <summary>
        /// 切割方法
        /// </summary>
        public CutMethod CutMethod
        {
            get => _cutMethod;
            set
            {
                if (_cutMethod != value)
                {
                    _cutMethod = value;
                    OnPropertyChanged(nameof(CutMethod));
                }
            }
        }


        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="router">路由事件</param>
        public CutPauseViewModel()
        {
            _sdcManager = SDCManager.Instance;
            this._projectManager = IoC.Get<IProjectManager>();
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 界面切入时触发事件
        /// </summary>
        /// <param name="args">传入参数</param>
        public new void BeforePush(params object[] args)
        {

            try
            {
                SDCManager.Instance.ProcessEnter.IsCutPauseLoading = true;
                LogService.LogShowString("CutPause BeforePush Start");
                CameraVision.focusType = FocusType.Normal;
                _isLowCamera = false;
                //Thread.Sleep(10000);
                base.BeforePush(args);

                if (args != null && args.Length >= 6)
                {
                    //如果是从暂停2界面返回，不执行切换相机操作
                    if (args[4].ToString() == RouterHelper.CutPause2) 
                    {
                        _isLowCamera = (bool)args[5];
                    }
                }


                //若当前处于非切割流程中,则不移动至切割道位置，Index检查需要移动到切割位置
                if (_processTempData.OnCutHandle.WaitOne(10) || _alarmVMContent != null)
                {
                    //当前处于急停中
                    if (!SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggered
                        && !SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsEmergencyTriggered)
                    {
                        if (_isNeedMoveToCutlinePos)
                        {
                            _currentCutLine = null;

                            MoveCurrentCutLinePos(_mainAxisType);
                        }
                    }
                    else
                    {
                        if (_alarmVMContent != null && _alarmVMContent.AlarmType == Models.EAlarmType.FirstCutLineCheck)
                        {
                            if (_isNeedMoveToCutlinePos)
                            {
                                _currentCutLine = null;

                                MoveCurrentCutLinePos(_mainAxisType);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                LogService.LogDebugInfo("CutPause BeforePush end");
            }
        }


        /// <summary>
        /// 图像控件初始化
        /// </summary>
        public void ParametersInjected()
        {
            //初始化操作低倍
            CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
            CameraVision.IsInRecipe = false;
        }

        /// <summary>
        /// 页面加载
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void LoadView(object sender, RoutedEventArgs e)
        {
            LogService.LogDebugInfo("CutPause LoadView Start");
            //初始化操作低倍
            CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(_isLowCamera);
            Z1Height = ProcessData.Z1Height;
            Z2Height = ProcessData.Z2Height;

            CutSpeed = ProcessData.CutSpeedValue;
            CutSpeedSet = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.CutSpeed;
            CutMethod = ProcessData.CutMethod;

            BladeInfoParameter bladeInfoParameter = SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter;
            BladeInfoItem = bladeInfoParameter.Item;

            PreCutStateData = ParameterManager.Instance.Parameter.PreCutParameter.PreCutState;

            BaseLineHelper.Initial(CameraVision);

            

            _clicknum = 0;
            _axisXpos = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X).State.ActualPos;
            _axisY1pos = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1).State.ActualPos;
            try
            {
                if (PageEnable)
                {
                    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(GetCurrentCamId(), FocusType.Normal, false, false);
                }
            }
            catch (Exception ex) {
                LogService.LogInfoException(ex);
            }
            finally
            {
                SDCManager.Instance.ProcessEnter.IsCutPauseLoading = false;
            }

            RouterHelper.FootVM.NoShowToolBox();
            LogService.LogDebugInfo("CutPause LoadView End");
        }

        /// <summary>
        /// 页面卸载
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void CutPauseViewUnloaded(object sender, RoutedEventArgs e)
        {
            BaseLineHelper.ReleaseMonitor();

            UnloadView();
        }

        /// <summary>
        /// 切换轴
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnExchangeAxisClick(object sender, RoutedEventArgs e)
        {
            try
            {
                //TwiceOnce模式下 检测Z2全切道时禁用切换轴移动功能
                if (_sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2 == KerfCheckMethodZ2.TwiceOnce
                    && ProcessData.CutMethod == CutMethod.Step)
                {
                    if (_processTempData.OnKerfCheckStepEvent.WaitOne(10, out EKerfCheckType kerfCheckType))
                    {
                        if(kerfCheckType == EKerfCheckType.Z2)
                        {
                            LogService.LogShowString("当前检测道为Z2全切道，无法进行切换轴操作");
                            return;
                        }
                    }
                }

                if (_mainAxisType == MainAxis.Z1)
                {
                    if (!CheckNeedMoveBack(MainAxis.Z2))
                        return;

                    MoveCurrentCutLinePos(MainAxis.Z2, true);
                }
                else
                {
                    if (!CheckNeedMoveBack(MainAxis.Z1))
                        return;

                    MoveCurrentCutLinePos(MainAxis.Z1, true);
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 终止操作
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnAbortOPClick(object sender, RoutedEventArgs e)
        {
            try
            {
                RouterHelper.Jump(RouterHelper.AbortFullAuto, RouterHelper.CutPause);
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 刀片高度校正
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnBladeHeightChangeClick(object sender, RoutedEventArgs e)
        {
            //判断当前是否开启刀片高度修改功能
            if (!_sdcManager.ParamterManager.Parameter.UserDefine.Item.CutHighChange)
            {
                LogService.LogShowString($"修改刀片高度功能关闭，无法修改刀片高度");
                return;
            }

            //判断当前是否为自动磨刀暂停过程中操作（自动磨刀暂停界面尚未测试完成）
            if (_processTempData.OnDressEvent.WaitOne(0))
            {
                LogService.LogShowString($"自动磨刀暂停中，暂不支持修改刀片高度");
                return;
            }

            if (_processTempData.CutMethod == CutMethod.Dual)
            {
                if (Z1HeightOffset != Z2HeightOffset)
                {
                    LogService.LogShowString("修改刀片高度失败，Daul 模式下，Z1刀片高度和Z2刀片高度必须一致！");
                    return;
                }
            }

            //对当前修正值进行判定
            double z1FinalHeight = ProcessData.Z1Height + Z1HeightOffset;
            double z2FinalHeight = ProcessData.Z2Height + Z2HeightOffset;

            if (z1FinalHeight < 0.01 || z1FinalHeight > 12)
            {
                LogService.LogShowString("Z1修正后刀高超过限制范围（0.01~12），不进行修正补偿");
                return;
            }

            if (z2FinalHeight < 0.01 || z2FinalHeight > 12)
            {
                LogService.LogShowString("Z2修正后刀高超过限制范围（0.01~12），不进行修正补偿");
                return;
            }

            if (Z1HeightOffset != 0)
            {                              
                if (z1FinalHeight > _sdcManager.ParamterManager.Parameter.BladeSetupParameter.Z1SetupInformation.CTSetupPos)
                {
                    LogService.LogInfoProcess($"调整后Z1焦距位大于Z1测高位置，即，{ProcessData.Z1Height}＞{_sdcManager.ParamterManager.Parameter.BladeSetupParameter.Z1SetupInformation.CTSetupPos}请调整后重试。");
                    LogService.LogShowString($"调整后Z1焦距位大于Z1测高位置，即，{ProcessData.Z1Height}＞{_sdcManager.ParamterManager.Parameter.BladeSetupParameter.Z1SetupInformation.CTSetupPos}请调整后重试。");
                    return;
                }

                LogService.LogInfoProcess($"HEI1,{ProcessData.Z1Height:f5},{z1FinalHeight:f5}", "HEI1");

                var cutHelper = IoC.Get<CutHelper>();
                cutHelper.UpdateZ1CutHeight(Z1HeightOffset);              

                Z1Height = ProcessData.Z1Height;
            }

            if (Z2HeightOffset != 0)
            {
                if (z2FinalHeight > _sdcManager.ParamterManager.Parameter.BladeSetupParameter.Z2SetupInformation.CTSetupPos)
                {
                    LogService.LogInfoProcess($"调整后Z2焦距位大于Z2测高位置，即，{ProcessData.Z2Height}＞{_sdcManager.ParamterManager.Parameter.BladeSetupParameter.Z2SetupInformation.CTSetupPos}请调整后重试。");                   
                    return;
                }
                LogService.LogInfoProcess($"HEI2,{ProcessData.Z2Height:f5},{z2FinalHeight:f5}", "HEI2");

                var cutHelper = IoC.Get<CutHelper>();
                cutHelper.UpdateZ2CutHeight(Z2HeightOffset);

                Z2Height = ProcessData.Z2Height;              
            }

            LogService.LogShowString($"【切割暂停】刀片高度校正，Z1调整值：{Z1HeightOffset}Z2调整值：{Z2HeightOffset}");

            //进行基准线校准后需重新下发下一道切割指令数据，将当前道切割指令标记标记为需清空数据
            _sdcManager.ProcessEnter.SetClearCutDataSignal();
        }

        /// <summary>
        /// 相机基准线减小
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnDecreaseCameraBaseLineStartMouseDown(object sender, MouseButtonEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.DecreaseBaseLine();
        }

        /// <summary>
        /// 相机基准线减小停止
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnCameraBaseStopChange(object sender, MouseEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.TerminateChangeBaseLine();
        }

        /// <summary>
        /// 相机基准线扩大
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnIncreaseCameraBaseLineMouseDown(object sender, MouseButtonEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.IncreaseBaseLineWidth();
        }

        /// <summary>
        /// Kerf检查参数
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnKerfParameterClick(object sender, RoutedEventArgs e)
        {
            PauseKerfParameterViewModelBase.PrePageName = RouterHelper.PauseKerfParam1;

            //默认1位参数为报警信息
            RouterHelper.Jump(RouterHelper.PauseKerfParam1, _alarmVMContent, _mainAxisType, false, _currentCutLine);
        }

        /// <summary>
        /// 基准线校正
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnBaseLineCalibrateClick(object sender, RoutedEventArgs e)
        {
            //判断当前是否为自动磨刀暂停过程中操作（自动磨刀暂停界面尚未测试完成）
            if (_processTempData.OnDressEvent.WaitOne(0))
            {
                LogService.LogShowString($"自动磨刀暂停中，暂不支持进行基准线校正");
                return;
            }
            //By 缺陷【B03845】
       //     if (_sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2 == KerfCheckMethodZ2.Once
       //&& ProcessData.CutMethod == CutMethod.Step && MainAxisType == MainAxis.Z2)
       //     {
       //         LogService.LogShowString($"【切割暂停】{_sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2}模式下不允许对Once检测道进行基准线补偿!");
       //         return;
       //     }

            if (_currentCutLine is null)
            {
                LogService.LogShowString($"【切割暂停】请将位置移动到对应{_mainAxisType}Kerf位置下！");
                return;
            }

            try
            {
                double currentX = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X));
                double currentY = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1));
                CutLineBladeData cutLineBlade = null;
                if (_mainAxisType == MainAxis.Z1)
                {
                    cutLineBlade = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info;
                }
                else
                {
                    cutLineBlade = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info;
                }

                Point currentRulerPoint = new Point(currentX, currentY);
                Point currentRealPoint = Algorithm.Instance.GetRealByRuler(_sdcManager.DeviceManager.Camera_Hight.Id, currentRulerPoint);
                double yOffset = currentRealPoint.Y - _currentCutLine.GetVisionY(_mainAxisType == MainAxis.Z1) - _processTempData.CumulativeYOffsetZ1;

                if (_mainAxisType == MainAxis.Z1)
                {
                    yOffset = currentRealPoint.Y - _currentCutLine.GetVisionY(_mainAxisType == MainAxis.Z1) - _processTempData.CumulativeYOffsetZ1;
                }
                else
                {
                    yOffset = currentRealPoint.Y - _currentCutLine.GetVisionY(_mainAxisType == MainAxis.Z1) - _processTempData.CumulativeYOffsetZ2;
                }

                double chStep = ProcessData.CHStepDic[ProcessData.CurrentChannel];

                //if (Math.Abs(yOffset) >= chStep)
                //{
                //    LogService.LogShowString($"【切割暂停】切割位置：{_currentCutLine.VisionY:f5}和当前位置：{currentRealPoint.Y:f5}距离大于{ProcessData.CurrentChannel}下的一个步进{chStep}，无法补偿！");
                //    return;
                //}

                if (Math.Abs(yOffset) < _sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustWarning)
                {
                    LogService.LogShowString($"【切割暂停】当次补偿值为{yOffset:f5},小于警告值，直接补偿");
                }
                else
                {
                    if (Math.Abs(yOffset) < _sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustLimit)
                    {
                        var res = _projectManager.CheckSecurityPassword($"【切割暂停】基准线校正,当次补偿值:{yOffset:f5}!", true);
                        if (!res.HasValue)
                        {
                            return;
                        }

                        if (!res.Value)
                        {
                            LogService.LogShowString("密码输入错误");
                            return;
                        }

                        LogService.LogInfoProcess($"HAC,{_mainAxisType},{_sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustWarning:f5},{yOffset:f5}");
                    }
                    else
                    {
                        CustomMessageBox.Show($"【切割暂停】基准线调准，{_mainAxisType}当次补偿值：{yOffset:f5}达到极限！无法进行补偿");
                        //LogService.LogShowString($"【切割暂停】基准线调准，{_mainAxisType}当次补偿值：{yOffset:f5}达到极限！无法进行补偿");
                        return;
                    }
                }

                _processTempData.SetKerfOffset(_mainAxisType == MainAxis.Z1, yOffset);

                if (_mainAxisType == MainAxis.Z1)
                {
                    cutLineBlade.KerfOffset = -_processTempData.CumulativeYOffsetZ1;
                    cutLineBlade.IsKerfManualAdjust = true;
                }
                else
                {
                    cutLineBlade.KerfOffset = _processTempData.CumulativeYOffsetZ2;
                    cutLineBlade.IsKerfManualAdjust = true;
                }

                LogService.LogShowString($"【切割暂停】基准线调准，第{_sdcManager.CutHelper.CmdIndex + 1}切割道{_mainAxisType}设定补偿值：{cutLineBlade.KerfOffset:f5}");

                //进行基准线校准后需重新下发下一道切割指令数据，将当前道切割指令标记标记为需清空数据
                _sdcManager.ProcessEnter.SetClearCutDataSignal();

                if (_sdcManager.ParamterManager.Parameter.UserDefine.Item.AdjustAfterKerf)
                {
                    _sdcManager.CutHelper.SetLastKerfEnable(_processTempData.CurrentChannel, _mainAxisType == MainAxis.Z1);
                }

                IoC.Get<KerfAndTargetPermissionChecker>().Add(KerfAndTargetPermissionType.Calibrate);

            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 暂停2
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnPause2Click(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.CutPause2, _alarmVMContent, _mainAxisType, false, _currentCutLine);
        }

        /// <summary>
        /// 切割速度更新
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnBladeSpeedChangeClick(object sender, RoutedEventArgs e)
        {
            //判断当前是否开启刀片切割速度修改功能
            if (!_sdcManager.ParamterManager.Parameter.UserDefine.Item.CutSpeedChange)
            {
                LogService.LogShowString($"切割暂停中修改切割速度功能关闭，无法修改切割速度");
                return;
            }

            //判断当前是否为自动磨刀暂停过程中操作（自动磨刀暂停界面尚未测试完成）
            if (_processTempData.OnDressEvent.WaitOne(0))
            {
                LogService.LogShowString($"自动磨刀暂停中，无法修改切割速度");
                return;
            }

            if (CutSpeedSet != ProcessData.CutSpeedValue)
            {
                LogService.LogInfoProcess($"SPD,{CutSpeed:f5},{CutSpeedSet:f5}", "SPD");

                var cutHelper = IoC.Get<CutHelper>();
                cutHelper.UpdateSPD(CutSpeedSet, true);

                CutSpeed = ProcessData.CutSpeedValue;

                LogService.LogShowString($"【切割暂停】切割速度更新，当前应用的切割速度为：{ProcessData.CutSpeedValue}");

                //进行切割速度更新后需重新下发下一道切割指令数据，将当前道切割指令标记标记为需清空数据
                _sdcManager.ProcessEnter.SetClearCutDataSignal();
            }
        }

        /// <summary>
        /// 预切割开关
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnPreCutOnOffClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!PreCutManager.IsRunning)
                {
                    SDCManager.Instance.CutHelper.StartPreCut(true);
                    LogService.LogDebugInfo("【切割暂停】开启预切割！");
                }
                else
                {
                    SDCManager.Instance.CutHelper.StopPreCut(true);
                    LogService.LogDebugInfo("【切割暂停】关闭预切割！");
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 切割位置校正
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnCutPositionCalibrateClick(object sender, RoutedEventArgs e)
        {
            //判断当前是否为自动磨刀暂停过程中操作（自动磨刀暂停界面尚未测试完成）
            if (_processTempData.OnDressEvent.WaitOne(0))
            {
                LogService.LogShowString($"自动磨刀暂停中，无法进行切割位置校正");
                return;
            }

            if (!ParameterManager.Instance.Parameter.UserDefine.Item.IsTargetIndependent)
            {
                //去除约束逻辑允许Z2进行切割道位置校正
                //严格约束补偿逻辑 观测短切道与全切道时均不允许进行切割位置校正
                if (ProcessData.CutMethod == CutMethod.Step && MainAxisType == MainAxis.Z2 && !_sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].IsKerfZ2Finished)
                {
                    LogService.LogShowString($"【切割暂停】{ProcessData.CutMethod}模式下不允许对Once检测道进行切割位置补偿!");
                    return;
                }

                //Twice+Once模式下 Once检测报警时出现逻辑误判
                if (ProcessData.OnKerfCheckStepEvent.WaitOne(10, out EKerfCheckType kerfCheckType))
                {
                    if (kerfCheckType == EKerfCheckType.Z2)
                    {
                        if (ProcessData.CutMethod == CutMethod.Step && MainAxisType == MainAxis.Z2)
                        {
                            LogService.LogShowString($"【切割暂停】{ProcessData.CutMethod}模式下不允许对Once检测道进行切割位置补偿!");
                            return;
                        }
                    }
                }
            }

            if (_currentCutLine is null)
            {
                LogService.LogShowString($"【切割暂停】请将位置移动到对应{_mainAxisType}Kerf位置下！");
                return;
            }

            try
            {
                double currentX = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X));
                double currentY = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1));
                Point currentRulerPoint = new Point(currentX, currentY);
                Point currentRealPoint = Algorithm.Instance.GetRealByRuler(_sdcManager.DeviceManager.Camera_Hight.Id, currentRulerPoint);
                double yOffset = currentRealPoint.Y - _currentCutLine.GetVisionY(_mainAxisType == MainAxis.Z1);
                double chStep = ProcessData.CHStepDic[ProcessData.CurrentChannel];

                if (Math.Abs(yOffset) >= _sdcManager.ParamterManager.Parameter.UserDefine.Item.CutPosAdjustWarning)
                {
                    if (Math.Abs(yOffset) < _sdcManager.ParamterManager.Parameter.UserDefine.Item.CutPosAdjustLimit)
                    {
                        LogService.LogInfoProcess($"POSC,{_mainAxisType},{_sdcManager.ParamterManager.Parameter.UserDefine.Item.CutPosAdjustWarning:F5},{yOffset:f5}");
                        var res = _projectManager.CheckSecurityPassword($"【切割暂停】切割位置校正,补偿值:{yOffset:f5}!", true);
                        if (!res.HasValue)
                        {
                            return;
                        }

                        if (!res.Value)
                        {
                            LogService.LogShowString("密码输入错误");
                            return;
                        }
                    }
                    else
                    {
                        CustomMessageBox.Show($"【切割暂停】切割位置校正，补偿值:{yOffset:f5}超过极限！无法进行补偿");
                        //MessageBox.Show($"【切割暂停】切割位置校正，补偿值:{yOffset:f5}超过极限！无法进行补偿", "警告", 
                        //    MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                else
                {
                    LogService.LogShowString($"【切割暂停】当前累计补偿值为{yOffset:f5},小于警告值，直接补偿!");
                }

                var paramList = IoC.Get<IParameterManager>() as IParamList;
                var recipes = paramList.GetParameter<Recipes>();
                RecipeItem recipeItem = recipes.Items.Find(x => x.PPID == recipes.CurrentRecipeName);

                string recipeParentPath = "Recipes";

                if (recipeItem != null)
                {
                    recipeParentPath = recipeItem.ParentPath;
                }

                string recipePath = Path.Combine(recipeParentPath, Path.GetFileName(IoC.Get<IRecipeService>().CurApplyRecipePath));

                LogService.LogInfoProcess($"POS{(_mainAxisType == MainAxis.Z1 ? string.Empty : "2")},{recipePath},{yOffset:f5}");

                LogService.LogShowString($"【切割暂停】当前检测道{_sdcManager.CutHelper.CmdIndex}，修正数据{yOffset:f5}");

                SetTargetOffset(yOffset);

                //进行切割位置校正后需重新下发下一道切割指令数据，将当前道切割指令标记标记为需清空数据
                _sdcManager.ProcessEnter.SetClearCutDataSignal();

                if (_sdcManager.ParamterManager.Parameter.UserDefine.Item.AdjustAfterKerf)
                {
                    _sdcManager.CutHelper.SetLastKerfEnable(_processTempData.CurrentChannel, _mainAxisType == MainAxis.Z1);
                }
                IoC.Get<KerfAndTargetPermissionChecker>().Add(KerfAndTargetPermissionType.Calibrate);

            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 检测是否需要第二次点击移回原来位置
        /// </summary>
        /// <param name="mainAxis">主轴类型</param>
        private bool CheckNeedMoveBack(MainAxis mainAxis)
        {
            if ((_sdcManager.CutHelper.CutCmdData.Count <= _sdcManager.CutHelper.CmdIndex || _sdcManager.CutHelper.CmdIndex < 0))
            {
                LogService.LogShowString($"【切割暂停】当前CmdIndex={_sdcManager.CutHelper.CmdIndex}。在是有效范围0~{_sdcManager.CutHelper.CutCmdData.Count}");
                return false;
            }
            var cutCmd = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];
            if (mainAxis == MainAxis.Z1)
            {
                if (!cutCmd.Z1Info.Enable)
                {
                    _clicknum++;
                    if (_clicknum >= 2 )
                    {
                        _clicknum = 0;
                        MoveCurrentCutLinePos(_mainAxisType, true);
                        return false;
                    }
                    LogService.LogShowString("【切割暂停】当前切割道Z1不进行实切，不进行位置移动！再次点击返回原位置");
                    return false;
                }
            }
            else
            {
                //if (_processTempData.CutMethod != CutMethod.Step)
                //{
                if (!cutCmd.Z2Info.Enable)
                {
                    if (cutCmd.IsKerfZ2Finished)
                    {
                        MoveCurrentCutLinePos(MainAxis.Z2, true);
                    }
                    else
                    {

                        _clicknum++;
                        if (_clicknum >= 2)
                        {
                            _clicknum = 0;
                            MoveCurrentCutLinePos(_mainAxisType, true);
                            return false;
                        }
                        LogService.LogShowString("【切割暂停】当前切割道Z2不进行实切，不进行位置移动！再次点击返回原位置");
                    }
                    return false;
                }
                //}
            }
            return true;
        }

        protected override string GetCurrentCamId()
        {
            return this.CameraVision.Device.Camera.Id;
        }
        #endregion

        #region Destruct Function

        #endregion

    }
}
