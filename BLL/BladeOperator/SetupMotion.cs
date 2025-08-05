using Maxwell.SemiFramework.Data.DirectView;
using MaxWellData;
using MaxwellFramework.Core.Attributes;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter.System.BladeAbout;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using MXSDC2023.UIComponent.Recipe.View;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Security.Policy;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Xml.Linq;
using MessageBox = MaxwellControl.Controls.MessageBox;
namespace MXSDC2023.BLL.BladeOperator
{

    /// <summary>
    /// 测高业务逻辑
    /// </summary>
    [Singleton]
    public class SetupMotion
    {
        #region fields

        /// <summary>
        /// 设备对象
        /// </summary>
        private DeviceManager _deviceManager = null;
        private IProjectManager _projectManager;
        private BladeManager _bladeManager = null;
        private SDCParameter _sdcParameter = null;
        private ProcessTempData _processTempData = null;
        private AutoResetEvent _autoResetFinish = new AutoResetEvent(false);
    
        private ParameterManager _paramManager = null;
        private SetupSafeCheckHelper _setupSafeCheck = null;
        private SubCTSetupHelper _subCTSetup = null;

        /// <summary>
        /// 报警管理
        /// </summary>
        private AlarmManager _alarmManager = null;
        #endregion

        #region propertys

        /// <summary>
        /// 测高流程执行中
        /// </summary>
        public ManualResetEvent OnRunningEvent { get; set; } = new ManualResetEvent(false);


        #endregion

        #region initialize function
        /// <summary>
        /// 构造函数
        /// </summary>
        public SetupMotion()
        {
            _deviceManager = DeviceManager.Instance;
            _projectManager = IoC.Get<IProjectManager>();
            _bladeManager = BladeManager.Instance;
            _paramManager = ParameterManager.Instance;
            _sdcParameter = ParameterManager.Instance.Parameter;
            _processTempData = IoC.Get<ProcessTempData>();
            _setupSafeCheck = IoC.Get<SetupSafeCheckHelper>();
            _subCTSetup = IoC.Get<SubCTSetupHelper>();
            _alarmManager = AlarmManager.Instance;
        }
        #endregion

        #region public function

        /// <summary>
        /// 测高流程进行中
        /// </summary>
        public bool CheckRunning()
        {
            return OnRunningEvent.WaitOne(10);
        }

        /// <summary>
        /// 终止等待测高完成
        /// </summary>
        public void StopWaitSetupFinish()
        {
            this._autoResetFinish.Set();
        }

