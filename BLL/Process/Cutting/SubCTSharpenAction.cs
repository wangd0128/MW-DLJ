using MwFramework.DFTComponent.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Extension;
using MXSDC2023.Models.ProcessData;
using SemiconductorVisionAlgorithm.SemiOCR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Markup.Localizer;

namespace MXSDC2023.BLL.Process.Cutting
{
    /// <summary>
    /// 子磨刀台磨刀
    /// </summary>
    public class SubCTSharpenAction : ActionBase<Tuple<bool, bool>, object>
    {
        #region Fields
        /// <summary>
        /// 最后一刀发生破刀
        /// </summary>
        private bool _lastCmdBreak = false;
        /// <summary>
        /// 生成子磨刀位置
        /// </summary>
        private GenerateSharpenDataAction _generateSharpenData = null;

        /// <summary>
        /// 切割辅助
        /// </summary>
        private CutHelper _cutHelper = null;

        /// <summary>
        /// 磨刀指令
        /// </summary>
        private List<CutLineCmdItem> _sharpenCmdList = null;

        /// <summary>
        /// 刀片管理
        /// </summary>
        private BladeManager _bladeManager = null;

        /// <summary>
        /// 预切割管理
        /// </summary>
        private PreCutManager _preCutManager = null;

        /// <summary>
        /// 参数管理
        /// </summary>
        private SDCParameter _sdcParam = null;

        /// <summary>
        /// 流程临时数据
        /// </summary>
        private ProcessTempData _processTempData = null;

        /// <summary>
        /// 设备管理
        /// </summary>
        private DeviceManager _deviceManager = null;

        /// <summary>
        /// Z1磨刀计数
        /// </summary>
        private int _z1SharpenLines = 0;

        /// <summary>
        /// Z2磨刀计数
        /// </summary>
        private int _z2SharpenLines = 0;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public override string Name => "Sub CT 磨刀";
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public SubCTSharpenAction()
        {
            _generateSharpenData = new GenerateSharpenDataAction();
            _cutHelper = IoC.Get<CutHelper>();
            _bladeManager = BladeManager.Instance;
            _preCutManager = PreCutManager.Instance;
            _processTempData = IoC.Get<ProcessTempData>();
            _sdcParam = SDCManager.Instance.ParamterManager.Parameter;
            _deviceManager = DeviceManager.Instance;
        }
        #endregion

        #region Public Function

        #endregion

        #region Private Function

        /// <summary>
        /// 恢复系统暂停（报警会导致系统暂停）
        /// </summary>
        private void SetSystemContinue()
        {
            if (DeviceManager.PLCControler.IsOnPaused())
            {
                DeviceManager.PLCControler.ContinueAuto();
            }
        }

        /// <summary>
        /// 检测当前切割模式下破刀情况
        /// </summary>
        /// <param name="cutMethod">切割方法</param>
        /// <returns>使用刀片破损？</returns>
        private bool IsBladeBorken(int cutMethod)
        {
            if (cutMethod == (int)CutMethod.Z1)
            {
                return _bladeManager.Z1BladeInfoItem.Broken != SensorState.Intact;
            }
            else if (cutMethod == (int)CutMethod.Z2)
            {
                return _bladeManager.Z2BladeInfoItem.Broken != SensorState.Intact;
            }
            else
            {
                return _bladeManager.Z1BladeInfoItem.Broken != SensorState.Intact || _bladeManager.Z2BladeInfoItem.Broken != SensorState.Intact;
            }
        }

        /// <summary>
        /// 破刀后切割状态更新
        /// </summary>
        /// <param name="isZ1Broken">Z1破刀?</param>
        /// <param name="isZ2Broken">Z2破刀?</param>
        /// <param name="cutLineCmdItem">当前切割命令</param>
        private void InitSignal(bool isZ1Broken, bool isZ2Broken, CutLineCmdItem cutLineCmdItem)
        {
            if (isZ1Broken)
            {
                if (cutLineCmdItem.IsSend)
                {
                    /*磨刀台破刀默认下一道,没有执行中的标志,暂不考虑磨刀前破刀情况*/
                    cutLineCmdItem.Z1Info.IsFinished = true;
                }
            }

            if (isZ2Broken)
            {
                /*磨刀台破刀默认下一道,没有执行中的标志,暂不考虑磨刀前破刀情况*/
                cutLineCmdItem.Z2Info.IsFinished = true;
            }
        }

