using MaxwellFramework.Core.Interfaces;
using MwFramework.Procedure;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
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
    /// 上料完成信号复位
    /// </summary>
    [Inject("LoadDoneResetSignal")]
    public class LoadDoneResetSignalAction : SimpEnumProcedure
    {
        private DeviceManager _devcieManager;

        private AlarmManager _alarmManager;

        private CimService _cimService;

        public LoadDoneResetSignalAction()
        {
            _devcieManager = SDCManager.Instance.DeviceManager;
            _alarmManager = SDCManager.Instance.AlarmManager;
            _cimService = IoC.Get<CimService>();
        }

        /// <summary>
        /// 执行体
        /// </summary>
        /// <returns>返回节点</returns>
        protected override IEnumerable ExecuteEnumerable()
        {
            foreach (HandleResult processHandle in ResetLoadDoneSignal())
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
        /// 上料完成信号复位
        /// </summary>
        /// <returns>复位结果</returns>
        private IEnumerable<HandleResult> ResetLoadDoneSignal()
        {
            while (true)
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

                    continue;
                }

                LogService.LogDebugInfo("重置请求上料信号成功");

                //上料后重置异常料片标志
                _devcieManager.PLCControler.ResetCurrentWaferAbnormal();

                if (!_devcieManager.PLCControler.SetStageInCut(true))
                {
                    LogService.LogDebugInfo("设置载台切割中信号失败");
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

                LogService.LogDebugInfo("设置载台切割中信号成功");

                var cutHelper = SDCManager.Instance.CutHelper;
                cutHelper.CutPosData.CurrentProductId++;

                // 单片上料完成给cim发送id和当前片在料盒中的层数

                // 料盒中的层数 等于当前加工第几片产品+开始的层数
                int matchIndex = _devcieManager.CassetteControl.CassetteFloorStatusCollection.FindLastIndex(w => w == FloorStatus.切割对位中);
                int slotID = matchIndex+1;
                //foreach (var item in _devcieManager.CassetteControl.CassetteFloorStatusCollection)
                //{
                //    LogService.LogDebugInfo($"开始{Environment.NewLine}-{item.ToString()}");
                //}
                var prgInfo = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;
                string CarrierID = prgInfo.RecipeName;
               _cimService.SlotStatusReport(Maxwell.CIM.JsonSocketData.eStatus.Start, CarrierID, slotID.ToString());
                yield return HandleResult.Continue;
            }
        }
    }
}
