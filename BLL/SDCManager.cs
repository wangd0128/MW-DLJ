using Maxwell.SemiFramework.Data;
using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.Data.DirectView;
using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Data.Vision;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using MaxwellControl.Tools;
using MaxwellFramework.Core.Enum;
using MaxwellFramework.Core.Events;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.UIControl.ViewModel;
using MwFramework.Device;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.MotionHelper;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.LongRunningTask;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.ProgramEntry;
using MXSDC2023.UIComponent.UIHelper;
using SemiconductorVisionAlgorithm.SemiCalib;
using Stylet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.BLL
{
    /// <summary>
    /// SDC BLL manager class
    /// </summary>
    public class SDCManager : IHandle<LoginStatusChanged>
    {
        #region Fields
        private static SDCManager instance;

        private bool _isBBDOfflineHandling = false;

        private bool _isSamplingCardOfflineHanding = false;

        /// <summary>
        /// framework project manager object
        /// </summary>
        private IProjectManager _projectManager;

        /// <summary>
        /// 切割
        /// </summary>
        private CutHelper _cutHelper;

        /// <summary>
        /// 流程运行基础环境Check
        /// </summary>
        private MotionBaseCheck motionBaseCheck;

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator _eventAggregator = null;

        /// <summary>
        /// 当前处于清洗中
        /// </summary>
        private ManualResetEventSlim _isInCleanProcedure = new ManualResetEventSlim(false);

        /// <summary>
        /// 历史全自动运行模式
        /// </summary>
        private ProcessState _oldProcessState = ProcessState.Stop;

        #endregion

        #region Propertys

        /// <summary>
        /// 单例对象
        /// </summary>
        public static SDCManager Instance
        {
            get
            {
                if (instance == null)
                {
                    CreateInstance();
                }
                return instance;
            }
        }

        /// <summary>
        /// 流程运行基本环境检查
        /// </summary>
        public MotionBaseCheck MotionBaseCheck { get => motionBaseCheck; }

        /// <summary>
        /// 切割数据处理辅助
        /// </summary>
        public CutHelper CutHelper { get => _cutHelper; }

        /// <summary>
        /// device manager object
        /// </summary>
        public DeviceManager DeviceManager { get => DeviceManager.Instance; }

        /// <summary>
        /// alarm manager object
        /// </summary>
        public AlarmManager AlarmManager { get => AlarmManager.Instance; }

        /// <summary>
        /// parameter manager object
        /// </summary>
        public ParameterManager ParamterManager { get => ParameterManager.Instance; }

        /// <summary>
        /// 刀片管理
        /// </summary>
        public BladeManager BladeManager { get => BladeManager.Instance; }

        /// <summary>
        /// 预切割
        /// </summary>
        public PreCutManager PreCutManager { get => PreCutManager.Instance; }

        /// <summary>
        /// 视觉识别结果通知事件
        /// </summary>
        public event Action<CameraData, ImageIdentificationResult, ImageCheckType, MainAxis> PatterResultNotifyEvent;

        /// <summary>
        /// 通知主页面图像刷新
        /// </summary>
        public event Action<bool, bool> UpdateCamUpdateNotify;

        /// <summary>
        /// 通知界面修改刀片信息
        /// </summary>
        public event Action<string> RefreshBladeIdNotify;

        /// <summary>
        /// 程序入口
        /// </summary>
        public ProcessMotion ProcessEnter { get; private set; }

        /// <summary>
        /// 流程使用状态参数
        /// </summary>
        public ProcessTempData ProcessData { get; set; }

        /// <summary>
        /// 自动流程中的对位校验流程
        /// </summary>
        public ProcessAlignMotion ProcessAlignMotion { get; private set; }

        /// <summary>
        /// CIM服务
        /// </summary>
        public CimService CimService { get; private set; }

        private bool isPreventAxisControl;
        /// <summary>
        /// 是否需要禁止轴操作
        /// </summary>
        public bool IsPreventAxisControl { 
            get { 
                return isPreventAxisControl;
            }
            set {
                isPreventAxisControl = value;
      
            }
        } 

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        private SDCManager()
        {
            this._projectManager = IoC.Get<IProjectManager>();
            ProcessData = IoC.Get<ProcessTempData>();
            _eventAggregator = IoC.Get<IEventAggregator>();

            this.AlarmManager.CloseBuzzerEvent += AlarmManager_CloseBuzzerEvent;
            this.AlarmManager.EmergencyStopEvent += AlarmManager_EmergencyStopEvent;
            this.AlarmManager.ResetAlarmEvent += AlarmManager_ResetAlarmEvent;

            this.DeviceManager.PLCControler.BladeBrokenNotify += PLCControler_BladeBrokenNotify;
            this.DeviceManager.PLCControler.PlcAlarmChangedNotify += PLCControler_PlcAlarmChangedNotify;
            this.DeviceManager.PLCControler.CTReleasedNotify += PLCControler_CTReleasedNotify;
            this.DeviceManager.PLCControler.WaferReleasedNotify += PLCControler_WaferReleasedNotify;
            this.DeviceManager.PLCControler.CutFailureNotify += PLCControler_CutFailureNotify;
            this.DeviceManager.PLCControler.EmergencyNotify += PLCControler_EmergencyNotify;

            this.DeviceManager.CassetteControl.RefreshCassetteFloorStatus += CassetteControl_RefreshCassetteFloorStatus;

            _cutHelper = IoC.Get<CutHelper>();
            motionBaseCheck = new MotionBaseCheck();
            this.CimService = IoC.Get<CimService>();
            LogService.ShowStringToInformationBar = ShowRemindMessage;
            _eventAggregator.Subscribe(this);
        }

        private void PLCControler_EmergencyNotify()
        {
            LogService.LogInfoProcess("EMO");

            LogService.LogDebugInfo($"当前流程{ProcessEnter.State}");

            //如果正在流程中,触发暂停
            if (ProcessEnter.State != ProcessState.Stop)
            {
                ProcessEnter.LogicalPause();

                //若切割流程已启动
                if (ProcessData.OnCutHandle.WaitOne(10))
                {
                    ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsEmergencyTriggered = true;
                }

                ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsEmergencyHandling = true;
            }
        }

        private void PLCControler_CutFailureNotify(bool t1218)
        {
            if (ProcessData.OnCutHandle.WaitOne(10))
            {
                LogService.LogDebugInfo($"切割流程失败, TL_218:{t1218};");
                ProcessData.IsCutFaiure = t1218;
            }
        }

        #endregion

        #region Public Function

        /// <summary>
        /// system initialize task
        /// TODO:增加标签回调通知屏蔽代码
        /// </summary>
        public void InitializeTask()
        {
            _projectManager.AddInitTask("软件版本检测", "请退出软件，重新确认软件版本！", () =>
            {
                RefreshAlarmInfoHelper.ModifyData();

                SoftwareVersionCheck softwareVersionCheck = new SoftwareVersionCheck();
                softwareVersionCheck.CheckSoftwareVersion();


                return true;
            }, null);
            _projectManager.AddInitTask("硬件设备初始化", string.Empty, () =>
            {
                this.DeviceManager.PLCControler.StartStatusMonitor();

                ProcessEnter = new ProcessMotion();
                ProcessEnter.InitialStepSolver();

                ProcessAlignMotion = new ProcessAlignMotion();
                ProcessAlignMotion.InitialStepSolver(true);

                ProcessEnter.FullProcessStateChanged -= ProcessEnter_FullProcessStateChanged;
                ProcessEnter.FullProcessStateChanged += ProcessEnter_FullProcessStateChanged;

                this.DeviceManager.InitializeDevcie();

                if (this.DeviceManager.BarcodeScanner != null)
                {
                    this.DeviceManager.BarcodeScanner.BarcodeEvent -= BarcodeScanner_BarcodeEvent;
                    this.DeviceManager.BarcodeScanner.BarcodeEvent += BarcodeScanner_BarcodeEvent;
                }

                //开启PC-PLC心跳检测
                DeviceManager.Instance.PLCControler.StartPCHeartbeatCheck();
                LongRunningTaskCollection.Instance.RunPlcConnectCheck();

                // SDCManager.Instance.AxisPositionRange.Load();
                IoC.Get<ErrorRecoveryMonitor>().AttachFullAlarmMonitor();
                return true;
            }, null);
            _projectManager.AddInitTask("加载配置文件", string.Empty, () =>
            {
                ParameterManager.Instance.InitializeParam();
                _cutHelper.CutPosData.Read();
                IoC.Get<AutoHeightDrop>().Read();

                //开启对切割水 主轴的状态监控 等待参数加载完成后
                DeviceManager.PLCControler.StatusChangeNotify -= PLCControler_StatusChangeNotify;
                DeviceManager.PLCControler.StatusChangeNotify += PLCControler_StatusChangeNotify;

                LogService.LogInfoProcess("PON");
                return true;
            }, null);
            _projectManager.AddInitTask("SemiFrame资源初始化", string.Empty, () =>
            {
                this.SemiFrameworkInitial();

                // 加载当前配方(平台设计原因，无法在改位置进行应用配方加载)
                return true;
            }, null);
            _projectManager.AddInitTask("加载算法标定文件", string.Empty, () =>
            {
                string caliDataDiretory = Path.Combine(Environment.CurrentDirectory, "CalibData");
                if (!Directory.Exists(caliDataDiretory))
                {
                    return false;
                }

                CalibManager.Instance.init_calib_params(caliDataDiretory);
                return true;
            }, null);
            _projectManager.AddInitTask("连接BBD控制器", string.Empty, () =>
            {
                this.DeviceManager.BBDControler.SamplingCardOfflineAction += BBDControler_SamplingCardOfflineAction;
                this.DeviceManager.BBDControler.ConnecteErrorNotify += BBDControler_ConnecteErrorNotify;
                this.DeviceManager.BBDControler.InitializeBBD();
                this.DeviceManager.StartLightRead(ParamterManager.Parameter.FunctionSelectParameter.Item.Z1BBDIsWork,
                    ParamterManager.Parameter.FunctionSelectParameter.Item.Z2BBDIsWork);
                return true;
            }, null);
            _projectManager.AddInitTask("预切割初始化", string.Empty, () =>
            {
                // 初始化预切割
                if (this.ParamterManager.Parameter.RecipeInfoItem != null)
                {
                    this.PreCutManager.InitializePreTasks(this.ParamterManager.Parameter.RecipeInfoItem.PreCutParam);
                }
                else
                {
                    this.PreCutManager.InitializePreTasks("");
                }

                ParameterManager.Instance.DefaultRecipeInitial();

                return true;
            }, null);
            _projectManager.AddInitTask("参数同步", string.Empty, () =>
            {
                // TODO:有可能太早了，平台无法显示
                this.ParamterManager.CheckParameterWhetherPLCSameToPC();

                // 需要重写
                // SDCManager.Instance.WarmInitialize();
                // //这个地方重新考虑放置的位置
                // if (!bool.Parse(System.Configuration.ConfigurationManager.AppSettings["Demo"]))
                // {
                //    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_130", false); //关闭蜂鸣器报警
                // }
                // 挂接参数变更监控
                Models.Parameter.ParameterObservable.ParameterChanged += LogService.ParameterObservable_ParameterChanged;
                Maxwell.SemiFramework.Data.Common.ParameterObservable.ParameterChanged += LogService.SemiParameterObservable_ParameterChanged;

                //读一次料盒状态
                LogProcessed();

                IoC.Get<CycleBackMaintanceService>().Load();

                return true;
            }, null);

            //// 平台增加记录
            // EventManager.RegisterClassHandler(typeof(Button), Button.ClickEvent, new RoutedEventHandler(LogButtonClick));
            // EventManager.RegisterClassHandler(typeof(RadioButton), RadioButton.ClickEvent, new RoutedEventHandler(LogRadioButtonClick));
            // EventManager.RegisterClassHandler(typeof(TabControl), TabControl.SelectionChangedEvent, new RoutedEventHandler(TabControlSelectedChanged));
        }

        /// <summary>
        /// BBD采集卡掉线
        /// </summary>
        private void BBDControler_SamplingCardOfflineAction()
        {
            if (!ParameterManager.Instance.Parameter.FunctionSelectParameter.Item.Z1BBDIsWork
                && !ParameterManager.Instance.Parameter.FunctionSelectParameter.Item.Z2BBDIsWork)
            {
                return;
            }

            if (_isSamplingCardOfflineHanding)
                return;

            _isSamplingCardOfflineHanding = true;

            TaskHelper.TaskRunWithoutToken("SamplingCardOfflineHandleTask", () =>
            {
                try
                {
                    //若全自动处于运行状态
                    if (ProcessEnter.State == ProcessState.Running)
                    {
                        ProcessEnter.LogicalPause();

                        HandleResult handleResult = AlarmManager.Instance.ShowAlarm(Models.EAlarmType.SamplingCardAutoOffline, out long spanTime);

                        LogService.LogInfoProcess($"ERR,{spanTime:f0},E{(int)EAlarmType.SamplingCardAutoOffline:d4},BBD采集卡掉线", "ERR");
                        LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.SamplingCardAutoOffline:d4}", "ERRCLR");

                        if (handleResult == HandleResult.Continue)
                        {
                            LogService.LogInfoProcess($"ERRRCV,BBD,Continue", "ERRRCV");

                            DeviceManager.BBDControler.ReStart();

                            Thread.Sleep(100);

                            //继续上位机加工流程                       
                            ProcessEnter.Continue(null, true);

                        }
                        else if (handleResult == HandleResult.Skip)
                        {
                            LogService.LogInfoProcess($"ERRRCV,BBD,Skip", "ERRRCV");

                            DeviceManager.BBDControler.ResetHeartTick();

                            //继续上位机加工流程                      
                            ProcessEnter.Continue(null, true);
                        }
                    }
                    else
                    {
                        AlarmManager.Instance.ShowAlarm(EAlarmType.SamplingCardOffline, out _);

                        SDCManager.Instance.DeviceManager.BBDControler.ResetSamplingCardOffline();
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isSamplingCardOfflineHanding = false;
                }
            });
        }

        private void ProcessEnter_FullProcessStateChanged(ProcessState obj)
        {
            //权限切换
            SetUserRight(obj);

            //界面切换
            SwicthPage(obj);
        }

        /// <summary>
        /// 界面切换
        /// </summary>
        /// <param name="obj">当前状态</param>
        private void SwicthPage(ProcessState obj)
        {
            LogService.LogDebugInfo(string.Format("新状态：{0}，旧状态：{1}", obj, _oldProcessState));

            if (obj == ProcessState.Stop)
            {
                //需要跳界面 磨刀需要跳转至磨刀补偿界面无需执行自动跳转
                if (_oldProcessState != ProcessState.Stop)
                {
                    if (ProcessData.OperationType == ProcessOpType.Sharpen)
                    {
                        var _parameterItem = IoC.Get<ManualSharpenDataHelper>().BladeSharpenParameterItem;
                        if (_parameterItem?.ID != null)
                        {
                            RouterHelper.Jump(RouterHelper.PageNameBeforeStart, _parameterItem?.ID);
                            LogService.LogDebugInfo(string.Format("磨刀流程结束跳转界面：{0}", RouterHelper.PageNameBeforeStart));
                        }
                    }
                    else
                    {
                        if (ProcessData.OperationType == ProcessOpType.Align && RouterHelper.PageNameBeforeStart == RouterHelper.AutoCut)
                        {
                            bool isMoveToCutlineCenter = true;
                            RouterHelper.Jump(RouterHelper.PageNameBeforeStart, isMoveToCutlineCenter);
                        }
                        else
                        {
                            RouterHelper.Jump(RouterHelper.PageNameBeforeStart);
                            ProcessEnter._isProcessStateStopToPause = true;
                        }
                        LogService.LogDebugInfo(string.Format("流程结束跳转界面：{0}", RouterHelper.PageNameBeforeStart));
                    }
                }
            }
            else if (obj == ProcessState.Pause) //添加暂停状态提示人工处理
            {
                LogService.LogShowString("流程已暂停，请点击Start按钮继续");
            }
            else if (obj == ProcessState.Running)
            {
                ProcessEnter._isProcessStateStopToPause = false;
            }

            _oldProcessState = obj;
        }

        /// <summary>
        /// 设置用户权限管理状态
        /// </summary>
        /// <param name="obj">当前流程状态</param>
        public void SetUserRight(ProcessState obj)
        {
            UserMenuEvent userMenuEvent = new UserMenuEvent();

            //暂停时退出与切换用户可用
            if (obj == ProcessState.Pause)
            {
                //先全部设成可用
                userMenuEvent.IsShow = true;
                userMenuEvent.MenuNameList = new List<MenuNameEnum>();
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Exit);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Logout);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Set);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.UserManager);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.UserMenu);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.SwitchUser);
                IoC.Get<IEventAggregator>().Publish(userMenuEvent);

                //再设不可用的
                userMenuEvent.IsShow = false;
                userMenuEvent.MenuNameList = new List<MenuNameEnum>();
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Logout);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Set);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.UserManager);
                IoC.Get<IEventAggregator>().Publish(userMenuEvent);
            }
            else if (obj == ProcessState.Running)
            {
                //先全部设成可用
                userMenuEvent.IsShow = true;
                userMenuEvent.MenuNameList = new List<MenuNameEnum>();
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Exit);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Logout);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Set);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.UserManager);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.UserMenu);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.SwitchUser);
                IoC.Get<IEventAggregator>().Publish(userMenuEvent);

                //再设不可用的
                userMenuEvent.IsShow = false;
                userMenuEvent.MenuNameList = new List<MenuNameEnum>();
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Logout);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Set);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.UserManager);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.SwitchUser);
                IoC.Get<IEventAggregator>().Publish(userMenuEvent);
            }
            else
            {
                userMenuEvent.IsShow = true;
                userMenuEvent.MenuNameList = new List<MenuNameEnum>();
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Exit);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Logout);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.Set);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.UserManager);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.UserMenu);
                userMenuEvent.MenuNameList.Add(MenuNameEnum.SwitchUser);
                IoC.Get<IEventAggregator>().Publish(userMenuEvent);
            }
        }

        /// <summary>
        /// 切换登录状态重新刷一下权限
        /// </summary>
        /// <param name="message"></param>
        public void Handle(LoginStatusChanged message)
        {
            LogService.LogInfoProcess($"PAS,{message.UserName},{message.RoleType}");

            Task.Run(() =>
            {
                Thread.Sleep(1000);
                //权限切换
                SetUserRight(_oldProcessState);
            });
        }


        /// <summary>
        /// 注册BBD补偿回调，关切割水注册
        /// </summary>
        public void RegisterBBDValueCallBack()
        {
            this.DeviceManager.BBDControler.ValueCompensationCallBack -= SetBBDValueCompensationCallBack;
            this.DeviceManager.BBDControler.ValueCompensationCallBack += SetBBDValueCompensationCallBack;
        }

        /// <summary>
        /// 注销BBD补偿回调，开切割水注销
        /// </summary>
        public void DisregisterBBDValueCallBack()
        {
            this.DeviceManager.BBDControler.ValueCompensationCallBack -= SetBBDValueCompensationCallBack;
        }

        /// <summary>
        /// 视觉识别结果通知
        /// </summary>
        /// <param name="imge">图像</param>
        /// <param name="result">识别结果</param>
        /// <param name="targetCheck">识别类型</param>
        /// <param name="isZ1">true:CH1或者Z1；false:CH2或者Z2</param>
        public void PatterReultNotify(CameraData imge, ImageIdentificationResult result, ImageCheckType targetCheck, MainAxis isZ1)
        {
            PatterResultNotifyEvent?.Invoke(imge, result, targetCheck, isZ1);
        }

        /// <summary>
        /// 刷新主界面相机
        /// </summary>
        /// <param name="lowOrHighCam">True:低倍相机；False:高倍相机</param>
        public void RefreshCamera(bool lowOrHighCam, bool isManual)
        {
            if (lowOrHighCam)
            {
                this.DeviceManager.Camera_Low.Camera.StopUIFrame();
            }
            else
            {
                this.DeviceManager.Camera_Hight.Camera.StopUIFrame();
            }

            this.DeviceManager.StartGarbbing(lowOrHighCam, isManual);
            UpdateCamUpdateNotify?.Invoke(true, lowOrHighCam);
        }

        /// <summary>
        /// 更新非配方参数
        /// </summary>
        /// <param name="parameter">参数对象</param>
        public void UpdateSystemParameter(IParameter parameter)
        {
            try
            {
                LogService.LogParameterChange(true);
                ParamterManager.UpdateSystemParamter(parameter);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                LogService.LogParameterChange(false);
            }
        }

        /// <summary>
        /// 设定通道首刀切割道位置
        /// </summary>
        /// <param name="channelType">通道类型</param>
        /// <param name="point">首刀切割位置</param>
        /// <param name="enableSubIndex">启用/禁用SubIndex</param>
        public void SetCHFirstPos(EChannelType channelType, Point point, bool enableSubIndex)
        {
            /*TODO:后续CH3\CH4需要单独对准时，次方法需要重新验证*/
            if (enableSubIndex && ParamterManager.Parameter.RecipeInfoItem.CutMode == CutMode.Sub_Index &&
                (ParamterManager.Parameter.AlignInfoItem.AlignModel == EAlignMode.Normal || ParamterManager.Parameter.AlignInfoItem.AlignModel == EAlignMode.Micro_Align))
            {
                var subIndexParam = ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic();
                //binding通道是当前通道时，对应的通道使用binding通道的位置
                foreach (var item in subIndexParam)
                {
                    if (item.Value.BindingCH != "None" && (EChannelType)System.Enum.Parse(typeof(EChannelType), item.Value.BindingCH) == channelType &&
                       subIndexParam[(EChannelType)System.Enum.Parse(typeof(EChannelType), item.Value.BindingCH)].EnableCH)
                    {
                        ProcessData.SetFirstCutLinePos(item.Value.ChannelType, point);
                    }
                }
            }

            CutHelper.CutPosData.UpdateCHAlignData(channelType, point);

            ProcessData.SetFirstCutLinePos(channelType, point);
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 创建单例对象
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        private static void CreateInstance()
        {
            if (instance is null)
            {
                instance = new SDCManager();
            }
        }

        /// <summary>
        /// PLC系统暂停
        /// </summary>
        /// <param name="isAlarm">PLC的报警状态</param>
        private void PLCControler_PlcAlarmChangedNotify(bool isAlarm)
        {
            if (isAlarm)
            {
                /*BBD报警不触发流程暂停，由切割流程内部阻塞处理*/
                /*Alarm信号和Alarm_20（Z1破刀）信号,PLC同时给出，EIP系统监控后通知到上位机存在时间差,
                 * 可能Alarm给过来，但Alarm_20还是false,暂时增加延时，todo:后续构架处理*/
                Thread.Sleep(1500);

                if (!DeviceManager.PLCControler.IsBreakAlarm() && !DeviceManager.PLCControler.Z1NCSAlarm() && !DeviceManager.PLCControler.Z2NCSAlarm() && !DeviceManager.PLCControler.IsSoftEMO())
                {
                    LogService.LogDebugInfo(string.Format("PLC报警状态：{0},开始执行暂停", DeviceManager.PLCControler.IsAlarm()));

                    ProcessEnter.LogicalPause();
                }
            }
        }

        /// <summary>
        /// 设置BBD开水前补偿值
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="isz1">true: Z1 false: Z2</param>
        /// <returns>补偿值</returns>
        private int SetBBDValueCompensationCallBack(int value, bool isz1)
        {
            var newValue = value;
            if (isz1)
            {
                newValue += (int)(ParameterManager.Instance.Parameter.BBDManualTestParameter.Z1Offset * 100);
            }
            else
            {
                newValue += (int)(ParameterManager.Instance.Parameter.BBDManualTestParameter.Z2Offset * 100);
            }

            return newValue;
        }

        /// <summary>
        /// emergency stop event
        /// </summary>
        /// <param name="onOff">开/关闭</param>
        private void AlarmManager_EmergencyStopEvent(bool onOff)
        {
            if (onOff)
            {
                LogService.LogInfoProcess("EMO");

                //设定UI触发急停
                _projectManager.SetEMOStatus();

                DeviceManager.PLCControler.SetZEMGUP();

                LogService.LogDebugInfo($"当前流程{ProcessEnter.State}");

                //如果正在流程中,触发暂停
                if (ProcessEnter.State == ProcessState.Running && AlarmManager.WaitForAlarmHandle.Wait(10))
                {
                    //若切割流程已启动
                    if (ProcessData.OnCutHandle.WaitOne(10))
                    {
                        ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggered = true;

                        //在切割步骤中 不在切割动作中时需执行逻辑暂停
                        if (!ProcessData.OnCutStepEvent.WaitOne(10))
                        {
                            //只对PC进行暂停
                            //此处会触发逻辑暂停条件需主动弹出暂停界面
                            ProcessData.SetEMOPaused();

                            LogService.LogDebugInfo("软急停执行逻辑暂停");

                            ProcessEnter.LogicalPause();
                        }
                    }
                    else
                    {
                        //只对PC进行暂停
                        //此处会触发逻辑暂停条件需主动弹出暂停界面
                        ProcessData.SetEMOPaused();

                        LogService.LogDebugInfo("软急停执行逻辑暂停");

                        ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggeredNormal = true;

                        if (!ProcessData.OnAlignStepEvent.WaitOne(10, out _))
                        {
                            ProcessEnter.LogicalPause();
                        }
                    }
                }

                DeviceManager.PLCControler.TurnOnBeen();
            }
            else
            {
                _projectManager.ResetEMOStatus();
            }
        }

        /// <summary>
        /// buzzer turnOff
        /// </summary>
        private void AlarmManager_CloseBuzzerEvent()
        {
            this.DeviceManager.PLCControler.BuzzerTurnOff();
        }

        /// <summary>
        /// BBD连接异常处理
        /// </summary>
        private void BBDControler_ConnecteErrorNotify()
        {
            if (!ParameterManager.Instance.Parameter.FunctionSelectParameter.Item.Z1BBDIsWork
                && !ParameterManager.Instance.Parameter.FunctionSelectParameter.Item.Z2BBDIsWork)
            {
                return;
            }

            if (_isBBDOfflineHandling)
                return;

            _isBBDOfflineHandling = true;

            try
            {
                //若全自动处于运行状态
                if (ProcessEnter.State == ProcessState.Running)
                {
                    ProcessEnter.LogicalPause();

                    HandleResult handleResult = AlarmManager.Instance.ShowAlarm(Models.EAlarmType.BBDOffLineAutoAlarm, out long spanTime);

                    LogService.LogInfoProcess($"ERR,{spanTime:f0},E{(int)EAlarmType.BBDOffLineAutoAlarm:d4},BBD心跳超时", "ERR");
                    LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.BBDOffLineAutoAlarm:d4}", "ERRCLR");

                    if (handleResult == HandleResult.Continue)
                    {
                        LogService.LogInfoProcess($"ERRRCV,BBD,Continue", "ERRRCV");

                        DeviceManager.BBDControler.ReStart();

                        Thread.Sleep(100);

                        //继续上位机加工流程                       
                        ProcessEnter.Continue(null, true);

                    }
                    else if (handleResult == HandleResult.Skip)
                    {
                        LogService.LogInfoProcess($"ERRRCV,BBD,Skip", "ERRRCV");

                        DeviceManager.BBDControler.ResetHeartTick();

                        //继续上位机加工流程                      
                        ProcessEnter.Continue(null, true);
                    }
                }
                else
                {
                    AlarmManager.Instance.ShowAlarm(EAlarmType.BBDOffLineError, out _);
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                _isBBDOfflineHandling = false;
            }
        }

        /// <summary>
        /// 初始化行业平台
        /// </summary>
        private void SemiFrameworkInitial()
        {
            IDeviceConfig deviceConfig = IoC.Get<IDeviceConfig>();
            ISafeMotorMotion safeMotorMotion = IoC.Get<ISafeMotorMotion>();
            IParamConfig paraConfig = IoC.Get<IParamConfig>();
            ILogicalOperation logicalOperation = IoC.Get<ILogicalOperation>();

            SemiFrameManager.Instance.Initial(safeMotorMotion, deviceConfig, logicalOperation);
            SemiFrameParaManager.Instance.Initial(paraConfig);

            LoggerProxyService.Instance.RemindInfoEvent -= LoggerProxyService_RemindInfoEvent;
            LoggerProxyService.Instance.RemindInfoEvent += LoggerProxyService_RemindInfoEvent;

            LoggerProxyService.Instance.ProcessInfoEvent -= LoggerProxyService_LoggerProcessInfo;
            LoggerProxyService.Instance.ProcessInfoEvent += LoggerProxyService_LoggerProcessInfo;

            LoggerProxyService.Instance.ExceptionLoggerEvent += LoggerProxyService__ExceptionLoggerEvent;
            LoggerProxyService.Instance.ExceptionLoggerEvent += LoggerProxyService__ExceptionLoggerEvent;

            LoggerProxyService.Instance.DebugInfoEvent -= LoggerProxyService_DebugInfoEvent;
            LoggerProxyService.Instance.DebugInfoEvent += LoggerProxyService_DebugInfoEvent;

            LoggerProxyService.Instance.EventIDInfoEvent -= LoggerProxyService_EventIDInfoEvent;
            LoggerProxyService.Instance.EventIDInfoEvent += LoggerProxyService_EventIDInfoEvent;

            RefreshDataManager.Instance.RefreshTotalThicknessEvent -= RefreshTotalThicknessEvent;
            RefreshDataManager.Instance.RefreshTotalThicknessEvent += RefreshTotalThicknessEvent;

            RefreshDataManager.Instance.RefreshStepEvent -= RefreshStepEvent;
            RefreshDataManager.Instance.RefreshStepEvent += RefreshStepEvent;

            RefreshDataManager.Instance.UpdateRecipeEvent -= UpdateRecipeEvent;
            RefreshDataManager.Instance.UpdateRecipeEvent += UpdateRecipeEvent;

            RefreshDataManager.Instance.UpdateAliEvent -= UpdateAliEvent;
            RefreshDataManager.Instance.UpdateAliEvent += UpdateAliEvent;
        }

        /// <summary>
        /// 记录EventId调试信息
        /// </summary>
        /// <param name="obj">调试信息</param>
        private void LoggerProxyService_EventIDInfoEvent(string obj)
        {
            LogService.LogInfoProcess(obj);
        }

        /// <summary>
        /// 更新内存配方数据
        /// </summary>
        private void UpdateRecipeEvent()
        {
            ParameterManager.Instance.UpdateRecipe();
        }

        /// <summary>
        /// 更新对位数据数据,subindex下ch1ch2的对位数据更新到34
        /// </summary>
        private void UpdateAliEvent()
        {
            if (ParameterManager.Instance.Parameter.RecipeInfoItem.CutMode == CutMode.Sub_Index)
            {
                IoC.Get<IEventAggregator>().Publish(new RefreshCutModeEventArgs(CutMode.Sub_Index, true));
            }
        }


        /// <summary>
        /// 记录异常信息
        /// </summary>
        /// <param name="obj">异常</param>
        private void LoggerProxyService__ExceptionLoggerEvent(Exception obj)
        {
            LogService.LogInfoException(obj, true);
        }

        /// <summary>
        /// 记录Debug调试信息
        /// </summary>
        /// <param name="obj">调试信息</param>
        private void LoggerProxyService_DebugInfoEvent(string obj)
        {
            LogService.LogDebugInfo(obj);
        }

        /// <summary>
        /// 刷新步进数据
        /// </summary>
        /// <param name="arg1">晶圆编号</param>
        /// <param name="arg2">步进参数集合</param>
        /// <param name="arg3">是否在配方编辑内</param>
        private void RefreshStepEvent(Maxwell.SemiFramework.Data.SemiTermDef.EChannelType arg1, List<double> arg2, bool arg3)
        {
            var paramList = IoC.Get<IParameterManager>() as IParamList;
            RecipeInfoItem recipeInfoItem = null;
            Sub_IndexItem sub_IndexItem = null;
            if (arg3)
            {
                recipeInfoItem = paramList.GetRecipeOpenParameter<RecipeInfoItem>()?.Parameter as RecipeInfoItem;
                sub_IndexItem = paramList.GetRecipeOpenParameter<Sub_IndexItem>()?.Parameter as Sub_IndexItem;

                if (recipeInfoItem != null)
                {
                    if (recipeInfoItem.CutMode == CutMode.Sub_Index)
                    {
                        var subIndexCHItem = sub_IndexItem.GetSubIndexDic()[arg1];
                        for (int i = 0; i < arg2.Count; i++)
                        {
                            if (i < subIndexCHItem.CutLinesList.Count)
                                subIndexCHItem.CutLinesList[i].Step = arg2[i];
                        }
                        paramList.Write(sub_IndexItem);
                        IoC.Get<IEventAggregator>().Publish(new RefreshCutModeEventArgs(CutMode.Sub_Index, true));
                    }
                    else
                    {
                        if (arg1 == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH1)
                        {
                            recipeInfoItem.Ch1Index = arg2[0];
                        }
                        else if (arg1 == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH2)
                        {
                            recipeInfoItem.Ch2Index = arg2[0];
                        }
                        paramList.Write(recipeInfoItem);
                    }
                }
            }
            // 当前好像不存在是否在配方编辑内这个判断，暂未添加subIndex步进更新
            else
            {
                recipeInfoItem = ParameterManager.Instance.Parameter.RecipeInfoItem;

                if (arg1 == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH1)
                {
                    recipeInfoItem.Ch1Index = arg2[0];
                }
                else if (arg1 == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH2)
                {
                    recipeInfoItem.Ch2Index = arg2[0];
                }
                paramList.Write(recipeInfoItem);
            }

            //切割参数设定 后 刷新项目中配方参数内存；
            ParameterManager.Instance.UpdateRecipe();
        }

        /// <summary>
        /// 更新晶圆加工物+胶膜厚度数据
        /// </summary>
        /// <param name="arg1">加工物+胶膜厚度</param>
        /// <param name="arg2">是否在配方编辑内</param>
        private void RefreshTotalThicknessEvent(double arg1, bool arg2)
        {
            var paramList = IoC.Get<IParameterManager>() as IParamList;
            RecipeInfoItem recipeInfoItem = null;
            BladeSharpenParameterItem bladeSharpenParameterItem = null;
            if (ViewStateTransferHelper.IsThicknessMeasureInBlade)
            {
                SDCParameter _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
                bladeSharpenParameterItem = _sdcParameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == _sdcParameter.BladeSharpenParameter.Item.SelectedID);

                if (bladeSharpenParameterItem != null)
                {
                    bladeSharpenParameterItem.CoatThickness = arg1 - bladeSharpenParameterItem.SharpenThickness;
                }
                _sdcParameter.BladeSharpenParameter.Write();
            }
            else
            {
                if (arg2)
                {
                    recipeInfoItem = paramList.GetRecipeOpenParameter<RecipeInfoItem>()?.Parameter as RecipeInfoItem;

                    if (recipeInfoItem != null)
                    {
                        recipeInfoItem.WorkThickness = arg1 - recipeInfoItem.TapeThickness;
                    }
                }
                else
                {
                    recipeInfoItem = ParameterManager.Instance.Parameter.RecipeInfoItem;
                    recipeInfoItem.WorkThickness = arg1 - recipeInfoItem.TapeThickness;
                }
                paramList.Write(recipeInfoItem);
            }

            ParameterManager.Instance.UpdateRecipe();
        }

        /// <summary>
        /// 破刀通知
        /// </summary>
        /// <param name="z1id">z1第几刀</param>
        /// <param name="z1state">z1控制器状态</param>
        /// <param name="z2id">z2第几刀</param>
        /// <param name="z2state">z2控制器状态</param>
        private void PLCControler_BladeBrokenNotify(short z1id, SensorState z1state, short z2id, SensorState z2state)
        {
            var isChanged = false;
            if (this.BladeManager.Z1BladeInfoItem.Broken == SensorState.Intact)
            {
                this.BladeManager.Z1BladeInfoItem.Broken = z1state;
                isChanged = true;
            }

            if (this.BladeManager.Z2BladeInfoItem.Broken == SensorState.Intact)
            {
                this.BladeManager.Z2BladeInfoItem.Broken = z2state;
                isChanged = true;
            }
            LogService.LogDebugInfo($"收到电气破刀信号: z1id:{z1id}, z1state:{z1state}, z2id:{z2id}, z2state:{z2state}");


            if (isChanged)
            {
                this.BladeManager.SaveBladeInformation();
            }
        }

        /// <summary>
        /// Z1破刀通知
        /// </summary>
        /// <param name="id">第几刀</param>
        /// <param name="state">控制器状态</param>
        private void PLCControler_Z1BladeBrokenNotify(short id, SensorState state)
        {
            if (this.BladeManager.Z1BladeInfoItem.Broken == SensorState.Intact)
            {
                this.BladeManager.Z1BladeInfoItem.Broken = state;
                this.BladeManager.SaveBladeInformation();
                LogService.LogDebugInfo($"收到电气破刀信号 PLCControler_Z1BladeBrokenNotify: state:{state}");


            }
        }

        /// <summary>
        /// 平台清除报警
        /// </summary>
        private void AlarmManager_ResetAlarmEvent()
        {
            EquipmentStatusChanged status = new EquipmentStatusChanged();
            status.Status = MaxwellFramework.Core.Data.EquipmentStatusType.Normal;
            status.Description = string.Empty;
            _eventAggregator.Publish(status);
            this.DeviceManager.PLCControler.ClearPLCAlarm();
        }

        /// <summary>
        /// 显示信息至信息显示栏
        /// </summary>
        /// <param name="obj">信息内容</param>
        /// <param name="isNeedKeep">是否需要驻留</param>
        private void ShowRemindMessage(string obj, bool isNeedKeep)
        {
            if (isNeedKeep)
            {
                EquipmentStatusChanged status = new EquipmentStatusChanged();
                status.Status = MaxwellFramework.Core.Data.EquipmentStatusType.Normal;
                status.Description = obj;
                _eventAggregator.PublishOnUIThread(status);
            }
            else
            {
                EquipmentShowMessageChanged status = new EquipmentShowMessageChanged();
                status.Message = obj;
                _eventAggregator.PublishOnUIThread(status);
            }
        }

        /// <summary>
        /// 行业平台显示提示信息
        /// </summary>
        /// <param name="obj">提示信息</param>
        private void LoggerProxyService_RemindInfoEvent(string obj)
        {
            ShowRemindMessage(obj, false);
        }

        /// <summary>
        /// 行业平台显示提示信息
        /// </summary>
        /// <param name="obj">提示信息</param>
        private void LoggerProxyService_LoggerProcessInfo(string obj)
        {
            LogService.LogShowString(obj);
        }

        /// <summary>
        /// PLC硬件状态监控
        /// </summary>
        /// <param name="obj"></param>
        private void PLCControler_StatusChangeNotify(string obj)
        {
            if (obj == "CutWaterIsOn")
            {
                if (!DeviceManager.PLCControler.IsCutWaterOpen())
                {
                    CutWaterTimeStatistics();
                }
            }
            else if (obj == "IsWorkTableVacuumOn")
            {
                //检测到台盘真空解除过则认为对位完成标识丢失 部分操作需重新对准
                if (DeviceManager.PLCControler.IsStageVacuumOn())
                {
                    ProcessData.SetAlignDoneFlag(false);
                }
            }
        }

        /// <summary>
        /// 切割水关闭时间统计
        /// </summary>
        private void CutWaterTimeStatistics()
        {
            /*任何时刻只要关闭切割水就算切割水停止时刻,暖机操作后无需手动更新停水时刻,暖机操作后会自动停水,再进入此条件中,(判断下降沿),以下如是*/
            LogService.LogDebugInfo($"切割水关闭时刻:{DateTime.Now.ToString("yyyy/MM/dd-HH:mm:ss")}");
            SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.StopTime_Water = DateTime.Now;
        }

        /// <summary>
        /// 根据料盒所加工层的最后一层的ID来判断当前Mapping是否结束
        /// </summary>
        /// <param name="arg1">状态变化的料盒层号</param>
        /// <param name="arg2">变化后的状态</param>
        private void CassetteControl_RefreshCassetteFloorStatus(int arg1, Device.PLC.FloorStatus arg2)
        {
            if (arg1 == ParamterManager.Parameter.ProcessSettingParameter.Item.EndLayer && ProcessEnter.State == ProcessState.Running)
            {
                var uphStatisticsHelper = IoC.Get<UPHStatisticHelper>();
                var processData = IoC.Get<ProcessTempData>();

                // 全自动开始料盒更新后初始化预估时间
                if (processData.OperationType == ProcessOpType.AutoCut && uphStatisticsHelper.IsInitialStatistics)
                {
                    //判断当前料盒中状态均为正常 无加工结束/异常料片则定义为首次开启全自动
                    if (!DeviceManager.CassetteControl.CassetteFloorStatusCollection.Exists(w => w == Device.PLC.FloorStatus.取消加工 || w == Device.PLC.FloorStatus.加工完成 || w == Device.PLC.FloorStatus.异常料片))
                    {
                        LogService.LogDebugInfo("开始统计");
                        uphStatisticsHelper.StartStatistics();
                    }
                }

                if (arg2 == Device.PLC.FloorStatus.有料片 || arg2 == Device.PLC.FloorStatus.无料片
                    || arg2 == Device.PLC.FloorStatus.错层 || arg2 == Device.PLC.FloorStatus.错层)
                {
                    LogService.LogInfoProcess($"Map,{GetMapInfo()}");
                }
            }

            if (arg2 == Device.PLC.FloorStatus.清洗中)
            {
                _isInCleanProcedure.Set();
            }

            if (arg2 == Device.PLC.FloorStatus.清洗完成)
            {
                LogCleanInfo();
            }

            if (arg2 == Device.PLC.FloorStatus.加工完成)
            {
                LogProcessed();
            }

        }

        /// <summary>
        /// Mapping结果转换为对应的日志记录文本
        /// </summary>
        /// <returns>日志记录信息</returns>
        private string GetMapInfo()
        {
            StringBuilder res = new StringBuilder();

            int cassetteFloorCount = (int)ParamterManager.Parameter.SDCSizeChangeParameter.CurrentFrame.Floor;
            int totaolProcessCount = 0; //当次Mapping得到的总晶圆数

            for (int i = 0; i < cassetteFloorCount; i++)
            {
                Device.PLC.FloorStatus layerFloorStatus = DeviceManager.CassetteControl.CassetteFloorStatusCollection[i];

                int statu = 2; //日志内料层状态标记代号

                //plc标签0表示未选择,2表示无料片,日志格式则相反,需做转换
                if (layerFloorStatus == Device.PLC.FloorStatus.未选择)
                {
                    statu = 2;
                }
                else if (layerFloorStatus == Device.PLC.FloorStatus.无料片)
                {
                    statu = 0;
                }
                //21代表叠片,日志格式为4
                else if (layerFloorStatus == Device.PLC.FloorStatus.叠片)
                {
                    statu = 4;
                }
                else
                {
                    statu = (int)layerFloorStatus;
                }

                if (statu == 1)
                {
                    totaolProcessCount++;
                }

                res.Append(statu);

                if (i < cassetteFloorCount - 1)
                    res.Append(",");
            }
            res.Insert(0, ",");
            res.Insert(0, totaolProcessCount);
            return res.ToString();
        }

        /// <summary>
        /// 记录加工完成片数
        /// </summary>
        public void LogProcessed()
        {
            int startLayer = ParamterManager.Parameter.ProcessSettingParameter.Item.StartLayer;
            int endLayer = ParamterManager.Parameter.ProcessSettingParameter.Item.EndLayer;

            int finishCount = 0;
            for (int i = startLayer; i <= endLayer; i++)
            {
                if (i - 1 < DeviceManager.CassetteControl.CassetteFloorStatusCollection.Count)
                {
                    Device.PLC.FloorStatus layerFloorStatus = DeviceManager.CassetteControl.CassetteFloorStatusCollection[i - 1];

                    if (layerFloorStatus == Device.PLC.FloorStatus.加工完成)
                    {
                        finishCount++;
                    }
                }
            }

            Application.Current.Dispatcher.Invoke(() =>
            {
                try
                {
                    SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.ProcessedCount = finishCount;
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {

                }
            });


        }

        /// <summary>
        /// 记录清洗完成相关日志
        /// </summary>
        private void LogCleanInfo()
        {
            if (_isInCleanProcedure.Wait(10))
            {
                try
                {
                    var recipeService = IoC.Get<IRecipeService>();

                    DeviceManager.PLCControler.GetCleanParam(out double sprayTime1, out double sprayTableRPM1, out double sprayTime2, out double sprayTableRPM2, out double blowTime, out double blowTableRPM);

                    var paramList = IoC.Get<IParameterManager>() as IParamList;
                    var recipes = paramList.GetParameter<Recipes>();
                    RecipeItem recipeItem = recipes.Items.Find(x => x.PPID == recipes.CurrentRecipeName);

                    string recipeParentPath = "Recipes";

                    if (recipeItem != null)
                    {
                        recipeParentPath = recipeItem.ParentPath;
                    }

                    string recipePath = Path.Combine(recipeParentPath, Path.GetFileName(IoC.Get<IRecipeService>().CurApplyRecipePath));

                    LogService.LogInfoProcess($"CLN,{recipePath},{sprayTime1:f0},{sprayTableRPM1:f0},{sprayTime2:f0}," + $"{sprayTableRPM2:f0},{blowTime:f0},{blowTableRPM:f0}");
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isInCleanProcedure.Reset();
                }
            }
        }

        /// <summary>
        /// 加工盘真空解除事件通知
        /// </summary>
        private void PLCControler_CTReleasedNotify()
        {
            // 不再依赖真空信号进行安全防呆 只要进行人工进行过尺寸更换内的取下工作盘操作即需进行传感器位置校准
            //// 更换了尺寸，需要重新做台盘焦距维护和传感器位置校准
            //ParamterManager.Parameter.BladeSetupParameter.Z1SetupInformation.IsNeedSensorSetup = true;
            //ParamterManager.Parameter.BladeSetupParameter.Z2SetupInformation.IsNeedSensorSetup = true;
              
            //ParamterManager.Parameter.ProcessSettingParameter.Item.IsNeedStageFocus = true;
            //ParamterManager.Parameter.ProcessSettingParameter.Item.NeedTableTypeCheck = true;

            ProcessData.SetCurrentProcessUnRecovery();

            LogService.LogDebugInfo("加工盘真空释放");
        }

        private void PLCControler_WaferReleasedNotify()
        {
            LogService.LogDebugInfo("加工物真空解除");

            var cutHelper = IoC.Get<CutHelper>();
            cutHelper.CutPosData.ClearCHCutlineData();
            cutHelper.ClearCutFinishedCh();

            cutHelper.SetCurrentIsAlignOk(false);

            //在切割过程中加工物真空解除无法继续
            if (ProcessData.OnCutHandle.WaitOne(10))
            {
                LogService.LogDebugInfo("加工物真空解除，加工无法继续");

                ProcessData.SetCurrentProcessUnRecovery();
            }
        }

        /// <summary>
        /// 手持式扫码枪接受信号
        /// </summary>
        /// <param name="obj">扫码信息</param>
        private void BarcodeScanner_BarcodeEvent(string obj)
        {
            if (!this.ParamterManager.Parameter.FunctionSelectParameter.Item.BarcodeIsWork)
            {
                return;
            }

            string currentPageName = RouterHelper.GetSelectedPageName();

            bool isUpdateName = false;

            if (currentPageName == RouterHelper.RecipeList)
            {
                RecipeFileService recipeService = IoC.Get<IRecipeService>() as RecipeFileService;

                string barcode = obj.TrimEnd();

                isUpdateName = recipeService.UpdateNewWindow(barcode);

                if (isUpdateName)
                    return;
            }

            //判断当前是否处于工单调用界面
            if (currentPageName == RouterHelper.FullAutoCut || currentPageName == RouterHelper.Home || currentPageName == RouterHelper.RecipeList)
            {
                //流程处于非运行状态下
                if (ProcessAlignMotion.State != ProcessState.Running && ProcessAlignMotion.State != ProcessState.Pause &&
                    ProcessEnter.State != ProcessState.Running && ProcessEnter.State != ProcessState.Running)
                {
                    string barcode = obj.TrimEnd();

                    RecipeFileService recipeService = IoC.Get<IRecipeService>() as RecipeFileService;

                    //校验是否存在扫码所得配方
                    if (recipeService.RecipeList.Count(w => w.PPID == barcode) == 0)
                    {
                        LogService.LogShowString($"未匹配到工单对应程式：{barcode}");
                        return;
                    }

                    //匹配到对应程式进行程式切换
                    foreach (RecipeItem recipeItem in recipeService.RecipeList)
                    {
                        if (recipeItem.PPID == barcode)
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                recipeService.SelecedRecipe = recipeItem;

                                recipeService.OpenRecipe(recipeItem.PPID);
                                recipeService.Apply();

                                recipeService.Open();

                                LogService.LogShowString($"已切换至工单对应程式:{barcode}");
                            });
                        }
                    }
                }
            }
            else if (currentPageName == RouterHelper.BladeReplace || currentPageName == RouterHelper.BladeDataBase || currentPageName == RouterHelper.RecipeInfo)
            {
                string barcode = obj.TrimEnd();

                //在此界面时触发刀片ID更新事件
                RefreshBladeIdNotify?.Invoke(barcode);
            }
        }

        #endregion

        #region Destruct Function

        /// <summary>
        /// 析构方法
        /// </summary>
        ~SDCManager()
        {
            Models.Parameter.ParameterObservable.ParameterChanged -= LogService.ParameterObservable_ParameterChanged;
            Maxwell.SemiFramework.Data.Common.ParameterObservable.ParameterChanged -= LogService.SemiParameterObservable_ParameterChanged;
        }
        #endregion
    }
}