        /// <summary>
        /// 执行前检查
        /// </summary>
        /// <returns>通过/不通过</returns>
        protected override bool Check()
        {
            DeviceManager.PLCControler.Z1CutFinishIdChangedNotify += PLCControler_Z1CutFinishIdChangedNotify;
            DeviceManager.PLCControler.Z2CutFinishIdChangedNotify += PLCControler_Z2CutFinishIdChangedNotify;
            CimService.BladeSharpeStart();
            ProcessTempData.OnCutStepEvent.Set();
            return true;
        }

        /// <summary>
        /// 执行全自动磨刀
        /// </summary>
        protected override void Run()
        {
            try
            {
                //判断当前切割中磨刀参数是否为0 Z1触发子磨刀台磨刀
                if (InputData.Item1)
                {
                    if (Parameter.RecipeInfoItem.SetModel != ParameterSetModel.FollowZ2)
                    {
                        if (Parameter.RecipeInfoItem.Sub_CTLinesCutting_Z1 == 0 && !BladeManager.Instance.Z1BladeInfoItem.IsNew)
                        {
                            LogService.LogShowString("Z1旧刀切割中磨刀刀数设置为0，跳过子磨刀台磨刀");
                            return;
                        }
                    }
                    else
                    {
                        if (Parameter.RecipeInfoItem.Sub_CTLinesCutting_Z2 == 0 && !BladeManager.Instance.Z1BladeInfoItem.IsNew)
                        {
                            LogService.LogShowString("Z2旧刀切割中磨刀刀数设置为0，跳过子磨刀台磨刀");
                            return;
                        }
                    }
                }

                if (InputData.Item2)
                {
                    if (Parameter.RecipeInfoItem.SetModel != ParameterSetModel.FollowZ1)
                    {
                        if (Parameter.RecipeInfoItem.Sub_CTLinesCutting_Z2 == 0 && !BladeManager.Instance.Z2BladeInfoItem.IsNew)
                        {
                            LogService.LogShowString("Z2旧刀切割中磨刀刀数设置为0，跳过子磨刀台磨刀");
                            return;
                        }
                    }
                    else
                    {
                        if (Parameter.RecipeInfoItem.Sub_CTLinesCutting_Z1 == 0 && !BladeManager.Instance.Z2BladeInfoItem.IsNew)
                        {
                            LogService.LogShowString("Z2旧刀切割中磨刀刀数设置为0，跳过子磨刀台磨刀");
                            return;
                        }
                    }
                }

                //子磨刀台开始磨刀
                _generateSharpenData.SetDressedLines(0, 0);

                _z1SharpenLines = 0;
                _z2SharpenLines = 0;

                //循环判断子磨刀台是否正常
                while (!Sharpen())
                {
                    continue;
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                throw ex;
            }
            finally
            {
                //SDCManager.Instance.ProcessEnter.IsAutoSharpening = false;
            }
        }

        /// <summary>
        /// 完成后动作
        /// </summary>
        protected override void Finish()
        {
            ProcessTempData.OnCutStepEvent.Reset();
            DeviceManager.PLCControler.Z1CutFinishIdChangedNotify -= PLCControler_Z1CutFinishIdChangedNotify;
            DeviceManager.PLCControler.Z2CutFinishIdChangedNotify -= PLCControler_Z2CutFinishIdChangedNotify;

            if (InputData.Item1)
            {
                _bladeManager.Z1BladeInfoItem.FirstSharpen = false;
                _bladeManager.Z1BladeInfoItem.IsNew = false;
                _bladeManager.Z1BladeInfoItem.IsChanged = false;
                _bladeManager.Z1BladeInfoItem.IsSubSharpenFinished = true;
                LogService.LogDebugInfo("[SubCT磨刀结束-Z1],复位刀信息,IsZ1New=false");
            }
            if(InputData.Item2)
            {
                _bladeManager.Z2BladeInfoItem.FirstSharpen = false;
                _bladeManager.Z2BladeInfoItem.IsNew = false;
                _bladeManager.Z2BladeInfoItem.IsChanged = false;
                _bladeManager.Z2BladeInfoItem.IsSubSharpenFinished = true;
                LogService.LogDebugInfo("[SubCT磨刀结束-Z2],复位刀信息,IsZ2New=false");
            }
            _bladeManager.SaveBladeInformation();

            //磨刀位置保存
            Parameter.EquipmentParameter.Write();
            CimService.BladeSharpeEnd();

            // 磨完刀将主轴转速重新设置为切割主轴转速
            _processTempData.SetSpindleRev(_sdcParam.RecipeInfoItem.SpindleRevZ1, _sdcParam.RecipeInfoItem.SpindleRevZ2);
            _deviceManager.PLCControler.SetSpindleSpeed(_processTempData.SpindleRevZ1, _processTempData.SpindleRevZ2);

            if (_sharpenCmdList.Any())
            {
                if (_sharpenCmdList[0].Z1Info.Enable)
                {
                    var Sub_CTBladeHigh_Z1 = Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(Parameter.RecipeInfoItem.Sub_CTBladeHigh_Z1));
                    LogService.LogInfoProcess($"SubCT,Z1,{_sharpenCmdList.Count(w => w.Z1Info.Enable)},{_sharpenCmdList[0].Speed:f1},{Sub_CTBladeHigh_Z1:f3}");
                }

                if (_sharpenCmdList[0].Z2Info.Enable)
                {
                    var Sub_CTBladeHigh_Z2 = Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(Parameter.RecipeInfoItem.Sub_CTBladeHigh_Z2));
                    LogService.LogInfoProcess($"SubCT,Z2,{_sharpenCmdList.Count(w => w.Z2Info.Enable)},{_sharpenCmdList[0].Speed:f1},{Sub_CTBladeHigh_Z2:f3}");
                }
            }

