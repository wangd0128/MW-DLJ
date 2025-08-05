using MwFramework.Device;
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

namespace MXSDC2023.BLL.Process.Load
{
    /// <summary>
    /// 等待上料结束
    /// </summary>
    [Inject("WaitForLoadDone")]
    public class WaitForLoadDoneAction : SimpEnumProcedure
    {
        /// <summary>
        /// 异常恢复处理类
        /// </summary>
        [Inject]
        public ErrorRecoveryMonitor ErrorRecoveryMonitor { get; set; }

        private DeviceManager _devcieManager;

        private AlarmManager _alarmManager;

        private ProcessTempData _processTempData;

        private CimService _cimService;

        public WaitForLoadDoneAction()
        {
            _devcieManager = SDCManager.Instance.DeviceManager;
            _alarmManager = SDCManager.Instance.AlarmManager;
            _processTempData = SDCManager.Instance.ProcessData;
            _cimService = IoC.Get<CimService>();
        }

        /// <summary>
        /// 执行体
        /// </summary>
        /// <returns>返回节点</returns>
        protected override IEnumerable ExecuteEnumerable()
        {
            foreach (HandleResult? processHandle in WaitForLoadDone())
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
                else
                {
                    yield return null;
                }
            }
        }

        /// <summary>
        /// 等待上料完成
        /// </summary>
        /// <returns>流程流转结果</returns>
        private IEnumerable<HandleResult?> WaitForLoadDone()
        {
            while (true)
            {
                //判断PLC上料完成信号
                bool isLoadDone = _devcieManager.PLCControler.IsLoadFinished();

                if (isLoadDone)
                {
                    LogService.LogDebugInfo("上料完成");

                    yield return HandleResult.Continue;
                }
                else
                {
                    //对于上料过程中出现的异常报警
                    if (ErrorRecoveryMonitor.LoadErrorAREvent.WaitOne(10))
                    {
                        yield return ErrorRecoveryMonitor.LoadErrorHandleResult;
                    }
                }

                if (!_devcieManager.PLCControler.IsOnAutoRunning() && !_devcieManager.PLCControler.IsAlarmOrWarning() && !_devcieManager.PLCControler.IsOnAutoMode())
                {
                    LogService.LogDebugInfo("PLC料框无料！");

                    //此时当前料框加工完成
                    LogService.LogShowString("加工结束");

                    SDCManager.Instance.ParamterManager.Parameter.UPHStatisticsParameter.Item.ProcessRatePercent = 100;

                    //若加工过程中发生过跳刀的行为则需定义为异常结束
                    if (!_processTempData.IsProcessError)
                    {
                        SDCManager.Instance.ProcessEnter.IsNormalStop = true;
                    }

                    _devcieManager.PLCControler.SignalLampControler.SetCompleteOfProcess();

                    // 正常加工完成后触发结批
                    _cimService.FullAutoEnd();
                    SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.StartLayer = 1;
                    SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.EndLayer =
                        SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.ProcessLayerList.Count;
                    SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter?.Write();
                    yield return HandleResult.Stop;
                }

                yield return null;

                Thread.Sleep(50);
            }
        }
    }
}
