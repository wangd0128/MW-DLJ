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
    /// 请求下料
    /// </summary>
    [Inject("AskForUnloadWafer")]
    public class AskForUnloadWaferAction : SimpEnumProcedure
    {
        private DeviceManager _devcieManager;

        private AlarmManager _alarmManager;

        private ProcessTempData _processTempData;

        public AskForUnloadWaferAction()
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
            foreach (HandleResult processHandle in UnLoadAskForWafer())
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
        /// 请求下料
        /// </summary>
        /// <returns>请求结果</returns>
        private IEnumerable<HandleResult> UnLoadAskForWafer()
        {
            //下料请求前发送判断当前料加工过程中是否发生过跳刀操作 若发生过则需发送异常料片标识
            if (_processTempData.IsSkipCutline)
            {
                _devcieManager.PLCControler.SetWaferStatus(true);

                _processTempData.SetProcessError(true);
            }

            while (true)
            {
                if (!_devcieManager.PLCControler.SetPCToPLCStageAskForUnloadWafer(true))
                {
                    LogService.LogDebugInfo("请求下料信号设置失败");

                    HandleResult ret = _alarmManager.ShowAlarm(EAlarmType.SetOrResetSignal, out long spanTime);

                    if (ret == HandleResult.Manual)
                    {
                        yield return HandleResult.Manual;
                    }
                    else if (ret == HandleResult.Retry)
                    {
                        yield return HandleResult.Retry;
                    }
                    else if (ret == HandleResult.Stop)
                    {
                        yield return HandleResult.Stop;
                    }

                    continue;
                }
                else
                {
                    LogService.LogDebugInfo("请求下料信号设置成功");

                    yield return HandleResult.Continue;
                }
            }
        }
    }
}