            _sharpenCmdList = null;
        }

        /// <summary>
        /// z1切割完成信号变更
        /// </summary>
        /// <param name="value">切割道id</param>
        private void PLCControler_Z1CutFinishIdChangedNotify(short value)
        {
            if (value <= 0 || _sharpenCmdList is null)
            {
                return;
            }

            _sharpenCmdList[value - 1].Z1Info.IsFinished = true;
        }

        /// <summary>
        /// z2切割完成信号变更
        /// </summary>
        /// <param name="value">切割道id</param>
        private void PLCControler_Z2CutFinishIdChangedNotify(short value)
        {
            if (value <= 0 || _sharpenCmdList is null)
            {
                return;
            }

            _sharpenCmdList[value - 1].Z2Info.IsFinished = true;
        }

        /// <summary>
        /// 切割中暂停
        /// </summary>
        public void PauseCut()
        {
            int count = 0;
            if (DeviceManager.PLCControler.IsOnCutPaused())
            {
                return;
            }

            LogService.LogDebugInfo("设定PLC CutPause True！");
            DeviceManager.PLCControler.SetCutPause(true);
            LogService.LogDebugInfo("开始等待PLC CutPause ！");
            while (!DeviceManager.PLCControler.IsOnCutPaused())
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

            LogService.LogDebugInfo("等待PLC CutPause 结束！");
        }

        /// <summary>
        /// 继续切割
        /// </summary>
        /// <param name="index">切割道index</param>
        public void ContinueCut(int index)
        {
            if (!DeviceManager.PLCControler.IsOnCutPaused())
            {
                return;
            }

            //启动切割前若设备此时处于暂停状态且无报警则需复位Pause信号
            if (DeviceManager.PLCControler.IsOnPaused() && !DeviceManager.PLCControler.IsAlarm())
            {
                DeviceManager.PLCControler.ContinueAuto();
            }

            DeviceManager.PLCControler.SetCutStart();
            DeviceManager.PLCControler.SetCutPause(false);

            LogService.LogDebugInfo($"磨刀动作：第{index + 1}切割中，CutContinue");
        }

        /// <summary>
        /// 是否磨刀完成
        /// </summary>
        private void CheckDone()
        {
            //检查是否执行完成
            int num = 6000;
            while (true)
            {
                CheckCancel();
                if (DeviceManager.PLCControler.IsCutDone())
                {
                    LogService.LogDebugInfo("磨刀动作：磨刀完成");
                    break;
                }

                /*PC确认切割下发数据全部执行完成即可退出流程
                (应用于最后一刀破刀,BBD破刀决策为下一道,破刀道的Finish有PC赋值,PLC无Finish记录,无法接收到上述的CutDone信号)*/
                if (_lastCmdBreak)
                {
                    _deviceManager.PLCControler.ResetCutSignal();
                    LogService.LogDebugInfo($"磨刀动作：{_processTempData.CurrentChannel}最后一刀发生破刀，切割流程结束!");

                    /*最后一道真破刀,不等待PLC的CutDone,发送CutStop后，PLC不一定结束了切割流程,导致转面发送Theta绝对移动不会响应的问题*/
                    if (!_deviceManager.PLCControler.IsCutting())
                    {
                        LogService.LogDebugInfo($"磨刀动作：{_processTempData.CurrentChannel}破刀后等待PLC切割完成结束!");
                        break;
                    }
                }

                Thread.Sleep(100);
                num--;
                if (num == 0)
                {
                    throw new Exception("等待产品完成超时");
                }
            }
        }

