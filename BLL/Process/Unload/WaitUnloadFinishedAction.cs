using MwFramework.Procedure;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.ProcessData;
using StyletIoC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.Unload
{
    /// <summary>
    /// 等待下料完成
    /// </summary>
    [Inject("WaitUnloadFinished")]
    public class WaitUnloadFinishedAction : SimpEnumProcedure
    {
        private DeviceManager _devcieManager;

        private AlarmManager _alarmManager;

        private ProcessTempData _processTempData;

        public WaitUnloadFinishedAction()
        {
            _devcieManager = SDCManager.Instance.DeviceManager;
            _alarmManager = SDCManager.Instance.AlarmManager;
            _processTempData = SDCManager.Instance.ProcessData;
        }

        /// <summary>
        /// 异常恢复处理类
        /// </summary>
        [Inject]
        public ErrorRecoveryMonitor ErrorRecoveryMonitor { get; set; }

        /// <summary>
        /// 执行体
        /// </summary>
        /// <returns>返回节点</returns>
        protected override IEnumerable ExecuteEnumerable()
        {
            foreach (HandleResult processHandle in WaitForLoadDone())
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
                else if (processHandle == HandleResult.Default)
                {
                    yield return null;
                }
            }
        }

        /// <summary>
        /// 等待下料完成
        /// </summary>
        /// <returns>流程流转结果</returns>
        private IEnumerable<HandleResult> WaitForLoadDone()
        {
            while (true)
            {
                if (_devcieManager.PLCControler.GetPLCProcedureAlarm())
                {
                    if (ErrorRecoveryMonitor.UnloadErrorAREvent.WaitOne(10))
                    {
                        yield return ErrorRecoveryMonitor.UnloadErrorHandleResult;
                    }
                }

                if (_devcieManager.PLCControler.IsPLCToPCUnloadFinished())
                {
                    LogService.LogDebugInfo("等待下料完成");

                    yield return HandleResult.Continue;
                }

                yield return HandleResult.Default;

                Thread.Sleep(50);
            }
        }
    }
}