        /// <summary>
        /// 执行接触式测高
        /// </summary>
        /// <param name="executeZ1">是否执行Z1接触式测高</param>
        /// <param name="executeZ2">是否执行Z2接触式测高</param>
        /// <param name="ctOrSubCT">CT:true 或者SUB CT:false测高</param>
        public void TouchSetupExecute(bool executeZ1, bool executeZ2, bool ctOrSubCT)
        {
            if (!executeZ1 && !executeZ2)
            {
                return;
            }

            if (!IsExistTableChange(executeZ1, executeZ2))
            {
                return;
            }

            if (!this.Check($"执行{(executeZ1 ? "Z1" : string.Empty) + (executeZ2 ? "Z2" : string.Empty)}CT测高", executeZ1, executeZ2))
            {
                return;
            }

            string z1Res = "NG",z2Res = "NG";
            try
            {
                SDCManager.Instance.SetUserRight(ProcessState.Running);

                //测高前检测安全位置
                if (!this._setupSafeCheck.IsTable12Inch())
                {
                    return;
                }
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                if (executeZ1)
                {
                    _sdcParameter.BladeSetupParameter.Z1SetupInformation.CTSetupVoltage = _deviceManager.PLCControler.GetCTSetupVoltage();

                    _deviceManager.PLCControler.CTSetupRun(true);

                    //加长延时
                    Thread.Sleep(2000);

                    _deviceManager.PLCControler.WaitCTSetupFinished(true,  _autoResetFinish);
                    if (!ctOrSubCT)
                    {
                        _subCTSetup.GenerateSubCTSetupPos(true);
                        _deviceManager.PLCControler.SubCTSetupRun(true);

                        //加长延时
                        Thread.Sleep(2000);

                        _deviceManager.PLCControler.WaitSubCTSetupFinished(true,  _autoResetFinish);
                    }
                }

                if (executeZ2)
                {
                    _sdcParameter.BladeSetupParameter.Z2SetupInformation.CTSetupVoltage = _deviceManager.PLCControler.GetCTSetupVoltage();

                    _deviceManager.PLCControler.CTSetupRun(false);

                    //加长延时
                    Thread.Sleep(2000);

                    _deviceManager.PLCControler.WaitCTSetupFinished(false,  _autoResetFinish);
                    if (!ctOrSubCT)
                    {
                        _subCTSetup.GenerateSubCTSetupPos(false);
                        _deviceManager.PLCControler.SubCTSetupRun(false);

                        //加长延时
                        Thread.Sleep(2000);

                        _deviceManager.PLCControler.WaitSubCTSetupFinished(false,  _autoResetFinish);
                    }
                }

                Thread.Sleep(300);
               
                if (executeZ1)
                {
                    bool handleRsult = UpdateCTSetupResult(true, _bladeManager.Z1BladeInfoItem, _sdcParameter.BladeSetupParameter.Z1SetupInformation, false, ctOrSubCT, out _);
                    z1Res = handleRsult ? "OK" : "NG";
                }

                if (executeZ2)
                {
                    bool handleRsult = UpdateCTSetupResult(false, _bladeManager.Z2BladeInfoItem, _sdcParameter.BladeSetupParameter.Z2SetupInformation, false, ctOrSubCT, out _);
                    z2Res = handleRsult ? "OK" : "NG";
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                throw ex;
            }
            finally
            {
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
                if (executeZ1)
                {
                    WriteCTLog(true, _bladeManager.Z1BladeInfoItem, _sdcParameter.BladeSetupParameter.Z1SetupInformation, z1Res);
                }

                if (executeZ2)
                {
                    WriteCTLog(false, _bladeManager.Z2BladeInfoItem, _sdcParameter.BladeSetupParameter.Z2SetupInformation, z2Res);
                }

                SDCManager.Instance.SetUserRight(ProcessState.Stop);
            }
        }

        /// <summary>
        /// 执行NCS测高
        /// </summary>
        /// <param name="executeZ1">是否执行Z1接触式测高</param>
        /// <param name="executeZ2">是否执行Z2接触式测高</param>
        public void NCSSetupExecute(bool executeZ1, bool executeZ2)
        {
            if (!executeZ1 && !executeZ2) return;
            if (!_sdcParameter.FunctionSelectParameter.Item.NCSIsWork)
            {
                LogService.LogShowString("NCS状态未开启");
                return;
            }
            if (executeZ1 && _sdcParameter.BladeSetupParameter.Z1SetupInformation.CTToNCSZDistance == 0)
            {
                LogService.LogShowString("Z1:Ncs-台盘间距未示教");
                return;
            }
            if (executeZ2 && _sdcParameter.BladeSetupParameter.Z2SetupInformation.CTToNCSZDistance == 0)
            {
                LogService.LogShowString("Z2:Ncs-台盘间距未示教");
                return;
            }
            if (!IsExistTableChange(executeZ1, executeZ2)) return;
            if (!this.Check($"执行{(executeZ1 ? "Z1" : "") + (executeZ2 ? "Z2" : "")}NCS测高", executeZ1, executeZ2)) return;

            //测高启动前更新非接触电压
            if (executeZ1)
            {
                _sdcParameter.BladeSetupParameter.Z1SetupInformation.NCSSetupVoltage = _deviceManager.PLCControler.GetNCSSetupVoltage(true);
            }

            if (executeZ2)
            {
                _sdcParameter.BladeSetupParameter.Z2SetupInformation.NCSSetupVoltage = _deviceManager.PLCControler.GetNCSSetupVoltage(false);
            }

            try
            {
                SDCManager.Instance.SetUserRight(ProcessState.Running);

                bool manualNCSFlag = false;

                if (SDCManager.Instance.ProcessEnter.State != ProcessState.Stop)
                {
                    manualNCSFlag = false;
                }
                else
                {
                    manualNCSFlag = true;
                }

                NCSSetupCmd(executeZ1, executeZ2, _autoResetFinish, manualNCSFlag);
                Thread.Sleep(500);

                bool isZ1Terminated = false;
                bool isZ2Terminated = false;
                bool isZ1NCSNormal = true;
                bool isZ2NCSNormal = true;

                if (executeZ1)
                {
                    try
                    {
                        isZ1NCSNormal = UpdateNCSResult(true, _bladeManager.Z1BladeInfoItem, _sdcParameter.BladeSetupParameter.Z1SetupInformation, false, false, out _, out _);
                    }
                    catch (ProcessCanceledException)
                    {
                        isZ1Terminated = true;
                    }
                }

                if (executeZ2)
                {
                    try
                    {
                        isZ2NCSNormal = UpdateNCSResult(false, _bladeManager.Z2BladeInfoItem, _sdcParameter.BladeSetupParameter.Z2SetupInformation, false, false, out _, out _);
                    }
                    catch (ProcessCanceledException)
                    {
                        isZ2Terminated = true;
                    }
                }

                if (isZ1Terminated || isZ2Terminated)
                {
                    throw new ProcessCanceledException();
                }
                if (isZ1NCSNormal && isZ2NCSNormal)
                {
                    SDCManager.Instance.ProcessEnter.ClearAllPLCCutData();

                    if (executeZ1 && !executeZ2)
                    {
                        LogService.LogShowString($"Z1 NCS测高完成!");
                    }

                    if (!executeZ1 && executeZ2)
                    {
                        LogService.LogShowString($"Z2 NCS测高完成!");
                    }

                    if (executeZ1 && executeZ2)
                    {
                        LogService.LogShowString($"Z1&&Z2 NCS测高完成!");
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                throw ex;
            }
            finally
            {
                _deviceManager.TurnOnLight(_deviceManager.GroupService.LowCameraLights.ToArray());
                _deviceManager.TurnOnLight(_deviceManager.GroupService.HighCameraLights.ToArray());

                SDCManager.Instance.SetUserRight(ProcessState.Stop);
            }
        }

        /// <summary>
        ///  触发PLC执行NCS测高
        /// </summary>
        /// <param name="executeZ1">z1是否执行</param>
        /// <param name="executeZ2">z2是否执行</param>
        /// <param name="autoResetFinish">是否触发停止信号</param>
        public void NCSSetupCmd(bool executeZ1, bool executeZ2, AutoResetEvent autoResetFinish, bool isManaulNCS = false)
        {
            try
            {
                SDCManager.Instance.SetUserRight(ProcessState.Running);

                string oldValueStr = string.Empty;
                if (executeZ1)
                {
                    oldValueStr += $"Z1上次测高平均值{_sdcParameter.BladeSetupParameter.Z1SetupInformation.BladeNCSSetupValue}";
                }
                if (executeZ2)
                {
                    oldValueStr += $"Z2上次测高平均值{_sdcParameter.BladeSetupParameter.Z2SetupInformation.BladeNCSSetupValue}";
                }
                LogService.LogDebugInfo(oldValueStr);
                //关闭光源
                _deviceManager.TurnOffLight(_deviceManager.GroupService.LowCameraLights.ToArray());
                _deviceManager.TurnOffLight(_deviceManager.GroupService.HighCameraLights.ToArray());
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                NCSSetupTask(executeZ1, executeZ2, autoResetFinish, isManaulNCS);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));

                SDCManager.Instance.SetUserRight(ProcessState.Stop);
            }
        }

        /// <summary>
        ///  触发PLC执行NCS测高
        /// </summary>
        /// <param name="executeZ1">z1是否执行</param>
        /// <param name="executeZ2">z2是否执行</param>
        /// <param name="autoResetFinish">是否触发停止信号</param>
        public void NCSSetupTask(bool executeZ1, bool executeZ2, AutoResetEvent autoResetFinish, bool isManualNCS)
        {
            //Z1 Z2测高是否正常执行
            bool isZ1NormalFinished = true, isZ2NormalFinished = true;
            string z1ErrorMessage = string.Empty, z2ErrorMessage = string.Empty;

            _deviceManager.PLCControler.SetManualNCSFlag(isManualNCS);

            Task task1 = null;
            OnRunningEvent.Set();
            if (executeZ1)
            {
                if (executeZ2)
                {
                    task1 = TaskHelper.TaskRunWithoutToken("NCSSetup", () =>
                    {
                        _deviceManager.PLCControler.NCSSetupRun(true);

                        //加长延时
                        Thread.Sleep(2000);

                        //等待单独设置异常处理 以处理Z1 Z2同时进行时无法进行判断的异常
                        try
                        {
                            _deviceManager.PLCControler.WaitNCSSetupFinished(true, autoResetFinish);

                            isZ1NormalFinished = true;
                        }
                        catch (ProcessCanceledException e)
                        {
                            throw e;
                        }
                        catch (Exception ex)
                        {
                            isZ1NormalFinished = false;
                            z1ErrorMessage = ex.Message;
                        }
                    });
                }
                else
                {
                    _deviceManager.PLCControler.NCSSetupRun(true);

                    //加长延时
                    Thread.Sleep(2000);

                    //等待单独设置异常处理 以处理Z1 Z2同时进行时无法进行判断的异常
                    try
                    {
                        _deviceManager.PLCControler.WaitNCSSetupFinished(true, autoResetFinish);

                        isZ1NormalFinished = true;
                    }
                    catch (ProcessCanceledException e)
                    {
                        throw e;
                    }
                    catch (Exception ex)
                    {
                        isZ1NormalFinished = false;
                        z1ErrorMessage = ex.Message;
                    }
                }
            }
            if (executeZ2)
            {
                _deviceManager.PLCControler.NCSSetupRun(false);

                //加长延时
                Thread.Sleep(2000);

                //等待单独设置异常处理 以处理Z1 Z2同时进行时无法进行判断的异常
                try
                {
                    _deviceManager.PLCControler.WaitNCSSetupFinished(false, autoResetFinish);

                    isZ2NormalFinished = true;
                }
                catch (ProcessCanceledException e)
                {
                    throw e;
                }
                catch (Exception ex)
                {
                    isZ2NormalFinished = false;
                    z2ErrorMessage = ex.Message;
                }
            }

            if (task1 != null) task1.Wait();
            OnRunningEvent.Reset();
            IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
            //对Z1 Z2结果进行判断
            if (!isZ1NormalFinished && isZ2NormalFinished)
            {
                throw new NCSException(NCSErrorType.OnlyZ1, z1ErrorMessage);
            }
            else if (isZ1NormalFinished && !isZ2NormalFinished)
            {
                throw new NCSException(NCSErrorType.OnlyZ2, z2ErrorMessage);
            }
            else if (!isZ1NormalFinished && !isZ2NormalFinished)
            {
                string errorMsg = $"NCS-Z1:{z1ErrorMessage},NCS-Z2:{z2ErrorMessage}";
                throw new NCSException(NCSErrorType.Z1AndZ2, errorMsg);
            }
        }

        /// <summary>
        /// NCS传感器位置校准
        /// </summary>
        /// <param name="executeZ1">z1是否执行</param>
        /// <param name="executeZ2">z2是否执行</param>
        public void NCSSensorCalib(bool executeZ1, bool executeZ2)
        {
            if (!executeZ1 && !executeZ2) return;
            if (!_sdcParameter.FunctionSelectParameter.Item.NCSIsWork)
            {
                LogService.LogShowString("NCS状态未开启");
                return;
            }
            if (!IsExistTableChange(executeZ1, executeZ2)) return;
            if (!this.Check($"执行{(executeZ1 ? "Z1" : "") + (executeZ2 ? "Z2" : "")}NCS测高", executeZ1, executeZ2)) return;
            string z1Res = "NG", z2Res = "NG";
            try
            {
                SDCManager.Instance.SetUserRight(ProcessState.Running);

                //测高前检测安全位置
                if (!this._setupSafeCheck.IsTable12Inch())
                {
                    return;
                }
                string oldValueStr = string.Empty;
                if (executeZ1)
                {
                    oldValueStr += $"Z1上次测高平均值{_sdcParameter.BladeSetupParameter.Z1SetupInformation.BladeNCSSetupValue}";
                }
                if (executeZ2)
                {
                    oldValueStr += $"Z2上次测高平均值{_sdcParameter.BladeSetupParameter.Z2SetupInformation.BladeNCSSetupValue}";
                }
                LogService.LogDebugInfo(oldValueStr);
                //关闭光源
                _deviceManager.TurnOffLight(_deviceManager.GroupService.LowCameraLights.ToArray());
                _deviceManager.TurnOffLight(_deviceManager.GroupService.HighCameraLights.ToArray());
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                if (executeZ1)
                {
                    _deviceManager.PLCControler.CTSetupRun(true);

                    //加长延时
                    Thread.Sleep(2000);

                    _deviceManager.PLCControler.WaitCTSetupFinished(true, _autoResetFinish);
                }
                if (executeZ2)
                {
                    _deviceManager.PLCControler.CTSetupRun(false);

                    //加长延时
                    Thread.Sleep(2000);

                    _deviceManager.PLCControler.WaitCTSetupFinished(false,  _autoResetFinish);
                }


                if (executeZ1)
                {
                    _sdcParameter.BladeSetupParameter.Z1SetupInformation.NCSSetupVoltage = _deviceManager.PLCControler.GetNCSSetupVoltage(true);
                }

                if (executeZ2)
                {
                    _sdcParameter.BladeSetupParameter.Z2SetupInformation.NCSSetupVoltage = _deviceManager.PLCControler.GetNCSSetupVoltage(false);
                }

                //如果Z1 Z2都要NCS测高，它们同时进行
                NCSSetupTask(executeZ1, executeZ2, _autoResetFinish, true);
                
                //if (executeZ1)
                //{
                //    _deviceManager.PLCControler.NCSSetupRun(true);
                //    Thread.Sleep(500);
                //    _deviceManager.PLCControler.WaitNCSSetupFinished(true,  _autoResetFinish);
                //}
                //if (executeZ2)
                //{
                //    _deviceManager.PLCControler.NCSSetupRun(false);
                //    Thread.Sleep(500);
                //    _deviceManager.PLCControler.WaitNCSSetupFinished(false,  _autoResetFinish);
                //}

                Thread.Sleep(500);
                var isZ1Z2 = "";
                var result1 = false;
                var result2 = false;
                if (executeZ1)
                {
                    UpdateNCSSensorCalibResult(true, _bladeManager.Z1BladeInfoItem, _sdcParameter.BladeSetupParameter.Z1SetupInformation, out result1);
                    z1Res = result1 ? "OK" : "NG";
                    isZ1Z2 += "Z1";
                }
                if (executeZ2)
                {
                    UpdateNCSSensorCalibResult(false, _bladeManager.Z2BladeInfoItem, _sdcParameter.BladeSetupParameter.Z2SetupInformation, out result2);
                    z2Res = result2 ? "OK" : "NG";
                    isZ1Z2 += "Z2";
                }

                var tip = "";
                if (isZ1Z2.Contains("Z1"))
                {
                    if (result1)
                    {
                        tip += "Z1传感器位置校准完成!";
                    }
                    else
                    {
                        tip += "Z1传感器位置校准失败!";
                    }
                }
                if (isZ1Z2.Contains("Z2"))
                {
                    if (result2)
                    {
                        tip += "Z2传感器位置校准完成!";
                    }
                    else
                    {
                        tip += "Z2传感器位置校准失败!";
                    }
                }

                LogService.LogShowString(tip);

            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                throw ex;
            }
            finally
            {
                SDCManager.Instance.SetUserRight(ProcessState.Stop);

                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
                if (executeZ1)
                {
                    WriteCTLog(true, _bladeManager.Z1BladeInfoItem, _sdcParameter.BladeSetupParameter.Z1SetupInformation, z1Res);
                }
                if (executeZ2)
                {
                    WriteCTLog(false, _bladeManager.Z2BladeInfoItem, _sdcParameter.BladeSetupParameter.Z2SetupInformation, z2Res);
                }
                _deviceManager.TurnOnLight(_deviceManager.GroupService.LowCameraLights.ToArray());
                _deviceManager.TurnOnLight(_deviceManager.GroupService.HighCameraLights.ToArray());
            }
        }

        #endregion

        #region private function
        
        private void WriteCTLog(bool isZ1, BladeInfoItem bladeInfo, CutAxisSetupInfomation cutAxisSetup, string res)
        {
            double rev = isZ1 ? _sdcParameter.BladeSetupParameter.SetupParameter.Z1Rev : _sdcParameter.BladeSetupParameter.SetupParameter.Z2Rev;
            LogService.LogInfoProcess($"{(isZ1 ? "ST1,Z1" : "ST2,Z2")}CT,{bladeInfo.ID},{bladeInfo.BladeOutNow:f5}," +
                $"{bladeInfo.CumulativeCutLength:F5},{bladeInfo.CumulativeCutLines}," +
                $"{cutAxisSetup.CTSetupPos:F5},{cutAxisSetup.CTToNCSZDistance:F5},{cutAxisSetup.CTSetupPos + bladeInfo.BladeDiameter / 2.0:F5},{rev:f0},{res}");
        }

        /// <summary>
        /// 更新NCS传感器位置校准结果
        /// </summary>
        /// <param name="isZ1">true: Z1 ; false: Z2</param>
        /// <param name="bladeInfo">刀片信息参数</param>
        /// <param name="cutAxisSetup">刀片测高参数</param>
        public void UpdateNCSSensorCalibResult(bool isZ1, BladeInfoItem bladeInfo, CutAxisSetupInfomation cutAxisSetup, out bool result)
        {
            try
            {
                result = false;

                bool isUpdateCTSetUpResultNormal = UpdateCTSetupResult(isZ1, bladeInfo, cutAxisSetup, true, true, out double zSetUpPos);
                bool isUpdateNCSResultNormal = UpdateNCSResult(isZ1, bladeInfo, cutAxisSetup, true, false, out double zNCSAverage, out Tuple<double, double, double> bladeNCSSetupResults);

                //仅测高结果均判定OK才判定当前切割位置OK
                if (isUpdateCTSetUpResultNormal && isUpdateNCSResultNormal)
                {
                    #region 接触式测高更新结果

                    //按照接触式测高结果更新刀刃露出量
                    double offsetZ = zSetUpPos - cutAxisSetup.High;
                    double tempWearAmount = bladeInfo.WearAmountTotal + offsetZ;

                    //新刀首次测高不进行磨耗更新 新刀后续执行磨耗更新
                    if (!(bladeInfo.IsChanged && bladeInfo.NeedNCS))
                    {
                        if(!cutAxisSetup.IsNeedSensorSetup)
                        {
                            bladeInfo.BladeOutNow -= offsetZ;
                            bladeInfo.WearAmountTotal = tempWearAmount;
                            bladeInfo.WearAmountLastSetup = offsetZ;
                        }
                    }
                
                    //更新测高位置
                    cutAxisSetup.CTSetupPos = zSetUpPos;
                    cutAxisSetup.High = zSetUpPos;

                    cutAxisSetup.NeedCTSetup = false;
                    UpdateEscapeRate(isZ1, cutAxisSetup);

                    #endregion

                    #region 非接触式测高更新结果

                    cutAxisSetup.BladeNCSSetupValue = zNCSAverage;

                    cutAxisSetup.BladeNCSSetupResult1 = bladeNCSSetupResults.Item1;
                    cutAxisSetup.BladeNCSSetupResult2 = bladeNCSSetupResults.Item2;
                    cutAxisSetup.BladeNCSSetupResult3 = bladeNCSSetupResults.Item3;

                    //NCS测高完成后更新刀片高度更新标识
                    if (isZ1)
                    {
                        _processTempData.IsNeedUpdateZ1CutHight = true;
                    }
                    else
                    {
                        _processTempData.IsNeedUpdateZ2CutHight = true;
                    }

                    #endregion

                    cutAxisSetup.CTToNCSZDistance = cutAxisSetup.BladeNCSSetupValue - cutAxisSetup.CTSetupPos;

                    if (bladeInfo.NeedNCS)
                    {
                        cutAxisSetup.FirstCTSetupPosTemp = cutAxisSetup.CTSetupPos;
                        cutAxisSetup.FirstNCSPosTemp = cutAxisSetup.BladeNCSSetupValue;
                    }

                    bladeInfo.CumulativeCutLengthSetup = 0;
                    bladeInfo.CumulativeCutLinesSetup = 0;
                    bladeInfo.NeedNCS = false;
                    // bladeInfo.IsChanged = bladeInfo.NeedBaseLine;
                    cutAxisSetup.IsNeedSensorSetup = false;

                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                throw ex;
            }
            finally
            {
                _sdcParameter.BladeSetupParameter.WriteAndCimReport();
                _bladeManager.SaveBladeInformation();
            }
        }

        /// <summary>
        /// 获取实际的测高次数
        /// </summary>
        /// <param name="uiPara">UI设置的测高次数</param>
        /// <param name="maxTimes">实际支持最大测高次数</param>
        /// <returns>实际测高次数</returns>
        private int GetRealSetupTimes(int uiPara, int maxTimes)
        {
          return Math.Min(uiPara, maxTimes);
        }

        /// <summary>
        /// 更新NCS测高结果
        /// </summary>
        /// <param name="isZ1">true: Z1 ; false: Z2</param>
        /// <param name="bladeInfo">刀片信息参数</param>
        /// <param name="cutAxisSetup">刀片测高参数</param>
        /// <param name="onSensorCalib">是否执行传感器校准中</param>
        /// <param name="autoOrManual">true:自动；false:手动测高</param>
        /// <param name="zAverage"> NCS测高高度值</param>
        /// <param name="bladeNCSSetupResults">NCS3次测高高度值</param>
        /// <returns>
        /// true : 通过
        /// <br/>
        /// false: 不通过
        /// </returns>
        public bool UpdateNCSResult(bool isZ1, BladeInfoItem bladeInfo, CutAxisSetupInfomation cutAxisSetup, bool onSensorCalib,bool autoOrManual,
            out double zAverage,out Tuple<double,double,double> bladeNCSSetupResults)
        {
            try
            {
                string zType = isZ1 ? "Z1" : "Z2";
                var res = _deviceManager.PLCControler.GetNCSValue(isZ1);
                List<double> zResultList = res.Item1;
                List<double> vResultList = res.Item2;
                bool isSkipDecition = false; //当前是否为跳过决策导致的测高正常
                zAverage = 0;
                bladeNCSSetupResults = new Tuple<double, double, double>(0, 0, 0);

                /*获取实际测高结果数量与测高次数*/
                var setupTimes = GetRealSetupTimes(_sdcParameter.BladeSetupParameter.SetupParameter.SetupTimesNCS, 3);
                List<double> tempCTPosList = zResultList.Take(setupTimes).ToList();

                double tempBladeNCSSetupResult1 = setupTimes > 0 ? tempCTPosList[0] : 0;
                double tempBladeNCSSetupResult2 = setupTimes > 1 ? tempCTPosList[1] : 0;
                double tempBladeNCSSetupResult3 = setupTimes > 2 ? tempCTPosList[2] : 0;

                zAverage = tempCTPosList.Sum() / setupTimes;
                LogService.LogDebugInfo($"【测高】 NCS测高{zType}高度值{zAverage:f5}");
                double difference = tempCTPosList.Max() - tempCTPosList.Min();
                if (_sdcParameter.BladeSetupParameter.SetupParameter.ReappearanceAmountNCS != 0 && difference > _sdcParameter.BladeSetupParameter.SetupParameter.ReappearanceAmountNCS)
                {
                    string msg = $"{zType}测高重复度:{difference:f5}超出阈值，请确认！";
                    // Fix B03744 判断当前在异常处理中就不在进行异常处理 只谈提示
                    if (!_alarmManager.WaitForAlarmHandle.Wait(TimeSpan.FromMilliseconds(10)))
                    {
                        LogService.LogShowString(msg, true);
                    }
                    else
                    {
                        if (!autoOrManual)
                        {
                            LogService.LogShowString(msg);
                            string code = $"B{(int)EAlarmType.ManualNoTorchSetUpAlarm:d4}";
                            LogService.LogInfoProcess($"ERRSET,{code},{msg}");
                            HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.ManualNoTorchSetUpAlarm, out long spanTime, msg);
                            LogService.LogInfoProcess($"ERR,{spanTime},{code},{msg}");
                            LogService.LogInfoProcess($"ERRCLR,{code}");

                            return false;
                        }
                        else
                        {                           
                            LogService.LogShowString(msg);
                            return ShowSetupAlarm(EAlarmType.NoTorchSetUpAlarm, msg, out isSkipDecition);
                        }
                    }
                    
                }

                LogService.LogDebugInfo($"【测高】{zType}NCS位置第一次 {tempBladeNCSSetupResult1:f5},{zType}NCS位置第二次 {tempBladeNCSSetupResult2:f5} {zType}NCS位置第三次 {tempBladeNCSSetupResult3:f5}");
                LogService.LogInfoProcess($"STD{(isZ1 ? "1,Z1" : "2,Z2")}NCS,{tempBladeNCSSetupResult1:f5},{tempBladeNCSSetupResult2:f5},{tempBladeNCSSetupResult3:f5}");
                if (!SetupVoltageError(isZ1, vResultList, !autoOrManual, out double voltageMaxDifference))
                {
                    string msg = $"{(isZ1 ? "Z1" : "Z2")} NCS测高电压波动{voltageMaxDifference * 1000:f4}mv,大于稳态电压阈值:{_sdcParameter.BladeSetupParameter.SetupParameter.NonContactVoltLimit}mv";

                    //$"{zType}电压波动:{voltageMaxDifference * 1000:f5}大于阈值!";

                    // Fix B03744 判断当前在异常处理中就不在进行异常处理 只谈提示
                    if (!_alarmManager.WaitForAlarmHandle.Wait(TimeSpan.FromMilliseconds(10)))
                    {
                        LogService.LogShowString(msg,true);
                    }
                    else
                    {
                        if (!autoOrManual)
                        {
                            //手动模式下将电压异常标识置位
                            if (isZ1)
                            {
                                _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsZ1SetUpVoltageError = true;
                            }
                            else
                            {
                                _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsZ2SetUpVoltageError = true;
                            }

                            LogService.LogShowString(msg);
                            string code = $"B{(int)EAlarmType.ManualNoTorchSetUpAlarm:d4}";
                            LogService.LogInfoProcess($"ERRSET,{code},{msg}");
                            HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.ManualNoTorchSetUpAlarm, out long spanTime, msg);
                            LogService.LogInfoProcess($"ERR,{spanTime},{code},{msg}");
                            LogService.LogInfoProcess($"ERRCLR,{code}");

                            return false;
                        }
                        else
                        {                            
                            LogService.LogShowString(msg);
                            return ShowSetupAlarm(EAlarmType.NoTorchSetUpAlarm, msg, out isSkipDecition);
                        }
                    }
                }
                else
                {
                    //手动模式下将电压异常标识置位
                    if (isZ1)
                    {
                        _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsZ1SetUpVoltageError = false;
                    }
                    else
                    {
                        _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsZ2SetUpVoltageError = false;
                    }
                }
                   
                if (!bladeInfo.NeedNCS)
                {
                    bool skipCheckWear = cutAxisSetup.IsNeedSensorSetup && onSensorCalib;

                    //传感器位置校准时亦需判定NCS磨耗
                    if (!skipCheckWear)
                    {
                        double offsetZ = zAverage - (cutAxisSetup.CTSetupPos + cutAxisSetup.CTToNCSZDistance);
                        LogService.LogShowString($"【测高】{zType}NCS磨耗量 {offsetZ:f5}mm ");
                        if (!CheckAndUpdateBladeWear(isZ1, offsetZ, bladeInfo, autoOrManual, onSensorCalib, true, out isSkipDecition))
                        {
                            return false;
                        }
                    }

                    //if (!onSensorCalib)
                    //{
                    //    return false;
                    //}

                    //if (!cutAxisSetup.IsNeedSensorSetup)
                    //{
                    //    double offsetZ = zAverage - (cutAxisSetup.CTSetupPos + cutAxisSetup.CTToNCSZDistance);
                    //    LogService.LogShowString($"【测高】{zType}NCS磨耗量 {offsetZ:f5}mm ");
                    //    if (!CheckAndUpdateBladeWear(isZ1, offsetZ, bladeInfo, autoOrManual, onSensorCalib, true, out isSkipDecition))
                    //    {
                    //        return false;
                    //    }
                    //}
                }
                else
                {
                    if (!autoOrManual)
                    {
                        double errorPermission = 0;
                        if (isZ1)
                        {
                            errorPermission = _sdcParameter.BladeSetupParameter.SetupParameter.Z1ErrorPermission;
                        }
                        else
                        {
                            errorPermission = _sdcParameter.BladeSetupParameter.SetupParameter.Z2ErrorPermission;
                        }

                        if (errorPermission > 0 && !double.IsNaN(cutAxisSetup.FirstNCSPosApply))
                        {
                            /*todo:cutAxisSetup.FirstNCSPosApply暂未赋值,确认赋值的逻辑*/
                            if (Math.Abs(zAverage - cutAxisSetup.FirstNCSPosApply) > errorPermission)
                            {
                                if (isZ1)
                                {
                                    _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsZ1SetUpBladeDiameterError = true;
                                }
                                else
                                {
                                    _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsZ2SetUpBladeDiameterError = true;
                                }

                                string errorInfo = isZ1 ? "Z1直径允许误差值超出上限" : "Z2直径允许误差值超出上限";
                                EAlarmType alarmType = isZ1 ? EAlarmType.Z1BladeDiameterOverPermission : EAlarmType.Z2BladeDiameterOverPermission;

                                string code = $"B{(int)alarmType:d4}";
                                LogService.LogInfoProcess($"ERRSET,{code},{errorInfo}");
                                HandleResult ret = _alarmManager.ShowAlarm(alarmType, out long spanTime, errorInfo);
                                LogService.LogInfoProcess($"ERR,{spanTime},{code},{errorInfo}");
                                LogService.LogInfoProcess($"ERRCLR,{code}");

                                LogService.LogShowString($"{errorInfo}，请谨慎确认!", true);

                                return false;
                            }
                            //else
                            //{
                            //    if (isZ1)
                            //    {
                            //        _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsZ1SetUpBladeDiameterError = false;
                            //    }
                            //    else
                            //    {
                            //        _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsZ2SetUpBladeDiameterError = false;
                            //    }
                            //}
                        }

                        string zInfo = isZ1 ? "Z1" : "Z2";

                        LogService.LogDebugInfo($"【测高】{zType}NCS测高基准值{cutAxisSetup.FirstNCSPosApply:f5}，{zInfo}直径允许误差{errorPermission:f5}");
                    }
                }

                bladeNCSSetupResults = new Tuple<double, double, double>(tempBladeNCSSetupResult1, tempBladeNCSSetupResult2, tempBladeNCSSetupResult3);

                if (!onSensorCalib && !isSkipDecition)
                {
                    cutAxisSetup.BladeNCSSetupValue = zAverage;

                    cutAxisSetup.BladeNCSSetupResult1 = tempBladeNCSSetupResult1;
                    cutAxisSetup.BladeNCSSetupResult2 = tempBladeNCSSetupResult2;
                    cutAxisSetup.BladeNCSSetupResult3 = tempBladeNCSSetupResult3;

                    cutAxisSetup.CTSetupPos = zAverage - cutAxisSetup.CTToNCSZDistance;
                    cutAxisSetup.High = cutAxisSetup.CTSetupPos;

                    bladeInfo.CumulativeCutLengthSetup = 0;
                    bladeInfo.CumulativeCutLinesSetup = 0;
                    bladeInfo.NeedNCS = false;
                    // bladeInfo.IsChanged = bladeInfo.NeedBaseLine;

                    //NCS测高完成后更新刀片高度更新标识
                    if (isZ1)
                    {
                        _processTempData.IsNeedUpdateZ1CutHight = true;
                    }
                    else
                    {
                        _processTempData.IsNeedUpdateZ2CutHight = true;
                    }
                }

                if (isZ1)
                {
                    _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsZ1SetUpBladeDiameterError = false;
                }
                else
                {
                    _sdcParameter.ProcessOperationStatus.RuntimeSettingItem.IsZ2SetUpBladeDiameterError = false;
                }

                var tip = isZ1 ? "Z1" : "Z2";
                IoC.Get<AutoHeightDrop>().Clear(isZ1);
                //LogService.LogShowString($"{tip}NCS测高完成!");
                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                throw ex;
            }
            finally
            {
                if (!onSensorCalib && !autoOrManual)
                {
                    _sdcParameter.BladeSetupParameter.WriteAndCimReport();
                    _bladeManager.SaveBladeInformation();
                }
            }
        }