        /// <summary>
        /// 将生成磨刀数据与磨刀动作分离以处理磨刀板寿命异常时更换磨刀板继续磨刀
        /// </summary>
        private bool Sharpen()
        {
            while (true)
            {
                string errorMsg = string.Empty;
                if (InputData.Item1 && !DeviceManager.PLCControler.IsZ1SubCTFixed((int)Parameter.UserDefine.Item.VacuumCheckTime))
                {
                    errorMsg = "Z1";
                }

                if (InputData.Item2 && !DeviceManager.PLCControler.IsZ2SubCTFixed((int)Parameter.UserDefine.Item.VacuumCheckTime))
                {
                    errorMsg += string.IsNullOrEmpty(errorMsg) ? "Z2" : "和Z2";
                }

                //磨刀板真空吸异常报警
                if (!string.IsNullOrEmpty(errorMsg))
                {
                    errorMsg += "磨刀板真空打开异常!";
                    LogService.LogInfoProcess($"ERRSET,K{(int)EAlarmType.SubCTVacuumAlarm:d4},{errorMsg}");
                    var res = AlarmManager.ShowAlarm(EAlarmType.SubCTVacuumAlarm, out long spanTime, errorMsg);
                    if (res == HandleResult.Stop)
                    {
                        throw new ProcessCanceledException((int)EAlarmType.SubCTVacuumAlarm);
                    }
                }
                else
                {
                    LogService.LogDebugInfo("磨刀板真空检测Pass,开始磨刀流程!");
                    break;
                }
            }

            //生成磨刀数据
            _generateSharpenData.SetInput(InputData);
            _generateSharpenData.Do();
            _sharpenCmdList = _generateSharpenData.GetOutput();
            SDCManager.Instance.CutHelper.AutoSharpenCutCmdData = _sharpenCmdList;
            SDCManager.Instance.CutHelper.AutoSharpenCutCmdDataIndex = 0;
            var dressLines = _generateSharpenData.GetDressedLines();
            SDCManager.Instance.CutHelper.Z1DressLines = dressLines.Item1;
            SDCManager.Instance.CutHelper.Z2DressLines = dressLines.Item2;
            
            if (_sharpenCmdList.Count <= 0)
            {
                LogService.LogDebugInfo($"子磨刀数据数量为0！");
                return true;
            }
            LogService.LogDebugInfo("[磨刀] Sharpen(): 生成磨刀数据OK");

            int cutMethod = 0;

            if (_sharpenCmdList[0].Z1Info.Enable && _sharpenCmdList[0].Z2Info.Enable)
            {
                cutMethod = (int)CutMethod.Dual;
            }
            else if (_sharpenCmdList[0].Z1Info.Enable)
            {
                cutMethod = (int)CutMethod.Z1;
            }
            else
            {
                cutMethod = (int)CutMethod.Z2;
            }

            _cutHelper.ClearPLCCutData(-1, false, null);
            DeviceManager.PLCControler.ResetCutDone();

            //启动切割前若设备此时处于暂停状态且无报警则需复位Pause信号
            if (DeviceManager.PLCControler.IsOnPaused() && !DeviceManager.PLCControler.IsAlarm())
            {
                DeviceManager.PLCControler.ContinueAuto();
            }

            // 设置主轴转速为配方参数2页面Sub_CT中设置的磨刀主轴转速
            var _sub_CTSpindleRevZ1 = Parameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ2 ? _sdcParam.RecipeInfoItem.Sub_CTSpindleRevZ2 : _sdcParam.RecipeInfoItem.Sub_CTSpindleRevZ1;
            var _sub_CTSpindleRevZ2 = Parameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ1 ? _sdcParam.RecipeInfoItem.Sub_CTSpindleRevZ1 : _sdcParam.RecipeInfoItem.Sub_CTSpindleRevZ2;
            _processTempData.SetSpindleRev(_sub_CTSpindleRevZ1, _sub_CTSpindleRevZ2);
            _deviceManager.PLCControler.SetSpindleSpeed(_processTempData.SpindleRevZ1, _processTempData.SpindleRevZ2);
          
            CheckPause();
            CheckCancel();
            //[bugfix-B03605]:修复NCS暂停后，点击继续，流程没有继续的问题
            LogService.LogDebugInfo("[磨刀] Sharpen(): 设定PLC CutStart信号，PLCControler.SetCutStart()");
            DeviceManager.PLCControler.SetCutStart();

            SharpenStep sharpenSte = SharpenStep.Prepare;
            bool cutLineFinished = false;
            _lastCmdBreak = false;

            
            for (int i = 0; i < _sharpenCmdList.Count; i++)
            {
                sharpenSte = SharpenStep.Prepare;
                cutLineFinished = false;
                while (!cutLineFinished)
                {
                    //系统暂停
                    if (IsProcessPause || DeviceManager.PLCControler.IsOnPaused())
                    {
                        PauseCut();

                        //检查是否发生破刀
                        if (IsBladeBorken(cutMethod))
                        {
                            /*延时500ms,防止Z1破刀标志与Z2破刀标志存在时间差*/
                            Thread.Sleep(2000);
                            StringBuilder titleMsg = new StringBuilder();
                            SensorState z1BrokenTemp = _bladeManager.Z1BladeInfoItem.Broken;
                            SensorState z2BrokenTemp = _bladeManager.Z2BladeInfoItem.Broken;
                            if (_bladeManager.Z1BladeInfoItem.Broken != SensorState.Intact)
                            {
                                titleMsg.Append($"Z1{(_bladeManager.Z1BladeInfoItem.Broken == SensorState.Wear ? "磨损" : "破损")}");
                            }

                            if (_bladeManager.Z2BladeInfoItem.Broken != SensorState.Intact)
                            {
                                titleMsg.Append($"{(_bladeManager.Z1BladeInfoItem.Broken != SensorState.Intact ? "和" : string.Empty)}Z2{(_bladeManager.Z2BladeInfoItem.Broken == SensorState.Wear ? "磨损" : "破损")}");
                            }

                            titleMsg.Append("磨刀中刀片异常报警！");
                            LogService.LogInfoProcess($"ERRSET,B{(int)EAlarmType.SharpenBladeBrokenAlarm:d4},{titleMsg}");
                            HandleResult res = AlarmManager.ShowAlarm(EAlarmType.SharpenBladeBrokenAlarm, out long spanTime, titleMsg.ToString());
                            LogService.LogInfoProcess($"ERR,{spanTime},B{(int)EAlarmType.SharpenBladeBrokenAlarm:d4},{titleMsg}");
                            LogService.LogInfoProcess($"ERRCLR,B{(int)EAlarmType.SharpenBladeBrokenAlarm:d4}");


                            if (i == _sharpenCmdList.Count - 1)
                            {
                                //最后一刀破刀
                                _lastCmdBreak = true;
                            }

                            //操作：换刀、继续、停止
                            if (res == HandleResult.Continue)
                            {
                                if (_bladeManager.Z1BladeInfoItem.Broken != SensorState.Intact)
                                {
                                    _bladeManager.Z1BladeInfoItem.Broken = SensorState.Intact;
                                    _bladeManager.SaveBladeInformation();
                                    LogService.LogDebugInfo($"当前磨刀模式:{cutMethod},Z1破刀,人工判定为假破刀,强制执行切割!");
                                }

                                if (_bladeManager.Z2BladeInfoItem.Broken != SensorState.Intact)
                                {
                                    _bladeManager.Z2BladeInfoItem.Broken = SensorState.Intact;
                                    _bladeManager.SaveBladeInformation();
                                    LogService.LogDebugInfo($"当前磨刀模式:{cutMethod},Z2破刀,人工判定为假破刀,强制执行切割!");
                                }

                                LogService.LogInfoProcess($"ERRRCV,{Name},Continue");
                            }
                            else if (res == HandleResult.ChangeBlade)
                            {
                                LogService.LogInfoProcess($"ERRRCV,{Name},ChangeBlade");

                                //开启预切割
                                _preCutManager.StartPreCut();
                            }
                            else if (res == HandleResult.Stop)
                            {
                                LogService.LogInfoProcess($"ERRRCV,{Name},Stop");
                                throw new ProcessCanceledException((int)EAlarmType.SharpenBladeBrokenAlarm);
                            }

                            /*切割命令发送状态更新*/
                            InitSignal(z1BrokenTemp != SensorState.Intact, z2BrokenTemp != SensorState.Intact, _sharpenCmdList[i]);

                            //磨刀过程中破刀继续重新磨当前刀
                            sharpenSte = SharpenStep.Prepare;
                            _cutHelper.ClearPLCCutData(i, true, _sharpenCmdList[i]);
                            this.SetSystemContinue();
                            ContinueCut(i);
                            continue;
                        }

                        CheckPause();
                        CheckCancel();
                        ContinueCut(i);
                    }

                    //每次切割开始时对即将磨刀的数据进行磨刀寿命检查
                    SubCTTempParam subCTParamZ1 = _generateSharpenData.GetSharpenParameter(MainAxis.Z1);
                    SubCTTempParam subCTParamZ2 = _generateSharpenData.GetSharpenParameter(MainAxis.Z2);

                    switch (sharpenSte)
                    {
                        case SharpenStep.Prepare:
                            SDCManager.Instance.CutHelper.AutoSharpenCutCmdDataIndex = i;
                            
                            if (_sharpenCmdList[i].Z1Info.Enable)
                            {
                                if (Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTStartPos < 0)
                                {
                                    var _visionY = subCTParamZ1.Center.Y - subCTParamZ1.Length / 2.0;
                                    _sharpenCmdList[i].Z1Info.Y = (float)_visionY;
                                    LogService.LogDebugInfo($"验证磨刀指令Z1：新磨刀台");
                                }
                              
                            }

                            if (_sharpenCmdList[i].Z2Info.Enable)
                            {
                                if (Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTStartPos < 0)
                                {
                                    var _visionY = subCTParamZ2.Center.Y + subCTParamZ2.Length / 2.0;
                                    _sharpenCmdList[i].Z2Info.Y = (float)_visionY;
                                    LogService.LogDebugInfo($"验证磨刀指令Z2：新磨刀台");

                                }
                               
                            }
                            for (int m = i; m < _sharpenCmdList.Count; m++)
                            {
                                if (_sharpenCmdList[m].Z1Info.Enable && (Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTStartPos < 0))
                                {
                                    var oldValue = _sharpenCmdList[m].Z1Info.Y;
                                    _sharpenCmdList[m].Z1Info.Y = _sharpenCmdList[i].Z1Info.Y + (float)((m - i) * subCTParamZ1.Step);
                                    var newValue = _sharpenCmdList[m].Z1Info.Y;
                                    LogService.LogDebugInfo($"验证磨刀指令Z1：【原值:{oldValue:f5}】,【新值:{newValue:f5}】");

                                }
                                if (_sharpenCmdList[m].Z2Info.Enable && (Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTStartPos < 0))
                                {
                                    var oldValue = _sharpenCmdList[m].Z2Info.Y;
                                    _sharpenCmdList[m].Z2Info.Y = _sharpenCmdList[i].Z2Info.Y - (float)((m - i) * subCTParamZ2.Step);
                                    var newValue = _sharpenCmdList[m].Z2Info.Y;
                                    LogService.LogDebugInfo($"验证磨刀指令Z2：【原值:{oldValue:f5}】,【新值:{newValue:f5}】");
                                }
                            }
                            if (Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTStartPos < 0 && _sharpenCmdList[i].Z1Info.Enable)
                            {
                                Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTStartPos = 0;
                            }
                            if (Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTStartPos < 0 && _sharpenCmdList[i].Z2Info.Enable)
                            {
                                Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTStartPos = 0;
                            }
                            SDCManager.Instance.CutHelper.IsUpdateSubCTStartPos = false;
                            sharpenSte = SharpenStep.SendCmd;
                            break;
                        case SharpenStep.SendCmd:

                            if (!CheckSharpenPos(_sharpenCmdList[i].Z1Info, _sharpenCmdList[i].Z2Info, subCTParamZ1, subCTParamZ2))
                            {
                                _generateSharpenData.SetDressedLines(_z1SharpenLines, _z2SharpenLines);

                                return false;
                            }

                            //发送磨刀指令
                            if (_sharpenCmdList[i].IsFinished || _cutHelper.SendCutCmd(i, _sharpenCmdList[i], _sharpenCmdList.Count, cutMethod, false))
                            {
                                sharpenSte = SharpenStep.WaitFinished;
                            }

                            break;
                        case SharpenStep.WaitFinished:
                            //等待完成
                            if (_sharpenCmdList[i].IsFinished)
                            {
                                if (_sharpenCmdList[i].Z1Info.Enable)
                                {
                                    _z1SharpenLines++;
                                }

                                if (_sharpenCmdList[i].Z2Info.Enable)
                                {
                                    _z2SharpenLines++;
                                }

                                SDCManager.Instance.CutHelper.SetSubCTStartPos();

                                cutLineFinished = true;
                            }

                            break;
                        default:
                            break;
                    }

                    Thread.Sleep(100);
                }
            }

            this.CheckDone();

            return true;
        }



