using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Permission;
using MXSDC2023.BLL.Process.Align;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.TargetKerf
{

    /// <summary>
    /// TargetKerf执行辅助
    /// </summary>
    public class TargetKerfHelper
    {
        #region fields

        /// <summary>
        /// 流程中使用数据
        /// </summary>
        private ProcessTempData _tempData;

        /// <summary>
        /// 参数
        /// </summary>
        private SDCParameter _parameter = null;

        /// <summary>
        /// 切割辅助类型
        /// </summary>
        private CutHelper _cutHelper = null;

        /// <summary>
        /// 硬件
        /// </summary>
        private DeviceManager _deviceManager = null;

        /// <summary>
        /// Target检测
        /// </summary>
        private TargetAction _targetAction = null;

        /// <summary>
        /// Kerf检测
        /// </summary>
        private KerfCheckAction _kerfCheckAction = null;

        /// <summary>
        /// 视觉 
        /// </summary>
        private VisionSetAction _visionSetAction = null;

        /// <summary>
        /// 短切过程中发送切割暂停的异步任务
        /// </summary>
        private Task _z2KerfShortCutPauseTask;

        /// <summary>
        /// 刀片状态管理
        /// </summary>
        private BladeManager _bladeManager;

        /// <summary>
        /// 报警处理
        /// </summary>
        private AlarmManager _alarmManager;
        #endregion

        #region propertys

        #endregion

        #region initialize function

        /// <summary>
        /// 构造函数
        /// </summary>
        public TargetKerfHelper()
        {
            _tempData = IoC.Get<ProcessTempData>();
            _parameter = ParameterManager.Instance.Parameter;
            _cutHelper = IoC.Get<CutHelper>();
            _deviceManager = DeviceManager.Instance;
            _targetAction = new TargetAction();
            _kerfCheckAction = new KerfCheckAction();
            _visionSetAction = new VisionSetAction(false);
            _bladeManager = SDCManager.Instance.BladeManager;
            _alarmManager = SDCManager.Instance.AlarmManager;
        }
        #endregion

        #region public function

        /// <summary>
        /// 执行全自动Kerf和Target
        /// </summary>
        /// <param name="index">切割命令序号</param>
        /// <param name="cutLineCmd">当前切割命令</param>
        /// <param name="lastCutLineCmd">下一刀切割命令</param>
        public void ExecuteKerfAndTargetCheck(int index, CutLineCmdItem cutLineCmd, CutLineCmdItem lastCutLineCmd)
        {

            try
            {
                double shortCutMiddleX = double.NaN;

                //_tempData.OnShortCutStepEvent.Set();

                //执行Z2短切 Z2短切无需进行频率判断仅需判断当前道的Z1标识 Check频率以Z1为准
                if (cutLineCmd.Z1Info.KerfCheckEnable && _tempData.CutMethod == CutMethod.Step && _parameter.KerfCheckItem.KerfCheckMethodZ2 != KerfCheckMethodZ2.Once &&
                    lastCutLineCmd != null && lastCutLineCmd.Z1Info.Enable && cutLineCmd.Z1Info.IsTwiceKerfCheck)
                {
                    _tempData.SetKerfAndShortCutParam(_parameter.KerfCheckItem);

                    var cutLineData = _cutHelper.GetCutLineItem(_tempData.CurrentChannel, lastCutLineCmd.Z1Info.Id);

                    while (!Z2KerfShortCut(lastCutLineCmd, cutLineData, out shortCutMiddleX, out HandleResult handleResult))
                    {
                        if (handleResult == HandleResult.Continue)
                        {
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                }

                //关水帘或者切割水
                if (cutLineCmd.Z1Info.KerfCheckEnable || cutLineCmd.Z2Info.KerfCheckEnable)
                {
                    _deviceManager.PLCControler.SetKerfStatus(true);
                    LogService.LogDebugInfo("关水帘或者切割水");
                }

                //相机吹气
                //_deviceManager.PLCControler.CameraBlow(_parameter.KerfCheckItem.AirBlowTime);
                TargetOutput targetOutput = null;
                if (cutLineCmd.Z1Info.Enable)
                {
                    var cutLineData = _cutHelper.GetCutLineItem(_tempData.CurrentChannel, cutLineCmd.Z1Info.Id);

                    //Z1Target 检测
                    if (cutLineCmd.Z1Info.TargetCheckEnable && !cutLineCmd.Z1Info.IsTargetManualAdjust)
                    {
                        LogService.LogShowString("Z1 Target检测进行中...");
                        var alignParam = ParameterManager.Instance.Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(r => r.CurrentCH == IoC.Get<ProcessTempData>().CurrentChannel);
                        alignParam.ModelPatternMinScore = (IoC.Get<IParameterManager>() as IParamList).GetRecipeParameter<KerfCheckDataItem>()
                    .KerfScore_Z1;
                        _targetAction.SetInput(new TargetInput(MainAxis.Z1, cutLineData, cutLineCmd.Z1Info, lastCutLineCmd.Z1Info));
                        _targetAction.Do();
                        targetOutput = _targetAction.GetOutput();
                        LogService.LogShowString("Z1 Target检测完成");
                    }

                    //Z1Kerf检查
                    if (cutLineCmd.Z1Info.KerfCheckEnable && (targetOutput == null || targetOutput.TargetAutoFinished) && ((!cutLineCmd.Z1Info.IsTargetManualAdjust) || (!cutLineCmd.Z1Info.IsKerfManualAdjust)))
                    {
                        KerfInput input = null;

                        if (targetOutput is null)
                        {
                            input = new KerfInput(MainAxis.Z1, cutLineData, cutLineCmd.Z1Info, 0, 0, 0, false, 0, false, lastCutLineCmd.Z1Info);
                        }
                        else
                        {
                            input = new KerfInput(MainAxis.Z1, cutLineData, cutLineCmd.Z1Info, targetOutput.XOffset, targetOutput.YOffset, targetOutput.Score, false, 0, false, lastCutLineCmd.Z1Info);
                        }

                        _kerfCheckAction.SetInput(input);
                        _kerfCheckAction.Do();
                    }
                }

                if (cutLineCmd.Z2Info.Enable)
                {
                    var cutLineData = _cutHelper.GetCutLineItem(_tempData.CurrentChannel, cutLineCmd.Z2Info.Id);

                    //var isz2autotarget = ParameterManager.Instance.Parameter.UserDefine.Item.IsTargetIndependent ||
                    //    (!ParameterManager.Instance.Parameter.UserDefine.Item.IsTargetIndependent && _tempData.CutMethod != CutMethod.Step);
                    ////Z2Target 检测
                    if (cutLineCmd.Z2Info.TargetCheckEnable && _tempData.CutMethod != CutMethod.Step && !cutLineCmd.Z2Info.IsTargetManualAdjust)
                    {
                        LogService.LogShowString("Z2 Target检测进行中...");
                        var alignParam = ParameterManager.Instance.Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(r => r.CurrentCH == IoC.Get<ProcessTempData>().CurrentChannel);
                        alignParam.ModelPatternMinScore = (IoC.Get<IParameterManager>() as IParamList).GetRecipeParameter<KerfCheckDataItem>()
                    .KerfScore_Z2;
                        _targetAction.SetInput(new TargetInput(MainAxis.Z2, cutLineData, cutLineCmd.Z2Info, lastCutLineCmd.Z2Info));
                        _targetAction.Do();
                        targetOutput = _targetAction.GetOutput();

                        LogService.LogShowString("Z2 Target检测完成");
                    }

                    //Twice
                    if (cutLineCmd.Z1Info.KerfCheckEnable && _tempData.CutMethod == CutMethod.Step && _parameter.KerfCheckItem.KerfCheckMethodZ2 != KerfCheckMethodZ2.Once &&
                        cutLineCmd.Z1Info.IsTwiceKerfCheck &&
                        lastCutLineCmd != null && lastCutLineCmd.Z1Info.Enable && ((!lastCutLineCmd.Z1Info.IsTargetManualAdjust) || (!cutLineCmd.Z2Info.IsKerfManualAdjust)))
                    {
                        cutLineData = _cutHelper.GetCutLineItem(_tempData.CurrentChannel, lastCutLineCmd.Z1Info.Id);

                        bool isZ2StepKerf = false;
                        double middleX = 0;
                        KerfInput input = null;

                        //Twice
                        if (!double.IsNaN(shortCutMiddleX))
                        {
                            cutLineData = _cutHelper.GetCutLineItem(_tempData.CurrentChannel, lastCutLineCmd.Z1Info.Id);
                            isZ2StepKerf = true;
                            middleX = shortCutMiddleX;

                            if (targetOutput is null)
                            {
                                input = new KerfInput(MainAxis.Z2, cutLineData, cutLineCmd.Z2Info, 0, 0, 0, isZ2StepKerf, middleX, false, lastCutLineCmd.Z1Info, cutLineCmd.Z1Info);
                            }
                            else
                            {
                                input = new KerfInput(MainAxis.Z2, cutLineData, cutLineCmd.Z2Info, targetOutput.XOffset, targetOutput.YOffset, targetOutput.Score, isZ2StepKerf, middleX, false, lastCutLineCmd.Z1Info, cutLineCmd.Z1Info);
                            }

                            _kerfCheckAction.SetInput(input);
                            _kerfCheckAction.Do();
                            ReSetLight();
                        }
                    }

                    //Z2Kerf检查
                    if (cutLineCmd.Z2Info.KerfCheckEnable && (targetOutput == null || targetOutput.TargetAutoFinished))
                    {
                        KerfInput input = null;

                        //Step模式下特殊处理
                        if (_tempData.CutMethod == CutMethod.Step && _parameter.KerfCheckItem.KerfCheckMethodZ2 != KerfCheckMethodZ2.Twice && !cutLineCmd.Z2Info.IsKerfManualAdjust)
                        {
                            cutLineData = _cutHelper.GetCutLineItem(_tempData.CurrentChannel, cutLineCmd.Z2Info.Id);
                            if (targetOutput is null)
                            {
                                input = new KerfInput(MainAxis.Z2, cutLineData, cutLineCmd.Z2Info, 0, 0, 0, false, 0, true, lastCutLineCmd.Z1Info);
                            }
                            else
                            {
                                input = new KerfInput(MainAxis.Z2, cutLineData, cutLineCmd.Z2Info, targetOutput.XOffset, targetOutput.YOffset, targetOutput.Score, false, 0, true, lastCutLineCmd.Z1Info);
                            }

                            _kerfCheckAction.SetInput(input);
                            _kerfCheckAction.Do();
                        }
                        else if ((_tempData.CutMethod == CutMethod.Dual || _tempData.CutMethod == CutMethod.Z2) && ((!cutLineCmd.Z2Info.IsTargetManualAdjust) || (!cutLineCmd.Z2Info.IsKerfManualAdjust)))
                        {
                            cutLineData = _cutHelper.GetCutLineItem(_tempData.CurrentChannel, cutLineCmd.Z2Info.Id);
                            if (targetOutput is null)
                            {
                                input = new KerfInput(MainAxis.Z2, cutLineData, cutLineCmd.Z2Info, 0, 0, 0, false, 0, false, lastCutLineCmd.Z1Info);
                            }
                            else
                            {
                                input = new KerfInput(MainAxis.Z2, cutLineData, cutLineCmd.Z2Info, targetOutput.XOffset, targetOutput.YOffset, targetOutput.Score, false, 0, false, lastCutLineCmd.Z1Info);
                            }

                            _kerfCheckAction.SetInput(input);
                            _kerfCheckAction.Do();
                        }
                    }
                }
                else
                {
                    if (cutLineCmd.Z1Info.KerfCheckEnable && _tempData.CutMethod == CutMethod.Step && _parameter.KerfCheckItem.KerfCheckMethodZ2 != KerfCheckMethodZ2.Once &&
                        cutLineCmd.Z1Info.IsTwiceKerfCheck &&
                        lastCutLineCmd != null && lastCutLineCmd.Z1Info.Enable && ((!lastCutLineCmd.Z1Info.IsTargetManualAdjust) || (!cutLineCmd.Z2Info.IsKerfManualAdjust)))
                    {
                        var cutLineData = _cutHelper.GetCutLineItem(_tempData.CurrentChannel, lastCutLineCmd.Z1Info.Id);

                        bool isZ2StepKerf = false;
                        double middleX = 0;
                        KerfInput input = null;

                        //Twice
                        if (!double.IsNaN(shortCutMiddleX))
                        {
                            cutLineData = _cutHelper.GetCutLineItem(_tempData.CurrentChannel, lastCutLineCmd.Z1Info.Id);
                            isZ2StepKerf = true;
                            middleX = shortCutMiddleX;

                            if (targetOutput is null)
                            {
                                input = new KerfInput(MainAxis.Z2, cutLineData, cutLineCmd.Z2Info, 0, 0, 0, isZ2StepKerf, middleX, false, lastCutLineCmd.Z1Info, cutLineCmd.Z1Info);
                            }
                            else
                            {
                                input = new KerfInput(MainAxis.Z2, cutLineData, cutLineCmd.Z2Info, targetOutput.XOffset, targetOutput.YOffset, targetOutput.Score, isZ2StepKerf, middleX, false, lastCutLineCmd.Z1Info, cutLineCmd.Z1Info);
                            }

                            _kerfCheckAction.SetInput(input);
                            _kerfCheckAction.Do();
                            ReSetLight();
                        }
                    }
                }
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
                //_tempData.OnShortCutStepEvent.Reset();

                _deviceManager.PLCControler.SetKerfStatus(false);
                IoC.Get<KerfAndTargetPermissionChecker>().Clear();
            }

        }

        /// <summary>
        /// 短切Kerf检查之后讲相机的光源还原成刀痕检测的光源亮度
        /// </summary>
        public void ReSetLight() {
            _visionSetAction.SetInput(new VisionSetActionInput()
            {
                LowOrHighCam = false,
                Exposure = _parameter.KerfCheckItem.Exposure,
                Gain = _parameter.KerfCheckItem.Gain,
                DirLight = _parameter.KerfCheckItem.DirLight,
                OblLightX = _parameter.KerfCheckItem.OblLight,
                OblLightY = _parameter.KerfCheckItem.OblLightY,
            });
            _visionSetAction.DoAsync();
        }

        /// <summary>
        /// 执行Step Z2短切
        /// </summary>
        /// <param name="cutLineCmd">短切对应指令</param>
        /// <param name="cutLineData">切割道位置信息</param>
        /// <param name="middleX">短切后的X检查位置</param>
        /// <param name="handleResult">短切异常的决策</param>
        /// <param name="isManualCut">是否为手动执行短切 true:是 false:否</param>
        /// <returns>true: 短切正常执行结束 false:短切中发生异常</returns>
        public bool Z2KerfShortCut(CutLineCmdItem cutLineCmd, CutLineItem cutLineData, out double middleX, out HandleResult handleResult, bool isManualCut = false)
        {
            try
            {
                _tempData.OnShortCutStepEvent.Set();
                handleResult = HandleResult.Default;

                CutLineCmdItem cutCmd = new CutLineCmdItem();
                cutCmd.IsShortCutCmd = true; //标记为短切指令
                cutCmd.Speed = (float)_tempData.KerfCheckTempData.Z2KerfSpeed;
                cutCmd.DefaultSpeed = (float)_tempData.KerfCheckTempData.Z2KerfSpeed;
                _cutHelper.CalculateAccDecDistance(cutCmd.Speed, _deviceManager.GetAxisByName(AxisName.Axis_X).Param.Accelerate, out double accdistance);
                if (cutLineData.CutStartX < cutLineData.CutEndX)
                {
                    middleX = cutLineData.CutStartX + _tempData.KerfCheckTempData.Z2KerfPos;
                }
                else
                {
                    middleX = cutLineData.CutStartX - _tempData.KerfCheckTempData.Z2KerfPos;
                }
                cutCmd.Z2Info = new CutLineBladeData()
                {
                    Enable = true,
                    IsNeedSend = true,
                    Z = (float)(_parameter.BladeSetupParameter.Z2SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z2SubCTHeightOffset - (_parameter.RecipeInfoItem.WorkThickness + _parameter.RecipeInfoItem.TapeThickness -
                    _tempData.KerfCheckTempData.Z2KerfDepth)),
                    Y = (float)(_parameter.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - cutLineData.GetVisionY(false) + _parameter.OffsetParameter.BladeToCameraOffsetY2),
                    CuttingStartX = cutLineCmd.Z1Info.CuttingStartX,
                    CuttingStopX = cutLineCmd.Z1Info.CuttingStartX < cutLineCmd.Z1Info.CuttingStopX ?
                        ((float)(cutLineCmd.Z1Info.CuttingStartX + _parameter.UserDefine.Item.ClearanceStartX + _tempData.KerfCheckTempData.Z2KerfLength + _parameter.UserDefine.Item.ClearanceEndX)) :
                        ((float)(cutLineCmd.Z1Info.CuttingStartX - _parameter.UserDefine.Item.ClearanceStartX - _tempData.KerfCheckTempData.Z2KerfLength - _parameter.UserDefine.Item.ClearanceEndX)),
                    Angle = cutLineCmd.Z1Info.Angle,
                    Id = cutLineCmd.Z1Info.Id,

                };

                if (cutCmd.Z2Info.CuttingStartX < cutCmd.Z2Info.CuttingStopX)
                {
                    cutCmd.Z2Info.MoveStartX = cutCmd.Z2Info.CuttingStartX - (float)accdistance;
                    cutCmd.Z2Info.MoveStopX = cutCmd.Z2Info.CuttingStopX + (float)accdistance;
                }
                else
                {
                    cutCmd.Z2Info.MoveStartX = cutCmd.Z2Info.CuttingStartX + (float)accdistance;
                    cutCmd.Z2Info.MoveStopX = cutCmd.Z2Info.CuttingStopX - (float)accdistance;
                }

                _cutHelper.ClearPLCCutData(-1, false, null);
                _deviceManager.PLCControler.ResetCutDone();

                // Fix B03625 【新UI】【自动切割-短切】手动执行短切前旋转角度，开始执行短切后角度默认按照旋转后的角度，错误，应按照之前的角度进行短切
                //在发送短切指令之前 单独控制旋转轴旋转角度
                _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Theta), cutCmd.Z2Info.Angle, true);

                _cutHelper.SendCutCmd(0, cutCmd, 1, (int)CutMethod.Z2, true);

                //启动切割前若设备此时处于暂停状态且无报警则需复位Pause信号
                if (_deviceManager.PLCControler.IsOnPaused() && !_deviceManager.PLCControler.IsAlarm())
                {
                    _deviceManager.PLCControler.ContinueAuto();
                }

                _deviceManager.PLCControler.SetCutStart();
                LogService.LogShowString("开始短切");

                //切割开始后挂接状态监控 监控切割GoingID变化后发送暂停指令响应
                _deviceManager.PLCControler.Z2CutGoingIdChangedNotify -= PLCControler_Z2CutGoingIdChangedNotify;
                _deviceManager.PLCControler.Z2CutGoingIdChangedNotify += PLCControler_Z2CutGoingIdChangedNotify;

                int num = 600;

                while (true)
                {
                    if (!isManualCut)
                    {
                        //非手动执行短切时，需增加破刀处理
                        if (BladeBreakCheck(cutCmd, out HandleResult result))
                        {
                            if (result == HandleResult.Continue)
                            {
                                //假破刀强制继续
                                handleResult = HandleResult.Continue;

                                return false;
                            }
                            else if (result == HandleResult.ChangeBlade)
                            {
                                //真破刀 换刀
                                throw new SubCTException();
                            }
                            else if (result == HandleResult.Stop)
                            {
                                throw new ProcessCanceledException();
                            }
                        }
                    }
                    else
                    {
                        //手动切割时发生破刀时仅进行提示 暂不进行报警触发
                        if(IsBladeBorken())
                        {
                            if (_bladeManager.Z2BladeInfoItem.Broken != SensorState.Intact)
                            {
                                handleResult = HandleResult.Stop;

                                return false;
                            }
                        }
                    }

                    if (_deviceManager.PLCControler.IsCutDone())
                    {
                        break;
                    }

                    num--;
                    if (num <= 0)
                    {
                        //LogService.LogShowString("短切等待池中切割完成超时!");
                        //break;
                        throw new Exception("短切等待池中切割完成超时！");
                    }

                    Thread.Sleep(100);

                    if (_deviceManager.PLCControler.IsOnPaused() && !_deviceManager.PLCControler.IsAlarm()
                        && SDCManager.Instance.BladeManager.Z2BladeInfoItem.Broken == SensorState.Intact)
                    {
                        _deviceManager.PLCControler.ContinueAuto();
                    }
                }

                //正常短切完成后将当前切割道的短切标记置为True
                _cutHelper.CutCmdData[_cutHelper.CmdIndex].IsKerfZ2Finished = true;

                _cutHelper.ShortCutLineCmdItem = cutCmd;

                //判断暂停任务是否执行完成
                if (_z2KerfShortCutPauseTask != null && !_z2KerfShortCutPauseTask.IsCompleted)
                {
                    _z2KerfShortCutPauseTask.Wait();
                }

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

                _deviceManager.PLCControler.AirFlowPass(false, false);

                //短切结束后执行数据清除动作
                _cutHelper.ClearPLCCutData(-1, false, null);

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _deviceManager.PLCControler.Z2CutGoingIdChangedNotify -= PLCControler_Z2CutGoingIdChangedNotify;
                _tempData.OnShortCutStepEvent.Reset();
            }
        }

        #endregion

        #region private function

        /// <summary>
        /// 监控轴GoingId变化以判断切割开始
        /// </summary>
        /// <param name="obj">切割GoingID</param>
        private void PLCControler_Z2CutGoingIdChangedNotify(short obj)
        {
            //当切割GoingID为1时则判定当前切割道开始切割
            if (obj == 1)
            {
                _z2KerfShortCutPauseTask = Task.Run(() =>
                {
                    //短切进行中设置PLC暂停过气帘
                    LogService.LogDebugInfo("短切完成后发送切割暂停进行过气帘动作");

                    _deviceManager.PLCControler.AirFlowPass(true, false);

                    _deviceManager.PLCControler.SetCutPause(true);
                });
            }
        }

        /// <summary>
        /// 破刀检查
        /// </summary>
        /// <param name="cutLineCmd">当前指令</param>
        /// <returns>
        /// true : 破刀
        /// <br/>
        /// false: 非破刀
        /// </returns>
        private bool BladeBreakCheck(CutLineCmdItem cutLineCmd, out HandleResult result)
        {
            result = HandleResult.Continue;

            var isZ2UsedAndBroken = false;

            //检查是否发生破刀
            if (IsBladeBorken())
            {
                Thread.Sleep(2000);

                SensorState z1BrokenTemp = _bladeManager.Z1BladeInfoItem.Broken;
                SensorState z2BrokenTemp = _bladeManager.Z2BladeInfoItem.Broken;

                isZ2UsedAndBroken = z2BrokenTemp != SensorState.Intact;

                _deviceManager.PLCControler.SetCutLineCheck(false);
                StringBuilder titleMsg = new StringBuilder();

                if (isZ2UsedAndBroken)
                {
                    titleMsg.Append($"Z2{(_bladeManager.Z2BladeInfoItem.Broken == SensorState.Wear ? "磨损" : "破损")}");
                }

                var tip = ",短切刀片异常报警";
                titleMsg.Append(tip);
                LogService.LogInfoProcess($"ERRSET,B{(int)EAlarmType.CuttingBladeBrokenAlarm:d4},{titleMsg}");
                HandleResult res = _alarmManager.ShowAlarm(EAlarmType.CuttingBladeBrokenAlarm, out long spanTime, titleMsg.ToString());
                LogService.LogInfoProcess($"ERR,{spanTime},B{(int)EAlarmType.CuttingBladeBrokenAlarm:d4},{titleMsg}");
                LogService.LogInfoProcess($"ERRCLR,B{(int)EAlarmType.CuttingBladeBrokenAlarm:d4}");

                if (res == HandleResult.Continue)
                {
                    if (isZ2UsedAndBroken && _bladeManager.Z2BladeInfoItem.Broken != SensorState.Intact)
                    {
                        _bladeManager.Z2BladeInfoItem.Broken = SensorState.Intact;
                        _bladeManager.SaveBladeInformation();

                        LogService.LogDebugInfo($"Z2短切,[破刀报警]人工判定假破刀，强制继续切割!");
                    }

                    result = HandleResult.Continue;

                    LogService.LogInfoProcess($"ERRRCV,切割流程,Continue");
                }
                else if (res == HandleResult.ChangeBlade)
                {
                    result = HandleResult.ChangeBlade;

                    LogService.LogInfoProcess($"ERRRCV,切割流程,ChangeBlade");

                    var isZ2RealBroke = (z2BrokenTemp != SensorState.Intact) && (_bladeManager.Z2BladeInfoItem.Broken == SensorState.Intact);

                    //_isZ2BladeChanged = isZ2RealBroke;

                    //if (_isZ2BladeChanged)
                    //    result = HandleResult.ChangeBlade;

                    ////[B03694]如果在预切割过程中破刀并换刀，需要重新开启预切割
                    //LogService.LogDebugInfo($"[changeblade]换刀后重启预切割");

                    //if (_isZ2BladeChanged && _processTempData.CutMethod == CutMethod.Step)
                    //{
                    //    //Z2开始切割节后换刀，在流程中检测不到z2开始工作
                    //    PreCutManager.Instance.IsZ2StartCuttingInStep = true;
                    //}
                    //_preCutManager.ReStartPreCut();
                }
                else if (res == HandleResult.Stop)
                {
                    //停止
                    result = HandleResult.Stop;
                    LogService.LogInfoProcess($"ERRRCV,切割流程,Stop");
                }

                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 检测当前切割模式下破刀情况(短切仅需考虑Z2状态)
        /// </summary>
        /// <returns>使用刀片破损？</returns>
        private bool IsBladeBorken()
        {
            return _bladeManager.Z2BladeInfoItem.Broken != SensorState.Intact;
        }

        #endregion

        #region destruct function

        #endregion
    }
}
