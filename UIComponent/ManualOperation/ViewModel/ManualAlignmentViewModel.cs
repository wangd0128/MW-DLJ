using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.CommonAction;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.PatternTemplate.View;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Align;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.BLL.Process.TargetKerf;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.UIHelper;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MXSDC2023.UIComponent.ManualOperation.ViewModel
{
    /// <summary>
    /// 手动对准VM
    /// </summary>
    public class ManualAlignmentViewModel : Screen, IPage, IInjectionAware,IHandle<RefreshContinousImageEventArgs>
    {
        #region Fields

        /// <summary>
        /// 视觉参数设定
        /// </summary>
        private VisionSetAction _visionSetAction = null;

        /// <summary>
        /// 前一个页面名称
        /// </summary>
        private string _enterPage;

        /// <summary>
        /// 角度调整
        /// </summary>
        private ThetaAdjustAction _thetaAdjust;

        /// <summary>
        /// 业务对象
        /// </summary>
        private SDCManager _sdcManager;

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

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator _eventAggregator;

        /// <summary>
        /// 报警信息
        /// </summary>
        private AlarmVMContent _alarmVMContent;

        /// <summary>
        /// 手动对准执行队列
        /// </summary>
        private List<EChannelType> _manualAdjustQueue;

        /// <summary>
        /// 参数管理
        /// </summary>
        private IParamList _paramList;

        private CameraVisionViewModel _cameraVision;

        private bool isSaving = false;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "ManualAlignment";

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision
        {
            get => _cameraVision;
            set
            {
                _cameraVision = value;
                OnPropertyChanged(nameof(CameraVision));
            }
        }

        /// <summary>
        /// 基准线调整辅助
        /// </summary>
        [Inject]
        public BaseLineUIHelper BaseLineUIHelper { get; set; }

        /// <summary>
        /// 临时数据
        /// </summary>
        public ProcessTempData ProcessData { get; set; }

        private bool _isAutoAlignEnable = false;

        /// <summary>
        /// 自动对准启用
        /// </summary>
        public bool IsAutoAlignEnable
        {
            get => _isAutoAlignEnable;
            set
            {
                _isAutoAlignEnable = value;
                OnPropertyChanged(nameof(IsAutoAlignEnable));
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
                OnPropertyChanged(nameof(PageEnable));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="router">路由对象</param>
        /// <param name="parameterFile">参数对象</param>
        /// <param name="eventAggregator">事件聚合器</param>
        public ManualAlignmentViewModel(IParameterManager parameterFile, IEventAggregator eventAggregator)
        {
            _visionSetAction = new VisionSetAction(true);
            _sdcManager = SDCManager.Instance;
            _thetaAdjust = new ThetaAdjustAction(parameterFile, false);
            _thetaAdjust.RefreshRunningStatus -= ThetaAdjust_RefreshRunningStatus;
            _thetaAdjust.RefreshRunningStatus += ThetaAdjust_RefreshRunningStatus;

            ProcessData = _sdcManager.ProcessData;

            _eventAggregator = eventAggregator;

            _paramList = parameterFile as IParamList;
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            if (CameraVision.Device is null)
            {
                var hardwareDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
                CameraVision.Device = hardwareDevice;
            }

            //初始化操作低倍
            _thetaAdjust.ResetData();
            _thetaAdjust.InitialData(CameraVision.Device);
            _lowAngleCCD = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
            _highAngleCCD = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);

            _eventAggregator.Subscribe(this);

            BaseLineUIHelper.Initial(CameraVision);

            //界面加载时初始化
            IsAutoAlignEnable = _sdcManager.ProcessEnter.State == Models.EnumType.ProcessState.Stop && _sdcManager.ProcessAlignMotion.State == Models.EnumType.ProcessState.Stop;


            RouterHelper.FootVM.NoShowToolBox();
        }

        /// <summary>
        /// 界面Unload事件
        /// </summary>
        public void ManualAlignmentViewUnloaded()
        {
            _eventAggregator.Unsubscribe(this);

            BaseLineUIHelper.ReleaseMonitor();
        }

        /// <summary>
        /// 确认完成
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnEnterClick(object sender, RoutedEventArgs e)
        {
            try
            {
                IAxis thetaAxis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Theta);
                if (thetaAxis.State.Moving)
                {
                    return;
                }
                isSaving = true;
                if (CameraVision.Device == _lowAngleCCD)
                {
                    LogService.LogShowString("请切换到精相机");
                    return;
                }
                //增加防呆判断
                if (_thetaAdjust != null)
                {
                    if (_thetaAdjust.IsRunning)
                    {
                        LogService.LogShowString("角度拉直动作未执行完成，无法保存数据");
                        return;
                    }
                }

                var processTempData = IoC.Get<ProcessTempData>();
                //切入此界面认为在处理报警动作
                if (_manualAdjustQueue.Count > 0)
                {
                    var currentCH = ProcessData.UIShowChannel;
                    //EChannelType currentCH = _manualAdjustQueue.Dequeue();
                    _manualAdjustQueue.Remove(currentCH);
                    //将当前角度设置为当前CH角度
                    double currentThetaAngle = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Theta));

                    //设置计算切割道中所使用的值
                    double x = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X));
                    double y = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1));
                    Point curPoint = new Point(x, y);

                    ChannelInfoItem currentCHInfoItem = SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(w => w.WaferChannel == currentCH);
                    currentCHInfoItem.AngleOffset = currentThetaAngle - currentCHInfoItem.Angle;

                    //匹配当前应用配方
                    var paramList = IoC.Get<IParameterManager>() as IParamList;
                    var recipes = paramList.GetParameter<Recipes>();
                    RecipeItem recipeItem = recipes.Items.Find(w => w.PPID == recipes.CurrentRecipeName);

                    string recipeParentPath = "Recipes";

                    if (recipeItem != null)
                    {
                        recipeParentPath = recipeItem.ParentPath;
                    }

                    string recipePath = Path.Combine(recipeParentPath, Path.GetFileName(IoC.Get<IRecipeService>().CurApplyRecipePath));

                    LogService.LogInfoProcess($"ALM,{recipePath},{currentCH},{y:f5},{currentThetaAngle:f5}");

                    // Sub_Index下更新34的角度
                    if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.Sub_Index)
                    {
                        var ch3subIndexParam = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic()[EChannelType.CH3];
                        var ch4subIndexParam = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic()[EChannelType.CH4];
                        ChannelInfoItem ch3CHInfoItem = SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(w => w.WaferChannel == EChannelType.CH3);
                        ChannelInfoItem ch4CHInfoItem = SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(w => w.WaferChannel == EChannelType.CH4);

                        if (ch3subIndexParam != null&& ch3CHInfoItem != null)
                        {
                            if (ch3subIndexParam.BindingCH == "CH1" && currentCH == EChannelType.CH1)
                            {
                                ch3CHInfoItem.AngleOffset = currentCHInfoItem.AngleOffset;

                                if (currentCH == EChannelType.CH1)
                                {
                                    SDCManager.Instance.SetCHFirstPos(EChannelType.CH3, curPoint, false);

                                    ProcessData.SetFirstCutLinePos(EChannelType.CH3, curPoint);
                                }
                            }
                            else if (ch3subIndexParam.BindingCH == "CH2" && currentCH == EChannelType.CH2)
                            {
                                ch3CHInfoItem.AngleOffset = currentCHInfoItem.AngleOffset;

                                if (currentCH == EChannelType.CH2)
                                {
                                    SDCManager.Instance.SetCHFirstPos(EChannelType.CH3, curPoint, false);

                                    ProcessData.SetFirstCutLinePos(EChannelType.CH3, curPoint);
                                }
                            }
                        }
                        if (ch4subIndexParam != null && ch4CHInfoItem != null)
                        {
                            if (ch4subIndexParam.BindingCH == "CH1" && currentCH == EChannelType.CH1)
                            {
                                ch4CHInfoItem.AngleOffset = currentCHInfoItem.AngleOffset;

                                if (currentCH == EChannelType.CH1)
                                {
                                    SDCManager.Instance.SetCHFirstPos(EChannelType.CH4, curPoint, false);

                                    ProcessData.SetFirstCutLinePos(EChannelType.CH4, curPoint);
                                }
                            }
                            else if (ch4subIndexParam.BindingCH == "CH2" && currentCH == EChannelType.CH2)
                            {
                                ch4CHInfoItem.AngleOffset = currentCHInfoItem.AngleOffset;

                                if (currentCH == EChannelType.CH2)
                                {
                                    SDCManager.Instance.SetCHFirstPos(EChannelType.CH4, curPoint, false);

                                    ProcessData.SetFirstCutLinePos(EChannelType.CH4, curPoint);
                                }
                            }
                        }
                    }

                    SDCManager.Instance.SetCHFirstPos(currentCH, curPoint, false);

                    //若当前队列中还剩余待调整界面则旋转至对应Channel角度
                    if (_manualAdjustQueue.Count > 0)
                    {
                        EChannelType nextCH = _manualAdjustQueue.FirstOrDefault();

                        ChannelInfoItem channelInfoItem = SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(w => w.WaferChannel == nextCH);
                        double angle = channelInfoItem.Angle + channelInfoItem.AngleOffset;
                        

                        _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(thetaAxis, angle, false);
                        _sdcManager.ProcessData.CurrentChannel = nextCH;
                    }
                    else
                    {
                        _sdcManager.ProcessData.CurrentChannel =
                            _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.FirstOrDefault().WaferChannel;

                        foreach (var item in _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList)
                        {
                            bool isCurrentCHNeedAlign = true;

                            if (_sdcManager.ParamterManager.Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.Sub_Index)
                            {
                                Sub_IndexItem subIndexItem = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem;

                                var subIndexCHItem = subIndexItem.GetSubIndexDic()[item.WaferChannel];

                                var orderList = StringHelper.Four_digit_integer_parse(subIndexItem.ChOrder.ToString());

                                if (item.WaferChannel == EChannelType.CH3 || item.WaferChannel == EChannelType.CH4)
                                {
                                    isCurrentCHNeedAlign = false;
                                }
                            }

                            if ((!item.IsCHUsed) || (!isCurrentCHNeedAlign))
                            {
                                continue;
                            }

                            processTempData.CHAlignDic.Add(new CHAngleItem(item.WaferChannel, false));
                        }

                        foreach (var item in processTempData.CHAlignDic)
                        {
                            item.SetCurrentCHDone();
                        }

                        //修正完角度后需保存
                        _paramList.Write(SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem);

                        //更新配方内AngleOffset数据
                        IoC.Get<CutHelper>().SetCurrentIsAlignOk(true);

                        //手动对准动作完成后即认为需重新生成切割数据
                        var cutHelper = IoC.Get<CutHelper>();
                        if (cutHelper.CutCmdData != null)
                        {
                            LogService.LogDebugInfo("手动对准完成后清除历史切割数据");

                            cutHelper.CutPosData.ClearCHCutlineData();
                        }

                        MoveToCenterCutlineTask();
                    }
                }
                else
                {
                    foreach (var item in processTempData.CHAlignDic)
                    {
                        item.SetCurrentCHDone();
                    }

                    //修正完角度后需保存
                    _paramList.Write(SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem);

                    //处理报警流程 认为当前对位流程跳过 直接进入切割流程
                    if (_alarmVMContent != null)
                    {
                        _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Skip);
                        _alarmVMContent.ManualResetEvent.Set();
                    }

                    //手动对准动作完成后即认为需重新生成切割数据
                    var cutHelper = IoC.Get<CutHelper>();
                    if (cutHelper.CutCmdData != null)
                    {
                        LogService.LogDebugInfo("手动对准完成后清除历史切割数据");

                        cutHelper.CutPosData.ClearCHCutlineData();
                    }

                    if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
                    {
                        RouterHelper.Jump(RouterHelper.AutoCutStart);
                    }
                    else
                    {
                        RouterHelper.Jump(_enterPage);
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                isSaving = false;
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

                    var processTempData = IoC.Get<ProcessTempData>();

                    if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
                    {
                        RouterHelper.Jump(RouterHelper.AutoCutStart);
                    }
                    else
                    {
                        RouterHelper.Jump(_enterPage);
                    }

                    //处理报警流程 认为当前对位流程跳过 直接进入切割流程
                    if (_alarmVMContent != null)
                    {
                        _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Skip);
                        _alarmVMContent.ManualResetEvent.Set();
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    PageEnable = true;
                }
            });
        }

        public void MoveToCenterCutline()
        {
            var _deviceManager = DeviceManager.Instance;


            var _semiMotion = IoC.Get<SemiMotion>();
            var _safeAxisMotion = IoC.Get<SafeAxisMotion>();
            var _processTempData = IoC.Get<ProcessTempData>();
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

            _safeAxisMotion.SafeAbsoluteMove(thetaAxis, angle, false);
            _semiMotion.MoveToCameraFocusPos(_deviceManager.Camera_Hight.Id, FocusType.Normal, false, false);
            _safeAxisMotion.SafeAbsoluteMove(xAxis, culineX, false);
            _safeAxisMotion.SafeAbsoluteMove(y1Axis, culineY, false);

            thetaAxis.WaitPosition(60 * 1000);
            xAxis.WaitPosition(60 * 1000);
            y1Axis.WaitPosition(60 * 1000);
            z1Axis.WaitPosition(60 * 1000);
            LogService.LogDebugInfo($"移动切割道位置成功({culineX:f5},{culineY:f5})");
        }


        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnStopClick(object sender, RoutedEventArgs e)
        {
            //TODO:2024.3.6(王伟、黄翔)产品暂时不提供该功能说明，后续再开发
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
        /// 基准先放大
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
        /// 页面导航处理
        /// </summary>
        /// <param name="args">参数组</param>
        public void BeforePush(params object[] args)
        {
            InitialAlignQueue();
            CameraVision.focusType = FocusType.Normal;
            //切入手动对准时，自动旋转至CH1面角度
            ChannelInfoItem channelInfoItem = _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(w => w.WaferChannel == _manualAdjustQueue.FirstOrDefault());
            double angle = channelInfoItem.Angle + channelInfoItem.AngleOffset;

            //设定光源亮度
            var alignParam = _sdcManager.ParamterManager.Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(r => r.CurrentCH == _manualAdjustQueue.FirstOrDefault());
            SDCManager.Instance.ProcessData.CancelResetEvent.Reset();
            _visionSetAction.IsManual = true;
            var sb = new StringBuilder();
            sb.Append(alignParam.CurrentCH.ToString() + " : [");
            sb.Append(string.Join(",", alignParam.LightConfigItemCollection.Select(p => p.Name + " : " + p.Value)));
            sb.Append(alignParam.CurrentCH.ToString() + "]  ");
            LogService.LogDebugInfo($"光量验证: {sb.ToString()}");
            _visionSetAction.SetInput(new VisionSetActionInput()
            {
                LowOrHighCam = false,
                Exposure = (int)alignParam.Exposure,
                Gain = (int)alignParam.Gain,
                DirLight = alignParam.LightConfigItemCollection[0].Value,//直光
                OblLightX = alignParam.LightConfigItemCollection[1].Value,//斜光X
                OblLightY = alignParam.LightConfigItemCollection[2].Value,//斜光Y
            });
            _visionSetAction.DoAsync();

            TaskHelper.TaskRunWithoutToken("ManualAlignTurnToAngleTask", () =>
            {
                PageEnable = false;

                IAxis thetaAxis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Theta);

                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(thetaAxis, angle, true);

                _visionSetAction.WaitAsyncFinish();
            },
            ()=>
            {
                PageEnable = true;
            });
            if (args.Length > 0)
            {
                _enterPage = args[0].ToString();
            }

            if (args.Length > 1)
            {
                _alarmVMContent = args[1] as AlarmVMContent;
            }


            //移动至左侧位置
            MoveToInitialPos();
        }

        /// <summary>
        /// 光量
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void LightAdjustmentCmd(object sender, RoutedEventArgs e)
        {
            if (_isRunning)
            {
                return;
            }

            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, FocusType.Normal);
        }

        /// <summary>
        /// 对焦
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void FocusAdjustmentCmd(object sender, RoutedEventArgs e)
        {
            if (_isRunning)
            {
                return;
            }

            if (CameraVision.Device == _sdcManager.DeviceManager.GetLowHighDeviceGroup(true))
            {
                LogService.LogShowString("当前观测相机为粗定位相机，无法进行对焦动作");
                return;
            }

            CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
            RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVision.Device, false, FocusType.Normal);
        }

        /// <summary>
        /// 倍率切换
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnCameraChangeClick(object sender, RoutedEventArgs e)
        {
            if (_isRunning)
            {
                return;
            }

            //相机切换线程
            TaskHelper.TaskRunWithoutToken("CameraChange",() =>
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

                    _thetaAdjust.InitialData(CameraVision.Device);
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
        /// 返回
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void GoBack()
        {
            _thetaAdjust.ResetData();

            if (_isRunning)
            {
                LogService.LogShowString("设备运行中，请稍后！");
                return;
            }

            if (_enterPage != null)
            {
                RouterHelper.Jump(_enterPage);
            }
        }

        /// <summary>
        /// 参数注入后触发的方法
        /// </summary>
        public void ParametersInjected()
        {
            CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
        }

        /// <summary>
        /// 自动对准
        /// </summary>
        public void AutoAlignClick()
        {
            TaskHelper.TaskRunWithoutToken("AutoAlignTask", () =>
             {
                 if (!IsAutoAlignEnable)
                 {
                     return;
                 }

                 //判断参数设置内对准功能是否开启
                 if (!SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.AlignIsWork)
                 {
                     LogService.LogShowString("参数设置-功能选择-对准功能未开启，无法进行自动对准");
                     return;
                 }

                 if (!SDCManager.Instance.MotionBaseCheck.Check())
                 {
                     return;
                 }

                 Application.Current.Dispatcher.Invoke(() =>
                 {
                     //切入自动对准界面
                     RouterHelper.Jump(RouterHelper.AutoAlignVision, RouterHelper.ManualAlignment, true);
                 });

                 if (SDCManager.Instance.ProcessEnter.StartAlign())
                 {
                     RouterHelper.PageNameBeforeStart = RouterHelper.ManualAlignment;
                 }
             });
        }

        /// <summary>
        /// 切换相机界面显示
        /// </summary>
        /// <param name="message">相机切换信息</param>
        public void Handle(RefreshContinousImageEventArgs message)
        {
            var device = SDCManager.Instance.DeviceManager.GroupService.Devices.Find(w => w.Camera.Id == message.CameraId);

            Application.Current.Dispatcher.Invoke(() =>
            {
                CameraVision.Device = device;
            });
        }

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

        private void InitialAlignQueue()
        {
            _manualAdjustQueue = new List<EChannelType>();

            for (int i = 0; i < _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Count; i++)
            {
                if (_sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList[i].WaferChannel == EChannelType.CH1
                    || _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList[i].WaferChannel == EChannelType.CH2)
                {
                    bool isCurrentCHNeedAlign = true;

                    if (_sdcManager.ParamterManager.Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.Sub_Index)
                    {
                        Sub_IndexItem subIndexItem = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem;

                        var subIndexCHItem = subIndexItem.GetSubIndexDic()[_sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList[i].WaferChannel];

                        var orderList = StringHelper.Four_digit_integer_parse(subIndexItem.ChOrder.ToString());

                        bool skipCurrentCH = !orderList.Contains((int)subIndexCHItem.ChannelType + 1);

                        if ((!subIndexCHItem.EnableCH) || subIndexCHItem.BindingCH != "None" || skipCurrentCH)
                        {
                            isCurrentCHNeedAlign = false;
                        }
                    }

                    if ((!_sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList[i].IsCHUsed) || (!isCurrentCHNeedAlign))
                    {
                        continue;
                    }

                    if (_sdcManager.ParamterManager.Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.A || _sdcManager.ParamterManager.Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.A_UP)
                    {
                        if (_sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList[i].WaferChannel > EChannelType.CH2)
                            continue;
                    }

                    _manualAdjustQueue.Add(_sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList[i].WaferChannel);
                }
            }
        }

        /// <summary>
        /// 重新移动至拍照位置
        /// </summary>
        private async void MoveToInitialPos()
        {
            await Task.Factory.StartNew(() =>
            {
                try
                {
                    PageEnable = false;

                    Point waferCenterRealPt = Algorithm.Instance.GetPlateRotateCenterRealPos();

                    //获取配方数据振幅
                    WaferInfoRecipe waferInfoRecipe = _sdcManager.ParamterManager.Parameter.WaferInfoItem;
                    double diameter = waferInfoRecipe.Diameter;

                    AlignInfoRecipe alignInfoRecipe = _sdcManager.ParamterManager.Parameter.AlignInfoItem;
                    double adjustPercent = alignInfoRecipe.ThetaAdjustXAmplitudePercent;

                    ChannelInfoItem channelInfoItem = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == EChannelType.CH1);

                    double angle = channelInfoItem.Angle + channelInfoItem.AngleOffset;

                    double range = diameter * adjustPercent / 100 / 2;

                    Point waferCenterRulerPt = Algorithm.Instance.GetRulerByReal(CameraVision.Device.Camera.Id, waferCenterRealPt);

                    _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(CameraVision.Device.AxisX, waferCenterRulerPt.X - range, false);
                    _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(CameraVision.Device.AxisY, waferCenterRulerPt.Y, false);

                    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(CameraVision.Device.Camera.Id, FocusType.Normal);

                    CameraVision.Device.AxisX.WaitPosition();
                    CameraVision.Device.AxisY.WaitPosition();
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex, true);
                    //LoggerProxyService.Instance.LoggerException(ex);
                    // MessageBox.Show(ex.Message);
                }
                finally
                {
                    PageEnable = true;
                }
            });
        }

        #endregion

        #region Destruct Function

        /// <summary>
        /// 析构函数
        /// </summary>
        ~ManualAlignmentViewModel()
        {
            if (_thetaAdjust != null)
            {
                _thetaAdjust.RefreshRunningStatus -= ThetaAdjust_RefreshRunningStatus;
            }
        }

        #endregion
    }
}