        //public void UpdateSharpenCmdPos(int cutCmdIndex, List<CutLineCmdItem> cutLineCmdList)
        //{
        //    int index = cutCmdIndex;

        //    double oldValue = 0d;
        //    double newValue = 0d;

        //    if (index >= 1)
        //    {
        //        index = cutCmdIndex - 1;
        //    }


        //    if (_sharpenCmdList[i].Z1Info.Enable)
        //    {
        //        if (Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTStartPos < 0)
        //        {
        //            var _visionY = subCTParamZ1.Center.Y - subCTParamZ1.Length / 2.0;
        //            _sharpenCmdList[i].Z1Info.Y = (float)(_visionY + SDCManager.Instance.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY1);
        //        }
        //        else if (_sharpenCmdList[i].Z1Info.KerfOffset != 0)
        //        {
        //            _sharpenCmdList[i].Z1Info.Y += (float)_sharpenCmdList[i].Z1Info.KerfOffset;
        //        }
        //    }

        //    if (_sharpenCmdList[i].Z2Info.Enable)
        //    {
        //        if (Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTStartPos < 0)
        //        {
        //            var _visionY = subCTParamZ2.Center.Y - subCTParamZ2.Length / 2.0;
        //            _sharpenCmdList[i].Z2Info.Y = (float)(_visionY + SDCManager.Instance.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY2);
        //        }
        //        else if (_sharpenCmdList[i].Z2Info.KerfOffset != 0)
        //        {
        //            _sharpenCmdList[i].Z2Info.Y += (float)_sharpenCmdList[i].Z2Info.KerfOffset;
        //        }
        //    }
        //    for (int m = i + 1; m < _sharpenCmdList.Count; m++)
        //    {
        //        _sharpenCmdList[m].Z1Info.Y = _sharpenCmdList[i].Z1Info.Y + (float)((m - i) * subCTParamZ1.Step);
        //        _sharpenCmdList[m].Z2Info.Y = _sharpenCmdList[i].Z2Info.Y - (float)((m - i) * subCTParamZ1.Step);
        //    }

