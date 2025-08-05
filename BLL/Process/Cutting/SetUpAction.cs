using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.Process.TargetKerf;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter.System.BladeAbout;
using MXSDC2023.Models.ProcessData;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Interop;

namespace MXSDC2023.BLL.Process.Cutting
{
    /// <summary>
    /// 全自动测高
    /// </summary>
    public class SetUpAction : ActionBase<Tuple<bool, bool>, object>
    {
        #region Fields

        /// <summary>
        /// 测高管理
        /// </summary>
        private SetupMotion _setupMotion;

        /// <summary>
        /// 刀片信息
        /// </summary>
        private BladeManager _bladeManager;
        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public override string Name => "NCS测高";
        #endregion

        #region Initialize Function

        /// <summary>
        /// 全自动测高构造函数
        /// </summary>
        public SetUpAction()
        {
            _setupMotion = IoC.Get<SetupMotion>();
            _bladeManager = BladeManager.Instance;
        }
        #endregion

        #region Public Function

        #endregion

        #region Private Function

        /// <summary>
        /// 执行前检查
        /// </summary>
        /// <returns>
        /// true : 通过
        /// <br/>
        /// false: 不通过
        /// </returns>
        protected override bool Check()
        {
            //Z1测高或Z2测高
            var res = InputData.Item1 || InputData.Item2;
            if (res)
            {
                DeviceManager.TurnOffLight(DeviceManager.GroupService.HighCameraLights.ToArray());
                DeviceManager.TurnOffLight(DeviceManager.GroupService.LowCameraLights.ToArray());
            }

            return res;
        }

        /// <summary>
        /// 执行测高
        /// </summary>
        protected override void Run()
        {
            try
            {
                CimService.BladeSetupStart();

                //测高流程动作优化 测高同时进行时仅测高命令同步下发 测高相关判断同步执行
                if (InputData.Item1 && !InputData.Item2)
                {
                    EexcuteSetup(MainAxis.Z1, _bladeManager.Z1BladeInfoItem, Parameter.BladeSetupParameter.Z1SetupInformation);
                }
                else if(!InputData.Item1 && InputData.Item2)
                {
                    EexcuteSetup(MainAxis.Z2, _bladeManager.Z2BladeInfoItem, Parameter.BladeSetupParameter.Z2SetupInformation);
                }
                else if(InputData.Item1 && InputData.Item2)
                {
                    AsyncExcetueSetUp(_bladeManager.Z1BladeInfoItem, Parameter.BladeSetupParameter.Z1SetupInformation, _bladeManager.Z2BladeInfoItem, Parameter.BladeSetupParameter.Z2SetupInformation);
                }

                CimService.BladeSetupEnd(Parameter.BladeSetupParameter.Z1SetupInformation.High,
                    Parameter.BladeInfoParameter.Item.Z1BladeInfoItem.WearAmountTotal,
                    Parameter.BladeSetupParameter.Z2SetupInformation.High,
                    Parameter.BladeInfoParameter.Item.Z2BladeInfoItem.WearAmountTotal);
            }
            catch (AggregateException ex)
            {
                //防止多线程异常类型被包裹导致无法停止
                foreach (var item in ex.InnerExceptions)
                {
                    if (item is ProcessCanceledException)
                    {
                        throw item;
                    }
                }

                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                //清除测高过程中破刀误报警
                DeviceManager.BBDControler.AlarmReset();
            }
        }

        /// <summary>
        /// 结束后执行动作
        /// </summary>
        protected override void Finish()
        {
            //保存测高结果
            Parameter.BladeSetupParameter.WriteAndCimReport();
            _bladeManager.SaveBladeInformation();
            DeviceManager.TurnOnLight(DeviceManager.GroupService.HighCameraLights.ToArray());
            DeviceManager.TurnOnLight(DeviceManager.GroupService.LowCameraLights.ToArray());
        }