        /// <summary>
        /// 测高电压检查
        /// </summary>
        /// <param name="isZ1">true: Z1 ; false: Z2</param>
        /// <param name="voltageList">电压值</param>
        /// <param name="isManual">手动/自动</param>
        /// <param name="voltageMaxDifference">最大压差</param>
        /// <returns>检查结果</returns>
        public bool SetupVoltageError(bool isZ1, List<double> voltageList, bool isManual,out double voltageMaxDifference)
        {
            voltageMaxDifference = 0;
            try
            {
                List<double> tempVoltageList = voltageList.Take(_sdcParameter.BladeSetupParameter.SetupParameter.SetupTimesNCS).ToList();
                voltageMaxDifference = tempVoltageList.Max() - tempVoltageList.Min();
                var voltage1 = _sdcParameter.BladeSetupParameter.SetupParameter.SetupTimesNCS > 0 ? tempVoltageList[0] : 0;
                var voltage2 = _sdcParameter.BladeSetupParameter.SetupParameter.SetupTimesNCS > 1 ? tempVoltageList[1] : 0;
                var voltage3 = _sdcParameter.BladeSetupParameter.SetupParameter.SetupTimesNCS > 2 ? tempVoltageList[2] : 0;
                LogService.LogInfoProcess($"{(isZ1 ? "VOL1" : "VOL2")},{voltage1:f5},{voltage2:f5},{voltage3:f5},{voltageMaxDifference:f5}");
                if (_sdcParameter.BladeSetupParameter.SetupParameter.NonContactVoltLimit != 0 && voltageMaxDifference * 1000 > _sdcParameter.BladeSetupParameter.SetupParameter.NonContactVoltLimit)
                {
                    if (isManual)
                    {
                        LogService.LogShowString($"{(isZ1 ? "Z1" : "Z2")} NCS测高电压波动{voltageMaxDifference * 1000:f4}mv,大于稳态电压阈值:{_sdcParameter.BladeSetupParameter.SetupParameter.NonContactVoltLimit}mv");
                    }

                    if (isZ1)
                    {
                        LogService.LogInfoProcess($"VOLERR,Z1,{voltageList[0]:f5},{voltageList[1]:f5},{voltageList[2]:f5},{voltageMaxDifference:f5}");
                    }
                    else
                    {
                        LogService.LogInfoProcess($"VOLERR,Z2,{voltageList[0]:f5},{voltageList[1]:f5},{voltageList[2]:f5},{voltageMaxDifference:f5}");
                    }

                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
        }

        /// <summary>
        /// 全自动测高报警
        /// </summary>
        /// <param name="alarmType">报警类型</param>
        /// <param name="msg">报警信息</param>
        /// <param name="isSkip">当前是否为人工跳过决策</param>
        /// <returns>报警结果</returns>
        private bool ShowSetupAlarm(EAlarmType alarmType, string msg, out bool isSkip)
        {
            isSkip = false;

            string code = $"B{(int)alarmType:d4}";
            LogService.LogInfoProcess($"ERRSET,{code},{msg}");
            HandleResult ret = _alarmManager.ShowAlarm(alarmType, out long spanTime, msg);
            LogService.LogInfoProcess($"ERR,{spanTime},{code},{msg}");
            LogService.LogInfoProcess($"ERRCLR,{code}");
            if (ret == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,NCS测高,Skip");

                isSkip = true;

                return true;
            }
            else if (ret == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,NCS测高,Retry");
                return false;
            }
            else if (ret == HandleResult.Stop)
            {
                LogService.LogInfoProcess($"ERRRCV,NCS测高,Stop");
                throw new ProcessCanceledException();
            }
            return false;
        }

        /// <summary>
        /// 全自动累计磨耗报警
        /// </summary>
        /// <param name="alarmType">报警类型</param>
        /// <param name="msg">报警信息</param>
        /// <param name="isSkip">当前是否为人工跳过决策</param>
        /// <returns>报警结果</returns>
        private bool ShowBladerScrapAlarm(EAlarmType alarmType, bool isZ1, string msg, out bool isSkip)
        {
            isSkip = false;

            if (_sdcParameter.UserDefine.Item.BladeFinishAlarm == BladeFinishAlarm.Continue)
            {
                if (isZ1)
                {
                    _bladeManager.Z1BladeInfoItem.SkipExpirationCheck = true;
                    LogService.LogDebugInfo("BladeFinishAlarm=Continue Z1刀超过使用寿命设定条件,强制切割!");
                }
                else
                {
                    _bladeManager.Z2BladeInfoItem.SkipExpirationCheck = true;
                    LogService.LogDebugInfo("BladeFinishAlarm=Continue Z2刀超过使用寿命设定条件,强制切割!");
                }
                return true;
            }

            if (isZ1)
            {
                if (_bladeManager.Z1BladeInfoItem.SkipExpirationCheck)
                {
                    LogService.LogDebugInfo($"Z1跳过累计磨耗报警");
                    return true;
                }
            }
            else
            {
                if (_bladeManager.Z2BladeInfoItem.SkipExpirationCheck)
                {
                    LogService.LogDebugInfo($"Z2跳过累计磨耗报警");
                    return true;
                }
            }

            string code = $"B{(int)alarmType:d4}";
            LogService.LogInfoProcess($"ERRSET,{code},{msg}");
            HandleResult ret = _alarmManager.ShowAlarm(alarmType, out long spanTime, msg);
            LogService.LogInfoProcess($"ERR,{spanTime},{code},{msg}");
            LogService.LogInfoProcess($"ERRCLR,{code}");

            if (ret == HandleResult.Continue)
            {
                //TODO:寿命报警界面继续需要防呆提示 产品要求不再进行二次确认
                if (isZ1)
                {
                    _bladeManager.Z1BladeInfoItem.LastExpirationMsg = msg;
                    _bladeManager.Z1BladeInfoItem.SkipExpirationCheck = true;
                    LogService.LogDebugInfo("Z1刀超过使用寿命设定条件,强制切割!");
                }
                else
                {
                    _bladeManager.Z2BladeInfoItem.LastExpirationMsg = msg;
                    _bladeManager.Z2BladeInfoItem.SkipExpirationCheck = true;
                    LogService.LogDebugInfo("Z2刀超过使用寿命设定条件,强制切割!");
                }
                LogService.LogInfoProcess($"ERRRCV,切割流程,Continue");
                return true;
            }
            else if (ret == HandleResult.ChangeBlade)
            {
                isSkip = true;
                //寿命报警后执行了换刀操作
                LogService.LogInfoProcess($"ERRRCV,切割流程,ChangeBlade");

                // 如果换刀要判断下一刀 是否执行完 如果执行完了 要清空内部的下发指令 如果没执行 只需要清空plc内的指令
                var _cutHelper = IoC.Get<CutHelper>();
                var cutLineCmdNext = _cutHelper.CmdIndex + 1 < _cutHelper.CutCmdData.Count && _cutHelper.CmdIndex >= 0 && _cutHelper.CutCmdData.Count > 0
                    ? _cutHelper.CutCmdData[_cutHelper.CmdIndex + 1] : null;
                if (cutLineCmdNext != null)
                {
                    _cutHelper.ClearPLCCutData(_cutHelper.CmdIndex + 1, true, cutLineCmdNext);
                }
                //执行换刀流程强制执行预切割
                _cutHelper.StartPreCut();
                return true;
            }
            return false;
        }

        /// <summary>
        /// 更新CT测高结果
        /// </summary>
        /// <param name="isZ1">true: Z1 ; false: Z2</param>
        /// <param name="bladeInfo">刀片信息参数</param>
        /// <param name="cutAxisSetup">刀片测高参数</param>
        /// <param name="onSensorCalib">是否执行传感器校准中</param>
        /// <param name="onSubCT">是否执行子磨刀台测高</param>
        /// <param name="zAverage">输出接触式测高位置</param>
        /// <returns>CT测高判定结果 true:OK false:NG</returns>
        private bool UpdateCTSetupResult(bool isZ1, BladeInfoItem bladeInfo, CutAxisSetupInfomation cutAxisSetup, bool onSensorCalib, bool onSubCT, out double zAverage)
        {
            try
            {
                zAverage = 0;

                string zType = isZ1 ? "Z1" : "Z2";
                var zResultList = _deviceManager.PLCControler.GetCTSetupZValue(isZ1);

                /*获取实际测高结果数量与测高次数*/
                var setupTimes = GetRealSetupTimes(_sdcParameter.BladeSetupParameter.SetupParameter.SetupTimesCT, 3);
                List<double> tempCTPosList = zResultList.Take(setupTimes).ToList();
                zAverage = tempCTPosList.Sum() / setupTimes;
                LogService.LogDebugInfo($"【测高】 测高-接触{zType}高度值{zAverage:f5}");
                double difference = tempCTPosList.Max() - tempCTPosList.Min();
                if (_sdcParameter.BladeSetupParameter.SetupParameter.ReappearanceAmountCT != 0 && difference > _sdcParameter.BladeSetupParameter.SetupParameter.ReappearanceAmountCT)
                {
                    string msg = $"{zType}测高重复度:{difference:f5}超出阈值，请确认！";
                    LogService.LogShowString(msg);
                    string code = $"B{(int)EAlarmType.ManualTorchSetUpAlarm:d4}";
                    LogService.LogInfoProcess($"ERRSET,{code},{msg}");
                    HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.ManualTorchSetUpAlarm, out long spanTime, msg);
                    LogService.LogInfoProcess($"ERR,{spanTime},{code},{msg}");
                    LogService.LogInfoProcess($"ERRCLR,{code}");

                    return false;
                }

                if (!bladeInfo.NeedNCS)
                {
                    bool skipCheckWear = onSensorCalib && cutAxisSetup.IsNeedSensorSetup;
                    //传感器测高时仍需要判断磨耗仅更换台盘后无需判断磨耗
                    if (!skipCheckWear)
                    {
                        double offsetZ = zAverage - cutAxisSetup.High;

                        // 换刀后无需判断磨耗量
                        //if (!bladeInfo.IsNew)
                        //{
                            if (!CheckAndUpdateBladeWear(isZ1, offsetZ, bladeInfo, false, onSensorCalib, false, out _))
                            {
                                return false;
                            }
                        //}
                    }
                }
                else
                {
                    double errorPermission = 0;
                    if (isZ1)
                    {
                        errorPermission = _sdcParameter.BladeSetupParameter.SetupParameter.Z1ErrorPermission;
                    }
                    else
                    {
                        errorPermission = _sdcParameter.BladeSetupParameter.SetupParameter.Z2ErrorPermission;
                    }

                    if (errorPermission > 0 && !double.IsNaN(cutAxisSetup.FirstCTSetupPosApply))
                    {
                        double diameterOffset = Math.Abs(zAverage - cutAxisSetup.FirstCTSetupPosApply);

                        if (diameterOffset > errorPermission)
                        {
                            string errorInfo = isZ1 ? $"Z1直径允许误差值:{diameterOffset}超出上限" : $"Z2直径允许误差值:{diameterOffset}超出上限";
                            EAlarmType alarmType = isZ1 ? EAlarmType.Z1BladeDiameterOverPermission : EAlarmType.Z2BladeDiameterOverPermission;

                            string code = $"B{(int)alarmType:d4}";
                            LogService.LogInfoProcess($"ERRSET,{code},{errorInfo}");
                            HandleResult ret = _alarmManager.ShowAlarm(alarmType, out long spanTime, errorInfo);
                            LogService.LogInfoProcess($"ERR,{spanTime},{code},{errorInfo}");
                            LogService.LogInfoProcess($"ERRCLR,{code}");

                            LogService.LogShowString($"{errorInfo}，请谨慎确认!", true);

                            return false;
                        }
                    }

                    string zInfo = isZ1 ? "Z1" : "Z2";

                    LogService.LogDebugInfo($"【测高】{zType}接触式测高基准值{cutAxisSetup.FirstCTSetupPosApply:f5}，{zInfo}直径允许误差{errorPermission:f5}");
                }

                if (!onSensorCalib)
                {
                    cutAxisSetup.CTSetupPos = zAverage;
                    cutAxisSetup.High = zAverage;
                }

                if (!onSubCT)
                {
                    double subZResult = _deviceManager.PLCControler.GetSubCTSetupZValue(isZ1);
                    cutAxisSetup.IsNeedSubCTSetup = false;
                    cutAxisSetup.CTToSubZDistance = subZResult - zAverage;
                    _subCTSetup.RecordLastIndex(isZ1);

                    if (isZ1)
                    {
                        LogService.LogInfoProcess($"STC1,{cutAxisSetup.CTSetupPos:F5},{zAverage:F5},{subZResult:F5},{cutAxisSetup.CTToNCSZDistance:F5},{cutAxisSetup.CTToSubZDistance:F5}");
                    }
                    else
                    {
                        LogService.LogInfoProcess($"STC2,{cutAxisSetup.CTSetupPos:F5},{zAverage:F5},{subZResult:F5},{cutAxisSetup.CTToNCSZDistance:F5},{cutAxisSetup.CTToSubZDistance:F5}");
                    }
                }

                if (!onSensorCalib)
                {
                    bladeInfo.CumulativeCutLengthSetup = 0;
                    bladeInfo.CumulativeCutLinesSetup = 0;
                    bladeInfo.NeedNCS = false;
                    // bladeInfo.IsChanged = bladeInfo.NeedBaseLine;

                    cutAxisSetup.NeedCTSetup = false;
                    UpdateEscapeRate(isZ1, cutAxisSetup);
                }

                var tip = isZ1 ? "Z1" : "Z2";
                tip += onSubCT ? "接触式测高" : "磨刀台测高";
                LogService.LogShowString($"{tip}完成!");
                if (onSubCT)
                {
                    IoC.Get<AutoHeightDrop>().Clear(isZ1);
                }
                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                throw ex;
            }
            finally
            {
                if (!onSensorCalib)
                {
                    _sdcParameter.BladeSetupParameter.WriteAndCimReport();
                    _bladeManager.SaveBladeInformation();
                }
            }
        }

        /// <summary>
        /// 检查并更新刀片磨耗
        /// </summary>
        /// <param name="isZ1">true: Z1 ; false: Z2</param>
        /// <param name="offsetZ">磨耗量</param>
        /// <param name="bladeInfo">刀片信息参数</param>
        /// <param name="autoOrManual">true:全自动；false:手动</param>
        /// <param name="onSensorCalib">true:传感器测高；false:非传感器测高</param>
        /// <param name="isNCS">true:NCS false:CT</param>
        private bool CheckAndUpdateBladeWear(bool isZ1, double offsetZ, BladeInfoItem bladeInfo, bool autoOrManual, bool onSensorCalib, bool isNCS, out bool isSkipDecition)
        {
            double insufficientWear = 0, excessiveWear = 0;
            string axisType = isZ1 ? "Z1" : "Z2";
            isSkipDecition = false;
            if (isZ1)
            {
                insufficientWear = _sdcParameter.BladeSetupParameter.SetupParameter.Z1InsufficientWear;
                excessiveWear = _sdcParameter.BladeSetupParameter.SetupParameter.Z1ExcessiveWear;
            }
            else
            {
                insufficientWear = _sdcParameter.BladeSetupParameter.SetupParameter.Z2InsufficientWear;
                excessiveWear = _sdcParameter.BladeSetupParameter.SetupParameter.Z2ExcessiveWear;
            }

            if (insufficientWear != 0 && offsetZ >= 0 && offsetZ > insufficientWear)
            {
                if (!autoOrManual)
                {
                    string msg = $"【测高】{axisType}磨耗减少量变化大于限值,磨耗量 {offsetZ:f5}";
                    LogService.LogShowString(msg);
                    string code = "";
                    long spanTime = 0;
                    if (isNCS)
                    {
                        code = $"B{(int)EAlarmType.ManualNoTorchSetUpAlarm:d4}";
                        LogService.LogInfoProcess($"ERRSET,{code},手动非接触式测高失败 {msg}");
                        HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.ManualNoTorchSetUpAlarm, out spanTime, msg);
                    }
                    else
                    {
                        code = $"B{(int)EAlarmType.ManualTorchSetUpAlarm:d4}";
                        LogService.LogInfoProcess($"ERRSET,{code},手动接触式测高失败 {msg}");
                        HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.ManualTorchSetUpAlarm, out spanTime, msg);
                    }

                    LogService.LogInfoProcess($"ERR,{spanTime},{code},{msg}");
                    LogService.LogInfoProcess($"ERRCLR,{code}");

                    return false;
                }
                else
                {
                    string msg = $"NCS {axisType}磨耗减少量变化大于限值,磨耗量 {offsetZ:f5}";
                    LogService.LogShowString(msg);
                    return ShowSetupAlarm(EAlarmType.NoTorchSetUpAlarm, msg, out isSkipDecition);
                }
            }