        //    if (cutLineCmdList[index].Z1Info.KerfOffset != 0 || cutLineCmdList[index].Z2Info.KerfOffset != 0)
        //    {
        //        for (int i = index; i < cutLineCmdList.Count; i++)
        //        {
        //            if (cutLineCmdList[index].Z1Info.KerfOffset != 0 && cutLineCmdList[index].Z1Info.Enable)
        //            {
        //                oldValue = cutLineCmdList[i].Z1Info.Y;

        //                cutLineCmdList[i].Z1Info.Y += (float)cutLineCmdList[index].Z1Info.KerfOffset;

        //                newValue = cutLineCmdList[i].Z1Info.Y;

        //                LogService.LogDebugInfo($"验证切割指令Z1：KerfOffset【原值:{oldValue:f5}】,【新值:{newValue:f5}】,【补偿值:{cutLineCmdList[index].Z1Info.KerfOffset:f5}】,【Index:{i}】,【ID:{cutLineCmdList[i].Z1Info.Id}】");
        //            }
        //            if (cutLineCmdList[index].Z2Info.KerfOffset != 0 && cutLineCmdList[index].Z2Info.Enable)
        //            {
        //                oldValue = cutLineCmdList[i].Z2Info.Y;

        //                cutLineCmdList[i].Z2Info.Y += (float)cutLineCmdList[index].Z2Info.KerfOffset;

