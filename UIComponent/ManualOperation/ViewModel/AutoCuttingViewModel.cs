using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Controls;
using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using Microsoft.Win32;
using MwFramework.Device;
using MwFramework.DFTComponent.DataParse;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using MXSDC2023.UIComponent.ManualOperation.Controls;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.ManualOperation.ViewModel
{
    /// <summary>
    /// 手动操作-自动切割(SingleCut)
    /// </summary>
    public class AutoCuttingViewModel : Screen, IPage, IInjectionAware, IHandle<RefreshContinousImageEventArgs>
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "AutoCutting";

        #region Private Fields

        /// <summary>
        /// 业务入口
        /// </summary>
        private SDCManager _sdcManager = null;

        private AutoCuttingViewModelParameter parameter = new AutoCuttingViewModelParameter();

        /// <summary>
        /// 设备管理
        /// </summary>
        private DeviceManager _deviceManager;

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator _eventAggregator;

        /// <summary>
        /// 指示是否进入对位界面,返回后不清除对位完成标志
        /// </summary>
        private bool isInAlignUi = false;

        /// <summary>
        /// 全自动流程启动处理中标识
        /// </summary>
        private bool _isStartTaskHandling = false;

        private double _z1CutHighAdjust = 0.0;

        private double _z2CutHighAdjust = 0.0;

        private bool _isNeedMoveToCutlineCenter = false;

        /// <summary>
        /// 禁止生成切割数据时轴移动
        /// </summary>
        private bool _isMoveBanned = false;

        #endregion

        #region properties

        /// <summary>
        /// UI参数
        /// </summary>
        public AutoCuttingViewModelParameter Parameter
        {
            get => parameter;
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
        /// 参数
        /// </summary>
        public SDCParameter SDCParameter { get => SDCManager.Instance.ParamterManager.Parameter; }

        /// <summary>
        /// 预切割
        /// </summary>
        public PreCutManager PreCutManager { get => _sdcManager.PreCutManager; }

        public ProcessTempData ProcessData { get => _sdcManager.ProcessData; }

        private PreCutState _preCutState;

        private SemiMotion _semiMotion;
        private SafeAxisMotion _safeAxisMotion;
        private ProcessTempData _processTempData;

        private bool _isCutLineMoving = false;
        private bool _isCHMoving = false;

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

        private bool _pageEnable = true;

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

        private List<int> _cutLineIndexList = new List<int>();

        /// <summary>
        /// 切割道ID集合
        /// </summary>
        public List<int> CutLineIndexList
        {
            get { return _cutLineIndexList; }
            set
            {
                if (_cutLineIndexList != value)
                {
                    _cutLineIndexList = value;
                    OnPropertyChanged(nameof(CutLineIndexList));
                }
            }
        }

        private List<EChannelType> _channelList = new List<EChannelType>();

        /// <summary>
        /// 晶圆CH集合
        /// </summary>
        public List<EChannelType> ChannelList
        {
            get { return _channelList; }
            set
            {
                if (_channelList != value)
                {
                    _channelList = value;
                    OnPropertyChanged(nameof(ChannelList));
                }
            }
        }

        private EChannelType _selectedChannel = EChannelType.CH1;

        /// <summary>
        /// 选择CH
        /// </summary>
        public EChannelType SelectedChannel
        {
            get { return _selectedChannel; }
            set
            {
                if (_selectedChannel != value)
                {
                    _selectedChannel = value;
                    OnPropertyChanged(nameof(SelectedChannel));

                    if (!_isMoveBanned)
                    {
                        GenerateCutLines(_selectedChannel);

                        GenerateCutLineList(_selectedChannel);

                        TurnToSelectedChannel();

                        MoveToMidPosClick(null, null);
                    }
                }
            }
        }

        private int _selectedIndex = -1;

        /// <summary>
        /// 选择切割道ID
        /// </summary>
        public int SelectedIndex
        {
            get { return _selectedIndex; }
            set
            {
                if (_selectedIndex != value)
                {
                    _selectedIndex = value;
                    OnPropertyChanged(nameof(SelectedIndex));

                    if (!_isMoveBanned)
                    {
                        TurnToSelectedChannel();

                        MoveToMidPosClick(null, null);
                    }
                }
            }
        }

        #region 自动切割动画弹窗相关

        private bool _popupExIsOpen = false;

        /// <summary>
        /// 和控件属性绑定
        /// </summary>
        public bool PopupExIsOpen
        {
            get { return _popupExIsOpen; }
            set
            {
                _popupExIsOpen = value;
                OnPropertyChanged(nameof(PopupExIsOpen));
            }
        }

        private bool _popupExButtonIsOpen;

        /// <summary>
        /// 窗体按钮，默认一直显示
        /// </summary>
        public bool PopupExButtonIsOpen
        {
            get { return _popupExButtonIsOpen; }
            set
            {
                _popupExButtonIsOpen = value;
                OnPropertyChanged(nameof(PopupExButtonIsOpen));
            }
        }

        private double _horOffset;
        /// <summary>
        /// 横向偏移
        /// </summary>
        public double HorOffset
        {
            get { return _horOffset; }
            set
            {
                _horOffset = value;
                OnPropertyChanged(nameof(HorOffset));
            }
        }
        private double _verOffset;
        /// <summary>
        /// 竖向偏移
        /// </summary>
        public double VerOffset
        {
            get { return _verOffset; }
            set
            {
                _verOffset = value;
                OnPropertyChanged(nameof(VerOffset));
            }

        }
        #endregion

        #endregion

        /// <summary>
        /// 构造器
        /// </summary>
        /// <param name="eventAggregator">事件聚合器</param>
        public AutoCuttingViewModel(IEventAggregator eventAggregator)
        {
            _sdcManager = SDCManager.Instance;
            _deviceManager = DeviceManager.Instance;
            _eventAggregator = eventAggregator;

            _semiMotion = IoC.Get<SemiMotion>();
            _safeAxisMotion = IoC.Get<SafeAxisMotion>();
            _processTempData = IoC.Get<ProcessTempData>();

            SDCManager.Instance.DeviceManager.PLCControler.WaferReleasedNotify -= PLCControler_WaferReleasedNotify;
            SDCManager.Instance.DeviceManager.PLCControler.WaferReleasedNotify += PLCControler_WaferReleasedNotify;
        }

        #region Public Methods

        /// <summary>
        /// 界面切入时触发事件
        /// </summary>
        /// <param name="args">传入参数</param>
        public void BeforePush(params object[] args)
        {
            _isNeedMoveToCutlineCenter = false;

            if (args.Length > 0)
            {
                if (args[0] is bool)
                {
                    _isNeedMoveToCutlineCenter = (bool)args[0];
                }
            }

            ////进入此界面时根据当前切割模式生成切割CH编号
            //GenerateCHList();

            ////根据切割数据生成
            //foreach (EChannelType channelType in ChannelList)
            //{
            //    GenerateCutLines(channelType);
            //}
        }

        /// <summary>
        /// 界面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                CameraVision.Device = _deviceManager.GetLowHighDeviceGroup(false);
                CameraVision.focusType = FocusType.Normal;

                UpdateUIData();

                /*todo:确认默认转到CH1，显示CH1*/
                /*产品要求界面加载就需要重新对位*/

                /*手动对位界面返回不清除*/
                if (!isInAlignUi)
                {
                    _sdcManager.CutHelper.SetCurrentIsAlignOk(false);
                }

                isInAlignUi = false;
                Register();

                PreCutStateData = ParameterManager.Instance.Parameter.PreCutParameter.PreCutState;

                bool isNeedReMapData = false;

                //当前处于急停中
                if (!SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggered
                    && !SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsEmergencyTriggered)
                {
                    if (_isNeedMoveToCutlineCenter)
                    {
                        CHAngleItem chAngleItem = _processTempData.CHAlignDic.Find(w => !w.IsAligned);
                        //说明对位完成
                        if (chAngleItem == null)
                        {
                            MoveToCenterCutlineTask();
                        }
                        else
                        {
                            TaskHelper.TaskRunWithoutToken("MoveToCameraFocus", () =>
                            {
                                try
                                {
                                    PageEnable = false;

                                    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(CameraVision.Device.Camera.Id, FocusType.Normal, false, false);
                                }
                                catch (Exception ex)
                                {
                                    LogService.LogInfoException(ex);
                                }
                                finally
                                {
                                    PageEnable = true;
                                }
                            });

                            isNeedReMapData = true;
                        }
                    }
                    else
                    {
                        isNeedReMapData = true;
                    }
                }
                else
                {
                    isNeedReMapData = true;
                }

                RouterHelper.FootVM.NoShowToolBox();

                //进入此界面时根据当前切割模式生成切割CH编号
                GenerateCHList();

                //根据切割数据生成
                foreach (EChannelType channelType in ChannelList)
                {
                    GenerateCutLines(channelType, false);
                }

                //数据生成完后将当前通道恢复为当前角度对应通道
                if (_sdcManager.ParamterManager.Parameter.RecipeInfoItem.CutMode != CutMode.Sub_Index)
                {
                    _processTempData.SetProcessChannel(_processTempData.UIShowChannel);
                }

                if (isNeedReMapData)
                {
                    GenerateCutLineList(_processTempData.UIShowChannel);
                }

                base.OnViewLoaded();

                //界面加载完成前不再进行属性赋值时的轴移动操作
                _isMoveBanned = false;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        public async void MoveToCenterCutlineTask()
        {
            //初始化操作低倍
            var hardwareDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
            CameraVision.Device = hardwareDevice;
            await TaskHelper.TaskRunWithoutToken("MoveToCenterCutlineTask", () =>
            {
                try
                {
                    PageEnable = false;

                    MoveToCenterCutline();
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    PageEnable = true;
                }
            });
        }

        public void MoveToCenterCutline()
        {
            IAxis xAxis = _deviceManager.GetAxisByName(AxisName.Axis_X);
            IAxis y1Axis = _deviceManager.GetAxisByName(AxisName.Axis_Y_1);
            IAxis z1Axis = _deviceManager.GetAxisByName(AxisName.Axis_Z_1);
            IAxis thetaAxis = _deviceManager.GetAxisByName(AxisName.Axis_Theta);

            var cutHelper = IoC.Get<CutHelper>();
            var cutAlignData = cutHelper.CutPosData.ChannelAlignDataList.Find(w => w.ChannelType == EChannelType.CH1);

            double culineX = cutAlignData.FirstCutlineX;
            double culineY = cutAlignData.FirstCutlineY;

            var chParameter = _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(r => r.WaferChannel == EChannelType.CH1);
            double angle = chParameter.Angle + chParameter.AngleOffset;

            _safeAxisMotion.SafeAbsoluteMove(thetaAxis, angle,false);
            _semiMotion.MoveToCameraFocusPos(_deviceManager.Camera_Hight.Id, FocusType.Normal, false, false);
            _safeAxisMotion.SafeAbsoluteMove(xAxis, culineX, false);
            _safeAxisMotion.SafeAbsoluteMove(y1Axis, culineY, false);

            thetaAxis.WaitPosition(60 * 1000);
            xAxis.WaitPosition(60 * 1000);
            y1Axis.WaitPosition(60 * 1000);
            z1Axis.WaitPosition(60 * 1000);

            //将当前切割道数据恢复为当前切割通道数据
            GenerateCutLineList(EChannelType.CH1);

            LogService.LogDebugInfo($"移动切割道位置成功({culineX:f5},{culineY:f5})");
        }

        /// <summary>
        /// 界面Unload事件
        /// </summary>
        public void ViewUnloaded()
        {
            _isMoveBanned = true;
            _isNeedMoveToCutlineCenter = false;
            this._sdcManager.ProcessEnter.WaitForSecondConfirm.Set(false);
            LogService.LogShowString("设备运转正常", false);
            this._sdcManager.ProcessEnter.WaitForSecondConfirm.Reset();

            Disregister();
        }

        /// <summary>
        /// 偏移后方
        /// </summary>
        public void RearOffsetCommand()
        {
            Parameter.CutOffset = Math.Abs(Parameter.CutOffset) * (-1);
        }

        /// <summary>
        /// 偏移前方
        /// </summary>
        public void FrontOffsetCommand()
        {
            Parameter.CutOffset = Math.Abs(Parameter.CutOffset);
        }

        /// <summary>
        /// 更新切割高度
        /// </summary>
        public void UpdateCutHigh()
        {
            try
            {
                if (Parameter.CutMethod == CutMethod.Dual)
                {
                    if (Parameter.Z1CutHighAdjust != Parameter.Z2CutHighAdjust)
                    {
                        LogService.LogShowString("修改刀片高度失败，Daul 模式下，Z1刀片高度和Z2刀片高度必须一致！");
                        return;
                    }
                }

                //对当前修正值进行判定
                double z1FinalHeight = Parameter.Z1CutHigh + Parameter.Z1CutHighAdjust;
                double z2FinalHeight = Parameter.Z2CutHigh + Parameter.Z2CutHighAdjust;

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

                LogService.LogDebugInfo($"切割中Z1刀高修正,{Parameter.Z1CutHigh}->{z1FinalHeight}.");
                LogService.LogDebugInfo($"切割中Z2刀高修正,{Parameter.Z2CutHigh}->{z2FinalHeight}.");

                LogService.LogInfoProcess($"HEI1,{Parameter.Z1CutHigh:f5},{z1FinalHeight:f5}", "HEI1");
                LogService.LogInfoProcess($"HEI2,{Parameter.Z2CutHigh:f5},{z2FinalHeight:f5}", "HEI2");

                Parameter.Z1CutHigh += Parameter.Z1CutHighAdjust;
                Parameter.Z2CutHigh += Parameter.Z2CutHighAdjust;

                LogService.LogShowString($"【自动切割 (2.4)】刀片高度校正，Z1调整值：{Parameter.Z1CutHighAdjust}Z2调整值：{Parameter.Z2CutHighAdjust}");

            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 更新切割速度
        /// </summary>
        public void UpdateCutSpeed()
        {
            try
            {
                //判断当前是否开启刀片切割速度修改功能
                if (!SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item.CutSpeedChange)
                {
                    LogService.LogShowString($"修改切割速度功能关闭，无法修改切割速度");
                    return;
                }
                LogService.LogInfoProcess($"SPD,{Parameter.CutSpeed:f5},{Parameter.CutSpeedAdjust:f5}", "SPD");
                Parameter.CutSpeed = Parameter.CutSpeedAdjust;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 光量
        /// </summary>
        public void LightAdjustmentCmd()
        {
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, FocusType.Normal);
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

            RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVision.Device, false, FocusType.Normal);
        }

        /// <summary>
        /// 手动对准
        /// </summary>
        public void ManualAlignmentCmd()
        {
            isInAlignUi = true;

            Parameter.CutOffset = 0;

            RouterHelper.Jump(RouterHelper.ManualAlignment, RouterHelper.AutoCut);
        }

        /// <summary>
        /// 切割参数
        /// </summary>
        public void RecipeCmd()
        {
            RouterHelper.PageNameJumpInRecipe = RouterHelper.GetSelectedPageName();
            RouterHelper.Jump(RouterHelper.RecipeInfo, RouterHelper.AutoCut);

            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.RecipeInfo));
        }

        /// <summary>
        /// 重新开始切割
        /// </summary>
        public void CuttingStatusCmd()
        {
            if (_isStartTaskHandling)
            {
                if (SDCManager.Instance.ProcessEnter.WaitForSecondConfirm.IsAlive)
                {
                    if (!SDCManager.Instance.ProcessEnter.WaitForSecondConfirm.WaitOne(0, out _))
                    {
                        //此时认为流程处于二次处理确认过程中
                        SDCManager.Instance.ProcessEnter.WaitForSecondConfirm.Set(true);

                        return;
                    }
                }
                else
                {
                    return;
                }
            }

            TaskHelper.TaskRunWithoutToken("StartAutoCut", () =>
            {
                _isStartTaskHandling = true;

                _sdcManager.ProcessEnter.WaitForSecondConfirm.Reset();

                if (!_sdcManager.DeviceManager.PLCControler.IsLoadDoorClosed())
                {
                    LogService.LogShowString("上料门未锁定，请检查上料门状态");

                    _isStartTaskHandling = false;

                    return;
                }

                if (Check(false))
                {
                    if (_sdcManager.ProcessEnter.StartManualFullCut(_sdcManager.ParamterManager.Parameter.RecipeInfoItem, _sdcManager.ParamterManager.Parameter.AlignInfoItem, _sdcManager.ParamterManager.Parameter.Sub_IndexItem, Parameter, false))
                    {
                        RouterHelper.Jump(RouterHelper.CutStatus);
                    }
                }

                _isStartTaskHandling = false;
            });
        }

        /// <summary>
        /// 继续切割
        /// </summary>
        public void ContinueCutCmd()
        {
            if (_isStartTaskHandling)
            {
                if (SDCManager.Instance.ProcessEnter.WaitForSecondConfirm.IsAlive)
                {
                    if (!SDCManager.Instance.ProcessEnter.WaitForSecondConfirm.WaitOne(0, out _))
                    {
                        //此时认为流程处于二次处理确认过程中
                        SDCManager.Instance.ProcessEnter.WaitForSecondConfirm.Set(true);

                        return;
                    }
                }
                else
                {
                    return;
                }
            }

            TaskHelper.TaskRunWithoutToken("ContinueAutoCut", () =>
            {
                _isStartTaskHandling = true;

                try
                {
                    SDCManager.Instance.ProcessEnter.WaitForSecondConfirm.Reset();

                    if (!_sdcManager.DeviceManager.PLCControler.IsLoadDoorClosed())
                    {
                        LogService.LogShowString("上料门未锁定，请检查上料门状态");

                        _isStartTaskHandling = false;

                        return;
                    }

                    if (Check(true))
                    {
                        var from = IoC.Get<ProcessTempData>().OperationType == ProcessOpType.SingleCut ? "ResumeCut" : "Start";
                        if (_sdcManager.ProcessEnter.StartManualFullCut(_sdcManager.ParamterManager.Parameter.RecipeInfoItem, _sdcManager.ParamterManager.Parameter.AlignInfoItem, _sdcManager.ParamterManager.Parameter.Sub_IndexItem, Parameter, true, from))
                        {
                            RouterHelper.Jump(RouterHelper.CutStatus);
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isStartTaskHandling = false;
                }
            });
        }

        /// <summary>
        /// 打开或关闭预切割
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnTurnOnOffPreCutClick(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!PreCutManager.IsRunning)
                {
                    SDCManager.Instance.CutHelper.StartPreCut();
                }
                else
                {
                    SDCManager.Instance.CutHelper.StopPreCut();
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 自动对准
        /// </summary>
        public void AutoAlignmentCmd()
        {
            //判断参数设置内对准功能是否开启
            if (!SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.AlignIsWork)
            {
                LogService.LogShowString("参数设置-功能选择-对准功能未开启，无法进行自动对准");
                return;
            }

            if (Check(true))
            {
                if (_sdcManager.ProcessEnter.StartAlign())
                {
                    Parameter.CutOffset = 0;

                    //切入自动对准界面
                    isInAlignUi = true;
                    RouterHelper.Jump(RouterHelper.AutoAlignVision, RouterHelper.AutoCut, true);
                }
            }
        }

        /// <summary>
        /// 返回
        /// </summary>
        public void GoBack()
        {
            this._sdcManager.ProcessEnter.WaitForSecondConfirm.Set(false);
            LogService.LogShowString("设备运转正常", false);
            this._sdcManager.ProcessEnter.WaitForSecondConfirm.Reset();
            RouterHelper.Jump(RouterHelper.ManualOperationHome);
        }

        /// <summary>
        /// 自动对准刷新界面显示
        /// </summary>
        /// <param name="message">相机切换信息</param>
        public void Handle(RefreshContinousImageEventArgs message)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                CameraVision.Device = SDCManager.Instance.DeviceManager.GroupService.Devices.Find(w => w.Camera.Id == message.CameraId);
            });
        }

        /// <summary>
        /// 移动至切割起始位置
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件对象</param>
        public void MoveToStartPosClick(object sender, RoutedEventArgs e)
        {
            TaskHelper.TaskRunWithoutToken("MoveToStartPos", () =>
             {
                 try
                 {
                     PageEnable = false;

                     var cutLine = _sdcManager.CutHelper.GetCutLineItem(SelectedChannel, _selectedIndex - 1);

                     if (cutLine is null)
                     {
                         LogService.LogShowString($"【自动切割】获取切割位置异常！");
                         return;
                     }

                     IAxis axisX = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_X);
                     IAxis axisY = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

                     double cutStartX = cutLine.CutStartX - SDCManager.Instance.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1;
                     
                     TurnToSelectedChannel();
                     
                     SDCManager.Instance.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, cutStartX, false);
                     SDCManager.Instance.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, cutLine.GetVisionY(true), false);

                     SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(CameraVision.Device.Camera.Id, FocusType.Normal, false, true);

                     axisX.WaitPosition();
                     axisY.WaitPosition();
                 }
                 catch (Exception ex)
                 {
                     LogService.LogInfoException(ex);
                 }
                 finally
                 {
                     PageEnable = true;
                 }
             });
        }

        /// <summary>
        /// 移动至切割中点位置
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件对象</param>
        public void MoveToMidPosClick(object sender, RoutedEventArgs e)
        {
            if (SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggered
                || SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsEmergencyTriggered)
            {
                return;
            }

            TaskHelper.TaskRunWithoutToken("MoveToMidPos", () =>
            {
                try
                {
                    PageEnable = false;
                    _isCutLineMoving = true;

                    var cutLine = _sdcManager.CutHelper.GetCutLineItem(SelectedChannel, _selectedIndex - 1);

                    if (cutLine is null)
                    {
                        LogService.LogShowString($"【自动切割】获取切割位置异常！");
                        return;
                    }

                    IAxis axisX = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_X);
                    IAxis axisY = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

                    double midPos = (cutLine.CutStartX + cutLine.CutEndX) / 2 - SDCManager.Instance.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1;

                    TurnToSelectedChannel();

                    SDCManager.Instance.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, midPos, false);
                    SDCManager.Instance.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, cutLine.GetVisionY(true), false);

                    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(CameraVision.Device.Camera.Id, FocusType.Normal, false, true);

                    axisX.WaitPosition();
                    axisY.WaitPosition();
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isCutLineMoving = false;

                    if(!_isCHMoving)
                    {
                        PageEnable = true;
                    }
                }
            });
        }

        /// <summary>
        /// 移动至切割终点位置
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件对象</param>
        public void MoveToEndPosClick(object sender, RoutedEventArgs e)
        {
            TaskHelper.TaskRunWithoutToken("MoveToEndPos", () =>
            {
                try
                {
                    PageEnable = false;

                    var cutLine = _sdcManager.CutHelper.GetCutLineItem(SelectedChannel, _selectedIndex - 1);

                    if (cutLine is null)
                    {
                        LogService.LogShowString($"【自动切割】获取切割位置异常！");
                        return;
                    }

                    IAxis axisX = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_X);
                    IAxis axisY = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

                    double cutEndX = cutLine.CutEndX - SDCManager.Instance.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1;

                    TurnToSelectedChannel();

                    SDCManager.Instance.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, cutEndX, false);
                    SDCManager.Instance.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, cutLine.GetVisionY(true), false);

                    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(CameraVision.Device.Camera.Id, FocusType.Normal, false, true);

                    axisX.WaitPosition();
                    axisY.WaitPosition();
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    PageEnable = true;
                }
            });
        }
        #endregion

        #region Private Methods

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            _eventAggregator.Unsubscribe(this);
        }

        /// <summary>
        /// UI显示数据需要更新
        /// </summary>
        private void UpdateUIData()
        {
            if (Parameter != null)
            {
                /*todo:存在上次未切割完成情况下,需要显示上次切割数据*/
                var recipeinfoitem = _sdcManager.ParamterManager.Parameter.RecipeInfoItem;
                Parameter.CutSpeed = recipeinfoitem.CutSpeed;
                Parameter.Z1CutHigh = recipeinfoitem.DownLengthZ1;
                Parameter.Z2CutHigh = recipeinfoitem.DownLengthZ2;
                Parameter.CutMethod = recipeinfoitem.CutMethod;
            }
        }

        /// <summary>
        /// 流程运行状态检查
        /// </summary>
        /// <param name="isContinueCutting">继续切割?</param>
        /// <returns>能否运行？</returns>
        private bool Check(bool isContinueCutting)
        {
            /*todo:subindex的判断有区别（数据源）*/
            /*todo:重新开始切割前必须确认产品已经完成手动对位和自动对位*/
            var recipeInfoItem = _sdcManager.ParamterManager.Parameter.RecipeInfoItem;
            var functionSelectParameter = _sdcManager.ParamterManager.Parameter.FunctionSelectParameter;

            if (!functionSelectParameter.Item.CutIsWork)
            {
                LogService.LogShowString("当前切割未启用!");
                return false;
            }

            /*仅重新切割需要进入的判断*/
            if (!isContinueCutting)
            {
                if (functionSelectParameter.Item.AlignIsWork)
                {
                    if (!_sdcManager.CutHelper.IsCurrentAlignOk())
                    {
                        LogService.LogShowString("切割前请先进行对位!");
                        return false;
                    }
                }
                else
                {
                    if (MaxwellControl.Controls.MessageBox.Show("是否进行光片切割？", "请确认切割状态！", "提示", MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
                    {
                        return false;
                    }
                    else
                    {
                        RefreshAlignData();
                    }
                }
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

            if (recipeInfoItem.CutMethod != CutMethod.Z1 && !functionSelectParameter.Item.Axis_Main_2IsWork)
            {
                LogService.LogShowString("主轴2状态未开启");
                return false;
            }

            if (recipeInfoItem.CutMethod != CutMethod.Z2 && !functionSelectParameter.Item.Axis_Main_1IsWork)
            {
                LogService.LogShowString("主轴1状态未开启");
                return false;
            }

            if (!_deviceManager.PLCControler.IsSystemInitialized())
            {
                LogService.LogShowString("系统未初始化");
                return false;
            }

            if (_sdcManager.ProcessEnter.State != ProcessState.Stop)
            {
                LogService.LogShowString("流程未结束，请勿重新启动");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Inject注入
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
        /// 不启用对准时以默认值更新数据
        /// </summary>
        private void RefreshAlignData()
        {
            //获取台盘中心作为晶圆中心 晶圆中心作为切割位置
            Point waferCenter = Algorithm.Instance.GetPlateRotateCenterRealPos();

            if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.CutMode == CutMode.A || SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.CutMode == CutMode.A_UP)
            {
                foreach (var item in SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList)
                {
                    if (item.WaferChannel == EChannelType.CH1)
                    {
                        item.AngleOffset = 0 - item.Angle;
                    }
                    else if (item.WaferChannel == EChannelType.CH2)
                    {
                        item.AngleOffset = 90 - item.Angle;
                    }

                    SDCManager.Instance.SetCHFirstPos(item.WaferChannel, new Point(waferCenter.X, waferCenter.Y), true);
                }
            }
            else
            {
                foreach (var item in SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList)
                {
                    item.AngleOffset = 0;
                    var indexCHParameter = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic()[item.WaferChannel];

                    if (indexCHParameter != null)
                    {
                        item.AngleOffset = indexCHParameter.ThetaValue - item.Angle;
                    }

                    SDCManager.Instance.SetCHFirstPos(item.WaferChannel, new Point(waferCenter.X, waferCenter.Y), true);
                }
            }

            SDCManager.Instance.ProcessData.SetLowCalibOffset(0, 0);

            //更新配方内数据 修正完角度后需保存
            var paramList = IoC.Get<IParameterManager>() as IParamList;
            paramList.Write(SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem);
        }

        /// <summary>
        /// 生成切割数据
        /// </summary>
        /// <param name="channel">切割通道</param>
        private void GenerateCutLineList(EChannelType channel)
        {
            try
            {
                var cutLine = SDCManager.Instance.CutHelper.CutPosData.ChannelDataDicLst.Find(i => i.ChannelType.Equals(channel));

                if (cutLine == null)
                {
                    LogService.LogShowString($"当前面:{channel.ToString()}无有效数据，请先执行对准");
                    return;
                }

                List<CutLineItem> cutLineItemList = SDCManager.Instance.CutHelper.CutPosData.GetCHCutlineData(channel).Cutlines;
                List<int> cutLineIndexList = new List<int>();

                foreach (CutLineItem cutLineItem in cutLineItemList)
                {
                    cutLineIndexList.Add(cutLineItem.Id + 1);
                }

                CutLineIndexList = cutLineIndexList;
            }
            catch(Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 利用现有对位数据生成切割数据
        /// </summary>
        private void GenerateCutLines(EChannelType currentCH, bool isGenerateCutLineList = true)
        {
            EChannelType currentChannel = _processTempData.CurrentChannel;

            try
            {
                //判定是否需要重新生成切割数据
                if (_sdcManager.CutHelper.CanReGenerateCutline(currentCH))
                {
                    double productDiameter = 300;
                    if (_sdcManager.ParamterManager.Parameter.RecipeInfoItem.WaferShape == WaferShape.Round)
                    {
                        // 圆形模式直接将圆形直径赋值
                        productDiameter = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.ODiameter;
                    }
                    else if (_sdcManager.ParamterManager.Parameter.RecipeInfoItem.WaferShape == WaferShape.Rectangle)
                    {
                        // 方形加工物 要区分是CH1还是CH2 赋值不同的直径
                        if (currentCH == EChannelType.CH1)
                        {
                            productDiameter = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.SquareCH1;
                        }
                        else if (currentCH == EChannelType.CH2)
                        {
                            productDiameter = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.SquareCH2;
                        }
                    }

                    _sdcManager.ProcessEnter.SetManualFullData(_sdcManager.ParamterManager.Parameter.RecipeInfoItem, _sdcManager.ParamterManager.Parameter.AlignInfoItem, _sdcManager.ParamterManager.Parameter.Sub_IndexItem, Parameter, false);

                    GenerateCutLine generateCutLine = new GenerateCutLine();

                    _processTempData.SetProcessChannel(currentCH);

                    //判断当前对位是否启用
                    if (!_sdcManager.ParamterManager.Parameter.FunctionSelectParameter.Item.AlignIsWork)
                    {
                        generateCutLine.SetInput(new GenerateInput(CutActionType.AutoCut, currentCH, Algorithm.Instance.GetPlateRotateCenterRealPos(), Algorithm.Instance.GetPlateRotateCenterRealPos(),
                            productDiameter, Parameter.CutOffset, _sdcManager.ParamterManager.Parameter.RecipeInfoItem.WaferShape));
                    }
                    else
                    {
                        generateCutLine.SetInput(new GenerateInput(CutActionType.AutoCut, currentCH, _processTempData.FirstCutLinePoint, Algorithm.Instance.GetPlateRotateCenterRealPos(),
                            productDiameter, Parameter.CutOffset, _sdcManager.ParamterManager.Parameter.RecipeInfoItem.WaferShape));
                    }

                    generateCutLine.Do();
                }

                if (isGenerateCutLineList)
                {
                    GenerateCutLineList(currentCH);

                    _isMoveBanned = true;

                    if (CutLineIndexList != null && CutLineIndexList.Count != 0)
                    {
                        if (!CutLineIndexList.Contains(SelectedIndex))
                        {
                            SelectedIndex = _cutLineIndexList[0];
                        }
                    }

                    _isMoveBanned = false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                _processTempData.SetProcessChannel(currentChannel);
            }
        }

        /// <summary>
        /// 生成通道集合
        /// </summary>
        private void GenerateCHList()
        {
            List<EChannelType> channelList = new List<EChannelType>();

            if (_sdcManager.ParamterManager.Parameter.RecipeInfoItem.CutMode != CutMode.Sub_Index)
            {
                channelList.Add(EChannelType.CH1);
                channelList.Add(EChannelType.CH2);

                ChannelList = channelList;
            }
            else
            {
                var indexStrArray = _sdcManager.ParamterManager.Parameter.Sub_IndexItem.ChOrder.ToString().ToCharArray();
                var subIndexCHParam = _sdcManager.ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic();

                foreach (char index in indexStrArray)
                {
                    if (int.TryParse(index.ToString(), out int channelInt))
                    {
                        EChannelType channel = (EChannelType)(channelInt - 1);

                        if (subIndexCHParam.ContainsKey(channel))
                        {
                            if (subIndexCHParam[channel].EnableCH)
                            {
                                channelList.Add(channel);
                            }
                        }
                    }
                }

                ChannelList = channelList;
            }
        }

        private void TurnToSelectedChannel()
        {
            if (SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggered
                || SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsEmergencyTriggered)
            {
                return;
            }

            TaskHelper.TaskRunWithoutToken("TurnToSelectChannel", () =>
             {
                 try
                 {
                     PageEnable = false;
                     _isCHMoving = true;

                     //获取当前面角度
                     var item = _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(w => w.WaferChannel == _selectedChannel);

                     if (item != null)
                     {
                         if (_sdcManager.ParamterManager.Parameter.FunctionSelectParameter.Item.AlignIsWork)
                         {
                             double angle = item.Angle + item.AngleOffset;
                             IAxis axisTheta = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Theta);

                             _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisTheta, angle, true);
                         }
                         else
                         {
                             double angle = item.Angle + item.AngleOffset;

                             if (_selectedChannel == EChannelType.CH1)
                             {
                                 angle = 0;
                             }
                             else if (_selectedChannel == EChannelType.CH2)
                             {
                                 angle = 90;
                             }
                             else if (_selectedChannel == EChannelType.CH3)
                             {
                                 var subIndexCHParam = _sdcManager.ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic();

                                 angle = subIndexCHParam[EChannelType.CH3].BindingCH == "CH1" ? 0 : 90;
                             }
                             else if (_selectedChannel == EChannelType.CH4)
                             {
                                 var subIndexCHParam = _sdcManager.ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic();

                                 angle = subIndexCHParam[EChannelType.CH4].BindingCH == "CH1" ? 0 : 90;
                             }

                             IAxis axisTheta = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Theta);

                             _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisTheta, angle, true);
                         }
                     }
                 }
                 catch (Exception ex)
                 {
                     LogService.LogInfoException(ex);
                 }
                 finally
                 {
                     _isCHMoving = false;

                     if (!_isCutLineMoving)
                     {
                         PageEnable = true;
                     }
                 }
             });
        }

        /// <summary>
        /// 移动至指定的切割道处
        /// </summary>
        private void MoveToSelectLine()
        {

        }

        /// <summary>
        /// 晶圆真空解除
        /// </summary>
        private void PLCControler_WaferReleasedNotify()
        {
            Parameter.CutOffset = 0;
        }

        #endregion

        #region Destruct Methods

        /// <summary>
        /// Destruct Methods
        /// </summary>
        ~AutoCuttingViewModel()
        {
            SDCManager.Instance.DeviceManager.PLCControler.WaferReleasedNotify -= PLCControler_WaferReleasedNotify;
        }

        #endregion
    }

    /// <summary>
    /// 自动切割UI参数
    /// </summary>
    public class AutoCuttingViewModelParameter : PropertyChangedBase
    {
        private EChannelType channelType = EChannelType.CH1;

        /// <summary>
        /// 自动切割界面的通道(实时更新,仅显示)
        /// </summary>
        public EChannelType ChannelType
        {
            get => channelType;
            set
            {
                channelType = value;
                NotifyOfPropertyChange(nameof(ChannelType));
            }
        }

        [NonSerialized]
        private double z1CutHigh = 5;

        /// <summary>
        /// Z1刀高
        /// </summary>
        public double Z1CutHigh
        {
            get => z1CutHigh;
            set
            {
                z1CutHigh = value;
                NotifyOfPropertyChange(nameof(z1CutHigh));
            }
        }

        private double z2CutHigh = 5;

        /// <summary>
        /// Z2刀高
        /// </summary>
        public double Z2CutHigh
        {
            get { return z2CutHigh; }
            set { z2CutHigh = value; NotifyOfPropertyChange(nameof(Z2CutHigh)); }
        }

        private double cutSpeed = 20;

        /// <summary>
        /// 切割速度
        /// </summary>
        public double CutSpeed
        {
            get { return cutSpeed; }
            set { cutSpeed = value; NotifyOfPropertyChange(nameof(CutSpeed)); }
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

        private double z1CutHighAdjust = 0;

        /// <summary>
        /// Z1刀高修正值
        /// </summary>
        public double Z1CutHighAdjust
        {
            get
            {
                return z1CutHighAdjust;
            }

            set
            {
                z1CutHighAdjust = value;
                NotifyOfPropertyChange(nameof(Z1CutHighAdjust));

                if (CutMethod == CutMethod.Dual)
                {
                    Z2CutHighAdjust = z1CutHighAdjust;
                }
            }
        }

        private double z2CutHighAdjust = 0;

        /// <summary>
        /// Z2刀高修正值
        /// </summary>
        public double Z2CutHighAdjust
        {
            get { return z2CutHighAdjust; }
            set { z2CutHighAdjust = value; NotifyOfPropertyChange(nameof(z2CutHighAdjust)); }
        }

        private double cutSpeedAdjust = 10;

        /// <summary>
        /// 切割速度修正值
        /// </summary>
        public double CutSpeedAdjust
        {
            get { return cutSpeedAdjust; }
            set { cutSpeedAdjust = value; NotifyOfPropertyChange(nameof(CutSpeedAdjust)); }
        }

        private double cutoffset = 0;

        /// <summary>
        /// 切割偏移值
        /// </summary>
        public double CutOffset
        {
            get { return cutoffset; }
            set { cutoffset = value; NotifyOfPropertyChange(nameof(CutOffset)); }
        }
    }
}
