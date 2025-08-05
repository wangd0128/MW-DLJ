using MwFramework.Procedure;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.ProcessData;
using StyletIoC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.Unload
{
    /// <summary>
    /// 下料前重置信号
    /// </summary>
    [Inject("UnloadResetSignal")]
    public class UnloadResetSignalAction : SimpEnumProcedure
    {
        private DeviceManager _devcieManager;

        private AlarmManager _alarmManager;

        private ProcessTempData _processTempData;

        public UnloadResetSignalAction()
        {
            _devcieManager = SDCManager.Instance.DeviceManager;
            _alarmManager = SDCManager.Instance.AlarmManager;
            _processTempData = SDCManager.Instance.ProcessData;
        }

        /// <summary>
        /// 执行体
        /// </summary>
        /// <returns>返回节点</returns>
        protected override IEnumerable ExecuteEnumerable()
        {
            foreach (HandleResult processHandle in ResetUnloadSignal())
            {
                yield return null;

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
            }
        }

        /// <summary>
        /// 重置信号
        /// </summary>
        /// <returns>结果</returns>
        private IEnumerable<HandleResult> ResetUnloadSignal()
        {
            while (true)
            {
                //重置请求上料信号
                if (!_devcieManager.PLCControler.SetPCToPLCStageAskForUnloadWafer(false))
                {
                    LogService.LogDebugInfo("重置请求下料信号失败");

                    HandleResult handleResult = _alarmManager.ShowAlarm(EAlarmType.SetOrResetSignal, out long spanTime);

                    if (handleResult == HandleResult.Retry)
                    {
                        yield return HandleResult.Retry;
                    }
                    else if (handleResult == HandleResult.Stop)
                    {
                        yield return HandleResult.Stop;
                    }

                    continue;
                }

                LogService.LogDebugInfo("重置请求下料信号成功");

                //上料后重置异常料片标志
                _devcieManager.PLCControler.ResetCurrentWaferAbnormal();

                if (!_devcieManager.PLCControler.SetStageInCut(false))
                {
                    LogService.LogDebugInfo("重置载台切割中信号失败");
                    HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.SetOrResetSignal, out long spanTime);

                    if (ret == HandleResult.Retry)
                    {
                        yield return HandleResult.Retry;
                    }
                    else if (ret == HandleResult.Stop)
                    {
                        yield return HandleResult.Stop;
                    }
                }

                LogService.LogDebugInfo("重置载台切割中信号成功");

                yield return HandleResult.Continue;
            }
        }
    }
}