        //                newValue = cutLineCmdList[i].Z2Info.Y;

        //                LogService.LogDebugInfo($"验证切割指令Z2：KerfOffset【原值:{oldValue:f5}】,【新值:{newValue:f5}】,【补偿值:{cutLineCmdList[index].Z2Info.KerfOffset:f5}】,【Index:{i}】,【ID:{cutLineCmdList[i].Z2Info.Id}】");
        //            }
                
        //        }

        //        cutLineCmdList[index].Z1Info.KerfOffset = 0;
        //        cutLineCmdList[index].Z2Info.KerfOffset = 0;
        //    }
        //}

        /// <summary>
        /// 校验磨刀位置是否越过磨刀板位置
        /// </summary>
        private bool CheckSharpenPos(CutLineBladeData z1CutLineBladeData, CutLineBladeData z2CutLineBladeData, SubCTTempParam subCTParamZ1, SubCTTempParam subCTParamZ2)
        {
            string errorMsg = string.Empty;

            //当前位置越过磨刀板设定位置即判定当前磨刀板剩余不满足磨刀条件
            if (InputData.Item1 && z1CutLineBladeData.Enable)
            {
                if (SubCTCheck(z1CutLineBladeData.Y, subCTParamZ1.Center.Y, subCTParamZ1.Length))
                {
                    errorMsg += "Z1";
                }
            }

            if (InputData.Item2 && z2CutLineBladeData.Enable)
            {
                if (SubCTCheck(z2CutLineBladeData.Y, subCTParamZ2.Center.Y, subCTParamZ2.Length))
                {
                    errorMsg += string.IsNullOrEmpty(errorMsg) ? "Z2" : "和Z2";
                }
            }

            if (!string.IsNullOrEmpty(errorMsg))
            {
                EAlarmType alarmType = EAlarmType.SubCTBladerSharpenAlarm;

                if (errorMsg.Contains("Z1") && !errorMsg.Contains("Z2"))
                {
                    alarmType = EAlarmType.SubCTBladerSharpenAlarm;
                }
                else if (!errorMsg.Contains("Z1") && errorMsg.Contains("Z2"))
                {
                    alarmType = EAlarmType.Z2SubCTBladerSharpenAlarm;
                }
                else
                {
                    alarmType = EAlarmType.AllSubCTBladerSharpenAlarm;
                }

                PauseCut();

                //报警更换磨刀板
                errorMsg += "子磨刀台已用完,请更换磨刀板！";
                LogService.LogInfoProcess($"ERRSET,B{(int)alarmType:d4},{errorMsg}");
                HandleResult ret = AlarmManager.ShowAlarm(alarmType, out long spanTime, errorMsg);
                LogService.LogInfoProcess($"ERR,{spanTime},B{(int)alarmType:d4},{errorMsg}");
                LogService.LogInfoProcess($"ERRCLR,B{(int)alarmType:d4}");

                if (ret == HandleResult.Stop)
                {
                    throw new ProcessCanceledException((int)alarmType);
                }

                //更换磨刀板后重试
                if (ret == HandleResult.Continue)
                {
                    LogService.LogInfoProcess($"ERRRCV,{Name},Retry");

                    //返回false代表更换磨刀板后重新生成磨刀数据
                    return false;
                }
            }

            //返回true代表OK
            return true;
        }

