using MwFramework.ManagerService;
using MwFramework.Procedure;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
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
    /// 下料完成重置信号
    /// </summary>
    [Inject("UnloadDoneResetSignal")]
    public class UnloadDoneResetSignalAction : SimpEnumProcedure
    {
        private DeviceManager _devcieManager;

        private AlarmManager _alarmManager;

        private ProcessTempData _processTempData;

        private CimService _cimService;

        public UnloadDoneResetSignalAction()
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
            foreach (HandleResult processHandle in ResetUnloadDoneSignal())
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
        /// 下料完成重置信号
        /// </summary>
        /// <returns>重置结果</returns>
        private IEnumerable<HandleResult> ResetUnloadDoneSignal()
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

                //复位异常料片标识后需将跳刀标识同步进行复位
                _processTempData.SetSkipCutlineStatus(false);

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
                // 单片上料完成给cim发送id和当前片在料盒中的层数

                // 料盒中的层数 等于当前加工第几片产品+开始的层数
                int matchIndex= _devcieManager.CassetteControl.CassetteFloorStatusCollection.FindLastIndex(w => w == FloorStatus.下料吸盘);
                //foreach (var item in _devcieManager.CassetteControl.CassetteFloorStatusCollection)
                //{
                //    LogService.LogDebugInfo($"结束{Environment.NewLine}-{item.ToString()}");
                //}
              
                int slotID = matchIndex + 1;
                var prgInfo = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;
                string CarrierID = prgInfo.RecipeName;
                _cimService.SlotStatusReport(Maxwell.CIM.JsonSocketData.eStatus.End, CarrierID, slotID.ToString());

                yield return HandleResult.Continue;
            }
        }
    }
}
