using Maxwell.SemiFramework.Controls.Models;
using Maxwell.SemiFramework.Data.SemiTermDef;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Events;
using MaxwellFramework.Core.Interfaces;
using MwFramework.AlarmManager;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Device.BBD;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.PublishEvent;
using MXSDC2023.UIComponent.AutoOperation.View;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using MXSDC2023.UIComponent.ManualOperation.Controls;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Emit;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.AutoOperation.ViewModel
{
    /// <summary>
    /// 全自动切割界面
    /// </summary>
    public class AutoCutStartUpViewModel :
        Screen, IPage, IHandle<WaferLineInfoUpdateEventArgs>, IHandle<RefreshBladeHeightEventArgs>, IHandle<RefreshBladeInfoEventArgs>, IHandle<LoginStatusChanged>
    {
        #region Properties

        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "AutoCutStartUpView";

        /// <summary>
        /// 图像结果显示
        /// </summary>
        [Inject]
        public VisionPanelViewModel VisionPanelViewModel { get; set; }

        /// <summary>
        /// 料盒状态显示辅助类
        /// </summary>
        [Inject]
        public CassetteStatusRefreshHelper CassetteStatusRefreshHelper { get; set; }

        /// <summary>
        /// 切割动画控件
        /// </summary>
        [Inject]
        public CuttingLineViewModel CuttingLineVM { get; set; }

        /// <summary>
        /// 主轴相关状态监控
        /// </summary>
        public SpindleControler SpindleControler { get; set; }

        /// <summary>
        /// 临时生效数据
        /// </summary>
        public ProcessTempData ProcessTempData
        {
            get => _temporaryValidData;
            set
            {
                if (_temporaryValidData != value)
                {
                    _temporaryValidData = value;
                    OnPropertyChanged(nameof(ProcessTempData));
                }
            }
        }

        /// <summary>
        /// BBD硬件
        /// </summary>
        public Sodron_BBDDevice BBDDevice { get { return SDCManager.Instance.DeviceManager.BBDControler; } }


        private PreCutState _preCutState;

        /// <summary>
        /// 预切割参数
        /// </summary>
        public PreCutState PreCutState
        {
            get { return _preCutState; }
            set
            {
                if (_preCutState != value)
                {
                    _preCutState = value;
                    OnPropertyChanged(nameof(PreCutState));
                }
            }
        }

        /// <summary>
        /// 预切割启用状态变量
        /// </summary>
        public bool IsPreCutUsed
        {
            get { return _isPreCutUsed; }
            set
            {
                if (_isPreCutUsed != value)
                {
                    _isPreCutUsed = value;
                    OnPropertyChanged(nameof(IsPreCutUsed));
                }
            }
        }

        private double z1Sensitivity;

        /// <summary>
        /// Z1灵敏度
        /// </summary>
        public double Z1Sensitivity
        {
            get { return z1Sensitivity; }
            set { z1Sensitivity = value; NotifyOfPropertyChange(nameof(Z1Sensitivity)); }
        }

        private double z2Sensitivity;

        /// <summary>
        /// Z2灵敏度
        /// </summary>
        public double Z2Sensitivity
        {
            get { return z2Sensitivity; }
            set { z2Sensitivity = value; NotifyOfPropertyChange(nameof(Z2Sensitivity)); }
        }

        /// <summary>
        /// 刀高校正值Z1
        /// </summary>
        public double Z1HeightAdjustValue
        {
            get { return _z1HeightAdjustValue; }
            set
            {
                if (_z1HeightAdjustValue != value)
                {
                    _z1HeightAdjustValue = value;
                    OnPropertyChanged(nameof(Z1HeightAdjustValue));

                    if (CutMethod == CutMethod.Dual)
                    {
                        Z2HeightAdjustValue = _z1HeightAdjustValue;
                    }
                }
            }
        }

        /// <summary>
        /// 刀高校正值Z2
        /// </summary>
        public double Z2HeightAdjustValue
        {
            get { return _z2HeightAdjustValue; }
            set
            {
                if (_z2HeightAdjustValue != value)
                {
                    _z2HeightAdjustValue = value;
                    OnPropertyChanged(nameof(Z2HeightAdjustValue));
                }
            }
        }

        /// <summary>
        /// 进给速度更新值
        /// </summary>
        public double FeedSpeedAdjustValue
        {
            get { return _feedSpeedAdjustValue; }
            set
            {
                if (_feedSpeedAdjustValue != value)
                {
                    _feedSpeedAdjustValue = value;
                    OnPropertyChanged(nameof(FeedSpeedAdjustValue));
                }
            }
        }

        /// <summary>
        /// Z1切割行
        /// </summary>
        public int Z1CutlineIndex
        {
            get { return _z1CutlineIndex; }
            set
            {
                if (_z1CutlineIndex != value)
                {
                    _z1CutlineIndex = value;
                    OnPropertyChanged(nameof(Z1CutlineIndex));
                }
            }
        }

        /// <summary>
        /// Z2切割行
        /// </summary>
        public int Z2CutlineIndex
        {
            get { return _z2CutlineIndex; }
            set
            {
                if (_z2CutlineIndex != value)
                {
                    _z2CutlineIndex = value;
                    OnPropertyChanged(nameof(Z2CutlineIndex));
                }
            }
        }

        /// <summary>
        /// Z1刀高
        /// </summary>
        public double Z1BladeHeight
        {
            get { return _z1BladeHeight; }
            set
            {
                if (_z1BladeHeight != value)
                {
                    _z1BladeHeight = value;
                    OnPropertyChanged(nameof(Z1BladeHeight));
                }
            }
        }

        /// <summary>
        /// Z2刀高
        /// </summary>
        public double Z2BladeHeight
        {
            get { return _z2BladeHeight; }
            set
            {
                if (_z2BladeHeight != value)
                {
                    _z2BladeHeight = value;
                    OnPropertyChanged(nameof(Z2BladeHeight));
                }
            }
        }

        /// <summary>
        /// 进刀速度
        /// </summary>
        public double CutSpeed
        {
            get => _cutSpeed;
            set
            {
                if (_cutSpeed != value)
                {
                    _cutSpeed = value;
                    OnPropertyChanged(nameof(CutSpeed));
                }
            }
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

        #endregion

        #region Fields

        private CutHelper _cutHelper;
        private bool _isPreCutUsed;
        private double _z1HeightAdjustValue;
        private double _z2HeightAdjustValue;
        private double _feedSpeedAdjustValue;
        private int _z1CutlineIndex;
        private int _z2CutlineIndex;
        private double _z1BladeHeight;
        private double _z2BladeHeight;
        private double _cutSpeed;
        private BladeInfoParameterItem _bladeInfoItem;
        private IEventAggregator _eventAggregator;
        private ProcessTempData _temporaryValidData; //临时生效数据
        private bool _isProcessHandling = false;
        private bool _isInitialLoad = false;
        private CutMethod _cutMethod = CutMethod.Dual;

        /// <summary>
        /// 切割轴
        /// </summary>
        private IAxis _axisX;

        /// <summary>
        /// 硬件对象
        /// </summary>
        private DeviceManager deviceManager = null;

        private bool isModeChanging = false;
        private bool _pageEnable = true;

        #endregion

        #region initialize function

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="temporaryValidData">加工数据</param>
        /// /// <param name="eventAggregator">事件聚合器</param>
        public AutoCutStartUpViewModel(ProcessTempData temporaryValidData, IEventAggregator eventAggregator)
        {
            deviceManager = DeviceManager.Instance;
            _temporaryValidData = temporaryValidData;
            _eventAggregator = eventAggregator;
            _cutHelper = IoC.Get<CutHelper>();

            SpindleControler = SDCManager.Instance.DeviceManager.SpindleControler;

            _axisX = SDCManager.Instance.DeviceManager.GetAxisByName(BLL.DeviceOperator.AxisName.Axis_X);

            //在此界面生命周期内保持对事件的监控刷新
            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);
        }

        #endregion

        #region public function

        /// <summary>
        /// 界面Load
        /// </summary>
        protected override void OnViewLoaded()
        {
            CimService.AutoContinueEvent -= CimService_AutoContinueEvent;
            CimService.AutoContinueEvent += CimService_AutoContinueEvent;

            CimService.AutoPauseEvent -= CimService_AutoPauseEvent;
            CimService.AutoPauseEvent += CimService_AutoPauseEvent;
            //加载配方中预切割启用

            //界面加载时加载BladeInfo
            BladeInfoParameter bladeInfoParameter = SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter;
            BladeInfoItem = bladeInfoParameter.Item;

            Z1CutlineIndex = _cutHelper.Z1CutLineCount;
            Z2CutlineIndex = _cutHelper.Z2CutLineCount;

            //Z1HeightAdjustValue = _temporaryValidData.Z1HeightOffset;
            //Z2HeightAdjustValue = _temporaryValidData.Z2HeightOffset;
            FeedSpeedAdjustValue = _temporaryValidData.CutSpeedValue;

            Z1BladeHeight = _temporaryValidData.Z1Height;
            Z2BladeHeight = _temporaryValidData.Z2Height;

            CutMethod = _temporaryValidData.CutMethod;

            //Z1Sensitivity = deviceManager.BBDControler.Sensor1State.SensorValue;
            //Z2Sensitivity = deviceManager.BBDControler.Sensor2State.SensorValue;

            CutSpeed = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.CutSpeed;

            CassetteStatusRefreshHelper.AttachStatusMonitor();

            //SDCManager.Instance.ProcessEnter.FullProcessStateChanged -= ProcessEnter_FullProcessStateChanged;
            //SDCManager.Instance.ProcessEnter.FullProcessStateChanged += ProcessEnter_FullProcessStateChanged;

            PreCutState = SDCManager.Instance.ParamterManager.Parameter.PreCutParameter.PreCutState;

            deviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
            deviceManager.BBDControler.LightValueChange += BBDControler_LightValueChange;

            SwitchMode(WorkModel.Enable);

            CuttingLineVM.InitialCartoon();


            RouterHelper.FootVM.NoShowToolBox();

            base.OnViewLoaded();
        }

        private bool CimService_AutoPauseEvent()
        {
            if (SDCManager.Instance.ProcessEnter.State != ProcessState.Running && SDCManager.Instance.ProcessEnter.OperateType != ProcessOpType.AlignVertify)
            {
                LogService.LogShowString("当前已处于暂停状态");

                return false;
            }
            LogService.LogDebugInfo("CimService_AutoPauseEvent start");
            var task = Task.Run(() => ProcessControlFunc());
            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(1.5));
            var completedTask = Task.WhenAny(task, timeoutTask).GetAwaiter().GetResult();
            if (completedTask == timeoutTask)
            {
                LogService.LogDebugInfo("timeoutTask");
                return true;
            }
            else
            {
                LogService.LogDebugInfo("task");
                return task.GetAwaiter().GetResult();
            }
        }

        private bool CimService_AutoContinueEvent()
        {
            if (SDCManager.Instance.ProcessEnter.State != ProcessState.Pause && SDCManager.Instance.ProcessEnter.OperateType != ProcessOpType.AlignVertify)
            {
                LogService.LogShowString("当前已处于运行状态");

                return false;
            }
            var task = Task.Run(() => ProcessControlFunc());
            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(1.5));
            var completedTask = Task.WhenAny(task, timeoutTask).GetAwaiter().GetResult();
            if (completedTask == timeoutTask)
            {
                return true;
            }
            else
            {
                return task.GetAwaiter().GetResult();
            }
        }

        /// <summary>
        /// 控制全自动流程继续/暂停
        /// </summary>
        public void ProcessControlAction()
        {
            TaskHelper.TaskRunWithoutToken("ProcessControlAction",() =>
            {
                ProcessControlFunc();
            });
        }

        /// <summary>
        /// 界面Unload事件
        /// </summary>
        /// <param name="sender">Target对象</param>
        /// <param name="e">路由事件</param>
        public void AutoCutStartUpView_Unloaded(object sender, RoutedEventArgs e)
        {
            CassetteStatusRefreshHelper.DetachStatusMonitor();

            //SDCManager.Instance.ProcessEnter.FullProcessStateChanged -= ProcessEnter_FullProcessStateChanged;
            deviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
        }

        /// <summary>
        /// 退出全自动
        /// </summary>
        public void AbortFullAutoProcess()
        {
            TaskHelper.TaskRunWithoutToken("AbortFullAutoTask", () =>
            {
                //判断设备当前的状态 若当前PLC处于非运行模式下并且上位机处于非切割流程中
                if (!SDCManager.Instance.ProcessData.OnCutHandle.WaitOne(10) && !SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
                {
                    if (SDCManager.Instance.ProcessEnter.State != ProcessState.Stop)
                        SDCManager.Instance.ProcessEnter.Stop();

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        RouterHelper.Jump(RouterHelper.FullAutoCut);
                    });

                    return;
                }

                Application.Current.Dispatcher.Invoke(() =>
                {
                    RouterHelper.Jump(RouterHelper.AbortFullAuto, RouterHelper.AutoCutStart);
                    //IoC.Get<IRouter>().Jump("/" + LangGet.GetMessage("AbortFullAutoProcessView"), "AutoCutStartUpView");
                });
            });
        }

        /// <summary>
        /// 切割高度调整（仅当前片生效）
        /// </summary>
        public void BladeHeightAdjust()
        {
            //判断当前是否开启刀片高度修改功能
            if (!SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item.CutHighChange)
            {
                LogService.LogShowString($"修改刀片高度功能关闭，无法修改刀片高度");
                return;
            }

            if(_temporaryValidData.CutMethod == CutMethod.Dual)
            {
               if( Z1HeightAdjustValue != Z2HeightAdjustValue)
                {
                    LogService.LogShowString("修改刀片高度失败，Daul 模式下，Z1刀片高度和Z2刀片高度必须一致！");
                    return;
                }
            }


            //对当前修正值进行判定
            double z1FinalHeight = _temporaryValidData.Z1Height + Z1HeightAdjustValue;
            double z2FinalHeight = _temporaryValidData.Z2Height + Z2HeightAdjustValue;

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

            LogService.LogInfoProcess($"HEI1,{_temporaryValidData.Z1Height:f5},{z1FinalHeight:f5}", "HEI1");
            LogService.LogInfoProcess($"HEI2,{_temporaryValidData.Z2Height:f5},{z2FinalHeight:f5}", "HEI2");

            var cutHelper = IoC.Get<CutHelper>();

            cutHelper.UpdateZ1CutHeight(Z1HeightAdjustValue);
            cutHelper.UpdateZ2CutHeight(Z2HeightAdjustValue);

            Z1BladeHeight = _temporaryValidData.Z1Height;
            Z2BladeHeight = _temporaryValidData.Z2Height;

            LogService.LogShowString($"【全自动切割 (1.1)】刀片高度校正，Z1调整值：{Z1HeightAdjustValue}Z2调整值：{Z2HeightAdjustValue}");
            //d
        }

        /// <summary>
        /// 刀片信息显示
        /// </summary>
        public void ShowBladeInfo()
        {
            RouterHelper.Jump(RouterHelper.BladeInfo, RouterHelper.AutoCutStart);
        }

        /// <summary>
        /// 切割状态显示
        /// </summary>
        public void ShowProcesStatus()
        {
            RouterHelper.Jump(RouterHelper.FullAutoStatus);
        }

        /// <summary>
        /// 弹夹停止传片
        /// </summary>
        public void PauseLoadWafer()
        {
            if (SDCManager.Instance.ProcessEnter.State != Models.EnumType.ProcessState.Stop)
            {
                SDCManager.Instance.DeviceManager.PLCControler.PauseLoadWafer();
            }
        }

        /// <summary>
        /// 切割速度调整（仅当前片生效）
        /// </summary>
        public void ChangeFeedSpeed()
        {
            //判断当前是否开启刀片切割速度修改功能
            if (!SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item.CutSpeedChange)
            {
                LogService.LogShowString($"修改切割速度功能关闭，无法修改切割速度");
                return;
            }
            LogService.LogInfoProcess($"SPD,{CutSpeed:f5},{FeedSpeedAdjustValue:f5}", "SPD");

            var cutHelper = IoC.Get<CutHelper>();
            cutHelper.UpdateSPD(FeedSpeedAdjustValue);

            CutSpeed = _temporaryValidData.CutSpeedValue;
        }

        /// <summary>
        /// 切割参数列表
        /// </summary>
        public void ShowRecipeInfo()
        {
            RouterHelper.PageNameJumpInRecipe = RouterHelper.GetSelectedPageName();
            RouterHelper.Jump(RouterHelper.RecipeInfo, RouterHelper.AutoCutStart);

            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.RecipeInfo));
        }

        /// <summary>
        /// 传片继续
        /// </summary>
        public void ContinueLoadWafer()
        {
            if (SDCManager.Instance.ProcessEnter.State != Models.EnumType.ProcessState.Stop)
            {
                SDCManager.Instance.DeviceManager.PLCControler.ContinueLoadWafer();
            }
        }

        /// <summary>
        /// 预切割功能开关
        /// </summary>
        public void PreCutOnOFFAction()
        {
            if (string.IsNullOrEmpty(SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.BladeSelectedNameZ1)
                && SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.BladeMatchingEnabled)
            {
                LogService.LogShowString("程式中Z1未选择刀片型号");
                return;
            }

            if (string.IsNullOrEmpty(SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.BladeSelectedNameZ2)
                && SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.BladeMatchingEnabled)
            {
                LogService.LogShowString("程式中Z2未选择刀片型号");
                return;
            }

            if (string.IsNullOrEmpty(SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.PreCutParam))
            {
                LogService.LogShowString("程式中未选择预切割程序");
                return;
            }

            if (!SDCManager.Instance.PreCutManager.IsRunning)
            {
                SDCManager.Instance.CutHelper.StartPreCut();
            }
            else
            {
                SDCManager.Instance.CutHelper.StopPreCut();
            }
        }

        /// <summary>
        /// 料片检测
        /// </summary>
        public void InspectWafer()
        {
            RouterHelper.Jump(RouterHelper.InspectWafer);
        }

        /// <summary>
        /// 更新切割行计数显示
        /// </summary>
        /// <param name="message">当前加工行数据更新显示</param>
        public void Handle(WaferLineInfoUpdateEventArgs message)
        {
            if (message.IsZ1)
            {
                //Z1CutlineIndex = message.CurrentCutlineIndex + 1;
                Z1CutlineIndex = _cutHelper.Z1CutLineCount;
                Z2CutlineIndex = _cutHelper.Z2CutLineCount;
                Z1BladeHeight = message.BladeHeight;
            }
            else
            {
                //Z2CutlineIndex = message.CurrentCutlineIndex + 1;
                Z1CutlineIndex = _cutHelper.Z1CutLineCount;
                Z2CutlineIndex = _cutHelper.Z2CutLineCount;
                Z2BladeHeight = message.BladeHeight;
            }

            CutSpeed = message.Speed;
        }

        /// <summary>
        /// 更新刀高显示
        /// </summary>
        /// <param name="message">刀高显示刷新事件</param>
        public void Handle(RefreshBladeHeightEventArgs message)
        {
            if (message.Z1BladeHeight != double.NaN)
            {
                Z1BladeHeight = message.Z1BladeHeight;
            }

            if (message.Z2BladeHeight != double.NaN)
            {
                Z2BladeHeight = message.Z2BladeHeight;
            }
            CutSpeed = message.CutSpeed;
        }

        /// <summary>
        /// 更新刀片信息
        /// </summary>
        /// <param name="message">刀片信息</param>
        public void Handle(RefreshBladeInfoEventArgs message)
        {
            BladeInfoItem = message.BladeInfoItem;
        }

        public void Handle(LoginStatusChanged message)
        {
            App.Current.Dispatcher.Invoke(() => {
                _isInitialLoad = false;
            });
        }

        #endregion

        #region private function

        /// <summary>
        /// 继续/暂停操作
        /// </summary>
        private bool ProcessControlFunc()
        {
            if (_isProcessHandling)
                return false;

            try
            {
                _isProcessHandling = true;

                //设备只要存在报警未处理则无法进行暂停继续流程动作
                var alarmManager = IoC.Get<IAlarmManager>();

                if (deviceManager.PLCControler.IsAlarm() || alarmManager.UnresolvedAlarms.Count > 0)
                {
                    LogService.LogShowString("设备存在报警，请处理完报警后进行操作");
                    return false;
                }

                if (!deviceManager.PLCControler.IsSystemInitialized())
                {
                    LogService.LogShowString("设备初始化完成状态丢失，请执行系统初始化");
                    return false;
                }

                if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Running)
                {
                    LogService.LogShowString("设备暂停中，请等待全自动暂停完成");

                    SDCManager.Instance.ProcessEnter.Pause();

                    SDCManager.Instance.ProcessData.LogPauseTime(true);
                    return true;
                }
                else if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                {
                    if (SDCManager.Instance.ProcessEnter.IsCutPauseLoading)
                    {
                        LogService.LogDebugInfo("暂停页面加载中!");
                        return false;
                    }
                    if (!SDCManager.Instance.ProcessEnter.Continue())
                    {
                        return false;
                    }

                    LogService.LogShowString("全自动加工恢复");

                    SDCManager.Instance.ProcessData.LogPauseTime(false);
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                _isProcessHandling = false;
            }
            return false;
        }

        /// <summary>
        /// 加工完成控制界面跳转至待机状态
        /// </summary>
        /// <param name="obj"></param>
        private void ProcessEnter_FullProcessStateChanged(ProcessState obj)
        {
            if (obj == ProcessState.Stop)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (this.View.IsVisible)
                    {
                        RouterHelper.Jump(RouterHelper.FullAutoCut);
                    }
                });
            }
        }

        /// <summary>
        /// BBD光量值更改事件
        /// </summary>
        private void BBDControler_LightValueChange(bool isZ1, int value)
        {
            App.Current.Dispatcher.Invoke(() => {
                if (isZ1)
                {
                    Z1Sensitivity = value / 100.0;
                }
                else
                {
                   Z2Sensitivity = value / 100.0;
                }
            });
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
