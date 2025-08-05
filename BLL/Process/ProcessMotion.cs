using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.AlarmManager;
using MwFramework.Procedure;
using MXSDC2023.AttributeCenter;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Permission;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.TargetKerf;
using MXSDC2023.BLL.Process.WarmUp;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.PublishEvent;
using MXSDC2023.UIComponent.ManualOperation.ViewModel;
using MXSDC2023.UIComponent.ProcessOperation.Alarm.View;
using Stylet;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Shapes;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.BLL.Process
{
    /// <summary>
    /// motion entry class
    /// </summary>
    public class ProcessMotion
    {
        #region Event

        /// <summary>
        /// 流程状态更新
        /// </summary>
        public Action<ProcedureState, ProcedureState> ProcessStateChanged { get; set; }

        /// <summary>
        /// 项目自定义流程状态变化事件
        /// </summary>
        public event Action<ProcessState> FullProcessStateChanged;

        /// <summary>
        /// 流程引擎流程状态变化事件
        /// </summary>
        public event Action<ProcessState> StepSolverStateChanged;

        #endregion

        #region Fields

        /// <summary>
        /// 行业平台硬件
        /// </summary>
        private SemiMotion _semiMotion = null;

        /// <summary>
        /// process manager engine
        /// </summary>
        private ScriptEngine _processEngine;

        /// <summary>
        /// process step manager
        /// </summary>
        protected ProcedureSolver _stepSolver;

        /// <summary>
        /// framework project manager
        /// </summary>
        private IProjectManager _projectManager = null;

        /// <summary>
        /// 流程临时数据
        /// </summary>
        protected ProcessTempData _processTempData = null;

        /// <summary>
        /// 切割辅助
        /// </summary>
        private CutHelper _cutHelper = null;

        /// <summary>
        /// 硬件对象
        /// </summary>
        protected DeviceManager _deviceManager = null;

        /// <summary>
        /// 参数对象
        /// </summary>
        private SDCParameter _sdcParamter = null;

        /// <summary>
        /// target/kerf特征点移动
        /// </summary>
        private MoveToTargetPointAction _moveToTargetPointAction = new MoveToTargetPointAction();

        /// <summary>
        /// 上料运行中
        /// </summary>
        private bool _loadStepRunning = false;

        /// <summary>
        /// 流程启动模式
        /// </summary>
        private ProcessOpType _processOpType = ProcessOpType.AutoCut;

        /// <summary>
        /// 暂停过程中是否执行过切割
        /// （若暂停过程中执行过切割，则需要清除切割数据）
        /// </summary>
        private bool _isExecutedCut = false;

        /// <summary>
        /// 指示对位流程是否正常完成
        /// </summary>
        private bool isAlignOk;

        /// <summary>
        /// 需要清除切割道标识判断标记
        /// </summary>
        private IRouter _router = null;

        /// <summary>
        /// 是否需要清除已完成Ids，暂时没用上
        /// </summary>
        private bool _isNeedClearFinishIds = false;

        /// <summary>
        /// 是否为内部调用暂停逻辑标识(恢复/重新开始流程时将标记复位)
        /// </summary>
        protected bool _isLogicalPauseFlag = false;

        public bool _isProcessStateStopToPause=false;

        /// <summary>
        /// 当次流程执行异常标识
        /// </summary>
        private bool _isError = false;

        /// <summary>
        /// CIM服务
        /// </summary>
        private CimService _cimService = null;

        /// <summary>
        /// 线程锁
        /// </summary>
        private static object _lockObj = new object();

        #endregion

        #region Propertys


        private ProcessState state = ProcessState.Stop;

        /// <summary>
        /// 运行状态
        /// </summary>
        public ProcessState State { get {
                return state;
            } set
            {
                state = value;
                LogService.LogDebugInfo($"state : {state}");
            }
        } 

        /// <summary>
        /// 运行流程类型
        /// </summary>
        public ProcessOpType OperateType
        {
            get
            {
                return _processOpType;
            }
        }

        /// <summary>
        /// 界面二次判断辅助处理信号量
        /// </summary>
        public AutoResetEventEx<bool> WaitForSecondConfirm { get; private set; } = new AutoResetEventEx<bool>(false);

        /// <summary>
        /// 是否cim开始
        /// </summary>
        public bool IsCimStart { get; set; } = false;

        /// <summary>
        /// 是否正常结束加工
        /// </summary>
        public bool IsNormalStop { get;  set; } = false;

        public bool IsSetCompleteOfProcess { get; set; } = false;

        /// <summary>
        /// 自动磨刀流程进行中
        /// </summary>
        public bool IsAutoSharpening { get; set; } = false;


        /// <summary>
        /// 
        /// </summary>
        public bool IsAlarmCutPause { get; set; } = false;


        public bool IsCutPauseLoading {  get; set; } = false;

        #endregion

        #region Initialize Function

        /// <summary>
        /// initialize function
        /// </summary>
        public ProcessMotion()
        {
            _projectManager = IoC.Get<IProjectManager>();
            _semiMotion = IoC.Get<SemiMotion>();
            _processTempData = IoC.Get<ProcessTempData>();
            _cutHelper = IoC.Get<CutHelper>();
            _cimService = IoC.Get<CimService>();
            _deviceManager = DeviceManager.Instance;
            _sdcParamter = ParameterManager.Instance.Parameter;

            CimService.GetProcessStateEvent = () => this.State;
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 初始化流程引擎
        /// </summary>
        /// <param name="isVertifyAlign"></param>
        public void InitialStepSolver(bool isVertifyAlign = false)
        {
            if (!isVertifyAlign)
            {
                _processEngine = new ScriptEngine();
                _processEngine.CreateStateMachineByFile("Procedure.mwstate");
                _stepSolver = new ProcedureSolver(_processEngine.GetState("Start"), _processEngine.GetEvent("EndEvent"));
            }
            else
            {
                _processEngine = new ScriptEngine();
                _processEngine.CreateStateMachineByFile("AlignVertify.mwstate");
                _stepSolver = new ProcedureSolver(_processEngine.GetState("AlignVertifyStart"), _processEngine.GetEvent("AlignVertifyEndEvent"));
            }

            _stepSolver.ProcedureExceptionEvent += StepSolver_ProcedureExceptionEvent;
            _stepSolver.SolverStateChanged += StepSolver_SolverStateChanged;
            _stepSolver.ProcedureStateChanged += StepSolver_ProcedureStateChanged;
            _stepSolver.ProcedureStateExitChanged += StepSolver_ProcedureStateExitChanged;
        }

        /// <summary>
        /// 全自动加工
        /// </summary>
        /// <param name="recipeInfoItem">切割参数</param>
        /// <param name="sub_Index">Sub_Index参数</param>
        /// <param name="alignInfo">对准参数</param>
        /// <returns>
        /// true : 开始执行
        /// <br/>
        /// false: 未开始
        /// </returns>
        public bool StartAutoProcess(RecipeInfoItem recipeInfoItem, Sub_IndexItem sub_Index, AlignInfoRecipe alignInfo)
        {
            if (State != ProcessState.Stop)
            {
                string opStr = AttributeHelper.GetAttributeFromObj<DescriptionAttribute>(_processTempData.OperationType).Description;

                //运行中
                LogService.LogShowString($"{opStr}正在执行中，请先执行终止动作！");
                return false;
            }

            //确认刀片状态
            if (!CheckBladeModel())
            {
                return false;
            }

            //判断设备状态
            //if (SDCManager.Instance.DeviceManager.PLCControler.IsSingleStep())
            //{
            //    LogService.LogShowString("当前在单步模式中！无法进行全自动切割");
            //    return false;
            //}

            //判断加工盘破真空后部分操作是否执行
            if (!IsProcessEnableAfterSTChangeCheck())
            {
                return false;
            }

            //首次启动时需判断CIM状态 TODO

            //确认安全门状态
            if (!SDCManager.Instance.DeviceManager.PLCControler.IsCutSafeState(true))
            {
                LogService.LogShowString("切割安全门打开，请关闭后重试!");
                return false;
            }

            //修改参数保存
            SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Write();
            SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter.Write();

            //发送料盒上料以及料检参数至PLC
            SDCParameter sdcParameter = SDCManager.Instance.ParamterManager.Parameter;

            SDCManager.Instance.DeviceManager.PLCControler.SetLoadLayerIndex(sdcParameter.ProcessSettingParameter.Item.StartLayer, sdcParameter.ProcessSettingParameter.Item.EndLayer);
            SDCManager.Instance.DeviceManager.PLCControler.SetInspectLayer(sdcParameter.ProcessSettingParameter.Item.StartWaferCheck, sdcParameter.ProcessSettingParameter.Item.IntervalWaferCheck);

            if (_sdcParamter.RecipeInfoItem == null)
            {
                LogService.LogShowString("未选择配方，请选择配方后执行！");
                return false;
            }

            if (_sdcParamter.RecipeInfoItem.OWaferSize != _sdcParamter.SDCSizeChangeParameter.CurrentFrame.WaferSize)
            {
                string recipeWaferSize = AttributeHelper.GetAttributeFromObj<DescriptionAttribute>(_sdcParamter.RecipeInfoItem.OWaferSize).Description;
                string frameWaferSize = AttributeHelper.GetAttributeFromObj<DescriptionAttribute>(_sdcParamter.SDCSizeChangeParameter.CurrentFrame.WaferSize).Description;

                LogService.LogShowString($"配方中设定晶圆尺寸{recipeWaferSize}，与当前应用料盒尺寸{frameWaferSize}不符，无法进行全自动作业");
                return false;
            }
            _processOpType = ProcessOpType.AutoCut;
            //全自动流程Check
            if (!Check())
            {
                return false;
            }

            //if(!CheckStationWaferInfo())
            //{
            //    return false;
            //}

            bool isContinueCut = _processTempData.IsContinueCut;

            //当前为非继续切割时检测料盒更新状态
            if (!isContinueCut)
            {
                if (!SDCManager.Instance.DeviceManager.PLCControler.IsCassetteUpdated() && !SDCManager.Instance.DeviceManager.PLCControler.IsAllStationsExist())
                {
                    LogService.LogShowString("料盒未更新，无法进行全自动加工,自动更新料盒");
                    //return false;
                    try
                    {
                        if (SDCManager.Instance.DeviceManager.CassetteControl != null)
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.SetNewBoxOn();
                            SDCManager.Instance.CimService.NewCassette(Maxwell.CIM.JsonSocketData.eEqStatus.IDLE);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogService.LogShowString(ex.Message);
                    }
                }

                //非继续切割时清空当前次加工计数
                _cutHelper.CutPosData.CurrentProductId = 0;

                _cutHelper.CutPosData.UnloadCheck = false;

                //非继续切割情况下需清除软急停标识
                _sdcParamter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggered = false;
                _sdcParamter.ProcessOperationStatus.RuntimeSettingItem.IsEmergencyTriggered = false;
            }

            /*在此处Check,因为部分参数会刷新到流程缓存中,影响Check的逻辑依据参数*/
            var isStart = false;

            if (AutoCutCheck(isContinueCut))
            {
                if (!isContinueCut)
                {
                    _cutHelper.ClearSetUpSharpenIndex();
                }
                _processTempData.Reset();

                _processTempData.IsContinueCut = isContinueCut;

                //SubIndex切割
                if (recipeInfoItem.CutMode == CutMode.Sub_Index && (alignInfo.AlignModel == EAlignMode.Normal || alignInfo.AlignModel == EAlignMode.Micro_Align))
                {
                    Dictionary<EChannelType, double> stepDic = new Dictionary<EChannelType, double>();
                    var indexStrArray = sub_Index.ChOrder.ToString().ToCharArray();
                    var subIndexCHParam = sub_Index.GetSubIndexDic();
                    foreach (var item in indexStrArray)
                    {
                        int subIndex = 0;
                        if (int.TryParse(item.ToString(), out subIndex))
                        {
                            var channelType = (EChannelType)(subIndex - 1);

                            //自己启用or有binding并且Binding启用
                            //if (subIndexCHParam[channelType].EnableCH || subIndexCHParam[channelType].BindingCH != "None" && subIndexCHParam[(EChannelType)System.Enum.Parse(typeof(EChannelType), subIndexCHParam[channelType].BindingCH)].EnableCH)

                            //sub下暂时不考虑None
                            if (subIndexCHParam[channelType].EnableCH)
                            {
                                if ((channelType == EChannelType.CH3 || channelType == EChannelType.CH4) && subIndexCHParam[channelType].BindingCH == "None")
                                    break;
                                stepDic.Add(channelType, subIndexCHParam[channelType].CutLinesList.Sum(r => r.Step));
                                _processTempData.SetCuttingParameter(channelType, subIndexCHParam[channelType].CutLinesList[0].Z1CutHight, subIndexCHParam[channelType].CutLinesList[0].Z2CutHight, subIndexCHParam[channelType].CutLinesList[0].Speed, subIndexCHParam[channelType].CutMethod,
                                    recipeInfoItem.CutMode, (CutDirection)(int)subIndexCHParam[channelType].CutDirection, alignInfo.AlignModel);
                            }
                        }
                        else
                        {
                            throw new Exception($"SubIndex 模式切割顺序转换Int无效，转换值：{item}");
                        }
                    }

                    _processTempData.SetSpindleRev(recipeInfoItem.SpindleRevZ1, recipeInfoItem.SpindleRevZ2);
                    _processTempData.SetCHStep(stepDic, stepDic.Keys.ToList());
                }
                else
                {
                    //普通切割，后续待扩展
                    _processTempData.SetCuttingParameter(EChannelType.CH1, recipeInfoItem.DownLengthZ1, recipeInfoItem.DownLengthZ2, recipeInfoItem.CutSpeed, recipeInfoItem.CutMethod, recipeInfoItem.CutMode, recipeInfoItem.CutDirection, alignInfo.AlignModel);
                    _processTempData.SetCuttingParameter(EChannelType.CH2, recipeInfoItem.DownLengthZ1, recipeInfoItem.DownLengthZ2, recipeInfoItem.CutSpeed, recipeInfoItem.CutMethod, recipeInfoItem.CutMode, recipeInfoItem.CutDirection, alignInfo.AlignModel);
                    _processTempData.SetSpindleRev(recipeInfoItem.SpindleRevZ1, recipeInfoItem.SpindleRevZ2);
                    Dictionary<EChannelType, double> stepDic = new Dictionary<EChannelType, double>();
                    if (recipeInfoItem.CHOrder == CHOrder.CH1isFirst)
                    {
                        stepDic.Add(EChannelType.CH1, recipeInfoItem.Ch1Index);
                        stepDic.Add(EChannelType.CH2, recipeInfoItem.Ch2Index);
                    }
                    else
                    {
                        stepDic.Add(EChannelType.CH2, recipeInfoItem.Ch2Index);
                        stepDic.Add(EChannelType.CH1, recipeInfoItem.Ch1Index);
                    }

                    _processTempData.SetCHStep(stepDic, stepDic.Keys.ToList());
                }

                WarmUpAction warmUpAction = IoC.Get<WarmUpAction>();
                warmUpAction.Do();

                //重置全自动开始前ncs标志， isContinueCut = true也没事
                _processTempData.IsSetupBeforeStarting = false;
                isStart = Start(ProcessOpType.AutoCut);
            }

            return isStart;
        }

        /// <summary>
        /// 手动-自动切割
        /// </summary>
        /// <param name="recipeInfoItem">切割参数</param>
        /// <param name="alignInfo">对准参数</param>
        /// <param name="sub_Index">SubIndex参数</param>
        /// <param name="autoCuttingParameter">界面参数</param>
        /// <param name="isContinueCut">继续切割？</param>
        /// <returns>
        /// true : 开始执行
        /// <br/>
        /// false: 未开始
        /// </returns>
        public bool StartManualFullCut(RecipeInfoItem recipeInfoItem, AlignInfoRecipe alignInfo, Sub_IndexItem sub_Index, AutoCuttingViewModelParameter autoCuttingParameter, bool isContinueCut, string from = "Start")
        {
            if (State != ProcessState.Stop)
            {
                string opStr = AttributeHelper.GetAttributeFromObj<DescriptionAttribute>(_processTempData.OperationType).Description;

                //运行中
                LogService.LogShowString($"{opStr}正在执行中，请先执行终止动作！");
                return true;
            }

            //确认刀片状态
            if (!CheckBladeModel())
            {
                return false;
            }
            //判断加工盘破真空后部分操作是否执行
            if (!IsProcessEnableAfterSTChangeCheck(from))
            {
                return false;
            }

            /*在此处Check,因为部分参数会刷新到流程缓存中, 影响Check的逻辑依据参数*/
            var isStart = false;

            if (AutoCutCheck(isContinueCut))
            {
                SetManualFullData(recipeInfoItem, alignInfo, sub_Index, autoCuttingParameter, isContinueCut);

                _processOpType = ProcessOpType.SingleCut;

                if (!Check(isContinueCut))
                {
                    return false;
                }

                WarmUpAction warmUpAction = IoC.Get<WarmUpAction>();
                warmUpAction.Do();
                isStart = Start(ProcessOpType.SingleCut);
            }

            return isStart;
        }

        /// <summary>
        /// 纯手动切割
        /// </summary>
        /// <param name="currentPoint">首刀位置</param>
        /// <param name="cutNub">切割刀数</param>
        /// <param name="cutDirection">切割方向</param>
        /// <param name="channelType">切割通道</param>
        /// <param name="recipeInfoItem">配方参数</param>
        /// <param name="z1Height">UI参数-Z1刀高</param>
        /// <param name="z2Height">UI参数-Z2刀高</param>
        /// <param name="speed">UI参数-切割速度</param>
        /// <param name="offset">UI参数-切割偏移</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool StartManualCut(Point currentPoint, int cutNub, CutDirection cutDirection, EChannelType channelType, RecipeInfoItem recipeInfoItem, Sub_IndexItem sub_Index, double z1Height, double z2Height,double speed,double offset)
        {
            if (State != ProcessState.Stop)
            {
                string opStr = AttributeHelper.GetAttributeFromObj<DescriptionAttribute>(_processTempData.OperationType).Description;

                //运行中
                LogService.LogShowString($"{opStr}正在执行中，请先执行终止动作！");
                return true;
            }

            //确认刀片状态
            if (!CheckBladeModel())
            {
                return false;
            }
            try
            {
                if (recipeInfoItem.CutMode == CutMode.Sub_Index)
                {
                    var subIndexCHParam = sub_Index.GetSubIndexDic();
                    if (subIndexCHParam[channelType].EnableCH)
                    {
                        if (subIndexCHParam[channelType].CutMethod == CutMethod.Dual)
                        {
                            LogService.LogShowString("手动切割Dual模式无法切割");
                            return false;
                        }
                        if (subIndexCHParam[channelType].CutMethod == CutMethod.Step && cutDirection == CutDirection.Front)
                        {
                            LogService.LogShowString("Step模式无法向前切割");
                            return false;
                        }
                    }
                }
                else
                {
                    if (recipeInfoItem.CutMethod == CutMethod.Dual)
                    {
                        LogService.LogShowString("手动切割Dual模式无法切割");
                        return false;
                    }
                    if (recipeInfoItem.CutMethod == CutMethod.Step && cutDirection == CutDirection.Front)
                    {
                        LogService.LogShowString("Step模式无法向前切割");
                        return false;
                    }
                }


                    //判断加工盘破真空后部分操作是否执行
                if (!IsProcessEnableAfterSTChangeCheck())
                {
                    return false;
                }

                _cutHelper.ClearSetUpSharpenIndex();
                _processTempData.Reset();
                _processTempData.ManualCutOffset = offset;
                SDCManager.Instance.SetCHFirstPos(channelType, currentPoint, false);
                Dictionary<EChannelType, double> stepDic = null;

               
                if (recipeInfoItem.CutMode == CutMode.Sub_Index)
                {
                    
                    stepDic = new Dictionary<EChannelType, double>();
                    var subIndexCHParam = sub_Index.GetSubIndexDic();
                    //sub下暂时不考虑None
                    if (subIndexCHParam[channelType].EnableCH)
                    {
                        if ((channelType == EChannelType.CH3 || channelType == EChannelType.CH4) && subIndexCHParam[channelType].BindingCH == "None")
                            throw new Exception($"{channelType}需要绑定CH1或CH2！"); ;
                        stepDic.Add(channelType, subIndexCHParam[channelType].CutLinesList.Sum(r => r.Step));
                        _processTempData.SetManualCuttingParameter(channelType, subIndexCHParam[channelType].CutLinesList[0].Z1CutHight, 
                            subIndexCHParam[channelType].CutLinesList[0].Z2CutHight, subIndexCHParam[channelType].CutLinesList[0].Speed, subIndexCHParam[channelType].CutMethod,
                            recipeInfoItem.CutMode, cutDirection, EAlignMode.Normal, cutNub);
                    }
                }
                else
                {
                    _processTempData.SetManualCuttingParameter(channelType, z1Height, z2Height, speed, recipeInfoItem.CutMethod, recipeInfoItem.CutMode, cutDirection, EAlignMode.Normal, cutNub);
                    if (channelType == EChannelType.CH1)
                    {
                        stepDic = new Dictionary<EChannelType, double>() { { EChannelType.CH1, recipeInfoItem.Ch1Index } };
                    }
                    else if (channelType == EChannelType.CH2)
                    {
                        stepDic = new Dictionary<EChannelType, double>() { { EChannelType.CH2, recipeInfoItem.Ch2Index } };
                    }
                    else
                    {
                        throw new Exception($"{channelType}的步进获取需要进行扩展！");
                    }
                }
                _processTempData.SetSpindleRev(recipeInfoItem.SpindleRevZ1, recipeInfoItem.SpindleRevZ2);

                _processTempData.SetCHStep(stepDic, new List<EChannelType>() { channelType });

                _processOpType = ProcessOpType.ManualCut;

                if (!Check())
                {
                    return false;
                }

                return Start(ProcessOpType.ManualCut);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 开始磨刀
        /// </summary>
        /// <param name="mainAxis">动作轴</param>
        /// <param name="direction">磨刀方向</param>
        /// <param name="sharpenPoint">下刀位置</param>
        /// <param name="parameter">磨刀参数</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool StartSharpen(MainAxis mainAxis, CutDirection direction, Point sharpenPoint, BladeSharpenParameterItem parameter)
        {
            if (State != ProcessState.Stop)
            {
                string opStr = AttributeHelper.GetAttributeFromObj<DescriptionAttribute>(_processTempData.OperationType).Description;

                //运行中
                LogService.LogShowString($"{opStr}正在执行中，请先执行终止动作！");
                return true;
            }

            try
            {
                _cutHelper.ClearSetUpSharpenIndex();
                _processTempData.Reset();

                //[bugfix][B03614]剔除非法数据
                var sections = parameter.GetSharpenSections().Where(x => x.Speed > 0 && x.Lines > 0).ToList();

                int count = parameter.BladeSharpenCount;//Math.Min(parameter.BladeSharpenCount, sections.Sum(r => r.Lines));

                _processTempData.SetSharpenParameter(_processTempData.CurrentChannel, parameter.XLength, parameter.YLength, sections,
                    sharpenPoint, parameter.BladeUpZ1Value, parameter.BladeUpZ2Value, count, mainAxis == MainAxis.Z1 ? CutMethod.Z1 : CutMethod.Z2,
                    CutMode.A, direction);
                _processTempData.SetSpindleRev((float)parameter.SpinnerSpeedZ1, (float)parameter.SpinnerSpeedZ2);
                _processTempData.SetCHStep(new Dictionary<EChannelType, double>() { { _processTempData.CurrentChannel, parameter.Step } }, new List<EChannelType>() { _processTempData.CurrentChannel });

                _processOpType = ProcessOpType.Sharpen;

                //手动磨刀前对刀片寿命进行卡控
                if (!SDCManager.Instance.BladeManager.CanBladeAxisUse(mainAxis))
                {
                    return false;
                }

                return Start(ProcessOpType.Sharpen);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
        }

        /// <summary>
        /// 开始全自动对位
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool StartAlign()
        {
            if (State != ProcessState.Stop)
            {
                string opStr = AttributeHelper.GetAttributeFromObj<DescriptionAttribute>(_processTempData.OperationType).Description;

                //运行中
                LogService.LogShowString($"{opStr}正在执行中，请先执行终止动作！");
                return true;
            }

            try
            {
                if (!CheckWaferSubIndexParam())
                {
                    return false;
                }

                RecipeInfoItem recipeInfoItem = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;
                Dictionary<EChannelType, double> stepDic = new Dictionary<EChannelType, double>();
                if (recipeInfoItem.CHOrder == CHOrder.CH1isFirst)
                {
                    stepDic.Add(EChannelType.CH1, recipeInfoItem.Ch1Index);
                    stepDic.Add(EChannelType.CH2, recipeInfoItem.Ch2Index);
                }
                else
                {
                    stepDic.Add(EChannelType.CH2, recipeInfoItem.Ch2Index);
                    stepDic.Add(EChannelType.CH1, recipeInfoItem.Ch1Index);
                }

                _processTempData.SetCHStep(stepDic, stepDic.Keys.ToList());


                _processOpType = ProcessOpType.Align;
                _processTempData.Reset();

                return Start(ProcessOpType.Align);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
        }

        /// <summary>
        /// 逻辑暂停（用于处理非操作员暂停加工流程的情况）
        /// </summary>
        public void LogicalPause()
        {
            if (!IoC.Get<CustomizeAlarm>().IsCustomizeAlarm())
            {
                _isLogicalPauseFlag = true;

                Pause();
            }
        }

        /// <summary>
        /// process pause
        /// 如果切割会等待切割暂停完成，过程中阻塞方法
        /// </summary>
        public void Pause()
        {
            if (State != ProcessState.Running && OperateType != ProcessOpType.AlignVertify)
            {
                LogService.LogDebugInfo("当前已处于暂停状态");

                return;
            }

            try
            {
                _isExecutedCut = false;

                LogService.LogDebugInfo("ProcessMotion.Pause(): 流程引擎-Pause, PauseResetEvent.Reset()");

                _processTempData.PauseResetEvent.Reset();
                this._stepSolver.Pause();

                if (_deviceManager.PLCControler.IsOnAutoRunning())
                {
                    _deviceManager.PLCControler.PauseAuto();

                    WaitProcedurePause();
                }

                if (_processTempData.OnCutStepEvent.WaitOne(10) || _deviceManager.PLCControler.IsOnCutStart())
                {
                    if (!_processTempData.OnShortCutStepEvent.WaitOne(10))
                    {
                        //若当前处于急停状态 切割流程无法正常执行则无需等待切割暂停
                        if (!(_sdcParamter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggered
                            && _deviceManager.PLCControler.IsOnPaused() && _deviceManager.PLCControler.IsAlarm()))
                        {
                            WaitCutPause();
                        }
                    }
                    else
                    {
                        LogService.LogShowString("短切中，暂停未生效！");

                    }
                }

                _cimService.FullAutoPauseOrStop();
                _deviceManager.PLCControler.SignalLampControler.SetCuttingPause();
                FullProcessStateChanged?.Invoke(ProcessState.Pause);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool AlignContinue(bool isPLCAlarmHandle = false)
        {
            if (State == ProcessState.Pause || isPLCAlarmHandle)
            {
                //继续流程时需判断上料门是否位于锁定状态
                if (!_deviceManager.PLCControler.IsLoadDoorClosed())
                {
                    LogService.LogShowString("上料门未关闭，请关闭上料门后继续");
                    return false;
                }

                if (_deviceManager.PLCControler.IsAlarmOrWarning())
                {
                    LogService.LogShowString("设备存在报警，无法继续对准！");
                    return false;
                }

                if (_processTempData.IsUnRecovery)
                {
                    LogService.LogShowString("当次流程发生过无法继续的异常报警，无法继续对准，请重新进行对准操作！");
                    return false;
                }

                State = ProcessState.Running;

                DeviceManager.Instance.PLCControler.SignalLampControler.ResetStatus();

                //FullProcessStateChanged?.Invoke(ProcessState.Running);
                _stepSolver.Continue();
                _processTempData.PauseResetEvent.Set("default");

                _isLogicalPauseFlag = false;

                return true;
            }

            return true;
        }

        /// <summary>
        /// 等待切割暂停
        /// </summary>
        private void WaitCutPause()
        {
            int count = 0;

            //暂停切割执行暂停过气帘
            _deviceManager.PLCControler.AirFlowPass(true, false);

            _deviceManager.PLCControler.SetCutPause(true);

            while (!_deviceManager.PLCControler.IsOnCutPaused())
            {
                //等待PLC切割暂停100s
                if (count > 1000)
                {
                    LogService.LogDebugInfo("等待PLC CutPause 超时！");
                    break;
                }

                Thread.Sleep(100);
                count++;
            }

            _deviceManager.PLCControler.AirFlowPass(false, false);
        }

        /// <summary>
        /// 等待物流暂停
        /// </summary>
        private void WaitProcedurePause()
        {
            int count = 0;

            while (!_deviceManager.PLCControler.IsOnPaused())
            {
                //等待PLC切割暂停100s
                if (count > 1000)
                {
                    LogService.LogDebugInfo("等待PLC Pause 超时！");
                    break;
                }

                Thread.Sleep(100);
                count++;
            }
        }


        /// <summary>
        /// 设定继续前是否需要清除切割数据标志（扩展）
        /// </summary>
        public void SetClearCutDataSignal(bool isExecutedCut = true)
        {
            _isExecutedCut = isExecutedCut;
        }


        public void ClearAllPLCCutData()
        {
            if (_processTempData.OnCutStepEvent.WaitOne(10) || _deviceManager.PLCControler.IsOnCutStart())
            {
                //若当前道未切割开始/未切割完成则需重新下发此切割道的切割数据
                for (int clearIndex = _cutHelper.CmdIndex; clearIndex <= _cutHelper.CmdIndex + 2; clearIndex++)
                {
                    if (clearIndex >= 0 && clearIndex < _cutHelper.CutCmdData.Count
                        && _cutHelper.CutCmdData[clearIndex].IsSend && !_cutHelper.CutCmdData[clearIndex].IsFinished)
                    {
                        _cutHelper.ClearPLCCutData(_cutHelper.CmdIndex, true, _cutHelper.CutCmdData[clearIndex]);
                    }
                }
            }
        }
        /// <summary>
        /// process continue
        /// </summary>
        /// <param name="alarmVMContent">若存在报警时，将报警处理移交至继续流程处理</param>
        /// <param name="isPLCAlarmHandle">是否为ErrorRecovery处理PLC报警</param>
        /// <returns>
        /// true : 继续
        /// <br/>
        /// false: 不继续
        /// </returns>
        public bool Continue(AlarmVMContent alarmVMContent = null, bool isPLCAlarmHandle = false)
        {
            if (State == ProcessState.Pause || isPLCAlarmHandle)
            {
                LogService.LogDebugInfo("ProcessMotion.Continue(), method start");

                //判断切割数据
                if (_processTempData.OnCutHandle.WaitOne(10) || _deviceManager.PLCControler.IsOnCutStart())
                {
                    if (!_cutHelper.CutPosData.ChannelDataDicLst.Any())
                    {
                        LogService.LogShowString("切割数据已清除，请重新上料或初始化");
                        return false;
                    }
                }

                if (_processTempData.IsUnRecovery)
                {
                    LogService.LogShowString("设备发生过无法继续自动加工的报警，无法继续自动加工，请使用【半自动切割】功能补切产品");
                    return false;
                }

                //继续流程时需判断上料门是否位于锁定状态
                if (!_deviceManager.PLCControler.IsLoadDoorClosed())
                {
                    LogService.LogShowString("上料门未关闭，请关闭上料门后继续");
                    return false;
                }

                if (_deviceManager.PLCControler.IsAlarmOrWarning())
                {
                    LogService.LogShowString("设备存在报警，无法继续全自动加工");
                    return false;
                }

                if (!_deviceManager.PLCControler.IsSystemInitialized())
                {
                    LogService.LogShowString("系统未初始化");
                    return false;
                }


                //if (AlarmAsyncProcedure.IsCustomizeAlarm())
                //{
                //    LogService.LogShowString("设备存在自定义报警，无法继续全自动加工");
                //    return false;
                //}

                var _rights = IoC.Get<IUserManager>();
                if (IoC.Get<IUserManager>().GetCurrentRights().Any(p => p.Key == "KerfAndTargetAlarmSkipId" && p.Value.Item1 == false))
                {
                    if (!IoC.Get<KerfAndTargetPermissionChecker>().Check())
                    {
                        LogService.LogShowString("请确认基准线或切割位置是否准确！");
                        return false;
                    }

                }


                //优先处理旋转至CH指定角度 当处于切割流程中时需要旋转至指定角度 仅在全自动切割/手动切割/半自动切割过程中需要旋转至指定角度
                if (_processOpType == ProcessOpType.AutoCut || _processOpType == ProcessOpType.ManualCut || _processOpType == ProcessOpType.SingleCut || _processOpType == ProcessOpType.Sharpen)
                {
                    if (!TurnToCHAngle())
                    {
                        return false;
                    }
                }

                //对于切割相关流程的恢复需要进行暖机动作,手动磨刀不进行暖机
                if (_processOpType != ProcessOpType.Align && _processOpType != ProcessOpType.Sharpen && _processTempData.OnCutHandle.WaitOne(10))
                {
                    WarmUpAction warmUpAction = IoC.Get<WarmUpAction>();
                    warmUpAction.Do();
                }

                //此处逻辑与全自动切割流程中交互重复
                if(_processTempData.OnCutStepEvent.WaitOne(10) || _deviceManager.PLCControler.IsOnCutStart())
                {
                    LogService.LogDebugInfo($"ProcessMotion.Continue(), _isExecutedCut = {_isExecutedCut}");

                    if (_isExecutedCut)
                    {
                        _isExecutedCut = false;

                        //若当前道未切割开始/未切割完成则需重新下发此切割道的切割数据
                        this.ClearAllPLCCutData();


                        //if (_cutHelper.CutCmdData[_cutHelper.CmdIndex].IsFinished)
                        //{
                        //    if (!_cutHelper.CutCmdData[_cutHelper.CmdIndex + 1].IsFinished)
                        //    {
                        //        _cutHelper.ClearPLCCutData(_cutHelper.CmdIndex, true, _cutHelper.CutCmdData[_cutHelper.CmdIndex + 1]);
                        //    }
                        //}
                        //else
                        //{
                        //    _cutHelper.ClearPLCCutData(_cutHelper.CmdIndex, true, _cutHelper.CutCmdData[_cutHelper.CmdIndex]);

                        //    if (!_cutHelper.CutCmdData[_cutHelper.CmdIndex + 1].IsFinished)
                        //    {
                        //        _cutHelper.ClearPLCCutData(_cutHelper.CmdIndex, true, _cutHelper.CutCmdData[_cutHelper.CmdIndex + 1]);
                        //    }
                        //}

                        //启动切割前若设备此时处于暂停状态且无报警则需复位Pause信号
                        if (_deviceManager.PLCControler.IsOnPaused() && !_deviceManager.PLCControler.IsAlarm())
                        {
                            _deviceManager.PLCControler.ContinueAuto();
                        }

                        if (alarmVMContent != null)
                        {
                            if(alarmVMContent.AlarmType != Models.EAlarmType.FirstCutLineCheckAfterSharpen && 
                               alarmVMContent.AlarmType != Models.EAlarmType.ChangeZ1BladeBaseLineCheck && alarmVMContent.AlarmType != Models.EAlarmType.ChangeZ2BladeBaseLineCheck)
                            {
                                if (CanCutContinue())
                                {
                                    if (!_cutHelper.CutCmdData[_cutHelper.CmdIndex].IsNeedClearData)
                                    {
                                        _deviceManager.PLCControler.SetCutStart();
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (CanCutContinue())
                            {
                                if (!_cutHelper.CutCmdData[_cutHelper.CmdIndex].IsNeedClearData)
                                {
                                    _deviceManager.PLCControler.SetCutStart();
                                }
                            }
                        }
                    }

                    //暂停切割此处会恢复切割动作 与流程中部分清除数据处理冲突
                    if (alarmVMContent != null)
                    {
                        if (alarmVMContent.AlarmType != Models.EAlarmType.EMOClick && alarmVMContent.AlarmType != Models.EAlarmType.CuttingBladeBrokenAlarm
                            && alarmVMContent.AlarmType != Models.EAlarmType.FirstCutLineCheckAfterSharpen 
                            && alarmVMContent.AlarmType != Models.EAlarmType.FirstLineAngleAlarm
                            && alarmVMContent.AlarmType != Models.EAlarmType.ChangeZ1BladeBaseLineCheck && alarmVMContent.AlarmType != Models.EAlarmType.ChangeZ2BladeBaseLineCheck)
                        {
                            if (!_cutHelper.CutCmdData[_cutHelper.CmdIndex].IsNeedClearData)
                            {
                                _deviceManager.PLCControler.SetCutPause(false);
                            }
                        }
                    }
                    else
                    {
                        //额外判定若需执行额外动作则无需执行额外操作
                        if (CanCutContinue() && !IsAlarmCutPause)
                        {
                            if (!_cutHelper.CutCmdData[_cutHelper.CmdIndex].IsNeedClearData)
                            {
                                _deviceManager.PLCControler.SetCutPause(false);
                            }
                        }
                    }
                }

                LogService.LogDebugInfo($"ProcessMotion.Continue(), PLCControler.IsOnPaused() = {_deviceManager.PLCControler.IsOnPaused()}");
                /*PLC系统暂停需要恢复*/
                if (_deviceManager.PLCControler.IsOnPaused())
                {
                    LogService.LogDebugInfo($"ProcessMotion.Continue(), Set PLC Continue...");
                    _deviceManager.PLCControler.ContinueAuto();
                }

                //暂停界面对于报警的决策均为跳过
                if (alarmVMContent != null)
                {
                    alarmVMContent.HandleCallBack?.Invoke(HandleResult.Skip);

                    alarmVMContent.ManualResetEvent.Set();
                }

                State = ProcessState.Running;
                
                if(_processOpType == ProcessOpType.AutoCut)
                {
                    DeviceManager.Instance.PLCControler.SignalLampControler.SetFullAuto();
                    _cimService.FullAutoRestart();
                }
                else
                {
                    DeviceManager.Instance.PLCControler.SignalLampControler.ResetStatus();
                }
               

                FullProcessStateChanged?.Invoke(ProcessState.Running);
                //_cimService.FullAutoRestart();

                if (_stepSolver.State == ProcedureState.Paused)
                {
                    _stepSolver.Continue();
                }

                _processTempData.PauseResetEvent.Set("default");

                LogService.LogDebugInfo("ProcessMotion.Continue(), method run over,  _stepSolver.Continue(),  PauseResetEvent.Set()");
                _isLogicalPauseFlag = false;

                return true;
            }

            return true;
        }

        /// <summary>
        /// 立刻停止所有流程
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool Stop()
        {
            //强制终止时认为当前流程发生异常，人为处理为Error
            _isError = true;

            _processTempData.CancelResetEvent.Set();
            _processTempData.PauseResetEvent.Set("default");

            //若当前已终止则返回
            if (State == ProcessState.Stop)
                return true;

            LogService.LogDebugInfo("流程强制终止");

            bool stopResult = _stepSolver.Stop();

            if (stopResult)
            {
                //流程终止成功后
                int currentCmdIndex = _cutHelper.CmdIndex;

                if (currentCmdIndex >= 0 && _cutHelper.CutCmdData != null && currentCmdIndex < _cutHelper.CutCmdData.Count)
                {
                    var cutCmdItem = _cutHelper.CutCmdData[currentCmdIndex];

                    //若终止流程时Z1/Z2未进行切割则进行ID回退
                    if ((cutCmdItem.Z1Info.Enable || cutCmdItem.Z2Info.Enable) && (!cutCmdItem.IsExecuting && !cutCmdItem.IsFinished))
                    {
                        _cutHelper.SetCutCmdIndex(currentCmdIndex - 1, _processTempData.CurrentChannel, _processTempData.OperationType == ProcessOpType.Sharpen);
                    }
                }

                LogService.LogDebugInfo("流程强制终止成功");
            }
            else
            {
                LogService.LogDebugInfo("流程强制终止失败");
            }

            return stopResult;
        }

        /// <summary>
        /// 等待当前片加工完终止全自动流程
        /// 上料流程不等待
        /// </summary>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool StopAutoProcess()
        {
            //判断机台是否报警
            if (_deviceManager.PLCControler.IsAlarmOrWarning())
            {
                LogService.LogShowString("设备存在报警，请先清除报警后再退出");
                return false;
            }
            _processTempData.StopAutoEvent.Set();

            _deviceManager.PLCControler.StopAuto();
            LogService.LogDebugInfo("已给PLC发送停止指令");

            Thread.Sleep(1000);
            /*PLC系统暂停需要恢复*/
            if (_deviceManager.PLCControler.IsOnPaused())
            {
                _deviceManager.PLCControler.ContinueAuto();
                LogService.LogDebugInfo("已给PLC发送继续指令");
            }
            LogService.LogDebugInfo("等待PLC停止中");
            _deviceManager.PLCControler.WaitPLCStop();
            LogService.LogDebugInfo("等待PLC停止完成");
            if (_loadStepRunning)
            {
                //强制终止当前的报警处理行为 防止终止流程卡顿
                AlarmManager.Instance.TerminateAlarmHandle();

                //停止全自动PC流程运行
                this.Stop();
            }
            _processTempData.CutSpeedOffset = 0;
            _processTempData.IsSkipUnloadStep = true;
            return true;
        }

        /// <summary>
        /// 移动到Kerf检查位置
        /// </summary>
        /// <param name="cutLine">切割位置指令</param>
        /// <param name="targetOrKerf">Target/Kerf</param>
        /// <param name="z2StepKerf">是/否</param>
        /// <param name="z2StepKerfXPos">Step Z2 twice 检查位置X</param>
        /// <param name="isZ1OrZ2">true:Z1 false:Z2</param>
        public void MoveToKerfPosition(CutLineItem cutLine, bool targetOrKerf, bool z2StepKerf = false, double z2StepKerfXPos = 0, bool isZ1OrZ2 = true, bool isManual = false)
        {
            _moveToTargetPointAction.SetInput(new MoveTargetData(cutLine, targetOrKerf, z2StepKerf, z2StepKerfXPos, 0, isZ1OrZ2, isManual));
            _moveToTargetPointAction.Do();
        }

        /// <summary>
        /// 继续设备加工流程
        /// </summary>
        /// <param name="homeCheck">是否需要设备初始化状态确认</param>
        public void ContinueProcess(bool homeCheck)
        {
            if (homeCheck)
            {
                if (!SDCManager.Instance.DeviceManager.PLCControler.IsSystemInitialized())
                {
                    LogService.LogShowString("设备需要进行初始化");
                    return;
                }
            }

            //判断当前设备是否处于软急停状态
            if (SDCManager.Instance.AlarmManager.IsInEMO)
            {
                LogService.LogShowString("急停中");
                return;
            }

            // PLC继续
            if (SDCManager.Instance.DeviceManager.PLCControler.IsOnPaused())
            {
                SDCManager.Instance.DeviceManager.PLCControler.ContinueAuto();
            }
        }


        /// <summary>
        /// 切割流程恢复时继续全自动流程
        /// </summary>
        /// <returns>旋转至指定角度的处理结果</returns>
        public bool TurnToCHAngle(bool forcedRun = false)
        {
            try
            {
                if (_processTempData.OnCutStepEvent.WaitOne(10) || forcedRun)
                {
                    var chParameter = _sdcParamter.WaferInfoItem.ChannelInfoItemList.Find(r => r.WaferChannel == _processTempData.CurrentChannel);
                    double angle = chParameter.Angle + chParameter.AngleOffset;

                    TurnToChannelAction turnToChannelAction = new TurnToChannelAction();
                    turnToChannelAction.SetInput(new TurnToChannelInput(_processTempData.CurrentChannel, angle));
                    turnToChannelAction.Do();
                }

                return true;
            }
            catch (ProcessCanceledException)
            {
                return false;
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                return false;
            }
        }
        #endregion

        #region Private Function

        /// <summary>
        /// 自动切割流程开始Check
        /// </summary>
        /// <returns>流程是否顺利运行?</returns>F
        private bool AutoCutCheck(bool isContinueCut)
        {        
            bool isCutFinish = false;

            if (_cutHelper.CutPosData.CutFinishChList.Count == 0 && !_cutHelper.ShouldContinueCutting())
            {
                isCutFinish = true;
            }
            else
            {
                isCutFinish = _cutHelper.CutPosData.IsCurrentWaferCutFinish;
            }

            if (isCutFinish && isContinueCut)
            {
                LogService.LogShowString("无未完成切割数据,无法继续上次切割!");
                return false;
            }

            //继续切割时进行部分持久化数据恢复
            if (isContinueCut)
            {
                _processTempData.SetLowCalibOffset(_cutHelper.CutPosData.LowAngleCalibOffset.X, _cutHelper.CutPosData.LowAngleCalibOffset.Y);
            }

            return true;
        }

        /// <summary>
        /// 开始流程
        /// </summary>
        /// <param name="operationType">操作流程类型</param>
        /// <param name="fatherOpType">父流程操作类型</param>
        /// <returns>成功/失败</returns>
        public bool Start(ProcessOpType operationType, ProcessOpType parentOpType = ProcessOpType.StandBy)
        {
            _loadStepRunning = false;
            _isLogicalPauseFlag = false;
            _isError = false;
            _processOpType = operationType;
            if(parentOpType == ProcessOpType.StandBy)
            {
                RouterHelper.PageNameBeforeStart = RouterHelper.GetSelectedPageName();
            }

            if (_stepSolver.State != ProcedureState.Stoped && _stepSolver.State != ProcedureState.Finished && _stepSolver.State != ProcedureState.Initialized)
            {
                LogService.LogDebugInfo("流程引擎初始状态异常");
                return false;
            }

            bool result = _stepSolver.Restart();
            RegisterAlignResultAct(operationType);
            RegisterAlarmHandle();

            //重启成功
            if (result)
            {
                _processTempData.OperationType = operationType;

                State = ProcessState.Running;

                FullProcessStateChanged?.Invoke(ProcessState.Running);

                IoC.Get<MXSDC2023.UIComponent.UIHelper.UIManagerHelper>().DisableRecipeView();

                Task.Factory.StartNew(() =>
                {
                    WaitProcedureTask(parentOpType);
                });
            }

            return result;
        }

        /// <summary>
        /// 注册对位结果回调
        /// </summary>
        private void RegisterAlignResultAct(ProcessOpType operationType)
        {
            if (operationType == ProcessOpType.Align)
            {
                isAlignOk = false;
                _processTempData.RefreshAlignResultEvent -= RecieveAlignResult;
                _processTempData.RefreshAlignResultEvent += RecieveAlignResult;
            }
        }

        /// <summary>
        /// 注册流程中报警刷新设备状态结果
        /// </summary>
        private void RegisterAlarmHandle()
        {
            AlarmManager.Instance.RefreshProcessStateEvent -= AlarmManager_RefreshProcessStateEvent;
            AlarmManager.Instance.RefreshProcessStateEvent += AlarmManager_RefreshProcessStateEvent;
        }

        private void UnRegisterAlarmHandle()
        {
            AlarmManager.Instance.RefreshProcessStateEvent -= AlarmManager_RefreshProcessStateEvent;
        }

        private void AlarmManager_RefreshProcessStateEvent(ProcessState obj)
        {
            this.State = obj;

            FullProcessStateChanged?.Invoke(obj);
        }

        /// <summary>
        /// 接收对位结果
        /// </summary>
        /// <param name="result">对位结果</param>
        private void RecieveAlignResult(bool result)
        {
            isAlignOk = true;
        }

        /// <summary>
        /// wait process finish
        /// </summary>
        private void WaitProcedureTask(ProcessOpType parentOpType)
        {
            try
            {
                _stepSolver.ProcedureTask.Wait();

                if (_processTempData.OperationType == ProcessOpType.Align)
                {
                    _cutHelper.SetCurrentIsAlignOk(isAlignOk);
                }

                //仅全自动模式下需要进行加工计数
                if (_processTempData.OperationType == ProcessOpType.AutoCut)
                {
                    //当次已加工完成数
                    SDCManager.Instance.LogProcessed();
                    int processedCount = _sdcParamter.ProcessOperationStatus.RuntimeSettingItem.ProcessedCount;
                    int totalWaferCount = _sdcParamter.ProcessSettingParameter.Item.EndLayer - _sdcParamter.ProcessSettingParameter.Item.StartLayer + 1;

                    //不再使用加工数量作为加工结果的辅助判断
                    var result = SDCManager.Instance.ProcessEnter.IsNormalStop ? "OK" : "NG";

                    int unProcessedCount = SDCManager.Instance.DeviceManager.CassetteControl.CassetteFloorStatusCollection.Count(w => w != FloorStatus.加工完成 && w != FloorStatus.待扫描 && w != FloorStatus.未选择 && w != FloorStatus.无料片);
                    int totalCount = processedCount + unProcessedCount;

                    LogService.LogInfoProcess($"FAE,{result},{processedCount},{unProcessedCount},{totalCount}");

                    if (_sdcParamter.UserDefine.Item.FrameCheckStyle == FrameCheck.Mapping)
                    {
                        /*SlotMapping模式的全部完成存在错层和叠片*/
                        if (_deviceManager.CassetteControl.CassetteFloorStatusCollection.Exists(w =>
                        {
                            return w == FloorStatus.未选择 || w == FloorStatus.异常料片 || w == FloorStatus.加工完成 || w == FloorStatus.无料片 || w == FloorStatus.错层 || w == FloorStatus.叠片;
                        }))
                        {
                            _sdcParamter.ProcessOperationStatus.RuntimeSettingItem.ProcessedCount = 0;
                        }
                    }
                    else
                    {
                        if (_deviceManager.CassetteControl.CassetteFloorStatusCollection.Exists(w =>
                        {
                            return w == FloorStatus.未选择 || w == FloorStatus.异常料片 || w == FloorStatus.加工完成 || w == FloorStatus.无料片 || w == FloorStatus.错层 || w == FloorStatus.叠片;
                        }))
                        {
                            _sdcParamter.ProcessOperationStatus.RuntimeSettingItem.ProcessedCount = 0;
                        }
                    }
                }

                if (_processTempData.OperationType == ProcessOpType.Sharpen)
                {
                    IoC.Get<CimService>().BladeSharpeEnd();
                }

                //清除厚度补偿
                _semiMotion.SetAutoFocusThicknessOffset(0);
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.InnerException.Message);
            }
            finally
            {
                SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(false);

                //优先发布流程状态
                FullProcessStateChanged?.Invoke(ProcessState.Stop);

                //将设备操作状态恢复为待机状态
                _processTempData.OperationType = parentOpType;

                State = ProcessState.Stop;

                //如果是异常结束流程，直接设置为待机状态，正常结束在WaitForLoadAction里面已设置过，不用再设
                if (!SDCManager.Instance.ProcessEnter.IsNormalStop)
                {
                    if (_cutHelper.CutPosData.ProcessOpType != ProcessOpType.SingleCut && _cutHelper.CutPosData.ProcessOpType != ProcessOpType.ManualCut)
                    {
                        if (_cutHelper.CutPosData.ProcessOpType == ProcessOpType.AutoCut && _processTempData.IsCurrentPieceNormalFinished
                            && _processTempData.IsSkipUnloadStep)
                        {

                        }
                        else
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.SignalLampControler.SetIdle();
                        }
                    }
                }
                else
                {
                    SDCManager.Instance.ProcessEnter.IsNormalStop = false;
                }

                if (_cutHelper.CutPosData.ProcessOpType != ProcessOpType.AutoCut && !SDCManager.Instance.ProcessEnter.IsSetCompleteOfProcess)
                {
                    SDCManager.Instance.DeviceManager.PLCControler.SignalLampControler.SetIdle();
                }
                SDCManager.Instance.ProcessEnter.IsSetCompleteOfProcess = false;

                IoC.Get<MXSDC2023.UIComponent.UIHelper.UIManagerHelper>().EnableRecipeView();

                UnRegisterAlarmHandle();

                _projectManager.SwitchState(string.Empty);

                //拆离对错误恢复报警的监控
                IoC.Get<ErrorRecoveryMonitor>().DetachAlarmMonitor();

                _processTempData.ResetStatusData();

                var uphStatisticHelper = IoC.Get<UPHStatisticHelper>();
                uphStatisticHelper.TerminateCuttingTime();

                SDCManager.Instance.SetUserRight(ProcessState.Stop);

                //新增SECSGEM下发停机指令报警处理
                var cimService = IoC.Get<CimService>();

                if (cimService.IsCimConnected)
                {
                    if (CimService.IsSecsGemStopped)
                    {
                        AlarmManager.Instance.ShowAlarm(Models.EAlarmType.SecsGemPause, out _);

                        CimService.IsSecsGemStopped = false;
                    }
                }

                //流程结束强制关闭预切割
                // PreCutManager.Instance.StopPreCut();
                LogService.LogDebugInfo("process 执行结束");
            }
        }

        /// <summary>
        /// process engine state changed notify
        /// 流程状态改变通知
        /// </summary>
        /// <param name="step">current step</param>
        /// <param name="newState">new value</param>
        /// <param name="oldState">old value</param>
        private void StepSolver_SolverStateChanged(ProcedureSolver step, ProcedureState newState, ProcedureState oldState)
        {
            LogService.LogDebugInfo($"{step?.ProcedureTask?.Id}, {newState.ToString()}, {oldState.ToString()}");
            if (newState == ProcedureState.Paused)
            {
                State = ProcessState.Pause;

                //若当前为切割流程 需等待切割暂停后进行界面切换
                if ((_processTempData.OnCutStepEvent.WaitOne(10) || _deviceManager.PLCControler.IsOnCutStart()) && !_deviceManager.PLCControler.IsCutDone())
                {
                    WaitCutPause();
                }

                StepSolverStateChanged?.Invoke(ProcessState.Pause);
                FullProcessStateChanged?.Invoke(ProcessState.Pause);

                // 跳转到暂停界面(暂停页面加载会移动到检测位置) 不再在变更为暂停状态下进行界面切换 当前处于切割对位流程中切入暂停界面
                if (_processOpType != ProcessOpType.Sharpen && !_isLogicalPauseFlag && !_isProcessStateStopToPause && _processTempData.OnCutHandle.WaitOne(10))
                {
                    //判断当前是否在报警处理过程中需等待报警处理完成再弹出暂停界面
                    AlarmManager.Instance.WaitForAlarmHandle.Wait();

                    if (SDCManager.Instance.ProcessEnter.IsAutoSharpening)
                    {
                        RouterHelper.Push(RouterHelper.AutoSharpenPause, "NONE", true);
                    }
                    else
                    {
                        RouterHelper.Push(RouterHelper.CutPause, "NONE");                     
                    }
                }
                else
                {
                    LogService.LogDebugInfo($"_isLogicalPauseFlag: {_isLogicalPauseFlag}, _isProcessStateStopToPause:{_isProcessStateStopToPause}, _processTempData.OnCutHandle:{_processTempData.OnCutHandle.WaitOne(10)}");
                }
                if (_isProcessStateStopToPause)
                {
                    _isProcessStateStopToPause = false;
                }

                if (_isLogicalPauseFlag)
                {
                    if (DeviceManager.Instance.PLCControler.IsAlarm() || DeviceManager.Instance.PLCControler.IsWarning())
                    {

                        string current = RouterHelper.GetSelectedPageName();
                        if (current == RouterHelper.AutoCutStart || current == RouterHelper.CutStatus) //全自动切割1.1界面和切割状态界面才有此按钮
                        {
                            //使用线程延时记日志，避免被刷掉
                            Task.Factory.StartNew(() =>
                            {
                                Thread.Sleep(500);
                                LogService.LogShowString("流程已暂停，请清除报警后点击Start/Stop按钮继续");
                            });
                           
                        }
                        else
                          {
                            //使用线程延时记日志，避免被刷掉
                            Task.Factory.StartNew(() =>
                            {
                                Thread.Sleep(500);
                                LogService.LogShowString("流程已暂停");
                            });
                           
                        }

                    }
                }

            }
            //else if (newState == ProcedureState.Finished)
            //{
            //    State = ProcessState.Stop;
            //    FullProcessStateChanged?.Invoke(ProcessState.Stop);
            //}

            ProcessStateChanged?.Invoke(newState, oldState);
        }

        /// <summary>
        /// 流程执行异常
        /// </summary>
        /// <param name="obj">异常信息</param>
        private void StepSolver_ProcedureExceptionEvent(Exception obj)
        {
            LogService.LogInfoException(obj);
            this.Stop();
        }

        /// <summary>
        /// 设定手动-全自动切割参数
        /// </summary>
        /// <param name="recipeInfoItem">配方</param>
        /// <param name="alignInfo">对准惨呼</param>
        /// <param name="sub_Index">SubIndex参数</param>
        /// <param name="autoCuttingParameter">页面参数</param>
        /// <param name="isContinueCut">是否用户点击继续切割</param>
        public void SetManualFullData(RecipeInfoItem recipeInfoItem, AlignInfoRecipe alignInfo, Sub_IndexItem sub_Index, AutoCuttingViewModelParameter autoCuttingParameter, bool isContinueCut)
        {
            /*todo:Subindex*/
            if (!isContinueCut)
            {
                _cutHelper.ClearSetUpSharpenIndex();
            }
            _processTempData.Reset();
            _processTempData.AutoCutOffset = autoCuttingParameter.CutOffset;
            _processTempData.IsContinueCut = isContinueCut;
            Dictionary<EChannelType, double> stepDic = new Dictionary<EChannelType, double>();
            //SubIndex切割
            if (recipeInfoItem.CutMode == CutMode.Sub_Index && (alignInfo.AlignModel == EAlignMode.Normal || alignInfo.AlignModel == EAlignMode.Micro_Align))
            {

                var indexStrArray = sub_Index.ChOrder.ToString().ToCharArray();
                var subIndexCHParam = sub_Index.GetSubIndexDic();
                foreach (var item in indexStrArray)
                {
                    int subIndex = 0;
                    if (int.TryParse(item.ToString(), out subIndex))
                    {
                        var channelType = (EChannelType)(subIndex - 1);

                        //自己启用or有binding并且Binding启用
                        //if (subIndexCHParam[channelType].EnableCH || subIndexCHParam[channelType].BindingCH != "None" && subIndexCHParam[(EChannelType)System.Enum.Parse(typeof(EChannelType), subIndexCHParam[channelType].BindingCH)].EnableCH)

                        //sub下暂时不考虑None
                        if (subIndexCHParam[channelType].EnableCH)
                        {
                            if ((channelType == EChannelType.CH3 || channelType == EChannelType.CH4) && subIndexCHParam[channelType].BindingCH == "None")
                                break;
                            stepDic.Add(channelType, subIndexCHParam[channelType].CutLinesList.Sum(r => r.Step));
                            _processTempData.SetCuttingParameter(channelType, subIndexCHParam[channelType].CutLinesList[0].Z1CutHight, subIndexCHParam[channelType].CutLinesList[0].Z2CutHight, subIndexCHParam[channelType].CutLinesList[0].Speed, subIndexCHParam[channelType].CutMethod,
                                recipeInfoItem.CutMode, subIndexCHParam[channelType].CutDirection, alignInfo.AlignModel);
                        }
                    }
                    else
                    {
                        throw new Exception($"SubIndex 模式切割顺序转换Int无效，转换值：{item}");
                    }
                }

                _processTempData.SetSpindleRev(recipeInfoItem.SpindleRevZ1, recipeInfoItem.SpindleRevZ2);
                _processTempData.SetCHStep(stepDic, stepDic.Keys.ToList());
            }
            else
            {
                if (recipeInfoItem.CHOrder == CHOrder.CH1isFirst)
                {
                    stepDic.Add(EChannelType.CH1, recipeInfoItem.Ch1Index);
                    stepDic.Add(EChannelType.CH2, recipeInfoItem.Ch2Index);
                }
                else
                {
                    stepDic.Add(EChannelType.CH2, recipeInfoItem.Ch2Index);
                    stepDic.Add(EChannelType.CH1, recipeInfoItem.Ch1Index);
                }

                _processTempData.SetCuttingParameter(EChannelType.CH1, autoCuttingParameter.Z1CutHigh, autoCuttingParameter.Z2CutHigh, autoCuttingParameter.CutSpeed, recipeInfoItem.CutMethod, recipeInfoItem.CutMode, CutDirection.Front, EAlignMode.Normal);
                _processTempData.SetCuttingParameter(EChannelType.CH2, autoCuttingParameter.Z1CutHigh, autoCuttingParameter.Z2CutHigh, autoCuttingParameter.CutSpeed, recipeInfoItem.CutMethod, recipeInfoItem.CutMode, CutDirection.Front, EAlignMode.Normal);

                /*更新流程数据*/
                _processTempData.SetCHStep(stepDic, stepDic.Keys.ToList());
                _processTempData.SetSpindleRev(recipeInfoItem.SpindleRevZ1, recipeInfoItem.SpindleRevZ2);
            }
        }

        /// <summary>
        /// 节点运行开始通知
        /// </summary>
        /// <param name="sender">对象</param>
        /// <param name="e">节点名称</param>
        private void StepSolver_ProcedureStateChanged(object sender, string e)
        {
            _loadStepRunning = e == "LoadCheckState";
        }

        /// <summary>
        /// 节点运行结束通知
        /// </summary>
        /// <param name="sender">对象</param>
        /// <param name="e">节点名称</param>
        private void StepSolver_ProcedureStateExitChanged(object sender, string e)
        {
        }

        /// <summary>
        /// 刀片型号检测由recipe保存掉切割前判断
        /// </summary>
        /// <returns>刀片型号Check结果</returns>
        private bool CheckBladeModel()
        {
            SDCParameter sdcParameter = SDCManager.Instance.ParamterManager.Parameter;

            bool isZ1Enable = sdcParameter.FunctionSelectParameter != null
                              && sdcParameter.BladeInfoParameter != null
                              && sdcParameter.RecipeInfoItem.BladeSelectedNameZ1 != sdcParameter.BladeInfoParameter.Item.Z1BladeInfoItem.Model
                              && sdcParameter.RecipeInfoItem.BladeMatchingEnabled;

            bool isZ2Enable = sdcParameter.FunctionSelectParameter != null
                              && sdcParameter.RecipeInfoItem.BladeSelectedNameZ2 != sdcParameter.BladeInfoParameter.Item.Z2BladeInfoItem.Model
                              && sdcParameter.RecipeInfoItem.BladeMatchingEnabled;

            if (sdcParameter.FunctionSelectParameter == null)
            {
                LogService.LogShowString("功能参数加载失败,请重新启动!");
                return false;
            }

            FunctionSelectParameterItem functionSelectItem = SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item;

            if (functionSelectItem.CutIsWork)
            {
                if (sdcParameter.RecipeInfoItem.CutMethod == CutMethod.Z1)
                {
                    if (isZ1Enable)
                    {
                        LogService.LogShowString("Z1程式刀片型号不匹配");
                        return false;
                    }
                    if (!sdcParameter.FunctionSelectParameter.Item.Axis_Main_1IsWork)
                    {
                        LogService.LogShowString("主轴1功能未开启");
                        return false;
                    }
                }
                else if (sdcParameter.RecipeInfoItem.CutMethod == CutMethod.Z2)
                {
                    if (isZ2Enable)
                    {
                        LogService.LogShowString("Z2程式刀片型号不匹配");
                        return false;
                    }
                    if (!sdcParameter.FunctionSelectParameter.Item.Axis_Main_2IsWork)
                    {
                        LogService.LogShowString("主轴2功能未开启");
                        return false;
                    }
                }
                else
                {
                    //双刀模式
                    if (isZ1Enable || isZ2Enable)
                    {
                        var tips = (isZ1Enable ? "Z1" : string.Empty) + (isZ2Enable ? "Z2" : string.Empty) + "程式刀片型号不匹配!";
                        LogService.LogShowString(tips);
                        return false;
                    }
                    if (!sdcParameter.FunctionSelectParameter.Item.Axis_Main_1IsWork)
                    {
                        LogService.LogShowString("主轴1功能未开启");
                        return false;
                    }
                    if (!sdcParameter.FunctionSelectParameter.Item.Axis_Main_2IsWork)
                    {
                        LogService.LogShowString("主轴2功能未开启");
                        return false;
                    }
                }
            }
            //if (!sdcParameter.FunctionSelectParameter.Item.CutIsWork)
            //{
            //    LogService.LogShowString("切割功能未开启");
            //    return false;
            //}

            return true;
        }

        /// <summary>
        /// Daul 模式下，Z1刀片高度和Z2刀片高度检测
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public bool CheckZHeight(Sub_IndexParameter param)
        {
            if(!param.EnableCH)
            {
                return true;
            }
            bool result = true;
            if (param.CutMode == CutMode_Sub.A)
            {
                if (param.CutMethod == CutMethod.Dual)
                {
                    for (int i = 0; i < param.CutLinesList.Count; i++)
                    {
                        if (param.CutLinesList[i].Z1CutHight != param.CutLinesList[i].Z2CutHight)
                        {
                            LogService.LogShowString("参数应用失败，Daul 模式下，Z1刀片高度和Z2刀片高度必须一致！");
                            result = false;
                        }
                    }

                }
            }
            return result;
        }

        /// <summary>
        /// 全自动启动条件校验
        /// </summary>
        /// <returns>
        /// true : 全自动启动条件校验成功
        /// <br/>
        /// false: 全自动启动条件校验失败
        /// </returns>
        private bool Check(bool isContinueCut = false)
        {
            _isNeedClearFinishIds = false;

            //校验预切割参数
            PreCutParamItem preCutParameterItem = _sdcParamter.PreCutParameter.PreCutParamList.ToList().Find(r => r.Id == _sdcParamter.RecipeInfoItem.PreCutParam);

            if (preCutParameterItem == null && _sdcParamter.ProcessOperationStatus.RuntimeSettingItem.IsNeedPreCut)
            {
                LogService.LogShowString("配方中设定预切程序不存在,请检查配方选择程序或者预切割程序列表！");
                return false;
            }

            if (!CheckWaferSubIndexParam())
            {
                return false;
            }

            var selectCutMethod = GetCutMethod();
            if (_sdcParamter.RecipeInfoItem.CutMode != CutMode.Sub_Index)
            {
                if (isContinueCut || (_processOpType == ProcessOpType.AutoCut &&
                    IoC.Get<CutHelper>().CutPosData.ChannelDataDicLst.FindAll(w => (!w.CutFinished) && w.CutStart).Count > 0))
                {
                    if (_deviceManager.PLCControler.IsStageVacuumOn() && _deviceManager.PLCControler.IsStageSideVacumnOn())
                    {
                        //var subindexMethodHas = false;
                        //if (_sdcParamter.RecipeInfoItem.CutMode == CutMode.Sub_Index)
                        //{
                        //    var orderList = StringHelper.Four_digit_integer_parse(_sdcParamter.Sub_IndexItem.ChOrder.ToString());

                        //    var subindexDatas = _sdcParamter.Sub_IndexItem.GetSubIndexDic().ToList();

                        //    subindexMethodHas = subindexDatas.Any(p => p.Key == _cutHelper.CutPosData.LastChannel && p.Value.CutMethod == _cutHelper.CutPosData.CutMethod);
                        //}
                        if (_cutHelper.CutPosData.CutMethod != selectCutMethod)
                        {
                            LogService.LogShowString($"当前切割模式{selectCutMethod}与上次切割模式{_cutHelper.CutPosData.CutMethod}不符,无法继续切割,当前片可以手动补切");
                            return false;
                        }
                    }
                }
            }

            //当前模式为自动模式/手动模式下的切片模式
            if (_processOpType == ProcessOpType.AutoCut || _processOpType == ProcessOpType.SingleCut)
            {
                if (_sdcParamter.AlignInfoItem.AlignModel == EAlignMode.R_CSP && !_sdcParamter.FunctionSelectParameter.Item.AlignIsWork)
                {
                    LogService.LogShowString("CSP模式下未开启对准功能！");
                    return false;
                }
            }

            if (!_sdcParamter.FunctionSelectParameter.Item.AlignIsWork && _sdcParamter.RecipeInfoItem.IsEdgeEnable)
            {
                LogService.LogShowString("当前对准未启用,请关闭边缘识别!");
                return false;
            }

            if (!(_sdcParamter.RecipeInfoItem.CutMode == CutMode.Sub_Index && _sdcParamter.AlignInfoItem.AlignModel != EAlignMode.Special))
            {
                if (_sdcParamter.AlignInfoItem.AlignModel == EAlignMode.R_CSP && (_sdcParamter.RecipeInfoItem.CutMethod == CutMethod.Dual || _sdcParamter.RecipeInfoItem.CutMethod == CutMethod.Step))
                {
                    LogService.LogShowString("CSP模式下无法使用双刀切割,请切换切割模式!");
                    return false;
                }
            }

            if(_sdcParamter.RecipeInfoItem.CutMode == CutMode.A)
            {
                if (_sdcParamter.RecipeInfoItem.CutMethod == CutMethod.Dual)
                {
                    if (_sdcParamter.RecipeInfoItem.DownLengthZ1 != _sdcParamter.RecipeInfoItem.DownLengthZ2)
                    {
                        LogService.LogShowString("Daul 模式下，Z1刀片高度和Z2刀片高度必须一致,请确认！");
                        return false;
                    }
                }
            }
            else
            {
                Sub_IndexItem subIndexItem = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem;
                if (!CheckZHeight(subIndexItem.CH1Parameter))
                    return false;
                if (!CheckZHeight(subIndexItem.CH2Parameter))
                    return false;
                if (!CheckZHeight(subIndexItem.CH3Parameter))
                    return false;
                if (!CheckZHeight(subIndexItem.CH4Parameter))
                    return false;
            }

            /*仅手动对位不需要判断刀片状态*/
            bool isManualAlign = _processOpType == ProcessOpType.Align;

            #region 判断刀片状态

            //先清除测高相关报警标志，如果强制跳过，则在NCS流程不再报警 TODO 20240406
            //CommonPara.Instance.IsZ1BladeWearLimitError = false;
            //CommonPara.Instance.IsZ1BladeOutNowError = false;
            //CommonPara.Instance.IsZ2BladeWearLimitError = false;
            //CommonPara.Instance.IsZ2BladeOutNowError = false;

            //提示破刀
            _sdcParamter.UpdateParameter(_sdcParamter.BladeInfoParameter);

            if (BladeManager.Instance.Z1BladeInfoItem.Broken != SensorState.Intact && !isManualAlign)
            {
                if (selectCutMethod != CutMethod.Z2)
                {
                    LogService.LogShowString("Z1破刀，请更换刀片或者使用Z2模式切割！");
                    return false;
                }
            }

            if (BladeManager.Instance.Z2BladeInfoItem.Broken != SensorState.Intact && !isManualAlign)
            {
                if (selectCutMethod != CutMethod.Z1)
                {
                    LogService.LogShowString("Z2破刀，请更换刀片或者使用Z1模式切割！");
                    return false;
                }
            }

            //判断测高状态是否正确完成
            if (selectCutMethod != CutMethod.Z1)
            {
                if (!isManualAlign && _sdcParamter.ProcessOperationStatus.RuntimeSettingItem.IsZ2SetUpVoltageError)
                {
                    LogService.LogShowString("Z2测高时电压波动过大，请重新进行测高动作！");
                    return false;
                }

                if (!isManualAlign && _sdcParamter.ProcessOperationStatus.RuntimeSettingItem.IsZ2SetUpBladeDiameterError)
                {
                    LogService.LogShowString("Z2直径允许误差值超出上限，请重新进行测高动作！");
                    return false;
                }
            }

            //判断测高状态是否正确完成
            if (selectCutMethod != CutMethod.Z2)
            {
                if (!isManualAlign && _sdcParamter.ProcessOperationStatus.RuntimeSettingItem.IsZ1SetUpVoltageError)
                {
                    LogService.LogShowString("Z1测高时电压波动过大，请重新进行测高动作！");
                    return false;
                }

                if (!isManualAlign && _sdcParamter.ProcessOperationStatus.RuntimeSettingItem.IsZ1SetUpVoltageError)
                {
                    LogService.LogShowString("Z1直径允许误差值超出上限，请重新进行测高动作！");
                    return false;
                }
            }

            #region 继续切割判断函数
            /*全自动-自动切割才能继续上次切割*/
            if (_processOpType == ProcessOpType.AutoCut || (_processOpType == ProcessOpType.SingleCut && isContinueCut))
            {
                var cutHelper = IoC.Get<CutHelper>();

                /*继续切割有两种情况:1.当前通道切割中暂停,中止 2.当前通道最后一刀切割完成,在第二面生成数据前点击暂停中止
                所以新增已经切割完成的通道ID,防止切割流程单通道完成后 SDCManager.Instance.WaferData.CurrentCmdId = -1*/
                //if (cutHelper.CmdIndex != -1 || cutHelper.CutPosData.ChannelDataDicLst.FindAll(w => w.CutFinished).Count > 0)
                if (cutHelper.CutPosData.ChannelDataDicLst.FindAll(w => (!w.CutFinished) && w.CutStart).Count > 0)
                {
                    //判断切割数据中切割模式与配方中切割模式是否一致
                    if (cutHelper.CutPosData.CutMode == _sdcParamter.RecipeInfoItem.CutMode)
                    {
                        /*前后两次切割模式需一致才允许切割 此处判断设备运行模式 区分手动-切割与全自动切割*/
                        if (cutHelper.CutPosData.ProcessOpType == _processOpType)
                        {
                            var chCutlineData = cutHelper.CutPosData.ChannelDataDicLst.First(w => (!w.CutFinished) && w.CutStart);

                            //无料
                            if (!_deviceManager.PLCControler.IsStageVacuumOn() || !_deviceManager.PLCControler.IsStageSideVacumnOn())
                            {
                                LogService.LogDebugInfo($"有未完成切割，但检测到台盘上无料片。清除当前记录切割道id={chCutlineData.CutLineIndex}！");
                                _isNeedClearFinishIds = true;
                            }
                            else
                            {
                                if (!_deviceManager.PLCControler.GetProductionCut())
                                {
                                    LogService.LogDebugInfo($"PLC判断不在切割状态,清除当前记录切割道id={chCutlineData.CutLineIndex}！");
                                    _isNeedClearFinishIds = true;
                                }
                                else
                                {
                                    if (!CanContinueCut())
                                    {
                                        return false;
                                    }
                                }
                            }
                        }
                        else
                        {
                            //只要切割模式不相同即不允许继续切割
                            LogService.LogShowString($"上一次切割模式:{cutHelper.CutPosData.ProcessOpType},与当前切割模式:{_processOpType},不一致,无法继续切割!");
                            return false;

                            ///*切换切割模式后需要清除之前切割缓存*/
                            //if (_processOpType == ProcessOpType.AutoCut)
                            //{
                            //    LogService.LogShowString($"上一次切割模式:{cutHelper.CutPosData.ProcessOpType},与当前切割模式:{_processOpType},不一致,判定为重新切割!");
                            //}
                            //else
                            //{
                            //    LogService.LogShowString($"上一次切割模式:{cutHelper.CutPosData.ProcessOpType},与当前切割模式:{_processOpType},不一致,无法继续切割!");
                            //    return false;
                            //}

                            //_isNeedClearFinishIds = true;
                        }
                    }
                    else
                    {
                        LogService.LogShowString($"上一次切割方式:{cutHelper.CutPosData.CutMode},与当前切割方式:{_sdcParamter.RecipeInfoItem.CutMode},不一致,无法继续切割!");
                        return false;

                        //if (_processOpType == ProcessOpType.AutoCut)
                        //{
                        //    LogService.LogShowString($"上一次切割方式:{cutHelper.CutPosData.CutMode},与当前切割方式:{_sdcParamter.RecipeInfoItem.CutMode},不一致,判定为重新切割!");
                        //}
                        //else
                        //{
                        //    LogService.LogShowString($"上一次切割方式:{cutHelper.CutPosData.CutMode},与当前切割方式:{_sdcParamter.RecipeInfoItem.CutMode},不一致,无法继续切割!");
                        //    return false;
                        //}

                        //_isNeedClearFinishIds = true;
                    }
                }
                else
                {
                    _isNeedClearFinishIds = true;
                }
            }

            #endregion

            if (!_deviceManager.PLCControler.IsSystemInitialized())
            {
                LogService.LogShowString("系统未初始化");
                return false;
            }

            if (!_deviceManager.PLCControler.IsStageLockOn())
            {
                LogService.LogShowString("BASE盘未吸真空");
                return false;
            }

            //是否为磨刀状态
            bool isBladeSharp = _processOpType == ProcessOpType.Sharpen;

            //Sub/CT属性启用待确认
            if (_sdcParamter.RecipeInfoItem.BladeConditioning && !isBladeSharp && !isManualAlign)
            {
                int vacumnCheckTime = (int)_sdcParamter.UserDefine.Item.VacuumCheckTime;

                if (!(_deviceManager.PLCControler.IsZ1SubTCFixed(vacumnCheckTime) && _deviceManager.PLCControler.IsZ2SubTCFixed(vacumnCheckTime)) && selectCutMethod != CutMethod.Z2 && selectCutMethod != CutMethod.Z1)
                {
                    LogService.LogShowString("磨刀板真空打开异常，请检查磨刀板是否固定");
                    return false;
                }
                else if (selectCutMethod == CutMethod.Z2 && !_deviceManager.PLCControler.IsZ2SubTCFixed(vacumnCheckTime))
                {
                    LogService.LogShowString("磨刀板真空打开异常，请检查磨刀板是否固定");
                    return false;
                }
                else if (selectCutMethod == CutMethod.Z1 && !_deviceManager.PLCControler.IsZ1SubTCFixed(vacumnCheckTime))
                {
                    LogService.LogShowString("磨刀板真空打开异常，请检查磨刀板是否固定");
                    return false;
                }
            }

            if (_sdcParamter.FunctionSelectParameter.Item.CutIsWork)
            {
                BladeSharpenParameterItem item = isBladeSharp ?
                    _sdcParamter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == _sdcParamter.BladeSharpenParameter.Item.SelectedID)
                    : null;

                if (_processOpType == ProcessOpType.Sharpen)
                {
                    selectCutMethod = (CutMethod)item.BladeSharpenMainAxis;
                }

                if (!isManualAlign)
                {
                    if (!BladenLifeCheck(isBladeSharp ? (CutMethod)item.BladeSharpenMainAxis : selectCutMethod, true, true, isContinueCut))
                    {
                        return false;
                    }

                    if (selectCutMethod == CutMethod.Z1)
                    {
                        if (!_sdcParamter.FunctionSelectParameter.Item.Axis_Main_1IsWork)
                        {
                            LogService.LogShowString("主轴1状态未开启");
                            return false;
                        }

                        if (_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedBaseLine)
                        {
                            if (!SecondConfirm("Z1换刀后未进行基准线校准,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                LogService.LogDebugInfo("Z1换刀后未进行基准线校准,人工判定强制切割!");
                            }
                        }

                        if (_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedNCS)
                        {
                            LogService.LogShowString("Z1刀换刀后未测高");
                            return false;
                        }

                        //是否启用Sub磨刀
                        if (_sdcParamter.RecipeInfoItem.BladeConditioning && _processOpType == ProcessOpType.SingleCut)
                        {
                            if (!_deviceManager.PLCControler.IsSharpenBlowZ1On())
                            {
                                LogService.LogShowString("Z1磨刀板未吸真空");
                                return false;
                            }
                        }

                        //上次测高结果判断不能用，或者修改片厚等参数导致本次磨耗超限
                        if (BladeManager.Instance.CheckBladeWear(MainAxis.Z1))
                        {
                            if (!SecondConfirm("Z1已达到最大磨耗量,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                //NCS报警
                                DisableNCSError(MainAxis.Z1);
                                LogService.LogDebugInfo("Z1已达到最大磨耗量,人工判定强制切割!");
                            }
                        }

                        if (BladeManager.Instance.CheckBladeLinesWear(MainAxis.Z1))
                        {
                            if (!SecondConfirm("Z1已达到最大切割行数,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                LogService.LogDebugInfo("Z1已达到最大切割行数,人工判定强制切割!");
                            }
                        }

                        if (BladeManager.Instance.CheckBladeLengthWear(MainAxis.Z1))
                        {
                            if (!SecondConfirm("Z1已达到最大切割米数,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                LogService.LogDebugInfo("Z1已达到最大切割米数,人工判定强制切割!");
                            }
                        }

                        if (_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow < 0)
                        {
                            if (!SecondConfirm($"Z1刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow:f5}<0,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                //NCS报警
                                DisableNCSError(MainAxis.Z1);
                                SDCManager.Instance.BladeManager.Z1BladeInfoItem.SkipExpirationCheck = true;
                                LogService.LogDebugInfo($"Z1刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow:f5}<0,人工判定强制切割!");
                            }
                        }

                        //若当前非手动状态下的磨刀
                        if (_processOpType != ProcessOpType.Sharpen)
                        {
                            if (_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow < _sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeLimit)
                            {
                                if (!SecondConfirm($"Z1刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow:f5}小于刀刃必需量{_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeLimit:f5},是否确认强制切割!"))
                                {
                                    return false;
                                }
                                else
                                {
                                    //NCS报警
                                    DisableNCSError(MainAxis.Z1);
                                    SDCManager.Instance.BladeManager.Z1BladeInfoItem.SkipExpirationCheck = true;
                                    LogService.LogDebugInfo($"Z1刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow:f5}小于刀刃必需量{_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeLimit:f5},人工判定强制切割!");
                                }
                            }
                        }
                    }
                    else if (selectCutMethod == CutMethod.Z2)
                    {
                        if (!_sdcParamter.FunctionSelectParameter.Item.Axis_Main_2IsWork)
                        {
                            LogService.LogShowString($"主轴2未启用，{_sdcParamter.RecipeInfoItem.CutMethod}必须启用主轴2！");
                            return false;
                        }

                        if (_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedBaseLine)
                        {
                            if (!SecondConfirm("Z2换刀后未进行基准线校准,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                LogService.LogDebugInfo("Z2换刀后未进行基准线校准,人工判定强制切割!");
                            }
                        }

                        if (_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedNCS)
                        {
                            LogService.LogShowString("Z2刀换刀后未测高！");
                            return false;
                        }

                        //是否启用Sub磨刀 StreetCutting与SinglCut区别
                        if (_sdcParamter.RecipeInfoItem.BladeConditioning && _processOpType == ProcessOpType.SingleCut)
                        {
                            if (!_deviceManager.PLCControler.IsSharpenBlowZ2On())
                            {
                                LogService.LogShowString("Z2磨刀板未吸真空");
                                return false;
                            }
                        }

                        if (BladeManager.Instance.CheckBladeWear(MainAxis.Z2))
                        {
                            if (!SecondConfirm("Z2已达到最大磨耗量,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                DisableNCSError(MainAxis.Z2);
                                LogService.LogDebugInfo("Z2已达到最大磨耗量,人工判定强制切割!");
                            }
                        }

                        if (BladeManager.Instance.CheckBladeLinesWear(MainAxis.Z2))
                        {
                            if (!SecondConfirm("Z2已达到最大切割行数,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                LogService.LogDebugInfo("Z2已达到最大切割行数,人工判定强制切割!");
                            }
                        }

                        if (BladeManager.Instance.CheckBladeLengthWear(MainAxis.Z2))
                        {
                            if (!SecondConfirm("Z2已达到最大切割米数,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                LogService.LogDebugInfo("Z2已达到最大切割米数,人工判定强制切割!");
                            }
                        }

                        if (_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow < 0)
                        {
                            if (!SecondConfirm($"Z2刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow:f5}<0,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                DisableNCSError(MainAxis.Z2);
                                SDCManager.Instance.BladeManager.Z2BladeInfoItem.SkipExpirationCheck = true;
                                LogService.LogDebugInfo($"Z2刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow:f5}<0,人工判定强制切割!");
                            }
                        }

                        if (!(_processOpType == ProcessOpType.Sharpen))
                        {
                            if (_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow < _sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeLimit)
                            {
                                if (!SecondConfirm($"Z2刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow:f5}小于刀刃必需量{_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeLimit:f5},是否确认强制切割!"))
                                {
                                    return false;
                                }
                                else
                                {
                                    DisableNCSError(MainAxis.Z2);
                                    SDCManager.Instance.BladeManager.Z2BladeInfoItem.SkipExpirationCheck = true;
                                    LogService.LogDebugInfo($"Z2刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow:f5}小于刀刃必需量{_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeLimit:f5},人工判定强制切割!");
                                }
                            }
                        }
                    }
                    else
                    {
                        if (!_sdcParamter.FunctionSelectParameter.Item.Axis_Main_1IsWork)
                        {
                            LogService.LogShowString($"当前为双刀切割模式，主轴1未启用！请确认后启用主轴1！");
                            return false;
                        }

                        if (!_sdcParamter.FunctionSelectParameter.Item.Axis_Main_2IsWork)
                        {
                            LogService.LogShowString($"当前为双刀切割模式，主轴2未启用！请确认后启用主轴2！");
                            return false;
                        }

                        if (_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedBaseLine)
                        {
                            if (!SecondConfirm("Z2换刀后未进行基准线校准,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                LogService.LogDebugInfo("Z2换刀后未进行基准线校准,人工判定强制切割!");
                            }
                        }

                        if (_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedBaseLine)
                        {
                            if (!SecondConfirm("Z1换刀后未进行基准线校准,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                LogService.LogDebugInfo("Z1换刀后未进行基准线校准,人工判定强制切割!");
                            }
                        }

                        if (_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedNCS)
                        {
                            LogService.LogShowString("Z1刀换刀后未测高");
                            return false;
                        }

                        if (BladeManager.Instance.CheckBladeWear(MainAxis.Z1))
                        {
                            if (!SecondConfirm("Z1已达到最大磨耗量,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                DisableNCSError(MainAxis.Z1);
                                LogService.LogDebugInfo("Z1已达到最大磨耗量,人工判定强制切割!");
                            }
                        }

                        if (BladeManager.Instance.CheckBladeLinesWear(MainAxis.Z1))
                        {
                            if (!SecondConfirm("Z1已达到最大切割行数,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                LogService.LogDebugInfo("Z1已达到最大切割行数,人工判定强制切割!");
                            }
                        }

                        if (BladeManager.Instance.CheckBladeLengthWear(MainAxis.Z1))
                        {
                            if (!SecondConfirm("Z1已达到最大切割米数,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                LogService.LogDebugInfo("Z1已达到最大切割米数,人工判定强制切割!");
                            }
                        }

                        if (_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedNCS)
                        {
                            LogService.LogShowString("Z2刀换刀后未测高");
                            return false;
                        }

                        if (BladeManager.Instance.CheckBladeWear(MainAxis.Z2))
                        {
                            if (!SecondConfirm("Z2已达到最大磨耗量,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                DisableNCSError(MainAxis.Z1);
                                LogService.LogDebugInfo("Z1已达到最大磨耗量,人工判定强制切割!");
                            }
                        }

                        if (BladeManager.Instance.CheckBladeLinesWear(MainAxis.Z2))
                        {
                            if (!SecondConfirm("Z2已达到最大切割行数,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                LogService.LogDebugInfo("Z2已达到最大切割行数,人工判定强制切割!");
                            }
                        }

                        if (BladeManager.Instance.CheckBladeLengthWear(MainAxis.Z2))
                        {
                            if (!SecondConfirm("Z2已达到最大切割米数,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                LogService.LogDebugInfo("Z2已达到最大切割米数,人工判定强制切割!");
                            }
                        }

                        if (_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow < 0)
                        {
                            if (!SecondConfirm($"Z1刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow:f5}<0,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                DisableNCSError(MainAxis.Z1);
                                SDCManager.Instance.BladeManager.Z1BladeInfoItem.SkipExpirationCheck = true;
                                LogService.LogDebugInfo($"Z1刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow:f5}<0,人工判定强制切割!");
                            }
                        }

                        if (_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow < 0)
                        {
                            if (!SecondConfirm($"Z2刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow:f5}<0,是否确认强制切割!"))
                            {
                                return false;
                            }
                            else
                            {
                                DisableNCSError(MainAxis.Z2);
                                SDCManager.Instance.BladeManager.Z2BladeInfoItem.SkipExpirationCheck = true;
                                LogService.LogDebugInfo($"Z2刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow:f5}<0,人工判定强制切割!");
                            }
                        }

                        //判断是否手动磨刀
                        if (_processOpType != ProcessOpType.Sharpen)
                        {
                            if (_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow < _sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeLimit)
                            {
                                if (!SecondConfirm($"Z1刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow:f5}小于刀刃必需量{_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeLimit:f5},是否确认强制切割!"))
                                {
                                    return false;
                                }
                                else
                                {
                                    DisableNCSError(MainAxis.Z1);
                                    SDCManager.Instance.BladeManager.Z1BladeInfoItem.SkipExpirationCheck = true;
                                    LogService.LogDebugInfo($"Z1刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow:f5}小于刀刃必需量{_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeLimit:f5},人工判定强制切割!");
                                }
                            }

                            if (_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow < _sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeLimit)
                            {
                                if (!SecondConfirm($"Z2刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow:f5}小于刀刃必需量{_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeLimit:f5},是否确认强制切割!"))
                                {
                                    return false;
                                }
                                else
                                {
                                    DisableNCSError(MainAxis.Z2);
                                    SDCManager.Instance.BladeManager.Z2BladeInfoItem.SkipExpirationCheck = true;
                                    LogService.LogDebugInfo($"Z2刀刃长度异常,刀刃露出量：{_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow:f5}小于刀刃必需量{_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeLimit:f5},人工判定强制切割!");
                                }
                            }
                        }
                    }
                }

                //手动磨刀
                if (isBladeSharp)
                {
                    var sharpenP = _sdcParamter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == _sdcParamter.BladeSharpenParameter.Item.SelectedID);

                    var bladeSharpenCutMethod = (CutMethod)item.BladeSharpenMainAxis;

                    if (bladeSharpenCutMethod != CutMethod.Z2)
                    {
                        if (_sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.BladeOutNow < sharpenP.SharpenThickness + sharpenP.CoatThickness + _sdcParamter.BladeSetupParameter.SetupParameter.ClearanceBetweenFlangeAndSurface - sharpenP.BladeUpZ1Value)
                        {
                            LogService.LogShowString("上次测高Z1刃长不足!");
                            return false;
                        }
                    }

                    if (bladeSharpenCutMethod != CutMethod.Z1)
                    {
                        if (_sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.BladeOutNow < sharpenP.SharpenThickness + sharpenP.CoatThickness + _sdcParamter.BladeSetupParameter.SetupParameter.ClearanceBetweenFlangeAndSurface - sharpenP.BladeUpZ2Value)
                        {
                            LogService.LogShowString("上次测高Z2刃长不足!");
                            return false;
                        }
                    }
                }
            }


            #endregion

            if (!_deviceManager.PLCControler.IsOnAutoRunning())
            {
                var cutHelper = SDCManager.Instance.CutHelper;

                if (_processOpType == ProcessOpType.AutoCut && cutHelper.CutPosData.ChannelDataDicLst.FindAll(w => (!w.CutFinished) && w.CutStart).Count == 0)
                {
                    if (_deviceManager.PLCControler.IsAlignAreaHasWafer())
                    {
                        LogService.LogShowString("导轨上有晶圆，无法进行全自动加工");
                        return false;
                    }

                    //有料
                    //if (_deviceManager.PLCControler.IsStageVacuumOn() || _deviceManager.PLCControler.IsStageSideVacumnOn())
                    //{
                    //    LogService.LogShowString("载台上有料片，请手动卸料或手动切割！");
                    //    return false;
                    //}

                    if (_deviceManager.PLCControler.IsOpenLoadAir() && !SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
                    {
                        LogService.LogShowString("上料真空被开启，请先关闭上料真空确认吸盘上无料！");
                        return false;
                    }

                    if (_deviceManager.PLCControler.IsUnLoadDrawOn() && !SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
                    {
                        LogService.LogShowString("下料真空被开启，请先关闭下料真空确认吸盘上无料！");
                        return false;
                    }

                    if (_deviceManager.PLCControler.IsCleanBlowOn() && !SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
                    {
                        LogService.LogShowString("清洗盘真空被开启，请先关闭清洗盘真空确认吸盘上无料！");
                        return false;
                    }

                    if (_sdcParamter.BladeSetupParameter.Z1SetupInformation.CTToNCSZDistance == 0)
                    {
                        //全自动流程前判断
                        LogService.LogShowString("【测高】 Z1:Ncs-台盘间距未示教");
                        return false;
                    }

                    if (_sdcParamter.BladeSetupParameter.Z2SetupInformation.CTToNCSZDistance == 0)
                    {
                        LogService.LogShowString("【测高】 Z2:Ncs-台盘间距未示教");
                        return false;
                    }
                }
            }

            if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
            {
                LogService.LogShowString("请清除报警");
                return false;
            }

            //判断需要清除切割标识、清除继续切割标识
            if (_isNeedClearFinishIds)
            {
                foreach (var item in _cutHelper.CutPosData.ChannelDataDicLst)
                {
                    item.CutFinished = false;

                    foreach (var cutline in item.Cutlines)
                    {
                        cutline.Z1CutFinished = false;
                        cutline.Z2CutFinished = false;
                    }
                }

                _processTempData.IsContinueCut = false;

                //重新刷新切割道UI
                IoC.Get<IEventAggregator>().Publish(new WaferCutLineEventArgs(_processTempData.CutMethod, null, false,true));
            }

            return true;
        }

        /// <summary>
        /// 校验SubIndex参数
        /// </summary>
        /// <returns>校验结果</returns>
        private bool CheckWaferSubIndexParam()
        {
            if (_sdcParamter.RecipeInfoItem.CutMode == CutMode.Sub_Index && _sdcParamter.AlignInfoItem.AlignModel != EAlignMode.Special)
            {
                var orderList = StringHelper.Four_digit_integer_parse(_sdcParamter.Sub_IndexItem.ChOrder.ToString());
                int disEnableChannelCount = 0;
                for (int i = 0; i < orderList.Count; i++)
                {
                    var channel = (EChannelType)(orderList[i] - 1);
                 
                    var subindex = _sdcParamter.Sub_IndexItem.GetSubIndexDic()[channel];
                    if (subindex.EnableCH)
                    {
                        if (subindex == null)
                        {
                            LogService.LogShowString($"未找到类型{channel}");
                            return false;
                        }

                        double chSumStep = subindex.CutLinesList.Sum(r => r.Step * (r.CutCount == 0 ? 1 : r.CutCount));

                        if (channel == EChannelType.CH1 && Math.Abs(chSumStep - _sdcParamter.RecipeInfoItem.Ch1Index) > 0.000001 ||
                            channel == EChannelType.CH2 && Math.Abs(chSumStep - _sdcParamter.RecipeInfoItem.Ch2Index) > 0.000001)
                        {
                            LogService.LogShowString($"SubIndex模式下{channel} 步进和与对准步进不相等！");
                            return false;
                        }

                        if (_sdcParamter.AlignInfoItem.AlignModel == EAlignMode.R_CSP && (subindex.CutMethod == CutMethod.Dual || subindex.CutMethod == CutMethod.Step))
                        {
                            LogService.LogShowString($"CSP模式下无法使用双刀切割,请切换切割模式!");
                            return false;
                        }

                        //校验CH3 CH4通道参数是否绑定
                        if ((subindex.ChannelType == EChannelType.CH3 || subindex.ChannelType == EChannelType.CH4) && subindex.EnableCH)
                        {
                            if (subindex.BindingCH == "None")
                            {
                                LogService.LogShowString($"Wafer SubIndex程式非法:当前通道:{subindex.ChannelType}启用后未进行绑定!");
                                return false;
                            }
                        }

                        //校验切割道内参数设置
                        if (subindex.CutLinesList.Count <= 0)
                        {
                            LogService.LogShowString($"Wafer SubIndex程式非法:当前通道:{subindex.ChannelType},无切割道参数!");
                            return false;
                        }
                        else
                        {
                            var siCHItem = subindex.CutLinesList.FirstOrDefault();

                            if (siCHItem is null || siCHItem.Step <= 0 || siCHItem.CutCount < 0 || siCHItem.Speed <= 0)
                            {
                                LogService.LogShowString($"Wafer SubIndex程式非法:当前通道:{subindex.ChannelType},首条切割道参数设置异常!");
                                return false;
                            }

                            if (subindex.CutMethod != CutMethod.Z1)
                            {
                                if (siCHItem.Z2CutHight <= 0.01)
                                {
                                    LogService.LogShowString($"Wafer SubIndex程式非法:当前通道:{subindex.ChannelType},首条切割道参数 Z2切割高度小于0.01!");
                                    return false;
                                }
                            }

                            if (subindex.CutMethod != CutMethod.Z2)
                            {
                                if (siCHItem.Z1CutHight <= 0.01)
                                {
                                    LogService.LogShowString($"Wafer SubIndex程式非法:当前通道:{subindex.ChannelType},首条切割道参数 Z1切割高度小于0.01!");
                                    return false;
                                }
                            }

                            if (_sdcParamter.AlignInfoItem.AlignModel == EAlignMode.R_CSP && (_sdcParamter.RecipeInfoItem.CutMethod == CutMethod.Dual || _sdcParamter.RecipeInfoItem.CutMethod == CutMethod.Step))
                            {
                                LogService.LogShowString("CSP模式下无法使用双刀切割,请切换SubIndex切割模式!");
                                return false; //CSP模式下,切割模式不能为双刀
                            }
                        }
                    }
                    else
                    {
                        disEnableChannelCount++;
                    }
                }

                if (orderList.Count == disEnableChannelCount && disEnableChannelCount != 0)//如果启用的数量为0,提示
                {
                    LogService.LogShowString($"Wafer SubIndex程式非法:当前排序:{_sdcParamter.Sub_IndexItem.ChOrder},全部未启用!");
                    return false;
                }
                if (orderList.Count == 0)
                {
                    LogService.LogShowString($"Wafer SubIndex程式非法:未设定合法排序!");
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
        /// 当前切割方法的判断.仅用作单刀和双刀的判断,无法区分具体切割方法,注意!
        /// </summary>
        /// <returns>当前切割方法</returns>
        private CutMethod GetCutMethod()
        {
            //判断当前为磨刀动作
            if (_processOpType == ProcessOpType.Sharpen)
            {
                var sharpItem = _sdcParamter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == _sdcParamter.BladeSharpenParameter.Item.SelectedID);
                return (CutMethod)(int)sharpItem.BladeSharpenMainAxis;
            }
            else
            {
                if (_sdcParamter.RecipeInfoItem.CutMode == CutMode.Sub_Index && _sdcParamter.AlignInfoItem.AlignModel != EAlignMode.Special)
                {
                    var orderList = StringHelper.Four_digit_integer_parse(_sdcParamter.Sub_IndexItem.ChOrder.ToString());

                    var subindexDatas = _sdcParamter.Sub_IndexItem.GetSubIndexDic().ToList();

                    if (subindexDatas.Exists(r => orderList.Contains(((int)r.Value.ChannelType) + 1) && (r.Value.CutMethod == CutMethod.Step || r.Value.CutMethod == CutMethod.Dual)))
                    {
                        return CutMethod.Step; //仅用作单刀和双刀的模式判断,默认返回Step
                    }
                    else if (subindexDatas.Exists(i => orderList.Contains(((int)i.Value.ChannelType) + 1) && i.Value.CutMethod == CutMethod.Z1) && subindexDatas.Exists(i => orderList.Contains(((int)i.Value.ChannelType) + 1) && i.Value.CutMethod == CutMethod.Z2))
                    {
                        return CutMethod.Step; //如果同时存在使用Z1的通道和使用Z2的通道也需要判断双刀状态
                    }
                    else
                    {
                        return subindexDatas.First(i => orderList.Contains(((int)i.Value.ChannelType) + 1)).Value.CutMethod;
                    }
                }
                else
                {
                    return _sdcParamter.RecipeInfoItem.CutMethod;
                }
            }
        }

        /// <summary>
        /// 刀片寿命检测
        /// </summary>
        /// <param name="cutMethod">切割方法</param>
        /// <param name="z1Check">是否检测Z1</param>
        /// <param name="z2Check">是否检测Z2</param>
        /// <returns>刀片寿命检测结果</returns>
        private bool BladenLifeCheck(CutMethod cutMethod, bool z1Check, bool z2Check, bool isContinueCut = false)
        {
            SDCManager.Instance.BladeManager.Z1BladeInfoItem.LastExpirationMsg = "";
            SDCManager.Instance.BladeManager.Z2BladeInfoItem.LastExpirationMsg = "";
            SDCManager.Instance.BladeManager.Z1BladeInfoItem.SkipExpirationCheck = false;
            SDCManager.Instance.BladeManager.Z2BladeInfoItem.SkipExpirationCheck = false;
            var from = (isContinueCut && IoC.Get<ProcessTempData>().OperationType == ProcessOpType.SingleCut) ? "ResumeCut" : "Start";
            //只有Z2模式才不判断Z1
            if (cutMethod != CutMethod.Z2 && z1Check)
            {
                if (BladeManager.Instance.Z1BladeInfoItem.CutLength > 0 && _sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.CumulativeCutLength >= BladeManager.Instance.Z1BladeInfoItem.CutLength ||
                    BladeManager.Instance.Z1BladeInfoItem.CutNum > 0 && _sdcParamter.BladeInfoParameter.Item.Z1BladeInfoItem.CumulativeCutLines >= BladeManager.Instance.Z1BladeInfoItem.CutNum)
                {
                    if (!SecondConfirm($"Z1刀超过使用寿命设定条件,是否确认强制切割?，{from}：强制切割，Exit:退出切割"))
                    {
                        return false;
                    }
                    else
                    {
                        DisableNCSError(MainAxis.Z1);
                        SDCManager.Instance.BladeManager.Z1BladeInfoItem.SkipExpirationCheck = true;
                        LogService.LogDebugInfo("Z1刀超过使用寿命设定条件,人工判定强制切割!");
                    }
                }
            }

            if (cutMethod != CutMethod.Z1 && z2Check)
            {
                if (BladeManager.Instance.Z2BladeInfoItem.CutLength > 0 && _sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.CumulativeCutLength >= BladeManager.Instance.Z2BladeInfoItem.CutLength ||
                    BladeManager.Instance.Z2BladeInfoItem.CutNum > 0 && _sdcParamter.BladeInfoParameter.Item.Z2BladeInfoItem.CumulativeCutLines >= BladeManager.Instance.Z2BladeInfoItem.CutNum)
                {
                    if (!SecondConfirm($"Z2刀超过使用寿命设定条件,是否确认强制切割?，{from}：强制切割，Exit:退出切割"))
                    {
                        return false;
                    }
                    else
                    {
                        DisableNCSError(MainAxis.Z2);
                        SDCManager.Instance.BladeManager.Z2BladeInfoItem.SkipExpirationCheck = true;
                        LogService.LogDebugInfo("Z2刀超过使用寿命设定条件,人工判定强制切割!");
                    }
                }
            }

            return true;


        }

        /// <summary>
        /// 禁用NSC错误
        /// </summary>
        /// <param name="mainAxis">轴</param>
        private void DisableNCSError(MainAxis mainAxis)
        {
            if (mainAxis == MainAxis.Z1)
            {
                //CommonPara.Instance.IsZ1BladeWearLimitError = true;
                //CommonPara.Instance.IsZ1BladeOutNowError = true;
            }
            else
            {
                //CommonPara.Instance.IsZ2BladeWearLimitError = true;
                //CommonPara.Instance.IsZ2BladeOutNowError = true;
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
        internal bool IsProcessEnableAfterSTChangeCheck(string from = "Start")
        {
            RecipeInfoItem recipeInfoItem = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;

            bool isNeedStageFocus = SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.IsNeedStageFocus;
            bool isNeedSensorSetupZ1 = SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.Z1SetupInformation.IsNeedSensorSetup;
            bool isNeedSensorSetupZ2 = SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.Z2SetupInformation.IsNeedSensorSetup;
            bool isNeedSubCTSetupZ1 = SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.Z1SetupInformation.IsNeedSubCTSetup;
            bool isNeedSubCTSetupZ2 = SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.Z2SetupInformation.IsNeedSubCTSetup;

            if (isNeedStageFocus || isNeedSensorSetupZ1 || isNeedSensorSetupZ2 || (isNeedSubCTSetupZ1 || isNeedSubCTSetupZ2) && recipeInfoItem.BladeConditioning)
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

                if (isNeedSubCTSetupZ1 && recipeInfoItem.BladeConditioning)
                {
                    if (showStringBuilder.Length != 0)
                    {
                        showStringBuilder.Append("、");
                    }

                    showStringBuilder.Append("Z1磨刀台测高");
                }

                if (isNeedSubCTSetupZ2 && recipeInfoItem.BladeConditioning)
                {
                    if (showStringBuilder.Length != 0)
                    {
                        showStringBuilder.Append("、");
                    }

                    showStringBuilder.Append("Z2磨刀台测高");
                }

                if (!SecondConfirm($"加工盘真空破后需要执行{showStringBuilder}，{from}:强制跳过；Exit:重新确认"))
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
        /// 对比函数
        /// </summary>
        /// <param name="LastItem"></param>
        /// <param name="CurrentItem"></param>
        private bool Contrast(object LastItem, object CurrentItem, string tip = "")
        {
            var needCheckFields = CurrentItem.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public).ToList();
            for (int i = 0; i < needCheckFields.Count; i++)
            {
                var filed = needCheckFields[i];
                var needCheckfileds = filed.GetCustomAttributes(typeof(NeedCheckAttribute), false);
                if (needCheckfileds.Length > 0)
                {
                    if (filed.PropertyType.IsValueType || filed.PropertyType.Equals(typeof(string)))
                    {
                        var lastItemValue = filed.GetValue(LastItem).ToString();
                        var currentItemValue = filed.GetValue(CurrentItem).ToString();
                        if (lastItemValue != currentItemValue)
                        {
                            var name = ((NeedCheckAttribute)needCheckfileds[0]).FiledName;
                            LogService.LogShowString($"Subindex模式,{tip}{name}已修改:[上次切割:{lastItemValue},当前切割:{currentItemValue}],无法继续切割!");
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 继续上次切割需要判断前后两次的Subindex设置是否更改
        /// </summary>
        private bool IsSubindexParaChanged(Sub_IndexItem LastItem)
        {
            var currentItem = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem;
            if (!Contrast(LastItem, currentItem))
            {
                return false;
            }
            List<Sub_IndexParameter> lastList = LastItem.GetSubIndexDic().Values.ToList();
            List<Sub_IndexParameter> curList = currentItem.GetSubIndexDic().Values.ToList();

            for (int i = 0; i < lastList.Count; i++)
            {
                var lastItemData = lastList[i];
                var currentItemData = curList[i];
                if (!Contrast(lastItemData, currentItemData, $"通道:{lastItemData.ChannelType},"))
                {
                    return false;
                }
                if (lastItemData.CutLinesList.Count == currentItemData.CutLinesList.Count)
                {
                    for (int j = 0; j < lastItemData.CutLinesList.Count; j++)
                    {
                        if (!Contrast(lastItemData.CutLinesList[j], currentItemData.CutLinesList[j], $"通道:{lastItemData.ChannelType},No:{j + 1},"))
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    LogService.LogShowString($"Subindex模式,通道:{lastItemData.ChannelType},切割参数数量异常:{lastItemData.CutLinesList.Count},{currentItemData.CutLinesList.Count};");
                    return false;
                }

            }
            return true;
        }

        /// <summary>
        /// 判断能否继续切割
        /// </summary>
        /// <returns>
        /// true : 是
        /// <br/>
        /// false: 否
        /// </returns>
        private bool CanContinueCut()
        {
            //手动-自动切割需要判断上次切割选择的通道与当前通道是否相同
            //if (_processOpType == ProcessOpType.SingleCut)
            //{
            //    if (_processTempData.CurrentChannel != SDCManager.Instance.CutHelper.CutPosData.LastChannel)
            //    {
            //        if (SecondConfirm($"当前通道:{_processTempData.CurrentChannel}与上次通道:{SDCManager.Instance.CutHelper.CutPosData.LastChannel}不符,是否强制重新切割?，Start：重新切割，Exit:不进行切割"))
            //        {
            //            _isNeedClearFinishIds = true;
            //            LogService.LogDebugInfo($"手动-自动切割,当前通道:{_processTempData.CurrentChannel}与上次通道:{SDCManager.Instance.CutHelper.CutPosData.LastChannel}不符,人工选择强制重新切割!");
            //            return true;
            //        }
            //        else
            //        {
            //            return false;
            //        }
            //    }
            //}

            //if (LogService.LogShowString("上次有未完成的切割，Yes：继续切割，No:重新切割！", "是否继续上一次切割", "警告", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes)
            //{
            //    if (_deviceManager.PLCControler.GetProductionCut())
            //    {
            //        LogService.LogShowString("有未完成切割，如果需 “重新切割”，请重新放料！");
            //        return false;
            //    }
            //}
            var from = IoC.Get<ProcessTempData>().OperationType == ProcessOpType.SingleCut ? "ResumeCut" : "Start";

            if (!SecondConfirm($"上次有未完成的切割，是否继续上一次切割，{from}：继续切割，Exit:重新确认"))
            {
                if (_deviceManager.PLCControler.GetProductionCut())
                {
                    LogService.LogShowString("有未完成切割，如果需 “重新切割”，请重新放料！");
                    return false;
                }
            }
            else
            {
                if (!CheckRecipeIsContinue())
                {
                    return false;
                }
                //if (SDCManager.Instance.ProcessStatus.MachineStatus == EMachineStatus.Manual && SDCManager.Instance.ProcessStatus.ManualStepType == ManualStep.StreetCutting)
                //{
                //    //手动切割继续切割标识
                //    CommonPara.Instance.IsManualModeContinueCut = true;
                //}
            }

            //符合继续切割条件 将继续切割标识置为true 进行部分数据恢复动作
            foreach (var item in _cutHelper.CutPosData.ChannelDataDicLst)
            {
                SDCManager.Instance.SetCHFirstPos(item.ChannelType, new Point(item.FirstLineX, item.FirstLineY),false);
            }

            //还原切割方式


            _processTempData.IsContinueCut = true;

            return true;
        }

        public bool CheckRecipeIsContinue()
        {
            if (!string.IsNullOrEmpty(_cutHelper.CutPosData.RecipeName))
            {
                if (_cutHelper.CutPosData.RecipeName != SDCManager.Instance.ParamterManager.ApplyRecipeName)
                {
                    LogService.LogShowString($"当前程式{SDCManager.Instance.ParamterManager.ApplyRecipeName}与上次程式{_cutHelper.CutPosData.RecipeName}不符,无法继续");
                    return false;
                }
            }

            RecipeInfoItem lastRecipeInfoItem = _cutHelper.CutPosData.LastRecipeInfoItem;
            if (lastRecipeInfoItem.WaferShape != _sdcParamter.RecipeInfoItem.WaferShape)
            {
                LogService.LogShowString($"当前加工物形状{_sdcParamter.RecipeInfoItem.WaferShape}与上次加工物形状{lastRecipeInfoItem.WaferShape}不符,无法继续");
                return false;
            }

            if (lastRecipeInfoItem.WaferShape == WaferShape.Rectangle)
            {
                if (lastRecipeInfoItem.SquareCH1 != _sdcParamter.RecipeInfoItem.SquareCH1)
                {
                    LogService.LogShowString($"当前方形CH1长度{_sdcParamter.RecipeInfoItem.SquareCH1}与上次方形CH1长度{lastRecipeInfoItem.SquareCH1}不符,无法继续");
                    return false;
                }
                if (lastRecipeInfoItem.SquareCH2 != _sdcParamter.RecipeInfoItem.SquareCH2)
                {
                    LogService.LogShowString($"当前方形CH2长度{_sdcParamter.RecipeInfoItem.SquareCH2}与上次方形CH2长度{lastRecipeInfoItem.SquareCH2}不符,无法继续");
                    return false;
                }
            }
            else
            {
                if (lastRecipeInfoItem.OWaferSize != _sdcParamter.RecipeInfoItem.OWaferSize)
                {
                    LogService.LogShowString($"当前加工物直径{_sdcParamter.RecipeInfoItem.OWaferSize}与上次加工物直径{lastRecipeInfoItem.OWaferSize}不符,无法继续");
                    return false;
                }

                if (lastRecipeInfoItem.ODiameter != _sdcParamter.RecipeInfoItem.ODiameter)
                {
                    LogService.LogShowString($"当前加工物直径{_sdcParamter.RecipeInfoItem.ODiameter}与上次加工物直径{lastRecipeInfoItem.ODiameter}不符,无法继续");
                    return false;
                }

            }

            if (_sdcParamter.RecipeInfoItem.CutMode == CutMode.Sub_Index && _sdcParamter.AlignInfoItem.AlignModel != EAlignMode.Special)
            {
                //SubIndex功能判定
                if (!IsSubindexParaChanged(_cutHelper.CutPosData.Sub_IndexItem))
                {
                    return false;
                }


            }
            else
            {

                if (lastRecipeInfoItem.Ch1Index != _sdcParamter.RecipeInfoItem.Ch1Index)
                {
                    LogService.LogShowString($"当前加工物CH1步进{_sdcParamter.RecipeInfoItem.Ch1Index}与上次加工物CH1步进{lastRecipeInfoItem.Ch1Index}不符,无法继续");
                    return false;
                }

                if (lastRecipeInfoItem.Ch2Index != _sdcParamter.RecipeInfoItem.Ch2Index)
                {
                    LogService.LogShowString($"当前加工物CH2步进{_sdcParamter.RecipeInfoItem.Ch2Index}与上次加工物CH2步进{lastRecipeInfoItem.Ch2Index}不符,无法继续");
                    return false;
                }

                if (_cutHelper.CutPosData.CutMethod != _sdcParamter.RecipeInfoItem.CutMethod)
                {
                    LogService.LogShowString($"当前切割模式{_sdcParamter.RecipeInfoItem.CutMethod}与上次切割模式{_cutHelper.CutPosData.CutMethod}不符,无法继续切割,当前片可以手动补切");
                    return false;
                }

                if (_cutHelper.CutPosData.CutDirection != _sdcParamter.RecipeInfoItem.CutDirection)
                {
                    LogService.LogShowString($"当前切割方向{_sdcParamter.RecipeInfoItem.CutDirection}与上次切割方向{_cutHelper.CutPosData.CutDirection}不符,无法继续");
                    return false;
                }

                CHOrder lastCHOrder = _cutHelper.CutPosData.CutOrderChList.First() == EChannelType.CH1 ? CHOrder.CH1isFirst : CHOrder.CH2isFirst;

                if (lastCHOrder != _sdcParamter.RecipeInfoItem.CHOrder)
                {
                    var currentOrder = _sdcParamter.RecipeInfoItem.CHOrder == CHOrder.CH1isFirst ? "CH1—>CH2" : "CH2—>CH1";
                    var lastOrder = lastCHOrder == CHOrder.CH1isFirst ? "CH1—>CH2" : "CH2—>CH1";
                    LogService.LogShowString($"当前切割顺序{currentOrder}与上次切割顺序{lastOrder}不符,无法继续");
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 二次确认结果
        /// </summary>
        /// <param name="confirmMsg">确认信息</param>
        /// <returns>确认结果</returns>
        internal bool SecondConfirm(string confirmMsg)
        {
            LogService.LogShowString(confirmMsg);

            if (IsCimStart)
            {
                WaitForSecondConfirm.WaitOne(1, out bool handleResult);
                return handleResult;
            }
            else
            {
                WaitForSecondConfirm.WaitOne(out bool handleResult);
                return handleResult;
            }

        }

        /// <summary>
        /// 判断各工站是否有料片
        /// </summary>
        /// <returns>true:Noramal;false:Error</returns>
        private bool CheckStationWaferInfo()
        {
            if (_deviceManager.PLCControler.IsAlignAreaHasWafer())
            {
                LogService.LogShowString("导轨上有晶圆，无法进行全自动加工");
                return false;
            }

            if (SDCManager.Instance.DeviceManager.PLCControler.IsOpenLoadAir())
            {
                LogService.LogShowString("上料真空被开启，请先关闭上料真空确认吸盘上无料！");
                return false;
            }

            if (SDCManager.Instance.DeviceManager.PLCControler.IsUnLoadDrawOn())
            {
                LogService.LogShowString("下料真空被开启，请先关闭下料真空确认吸盘上无料！");
                return false;
            }

            if (SDCManager.Instance.DeviceManager.PLCControler.IsCleanBlowOn())
            {
                LogService.LogShowString("清洗盘真空被开启，请先关闭清洗盘真空确认清洗盘上无料！");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 判断是否允许切割继续 部分流程恢复时无需发送切割暂停继续信号
        /// </summary>
        private bool CanCutContinue()
        {
            var current = _cutHelper.CutCmdData[_cutHelper.CmdIndex];
            bool z1SetUp = _processTempData.CutMethod != CutMethod.Z2 && _processTempData.IsNeedUpdateZ1CutHight;
            bool z2SetUp = _processTempData.CutMethod != CutMethod.Z1 && _processTempData.IsNeedUpdateZ2CutHight;

            if ((current.IsExecuting && !current.IsFinished) && (z1SetUp || z2SetUp))
            {
                return false;
            }

            return true;
        }
        #endregion

        #region Destruct Function

        /// <summary>
        /// 析构函数
        /// </summary>
        ~ProcessMotion()
        {
            if (this._stepSolver != null)
            {
                this._stepSolver.SolverStateChanged -= StepSolver_SolverStateChanged;
            }
        }
        #endregion
    }
}
