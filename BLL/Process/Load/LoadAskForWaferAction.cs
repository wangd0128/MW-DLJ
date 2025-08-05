using MwFramework.Procedure;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using StyletIoC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.Load
{
    /// <summary>
    /// 上料请求晶圆
    /// </summary>
    [Inject("LoadAskForWafer")]
    public class LoadAskForWaferAction : SimpEnumProcedure
    {
        private DeviceManager _devcieManager;

        private AlarmManager _alarmManager;

        public LoadAskForWaferAction()
        {
            _devcieManager = SDCManager.Instance.DeviceManager;
            _alarmManager = SDCManager.Instance.AlarmManager;
        }

        /// <summary>
        /// 执行体
        /// </summary>
        /// <returns>返回节点</returns>
        protected override IEnumerable ExecuteEnumerable()
        {
            foreach (HandleResult processHandle in LoadAskForWafer())
            {
                if (processHandle == HandleResult.Retry)
                {
                    PublishEvent(2);
                    yield break;
                }
                else if (processHandle == HandleResult.Stop)
                {
                    PublishEvent(3);
                    yield break;
                }
                else if (processHandle == HandleResult.Continue)
                {
                    PublishEvent(1);
                    yield break;
                }
                else if (processHandle == HandleResult.Skip)
                {
                    PublishEvent(4);
                    yield break;
                }
                else if (processHandle == HandleResult.Default)
                {
                    yield return null;
                }
            }
        }

        /// <summary>
        /// 上料请求
        /// </summary>
        /// <returns>请求结果</returns>
        private IEnumerable<HandleResult> LoadAskForWafer()
        {
            while (true)
            {
                //检查工作台真空
                if (!_devcieManager.PLCControler.IsStageLockOn())
                {
                    string codeStr = ((int)EAlarmType.StageUnlock).ToString("d4");
                    LogService.LogInfoProcess($"ERRSET,E{codeStr},平台未锁定");
                    HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.StageUnlock, out long spanTime, "平台未锁定");
                    if (ret == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime},E{codeStr},平台未锁定");
                        LogService.LogInfoProcess($"ERRCLR,E{codeStr}");
                        LogService.LogInfoProcess($"ERRRCV,LoadAskForWafer,Lock");
                        _devcieManager.PLCControler.LockBaseTable();
                        yield return HandleResult.Retry;
                    }
                    else if (ret == HandleResult.Stop)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime},E{codeStr},平台未锁定");
                        LogService.LogInfoProcess($"ERRCLR,E{codeStr}");
                        LogService.LogInfoProcess($"ERRRCV,LoadAskForWafer,Cancel");
                        yield return HandleResult.Stop;
                    }
                }

                //发送上料请求前判定当前台盘上是否有料 若当前台盘上有料则直接切入对位流程
                if (_devcieManager.PLCControler.IsStageVacuumOn())
                {
                    yield return HandleResult.Skip;
                }

                if (!_devcieManager.PLCControler.SetStageAskForWafer(true))
                {
                    string codeStr = ((int)EAlarmType.SetOrResetSignal).ToString("d4");
                    LogService.LogDebugInfo("请求上料信号设置失败");
                    LogService.LogInfoProcess($"ERRSET,E{codeStr},请求上料信号设置失败");
                    HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.SetOrResetSignal, out long spanTime);
                    if (ret == HandleResult.Manual)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime},E{codeStr},请求上料信号设置失败");
                        LogService.LogInfoProcess($"ERRCLR,E{codeStr}");
                        LogService.LogInfoProcess($"ERRRCV,请求上料信号设置失败,Manual");
                        yield return HandleResult.Manual;
                    }
                    else if (ret == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime},E{codeStr},请求上料信号设置失败");
                        LogService.LogInfoProcess($"ERRCLR,E{codeStr}");
                        LogService.LogInfoProcess($"ERRRCV,请求上料信号设置失败,Retry");
                        yield return HandleResult.Retry;
                    }
                    else if (ret == HandleResult.Stop)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime},E{codeStr},请求上料信号设置失败");
                        LogService.LogInfoProcess($"ERRCLR,E{codeStr}");
                        LogService.LogInfoProcess($"ERRRCV,请求上料信号设置失败,Stop");
                        yield return HandleResult.Stop;
                    }

                    continue;
                }
                else
                {
                    LogService.LogDebugInfo("请求上料信号设置成功");

                    yield return HandleResult.Continue;
                }

                yield return HandleResult.Default;
            }
        }
    }
}
