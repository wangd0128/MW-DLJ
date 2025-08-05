using Maxwell.CIM.JsonSocketData;
using Maxwell.SemiFramework.Data.DirectView;
using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Events;
using MaxwellFramework.Core.Interfaces;
using MaxwellFramework.ViewModels;
using MaxwellFramework.Views;
using MwFramework.Device;
//using MwFramework.DeviceShared.Log;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.SystemIniti;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.Parameter;
using MXSDC2023.UIComponent.HomePage.View;
using Stylet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// Direct 菜单
    /// </summary>
    public class DirectViewModel : Screen, IPage, IHandle<InitialDirectViewEventArgs>, IHandle<ForbidDirectViewEventArgs>, IHandle<NeedNCSEventArgs>, IHandle<MainViewSelectedPageChangeEvent>,IHandle<CanSystemInitialEventArgs>
    {
        #region Fields

        /// <summary>
        /// 报警
        /// </summary>
        private AlarmManager _alarmManager = null;

        /// <summary>
        /// 参数对象
        /// </summary>
        private SDCParameter _sdcParamter = null;

        /// <summary>
        /// 初始化中
        /// </summary>
        private bool _isInitialing = false;

        private static bool _directViewEnable = true;

        private IEventAggregator _eventAggregator;

        private Dispatcher _currentDispatcher;

        /// <summary>
        /// 是否是第一次点击工作台真空按钮
        /// </summary>
        private static bool _isFirstBlowOn = true;

        /// <summary>
        /// 是否是第一次点击清洗台真空按钮
        /// </summary>
        private bool _isFirstCleanBlowOn = true;

        #endregion

        #region Porpertys

        private bool _isWorkTableVacuumOn = false;

        /// <summary>
        /// 工作台真空状态
        /// </summary>
        public bool IsWorkTableVacuumOn
        {
            get => _isWorkTableVacuumOn;
            set
            {
                _isWorkTableVacuumOn = value;
                OnPropertyChanged(nameof(IsWorkTableVacuumOn));
            }
        }

        private bool _isCleanVacuumOn = false;

        /// <summary>
        /// 清洗台真空状态
        /// </summary>
        public bool IsCleanVacuumOn
        {
            get => _isCleanVacuumOn;
            set
            {
                _isCleanVacuumOn = value;
                OnPropertyChanged(nameof(IsCleanVacuumOn));
            }
        }

        private bool _isBladeSetupOn = false;

        /// <summary>
        /// 刀片测高状态
        /// </summary>
        public bool IsBladeSetupOn
        {
            get => _isBladeSetupOn;
            set
            {
                _isBladeSetupOn = value;
                OnPropertyChanged(nameof(IsBladeSetupOn));
            }
        }

        private bool _isSystemInitialEnable = true;
        /// <summary>
        /// 刀片测高状态
        /// </summary>
        public bool IsSystemInitialEnable
        {
            get => _isSystemInitialEnable;
            set
            {
                _isSystemInitialEnable = value;
                OnPropertyChanged(nameof(IsSystemInitialEnable));
            }
        }

        private bool _isSystemInitialized;

        /// <summary>
        /// 系统初始化完成标识
        /// </summary>
        public bool IsSystemIntialized
        {
            get => _isSystemInitialized;
            set
            {
                _isSystemInitialized = value;
                OnPropertyChanged(nameof(IsSystemIntialized));
            }
        }

        private bool _cutWaterIsOn = false;

        /// <summary>
        /// 切割水状态
        /// </summary>
        public bool CutWaterIsOn
        {
            get => _cutWaterIsOn;
            set
            {
                if (_cutWaterIsOn != value)
                {
                    _cutWaterIsOn = value;

                    if (_cutWaterIsOn)
                    {
                        SDCManager.Instance.DisregisterBBDValueCallBack();
                    }
                    else
                    {
                        SDCManager.Instance.RegisterBBDValueCallBack();
                    }

                    OnPropertyChanged(nameof(CutWaterIsOn));
                }
            }
        }

        private static DirectViewType _currentDirectView = DirectViewType.None;

        /// <summary>
        /// 当前底部显示页面
        /// </summary>
        public DirectViewType CurrentDirectView
        {
            get => _currentDirectView;
            set
            {
                _currentDirectView=value;
                OnPropertyChanged(nameof(CurrentDirectView));
            }
        }

        /// <summary>
        /// 当前底部显示页面
        /// </summary>
        public bool DirectViewEnable
        {
            get => _directViewEnable;
            set
            {
                _directViewEnable = value;
                OnPropertyChanged(nameof(DirectViewEnable));
            }
        }

        /// <summary>
        /// 主轴相关控制状态
        /// </summary>
        public SpindleControler SpindleController { get; set; }
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public DirectViewModel()
        {
            _currentDispatcher = Dispatcher.CurrentDispatcher;
            _alarmManager = AlarmManager.Instance;
            _sdcParamter = ParameterManager.Instance.Parameter;
            SpindleController = SDCManager.Instance.DeviceManager.SpindleControler;
            _eventAggregator = IoC.Get<IEventAggregator>();

            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 界面拆离
        /// </summary>
        public void ViewUnloaded()
        {
            SDCManager.Instance.DeviceManager.PLCControler.StatusChangeNotify -= PLCControler_StatusChangeNotify;
        }

        /// <summary>
        /// 操作记录
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void ShowLog(object sender, RoutedEventArgs e)
        {
            try
            {
                RouterHelper.Jump(RouterHelper.Logger, RouterHelper.GetSelectedPageName());
                RouterHelper.FootVM.NoShowToolBox();

                IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.LogInfo));
            }
            catch (Exception ex)
            {
               LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 记录分析
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void ShowAlarm(object sender, RoutedEventArgs e)
        {
            RouterHelper.PageNameJumpInAlarm = RouterHelper.GetSelectedPageName();
            RouterHelper.Jump(RouterHelper.Alarm);
            RouterHelper.FootVM.NoShowToolBox();

            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.LogInfo));
        }

        /// <summary>
        /// 系统初始化
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void SystemInitialAction(object sender, RoutedEventArgs e)
        {
            if (IoC.Get<SetupMotion>().CheckRunning())
            {
                LogService.LogShowString("测高过程中，无法系统初始化");
                return;
            }
            if (_isInitialing)
            {
                return;
            }

            _isInitialing = true;

            TaskHelper.TaskRunWithoutToken("SystemInitial",() =>
            {
                SystemInitialAction systemInitialAction = new SystemInitialAction();
                systemInitialAction.Do();

                _isInitialing = false;
            });
        }

        /// <summary>
        /// 晶片盒更新
        /// </summary>
        public void NewCassetteAction()
        {
            TaskHelper.TaskRunWithoutToken("NewCassette",() =>
            {
                try
                {
                    if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Stop)
                    {
                        SDCManager.Instance.DeviceManager.PLCControler.SetNewBoxOn();
                        SDCManager.Instance.CimService.NewCassette(eEqStatus.IDLE);
                        //IoC.Get<CimSocketService>().NewCassette(eEqStatus.IDLE);

                        ////TODO:流程运行中点击料盒更新可能会导致Index检测异常,增加防呆
                        //CommonPara.Instance.IsCassetteUpdate = true;
                    }
                    else
                    {
                        LogService.LogShowString("请等待流程结束后,再点击料盒更新!");
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            });
        }

        /// <summary>
        /// 切换至切割参数界面
        /// </summary>
        public void ShowCutParaAction()
        {
            RouterHelper.PageNameJumpInRecipe = RouterHelper.GetSelectedPageName();
            RouterHelper.Jump(RouterHelper.RecipeList, RouterHelper.PageNameJumpInRecipe, true);
            CurrentDirectView = DirectViewType.RecipeInfo;
            RouterHelper.ChangeCurrentDirectView(CurrentDirectView);
        }

       

        /// <summary>
        /// 工作台真空开关
        /// </summary>
        public void BlowOnButtonClick()
        {
            if ((!SDCManager.Instance.DeviceManager.PLCControler.IsOnPaused()
                && SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
                || SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Running
                || SDCManager.Instance.ProcessAlignMotion.State == Models.EnumType.ProcessState.Running)
            {
                LogService.LogShowString("设备运行过程中，无法手动控制工作台真空");
                return;
            }
            if (IoC.Get<SetupMotion>().CheckRunning())
            {
                LogService.LogShowString("测高过程中，无法手动控制工作台真空");
                return;
            }
            try
            {
                TaskHelper.TaskRunWithoutToken("BlowOn",() =>
                {
                    try
                    {

                        if (!IsWorkTableVacuumOn)
                        {
                            /*真空吸报警再次点击需要破真空*/
                            if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_210)
                            {
                                SDCManager.Instance.DeviceManager.PLCControler.SetStageBlowOff();
                                SDCManager.Instance.DeviceManager.PLCControler.SetStageSideBlowOn();

                                LogService.LogDebugInfo("加工物真空报警中,执行加工物真空破!");
                            }
                            else
                            {
                                SDCManager.Instance.DeviceManager.PLCControler.SetStageVacuumOn();
                                SDCManager.Instance.DeviceManager.PLCControler.SetStageSideVacuumOn();

                                //CommonPara.Instance.IsNeedAlignOnAutoManualCutting = true;

                                //Task.Factory.StartNew(() => CommonPara.Instance.Write());
                            }
                        }
                        else
                        {
                            try
                            {
                                // 不在流程中不需要进行二次确认
                                if (SDCManager.Instance.ProcessEnter.State != Models.EnumType.ProcessState.Stop || SDCManager.Instance.ProcessAlignMotion.State != Models.EnumType.ProcessState.Stop)
                                {
                                    if (_isFirstBlowOn)
                                    {
                                        LogService.LogShowString("再次点击进行工作台破真空");
                                        _isFirstBlowOn = false;
                                        return;
                                    }
                                }

                                SDCManager.Instance.DeviceManager.PLCControler.LockSafeDoor();
                                Thread.Sleep(1000);

                                if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_46)
                                {
                                    LogService.LogShowString("切割安全门打开，请关闭后重试!");
                                    return;
                                }

                                //接料位置
                                double x = (float)OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[8].ReadPropertyByName("Pos_1");
                                double turn = (float)OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[7].ReadPropertyByName("Pos_1");
                                var axisX = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_X);
                                var axisTheta = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Theta);

                                var safeAxisMotion = IoC.Get<SafeAxisMotion>();
                                safeAxisMotion.SafeAbsoluteMove(axisX, x, false);
                                safeAxisMotion.SafeAbsoluteMove(axisTheta, turn, false);

                                axisX.WaitPosition(60 * 1000);
                                axisTheta.WaitPosition(60 * 1000);

                                SDCManager.Instance.DeviceManager.PLCControler.SetStageBlowOff();
                                SDCManager.Instance.DeviceManager.PLCControler.SetStageSideBlowOn();

                                _isFirstBlowOn = true;
                            }
                            catch (Exception e)
                            {
                                LogService.LogInfoException(e);
                            }
                            finally
                            {
                                SDCManager.Instance.DeviceManager.PLCControler.UnlockLoadDoor();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LogService.LogInfoException(ex);
                    }
                });
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 工作台真空按钮失去焦点事件，不连续点击按钮将破真空标志重置，只有连续点击两次破真空才能进行破真空
        /// </summary>
        public void BlowOnBtnLostFocus()
        {
            // 不在流程中不需要进行二次确认
            if (SDCManager.Instance.ProcessEnter.State != Models.EnumType.ProcessState.Stop || SDCManager.Instance.ProcessAlignMotion.State != Models.EnumType.ProcessState.Stop)
            {
                _isFirstBlowOn = true;
            }
        }

        /// <summary>
        /// 清洗台真空开关
        /// </summary>
        public void CleanBlowOnButtonClick()
        {
            if ((!SDCManager.Instance.DeviceManager.PLCControler.IsOnPaused()
                && SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
                || SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Running
                || SDCManager.Instance.ProcessAlignMotion.State == Models.EnumType.ProcessState.Running)
            {
                LogService.LogShowString("设备运行过程中，无法手动控制清洗台真空");
                return;
            }

            TaskHelper.TaskRunWithoutToken("CleanBlowOn",() =>
            {
                try
                {
                    if (!IsCleanVacuumOn)
                    {
                        SDCManager.Instance.DeviceManager.PLCControler.SetCleanBlowOn();
                    }
                    else
                    {
                        // 不在流程中不需要进行二次确认
                        if (SDCManager.Instance.ProcessEnter.State != Models.EnumType.ProcessState.Stop || SDCManager.Instance.ProcessAlignMotion.State != Models.EnumType.ProcessState.Stop)
                        {
                            if (_isFirstCleanBlowOn)
                            {
                                LogService.LogShowString("再次点击进行清洗台破真空");
                                _isFirstCleanBlowOn = false;
                                return;
                            }
                        }

                        SDCManager.Instance.DeviceManager.PLCControler.SetCleanBlowOff();

                        _isFirstCleanBlowOn = true;
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            });
        }

        /// <summary>
        /// 清洗台真空按钮失去焦点事件，不连续点击按钮将破真空标志重置，只有连续点击两次破真空才能进行破真空
        /// </summary>
        public void CleanBlowOnBtnLostFocus()
        {
            // 不在流程中不需要进行二次确认
            if (SDCManager.Instance.ProcessEnter.State != Models.EnumType.ProcessState.Stop || SDCManager.Instance.ProcessAlignMotion.State != Models.EnumType.ProcessState.Stop)
            {
                _isFirstCleanBlowOn = true;
            }
        }

        /// <summary>
        /// 刀片测高
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BladeSetupClick()
        {
            if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Running
                || SDCManager.Instance.ProcessAlignMotion.State == Models.EnumType.ProcessState.Running)
            {
                LogService.LogShowString("设备运行过程中，无法进行刀片测高动作");
                return;
            }
            if (IoC.Get<SetupMotion>().CheckRunning())
            {
                LogService.LogShowString("测高过程中，无法进行刀片测高动作");
                return;
            }
            RouterHelper.Jump("SDCPageBladeNonContactAltimetryMaintance");

            CurrentDirectView = DirectViewType.NonContactAltimetry;
            RouterHelper.ChangeCurrentDirectView(CurrentDirectView);
        }

        /// <summary>
        /// 主轴开关
        /// </summary>
        public void MainAxisAction()
        {
            if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Running)
            {
                LogService.LogShowString("设备运行过程中，无法手动控制主轴");
                return;
            }
            if (IoC.Get<SetupMotion>().CheckRunning())
            {
                LogService.LogShowString("测高过程中，无法手动控制主轴");
                return;
            }

            TaskHelper.TaskRunWithoutToken("MainAxisOnOff",() =>
            {
                try
                {
                    IAxis spindle1 = DeviceManager.Instance.GetAxisByName(AxisName.Axis_Main_1);
                    IAxis spindle2 = DeviceManager.Instance.GetAxisByName(AxisName.Axis_Main_2);

                    if (!DeviceManager.Instance.SpindleControler.IsSpindleOn)
                    {
                        double spindleRevZ1 = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.SpindleRevZ1;
                        double spindleRevZ2 = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.SpindleRevZ2;

                        if (!SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.Axis_Main_1IsWork
                            && !SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.Axis_Main_2IsWork)
                        {
                            LogService.LogShowString("主轴1、主轴2未开启！");
                        }

                        if (SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.Axis_Main_1IsWork)
                        {
                            DeviceManager.Instance.SpindleControler.MainAxisRun(spindle1, spindleRevZ1);
                        }

                        if (SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.Axis_Main_2IsWork)
                        {
                            DeviceManager.Instance.SpindleControler.MainAxisRun(spindle2, spindleRevZ2);
                        }
                    }
                    else
                    {
                        DeviceManager.Instance.SpindleControler.MainAxisStop(spindle1);
                        DeviceManager.Instance.SpindleControler.MainAxisStop(spindle2);
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            });
        }

        /// <summary>
        /// 切割水控制
        /// </summary>
        public void CutWaterAction()
        {
            if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Running)
            {
                LogService.LogShowString("设备运行过程中，无法手动控制切割水");
                return;
            }

            if (IoC.Get<SetupMotion>().CheckRunning())
            {
                LogService.LogShowString("测高过程中，无法手动控制切割水");
                return;
            }

            TaskHelper.TaskRunWithoutToken("CutWater", () =>
            {
                try
                {
                    if (!CutWaterIsOn)
                    {
                        DeviceManager.Instance.PLCControler.CutWaterControl(true);
                    }
                    else
                    {
                        DeviceManager.Instance.PLCControler.CutWaterControl(false);
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            });
        }

        /// <summary>
        /// 截图
        /// </summary>
        public void ScreensCaptureButtonClick()
        {
            try
            {
                using (Bitmap bmp = new Bitmap(System.Windows.Forms.Screen.PrimaryScreen.Bounds.Width, System.Windows.Forms.Screen.PrimaryScreen.Bounds.Height))
                {
                    //获取U盘盘符
                    string USBPath = null;
                    DriveInfo[] allDrives = DriveInfo.GetDrives();
                    foreach (DriveInfo d in allDrives)
                    {
                        if (d.DriveType == DriveType.Removable)
                        {
                            USBPath = d.Name;
                            Console.WriteLine("Drive {0}", d.Name);
                        }
                    }

                    if (USBPath == null || USBPath == string.Empty)
                    {
                        LogService.LogShowString("画面复制未检测到移动存储设备");
                        return;
                    }

                    string diretory = USBPath + "Image";
                    if (!Directory.Exists(diretory))
                    {
                        Directory.CreateDirectory(diretory);
                    }

                    string fileName = diretory + "\\" + DateTime.Now.ToString("yyyy.MM.dd-HH.mm.ss") + ".bmp";

                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        //截屏
                        g.CopyFromScreen(new System.Drawing.Point(0, 0), new System.Drawing.Point(0, 0), bmp.Size);

                        //保存为文件  ,注意格式是bai否正确.
                        bmp.Save(fileName);

                        //关闭对象
                        bmp.Dispose();

                        //关闭画笔
                        g.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 界面加载事件
        /// </summary>
        protected override void OnViewLoaded()
        {
            DirectViewEnable = _directViewEnable;
            CurrentDirectView = _currentDirectView;
            IsWorkTableVacuumOn = SDCManager.Instance.DeviceManager.PLCControler.IsStageVacuumOn();
            IsSystemIntialized = SDCManager.Instance.DeviceManager.PLCControler.IsSystemInitialized();
            IsCleanVacuumOn = SDCManager.Instance.DeviceManager.PLCControler.IsCleanBlowOn();          
            CutWaterIsOn = SDCManager.Instance.DeviceManager.PLCControler.IsCutWaterOpen();
            IsBladeSetupOn = !_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedNCS && !_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedNCS;

            SDCManager.Instance.DeviceManager.PLCControler.StatusChangeNotify -= PLCControler_StatusChangeNotify;
            SDCManager.Instance.DeviceManager.PLCControler.StatusChangeNotify += PLCControler_StatusChangeNotify;

            base.OnViewLoaded();
        }

        private void PLCControler_StatusChangeNotify(string obj)
        {
            switch (obj)
            {
                case "IsWorkTableVacuumOn":
                    IsWorkTableVacuumOn = SDCManager.Instance.DeviceManager.PLCControler.IsStageVacuumOn();
                    //if (!IsWorkTableVacuumOn)
                    //{
                    //    LogService.LogDebugInfo("加工物真空解除,当前加工无法继续");

                    //    var cutHelper = IoC.Get<CutHelper>();
                    //    cutHelper.CutPosData.ClearCHCutlineData();

                    //    SDCManager.Instance.ProcessData.SetCurrentProcessUnRecovery();
                    //}
                    break;
                case "IsSystemIntialized":
                    IsSystemIntialized = SDCManager.Instance.DeviceManager.PLCControler.IsSystemInitialized();
                    break;
                case "IsCleanVacuumOn":
                    IsCleanVacuumOn = SDCManager.Instance.DeviceManager.PLCControler.IsCleanBlowOn();
                    break;
                case "CutWaterIsOn":
                    CutWaterIsOn = SDCManager.Instance.DeviceManager.PLCControler.IsCutWaterOpen();
                    break;
            }
        }

        /// <summary>
        /// 底部菜单栏响应事件
        /// 恢复底部菜单栏显示
        /// </summary>
        /// <param name="message"></param>
        public void Handle(InitialDirectViewEventArgs message)
        {
            CurrentDirectView = message.DirectView;
            RouterHelper.ChangeCurrentDirectView(CurrentDirectView);
        }

        public void Handle(ForbidDirectViewEventArgs message)
        {
            DirectViewEnable = !message.IsForbid;
        }

        public void Handle(NeedNCSEventArgs message)
        {
            _currentDispatcher.Invoke((Action)delegate
            {
                try
                {
                    IsBladeSetupOn = !_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedNCS && !_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedNCS;
                }
                catch (Exception)
                {

                }
            }, null);
        }

        public void Handle(CanSystemInitialEventArgs message)
        {
            _currentDispatcher.Invoke((Action)delegate
            {
                try
                {
                    IsSystemInitialEnable = message.IsEnable;
                }
                catch (Exception)
                {

                }
            }, null);
        }


        /// <summary>
        /// 底部菜单栏响应事件
        /// 恢复底部菜单栏显示
        /// </summary>
        /// <param name="message"></param>
        public void Handle(MainViewSelectedPageChangeEvent message)
        {
            if (message.SelectePageName == RouterHelper.SemiVisionConfig)
            {
                CurrentDirectView = DirectViewType.LightValueAdjust;
                RouterHelper.ChangeCurrentDirectView(CurrentDirectView);
                return;
            }
            else
            {
                if(CurrentDirectView == DirectViewType.LightValueAdjust)
                {
                    CurrentDirectView = DirectViewType.None;
                    RouterHelper.ChangeCurrentDirectView(CurrentDirectView);
                    return;
                }
            }

            if (message.SelectePageName == RouterHelper.WaferBoxCondition)
            {
                CurrentDirectView = DirectViewType.WaferBoxCondition;
                RouterHelper.ChangeCurrentDirectView(CurrentDirectView);
            }
            else
            {
                if (CurrentDirectView == DirectViewType.WaferBoxCondition)
                {
                    CurrentDirectView = DirectViewType.None;
                    RouterHelper.ChangeCurrentDirectView(CurrentDirectView);
                }
            }


        }

        #endregion

        #region Destruct Function

        /// <summary>
        /// 析构函数
        /// </summary>
        ~DirectViewModel()
        {
            SDCManager.Instance.DeviceManager.PLCControler.StatusChangeNotify -= PLCControler_StatusChangeNotify;
            _eventAggregator.Unsubscribe(this);
        }

        #endregion
    }

    /// <summary>
    /// 初始底部菜单栏通知事件
    /// </summary>
    public class InitialDirectViewEventArgs : HandleEventArgs
    {
        public DirectViewType DirectView { get; set; } = DirectViewType.None;
        public InitialDirectViewEventArgs() { }
        public InitialDirectViewEventArgs(DirectViewType directView) 
        {
            DirectView = directView;
        }
    }

    /// <summary>
    /// 需要测高通知事件
    /// </summary>
    public class NeedNCSEventArgs : HandleEventArgs
    {
        public NeedNCSEventArgs()
        {
          
        }
    }

    /// <summary>
    /// 是否可以系统初始化通知事件
    /// </summary>
    public class CanSystemInitialEventArgs : HandleEventArgs
    {
        public bool IsEnable = true;
        public CanSystemInitialEventArgs(bool isEnable)
        {
            IsEnable = isEnable;
        }
    }


    /// <summary>
    /// 底面菜单栏显示
    /// </summary>
    public enum DirectViewType
    {
        None,

        /// <summary>
        /// 切割参数
        /// </summary>
        RecipeInfo,

        /// <summary>
        /// 非接触测高
        /// </summary>
        NonContactAltimetry,

        /// <summary>
        /// 光量调整
        /// </summary>
        LightValueAdjust,

        /// <summary>
        /// 晶片盒状况
        /// </summary>
        WaferBoxCondition,

        /// <summary>
        /// 日志信息
        /// </summary>
        LogInfo,
        /// <summary>
        /// 下料
        /// </summary>
        UnloadWafer,
        NCSClean,
        Other
    }


}
