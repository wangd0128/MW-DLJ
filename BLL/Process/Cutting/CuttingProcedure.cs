using LiveCharts.Wpf;
using Maxwell.SemiFramework.Data.Events;
using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.FullAutoMotion.Interfaces;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using MaxWellData;
using MaxwellFramework.Core.Interfaces;
using MaxWellGeneralLog.Extension;
using MwFramework.Device;
using MwFramework.ManagerService;
using MwFramework.Procedure;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.BLL.Process.InputType;
using MXSDC2023.BLL.Process.TargetKerf;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter.System.BladeAbout;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.PublishEvent;
using MXSDC2023.UIComponent.ManualOperation.Controls;
using MXSDC2023.UIComponent.ManualOperation.ViewModel;
using Stylet;
using StyletIoC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;

namespace MXSDC2023.BLL.Process.Cutting
{
    /// <summary>
    /// 切割动作流程
    /// </summary>
    [Inject("CuttingProcedure")]
    public class CuttingProcedure : SimpEnumProcedure
    {
        #region Fields

        /// <summary>
        /// 最后一刀发生破刀
        /// </summary>
        private bool _lastCmdBreak = false;

        /// <summary>
        /// 最后一刀发生软急停/破刀且决策问跳过此道切割时
        /// </summary>
        private bool _lastCmdSkip = false;

        /// <summary>
        /// 是否其他条件(破刀/急停/刀损)需要执行首刀检测
        /// </summary>
        private bool _isNeedIndexCheck = false;

        /// <summary>
        /// 是否其他条件(刀寿命到期)需要执行首刀检测
        /// </summary>
        private bool _isBladeExpiredNeedIndexCheck = false;

        /// <summary>
        /// 测高流程
        /// </summary>
        private SetUpAction _setupAction = null;

        /// <summary>
        /// 磨刀流程
        /// </summary>
        private SubCTSharpenAction _subCTSharpenAction = null;

        /// <summary>
        /// 输入参数
        /// </summary>
        private CuttingInput _inputData = null;

        /// <summary>
        /// 当前CH Z1切割总数量
        /// </summary>
        private int _cutLintCountZ1 = 0;

        /// <summary>
        /// 当前CH Z2切割总数量
        /// </summary>
        private int _cutLintCountZ2 = 0;

        /// <summary>
        /// 切割辅助
        /// </summary>
        private CutHelper _cutHelper = null;

        /// <summary>
        /// 检测辅助
        /// </summary>
        private TargetKerfHelper _targetKerfHelper = null;

        /// <summary>
        /// 刀片管理
        /// </summary>
        private BladeManager _bladeManager = null;

        /// <summary>
        /// 预切割管理
        /// </summary>
        private PreCutManager _preCutManager = null;

        /// <summary>
        /// 转面动作
        /// </summary>
        private TurnToChannelAction _turnToChannelAction = null;

        /// <summary>
        /// 生成切割数据
        /// </summary>
        private GenerateCutLine _generateCutLine = null;

        /// <summary>
        /// 当前ch切割位置
        /// </summary>
        private List<CutLineItem> _cutLines = null;

        /// <summary>
        /// 当前加工临时数据
        /// </summary>
        private ProcessTempData _processTempData = null;

        /// <summary>
        /// 指示磨刀和NCS流程运行中
        /// </summary>
        private bool _isSharpenAndSetuping = false;

        /// <summary>
        /// 指示磨刀和NCS流程完成
        /// </summary>
        private bool _isSharpenAndSetupFinished { get; set; } = false;

        /// <summary>
        /// 指示磨刀流程中
        /// </summary>
        private static bool IsSharpening
        {
            get => _isSharpeningPrivate;
            set
            {
                _isSharpeningPrivate = value;
            }
        }

        private static bool _isSharpeningPrivate;

        /// <summary>
        /// 指示磨刀流程非预期异常
        /// </summary>
        private static bool _isSharpenExceptionHappened
        {
            get;
            set;
        }

        /// <summary>
        /// 切痕检测任务
        /// </summary>
        private Task _targetKerfCheckTask = null;

        /// <summary>
        /// Z1新装刀片开始,刀片累计切割长度(开始切割前缓存数据)
        /// </summary>
        private double _z1CumulativeCutLength = 0d;

        /// <summary>
        /// Z2新装刀片开始,刀片累计切割长度(开始切割前缓存数据)
        /// </summary>
        private double _z2CumulativeCutLength = 0d;

        /// <summary>
        /// Z1切割完切割道数
        /// </summary>
        private int _z1ProcessedLines;

        /// <summary>
        /// Z2切割完切割道数
        /// </summary>
        private int _z2ProcessedLines;

        /// <summary>
        /// 切割流程正常结束标识位
        /// </summary>
        private bool _isNormalEnd;

        /// <summary>
        /// 是否需要执行首刀检测（处理最后一刀破刀后，转面仍需要进行首刀检测的逻辑）
        /// </summary>
        private bool _isNeedFirstLineCheck = false;

        /// <summary>
        /// 面数
        /// </summary>
        private int _channelCount = 2;

        /// <summary>
        /// CH计数
        /// </summary>
        private int _channelCounter = 0;

        /// <summary>
        /// UPH统计
        /// </summary>
        private UPHStatisticHelper _uphStatisticsHelper;

        private Task<bool> _setupAndSharpenResult = null;

        private SDCParameter _sdcParameter;

        private DeviceManager _deviceManager;

        private AlarmManager _alarmManager;

        /// <summary>
        /// 结束是否需要记录cut日志
        /// </summary>
        private bool _IsOverNeedLogCutInfo = false;


        #region 资料Z1和Z2换刀状态
        private bool _isZ1BladeChanged;
        private bool _isZ2BladeChanged;

        /// <summary>
        /// 刀1 寿命过期并且执行刀片更换
        /// </summary>
        private bool _isZ1BladeExpiredAndBladeChanged = false;

        /// <summary>
        /// 刀2 寿命过期并且执行刀片更换
        /// </summary>
        private bool _isZ2BladeExpiredAndBladeChanged = false;

        #endregion

        #endregion

        #region Porpertys

        /// <summary>
        /// 参数
        /// </summary>
        public SDCParameter SDCParameter { get => SDCManager.Instance.ParamterManager.Parameter; }
        #endregion

        #region Initialize Function

        /// <summary>
        /// 切割流程构造函数
        /// </summary>
        public CuttingProcedure()
        {
            _setupAction = new SetUpAction();
            _subCTSharpenAction = new SubCTSharpenAction();
            _cutHelper = IoC.Get<CutHelper>();
            _targetKerfHelper = new TargetKerfHelper();
            _bladeManager = BladeManager.Instance;
            _preCutManager = PreCutManager.Instance;
            _turnToChannelAction = new TurnToChannelAction();
            _generateCutLine = new GenerateCutLine();
            _processTempData = IoC.Get<ProcessTempData>();
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _deviceManager = SDCManager.Instance.DeviceManager;
            _alarmManager = SDCManager.Instance.AlarmManager;
            _uphStatisticsHelper = IoC.Get<UPHStatisticHelper>();
            SDCManager.Instance.ProcessEnter.FullProcessStateChanged -= ProcessEnter_FullProcessStateChanged;
            SDCManager.Instance.ProcessEnter.FullProcessStateChanged += ProcessEnter_FullProcessStateChanged;
        }

        #endregion

        #region Public Function

        #endregion

        #region Private Function

        /// <summary>
        /// 获取节点的入口时机（仍使用此函数作为暂停恢复时的判断入口以处理流程恢复时的逻辑）
        /// </summary>
        protected override void ExecuteMethod()
        {
            LogService.LogDebugInfo("流程引擎-CuttingProcedureState-Start");

            //取输入参数
            this._inputData = this.Context.TriggerEvent.EventContext as CuttingInput;

            InitializeState();

            base.ExecuteMethod();
        }

        /// <summary>
        /// 切割执行动作内容
        /// </summary>
        /// <returns>中断点返回</returns>
        protected override IEnumerable ExecuteEnumerable()
        {
            _isNormalEnd = false;


            _processTempData.LogCuttingTime(true);

            var uphStatisticHelper = IoC.Get<UPHStatisticHelper>();

            /*清除上一片的切割速度与切割高度的补偿*/
            _processTempData.ClearSpeedAndHeightOffset();

            //添加临时变量以处理跳刀进入其他CH时 需要进行首刀检测但无需重新整理切割道数据
            bool isContinueCut = _processTempData.IsContinueCut;

            yield return null;

            _channelCount = _processTempData.CutCHList.Count;

            //遍历需要切割的顺序
            foreach (var ch in _processTempData.CutCHList)
            {
                yield return null;

                /*继续上次切割时,切割完成的通道直接跳过*/
                if (_cutHelper.IsCurrentChCutFinished(ch) && _inputData.CutActionType != CutActionType.Sharpen)
                {
                    continue;
                }

                _processTempData.SetProcessChannel(ch);

                if (_inputData.CutActionType == CutActionType.Sharpen)
                {
                    //手动磨刀生成切割数据
                    _generateCutLine.SetInput(new GenerateInput(_inputData.CutActionType, ch, _processTempData.SharpenPosition, Algorithm.Instance.GetPlateRotateCenterRealPos(), 0, 0, _sdcParameter.RecipeInfoItem.WaferShape));
                }
                else
                {

                    // Add： 加工物形状判断逻辑               
                    // 除了磨刀模式外 手动切割和自动切割的产品直径都是受切割参数页面的 加工物形状影响
                    double ProductDiameter = 300;
                    if (_sdcParameter.RecipeInfoItem.WaferShape == WaferShape.Round)
                    {
                        // 圆形模式直接将圆形直径赋值
                        ProductDiameter = _sdcParameter.RecipeInfoItem.ODiameter;
                    }
                    else if (_sdcParameter.RecipeInfoItem.WaferShape == WaferShape.Rectangle)
                    {
                        // 方形加工物 要区分是CH1还是CH2 赋值不同的直径
                        if (ch == EChannelType.CH1)
                        {
                            ProductDiameter = _sdcParameter.RecipeInfoItem.SquareCH1;
                        }
                        else if (ch == EChannelType.CH2)
                        {
                            ProductDiameter = _sdcParameter.RecipeInfoItem.SquareCH2;
                        }
                    }

                    if (_inputData.CutActionType == CutActionType.ManualCut && !_processTempData.IsContinueCut)
                    {
                        //手动切割生成切割数据
                        _generateCutLine.SetInput(new GenerateInput(_inputData.CutActionType, ch, _processTempData.FirstCutLinePoint, Algorithm.Instance.GetPlateRotateCenterRealPos(), ProductDiameter, _processTempData.ManualCutOffset, _sdcParameter.RecipeInfoItem.WaferShape));
                    }
                    else if (!_processTempData.IsContinueCut || !IsCutlinesNormal(ch))
                    {
                        //不开启对准,光片生成切割数据，以旋转中心为首刀位置
                        //todo：对准应该传入产品中心
                        if (SDCParameter.FunctionSelectParameter.Item.AlignIsWork)
                        {
                            _generateCutLine.SetInput(new GenerateInput(_inputData.CutActionType, ch, _processTempData.FirstCutLinePoint, Algorithm.Instance.GetPlateRotateCenterRealPos(), ProductDiameter, _processTempData.AutoCutOffset, _sdcParameter.RecipeInfoItem.WaferShape));
                        }
                        else
                        {
                            _generateCutLine.SetInput(new GenerateInput(_inputData.CutActionType, ch, Algorithm.Instance.GetPlateRotateCenterRealPos(), Algorithm.Instance.GetPlateRotateCenterRealPos(), ProductDiameter, _processTempData.AutoCutOffset, _sdcParameter.RecipeInfoItem.WaferShape));
                        }
                    }
                }
                if (isContinueCut && _processTempData.CutMode != CutMode.Sub_Index)
                {
                    var recipeinfoitem = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;

                    foreach (var channelData in _cutHelper.CutPosData.ChannelDataDicLst)
                    {
                        foreach (var Cutline in channelData.Cutlines)
                        {
                            //Parameter.CutSpeed = recipeinfoitem.CutSpeed;
                            //Parameter.Z1CutHigh = recipeinfoitem.DownLengthZ1;
                            //Parameter.Z2CutHigh = recipeinfoitem.DownLengthZ2;
                            //Parameter.CutMethod = recipeinfoitem.CutMethod;
                            Cutline.Speed = recipeinfoitem.CutSpeed;
                        }
                    }
                }

                if (!_processTempData.IsContinueCut || !IsCutlinesNormal(ch) || _inputData.CutActionType == CutActionType.Sharpen)
                {
                    LogService.LogDebugInfo("重新生成切割数据");

                    _generateCutLine.Do();
                }

                yield return null;

                //开启切割流程前，如果手动换刀，则自动重启预切割
                PreCutManager.Instance.AutoStartPreCutIfBladeIsChanged(_processTempData.CutMethod);

                if (_inputData.CutActionType != CutActionType.Sharpen)
                {
                    _cutHelper.SetStartCutCmd(_processTempData.CurrentChannel);
                }

                if (_inputData.CutActionType == CutActionType.AutoCut || _inputData.CutActionType == CutActionType.ManualCut)
                {
                    var chParameter = _sdcParameter.WaferInfoItem.ChannelInfoItemList.Find(r => r.WaferChannel == ch);
                    double angle = chParameter.Angle + chParameter.AngleOffset;

                    if (!TurnToChAngle(ch, angle))
                    {
                        yield return null;

                        TurnToFinish(false);

                        yield return null;

                        PublishEvent(2);

                        yield break;
                    }

                    yield return null;
                }

                //需要重新确认是否漏切
                bool isNeedRecheckData = false;

                //若当前软急停仍处于急停状态 
                var originCutLineIndex = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).CutLineIndex;
                if (_sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggered
                    || _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsEmergencyTriggered)
                {
                    //根据决策处理数据
                    if (SDCParameter.UserDefine.Item.CutAfterEmo == CutAfterEmo.Next)
                    {
                        int continueIndex = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).CutLineIndex;

                        _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).CutLineIndex = continueIndex + 1;

                        //针对转面后的首刀进行特殊处理
                        if (continueIndex == 0)
                        {
                            var skipCutline = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines.Find(w => w.Id == 0);

                            if (skipCutline != null)
                            {
                                if (!skipCutline.Z1CutExcuting && !skipCutline.Z2CutExcuting
                                    && !skipCutline.Z2CutFinished && !skipCutline.Z2CutFinished)
                                {
                                    _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).CutLineIndex -= 1;
                                }
                            }
                        }

                        isNeedRecheckData = true;
                    }