            if (excessiveWear != 0 && offsetZ < 0 && Math.Abs(offsetZ) > excessiveWear)
            {
                if (!autoOrManual)
                {
                    string msg = $"【测高】{axisType}磨耗增加量变化大于限值,磨耗量 {offsetZ:f5}";
                    LogService.LogShowString(msg);
                    string code = "";
                    long spanTime = 0;
                    if (isNCS)
                    {
                        code = $"B{(int)EAlarmType.ManualNoTorchSetUpAlarm:d4}";
                        LogService.LogInfoProcess($"ERRSET,{code},手动非接触式测高失败 {msg}");
                        HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.ManualNoTorchSetUpAlarm, out spanTime, msg);
                    }
                    else
                    {
                        code = $"B{(int)EAlarmType.ManualTorchSetUpAlarm:d4}";
                        LogService.LogInfoProcess($"ERRSET,{code},手动接触式测高失败 {msg}");
                        HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.ManualTorchSetUpAlarm, out spanTime, msg);
                    }

                    LogService.LogInfoProcess($"ERR,{spanTime},{code},{msg}");
                    LogService.LogInfoProcess($"ERRCLR,{code}");

                    return false;
                }
                else
                {
                    string msg = $"NCS {axisType}磨耗增加量变化大于限值,磨耗量 {offsetZ:f5}";
                    LogService.LogShowString(msg);
                    return ShowSetupAlarm(EAlarmType.NoTorchSetUpAlarm, msg, out isSkipDecition);
                }
            }

            double tempWearAmount = bladeInfo.WearAmountTotal + offsetZ;
            LogService.LogDebugInfo($"【测高】{axisType}总磨耗量 {tempWearAmount:f5}");
            if (bladeInfo.AmountOfWear != 0 && tempWearAmount > bladeInfo.AmountOfWear)
            {
                string msg = $"{axisType}累计磨耗:{tempWearAmount:f5}，超过磨耗极限：{bladeInfo.AmountOfWear:f5}";
                LogService.LogShowString(msg);
                if (!autoOrManual)
                {
                    string code = "";
                    long spanTime = 0;
                    if (isNCS)
                    {
                        code = $"B{(int)EAlarmType.ManualNoTorchSetUpAlarm:d4}";
                        LogService.LogInfoProcess($"ERRSET,{code},{msg}");
                        HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.ManualNoTorchSetUpAlarm, out spanTime, msg);
                    }
                    else
                    {
                        code = $"B{(int)EAlarmType.ManualTorchSetUpAlarm:d4}";
                        LogService.LogInfoProcess($"ERRSET,{code},{msg}");
                        HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.ManualTorchSetUpAlarm, out spanTime, msg);
                    }

                    LogService.LogInfoProcess($"ERR,{spanTime},{code},{msg}");
                    LogService.LogInfoProcess($"ERRCLR,{code}");

                    return false;
                }
                else
                {
                    return ShowBladerScrapAlarm(EAlarmType.BladerScrapAlarm,isZ1, msg, out isSkipDecition);
                }
            }

            //传感器测高时不进行数据更新 考虑到需保证接触式测高与非接触式测高均满足条件
            if (!onSensorCalib)
            {
                bladeInfo.BladeOutNow -= offsetZ;
                bladeInfo.WearAmountTotal = tempWearAmount;
                bladeInfo.WearAmountLastSetup = offsetZ;
            }

            return true;
        }

        /// <summary>
        /// 更新绝对逃逸高度
        /// </summary>
        /// <param name="isZ1">true: Z1 ; false: Z2</param>
        private void UpdateEscapeRate(bool isZ1, CutAxisSetupInfomation cutAxisSetup)
        {
            if(isZ1)
            {
                _sdcParameter.UserDefine.Item.AbsolutelyEscapeRateZ1 = cutAxisSetup.CTSetupPos - _sdcParameter.UserDefine.Item.EscapeRateZ1 - 
      _sdcParameter.RecipeInfoItem.WorkThickness - _sdcParameter.RecipeInfoItem.TapeThickness;
            }
            else
            {
                _sdcParameter.UserDefine.Item.AbsolutelyEscapeRateZ2 = cutAxisSetup.CTSetupPos - _sdcParameter.UserDefine.Item.EscapeRateZ2 -
    _sdcParameter.RecipeInfoItem.WorkThickness - _sdcParameter.RecipeInfoItem.TapeThickness;
            }
            _paramManager.UpLoadToPLC(_sdcParameter.UserDefine.Item);
            _sdcParameter.UserDefine.WriteAndCimReport();
        }

        /// <summary>
        /// 是否执行过工作台更换
        /// </summary>
        /// <param name="executeZ1">是否检查Z1</param>
        /// <param name="executeZ2">是否检查Z2</param>
        /// <returns>
        /// true : 换过
        /// <br/>
        /// false: 未换
        /// </returns>
        private bool IsExistTableChange(bool executeZ1, bool executeZ2)
        {
            if (executeZ1 && _sdcParameter.BladeSetupParameter.Z1SetupInformation.IsNeedSensorSetup || executeZ2 && _sdcParameter.BladeSetupParameter.Z2SetupInformation.IsNeedSensorSetup)
            {
                string tableType = AttributeHelper.GetAttributeFromObj<DescriptionAttribute>(_sdcParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize).Description;
                /*旧版本为弹窗人工确认,新版本不需要弹窗,取消弹窗人工判断,更改为信息栏显示*/
                LogService.LogShowString($"当前平台已更换为{tableType}");
            }

            return true;
        }

        /// <summary>
        /// 检查是否允许执行
        /// </summary>
        /// <param name="title">密码框显示标题</param>
        /// <param name="executeZ1">是否执行Z1</param>
        /// <param name="executeZ2">是否执行Z2</param>
        /// <returns>
        /// true : 允许
        /// <br/>
        /// false: 不允许
        /// </returns>
        /// <exception cref="Exception">操作异常</exception>
        private bool Check(string title,bool executeZ1,bool executeZ2)
        {
            if (!_deviceManager.PLCControler.IsStageLockOn())
            {
                LogService.LogShowString("BASE盘未吸真空");
                return false;
            }
            if (_deviceManager.PLCControler.IsAlarmOrWarning())
            {
                LogService.LogShowString("请先清除报警！");
                return false;
            }
            if (!_deviceManager.PLCControler.IsCutSafeState(true))
            {
                LogService.LogShowString("切割安全门打开，请关闭后重试!");
                return false;
            }
            if (executeZ1&&!_sdcParameter.FunctionSelectParameter.Item.Axis_Main_1IsWork)
            {
                LogService.LogShowString("主轴1状态未开启");
                return false;
            }
            if (executeZ2 && !_sdcParameter.FunctionSelectParameter.Item.Axis_Main_2IsWork)
            {
                LogService.LogShowString("主轴2状态未开启");
                return false;
            }
            if (!_deviceManager.PLCControler.IsSystemInitialized())
            {
                LogService.LogShowString("系统未初始化");
                return false;
            }

            /*产品要求测高时取消密码输入*/
            //bool? res = default(bool);
            //App.Current.Dispatcher.Invoke(new Action(() =>
            //{
            //    res = this._projectManager.CheckSecurityPassword(title, true);
            //}));
            //if (!res.HasValue) return false;
            //if (res == false)
            //{
            //    throw new Exception("密码输入错误！");
            //}
            return true;
        }
        #endregion

        #region destruct function

        #endregion
    }
}