        /// <summary>
        /// 执行测高
        /// </summary>
        /// <param name="mainAxis">主轴类型</param>
        /// <param name="bladeInfoItem">刀片信息</param>
        /// <param name="cutAxisSetup">测高参数</param>
        /// <exception cref="ProcessCanceledException">流程停止异常</exception>
        public void EexcuteSetup(MainAxis mainAxis, BladeInfoItem bladeInfoItem, CutAxisSetupInfomation cutAxisSetup)
        {
            while (true)
            {
                CheckCancel();
                bool setupRes = false;
                try
                {
                    if (mainAxis == MainAxis.Z1)
                    {
                        _setupMotion.NCSSetupCmd(true, false, ProcessTempData.CancelResetEvent);
                    }
                    else
                    {
                        _setupMotion.NCSSetupCmd(false, true, ProcessTempData.CancelResetEvent);
                    }

                    setupRes = true;
                }
                catch (ProcessCanceledException e)
                {
                    throw e;
                }
                catch (Exception)
                {
                    setupRes = false;
                }

                //PLC执行测高失败
                if (!setupRes)
                {
                    string errorCode = $"B{(int)EAlarmType.NoTorchSetUpAlarm:d4}";
                    string msg = $"{mainAxis}PLC NCS执行失败";
                    LogService.LogInfoProcess($"ERRSET,{errorCode},{msg}");
                    HandleResult ret = AlarmManager.ShowAlarm(EAlarmType.NoTorchSetUpAlarm, out long spanTime, msg);
                    LogService.LogInfoProcess($"ERR,{spanTime},{errorCode},{msg}");
                    LogService.LogInfoProcess($"ERRCLR,{errorCode}");
                    if (ret == HandleResult.Skip)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Skip");
                        break;
                    }
                    else if (ret == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Retry");
                        continue;
                    }
                    else if (ret == HandleResult.Stop)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Stop");
                        throw new ProcessCanceledException((int)EAlarmType.NoTorchSetUpAlarm);
                    }
                }
                else
                {
                    //更新测高参数
                    if (!_setupMotion.UpdateNCSResult(mainAxis == MainAxis.Z1, bladeInfoItem, cutAxisSetup, false, true, out _, out _))
                    {
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Z1 Z2异步执行测高
        /// </summary>
        /// <param name="z1BladeInfoItem">Z1刀片信息</param>
        /// <param name="z1CutAxisSetup">Z1测高参数</param>
        /// <param name="z2BladeInfoItem">Z2刀片信息</param>
        /// <param name="z2CutAxisSetup">Z2测高参数</param>
        private void AsyncExcetueSetUp(BladeInfoItem z1BladeInfoItem, CutAxisSetupInfomation z1CutAxisSetup, BladeInfoItem z2BladeInfoItem, CutAxisSetupInfomation z2CutAxisSetup)
        {
            bool isExcuteZ1 = true, isExcuteZ2 = true;

            while (true)
            {
                CheckCancel();

                bool z1SetUpRes = false,z2SetUpRes = false;

                try
                {
                    _setupMotion.NCSSetupCmd(isExcuteZ1, isExcuteZ2, ProcessTempData.CancelResetEvent);

                    z1SetUpRes = true;
                    z2SetUpRes = true;
                }
                catch (NCSException ncsException)
                {
                    if (ncsException.NCSErrorType == NCSErrorType.OnlyZ1)
                    {
                        z1SetUpRes = false;
                        z2SetUpRes = true;
                    }
                    else if (ncsException.NCSErrorType == NCSErrorType.OnlyZ2)
                    {
                        z1SetUpRes = true;
                        z2SetUpRes = false;
                    }
                    else if (ncsException.NCSErrorType == NCSErrorType.Z1AndZ2)
                    {
                        z1SetUpRes = false;
                        z2SetUpRes = false;
                    }
                }
                catch (ProcessCanceledException e)
                {
                    throw e;
                }
                catch (Exception) //其他非预期异常均认为执行失败
                {
                    z1SetUpRes = false;
                    z2SetUpRes = false;
                }

                HandleResult handleResultZ1 = HandleResult.Continue;
                HandleResult handleResultZ2 = HandleResult.Continue;

                bool isZ1Terminated = false;
                bool isZ2Terminated = false;

                if (isExcuteZ1)
                {
                    try
                    {
                        NCSResultHandle(z1SetUpRes, MainAxis.Z1, z1BladeInfoItem, z1CutAxisSetup, out handleResultZ1);
                    }
                    catch (ProcessCanceledException)
                    {
                        isZ1Terminated = true;
                    }
                }

                if (isExcuteZ2)
                {
                    try
                    {
                        NCSResultHandle(z2SetUpRes, MainAxis.Z2, z2BladeInfoItem, z2CutAxisSetup, out handleResultZ2);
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

                if (handleResultZ1 == HandleResult.Retry || handleResultZ2 == HandleResult.Retry)
                {
                    isExcuteZ1 = handleResultZ1 == HandleResult.Retry;
                    isExcuteZ2 = handleResultZ2 == HandleResult.Retry;

                    continue;
                }
                else
                {
                    break;
                }
            }
        }

        private bool NCSResultHandle(bool setupRes, MainAxis mainAxis, BladeInfoItem bladeInfoItem, CutAxisSetupInfomation cutAxisSetup, out HandleResult handleResult)
        {
            handleResult = HandleResult.Continue;

            //PLC执行测高失败
            if (!setupRes)
            {
                string errorCode = $"B{(int)EAlarmType.NoTorchSetUpAlarm:d4}";
                string msg = $"{mainAxis}PLC NCS执行失败";
                LogService.LogInfoProcess($"ERRSET,{errorCode},{msg}");
                HandleResult ret = AlarmManager.ShowAlarm(EAlarmType.NoTorchSetUpAlarm, out long spanTime, msg);
                LogService.LogInfoProcess($"ERR,{spanTime},{errorCode},{msg}");
                LogService.LogInfoProcess($"ERRCLR,{errorCode}");
                if (ret == HandleResult.Skip)
                {
                    LogService.LogInfoProcess($"ERRRCV,{Name},Skip");
                    handleResult = HandleResult.Skip;
                    return true;
                }
                else if (ret == HandleResult.Retry)
                {
                    LogService.LogInfoProcess($"ERRRCV,{Name},Retry");
                    handleResult = HandleResult.Retry;
                    return false;
                }
                else if (ret == HandleResult.Stop)
                {
                    LogService.LogInfoProcess($"ERRRCV,{Name},Stop");
                    throw new ProcessCanceledException((int)EAlarmType.NoTorchSetUpAlarm);
                }
            }
            else
            {
                //更新测高参数
                if (!_setupMotion.UpdateNCSResult(mainAxis == MainAxis.Z1, bladeInfoItem, cutAxisSetup, false, true, out _, out _))
                {
                    handleResult = HandleResult.Retry;
                    return false;
                }
                else
                {
                    return true;
                }
            }

            return false;
        }
        #endregion

        #region Destruct Function
        #endregion

    }
}