        /// <summary>
        /// 磨刀板是否可用检查（当前位置越过磨刀板设定的起始位置/磨刀设定的终止位置）
        /// </summary>
        /// <param name="currentY">当前磨刀Y位置</param>
        /// <param name="cneterY">中心点Y位置</param>
        /// <param name="length">y方向范围</param>
        /// <returns>
        /// true : 不可用
        /// <br/>
        /// false: 可用
        /// </returns>
        private bool SubCTCheck(double currentY, double cneterY, double length)
        {
            return Math.Round(currentY, 4, MidpointRounding.AwayFromZero) > Math.Round(cneterY + length / 2.0, 4, MidpointRounding.AwayFromZero) || Math.Round(currentY, 4, MidpointRounding.AwayFromZero) < Math.Round(cneterY - length / 2.0, 4, MidpointRounding.AwayFromZero);
        }
        #endregion

        #region Destruct Function
        #endregion
    }

    /// <summary>
    /// 磨刀步骤
    /// </summary>
    public enum SharpenStep : int
    {
        /// <summary>
        /// 准备动作
        /// </summary>
        Prepare = 0,

        /// <summary>
        /// 发送切割数据
        /// </summary>
        SendCmd,

        /// <summary>
        /// 等待切割完成
        /// </summary>
        WaitFinished,
    }
}
