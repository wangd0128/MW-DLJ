using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MaxWellGeneralLog.Extension;
using MwFramework.AlarmManager;
using MwFramework.ManagerService;
using MwFramework.Procedure;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Device.BBD;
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
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ManualOperation.ViewModel
{
    /// <summary>
    /// 切割状态视图
    /// </summary>
    public class CuttingStatusViewModel : Screen, IPage, IInjectionAware, IHandle<RefreshBladeHeightEventArgs>, IHandle<InitCuttingLineCartoonEvent>
    {
        #region Private Fields

        /// <summary>
        /// 业务入口
        /// </summary>
        private SDCManager _sdcManager = null;

        private CuttingStatusViewModelParameter parameter = new CuttingStatusViewModelParameter();

        /// <summary>
        /// 流程临时数据
        /// </summary>
        private ProcessTempData _processTempData = null;

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator _eventAggregator;

        /// <summary>
        /// 继续暂停操作中
        /// </summary>
        private bool _isProcessHandling;

        private bool isModeChanging = false;
        private bool _pageEnable = true;

        #endregion

        #region Public Properties

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "CuttingStatus";

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        /// <summary>
        /// 切割动画控件
        /// </summary>
        [Inject]
        public CuttingLineViewModel CuttingLineViewModel { get; set; }

        /// <summary>
        /// 切割动画按钮控件
        /// </summary>
        [Inject]
        public CuttingLineOpenButtonViewModel CuttingLineOpenButton { get; set; }

        /// <summary>
        /// UI参数
        /// </summary>
        public CuttingStatusViewModelParameter Parameter
        {
            get => parameter;
            set { parameter = value; }
        }

        /// <summary>
        /// 刀片管理器
        /// </summary>
        public BladeManager BladeManager { get => _sdcManager.BladeManager; }

        /// <summary>
        /// 流程临时数据
        /// </summary>
        public ProcessTempData ProcessData { get => SDCManager.Instance.ProcessData; }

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

        private BladeInfoParameterItem _bladeInfoParam;

        /// <summary>
        /// 刀片信息
        /// </summary>
        public BladeInfoParameterItem BladeInfoParam
        {
            get { return _bladeInfoParam; }
            set
            {
                if (_bladeInfoParam != value)
                {
                    _bladeInfoParam = value;
                    OnPropertyChanged(nameof(BladeInfoParam));
                }
            }
        }

        private double _alignTime;
        public double AlignTime
        {
            get { return _alignTime; }
            set
            {
                if (_alignTime != value)
                {
                    _alignTime = value;
                    OnPropertyChanged(nameof(AlignTime));
                }
            }
        }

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

        /// <summary>
        /// 构造器
        /// </summary>
        /// <param name="eventAggregator">事件聚合器</param>
        public CuttingStatusViewModel(IEventAggregator eventAggregator)
        {
            _sdcManager = SDCManager.Instance;
            _processTempData = IoC.Get<ProcessTempData>();
            _eventAggregator = eventAggregator;
            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);
        }

        #region Public Methods

        /// <summary>
        /// 界面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            /*todo:后续可能有补偿值*/
            //Parameter.Z1Sensitivity = _sdcManager.DeviceManager.BBDControler.Sensor1State.SensorValue;
            //Parameter.Z2Sensitivity = _sdcManager.DeviceManager.BBDControler.Sensor2State.SensorValue;

            Parameter.CutMethod = _processTempData.CutMethod;

            //界面重新加载时，重新将相机赋值为精定位相机
            CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
            CameraVision.focusType = FocusType.Normal;
            LoadUiData();
            Register();

            PreCutStateData = ParameterManager.Instance.Parameter.PreCutParameter.PreCutState;
            BladeInfoParam = ParameterManager.Instance.Parameter.BladeInfoParameter.Item;

            SwitchMode(WorkModel.Enable);

            PopupExButtonIsOpen = true;

           
            RouterHelper.FootVM.NoShowToolBox();

            CameraVision.IsMenuVisibile = false;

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
        /// 更新切割高度
        /// </summary>
        public void UpdateCutHigh()
        {
            try
            {
                //判断当前是否开启刀片高度修改功能
                if (!_sdcManager.ParamterManager.Parameter.UserDefine.Item.CutHighChange)
                {
                    LogService.LogShowString($"修改刀片高度功能关闭，无法修改刀片高度");
                    return;
                }


                if (_processTempData.CutMethod == CutMethod.Dual)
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

                LogService.LogInfoProcess($"HEI1,{Parameter.Z1CutHigh:f5},{z1FinalHeight:f5}", "HEI1");
                LogService.LogInfoProcess($"HEI2,{Parameter.Z2CutHigh:f5},{z2FinalHeight:f5}", "HEI2");

                var cutHelper = IoC.Get<CutHelper>();
                cutHelper.UpdateZ1CutHeight(Parameter.Z1CutHighAdjust);
                cutHelper.UpdateZ2CutHeight(Parameter.Z2CutHighAdjust);

                Parameter.Z1CutHigh += Parameter.Z1CutHighAdjust;
                Parameter.Z2CutHigh += Parameter.Z2CutHighAdjust;

                LogService.LogShowString($"【切割状态】刀片高度校正，Z1调整值：{Parameter.Z1CutHighAdjust}Z2调整值：{Parameter.Z2CutHighAdjust}");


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

                var cutHelper = IoC.Get<CutHelper>();
                cutHelper.UpdateSPD(Parameter.CutSpeedAdjust);

                Parameter.CutSpeed = Parameter.CutSpeedAdjust;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 暂停/继续函数
        /// </summary>
        public async void ProcessControlAction()
        {
            if (_isProcessHandling)
            {
                return;
            }

            await TaskHelper.TaskRunWithoutToken("ProcessControlAction", () =>
            {
                ProcessControlFunc();
            });
        }

        /// <summary>
        /// 继续/暂停操作
        /// </summary>
        private void ProcessControlFunc()
        {
            //设备只要存在报警未处理则无法进行暂停继续流程动作
            var alarmManager = IoC.Get<IAlarmManager>();
            var deviceManager = DeviceManager.Instance;

            if (deviceManager.PLCControler.IsAlarm() || alarmManager.UnresolvedAlarms.Count > 0)
            {
                LogService.LogShowString("设备存在报警，请处理完报警后进行操作");
                return;
            }

            if (!deviceManager.PLCControler.IsSystemInitialized())
            {
                LogService.LogShowString("设备初始化完成状态丢失，请执行系统初始化");
                return;
            }

            if (_sdcManager.ProcessEnter.State == Models.EnumType.ProcessState.Running)
            {
                _isProcessHandling = true;

                LogService.LogShowString("设备暂停中，请等待自动切割暂停完成");

                _sdcManager.ProcessEnter.Pause();

                _sdcManager.ProcessData.LogPauseTime(true);

                _isProcessHandling = false;
            }
            else if (_sdcManager.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
            {
                if (SDCManager.Instance.ProcessEnter.IsCutPauseLoading)
                {
                    LogService.LogDebugInfo("暂停页面加载中!");
                    return;
                }
                _isProcessHandling = true;

                bool isSuccess = _sdcManager.ProcessEnter.Continue();

                _isProcessHandling = false;

                if (!isSuccess)
                {
                    return;
                }

                LogService.LogShowString("自动切割加工恢复");

                _sdcManager.ProcessData.LogPauseTime(false);
            }
        }

        /// <summary>
        /// 返回切割状态2页面
        /// </summary>
        public void CuttingStatus2Cmd()
        {
            RouterHelper.Jump(RouterHelper.CutStatus2);
        }

        public void BtnBladeInfo()
        {
            RouterHelper.Jump(RouterHelper.BladeInfo, RouterHelper.CutStatus);
        }

        /// <summary>
        /// 切割参数列表
        /// </summary>
        public void BtnCutParameter()
        {
            RouterHelper.PageNameJumpInRecipe = RouterHelper.GetSelectedPageName();
            RouterHelper.Jump(RouterHelper.RecipeInfo, RouterHelper.CutStatus);

            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.RecipeInfo));
        }

        /// <summary>
        /// 打开或关闭预切割
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnTurnOnOffPreCutClick()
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
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 更新刀高显示
        /// </summary>
        /// <param name="message">刀高显示刷新事件</param>
        public void Handle(RefreshBladeHeightEventArgs message)
        {
            if (message.Z1BladeHeight != double.NaN)
            {
                Parameter.Z1CutHigh = message.Z1BladeHeight;
            }

            if (message.Z2BladeHeight != double.NaN)
            {
                Parameter.Z2CutHigh = message.Z2BladeHeight;
            }

            Parameter.CurrentZ1CutId = message.Z1Index;
            Parameter.CurrentZ2CutId = message.Z2Index;
            Parameter.CurrentCutCount = message.CutCount;
            Parameter.CutSpeed = message.CutSpeed;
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
        #endregion

        #region Private Methods

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            //_eventAggregator.Unsubscribe(this);
            //_eventAggregator.Subscribe(this);
            _sdcManager.DeviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
            _sdcManager.DeviceManager.BBDControler.LightValueChange += BBDControler_LightValueChange;
            _sdcManager.ProcessEnter.ProcessStateChanged -= ProcessStateChanged;
            _sdcManager.ProcessEnter.ProcessStateChanged += ProcessStateChanged;

            CuttingLineOpenButton.OpenCuttingLineViewAct -= GroupHeaderDoubleClick;
            CuttingLineOpenButton.OpenCuttingLineViewAct += GroupHeaderDoubleClick;
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            //_eventAggregator.Unsubscribe(this);
            _sdcManager.DeviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
            _sdcManager.ProcessEnter.ProcessStateChanged -= ProcessStateChanged;

            CuttingLineOpenButton.OpenCuttingLineViewAct -= GroupHeaderDoubleClick;
        }

        /// <summary>
        /// 流程节点通知
        /// </summary>
        private void ProcessStateChanged(ProcedureState newState, ProcedureState oldState)
        {
            if (newState == ProcedureState.Finished)
            {
                if (_processTempData.OperationType == Models.EnumType.ProcessOpType.SingleCut)
                {
                    RouterHelper.Jump(RouterHelper.AutoCut);
                }
                else
                {
                    RouterHelper.Jump(RouterHelper.SemiAutoCut);
                }
            }
        }

        /// <summary>
        /// 加载界面部分数据
        /// </summary>
        private void LoadUiData()
        {
            if (_sdcManager.ParamterManager.Parameter.FunctionSelectParameter.Item.AlignIsWork)
            {
                /*todo: 对准得分与耗时*/
                Parameter.LowAlignScore = _processTempData.LowAngleAdjustScore;
                Parameter.AlignTime = _processTempData.AlignTime;
                AlignTime = Math.Round(_processTempData.AlignTime / 1000, 3);
                if (_processTempData.HighAngleAdjustScoreList != null)
                {
                    for (int i = 0; i < _processTempData.HighAngleAdjustScoreList.Count; i++)
                    {
                        var chAlignData = _processTempData.HighAngleAdjustScoreList[i];
                        if (chAlignData.WaferChannel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH1)
                        {
                            Parameter.CH1Score = chAlignData.Score;
                        }
                        else if (chAlignData.WaferChannel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH2)
                        {
                            Parameter.CH2Score = chAlignData.Score;
                        }
                        else if (chAlignData.WaferChannel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH3)
                        {
                            Parameter.CH3Score = chAlignData.Score;
                        }
                        else if (chAlignData.WaferChannel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH4)
                        {
                            Parameter.CH4Score = chAlignData.Score;
                        }
                    }
                }
            }
            else
            {
                Parameter.LowAlignScore = 0;
                Parameter.CH1Score = 0;
                Parameter.CH2Score = 0;
                Parameter.CH3Score = 0;
                Parameter.CH4Score = 0;
                Parameter.AlignTime = 0;
            }
        }

        /// <summary>
        ///  BBD光量值更改事件
        /// </summary>
        /// <param name="isZ1">Z1/Z2</param>
        /// <param name="value">光亮值</param>
        private void BBDControler_LightValueChange(bool isZ1, int value)
        {
            App.Current.Dispatcher.Invoke(() => {
                if (isZ1)
                {
                    Parameter.Z1Sensitivity = value / 100.0;
                    //LogManagerExtension.LogInfoWrite($"Z1:{(value / 100.0).ToString("F3")}", "BBD");
                }
                else
                {
                    Parameter.Z2Sensitivity = value / 100.0;
                    //LogManagerExtension.LogInfoWrite($"Z2:{(value / 100.0).ToString("F3")}", "BBD");
                }
            });
        }
        public void Handle(InitCuttingLineCartoonEvent message)
        {
            LogService.LogDebugInfo($"InitCuttingLine Handle");
            PopupExIsOpen = true;
            CuttingLineViewModel.InitialCartoon();
            PopupExIsOpen = false;
            PopupExButtonIsOpen = true;
        }

        /// <summary>
        /// 切割动画按钮点击事件
        /// </summary>
        private void GroupHeaderDoubleClick()
        {
            PopupExButtonIsOpen = false;
            PopupExIsOpen = !PopupExIsOpen;
            PopupExButtonIsOpen = true;

            if (PopupExIsOpen)
            {
                CuttingLineViewModel.InitialCartoon();
            }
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
                    try
                    {
                        PageEnable = false;
                        this.isModeChanging = true;
                        this.BBDDevice.SwitchModel(modelIndex, 10);
                    }
                    catch(Exception ex)
                    {
                        LogService.LogInfoException(ex);
                    }
                    finally
                    {
                        this.isModeChanging = false;
                        PageEnable = true;
                    }
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        #endregion

    }

    /// <summary>
    /// 自动切割中状态
    /// </summary>
    public class CuttingStatusViewModelParameter : PropertyChangedBase
    {
        private double z1CutHigh = 5;

        /// <summary>
        /// Z1刀高
        /// </summary>
        public double Z1CutHigh
        {
            get { return z1CutHigh; }
            set { z1CutHigh = value; NotifyOfPropertyChange(nameof(Z1CutHigh)); }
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
            set { z2CutHighAdjust = value; NotifyOfPropertyChange(nameof(Z2CutHighAdjust)); }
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

        private int currentZ1CutId = 0;

        /// <summary>
        /// Z1当前切割完成的ID
        /// </summary>
        public int CurrentZ1CutId
        {
            get { return currentZ1CutId; }
            set { currentZ1CutId = value; NotifyOfPropertyChange(nameof(CurrentZ1CutId)); }
        }

        private int currentZ2CutId = 0;

        /// <summary>
        /// Z2当前切割完成的ID
        /// </summary>
        public int CurrentZ2CutId
        {
            get { return currentZ2CutId; }
            set { currentZ2CutId = value; NotifyOfPropertyChange(nameof(CurrentZ2CutId)); }
        }

        private int currentCutCount = 0;

        /// <summary>
        /// Z1Z2共切割条数
        /// </summary>
        public int CurrentCutCount
        {
            get { return currentCutCount; }
            set { currentCutCount = value; NotifyOfPropertyChange(nameof(CurrentCutCount)); }
        }

        private double z1Sensitivity = 0;

        /// <summary>
        /// Z1光亮值
        /// </summary>
        public double Z1Sensitivity
        {
            get { return z1Sensitivity; }
            set { z1Sensitivity = value; NotifyOfPropertyChange(nameof(Z1Sensitivity)); }
        }

        private double z2Sensitivity = 0;

        /// <summary>
        /// Z2光亮值
        /// </summary>
        public double Z2Sensitivity
        {
            get { return z2Sensitivity; }
            set { z2Sensitivity = value; NotifyOfPropertyChange(nameof(Z2Sensitivity)); }
        }

        private double lowAlignScore = 0;

        /// <summary>
        /// 低倍对准得分
        /// </summary>
        public double LowAlignScore
        {
            get { return lowAlignScore; }
            set { lowAlignScore = value; NotifyOfPropertyChange(nameof(LowAlignScore)); }
        }

        private double cH1Score = 0;

        /// <summary>
        /// 高倍CH1得分
        /// </summary>
        public double CH1Score
        {
            get { return cH1Score; }
            set { cH1Score = value; NotifyOfPropertyChange(nameof(CH1Score)); }
        }

        private double cH2Score = 0;

        /// <summary>
        /// 高倍CH2得分
        /// </summary>
        public double CH2Score
        {
            get { return cH2Score; }
            set { cH2Score = value; NotifyOfPropertyChange(nameof(CH2Score)); }
        }

        private double cH3Score = 0;

        /// <summary>
        /// 高倍CH3得分
        /// </summary>
        public double CH3Score
        {
            get { return cH3Score; }
            set { cH3Score = value; NotifyOfPropertyChange(nameof(CH3Score)); }
        }

        private double cH4Score = 0;

        /// <summary>
        /// 高倍CH4得分
        /// </summary>
        public double CH4Score
        {
            get { return cH4Score; }
            set { cH4Score = value; NotifyOfPropertyChange(nameof(CH4Score)); }
        }

        private double alignTime = 0;

        /// <summary>
        /// 对准耗时
        /// </summary>
        public double AlignTime
        {
            get { return alignTime; }
            set { alignTime = value; NotifyOfPropertyChange(nameof(AlignTime)); }
        }
    }
}