                    _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggered = false;
                    _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsEmergencyTriggered = false;
                }
                else
                {
                    //正常切割情境下需要+1 CutLineIndex从0开始计数 所以跳过切割过的切割道时需要+1
                    int continueIndex = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).CutLineIndex;

                    _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).CutLineIndex = continueIndex + 1;
                }

                bool isDataConverted = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).IsCutDataConvertered;

                //换为切割指令 _inputData.ContinueCut->_processTempData.IsContinueCut以处理第二面切割过程中仍存在继续切割标识的问题
                if (!_cutHelper.GenerateCutCmdData(ch, isContinueCut && isDataConverted, _inputData.CutActionType != CutActionType.Sharpen, _processTempData.CutMethod))
                {
                    yield return null;

                    TurnToFinish(false);

                    yield return null;

                    PublishEvent(2);

                    yield break;
                }

                if (_inputData.CutActionType == CutActionType.ManualCut)
                {
                    var fullRound = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).FullData;
                    var cutlines = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines;

                    foreach (var item in fullRound)
                    {
                        item.IsNeedTargetOrKerf = cutlines.FirstOrDefault(p => p.GetVisionY(true) == item.GetVisionY(true))?.IsNeedTargetOrKerf ?? false;
                    }

                    //刷新UI切割道显示
                    IoC.Get<IEventAggregator>().Publish(new WaferCutLineEventArgs(_cutHelper.CutPosData.CutMethod, fullRound, false, false, true));
                }

                //UPH统计需求 在切割指令生成后进行数据统计
                uphStatisticHelper.EstimateProcessTime();
                uphStatisticHelper.EstimateCuttingTime();

                //正常继续切割情境下 若存在急停导致的漏切 则需要进行二次确认
                if (isNeedRecheckData)
                {
                    _cutHelper.CutPosData.UnloadCheck = true;
                }

                //重新整理完切割数据后 
                if (_cutHelper.CutCmdData.Count == 0)
                {
                    if (_processTempData.IsContinueCut)
                    {
                        //认为此面切割数据已处理完成则重新生成切割指令时进入第二面时无需进行切割数据的转换
                        isContinueCut = false;

                        _isNeedFirstLineCheck = true;
                    }

                    //此处将切割数据完成标识复位
                    _cutHelper.SetFinishedCutCmd(ch);

                    continue;
                }

                _channelCounter = _cutHelper.CutPosData.ChannelDataDicLst.Count(w => w.CutFinished);

                //解决 cim下发停机指令 导致的CutLineIndex+1 无法恢复
                var nowCutLineIndex = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).CutLineIndex;
                _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).CutLineIndex = originCutLineIndex;
                yield return null;
                _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).CutLineIndex = nowCutLineIndex;

                _cutLines = _cutHelper.CutPosData.GetCHCutlineData(ch).Cutlines;

                // 刷新UI切割道显示
                if (_inputData.CutActionType == CutActionType.ManualCut)
                {
                    EventAggregator.Publish(new WaferCutLineEventArgs(_processTempData.CutMethod, _cutHelper.CutPosData.GetCHCutlineData(ch).Cutlines, false, false, false, true));
                }
                else
                {
                    EventAggregator.Publish(new WaferCutLineEventArgs(_processTempData.CutMethod, _cutHelper.CutPosData.GetCHCutlineData(ch).Cutlines));
                }

                //执行切割指令之前 进行恢复继续切割的判定逻辑
                if (_processTempData.IsContinueCut || _isNeedFirstLineCheck)
                {
                    //获取满足续切条件的第一刀的Index
                    var item = _cutHelper.CutCmdData.Find(w => !((!w.Z1Info.Enable && !w.Z2Info.Enable) || w.IsFinished));

                    if (item != null)
                    {
                        int continueIndex = _cutHelper.CutCmdData.IndexOf(item);

                        _cutHelper.SetCutCmdIndex(continueIndex, _processTempData.CurrentChannel, _inputData.CutActionType == CutActionType.Sharpen);
                    }

                    var handleResult = _alarmManager.ShowAlarm(EAlarmType.FirstCutLineCheck, out _, alarmOrCall: false);

                    if (handleResult == HandleResult.Continue || handleResult == HandleResult.Skip)
                    {
                        isContinueCut = false;
                        _isNeedFirstLineCheck = false;

                        _processTempData.SetContinueCutState(false);
                    }
                    else if (handleResult == HandleResult.Stop)
                    {
                        yield return null;

                        TurnToFinish(false);

                        yield return null;

                        PublishEvent(2);

                        yield break;
                    }
                }

                if (isContinueCut && _processTempData.CutMode != CutMode.Sub_Index)
                {
                    var recipeinfoitem = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;

                    EventAggregator.Publish(new RefreshBladeHeightEventArgs(_cutHelper.Z1CutLineCount, _cutHelper.Z2CutLineCount, _cutHelper.CutCmdData[_cutHelper.CmdIndex].Z1Info.Z_PV, _cutHelper.CutCmdData[_cutHelper.CmdIndex].Z2Info.Z_PV, recipeinfoitem.CutSpeed, _cutHelper.CutLineCount));
                }

                yield return null;


                IoC.Get<CustomizeAlarm>().WaitCustomizeAlarm();

                foreach (var item in ExecuteCHCut())
                {
                    if (item == null)
                    {
                        yield return null;
                    }
                    else
                    {
                        if (item.Equals(CutInnerStep.Cancel))
                        {
                            yield return null;

                            TurnToFinish(false);

                            yield return null;

                            PublishEvent(2);

                            yield break;
                        }
                        else
                        {
                            yield return null;
                        }
                    }
                }

                yield return null;

                if (_inputData.CutActionType != CutActionType.Sharpen)
                {
                    //严格判断当前通道的所有切割指令是否执行结束
                    if(_cutHelper.CutCmdData!=null)
                    {
                        if (!_cutHelper.CutCmdData.Exists(w => !w.IsFinished))
                        {
                            _cutHelper.SetFinishedCutCmd(_processTempData.CurrentChannel);
                        }
                    }
                    else
                    {
                        _cutHelper.SetFinishedCutCmd(_processTempData.CurrentChannel);
                    }
                }

                if (_processTempData.OperationType == ProcessOpType.AutoCut)
                {
                    if (SDCParameter.UserDefine.Item.FrameCheckStyle == FrameCheck.Mapping)
                    {
                        /*SlotMapping模式的全部完成存在错层和叠片*/
                        if (!_deviceManager.CassetteControl.CassetteFloorStatusCollection.Exists(w =>
                        {
                            return w != FloorStatus.未选择 && w != FloorStatus.异常料片 && w != FloorStatus.加工完成 && w != FloorStatus.无料片 && w != FloorStatus.错层 && w != FloorStatus.叠片;
                        }))
                        {
                            SDCParameter.ProcessOperationStatus.RuntimeSettingItem.ProcessedCount = 0;
                        }
                    }
                    else
                    {
                        if (!_deviceManager.CassetteControl.CassetteFloorStatusCollection.Exists(w =>
                        {
                            return w != FloorStatus.未选择 && w != FloorStatus.异常料片 && w != FloorStatus.加工完成 && w != FloorStatus.无料片 && w != FloorStatus.错层 && w != FloorStatus.叠片;
                        }))
                        {
                            SDCParameter.ProcessOperationStatus.RuntimeSettingItem.ProcessedCount = 0;
                        }
                    }

                    //SDCParameter.ProcessOperationStatus.RuntimeSettingItem.ProcessedCount++;
                }

                /*最后一道需要清除继续切割标志,继续切割仅生效于当前面*/
                _cutHelper.ResetSetUpSharpenIndexAfterCHCut();
                _processTempData.IsContinueCut = false;
                yield return null;
            }

            bool isAllCutFinished = true;

            //此处判断是否所有的CH通道均加工完成
            foreach (EChannelType channel in _processTempData.CutCHList)
            {
                if (!_cutHelper.CutPosData.GetCHCutlineData(channel).CutFinished)
                {
                    isAllCutFinished = false;
                }
            }

            if (isAllCutFinished)
            {
                _cutHelper.ClearCutFinishedCh();

                _uphStatisticsHelper.ProcessedCounter++;

                _sdcParameter.UPHStatisticsParameter.Item.CuttingProgressRate = 100;
            }

            //[bugfix-B03508]半自动切割结束后，相机运动到最后切割位置
            if (_inputData.CutActionType == CutActionType.ManualCut)
            {
                if (!MoveCameraToLastCutLine(out string moveErrorInfo))
                {
                    LogService.LogInfoProcess($"半自动切割结束，移动至最后一刀位置失败:{moveErrorInfo}");
                }
            }

            SDCManager.Instance.CimService.CutEnd();

            if (_inputData.CutActionType == CutActionType.AutoCut)
            {
                if (_processTempData.OperationType == ProcessOpType.SingleCut)
                {
                    //自动切割仍需进行刀片寿命判断
                    BladerScrapCutFinish();

                    //判断当前片切割过程中是否有跳过当前切割道的漏刀决策，如有则需进行报警处理(破刀以及EMO)
                    if (!UnloadCheck())
                    {
                        yield return null;

                        TurnToFinish(false);

                        yield return null;

                        PublishEvent(2);

                        yield break;
                    }
                    else
                    {
                        yield return null;

                        TurnToFinish(true);

                        yield return null;

                        PublishEvent(2);

                        yield break;
                    }
                }
                else
                {
                    RegisteCutIdChangedNotify(false, "CuttingProcedure.ExecuteEnumerable");

                    //切割动作完成即认为加工完成
                    _cutHelper.CutPosData.TotalProductCount++;

                    //判断当前片切割过程中是否有跳过当前切割道的漏刀决策，如有则需进行报警处理(破刀以及EMO)
                    if (!UnloadCheck())
                    {
                        _processTempData.OnCutHandle.Reset();
                        _processTempData.OnCutStepEvent.Reset();

                        uphStatisticHelper.TerminateCuttingTime();
                        LogService.LogDebugInfo("流程引擎-CuttingProcedureState-ExitEvent-End");

                        yield return null;

                        LogCutInfo();

                        PublishEvent(2);
                        yield break;
                    }

                    _processTempData.OnCutHandle.Reset();
                    _processTempData.OnCutStepEvent.Reset();

                    uphStatisticHelper.TerminateCuttingTime();
                    BladerScrapCutFinish();
                    LogService.LogDebugInfo("流程引擎-CuttingProcedureState-NextEvent-End");

                    //切割流程结束时判断磨刀片数是否满足
                    CheckPiecesDressEnable(_cutHelper.CutPosData.TotalProductCount, out bool isZ1SharpenEnable, out bool isZ2SharpenEnable);

                    if (isZ1SharpenEnable || isZ2SharpenEnable)
                    {
                        while (true)
                        {
                            if (!_isSharpenAndSetuping)
                            {
                                LogService.LogDebugInfo("切割完按片间隔磨刀开始");

                                _isSharpenAndSetuping = true;
                                _isSharpenExceptionHappened = false;
                                _setupAndSharpenResult = SetupAndSharpenPieces(_cutHelper.CutPosData.TotalProductCount);
                            }

                            /*只有磨刀中能执行暂停*/
                            if (IsSharpening)
                            {
                                LogService.LogDebugInfo("切割完按片间隔磨刀尝试暂停");

                                yield return null;
                            }

                            if (_isSharpenAndSetupFinished)
                            {
                                /*todo:信号量初始清除*/
                                _isSharpenAndSetuping = false;
                                _isSharpenAndSetupFinished = false;

                                if (_setupAndSharpenResult.IsCompleted)
                                {
                                    if (!_setupAndSharpenResult.Result)
                                    {
                                        TurnToFinish(false);

                                        yield return null;

                                        PublishEvent(2);

                                        yield break;
                                    }
                                }

                                if (_isSharpenExceptionHappened)
                                {
                                    _isSharpenExceptionHappened = false;

                                    yield return null;

                                    TurnToFinish(false);

                                    yield return null;

                                    PublishEvent(2);

                                    yield break;
                                }
                                else
                                {
                                    LogService.LogDebugInfo("切割完按片间隔磨刀跳出循环");

                                    break;
                                }
                            }

                            Thread.Sleep(100);
                        }
                    }

                    yield return null;

                    //此处进行区分
                    if (_processTempData.IsSkipUnloadStep)
                    {
                        _processTempData.IsCurrentPieceNormalFinished = true;

                        TurnToFinish();

                        yield return null;

                        PublishEvent(2);

                        yield break;
                    }
                    else
                    {
                        LogCutInfo();

                        PublishEvent(1);
                        yield break;
                    }
                }
            }
            else
            {
                yield return null;

                TurnToFinish(true);

                yield return null;

                PublishEvent(2);

                yield break;
            }
        }

        private void ProcessEnter_FullProcessStateChanged(ProcessState state)
        {
            if (state == ProcessState.Stop)
            {
                LogCutInfo();
            }
        }
        /// <summary>
        /// 预算切割耗时
        /// </summary>
        private void CalcCutTime()
        {
            double cutAllTime = 0;
            for (int i = 0; i < _cutHelper.CutCmdData.Count; i++)
            {
                var z1CutInfo = _cutHelper.CutCmdData[i].Z1Info;
                var z2CutInfo = _cutHelper.CutCmdData[i].Z2Info;
                var z1CutTime = z1CutInfo.Enable ? Math.Abs(z1CutInfo.CuttingStopX - z1CutInfo.CuttingStartX) / _cutHelper.CutCmdData[i].Speed : 0;
                var z2CutTime = z2CutInfo.Enable ? Math.Abs(z2CutInfo.CuttingStopX - z2CutInfo.CuttingStartX) / _cutHelper.CutCmdData[i].Speed : 0;
                var cutTime = Math.Max(z1CutTime, z2CutTime);
                /*todo：暂定kerf 30s target 10s  磨刀时间与IndexCheck时间动态加*/
                var z1kerfTime = z1CutInfo.Enable && z1CutInfo.KerfCheckEnable ? 30 : 0;
                var z2kerfTime = z2CutInfo.Enable && z2CutInfo.KerfCheckEnable ? 30 : 0;
                var z1targetTime = z1CutInfo.Enable && z1CutInfo.TargetCheckEnable ? 10 : 0;
                var z2targetTime = z2CutInfo.Enable && z2CutInfo.TargetCheckEnable ? 10 : 0;
                var z1ncs = z1CutInfo.Enable && z1CutInfo.NCSEnable ? 15 : 0;
                var z2ncs = z2CutInfo.Enable && z2CutInfo.NCSEnable ? 15 : 0;
                var moveTime = 3; //轴移动时间与加减速时间算3s;
                cutAllTime += cutTime + z1kerfTime + z2kerfTime + z1targetTime + z2targetTime + Math.Max(z1ncs, z2ncs) + moveTime;
            }

            _processTempData.CutStartTime = DateTime.Now;
            _processTempData.CutEndTime = _processTempData.CutStartTime.AddSeconds(cutAllTime);
            EventAggregator.Publish(new WaferCutTimeEventArgs(_processTempData.CutStartTime, _processTempData.CutEndTime));
        }

        /// <summary>
        /// 切割当前CH
        /// </summary>
        /// <returns>中断点</returns>
        private IEnumerable ExecuteCHCut()
        {
            var parameter = SDCManager.Instance.ParamterManager.Parameter.ParallelLineInfoParameter;
            parameter.Init();
            EventAggregator.Publish(new RefreshParallelLineWidthEvent { CurrentChannel = _processTempData.CurrentChannel });
            _deviceManager.PLCControler.ResetCutSignal();

            //TODO:1.破刀后PLC不会给Finished 信号需要判断破刀后结束
            //2.急停后下一刀切割后需要执行人工首刀检测
            //TODO:继续切割时，Kerf检查标志需要清除已切割??需要确认原因。
            //TODO:切割过程中换刀，需要进行子磨刀台磨刀
            _cutHelper.ClearPLCCutData(-1, false, null);

            //启动切割前若设备此时处于暂停状态且无报警则需复位Pause信号
            if (_deviceManager.PLCControler.IsOnPaused() && !_deviceManager.PLCControler.IsAlarm())
            {
                _deviceManager.PLCControler.ContinueAuto();
            }

            //当刀片更换后 未进行磨刀动作时 不再发送切割开始信号
            bool isAutoSharpnBeforeCutting = ((!_bladeManager.Z1BladeInfoItem.IsSubSharpenFinished) && _processTempData.CutMethod != CutMethod.Z2)
                || ((!_bladeManager.Z2BladeInfoItem.IsSubSharpenFinished) && _processTempData.CutMethod != CutMethod.Z1);

            if (_processTempData.OperationType == ProcessOpType.Sharpen
                || !isAutoSharpnBeforeCutting
                || !_sdcParameter.RecipeInfoItem.BladeConditioning)
            {
                _deviceManager.PLCControler.SetCutStart();
            }

            CalcCutTime();
            EventAggregator.Publish(new InitCuttingLineCartoonEvent());
            for (int i = 0; i < _cutHelper.CutCmdData.Count; i++)
            {
                if (_processTempData.IsUnRecovery)
                {
                    yield return null;
                    continue;
                }

                //1.都不实切2.者已经完成。直接跳过
                if ((!_cutHelper.CutCmdData[i].Z1Info.Enable && !_cutHelper.CutCmdData[i].Z2Info.Enable) || _cutHelper.CutCmdData[i].IsFinished)
                {
                    LogService.LogDebugInfo($"当前道{i}Z1是否实切{_cutHelper.CutCmdData[i].Z1Info.Enable}，当前道Z2是否实切{_cutHelper.CutCmdData[i].Z2Info.Enable},当前道是否切割完成{_cutHelper.CutCmdData[i].IsFinished}，跳过当前道");
                    continue;
                }

                _cutHelper.SetCutCmdIndex(i, _processTempData.CurrentChannel, _inputData.CutActionType == CutActionType.Sharpen);

                foreach (var item in ExecuteCutCmd(i, _cutHelper.CutCmdData.Count, _cutHelper.CutCmdData[i], i + 1 < _cutHelper.CutCmdData.Count ? _cutHelper.CutCmdData[i + 1] : null))
                {
                    if (item.Equals(CutInnerStep.Next))
                    {
                        if (!CheckPrevCutCmdIndex(i))
                        {
                            _cutHelper.SetCutCmdIndex(i, _processTempData.CurrentChannel, _inputData.CutActionType == CutActionType.Sharpen);
                        }
                        yield return item;
                    }
                    else if (item.Equals(CutInnerStep.ReStart))
                    {
                        i = -1;
                        break;
                    }
                    else if (item.Equals(CutInnerStep.Cancel))
                    {
                        CheckPrevCutCmdIndex(i);
                        yield return item;
                        //TurnToFinish(false);
                        //yield break;
                    }
                }

                _processTempData.OnCutStepEvent.Reset();
            }

            yield return null;
            int num = 6000;
            while (true)
            {
                Thread.Sleep(500);

                yield return null;

                if (_deviceManager.PLCControler.IsCutDone())
                {
                    if (!_deviceManager.PLCControler.IsCutting())
                    {
                        LogService.LogDebugInfo("切割动作：切割完成，CheckTriggerCutDone");
                        break;
                    }
                }

                /*PC确认切割下发数据全部执行完成即可退出流程
                 (应用于最后一刀破刀,BBD破刀决策为下一道,破刀道的Finish有PC赋值,PLC无Finish记录,无法接收到上述的CutDone信号)*/
                if (_lastCmdBreak)
                {
                    _deviceManager.PLCControler.ResetCutSignal();
                    LogService.LogDebugInfo($"切割动作：{_processTempData.CurrentChannel}最后一刀发生破刀，切割流程结束!");

                    /*最后一道真破刀,不等待PLC的CutDone,发送CutStop后，PLC不一定结束了切割流程,导致转面发送Theta绝对移动不会响应的问题*/
                    if (!_deviceManager.PLCControler.IsCutting())
                    {
                        LogService.LogDebugInfo($"切割动作：{_processTempData.CurrentChannel}破刀后等待PLC切割完成结束!");
                        break;
                    }
                }

                //上述情境同样适用于软急停
                if (_lastCmdSkip)
                {
                    _deviceManager.PLCControler.ResetCutSignal();
                    LogService.LogDebugInfo($"切割动作：{_processTempData.CurrentChannel}最后一刀发生软急停跳过当前道，切割流程结束!");

                    if (!_deviceManager.PLCControler.IsCutting())
                    {
                        LogService.LogDebugInfo($"切割动作：{_processTempData.CurrentChannel}最后一刀发生软急停后等待PLC切割完成结束!");
                        break;
                    }
                }

                Thread.Sleep(100);

                num--;
                if (num <= 0)
                {
                    LogService.LogDebugInfo("等待产品切割完成超时");
                    throw new Exception("等待产品完成超时");
                }
            }

            yield break;
        }


        private bool CheckPrevCutCmdIndex(int i)
        {
            //终止流程时判断当前切割指令是否切割开始
            var cutCmdItem = _cutHelper.CutCmdData[i];

            //若终止流程时Z1/Z2未进行切割则进行ID回退
            if ((cutCmdItem.Z1Info.Enable || cutCmdItem.Z2Info.Enable) && (!cutCmdItem.IsExecuting && !cutCmdItem.IsFinished) && i >= 1)
            {
                _cutHelper.SetCutCmdIndex(i - 1, _processTempData.CurrentChannel, _inputData.CutActionType == CutActionType.Sharpen);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 转到ch设定角度
        /// </summary>
        /// <param name="channelType">通道类型</param>
        /// <param name="angle">角度值</param>
        /// <returns>
        /// true : 通过
        /// <br/>
        /// false: 停止流程
        /// </returns>
        private bool TurnToChAngle(EChannelType channelType, double angle)
        {
            try
            {
                _turnToChannelAction.SetInput(new TurnToChannelInput(channelType, angle));
                _turnToChannelAction.Do();
                return true;
            }
            catch (ProcessCanceledException)
            {
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 复位Z1刀片新刀状态
        /// </summary>
        private void ResetZ1BladeState()
        {
            if (_bladeManager.Z1BladeInfoItem.IsNew)
            {
                LogService.LogDebugInfo($"[ChangeBlade] ResetBladeInfo_Z1,IsZ1New={_bladeManager.Z1BladeInfoItem.IsNew}");
                _bladeManager.Z1BladeInfoItem.IsNew = false;
                _bladeManager.SaveBladeInformation();
            }
            if (_bladeManager.Z1BladeInfoItem.IsChanged)
            {
                LogService.LogDebugInfo($"[ChangeBlade] ResetBladeInfo_Z1,IsZ1Changed={_bladeManager.Z1BladeInfoItem.IsChanged}");
                _bladeManager.Z1BladeInfoItem.IsChanged = false;
                _bladeManager.SaveBladeInformation();
            }
            if (!_bladeManager.Z1BladeInfoItem.IsSubSharpenFinished)
            {
                LogService.LogDebugInfo($"[ChangeBlade] ResetBladeInfo_Z1,IsZ1SubSharpenFinished={_bladeManager.Z1BladeInfoItem.IsSubSharpenFinished}");
                _bladeManager.Z1BladeInfoItem.IsSubSharpenFinished = true;
                _bladeManager.SaveBladeInformation();
            }
        }

        /// <summary>
        /// 复位Z2刀片新刀状态
        /// </summary>
        private void ResetZ2BladeState()
        {
            if (_bladeManager.Z2BladeInfoItem.IsNew)
            {
                LogService.LogDebugInfo($"[ChangeBlade] ResetBladeInfo_Z2,IsZ2New={_bladeManager.Z2BladeInfoItem.IsNew}");
                _bladeManager.Z2BladeInfoItem.IsNew = false;
                _bladeManager.SaveBladeInformation();
            }
            if (_bladeManager.Z2BladeInfoItem.IsChanged)
            {
                LogService.LogDebugInfo($"[ChangeBlade] ResetBladeInfo_Z2,IsZ2Changed={_bladeManager.Z2BladeInfoItem.IsChanged}");
                _bladeManager.Z2BladeInfoItem.IsChanged = false;
                _bladeManager.SaveBladeInformation();
            }
            if (!_bladeManager.Z2BladeInfoItem.IsSubSharpenFinished)
            {
                LogService.LogDebugInfo($"[ChangeBlade] ResetBladeInfo_Z1,IsZ1SubSharpenFinished={_bladeManager.Z2BladeInfoItem.IsSubSharpenFinished}");
                _bladeManager.Z2BladeInfoItem.IsSubSharpenFinished = true;
                _bladeManager.SaveBladeInformation();
            }
        }

        /// <summary>
        /// 注册cutId变更通知（破刀/刀片寿命报警进行基准线校准 短切时均需要解除此事件监控，同时需考虑信号刷新周期解除事件监控是否会影响流程状态）
        /// </summary>
        /// <param name="enable">注册/注销</param>
        private void RegisteCutIdChangedNotify(bool enable, string from)
        {
            _deviceManager.PLCControler.Z1CutGoingIdChangedNotify -= PLCControler_Z1CutGoingIdChangedNotify;
            _deviceManager.PLCControler.Z1CutFinishIdChangedNotify -= PLCControler_Z1CutFinishedIdChangedNotify;
            _deviceManager.PLCControler.Z2CutGoingIdChangedNotify -= PLCControler_Z2CutGoingIdChangedNotify;
            _deviceManager.PLCControler.Z2CutFinishIdChangedNotify -= PLCControler_Z2CutFinishedIdChangedNotify;

            if (enable)
            {
                LogService.LogDebugInfo($"注册CutId变更通知：true, {from}");

                _deviceManager.PLCControler.Z1CutGoingIdChangedNotify += PLCControler_Z1CutGoingIdChangedNotify;
                _deviceManager.PLCControler.Z1CutFinishIdChangedNotify += PLCControler_Z1CutFinishedIdChangedNotify;
                _deviceManager.PLCControler.Z2CutGoingIdChangedNotify += PLCControler_Z2CutGoingIdChangedNotify;
                _deviceManager.PLCControler.Z2CutFinishIdChangedNotify += PLCControler_Z2CutFinishedIdChangedNotify;
            }
            else
            {
                LogService.LogDebugInfo($"注册CutId变更通知：false, {from}");

                _deviceManager.PLCControler.Z1CutGoingIdChangedNotify -= PLCControler_Z1CutGoingIdChangedNotify;
                _deviceManager.PLCControler.Z1CutFinishIdChangedNotify -= PLCControler_Z1CutFinishedIdChangedNotify;
                _deviceManager.PLCControler.Z2CutGoingIdChangedNotify -= PLCControler_Z2CutGoingIdChangedNotify;
                _deviceManager.PLCControler.Z2CutFinishIdChangedNotify -= PLCControler_Z2CutFinishedIdChangedNotify;
            }
        }

        /// <summary>
        /// 生成切割指令日志
        /// </summary>
        private string GetCmdLog(CutLineCmdItem cmd)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"CutMethod = {_processTempData?.CutMethod}, IsPreCutRunning ={_preCutManager?.IsRunning}, IsSend={cmd?.IsSend}, Z1_ID={cmd?.Z1Info?.Id}, Z2_ID={cmd?.Z2Info?.Id}");
            return sb.ToString();
        }

        /// <summary>
        /// 执行具体切割指令
        /// </summary>
        /// <param name="index">切割指令序号</param>
        /// <param name="count">总数量</param>
        /// <param name="cutLineCmd">切割指令</param>
        /// <param name="cutLineCmdNext">下一刀指令</param>
        /// <returns>中断点返回</returns>
        private IEnumerable ExecuteCutCmd(int index, int count, CutLineCmdItem cutLineCmd, CutLineCmdItem cutLineCmdNext)
        {
            CutCmdStep cmdStep = CutCmdStep.PositionCheck;
            bool isFinished = false, canceled = false, canPause = true, canReStart = false, isNeedPreCut = false, isNeedUpdateSPD = false, isNeedUpdateHEI = false;
            HandleResult brokenReseult = HandleResult.Continue;
            _processTempData.OnCutStepEvent.Set();

            /*Step模式下的Z2切出来的第一刀需要重新调用预切割,目前仅有切割有Step,后续存在其他调用流程使用Step请注意*/
            if (_processTempData.CutMethod == CutMethod.Step && _inputData.CutActionType != CutActionType.Sharpen)
            {
                /*由于切割数据为两刀一次性发生,需要提前一刀重启预切割，若当前预切割启用则需重启预切割*/
                var fristCutId = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines[0].Id;
                if (cutLineCmdNext != null && cutLineCmdNext.Z2Info.Id == fristCutId && !cutLineCmdNext.IsSend && _bladeManager.Z2BladeInfoItem.IsChanged)
                {
                    LogService.LogDebugInfo($"当前切割ID{fristCutId}重新开启预切割-1, Z2开始切割");
                    PreCutManager.Instance.RestartWhenZ2StartWorkInStepMode();

                } /*破刀重发情况,可能Z2首刀为当前刀传入*/
                else if (cutLineCmd.Z2Info.Id == fristCutId && !cutLineCmd.IsSend && _bladeManager.Z2BladeInfoItem.IsChanged)
                {
                    LogService.LogDebugInfo($"当前切割ID{fristCutId}重新开启预切割-2, Z2开始切割");
                    PreCutManager.Instance.RestartWhenZ2StartWorkInStepMode();
                }
            }

            bool _isSharpingAferChangeBlade = false;
            //切割过程中的测高磨刀标识
            bool _sharpenAndSetupinInCut = false;

            while (!isFinished)
            {
                try
                {
                    if (!_sharpenAndSetupinInCut)
                    {
                        //发生破刀
                        if (BladeBreakCheck(index, cutLineCmd, cutLineCmdNext, out brokenReseult)
                            || _isZ1BladeExpiredAndBladeChanged
                            || _isZ2BladeExpiredAndBladeChanged
                            || (!_bladeManager.Z1BladeInfoItem.IsSubSharpenFinished && _processTempData.CutMethod != CutMethod.Z2 && _processTempData.OperationType != ProcessOpType.Sharpen && _sdcParameter.RecipeInfoItem.BladeConditioning)
                            || (!_bladeManager.Z2BladeInfoItem.IsSubSharpenFinished && _processTempData.CutMethod != CutMethod.Z1 && _processTempData.OperationType != ProcessOpType.Sharpen && _sdcParameter.RecipeInfoItem.BladeConditioning))
                        {
                            if (brokenReseult == HandleResult.Stop)
                            {
                                LogService.LogShowString($"报警ID:{(int)EAlarmType.SharpenBladeBrokenAlarm},切割流程退出");
                                throw new ProcessCanceledException();
                            }
                            else if ((brokenReseult == HandleResult.ChangeBlade && (_isZ1BladeChanged || _isZ2BladeChanged))
                                || _isZ1BladeExpiredAndBladeChanged
                                || _isZ2BladeExpiredAndBladeChanged
                                || (!_bladeManager.Z1BladeInfoItem.IsSubSharpenFinished && _processTempData.CutMethod != CutMethod.Z2 && _processTempData.OperationType != ProcessOpType.Sharpen && _sdcParameter.RecipeInfoItem.BladeConditioning)
                                || (!_bladeManager.Z2BladeInfoItem.IsSubSharpenFinished && _processTempData.CutMethod != CutMethod.Z1 && _processTempData.OperationType != ProcessOpType.Sharpen && _sdcParameter.RecipeInfoItem.BladeConditioning)) //换刀后立即进行磨刀
                            {
                                if (!_isSharpenAndSetuping)
                                {
                                    if ((_isZ1BladeExpiredAndBladeChanged
                                        || _isZ2BladeExpiredAndBladeChanged) && _sdcParameter.RecipeInfoItem.BladeConditioning)
                                    {
                                        _isBladeExpiredNeedIndexCheck = true;
                                    }
                                    _isSharpenAndSetuping = true;
                                    _isSharpenExceptionHappened = false;
                                    _isSharpingAferChangeBlade = true;

                                    if (IoC.Get<ProcessTempData>().OperationType != ProcessOpType.Sharpen)
                                    {
                                        if ((!_bladeManager.Z1BladeInfoItem.IsSubSharpenFinished) && _processTempData.CutMethod != CutMethod.Z2)
                                        {
                                            _isZ1BladeChanged = true;
                                        }

                                        if ((!_bladeManager.Z2BladeInfoItem.IsSubSharpenFinished) && _processTempData.CutMethod != CutMethod.Z1)
                                        {
                                            _isZ2BladeChanged = true;
                                        }

                                        _setupAndSharpenResult = ExSetupAndSharpen(index, cutLineCmd, cutLineCmdNext, _isZ1BladeChanged, _isZ2BladeChanged, cmdStep == CutCmdStep.TargetKerfCheck);
                                    }
                                }

                                /*只有磨刀中能执行暂停*/
                                if (IsSharpening)
                                {
                                    canPause = true;
                                }
                                else
                                {
                                    canPause = false;
                                }
                            }
                            else
                            {
                                //破刀处理结束后重新设置主轴转速
                                _deviceManager.PLCControler.SetSpindleSpeed(_processTempData.SpindleRevZ1, _processTempData.SpindleRevZ2);

                                _deviceManager.BBDControler.AlarmReset();
                                _cutHelper.ClearPLCCutData(index, false, cutLineCmd);

                                this.SetCutContinue(index);
                                this.SetSystemContinue();

                                //双刀转单刀后数据需要从头发送
                                if (brokenReseult == HandleResult.UseAnotherBlade)
                                {
                                    //重新刷新切割道UI
                                    EventAggregator.Publish(new WaferCutLineEventArgs(_processTempData.CutMethod, _cutLines));
                                }

                                throw new ReStartException();
                            }
                        }
                    }

                    //换刀后自动继续进行
                    if (_isSharpingAferChangeBlade && _isSharpenAndSetuping && !_sharpenAndSetupinInCut)
                    {
                        if (_isSharpenAndSetupFinished || IoC.Get<ProcessTempData>().OperationType == ProcessOpType.Sharpen)
                        {

                            _isZ1BladeExpiredAndBladeChanged = false;
                            _isZ2BladeExpiredAndBladeChanged = false;
                            /*todo:信号量初始清除*/
                            _isSharpenAndSetuping = false;
                            _isSharpenAndSetupFinished = false;
                            _isZ1BladeChanged = false;
                            _isZ2BladeChanged = false;
                            _isSharpingAferChangeBlade = false;

                            //[B03709]添加防呆,手动磨刀首刀破刀,换刀后继续,此时_setupAndSharpenResult对象为null
                            if (_setupAndSharpenResult != null && _setupAndSharpenResult.IsCompleted)
                            {
                                if (!_setupAndSharpenResult.Result)
                                {
                                    throw new Exception("测高流程发生异常,流程中止");
                                }
                            }

                            if (_isSharpenExceptionHappened)
                            {
                                _isSharpenExceptionHappened = false;
                                throw new Exception("SubCt流程发生异常,流程中止");
                            }

                            //破刀处理结束后重新设置主轴转速
                            _deviceManager.PLCControler.SetSpindleSpeed(_processTempData.SpindleRevZ1, _processTempData.SpindleRevZ2);

                            _deviceManager.BBDControler.AlarmReset();
                            _cutHelper.ClearPLCCutData(index, false, cutLineCmd);

                            //此处额外针对短切中破刀特殊处理
                            if (cmdStep != CutCmdStep.TargetKerfCheck)
                            {
                                this.SetCutContinue(index);
                                this.SetSystemContinue();

                                //双刀转单刀后数据需要从头发送
                                if (brokenReseult == HandleResult.UseAnotherBlade)
                                {
                                    //重新刷新切割道UI
                                    EventAggregator.Publish(new WaferCutLineEventArgs(_processTempData.CutMethod, _cutLines));
                                }

                                throw new ReStartException();
                            }
                        }
                    }
                    else
                    {
                        //是否触发过急停
                        if (SDCParameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggered && !IsSharpening)
                        {
                            EAlarmType emoAlarmType = EAlarmType.EMOClick;

                            if (_inputData.CutActionType == CutActionType.Sharpen)
                            {
                                emoAlarmType = EAlarmType.SharpenEMO;
                            }

                            //报警框提示
                            LogService.LogInfoProcess($"ERRSET,E{(int)emoAlarmType},紧急通知触发");

                            HandleResult ret = SDCManager.Instance.AlarmManager.ShowAlarm(emoAlarmType, out long spanTime);

                            if (ret == HandleResult.Stop)
                            {
                                LogService.LogShowString($"报警ID:{(int)emoAlarmType},切割流程退出");

                                if (SDCParameter.UserDefine.Item.CutAfterEmo == CutAfterEmo.Next)
                                {
                                    _cutHelper.CutPosData.UnloadCheck = true;
                                }

                                throw new ProcessCanceledException();
                            }

                            //根据决策处理数据
                            if (SDCParameter.UserDefine.Item.CutAfterEmo == CutAfterEmo.Next)
                            {
                                _processTempData.SetSkipCutlineStatus(true);

                                ChangeCutDataState(cutLineCmd, true);

                                _cutHelper.ClearPLCCutData(index, true, cutLineCmdNext);

                                _cutHelper.CutPosData.UnloadCheck = true;

                                if (cutLineCmdNext != null)
                                {
                                    this.SetCutContinue(index);
                                    this.SetSystemContinue();
                                }
                                else
                                {
                                    _lastCmdSkip = true;
                                }
                            }
                            else if (SDCParameter.UserDefine.Item.CutAfterEmo == CutAfterEmo.Current)
                            {
                                //若当前道已触发过但未切割完成
                                if (cutLineCmd.IsExecuting && !cutLineCmd.IsFinished && cutLineCmd.Z1Info.Enable && cutLineCmd.Z1Info.Z != CutDataConverterHelper.DefaultHight)
                                {
                                    _cutHelper.Z1CutLineCount--;
                                }

                                //若当前道已触发过但未切割完成
                                if (cutLineCmd.IsExecuting && !cutLineCmd.IsFinished && cutLineCmd.Z2Info.Enable && cutLineCmd.Z2Info.Z != CutDataConverterHelper.DefaultHight)
                                {
                                    _cutHelper.Z2CutLineCount--;
                                }

                                _cutHelper.ClearPLCCutData(index, true, cutLineCmd);
                                _cutHelper.ClearPLCCutData(index, true, cutLineCmdNext);

                                this.SetCutContinue(index);
                                this.SetSystemContinue();
                            }

                            SDCParameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggered = false;

                            throw new ReStartException();
                        }

                        switch (cmdStep)
                        {
                            case CutCmdStep.PositionCheck:
#if TEST
                                LogService.LogDebugInfo($"{index}  PositionCheck");
#endif
                                SDCManager.Instance.ProcessEnter.IsAlarmCutPause = false;
                                canPause = false;

                                //更新Y
                                _cutHelper.UpdateCutCmdPos(index, _cutHelper.CutCmdData, _cutLines, _processTempData.CutMethod);
                                _cutHelper.UpdateCutCmdSpeedAndHeight(index, _cutHelper.CutCmdData, _processTempData, SDCParameter);

                                if (cutLineCmdNext != null && !cutLineCmdNext.IsSend)
                                {
                                    //处理切割中的切割速度变换非人为变更
                                    _cutHelper.UpdateCutCmdPos(index + 1, _cutHelper.CutCmdData, _cutLines, _processTempData.CutMethod, true);
                                }

                                cmdStep = CutCmdStep.SendCmd;
                                break;
                            case CutCmdStep.SendCmd:
#if TEST
                                LogService.LogDebugInfo($"{index}  SendCmd");
#endif
                                //发送切割数据之前，判断当前切割指令是否需要执行预切割 切割中的预切割动作的变化均认为是需要重新开启预切割
                                if (cutLineCmd.Z1Info.Enable && cutLineCmd.Z1Info.IsNeedControlPreCut.Item1)
                                {
                                    _preCutManager.ReStartPreCut();

                                    cutLineCmd.Z1Info.IsNeedControlPreCut = new Tuple<bool, bool>(false, false);
                                }

                                if (cutLineCmd.Z1Info.Enable && cutLineCmd.Z1Info.IsNeedControlPreCut.Item2)
                                {
                                    _preCutManager.StopPreCut();

                                    cutLineCmd.Z1Info.IsNeedControlPreCut = new Tuple<bool, bool>(false, false);
                                }

                                if (cutLineCmd.Z2Info.Enable && cutLineCmd.Z2Info.IsNeedControlPreCut.Item1)
                                {
                                    _preCutManager.ReStartPreCut();

                                    cutLineCmd.Z2Info.IsNeedControlPreCut = new Tuple<bool, bool>(false, false);
                                }

                                if (cutLineCmd.Z2Info.Enable && cutLineCmd.Z2Info.IsNeedControlPreCut.Item2)
                                {
                                    _preCutManager.StopPreCut();

                                    cutLineCmd.Z2Info.IsNeedControlPreCut = new Tuple<bool, bool>(false, false);
                                }

                                if (cutLineCmd.IsSend || _cutHelper.SendCutCmd(index, cutLineCmd, count, (int)_processTempData.CutMethod, _inputData.CutActionType != CutActionType.Sharpen))
                                {
                                    if (cutLineCmdNext != null && !cutLineCmdNext.IsSend)
                                    {
                                        if (_cutHelper.SendCutCmd(index + 1, cutLineCmdNext, count, (int)_processTempData.CutMethod, _inputData.CutActionType != CutActionType.Sharpen))
                                        {
                                            cmdStep = CutCmdStep.Cutting;
                                        }
                                    }
                                    else
                                    {
                                        cmdStep = CutCmdStep.Cutting;
                                    }
                                }

                                break;
                            case CutCmdStep.Cutting:
#if TEST
                                LogService.LogDebugInfo($"{index}  Cutting");
#endif
                                //若当前切割道在暂停界面进行过补偿则需要复位数据重新下发切割道
                                if (!cutLineCmd.IsSend && cutLineCmd.ReSend)
                                {
                                    cmdStep = CutCmdStep.PositionCheck;
                                    break;
                                }

                                if (cutLineCmd.IsExecuting)
                                {
                                    canPause = true;
                                    LogService.LogDebugInfo("CutCmdStep.Cutting canPause = true");
                                    bool isZ1BladeExpired = false;
                                    bool isZ2BladeExpired = false;

                                    if (cutLineCmd.Z1Info.Enable)
                                    {
                                        double cutLength = Math.Abs(cutLineCmd.Z1Info.CuttingStartX - cutLineCmd.Z1Info.CuttingStopX) / 1000;

                                        isZ1BladeExpired = SDCManager.Instance.BladeManager.CheckBladeExpired(_bladeManager.Z1BladeInfoItem.SkipExpirationCheck, cutLength, isZ1: true);
                                    }

                                    if (cutLineCmd.Z2Info.Enable)
                                    {
                                        double cutLength = Math.Abs(cutLineCmd.Z2Info.CuttingStartX - cutLineCmd.Z2Info.CuttingStopX) / 1000;

                                        isZ2BladeExpired = SDCManager.Instance.BladeManager.CheckBladeExpired(_bladeManager.Z2BladeInfoItem.SkipExpirationCheck, cutLength, isZ1: false);
                                    }

                                    bool isBladeExpired = isZ1BladeExpired || isZ2BladeExpired;

                                    /*当前刀需要Check,在执行切割后需要马上给切割暂停。切割完成后再给暂停, 首刀角度检测不再触发切割暂停
                                     * 由于通讯时效,PLC存在开始切割第二道切割命令的情况*/
                                    //暂停切割运动
                                    if (cutLineCmd.IsNeedCheck || _isNeedIndexCheck || _isBladeExpiredNeedIndexCheck || CanFirstCutLineAngleCheck(index) || cutLineCmd.IsNeedCheckAfterSharpen || CheckChangeBladeBaseLine(cutLineCmd) || isBladeExpired)
                                    {
                                        SDCManager.Instance.ProcessEnter.IsAlarmCutPause = true;
                                        //首刀角度检测不再经过气帘 若当前为Step模式且为Twice/TwiceOnce模式时则不过气帘 仅NCS启用时不用过气帘
                                        //Fix B03465自动磨刀前取消过气帘
                                        if (CanFirstCutLineAngleCheck(index) && !cutLineCmd.IsNeedCheck && !_isNeedIndexCheck && !_isBladeExpiredNeedIndexCheck
                                            || (cutLineCmd.IsNeedCheck && _processTempData.CutMethod == CutMethod.Step && SDCParameter.KerfCheckItem.KerfCheckMethodZ2 != KerfCheckMethodZ2.Once)
                                            || (cutLineCmd.IsNeedCheck && (cutLineCmd.Z1Info.NCSEnable || cutLineCmd.Z2Info.NCSEnable) && !cutLineCmd.IsNeedVisionCheck)
                                            || (cutLineCmd.IsNeedCheck && (cutLineCmd.Z1Info.SharpenEnable || cutLineCmd.Z2Info.SharpenEnable) && !cutLineCmd.IsNeedVisionCheck)
                                            || isBladeExpired)
                                        {
                                            LogService.LogDebugInfo("切割暂停不再经过气帘");
                                            SetCutPause(false, cutLineCmd.IsNeedKerfCheck);

                                        
                                        }
                                        else
                                        {
                                            SetCutPause(true, cutLineCmd.IsNeedKerfCheck);
                                        }
                                        

                                        if ((cutLineCmd.Z1Info.Enable && (cutLineCmd.Z1Info.KerfCheckEnable || cutLineCmd.Z1Info.TargetCheckEnable || cutLineCmd.Z1Info.NCSEnable)) ||
                                            (cutLineCmd.Z2Info.Enable && (cutLineCmd.Z2Info.KerfCheckEnable || cutLineCmd.Z2Info.TargetCheckEnable || cutLineCmd.Z2Info.NCSEnable)) ||
                                            CheckChangeBladeBaseLine(cutLineCmd) || cutLineCmd.IsNeedCheckAfterSharpen || isBladeExpired)
                                        {
                                            canPause = false;
                                        }
                                    }

                                    cmdStep = CutCmdStep.CheckCutDone;
                                }

                                break;
                            case CutCmdStep.CheckCutDone:
#if TEST
                                LogService.LogDebugInfo($"{index}  CheckCutDone");
#endif
                                if (cutLineCmd.IsFinished)
                                {
                                    //TODO:显示切割百分比
                                    _cutHelper.UpdateCutLine(cutLineCmd, _processTempData.CurrentChannel);

                                    IoC.Get<AutoHeightDrop>().AdjustHeight(index, cutLineCmd);

                                    //手动磨刀需要更新刀片切割长度
                                    //if (_inputData.CutActionType != CutActionType.Sharpen)
                                    //{
                                    //    _cutHelper.UpdateCutLine(cutLineCmd, ProcessState.CurrentChannel);
                                    //}

                                    if (index >= count - 1)
                                    {
                                        _processTempData.OnCutStepEvent.Reset();

                                        bool z1NeedNCSAfterSharpen = cutLineCmd.Z1Info.NCSEnable;
                                        bool z2NeedNCSAfterSharpen = cutLineCmd.Z2Info.NCSEnable;

                                        NCSSetup(index, z1NeedNCSAfterSharpen, z2NeedNCSAfterSharpen);

                                        //最后一刀什么也不做，PLC要求
                                        isFinished = true;
                                        LogService.LogDebugInfo("当前面最后一刀完成");

                                        //最后一刀仍需要进行刀片寿命判断
                                        if (!_bladeManager.IsBladeExpired(_bladeManager.Z1BladeInfoItem.SkipExpirationCheck, _bladeManager.Z2BladeInfoItem.SkipExpirationCheck, _processTempData.CutMethod, out string lastCmdMsg, out bool z1LastAlarm, out bool z2LastAlarm))
                                        {
                                            if (_sdcParameter.UserDefine.Item.BladeFinishAlarm == BladeFinishAlarm.Stop)
                                            {
                                                //寿命检测报警过气帘
                                                SetCutPause(false);

                                                LogService.LogInfoProcess($"ERRSET,B{(int)EAlarmType.BladerScrapAlarm:d4},{lastCmdMsg}");
                                                HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.BladerScrapAlarm, out long spanTime, $"{lastCmdMsg}");
                                                LogService.LogInfoProcess($"ERR,{spanTime},B{(int)EAlarmType.BladerScrapAlarm:d4},{lastCmdMsg}");
                                                LogService.LogInfoProcess($"ERRCLR,B{(int)EAlarmType.BladerScrapAlarm:d4}");

                                                if (ret == HandleResult.Continue)
                                                {
                                                    //TODO:寿命报警界面继续需要防呆提示 产品要求不再进行二次确认
                                                    if (z1LastAlarm)
                                                    {
                                                        _bladeManager.Z1BladeInfoItem.LastExpirationMsg = lastCmdMsg;
                                                        _bladeManager.Z1BladeInfoItem.SkipExpirationCheck = true;
                                                        LogService.LogDebugInfo("Z1刀超过使用寿命设定条件,强制切割!");
                                                    }

                                                    if (z2LastAlarm)
                                                    {
                                                        _bladeManager.Z2BladeInfoItem.LastExpirationMsg = lastCmdMsg;
                                                        _bladeManager.Z2BladeInfoItem.SkipExpirationCheck = true;
                                                        LogService.LogDebugInfo("Z2刀超过使用寿命设定条件,强制切割!");
                                                    }

                                                    LogService.LogInfoProcess($"ERRRCV,切割流程,Continue");

                                                    break;
                                                }
                                                else if (ret == HandleResult.ChangeBlade)
                                                {
                                                    //寿命报警后执行了换刀操作
                                                    LogService.LogInfoProcess($"ERRRCV,切割流程,ChangeBlade");

                                                    if (z1LastAlarm)
                                                    {
                                                        _isZ1BladeExpiredAndBladeChanged = true;
                                                        _isZ1BladeChanged = true;
                                                    }

                                                    if (z2LastAlarm)
                                                    {
                                                        _isZ2BladeExpiredAndBladeChanged = true;
                                                        _isZ2BladeChanged = true;
                                                    }

                                                    // 如果换刀要判断下一刀 是否执行完 如果执行完了 要清空内部的下发指令 如果没执行 只需要清空plc内的指令
                                                    if (!cutLineCmdNext.IsExecuting)
                                                    {
                                                        _cutHelper.ClearPLCCutData(index, true, cutLineCmdNext);
                                                    }
                                                    else
                                                    {
                                                        _cutHelper.ClearPLCCutData(index, false, cutLineCmdNext);
                                                    }

                                                    //强制开启预切割增加判断 刀片寿命导致的换刀强制下一刀进行预切割
                                                    if (_isZ1BladeChanged)
                                                    {
                                                        _cutHelper.SetCmdPreCutEnable(index + 1, true, isZ1: true);
                                                    }

                                                    if (_isZ2BladeChanged)
                                                    {
                                                        _cutHelper.SetCmdPreCutEnable(index + 1, true, isZ1: false);
                                                    }
                                                }
                                            }
                                            else if (_sdcParameter.UserDefine.Item.BladeFinishAlarm == BladeFinishAlarm.Continue)
                                            {
                                                if (z1LastAlarm)
                                                {
                                                    _bladeManager.Z1BladeInfoItem.SkipExpirationCheck = true;
                                                    LogService.LogDebugInfo("BladeFinishAlarm=Continue Z1刀超过使用寿命设定条件,强制切割!");
                                                }

                                                if (z2LastAlarm)
                                                {
                                                    _bladeManager.Z2BladeInfoItem.SkipExpirationCheck = true;
                                                    LogService.LogDebugInfo("BladeFinishAlarm=Continue Z2刀超过使用寿命设定条件,强制切割!");
                                                }
                                            }
                                        }

                                        //针对最后一刀切割完成后触发软急停进行特殊处理
                                        if (SDCParameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggered && !IsSharpening)
                                        {
                                            _lastCmdSkip = true;
                                        }

                                        break;
                                    }
                                    else
                                    {
                                        cmdStep = CutCmdStep.CutPause;
                                    }
                                }

                                if (!isNeedPreCut)
                                {
                                    SetPreCutPause(cutLineCmd, cutLineCmdNext, out bool isNeedPreCutPause);

                                    isNeedPreCut = isNeedPreCutPause;
                                }

                                if (!isNeedUpdateSPD)
                                {
                                    SetUpdateSPDPause(cutLineCmd, cutLineCmdNext, out bool isNeedUpdateSPDPause);

                                    isNeedUpdateSPD = isNeedUpdateSPDPause;
                                }

                                if (!isNeedUpdateHEI)
                                {
                                    SetUpdateHEIPause(cutLineCmd, cutLineCmdNext, out bool isNeedUpdateHEIPause);

                                    isNeedUpdateHEI = isNeedUpdateHEIPause;
                                }

                                if (_processTempData.IsCutFaiure)
                                {
                                    LogService.LogDebugInfo("切割执行失败跳出流程引擎!");
                                    isFinished = true;
                                }

                                break;
                            case CutCmdStep.CutPause:
#if TEST
                                LogService.LogDebugInfo($"{index}  CutPause");
#endif
                                if (cutLineCmd.IsNeedCheck)
                                {
                                    _processTempData.OnCutStepEvent.Reset();
                                }

                                cmdStep = CutCmdStep.TargetKerfCheck;
                                break;
                            case CutCmdStep.TargetKerfCheck:
#if TEST
                                LogService.LogDebugInfo($"{index}  TargetKerfCheck");
#endif
                                TargetKerfCheck(index, cutLineCmd, IoC.Get<CutHelper>().GetNextLineSub(index, true));

                                if (CheckChangeBladeBaseLine(cutLineCmd) || cutLineCmd.IsNeedCheckAfterSharpen)
                                {
                                    canPause = false;
                                }
                                else
                                {
                                    canPause = true;
                                }

                                cmdStep = CutCmdStep.FirstCutCheck;
                                break;
                            case CutCmdStep.FirstCutCheck:
#if TEST
                                LogService.LogDebugInfo($"{index}  FirstCutCheck");
#endif
                                this.FirstCutLineAngleCheck(index, cutLineCmd);

                                if (cutLineCmd.IndexCheck || _isNeedIndexCheck)
                                {
                                    _isNeedIndexCheck = false;
                                    this.FirstCutCheck(index);
                                }

                                if (cutLineCmd.IsNeedCheckAfterSharpen || _isBladeExpiredNeedIndexCheck)
                                {
                                    _isBladeExpiredNeedIndexCheck = false;
                                    var handleResult = _alarmManager.ShowAlarm(EAlarmType.FirstCutLineCheckAfterSharpen, out _, alarmOrCall: false);
                                    if (handleResult == HandleResult.Continue || handleResult == HandleResult.Skip)
                                    {
                                    }
                                    else if (handleResult == HandleResult.Stop)
                                    {
                                        throw new ProcessCanceledException();
                                    }
                                }

                                if (CheckChangeBladeBaseLine(cutLineCmd))
                                {
                                    HandleResult checkBaseLineHandleResult = HandleResult.Stop;

                                    if (_processTempData.OperationType == ProcessOpType.Sharpen)
                                    {
                                        checkBaseLineHandleResult = _alarmManager.ShowAlarm(EAlarmType.ChangeBladeBaseLineCheckSharpen, out _, alarmOrCall: false);
                                    }
                                    else
                                    {
                                        if (cutLineCmd.Z1Info.Enable &&
                                            cutLineCmd.Z2Info.Enable &&
                                            _sdcParameter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedBaseLine &&
                                            _sdcParameter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedBaseLine)
                                        {
                                            checkBaseLineHandleResult = _alarmManager.ShowAlarm(EAlarmType.ChangeZ1Z2BladeBaseLineCheck, out _, alarmOrCall: false);
                                        }
                                        else if (cutLineCmd.Z1Info.Enable && _sdcParameter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedBaseLine)
                                        {
                                            checkBaseLineHandleResult = _alarmManager.ShowAlarm(EAlarmType.ChangeZ1BladeBaseLineCheck, out _, alarmOrCall: false);
                                        }
                                        else if (cutLineCmd.Z2Info.Enable && _sdcParameter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedBaseLine)
                                        {
                                            checkBaseLineHandleResult = _alarmManager.ShowAlarm(EAlarmType.ChangeZ2BladeBaseLineCheck, out _, alarmOrCall: false);
                                        }

                                    }

                                    if (checkBaseLineHandleResult == HandleResult.Stop)
                                    {
                                        throw new ProcessCanceledException();
                                    }
                                }

                                canPause = true;

                                cmdStep = CutCmdStep.SetUpAndSharpen;
                                break;
                            case CutCmdStep.SetUpAndSharpen:
#if TEST
                                LogService.LogDebugInfo($"{index}  SetUpAndSharpen");
#endif
                                if (!_isSharpenAndSetuping)
                                {
                                    _sharpenAndSetupinInCut = true;
                                    _isSharpenAndSetuping = true;
                                    _isSharpenExceptionHappened = false;
                                    _setupAndSharpenResult = SetupAndSharpen(index, cutLineCmd, cutLineCmdNext); //异步执行
                                }

                                /*只有磨刀中能执行暂停*/
                                if (IsSharpening)
                                {
                                    canPause = true;
                                }
                                else
                                {
                                    canPause = false;
                                }

                                if (_isSharpenAndSetupFinished)
                                {
                                    _sharpenAndSetupinInCut = false;
                                    /*todo:信号量初始清除*/
                                    _isSharpenAndSetuping = false;
                                    _isSharpenAndSetupFinished = false;

                                    if (_setupAndSharpenResult.IsCompleted)
                                    {
                                        if (!_setupAndSharpenResult.Result)
                                        {
                                            throw new Exception("测高流程发生异常,流程中止");
                                        }
                                    }

                                    if (_isSharpenExceptionHappened)
                                    {
                                        _isSharpenExceptionHappened = false;
                                        throw new Exception("SubCt流程发生异常,流程中止");
                                    }
                                    else
                                    {
                                        cmdStep = CutCmdStep.CutInfoUpdate;
                                    }
                                }

                                break;
                            case CutCmdStep.CutInfoUpdate:
#if TEST
                                LogService.LogDebugInfo($"{index}  CutInfoUpdate");
#endif
                                if (!_bladeManager.IsBladeExpired(_bladeManager.Z1BladeInfoItem.SkipExpirationCheck, _bladeManager.Z2BladeInfoItem.SkipExpirationCheck, _processTempData.CutMethod, out string msg, out bool z1Alarm, out bool z2Alarm))
                                {
                                    if (_sdcParameter.UserDefine.Item.BladeFinishAlarm == BladeFinishAlarm.Stop)
                                    {
                                        //寿命检测报警过气帘
                                        SetCutPause(false);

                                        string errorMsg = msg;
                                        LogService.LogInfoProcess($"ERRSET,B{(int)EAlarmType.BladerScrapAlarm:d4},{errorMsg}");
                                        HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.BladerScrapAlarm, out long spanTime, $"{msg}");
                                        LogService.LogInfoProcess($"ERR,{spanTime},B{(int)EAlarmType.BladerScrapAlarm:d4},{errorMsg}");
                                        LogService.LogInfoProcess($"ERRCLR,B{(int)EAlarmType.BladerScrapAlarm:d4}");

                                        if (ret == HandleResult.Continue)
                                        {
                                            //TODO:寿命报警界面继续需要防呆提示 产品要求不再进行二次确认
                                            if (z1Alarm)
                                            {
                                                _bladeManager.Z1BladeInfoItem.LastExpirationMsg = msg;
                                                _bladeManager.Z1BladeInfoItem.SkipExpirationCheck = true;
                                                LogService.LogDebugInfo("Z1刀超过使用寿命设定条件,强制切割!");
                                            }

                                            if (z2Alarm)
                                            {
                                                _bladeManager.Z2BladeInfoItem.LastExpirationMsg = msg;
                                                _bladeManager.Z2BladeInfoItem.SkipExpirationCheck = true;
                                                LogService.LogDebugInfo("Z2刀超过使用寿命设定条件,强制切割!");
                                            }

                                            cmdStep = CutCmdStep.CutContinue;
                                            LogService.LogInfoProcess($"ERRRCV,切割流程,Continue");

                                            //cutLineCmd.IsNeedClearData = true;

                                            break;
                                        }
                                        else if (ret == HandleResult.ChangeBlade)
                                        {
                                            //寿命报警后执行了换刀操作
                                            LogService.LogInfoProcess($"ERRRCV,切割流程,ChangeBlade");

                                            if (z1Alarm)
                                            {
                                                _isZ1BladeExpiredAndBladeChanged = true;
                                                _isZ1BladeChanged = true;
                                            }

                                            if (z2Alarm)
                                            {
                                                _isZ2BladeExpiredAndBladeChanged = true;
                                                _isZ2BladeChanged = true;
                                            }

                                            // 如果换刀要判断下一刀 是否执行完 如果执行完了 要清空内部的下发指令 如果没执行 只需要清空plc内的指令
                                            if (!cutLineCmdNext.IsExecuting)
                                            {
                                                _cutHelper.ClearPLCCutData(index, true, cutLineCmdNext);
                                            }
                                            else
                                            {
                                                _cutHelper.ClearPLCCutData(index, false, cutLineCmdNext);
                                            }

                                            ////执行换刀流程强制执行预切割
                                            //_preCutManager.StartPreCut();

                                            //强制开启预切割增加判断 刀片寿命导致的换刀强制下一刀进行预切割
                                            if (_isZ1BladeChanged)
                                            {
                                                _cutHelper.SetCmdPreCutEnable(index + 1, true, isZ1: true);
                                            }

                                            if (_isZ2BladeChanged)
                                            {
                                                _cutHelper.SetCmdPreCutEnable(index + 1, true, isZ1: false);
                                            }
                                        }
                                    }
                                    else if (_sdcParameter.UserDefine.Item.BladeFinishAlarm == BladeFinishAlarm.Continue)
                                    {
                                        if (z1Alarm)
                                        {
                                            _bladeManager.Z1BladeInfoItem.SkipExpirationCheck = true;
                                            LogService.LogDebugInfo("BladeFinishAlarm=Continue Z1刀超过使用寿命设定条件,强制切割!");
                                        }

                                        if (z2Alarm)
                                        {
                                            _bladeManager.Z2BladeInfoItem.SkipExpirationCheck = true;
                                            LogService.LogDebugInfo("BladeFinishAlarm=Continue Z2刀超过使用寿命设定条件,强制切割!");
                                        }

                                        cmdStep = CutCmdStep.CutContinue;
                                    }
                                }
                                else
                                {
                                    cmdStep = CutCmdStep.CutContinue;
                                }

                                break;
                            case CutCmdStep.CutContinue:
#if TEST
                                LogService.LogDebugInfo($"{index}  CutContinue");
#endif
                                _processTempData.OnCutStepEvent.Set();

                                //TODO:手动高度更改/手动切割位置更改/手动基准线更改
                                if (cutLineCmd.IsNeedCheck || cutLineCmd.IsNeedClearData)
                                {
                                    _cutHelper.ClearPLCCutData(index, true, cutLineCmdNext, isNeedPreCut || isNeedUpdateSPD);
                                    SDCManager.Instance.ProcessEnter.SetClearCutDataSignal(false);
                                }

                                this.SetCutContinue(index);
                                isFinished = true;
                                break;
                            default:
                                break;
                        }
                    }

                }
                catch (ProcessCanceledException ex)
                {
                    LogService.LogShowString($"报警ID:{ex.AlarmId},切割流程退出");
                    canceled = true;
                }
                catch (SubCTException)
                {
                    _cutHelper.SetCmdPreCutEnable(index + 1, isPreCutOn: true, isZ1: false);

                    LogService.LogDebugInfo("短切破刀后重复短切");
                    continue;
                }
                catch (ReStartException)
                {
                    canReStart = true;
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                    LogService.LogShowString($"切割流程异常退出");
                    canceled = true;
                }

                if (_isSharpingAferChangeBlade && _isSharpenAndSetuping && IsSharpening)//换刀后自动继续进行
                {
                    yield return CutInnerStep.Next;
                }
                else
                {
                    Thread.Sleep(10);

                    if (canceled)
                    {
                        yield return CutInnerStep.Cancel;
                    }

                    if (canReStart)
                    {
                        yield return CutInnerStep.ReStart;
                    }

                    //发送完数据后未开始切割前会出现立马暂停的现象 当判断到当前切割道未开始执行且切割暂停响应时则允许暂停
                    //暂时只考虑监听切割中信号死锁现象 需考虑是否存在信号延时导致的异常
                    if ((!cutLineCmd.IsExecuting || cutLineCmd.IsFinished) && _deviceManager.PLCControler.IsOnCutPaused() && (cmdStep == CutCmdStep.Cutting || cmdStep == CutCmdStep.SendCmd))
                    {
                        yield return CutInnerStep.Next;
                    }

                    if ((!cutLineCmd.IsExecuting || cutLineCmd.IsFinished) && cmdStep == CutCmdStep.CutInfoUpdate && !IsSharpening)
                    {
                        yield return CutInnerStep.Next;

                        //bool isAutoSetPause = cutLineCmd.IsNeedCheck || _isNeedIndexCheck || CanFirstCutLineAngleCheck(index) || _isBladeExpiredNeedIndexCheck
                        //    || cutLineCmd.IsNeedCheckAfterSharpen || CheckChangeBladeBaseLine(cutLineCmd);

                        //if (!isAutoSetPause)
                        //{
                        //    yield return CutInnerStep.Next;
                        //}
                    }

                    //当前指令执行完毕或者切割中允许暂停 允许暂停严格限制条件
                    if (!isFinished && canPause)
                    {
                        //若判断此刀会自动暂停则不允许进行人工暂停处理
                        bool isAutoSetPause = cutLineCmd.IsNeedCheck || _isNeedIndexCheck || CanFirstCutLineAngleCheck(index) || _isBladeExpiredNeedIndexCheck
                            || cutLineCmd.IsNeedCheckAfterSharpen || CheckChangeBladeBaseLine(cutLineCmd);

                        if (!isAutoSetPause || _processTempData.IsCutFaiure)
                        {
                            _processTempData.IsCutFaiure = false;
                            yield return CutInnerStep.Next;
                        }


                        //else
                        //{
                        //    //针对不同的检测项需要进行不同的步骤判断
                        //    if (cmdStep > CutCmdStep.CutPause && !_isSharpening)
                        //    {
                        //        if (_isNeedIndexCheck || cutLineCmd.IndexCheck || cutLineCmd.IsNeedCheckAfterSharpen || _isBladeExpiredNeedIndexCheck || CheckChangeBladeBaseLine(cutLineCmd))
                        //        {
                        //            if (cmdStep > CutCmdStep.TargetKerfCheck && !_isSharpening)
                        //            {
                        //                yield return CutInnerStep.Next;
                        //            }
                        //        }
                        //        else
                        //        {
                        //            yield return CutInnerStep.Next;
                        //        }
                        //    }
                        //}
                    }

                    /*磨刀中允许暂停且需要磨刀中完全暂停*/
                    if (IsSharpening && canPause && _processTempData.PauseResetEvent.IsAlive)
                    {
                        yield return CutInnerStep.Next;
                    }
                }


                Thread.Sleep(10);
            }

        }

        /// <summary>
        /// 检测当前切割模式下破刀情况
        /// </summary>
        /// <param name="isZ1UsedAnfBorken">Z1是否使用并破损</param>
        /// <param name="isZ2UsedAnfBorken">Z2是否使用并破损</param>
        /// <returns>使用刀片破损？</returns>
        private bool IsBladeBorken()
        {
            /*todo:手动磨刀需要破刀逻辑? 旧版本手动磨刀有*/
            if (_processTempData.CutMethod == CutMethod.Z1)
            {
                return _bladeManager.Z1BladeInfoItem.Broken != SensorState.Intact;
            }
            else if (_processTempData.CutMethod == CutMethod.Z2)
            {
                return _bladeManager.Z2BladeInfoItem.Broken != SensorState.Intact;
            }
            else
            {
                return _bladeManager.Z1BladeInfoItem.Broken != SensorState.Intact || _bladeManager.Z2BladeInfoItem.Broken != SensorState.Intact;
            }
        }

        /// <summary>
        /// 破刀检查
        /// </summary>
        /// <param name="index">切割道序号</param>
        /// <param name="cutLineCmd">当前指令</param>
        /// <param name="cutLineCmdNext">下一刀指令</param>
        /// <returns>
        /// true : 破刀
        /// <br/>
        /// false: 非破刀
        /// </returns>
        private bool BladeBreakCheck(int index, CutLineCmdItem cutLineCmd, CutLineCmdItem cutLineCmdNext, out HandleResult result)
        {
            result = HandleResult.Continue;
            var isZ1UsedAndBroken = false;
            var isZ2UsedAndBroken = false;
            //检查是否发生破刀
            if (IsBladeBorken() && !IsSharpening && !_isSharpenExceptionHappened)
            {
                /*延时500ms,防止Z1破刀标志与Z2破刀标志存在时间差*/
                Thread.Sleep(2000);
                var isManualSharpen = _inputData.CutActionType == CutActionType.Sharpen;
                SensorState z1BrokenTemp = _bladeManager.Z1BladeInfoItem.Broken;
                SensorState z2BrokenTemp = _bladeManager.Z2BladeInfoItem.Broken;
                isZ1UsedAndBroken = _processTempData.CutMethod != CutMethod.Z2 && z1BrokenTemp != SensorState.Intact;
                isZ2UsedAndBroken = _processTempData.CutMethod != CutMethod.Z1 && z2BrokenTemp != SensorState.Intact;

                if (cutLineCmdNext != null && cutLineCmdNext.IsSend && !cutLineCmdNext.IsFinished)
                {
                    //下一刀状态清除CTS
                    ChangeCutDataState(cutLineCmdNext, false);
                }

                if (index == _cutHelper.CutCmdData.Count - 1)
                {
                    //最后一刀破刀
                    _lastCmdBreak = true;
                }

                _deviceManager.PLCControler.SetCutLineCheck(false);
                StringBuilder titleMsg = new StringBuilder();
                BBDErrorAction errorAct;
                var isbrokeInfant = false;
                /*todo:目前PLC在移动到切割点给出CutGoing,再下降开始切割。目前只要Going给出就认定为切割开始*/
                if (!cutLineCmd.IsExecuting)
                {
                    /*切割前破刀需要重切*/
                    isbrokeInfant = true;
                    errorAct = BBDErrorAction.CurrentCutLine;
                }
                else
                {
                    errorAct = _sdcParameter.UserDefine.Item.BBDErrorAction;
                }

                if (isZ1UsedAndBroken)
                {
                    titleMsg.Append($"Z1{(_bladeManager.Z1BladeInfoItem.Broken == SensorState.Wear ? "磨损" : "破损")}");
                }

                if (isZ2UsedAndBroken)
                {
                    titleMsg.Append($"{(isZ1UsedAndBroken ? "和" : string.Empty)}Z2{(_bladeManager.Z2BladeInfoItem.Broken == SensorState.Wear ? "磨损" : "破损")}");
                }

                var tip = isManualSharpen ? "切割中刀片异常报警" : "刀片异常报警！";
                titleMsg.Append(tip);
                LogService.LogInfoProcess($"ERRSET,B{(int)EAlarmType.CuttingBladeBrokenAlarm:d4},{titleMsg}");
                HandleResult res = _alarmManager.ShowAlarm(EAlarmType.CuttingBladeBrokenAlarm, out long spanTime, titleMsg.ToString());
                LogService.LogInfoProcess($"ERR,{spanTime},B{(int)EAlarmType.CuttingBladeBrokenAlarm:d4},{titleMsg}");
                LogService.LogInfoProcess($"ERRCLR,B{(int)EAlarmType.CuttingBladeBrokenAlarm:d4}");

                if (res == HandleResult.Continue)
                {
                    //强制继续，人工判定假破刀
                    LogService.LogDebugInfo($"自动切割:{isManualSharpen},[破刀报警]人工判定假破刀，强制继续切割!");
                    if (_processTempData.CutMethod == CutMethod.Dual || _processTempData.CutMethod == CutMethod.Step)
                    {
                        ////判断为假破刀时，进行了换刀
                        //if (z1BrokenTemp != _bladeManager.Z1BladeInfoItem.Broken || z2BrokenTemp != _bladeManager.Z2BladeInfoItem.Broken)
                        //{
                        //    _preCutManager.StartPreCut();
                        //}

                        var isZ1RealBroke = (z1BrokenTemp != SensorState.Intact) && (_bladeManager.Z1BladeInfoItem.Broken == SensorState.Intact);
                        var isZ2RealBroke = (z2BrokenTemp != SensorState.Intact) && (_bladeManager.Z2BladeInfoItem.Broken == SensorState.Intact);
                        //双刀切割模式下，假破刀
                        _cutHelper.ProcessBrokenBladeData(cutLineCmd, _cutHelper.CutCmdData, z1BrokenTemp != SensorState.Intact, z2BrokenTemp != SensorState.Intact,
                            isZ1RealBroke, isZ2RealBroke, _processTempData.CutMethod, errorAct, isbrokeInfant);
                    }

                    if (isZ1UsedAndBroken && _bladeManager.Z1BladeInfoItem.Broken != SensorState.Intact)
                    {
                        _bladeManager.Z1BladeInfoItem.Broken = SensorState.Intact;
                        _bladeManager.SaveBladeInformation();
                        LogService.LogDebugInfo($"自动切割:{isManualSharpen},当前切割模式:{_processTempData.CutMethod},Z1破刀,人工判定为假破刀,强制执行切割!");
                    }

                    if (isZ2UsedAndBroken && _bladeManager.Z2BladeInfoItem.Broken != SensorState.Intact)
                    {
                        _bladeManager.Z2BladeInfoItem.Broken = SensorState.Intact;
                        _bladeManager.SaveBladeInformation();
                        LogService.LogDebugInfo($"自动切割:{isManualSharpen},当前切割模式:{_processTempData.CutMethod},Z2破刀,人工判定为假破刀,强制执行切割!");
                    }

                    errorAct = BBDErrorAction.CurrentCutLine;
                    LogService.LogInfoProcess($"ERRRCV,切割流程,Continue");
                }
                else if (res == HandleResult.UseAnotherBlade)
                {
                    result = HandleResult.UseAnotherBlade;

                    //Dual 模式破一把刀，使用另一把刀
                    if (_bladeManager.Z1BladeInfoItem.Broken != SensorState.Intact)
                    {
                        _processTempData.ChangeCutMethod(_processTempData.CurrentChannel, CutMethod.Z2, true);

                        _cutHelper.ChangeCutLineCutMethod(false, _processTempData.Z1Height, _processTempData.Z2Height, _cutHelper.CutCmdData, _cutLines, cutLineCmd, errorAct);
                    }
                    else
                    {
                        _processTempData.ChangeCutMethod(_processTempData.CurrentChannel, CutMethod.Z1, true);

                        _cutHelper.ChangeCutLineCutMethod(true, _processTempData.Z1Height, _processTempData.Z2Height, _cutHelper.CutCmdData, _cutLines, cutLineCmd, errorAct);
                    }

                    LogService.LogInfoProcess($"ERRRCV,切割流程,UseAnotherBlade");
                }
                else if (res == HandleResult.ChangeBlade)
                {
                    //Z1、Z2破刀后换刀；DUAL、STEP破双刀且均换刀
                    LogService.LogInfoProcess($"ERRRCV,切割流程,ChangeBlade");

                    var isZ1RealBroke = (z1BrokenTemp != SensorState.Intact) && (_bladeManager.Z1BladeInfoItem.Broken == SensorState.Intact);
                    var isZ2RealBroke = (z2BrokenTemp != SensorState.Intact) && (_bladeManager.Z2BladeInfoItem.Broken == SensorState.Intact);
                    _isZ1BladeChanged = isZ1RealBroke;
                    _isZ2BladeChanged = isZ2RealBroke;

                    if (_processTempData.CutMethod == CutMethod.Dual || _processTempData.CutMethod == CutMethod.Step)
                    {
                        _cutHelper.ProcessBrokenBladeData(cutLineCmd, _cutHelper.CutCmdData, z1BrokenTemp != SensorState.Intact, z2BrokenTemp != SensorState.Intact,
                           isZ1RealBroke, isZ2RealBroke, _processTempData.CutMethod, errorAct, isbrokeInfant);
                    }

                    if (_isZ1BladeChanged || _isZ2BladeChanged)
                        result = HandleResult.ChangeBlade;

                    //[B03694]如果在预切割过程中破刀并换刀，需要重新开启预切割
                    LogService.LogDebugInfo($"[changeblade]换刀后重启预切割");
                    if (_isZ2BladeChanged && _processTempData.CutMethod == CutMethod.Step)
                    {
                        //Z2开始切割节后换刀，在流程中检测不到z2开始工作
                        PreCutManager.Instance.IsZ2StartCuttingInStep = true;
                    }

                    //切割中破刀换刀 根据换刀决策进行预切割决策
                    if (_isZ1BladeChanged)
                    {
                        if (errorAct == BBDErrorAction.CurrentCutLine)
                        {
                            _cutHelper.SetCmdPreCutEnable(index, true, isZ1: true);
                        }
                        else
                        {
                            _cutHelper.SetCmdPreCutEnable(index + 1, true, isZ1: true);
                        }
                    }

                    if (_isZ2BladeChanged)
                    {
                        if (errorAct == BBDErrorAction.CurrentCutLine)
                        {
                            _cutHelper.SetCmdPreCutEnable(index, true, isZ1: false);
                        }
                        else
                        {
                            _cutHelper.SetCmdPreCutEnable(index + 1, true, isZ1: false);
                        }
                    }

                    //_preCutManager.ReStartPreCut();
                }
                else if (res == HandleResult.Stop)
                {
                    //停止
                    result = HandleResult.Stop;
                    LogService.LogInfoProcess($"ERRRCV,切割流程,Stop");
                }

                /*双刀数据转单刀数据在 数据转化时,已经操作IsSend等状态信号,此处无需再操作*/
                if (res != HandleResult.UseAnotherBlade)
                {
                    if (errorAct == BBDErrorAction.CurrentCutLine)
                    {
                        //若当前道已触发过但未切割完成
                        if (cutLineCmd.IsExecuting && !cutLineCmd.IsFinished && cutLineCmd.Z1Info.Enable && cutLineCmd.Z1Info.Z != CutDataConverterHelper.DefaultHight)
                        {
                            _cutHelper.Z1CutLineCount--;
                        }

                        //若当前道已触发过但未切割完成
                        if (cutLineCmd.IsExecuting && !cutLineCmd.IsFinished && cutLineCmd.Z2Info.Enable && cutLineCmd.Z2Info.Z != CutDataConverterHelper.DefaultHight)
                        {
                            _cutHelper.Z2CutLineCount--;
                        }

                        ChangeCutDataState(cutLineCmd, false);
                    }
                    else if (errorAct == BBDErrorAction.NextCutLine)
                    {
                        _processTempData.SetSkipCutlineStatus(true);

                        ChangeCutDataState(cutLineCmd, true);

                        _cutHelper.CutPosData.UnloadCheck = true;
                    }
                }

                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 清除当前下发双刀的发送信号，需要重新发送
        /// </summary>
        /// <param name="cutLineCmd">切割指令</param>
        /// <param name="setOrReset">true:置位 reset:复位</param>
        private void ChangeCutDataState(CutLineCmdItem cutLineCmd, bool setOrReset)
        {
            if (cutLineCmd != null)
            {
                cutLineCmd.IsSend = setOrReset;
                cutLineCmd.Z1Info.IsExecuting = setOrReset;
                cutLineCmd.Z2Info.IsExecuting = setOrReset;
                cutLineCmd.Z1Info.IsFinished = setOrReset;
                cutLineCmd.Z2Info.IsFinished = setOrReset;
            }
        }

        /// <summary>
        /// Target Kerf检测
        /// </summary>
        /// <param name="index">指令序号</param>
        /// <param name="cutLineCmd">当前指令</param>
        /// <param name="cutLineCmdNext">下一刀指令</param>
        private bool TargetKerfCheck(int index, CutLineCmdItem cutLineCmd, CutLineCmdItem cutLineCmdNext)
        {
            if (cutLineCmd.Z1Info.KerfCheckEnable || cutLineCmd.Z1Info.TargetCheckEnable
           || cutLineCmd.Z2Info.KerfCheckEnable || cutLineCmd.Z2Info.TargetCheckEnable)
            {
                try
                {
                    RegisteCutIdChangedNotify(false, "CuttingProcedure.TargetKerfCheck");
                    _targetKerfHelper.ExecuteKerfAndTargetCheck(index, cutLineCmd, cutLineCmdNext);

                    return true;
                }
                catch (ProcessCanceledException ex)
                {
                    throw ex;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    RegisteCutIdChangedNotify(true, "CuttingProcedure.TargetKerfCheck");
                }
            }
            return false;
        }

        /// <summary>
        /// 设定并等待PLC切割暂停
        /// </summary>
        /// <param name="isNeedAirFlow">true:过气帘 false:不过</param>
        private void SetCutPause(bool isNeedAirFlow, bool isKerf = false)
        {
            LogService.LogDebugInfo("当前道执行切割暂停");

            if (isNeedAirFlow)
            {
                _deviceManager.PLCControler.AirFlowPass(true, isKerf);
            }

            _deviceManager.PLCControler.SetCutPause(true);
            int a = 0;
            while (!_deviceManager.PLCControler.IsOnCutPaused())
            {
                Thread.Sleep(100);
                a++;

                //等待300s
                if (a >= 3000)
                {
                    throw new Exception("等待PLC CutPause 超时！");
                }
            }

            _deviceManager.PLCControler.AirFlowPass(false, isKerf);
        }

        /// <summary>
        /// 恢复系统暂停（报警会导致系统暂停）
        /// </summary>
        private void SetSystemContinue()
        {
            if (_deviceManager.PLCControler.IsOnPaused())
            {
                _deviceManager.PLCControler.ContinueAuto();
            }
        }

        /// <summary>
        /// 切割继续
        /// </summary>
        /// <param name="index">第几刀</param>
        private void SetCutContinue(int index)
        {
            IoC.Get<CustomizeAlarm>().WaitCustomizeAlarm();
            this.HighChangeExecuteSetUp(index);

            //暂停恢复至切割流程时 重新设置主轴转速
            if (_inputData.CutActionType != CutActionType.Sharpen)
            {
                _processTempData.SetSpindleRev(_sdcParameter.RecipeInfoItem.SpindleRevZ1, _sdcParameter.RecipeInfoItem.SpindleRevZ2);

                DeviceManager.Instance.PLCControler.SetSpindleSpeed(_processTempData.SpindleRevZ1, _processTempData.SpindleRevZ2);
            }

            if (!_deviceManager.PLCControler.IsCutting())
            {
                //启动切割前若设备此时处于暂停状态且无报警则需复位Pause信号
                if (_deviceManager.PLCControler.IsOnPaused() && !_deviceManager.PLCControler.IsAlarm())
                {
                    _deviceManager.PLCControler.ContinueAuto();
                }

                _deviceManager.PLCControler.SetCutStart();
            }


            _deviceManager.PLCControler.SetCutPause(false);
            SDCManager.Instance.ProcessEnter.IsAlarmCutPause = false;
            LogService.LogDebugInfo($"切割动作：{index}切割中，CutContinue");


        }

        /// <summary>
        /// 继续切割,刀高改变执行测高
        /// </summary>
        /// <param name="index">第几道</param>
        private void HighChangeExecuteSetUp(int index)
        {
            if (_sdcParameter.BladeSetupParameter.SetupParameter.SetupDeviceChange && _sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _processTempData.IsNeedNCS)
            {
                try
                {
                    //ncs测高只做一次
                    if (!IoC.Get<CutHelper>().CutCmdData[index].Z1Info.NCSEnable || !IoC.Get<CutHelper>().CutCmdData[index].Z1Info.NCSEnable)
                    {
                        SetCutPause(false);

                        bool z1SetUp = _processTempData.CutMethod != CutMethod.Z2 && _processTempData.IsNeedUpdateZ1CutHight &&
                                !IoC.Get<CutHelper>().CutCmdData[index].Z1Info.NCSEnable;
                        bool z2SetUp = _processTempData.CutMethod != CutMethod.Z1 && _processTempData.IsNeedUpdateZ2CutHight &&
                                !IoC.Get<CutHelper>().CutCmdData[index].Z2Info.NCSEnable;

                        NCSSetup(index, z1SetUp, z2SetUp);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    _processTempData.IsNeedNCS = false;
                }
            }
        }

        /// <summary>
        /// 执行首刀检测
        /// </summary>
        /// <param name="index">第几刀</param>
        /// <returns>继续/结束</returns>
        private bool FirstCutCheck(int index)
        {
            LogService.LogDebugInfo($"[切割]: 第{index}刀，执行首刀检测！");

            var res = _alarmManager.ShowAlarm(EAlarmType.FirstThreeCheck, out long spanTime, alarmOrCall: false);

            if (res == HandleResult.Skip || res == HandleResult.Continue)
            {
                return true;
            }
            else
            {
                throw new ProcessCanceledException();
            }
        }

        /// <summary>
        /// 是否可以执行首刀检测
        /// </summary>
        /// <returns>执行/不执行</returns>
        private bool CanFirstCutLineAngleCheck(int index)
        {
            return (_processTempData.AlignType == EAlignMode.R_CSP || index == 0 && _sdcParameter.FunctionSelectParameter.Item.AlignIsWork) && _inputData.CutActionType == CutActionType.AutoCut;
        }

        /// <summary>
        /// 判断是否需要进行基准线校准报警
        /// </summary>
        /// <param name="cutLineCmd">切割指令</param>
        /// <returns>需要/不需要</returns>
        private bool CheckChangeBladeBaseLine(CutLineCmdItem cutLineCmd)
        {
            if (cutLineCmd.Z1Info.Enable && _sdcParameter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedBaseLine)
            {
                return true;
            }

            if (cutLineCmd.Z2Info.Enable && _sdcParameter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedBaseLine)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 首刀切完后执行角度检查
        /// </summary>
        /// <param name="index">第几刀</param>
        /// <param name="cutLineCmd">切割指令</param>
        private void FirstCutLineAngleCheck(int index, CutLineCmdItem cutLineCmd)
        {
            double angleOffset = 999;
            double currentAngle = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(DeviceOperator.AxisName.Axis_Theta));

            //大Die的切割每一刀都需要检测角度
            if (CanFirstCutLineAngleCheck(index))
            {
                var channelData = _sdcParameter.WaferInfoItem.ChannelInfoItemList.Find(r => r.WaferChannel == _processTempData.CurrentChannel);
                var highAlignItem = _sdcParameter.AlignInfoItem; //.HighAngleCHInfoItemCollection.Find(r => r.CurrentCH == ProcessState.CurrentChannel);
                if (cutLineCmd.Z1Info.Enable)
                {
                    angleOffset = cutLineCmd.Z1Info.Angle - currentAngle;
                }
                else if (cutLineCmd.Z2Info.Enable)
                {
                    angleOffset = cutLineCmd.Z2Info.Angle - currentAngle;
                }
                else
                {
                    angleOffset = channelData.Angle + channelData.AngleOffset - currentAngle;
                }

                LogService.LogInfoProcess($"CUTCH,{_processTempData.CurrentChannel},{channelData.Angle + channelData.AngleOffset:f5},{currentAngle:f5},{Math.Abs(angleOffset):f5}");

                if (Math.Abs(angleOffset) > highAlignItem.ThetaLimit)
                {
                    var res = _alarmManager.ShowAlarm(EAlarmType.FirstLineAngleAlarm, out long spanTime, $"切割角度偏差，请仔细确认,第{index + 1}刀,角度偏差：{angleOffset:f5}");

                    if (res == HandleResult.Continue || res == HandleResult.Skip)
                    {
                        LogService.LogDebugInfo($"切割角度偏差,第{index + 1}刀,角度偏差：{angleOffset:f5},人工判定强制切割!");
                        return;
                    }
                    else if (res == HandleResult.Stop)
                    {
                        throw new ProcessCanceledException();
                    }
                }
            }
        }

        /// <summary>
        /// 切割前初始化工作
        /// </summary>
        private void InitializeState()
        {
            _cutLintCountZ1 = 0;
            _cutLintCountZ2 = 0;

            //若当前已在切割流程中则不再将此处标识位复位
            if (!_processTempData.OnCutHandle.WaitOne(10))
            {
                _IsOverNeedLogCutInfo = true;
                _uphStatisticsHelper.ProcessedCounter = SDCManager.Instance.DeviceManager.CassetteControl.CassetteFloorStatusCollection.FindAll(w => w == FloorStatus.加工完成).Count();

                //开始切割前记录当前刀片信息
                _z1CumulativeCutLength = SDCManager.Instance.BladeManager.Z1BladeInfoItem.CumulativeCutLength;
                _z2CumulativeCutLength = SDCManager.Instance.BladeManager.Z2BladeInfoItem.CumulativeCutLength;

                _z1ProcessedLines = 0;
                _z2ProcessedLines = 0;
                _channelCounter = 0;

                _processTempData.OnCutHandle.Set();
                RegisteCutIdChangedNotify(true, "CuttingProcedure.InitializeState");

                _isSharpenAndSetuping = false;
                _isSharpenAndSetupFinished = false;
                IsSharpening = false;
                _isSharpenExceptionHappened = false;

                _isNeedIndexCheck = false;
                _lastCmdBreak = false;
                _lastCmdSkip = false;
                _isNeedFirstLineCheck = false;

                _sdcParameter.UPHStatisticsParameter.Item.CuttingProgressRate = 0;

                //处于切割流程的继续切割不进行切割CH编号的清零
                /*重新切割需要清除切割完成Ch集合*/
                if (!_processTempData.IsContinueCut)
                {
                    _cutHelper.ClearCutFinishedCh();
                    EventAggregator.Publish(new CutProgressRefresh(_processTempData.CurrentChannel, 0, true));
                }
            }

            _processTempData.EmergencyStopAlarm = false;
        }

        /// <summary>
        /// 切割中执行测高或磨刀
        /// </summary>
        /// <param name="index">切割指令顺序</param>
        /// <param name="cutLineCmd">当前切割命令</param>
        private async Task<bool> SetupAndSharpen(int index, CutLineCmdItem cutLineCmd, CutLineCmdItem cutLineCmdNext)
        {
            bool isOnCutStep = _processTempData.OnCutStepEvent.WaitOne(0);

            try
            {
                _processTempData.OnCutStepEvent.Reset();

                bool z1Sharpen = _sdcParameter.RecipeInfoItem.BladeConditioning && cutLineCmd.Z1Info.SharpenEnable;
                bool z2Sharpen = _sdcParameter.RecipeInfoItem.BladeConditioning && cutLineCmd.Z2Info.SharpenEnable;

                //调整测高逻辑，无磨刀前后测高勾选时，正常判定需测高的切割道测高需在磨刀后
                bool z1NeedNCSBeforeSharpen = _sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _sdcParameter.RecipeInfoItem.AutoSetupBefore && z1Sharpen;
                bool z2NeedNCSBeforeSharpen = _sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _sdcParameter.RecipeInfoItem.AutoSetupBefore && z2Sharpen;

                //磨刀前测高 若需要磨刀则需要设置磨刀转速
                float ncsSpindleRevZ1 = _processTempData.SpindleRevZ1;
                float ncsSpindleRevZ2 = _processTempData.SpindleRevZ2;

                if (z1Sharpen || z2Sharpen)
                {
                    ncsSpindleRevZ1 = _sdcParameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ2 ? _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ2 : _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ1;
                    ncsSpindleRevZ2 = _sdcParameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ1 ? _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ1 : _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ2;
                }

                _deviceManager.PLCControler.SetSpindleSpeed(ncsSpindleRevZ1, ncsSpindleRevZ2);

                //提前设置切割模式
                CutMethod cutMethod = _processTempData.CutMethod;

                if (z1Sharpen && !z2Sharpen)
                {
                    cutMethod = CutMethod.Z1;
                }
                else if (!z1Sharpen && z2Sharpen)
                {
                    cutMethod = CutMethod.Z2;
                }
                else if (z1Sharpen && z2Sharpen)
                {
                    cutMethod = CutMethod.Dual;
                }

                _deviceManager.PLCControler.SetCutMethod((int)cutMethod);

                //磨刀前测高
                NCSSetup(index, z1NeedNCSBeforeSharpen, z2NeedNCSBeforeSharpen);

                await Task.Factory.StartNew(() =>
                {
                    _isSharpenExceptionHappened = !SubCTSharpen(index, z1Sharpen, z2Sharpen);

                    if (_sdcParameter.FunctionSelectParameter.Item.SubCTFirstCutInspection && (z1Sharpen || z2Sharpen) && index >= 0 && index <= _cutHelper.CutCmdData.Count - 1)
                    {
                        _cutHelper.CutCmdData[index + 1].IsNeedCheckAfterSharpen = true;
                    }
                });
              
                Thread.Sleep(500);           

                IsSharpening = false;

                //磨刀后测高
                /*磨刀异常后直接退出流程*/
                if (!_isSharpenExceptionHappened)
                {
                    bool z1NeedNCSAfterSharpen = cutLineCmd.Z1Info.NCSEnable || (_sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _sdcParameter.RecipeInfoItem.AutoSetupAfter && z1Sharpen);
                    bool z2NeedNCSAfterSharpen = cutLineCmd.Z2Info.NCSEnable || (_sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _sdcParameter.RecipeInfoItem.AutoSetupAfter && z2Sharpen);

                    if (z1Sharpen || z2Sharpen)
                    {
                        if (_sdcParameter.FunctionSelectParameter.Item.SubCTPreCut)
                        {
                            _preCutManager.ReStartPreCut();

                            if (cutLineCmdNext != null)
                            {
                                cutLineCmdNext.ReSendSpeed = true;
                            }
                        }
                    }

                    if (z1Sharpen || z2Sharpen)
                    {
                        ncsSpindleRevZ1 = _sdcParameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ2 ? _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ2 : _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ1;
                        ncsSpindleRevZ2 = _sdcParameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ1 ? _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ1 : _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ2;
                    }

                    _deviceManager.PLCControler.SetSpindleSpeed(ncsSpindleRevZ1, ncsSpindleRevZ2);

                    NCSSetup(index, z1NeedNCSAfterSharpen, z2NeedNCSAfterSharpen);
                }

                _deviceManager.PLCControler.SetCutMethod((int)_processTempData.CutMethod);

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
            finally
            {
                _isSharpenAndSetupFinished = true;

                if (isOnCutStep)
                {
                    _processTempData.OnCutStepEvent.Set();
                }
                else
                {
                    _processTempData.OnCutStepEvent.Reset();
                }
            }
        }

        /// <summary>
        /// 换刀后执行测高或磨刀
        /// </summary>
        /// <param name="index">切割指令顺序</param>
        /// <param name="cutLineCmd">当前切割命令</param>
        private async Task<bool> ExSetupAndSharpen(int index, CutLineCmdItem cutLineCmd, CutLineCmdItem cutLineCmdNext, bool isZ1SharpenEnable, bool isZ2SharpenEnable, bool isShortCutSharpen)
        {
            bool isOnCutStep = _processTempData.OnCutStepEvent.WaitOne(0);

            try
            {
                _processTempData.OnCutStepEvent.Reset();

                bool z1Sharpen = _sdcParameter.RecipeInfoItem.BladeConditioning && isZ1SharpenEnable;
                bool z2Sharpen = _sdcParameter.RecipeInfoItem.BladeConditioning && isZ2SharpenEnable;

                //调整测高逻辑，无磨刀前后测高勾选时，正常判定需测高的切割道测高需在磨刀后
                bool z1NeedNCSBeforeSharpen = _sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _sdcParameter.RecipeInfoItem.AutoSetupBefore && z1Sharpen;
                bool z2NeedNCSBeforeSharpen = _sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _sdcParameter.RecipeInfoItem.AutoSetupBefore && z2Sharpen;

                //磨刀前测高 若需要磨刀则需要设置磨刀转速
                float ncsSpindleRevZ1 = _processTempData.SpindleRevZ1;
                float ncsSpindleRevZ2 = _processTempData.SpindleRevZ2;

                if (z1Sharpen || z2Sharpen)
                {
                    ncsSpindleRevZ1 = _sdcParameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ2 ? _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ2 : _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ1;
                    ncsSpindleRevZ2 = _sdcParameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ1 ? _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ1 : _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ2;
                }

                _deviceManager.PLCControler.SetSpindleSpeed(ncsSpindleRevZ1, ncsSpindleRevZ2);

                //提前设置切割模式
                CutMethod cutMethod = _processTempData.CutMethod;

                if (z1Sharpen && !z2Sharpen)
                {
                    cutMethod = CutMethod.Z1;
                }
                else if (!z1Sharpen && z2Sharpen)
                {
                    cutMethod = CutMethod.Z2;
                }
                else if (z1Sharpen && z2Sharpen)
                {
                    cutMethod = CutMethod.Dual;
                }

                _deviceManager.PLCControler.SetCutMethod((int)cutMethod);

                //磨刀前测高
                NCSSetup(index, z1NeedNCSBeforeSharpen, z2NeedNCSBeforeSharpen);

                await Task.Factory.StartNew(() =>
                {
                    _isSharpenExceptionHappened = !SubCTSharpen(index, z1Sharpen, z2Sharpen);

                    if (_sdcParameter.FunctionSelectParameter.Item.SubCTFirstCutInspection && (z1Sharpen || z2Sharpen) && index >= 0 && index <= _cutHelper.CutCmdData.Count - 1)
                    {
                        //若因为短切破刀引发的换刀磨刀 则认定当前刀进行首刀检测
                        if (isShortCutSharpen)
                        {
                            if (cutLineCmd != null)
                            {
                                cutLineCmd.IsNeedCheckAfterSharpen = true;
                            }
                        }
                        else
                        {
                            if (_sdcParameter.UserDefine.Item.BBDErrorAction == BBDErrorAction.CurrentCutLine)
                            {
                                if (cutLineCmd != null)
                                {
                                    cutLineCmd.IsNeedCheckAfterSharpen = true;
                                }
                            }
                            else if (_sdcParameter.UserDefine.Item.BBDErrorAction == BBDErrorAction.NextCutLine)
                            {
                                if (cutLineCmdNext != null)
                                {
                                    cutLineCmdNext.IsNeedCheckAfterSharpen = true;
                                }
                            }
                        }
                    }
                });

                Thread.Sleep(500);

                IsSharpening = false;

                //磨刀后测高
                /*磨刀异常后直接退出流程*/
                if (!_isSharpenExceptionHappened)
                {
                    bool z1NeedNCSAfterSharpen = cutLineCmd.Z1Info.NCSEnable || _sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _sdcParameter.RecipeInfoItem.AutoSetupAfter && z1Sharpen;
                    bool z2NeedNCSAfterSharpen = cutLineCmd.Z2Info.NCSEnable || _sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _sdcParameter.RecipeInfoItem.AutoSetupAfter && z2Sharpen;

                    if (z1Sharpen || z2Sharpen)
                    {
                        if (_sdcParameter.FunctionSelectParameter.Item.SubCTPreCut)
                        {
                            _preCutManager.ReStartPreCut();

                            if (cutLineCmdNext != null)
                            {
                                cutLineCmdNext.ReSendSpeed = true;
                            }
                        }
                    }

                    //磨刀前测高 若需要磨刀则需要设置磨刀转速
                    ncsSpindleRevZ1 = _processTempData.SpindleRevZ1;
                    ncsSpindleRevZ2 = _processTempData.SpindleRevZ2;

                    if (z1Sharpen || z2Sharpen)
                    {
                        ncsSpindleRevZ1 = _sdcParameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ2 ? _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ2 : _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ1;
                        ncsSpindleRevZ2 = _sdcParameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ1 ? _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ1 : _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ2;
                    }

                    _deviceManager.PLCControler.SetSpindleSpeed(ncsSpindleRevZ1, ncsSpindleRevZ2);

                    NCSSetup(index, z1NeedNCSAfterSharpen, z2NeedNCSAfterSharpen);
                }

                _deviceManager.PLCControler.SetCutMethod((int)_processTempData.CutMethod);

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
            finally
            {
                _isSharpenAndSetupFinished = true;

                if (isOnCutStep)
                {
                    _processTempData.OnCutStepEvent.Set();
                }
                else
                {
                    _processTempData.OnCutStepEvent.Reset();
                }
            }
        }

        /// <summary>
        /// 当前片加工完成后执行测高或磨刀
        /// </summary>
        /// <param name="productId">产品ID</param>
        /// <returns>Task</returns>
        private async Task<bool> SetupAndSharpenPieces(int productId)
        {
            bool isOnCutStep = _processTempData.OnCutStepEvent.WaitOne(0);

            try
            {
                _processTempData.OnCutStepEvent.Reset();

                CheckPiecesDressEnable(productId, out bool isZ1SharpenEnable, out bool isZ2SharpenEnable);

                bool z1Sharpen = _sdcParameter.RecipeInfoItem.BladeConditioning && isZ1SharpenEnable;
                bool z2Sharpen = _sdcParameter.RecipeInfoItem.BladeConditioning && isZ2SharpenEnable;

                //调整测高逻辑，无磨刀前后测高勾选时，正常判定需测高的切割道测高需在磨刀后
                bool z1NeedNCSBeforeSharpen = _sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _sdcParameter.RecipeInfoItem.AutoSetupBefore && z1Sharpen;
                bool z2NeedNCSBeforeSharpen = _sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _sdcParameter.RecipeInfoItem.AutoSetupBefore && z2Sharpen;

                //磨刀前测高 若需要磨刀则需要设置磨刀转速
                float ncsSpindleRevZ1 = _processTempData.SpindleRevZ1;
                float ncsSpindleRevZ2 = _processTempData.SpindleRevZ2;

                if (z1Sharpen || z2Sharpen)
                {
                    ncsSpindleRevZ1 = _sdcParameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ2 ? _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ2 : _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ1;
                    ncsSpindleRevZ2 = _sdcParameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ1 ? _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ1 : _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ2;
                }

                _deviceManager.PLCControler.SetSpindleSpeed(ncsSpindleRevZ1, ncsSpindleRevZ2);

                //提前设置切割模式
                CutMethod cutMethod = _processTempData.CutMethod;

                if (z1Sharpen && !z2Sharpen)
                {
                    cutMethod = CutMethod.Z1;
                }
                else if (!z1Sharpen && z2Sharpen)
                {
                    cutMethod = CutMethod.Z2;
                }
                else if (z1Sharpen && z2Sharpen)
                {
                    cutMethod = CutMethod.Dual;
                }

                _deviceManager.PLCControler.SetCutMethod((int)cutMethod);

                //磨刀前测高
                NCSSetup(-1, z1NeedNCSBeforeSharpen, z2NeedNCSBeforeSharpen);

                await Task.Factory.StartNew(() =>
                {
                    _isSharpenExceptionHappened = !SubCTSharpen(-1, z1Sharpen, z2Sharpen);
                });

                Thread.Sleep(500);

                IsSharpening = false;

                //磨刀后测高
                /*磨刀异常后直接退出流程*/
                if (!_isSharpenExceptionHappened)
                {
                    bool z1NeedNCSAfterSharpen = _sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _sdcParameter.RecipeInfoItem.AutoSetupAfter && z1Sharpen;
                    bool z2NeedNCSAfterSharpen = _sdcParameter.FunctionSelectParameter.Item.NCSIsWork && _sdcParameter.RecipeInfoItem.AutoSetupAfter && z2Sharpen;

                    if (z1Sharpen || z2Sharpen)
                    {
                        if (_sdcParameter.FunctionSelectParameter.Item.SubCTPreCut)
                        {
                            _preCutManager.ReStartPreCut();
                        }
                    }

                    //磨刀后测高 若需要磨刀则需要设置磨刀转速
                    ncsSpindleRevZ1 = _processTempData.SpindleRevZ1;
                    ncsSpindleRevZ2 = _processTempData.SpindleRevZ2;

                    if (z1Sharpen || z2Sharpen)
                    {
                        ncsSpindleRevZ1 = _sdcParameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ2 ? _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ2 : _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ1;
                        ncsSpindleRevZ2 = _sdcParameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ1 ? _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ1 : _sdcParameter.RecipeInfoItem.Sub_CTSpindleRevZ2;
                    }

                    _deviceManager.PLCControler.SetSpindleSpeed(ncsSpindleRevZ1, ncsSpindleRevZ2);

                    NCSSetup(-1, z1NeedNCSAfterSharpen, z2NeedNCSAfterSharpen);
                }

                _deviceManager.PLCControler.SetCutMethod((int)_processTempData.CutMethod);

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
            finally
            {
                _isSharpenAndSetupFinished = true;

                if (isOnCutStep)
                {
                    _processTempData.OnCutStepEvent.Set();
                }
                else
                {
                    _processTempData.OnCutStepEvent.Reset();
                }
            }

        }

        /// <summary>
        /// ncs 测高
        /// </summary>
        /// <param name="z1Execute">z1是否NCS</param>
        /// <param name="z2Execute">z2是否NCS</param>
        private void NCSSetup(int index, bool z1Execute, bool z2Execute)
        {
            if (!z1Execute && !z2Execute)
            {
                return;
            }

            try
            {
                LogService.LogDebugInfo($"切割动作：{index}切割中，开始测高!");

                _setupAction.SetInput(new Tuple<bool, bool>(z1Execute, z2Execute));
                _setupAction.Do();

                LogService.LogDebugInfo($"切割动作：{index}切割中，结束测高!");
                return;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 子磨刀台磨刀
        /// </summary>
        /// <param name="index">切割ID</param>
        /// <param name="z1Execute">z1子磨刀台磨刀</param>
        /// <param name="z2Execute">z2子磨刀台磨刀</param>
        /// <returns>是否正常执行完成</returns>
        private bool SubCTSharpen(int index, bool z1Execute, bool z2Execute)
        {
            if (!z1Execute && !z2Execute)
            {
                return true;
            }

            try
            {
                IsSharpening = true;
                RegisteCutIdChangedNotify(false, "CuttingProcedure.SubCTSharpen");
                LogService.LogDebugInfo($"切割动作：{index}切割中，开始Sub CT磨刀!");
                SDCManager.Instance.ProcessEnter.IsAutoSharpening = true;
                _processTempData.OnDressEvent.Set();
                _subCTSharpenAction.SetInput(new Tuple<bool, bool>(z1Execute, z2Execute));
                _subCTSharpenAction.Do();
                LogService.LogDebugInfo($"切割动作：{index}切割中，结束Sub CT磨刀!");
                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
            finally
            {
                SDCManager.Instance.ProcessEnter.IsAutoSharpening = false;
                _processTempData.OnDressEvent.Reset();
                RegisteCutIdChangedNotify(true, "CuttingProcedure.SubCTSharpen");
            }
        }

        /// <summary>
        /// Z1开始切割id变更通知
        /// </summary>
        /// <param name="lineNum">切割刀数（从1开始）</param>
        private void PLCControler_Z1CutGoingIdChangedNotify(short lineNum)
        {
            Task.Run(() =>
            {
                try
                {
                    if (lineNum <= 0 || lineNum - 1 >= _cutHelper.CutCmdData.Count)
                    {
                        return;
                    }

                    if (IsSharpening)
                        return;

                    //TODO:破刀后基准线校准处理前需要断开刷新
                    //if (Common.CommonParas.CommonPara.Instance.IsManualBladeAlignRunAfterBreak)
                    //{
                    //    LogService.LogInfoOperation($"Z1:CutGoing 第{lineNum}道切割中,破刀后基准线切割,不进行UI刷新;");
                    //    return;
                    //}

                    //Z1破刀后换刀需要基准线校准,会切割一刀,并且lineNum =1会清除当前切割Index
                    //TODO破刀报警执行是需要取消CutId变更通知
                    if (!_cutHelper.CutCmdData[lineNum - 1].Z1Info.IsExecuting)
                    {
                        _cutHelper.CutCmdData[lineNum - 1].Z1Info.IsExecuting = true;
                        if (_cutHelper.CutCmdData[lineNum - 1].Z1Info.Enable)
                        {
                            double time = 1;
                            if (_cutHelper.CutCmdData[lineNum - 1].Speed != 0)
                            {
                                time = (_cutHelper.CutCmdData[lineNum - 1].Z1Info.MoveStopX - _cutHelper.CutCmdData[lineNum - 1].Z1Info.MoveStartX) / _cutHelper.CutCmdData[lineNum - 1].Speed + _cutHelper.CutCmdData[lineNum - 1].Speed / 150;
                            }

                            CutLineItem item = null;

                            if (_inputData.CutActionType != CutActionType.Sharpen)
                            {
                                item = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines[_cutHelper.CutCmdData[lineNum - 1].Z1Info.Id];
                            }
                            else
                            {
                                item = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).SharpenData[_cutHelper.CutCmdData[lineNum - 1].Z1Info.Id];
                            }

                            if (item != null)
                            {
                                item.Z1CutExcuting = true;
                            }

                            /*实切才会更新切割数量*/
                            if (_cutHelper.CutCmdData[lineNum - 1].Z1Info.Enable && _cutHelper.CutCmdData[lineNum - 1].Z1Info.Z != CutDataConverterHelper.DefaultHight)
                            {
                                _cutHelper.Z1CutLineCount++;
                            }

                            ////根据切割道ID获取当前切割Count
                            //var cutLine = _cutHelper.GetCutLineItem(_processTempData.CurrentChannel, _cutHelper.CutCmdData[lineNum - 1].Z1Info.Id);
                            //int index = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines.IndexOf(cutLine) + 1;

                            EventAggregator.Publish(new WaferLineInfoUpdateEventArgs(true, _cutHelper.CutCmdData[lineNum - 1].Z1Info.Id, _cutHelper.Z1CutLineCount, _cutHelper.CutCmdData.Count, _cutHelper.CutCmdData[lineNum - 1].Speed, true, time, _cutHelper.CutCmdData[lineNum - 1].Z1Info.Z_PV, _cutHelper.CutCmdData[lineNum - 1].Z1Info));
                            EventAggregator.Publish(new RefreshBladeHeightEventArgs(_cutHelper.Z1CutLineCount, _cutHelper.Z2CutLineCount, _cutHelper.CutCmdData[lineNum - 1].Z1Info.Z_PV, _cutHelper.CutCmdData[lineNum - 1].Z2Info.Z_PV, _cutHelper.CutCmdData[lineNum - 1].Speed, _cutHelper.CutLineCount));

                            //this.uiNotifyObj?.Publish(new ManualCutLineRefreshEventArgs() { CurrentCutLine = this._cutLineList[lineNum - 1].Z1Id + 1, CurrentCutLineZ2 = this._cutLineList[lineNum - 1].Z2Id + 1 });
                            LogService.LogInfoOperation($"Z1:CutGoing 第{_cutHelper.CutCmdData[lineNum - 1].Z1Info.Id}道切割中,共切割完成{lineNum - 1},切割速度{_cutHelper.CutCmdData[lineNum - 1].Speed}");

                            //this.uiNotifyObj?.Publish(new CuttingInfoEventArgs(1, this._cutLineList[lineNum - 1].FinalSpeed));
                            //this.uiNotifyObj?.Publish(new CuttingCountEventArgs(this.currentCutCountZ1, this._cutLineList.Count));
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            });
        }

        /// <summary>
        /// Z2开始切割id变更通知
        /// </summary>
        /// <param name="lineNum">切割刀数（从1开始）</param>
        private void PLCControler_Z2CutGoingIdChangedNotify(short lineNum)
        {
            Task.Run(() =>
            {
                try
                {
                    if (lineNum <= 0 || lineNum - 1 >= _cutHelper.CutCmdData.Count)
                    {
                        return;
                    }

                    if (IsSharpening)
                        return;

                    if (!_cutHelper.CutCmdData[lineNum - 1].Z2Info.IsExecuting)
                    {
                        _cutHelper.CutCmdData[lineNum - 1].Z2Info.IsExecuting = true;
                        if (_cutHelper.CutCmdData[lineNum - 1].Z2Info.Enable)
                        {
                            double time = 1;
                            if (_cutHelper.CutCmdData[lineNum - 1].Speed != 0)
                            {
                                time = (_cutHelper.CutCmdData[lineNum - 1].Z2Info.MoveStopX - _cutHelper.CutCmdData[lineNum - 1].Z2Info.MoveStartX) / _cutHelper.CutCmdData[lineNum - 1].Speed + _cutHelper.CutCmdData[lineNum - 1].Speed / 150;
                            }


                            CutLineItem item = null;

                            if (_inputData.CutActionType != CutActionType.Sharpen)
                            {
                                item = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines[_cutHelper.CutCmdData[lineNum - 1].Z2Info.Id];
                            }
                            else
                            {
                                item = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).SharpenData[_cutHelper.CutCmdData[lineNum - 1].Z2Info.Id];
                            }

                            if (item != null)
                            {
                                item.Z2CutExcuting = true;
                            }

                            /*实切才会更新切割数量*/
                            if (_cutHelper.CutCmdData[lineNum - 1].Z2Info.Enable && _cutHelper.CutCmdData[lineNum - 1].Z2Info.Z != CutDataConverterHelper.DefaultHight)
                            {
                                _cutHelper.Z2CutLineCount++;
                            }

                            ////根据切割道ID获取当前切割Count
                            //var cutLine = _cutHelper.GetCutLineItem(_processTempData.CurrentChannel, _cutHelper.CutCmdData[lineNum - 1].Z2Info.Id);
                            //int index = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines.IndexOf(cutLine) + 1;

                            //考虑破刀急停情况 部分切割状况下存在切割计数与实际不符的情况
                            EventAggregator.Publish(new WaferLineInfoUpdateEventArgs(true, _cutHelper.CutCmdData[lineNum - 1].Z2Info.Id, _cutHelper.Z2CutLineCount, _cutHelper.CutCmdData.Count, _cutHelper.CutCmdData[lineNum - 1].Speed, false, time, _cutHelper.CutCmdData[lineNum - 1].Z2Info.Z_PV, _cutHelper.CutCmdData[lineNum - 1].Z2Info));
                            EventAggregator.Publish(new RefreshBladeHeightEventArgs(_cutHelper.Z1CutLineCount, _cutHelper.Z2CutLineCount, _cutHelper.CutCmdData[lineNum - 1].Z1Info.Z_PV, _cutHelper.CutCmdData[lineNum - 1].Z2Info.Z_PV, _cutHelper.CutCmdData[lineNum - 1].Speed, _cutHelper.CutLineCount));
                            LogService.LogInfoOperation($"Z2:CutGoing 第{_cutHelper.CutCmdData[lineNum - 1].Z2Info.Id}道切割中,共切割完成{lineNum - 1},切割速度{_cutHelper.CutCmdData[lineNum - 1].Speed}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            });
        }
        /// <summary>
        /// 修复上一刀的切割信号
        /// </summary>
        /// <param name="index"></param>
        private void ReapiarPrevCutSignalZ1(int index)
        {
            if (index >= 0 && !_cutHelper.CutCmdData[index].Z1Info.IsExecuting)
            {
                _cutHelper.CutCmdData[index].Z1Info.IsExecuting = true;
                LogService.LogDebugInfo($"{index} : Z1 IsExecuting 信号修复");
            }
            if (index >= 0 && !_cutHelper.CutCmdData[index].Z1Info.IsFinished)
            {
                _cutHelper.CutCmdData[index].Z1Info.IsFinished = true;
                LogService.LogDebugInfo($"{index} : Z1 IsFinished 信号修复");
            }
        }

        /// <summary>
        /// 修复上一刀的切割信号
        /// </summary>
        /// <param name="index"></param>
        private void ReapiarPrevCutSignalZ2(int index)
        {
            var len = _cutHelper.CutCmdData.Count;
            if (index >= 0 && index < len && !_cutHelper.CutCmdData[index].Z2Info.IsExecuting)
            {
                _cutHelper.CutCmdData[index].Z2Info.IsExecuting = true;
                LogService.LogDebugInfo($"{index} : Z2 IsExecuting 信号修复");
            }
            if (index >= 0 && index < len && !_cutHelper.CutCmdData[index].Z2Info.IsFinished)
            {
                _cutHelper.CutCmdData[index].Z2Info.IsFinished = true;
                LogService.LogDebugInfo($"{index} : Z2 IsFinished 信号修复");
            }
        }

        /// <summary>
        /// Z1结束切割id变更通知
        /// </summary>
        /// <param name="lineNum">切割刀数（从1开始）</param>
        private void PLCControler_Z1CutFinishedIdChangedNotify(short lineNum)
        {

            Task.Run(() =>
            {
                try
                {
                    if (lineNum <= 0 || lineNum - 1 >= _cutHelper.CutCmdData.Count)
                    {
                        return;
                    }

                    if (IsSharpening)
                        return;

                    if (_bladeManager.IsBladeBaselineCalibing)
                    {
                        return;
                    }

                    if (!_cutHelper.CutCmdData[lineNum - 1].Z1Info.IsFinished && _cutHelper.CutCmdData[lineNum - 1].Z1Info.Enable)
                    {
                        ResetZ1BladeState();
                        _cutHelper.CutCmdData[lineNum - 1].Z1Info.IsFinished = true;
                        ReapiarPrevCutSignalZ1(lineNum - 2);
                        if (_cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines == null ||
                      !_cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines.Any()
                     || _cutHelper.CutCmdData[lineNum - 1].Z1Info.Id < 0 ||
                      _cutHelper.CutCmdData[lineNum - 1].Z1Info.Id > _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines.Count)
                        {
                            return;
                        }

                        var item = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines[_cutHelper.CutCmdData[lineNum - 1].Z1Info.Id];
                        if (item != null)
                        {
                            item.Z1CutFinished = true;
                        }

                        _z1ProcessedLines = lineNum;

                        // 刷新进度控制条
                        double progressRate = (_cutHelper.Z1CutLineCount + _cutHelper.Z2CutLineCount) / (double)_cutHelper.CutLineCount * 100;

                        EventAggregator.Publish(new CutProgressRefresh(_processTempData.CurrentChannel, progressRate));

                        _uphStatisticsHelper.CounterCutProcessRate(progressRate / _channelCount + 100 / _channelCount * _channelCounter);

                        LogService.LogInfoOperation($"Z1:CutEnd 第{_cutHelper.CutCmdData[lineNum - 1].Z1Info.Id}切割完成,共切割完成{lineNum},CutInIndex{lineNum - 1}");
                        double theta = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_Theta));
                        if (_inputData.CutActionType == CutActionType.Sharpen)
                        {
                            LogService.LogInfoProcess($"DL1,{_cutHelper.CutCmdData[lineNum - 1].Z1Info.Id + 1},{_cutHelper.CutCmdData[lineNum - 1].Z1Info.MoveStartX:F5},{_cutHelper.CutCmdData[lineNum - 1].Z1Info.MoveStopX:F5},{_cutHelper.CutCmdData[lineNum - 1].Z1Info.Y:f5},{_cutHelper.CutCmdData[lineNum - 1].Z1Info.Z:f5},{theta:F5}");
                        }
                        else
                        {
                            LogService.LogInfoProcess($"CUTL1,{_cutHelper.CutCmdData[lineNum - 1].Z1Info.Id + 1},{_cutHelper.CutCmdData[lineNum - 1].Z1Info.MoveStartX:F5},{_cutHelper.CutCmdData[lineNum - 1].Z1Info.MoveStopX:F5},{_cutHelper.CutCmdData[lineNum - 1].Z1Info.Y:f5},{_cutHelper.CutCmdData[lineNum - 1].Z1Info.Z:f5},{theta:F5}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoOperation(ex.ToString());
                }
            });
        }

        /// <summary>
        /// Z2结束切割id变更通知
        /// </summary>
        /// <param name="lineNum">切割刀数（从1开始）</param>
        private void PLCControler_Z2CutFinishedIdChangedNotify(short lineNum)
        {
            Task.Run(() =>
            {
                try
                {
                    if (lineNum <= 0 || lineNum - 1 >= _cutHelper.CutCmdData.Count)
                    {
                        return;
                    }

                    if (IsSharpening)
                        return;

                    if (_bladeManager.IsBladeBaselineCalibing)
                    {
                        return;
                    }

                    if (!_cutHelper.CutCmdData[lineNum - 1].Z2Info.IsFinished && _cutHelper.CutCmdData[lineNum - 1].Z2Info.Enable)
                    {
                        ResetZ2BladeState();
                        _cutHelper.CutCmdData[lineNum - 1].Z2Info.IsFinished = true;
                        ReapiarPrevCutSignalZ2(lineNum - 2);
                        if (_cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines == null
                        ||!_cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines.Any()
                       || _cutHelper.CutCmdData[lineNum - 1].Z2Info.Id < 0 ||
                       _cutHelper.CutCmdData[lineNum - 1].Z2Info.Id > _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines.Count)
                        {
                            return;
                        }

                        var item = _cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines[_cutHelper.CutCmdData[lineNum - 1].Z2Info.Id];
                        if (item != null)
                        {
                            item.Z2CutFinished = true;
                        }

                        _z2ProcessedLines = lineNum;

                        // 刷新进度控制条
                        double progressRate = (_cutHelper.Z1CutLineCount + _cutHelper.Z2CutLineCount) / (double)_cutHelper.CutLineCount * 100;

                        EventAggregator.Publish(new CutProgressRefresh(_processTempData.CurrentChannel, progressRate));

                        _uphStatisticsHelper.CounterCutProcessRate(progressRate / _channelCount + 100 / _channelCount * _channelCounter);

                        LogService.LogInfoOperation($"Z2:CutEnd 第{_cutHelper.CutCmdData[lineNum - 1].Z2Info.Id}切割完成,共切割完成{lineNum},CutInIndex{lineNum - 1}");
                        double theta = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_Theta));
                        if (_inputData.CutActionType == CutActionType.Sharpen)
                        {
                            LogService.LogInfoProcess($"DL2,{_cutHelper.CutCmdData[lineNum - 1].Z2Info.Id + 1},{_cutHelper.CutCmdData[lineNum - 1].Z2Info.MoveStartX:F5},{_cutHelper.CutCmdData[lineNum - 1].Z2Info.MoveStopX:F5},{_cutHelper.CutCmdData[lineNum - 1].Z2Info.Y:f5},{_cutHelper.CutCmdData[lineNum - 1].Z2Info.Z:f5},{theta:F5}");
                        }
                        else
                        {
                            LogService.LogInfoProcess($"CUTL2,{_cutHelper.CutCmdData[lineNum - 1].Z2Info.Id + 1},{_cutHelper.CutCmdData[lineNum - 1].Z2Info.MoveStartX:F5},{_cutHelper.CutCmdData[lineNum - 1].Z2Info.MoveStopX:F5},{_cutHelper.CutCmdData[lineNum - 1].Z2Info.Y:f5},{_cutHelper.CutCmdData[lineNum - 1].Z2Info.Z:f5},{theta:F5}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoOperation(ex.ToString());
                }
            });
        }

        /// <summary>
        /// 跳转到结束流程
        /// </summary>
        /// <param name="isNormalEnd">是否正常结束切割流程</param>
        private void TurnToFinish(bool isNormalEnd = true)
        {
            var uphStatisticHelper = IoC.Get<UPHStatisticHelper>();
            uphStatisticHelper.TerminateCuttingTime();

            _processTempData.OnCutHandle.Reset();
            _processTempData.OnCutStepEvent.Reset();

            /*清除上一片的切割速度与切割高度的补偿*/
            _processTempData.ClearSpeedAndHeightOffset(true);

            //TODO:跳转到结束流程
            RegisteCutIdChangedNotify(false, "CuttingProcedure.TurnToFinish");

            if (isNormalEnd)
            {
                _isNormalEnd = true;
            }

            //切割流程异常结束或者强制终止时需要发送CutStop信号
            _deviceManager.PLCControler.SetCutStop();

            LogCutInfo();
        }

        /// <summary>
        /// 每片结束确认刀片寿命
        /// </summary>
        private void BladerScrapCutFinish()
        {
            //流程正常结束时 跳过刀片寿命检测重新报警
            if (_bladeManager.Z1BladeInfoItem.SkipExpirationCheck || _bladeManager.Z2BladeInfoItem.SkipExpirationCheck)
            {
                string msg = (_bladeManager.Z1BladeInfoItem.SkipExpirationCheck ? "Z1" : "") + (_bladeManager.Z2BladeInfoItem.SkipExpirationCheck ? "Z2" : "") + "刀片超过使用寿命设定条件 ";
                if (_bladeManager.Z1BladeInfoItem.LastExpirationMsg != "" || _bladeManager.Z2BladeInfoItem.LastExpirationMsg != "")
                {
                    msg = _bladeManager.Z1BladeInfoItem.LastExpirationMsg;
                    if (_bladeManager.Z1BladeInfoItem.LastExpirationMsg != _bladeManager.Z2BladeInfoItem.LastExpirationMsg)
                    {
                        msg += _bladeManager.Z2BladeInfoItem.LastExpirationMsg;
                    }
                }
                string errorMsg = msg;

                _bladeManager.Z2BladeInfoItem.LastExpirationMsg = msg;

                LogService.LogInfoProcess($"ERRSET,B{(int)EAlarmType.BladerScrapAlarm:d4},{errorMsg}");
                HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.BladerScrapAlarm, out long spanTime, $"{msg}");
                LogService.LogInfoProcess($"ERR,{spanTime},B{(int)EAlarmType.BladerScrapAlarm:d4},{errorMsg}");
                LogService.LogInfoProcess($"ERRCLR,B{(int)EAlarmType.BladerScrapAlarm:d4}");
                if (ret == HandleResult.Continue)
                {
                    //TODO:寿命报警界面继续需要防呆提示 产品要求不再进行二次确认                  
                    LogService.LogInfoProcess($"ERRRCV,切割流程,Continue");
                }
                else if (ret == HandleResult.ChangeBlade)
                {
                    //寿命报警后执行了换刀操作
                    LogService.LogInfoProcess($"ERRRCV,切割流程,ChangeBlade");

                    //执行换刀流程强制执行预切割 此处直接强制开启预切割
                    _preCutManager.ReStartPreCut();
                }
            }


            LogService.LogDebugInfo("流程引擎-CuttingMotionState-ExitEvent-End");
        }

        /// <summary>
        /// 判断当前是否存在有效切割道
        /// </summary>
        /// <param name="eChannelType">晶圆CH编号</param>
        /// <returns>true:切割数据正常；false:切割数据异常</returns>
        private bool IsCutlinesNormal(EChannelType eChannelType)
        {
            try
            {
                var cutLine = _cutHelper.CutPosData.GetCHCutlineData(eChannelType);

                if (cutLine.Cutlines == null)
                {
                    return false;
                }

                if (cutLine.Cutlines.Count == 0)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private CHCutlineData GetCHCutlineData(EChannelType eChannelType)
        {
            try
            {
                var cutLine = _cutHelper.CutPosData.GetCHCutlineData(eChannelType);
                return cutLine;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 判断当前是否有跳刀情况需进行下料检测
        /// </summary>
        private bool UnloadCheck()
        {
            if (_cutHelper.CutPosData.UnloadCheck)
            {
                _processTempData.SetSkipCutlineStatus(true);

                double x = _deviceManager.PLCControler.GetUnloadXPos();
                IAxis axisX = _deviceManager.GetAxisByName(AxisName.Axis_X);

                _deviceManager.AxisMotion.SafeAbsoluteMove(axisX, x, false);
                axisX.WaitPosition(60 * 1000);

                HandleResult handleResult = _alarmManager.ShowAlarm(EAlarmType.UnloadCheckCall, out _, string.Empty, false);

                //报警进行过处理后即需复位标识
                _cutHelper.CutPosData.UnloadCheck = false;

                if (handleResult == HandleResult.Stop)
                {
                    return false;
                }
            }

            return true;
        }

        private void CheckPiecesDressEnable(int productId, out bool isZ1SharpenEnable, out bool isZ2SharpenEnable)
        {
            isZ1SharpenEnable = false;
            isZ2SharpenEnable = false;

            //判断Z1是否切割完成后磨刀
            if (_sdcParameter.RecipeInfoItem.SetModel != ParameterSetModel.FollowZ2)
            {
                if (_sdcParameter.RecipeInfoItem.Sub_CTPieces_Z1 != 0)
                {
                    isZ1SharpenEnable = productId % _sdcParameter.RecipeInfoItem.Sub_CTPieces_Z1 == 0;
                }
                else
                {
                    isZ1SharpenEnable = false;
                }
            }
            else
            {
                if (_sdcParameter.RecipeInfoItem.Sub_CTPieces_Z2 != 0)
                {
                    isZ1SharpenEnable = productId % _sdcParameter.RecipeInfoItem.Sub_CTPieces_Z2 == 0;
                }
                else
                {
                    isZ1SharpenEnable = false;
                }
            }

            //判断Z2是否切割完成后磨刀
            if (_sdcParameter.RecipeInfoItem.SetModel != ParameterSetModel.FollowZ1)
            {
                if (_sdcParameter.RecipeInfoItem.Sub_CTPieces_Z2 != 0)
                {
                    isZ2SharpenEnable = productId % _sdcParameter.RecipeInfoItem.Sub_CTPieces_Z2 == 0;
                }
                else
                {
                    isZ2SharpenEnable = false;
                }
            }
            else
            {
                if (_sdcParameter.RecipeInfoItem.Sub_CTPieces_Z1 != 0)
                {
                    isZ2SharpenEnable = productId % _sdcParameter.RecipeInfoItem.Sub_CTPieces_Z1 == 0;
                }
                else
                {
                    isZ2SharpenEnable = false;
                }
            }
        }

        protected override int Finish()
        {
            return base.Finish();
        }

        private void LogCutInfo()
        {
            if (!_IsOverNeedLogCutInfo)
            {
                return;
            }
            _processTempData.LogCuttingTime(false);
            if (_cutHelper.CmdIndex >= 0)
            {
                if (_inputData.CutActionType == CutActionType.Sharpen)
                {
                    int processedCount = _z1ProcessedLines;

                    if (_processTempData.CutMethod == CutMethod.Z1)
                    {
                        processedCount = _z1ProcessedLines;
                    }
                    else
                    {
                        processedCount = _z2ProcessedLines;
                    }

                    LogService.LogInfoProcess($"Dressing,{_processTempData.CutMethod},{processedCount}," +
                    $"{_cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).SharpenData[0].Speed:f1},{(_processTempData.CutMethod == CutMethod.Z1 ? _processTempData.Z1Height : _processTempData.Z2Height):f3}");
                }
                else
                {
                    //匹配当前应用配方
                    var paramList = IoC.Get<IParameterManager>() as IParamList;
                    var recipes = paramList.GetParameter<Recipes>();
                    RecipeItem recipeItem = recipes.Items.Find(x => x.PPID == recipes.CurrentRecipeName);

                    string recipeParentPath = "Recipes";

                    if (recipeItem != null)
                    {
                        recipeParentPath = recipeItem.ParentPath;
                    }

                    string recipePath = Path.Combine(recipeParentPath, Path.GetFileName(IoC.Get<IRecipeService>().CurApplyRecipePath));
                    LogService.LogInfoProcess($"CUT,{recipePath},{_processTempData.CutTime},{SDCManager.Instance.BladeManager.Z1BladeInfoItem.CumulativeCutLength - _z1CumulativeCutLength:F5}," +
                        $"{_z1ProcessedLines}," +
                        $"{SDCManager.Instance.BladeManager.Z2BladeInfoItem.CumulativeCutLength - _z2CumulativeCutLength:F5}," +
                        $"{_z2ProcessedLines}," +
                        $"{(_isNormalEnd ? "OK" : "NG")}," +
                        $"{_processTempData.CutSpeedValue:F1}," +
                        $"{_processTempData.Z1Height:F3}," +
                        $"{_processTempData.Z2Height:F3}," +
                        $"{_processTempData.CutMethod}");
                }
            }
            _IsOverNeedLogCutInfo = false;
        }

        /// <summary>
        /// 运动相机到最后切割道
        /// </summary>
        private bool MoveCameraToLastCutLine(out string errorInfo)
        {
            try
            {
                errorInfo = string.Empty;

                var safeAxisMotion = IoC.Get<SafeAxisMotion>();
                var semiMotion = IoC.Get<SemiMotion>();

                IAxis xAxis = _deviceManager.GetAxisByName(AxisName.Axis_X);
                IAxis y1Axis = _deviceManager.GetAxisByName(AxisName.Axis_Y_1);
                IAxis z1Axis = _deviceManager.GetAxisByName(AxisName.Axis_Z_1);
                IAxis thetaAxis = _deviceManager.GetAxisByName(AxisName.Axis_Theta);

                var cutHelper = IoC.Get<CutHelper>();
                var lastCutLine = cutHelper.CutPosData.GetCHCutlineData(IoC.Get<ProcessTempData>().CurrentChannel).Cutlines.Last();

                var bladeToCameraOffsetX1 = SDCManager.Instance.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1;
                double culineX = lastCutLine.MiddleX - bladeToCameraOffsetX1;
                double culineY = lastCutLine.GetVisionY(true);
                double angle = lastCutLine.Angle;
                LogService.LogDebugInfo($"[半自动切割]，CH={IoC.Get<ProcessTempData>().CurrentChannel}, middle_x={culineX}, y={culineY}");

                safeAxisMotion.SafeAbsoluteMove(thetaAxis, angle, false);
                semiMotion.MoveToCameraFocusPos(_deviceManager.Camera_Hight.Id, FocusType.Normal, false, false);
                safeAxisMotion.SafeAbsoluteMove(xAxis, culineX, false);
                safeAxisMotion.SafeAbsoluteMove(y1Axis, culineY, false);

                thetaAxis.WaitPosition(60 * 1000);
                xAxis.WaitPosition(60 * 1000);
                y1Axis.WaitPosition(60 * 1000);
                z1Axis.WaitPosition(60 * 1000);
                LogService.LogDebugInfo($"[半自动切割]，相机移动到最后一刀，完成，CH={IoC.Get<ProcessTempData>().CurrentChannel}");

                return true;
            }
            catch(Exception ex)
            {
                LogService.LogInfoException(ex);

                errorInfo = ex.Message;

                return false;
            }
        }

        /// <summary>
        /// 判断是否需要进行预切割的开关动作
        /// </summary>
        /// <param name="cutLineCmd">当前切割指令</param>
        /// <param name="cutLineCmdNext">下一道切割指令</param>
        /// <param name="isNeedPreCutPause">需要执行</param>
        private void SetPreCutPause(CutLineCmdItem cutLineCmd, CutLineCmdItem cutLineCmdNext, out bool isNeedPreCutPause)
        {
            bool isZ1NeedPreCut = false;
            bool isZ2NeedPreCut = false;

            if (cutLineCmd.Z1Info.Enable)
            {
                if (cutLineCmdNext != null)
                {
                    isZ1NeedPreCut = cutLineCmdNext.Z1Info.IsNeedControlPreCut.Item1 || cutLineCmdNext.Z1Info.IsNeedControlPreCut.Item2;
                }
            }

            if (cutLineCmd.Z2Info.Enable)
            {
                if (cutLineCmdNext != null)
                {
                    isZ2NeedPreCut = cutLineCmdNext.Z2Info.IsNeedControlPreCut.Item1 || cutLineCmdNext.Z2Info.IsNeedControlPreCut.Item2;
                }
            }

            isNeedPreCutPause = isZ1NeedPreCut || isZ2NeedPreCut;

            //需要执行预切割 将当前的切割指令置为需要重新下发数据
            if (isZ1NeedPreCut || isZ2NeedPreCut)
            {
                LogService.LogDebugInfo("预切割暂停");

                SetCutPause(false, cutLineCmd.IsNeedKerfCheck);

                cutLineCmd.IsNeedClearData = true;
            }
        }

        /// <summary>
        /// 判断是否需要进行切割速度更新的开关动作
        /// </summary>
        /// <param name="cutLineCmd">当前切割指令</param>
        /// <param name="cutLineCmdNext">下一道切割指令</param>
        /// <param name="isNeedUpdateSPDPause">需要执行</param>
        private void SetUpdateSPDPause(CutLineCmdItem cutLineCmd, CutLineCmdItem cutLineCmdNext, out bool isNeedUpdateSPDPause)
        {
            isNeedUpdateSPDPause = false;

            if (cutLineCmdNext != null)
            {
                isNeedUpdateSPDPause = cutLineCmdNext.IsNeedUpdateSpeed;

                //需要执行切割速度更新 将当前的切割指令置为需要重新下发数据
                if (isNeedUpdateSPDPause)
                {
                    LogService.LogDebugInfo("更新切割速度暂停");

                    SetCutPause(false, cutLineCmd.IsNeedKerfCheck);

                    cutLineCmd.IsNeedClearData = true;
                }
            }
        }

        /// <summary>
        /// 判断是否需要进行切割速度更新的开关动作
        /// </summary>
        /// <param name="cutLineCmd">当前切割指令</param>
        /// <param name="cutLineCmdNext">下一道切割指令</param>
        /// <param name="isNeedUpdateHEIPause">需要执行</param>
        private void SetUpdateHEIPause(CutLineCmdItem cutLineCmd, CutLineCmdItem cutLineCmdNext, out bool isNeedUpdateHEIPause)
        {
            isNeedUpdateHEIPause = false;

            if (cutLineCmdNext != null)
            {
                isNeedUpdateHEIPause = cutLineCmdNext.IsNeedUpdateZ1Height || cutLineCmdNext.IsNeedUpdateZ2Height;

                //需要执行切割速度更新 将当前的切割指令置为需要重新下发数据
                if (isNeedUpdateHEIPause)
                {
                    LogService.LogDebugInfo("更新切割高度暂停");

                    SetCutPause(false, cutLineCmd.IsNeedKerfCheck);

                    cutLineCmd.IsNeedClearData = true;
                }
            }
        }
        #endregion

        #region Destruct Function

        #endregion
    }

    /// <summary>
    /// 切割指令执行步骤
    /// </summary>
    public enum CutCmdStep : int
    {
        /// <summary>
        /// 指令位置检查
        /// </summary>
        PositionCheck = 0,

        /// <summary>
        /// 发送数据
        /// </summary>
        SendCmd,

        /// <summary>
        /// 切割中
        /// </summary>
        Cutting,

        /// <summary>
        /// 检查切割是否完成
        /// </summary>
        CheckCutDone,

        /// <summary>
        /// 暂停
        /// </summary>
        CutPause,

        /// <summary>
        /// 测高和磨刀
        /// </summary>
        SetUpAndSharpen,

        /// <summary>
        /// TargetKerf检测
        /// </summary>
        TargetKerfCheck,

        /// <summary>
        /// 首刀检查
        /// </summary>
        FirstCutCheck,

        /// <summary>
        /// 切割信息更新
        /// </summary>
        CutInfoUpdate,

        /// <summary>
        /// 继续
        /// </summary>
        CutContinue,
    }

    /// <summary>
    /// 切割内部流程返回类型
    /// </summary>
    public enum CutInnerStep : int
    {
        /// <summary>
        /// 下一步
        /// </summary>
        Next = 0,

        /// <summary>
        /// 重新开始
        /// </summary>
        ReStart = 1,

        /// <summary>
        /// 终止流程
        /// </summary>
        Cancel = 2,

    }
}
