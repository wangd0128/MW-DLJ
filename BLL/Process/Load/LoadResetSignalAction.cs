using MwFramework.Procedure;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using StyletIoC;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.Load
{
    /// <summary>
    /// 上料信号复位
    /// </summary>
    [Inject("LoadResetSignal")]
    public class LoadResetSignalAction : SimpEnumProcedure
    {
        /// <summary>
        /// 扫码动作流程
        /// </summary>
        private BarCodeScanAction _codeScanAction = null;

        private DeviceManager _devcieManager;

        private AlarmManager _alarmManager;

        public LoadResetSignalAction()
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
            // 扫码流程仅需执行一次
            if (_codeScanAction == null) _codeScanAction = IoC.Get<BarCodeScanAction>();
            if (_codeScanAction.State != Models.EnumType.ProcessState.Running) _codeScanAction.DoAsync();

           

            foreach (HandleResult processHandle in ResetLoadSignal())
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
        /// 上料信号复位
        /// </summary>
        /// <returns>复位结果</returns>
        private IEnumerable<HandleResult> ResetLoadSignal()
        {
            //重置请求上料信号
            if (!_devcieManager.PLCControler.SetStageAskForWafer(false))
            {
                LogService.LogDebugInfo("重置请求上料信号失败");

                HandleResult handleResult = _alarmManager.ShowAlarm(EAlarmType.SetOrResetSignal, out long spanTime);

                if (handleResult == HandleResult.Retry)
                {
                    yield return HandleResult.Retry;
                }
                else if (handleResult == HandleResult.Stop)
                {
                    yield return HandleResult.Stop;
                }
            }

            LogService.LogDebugInfo("重置请求上料信号成功");

            //重置载台切割中信号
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
