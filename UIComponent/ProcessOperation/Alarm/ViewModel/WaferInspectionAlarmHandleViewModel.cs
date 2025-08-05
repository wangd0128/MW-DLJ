using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.ProcessData;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// 料检报警界面
    /// </summary>
    public class WaferInspectionAlarmHandleViewModel : Screen, IPage
    {
        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "WaferInspectionAlarmHandle";


        private AlarmVMContent _alarmVMContent;

        /// <summary>
        /// 返还料片并继续全自动加工
        /// </summary>
        public void ContinueAction()
        {
            if (_alarmVMContent != null)
            {
                SDCManager.Instance.DeviceManager.PLCControler.SetWaferInspectionDone();

                _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Continue);

                _alarmVMContent.ManualResetEvent.Set();

                if (!SDCManager.Instance.DeviceManager.PLCControler.IsSystemInitialized())
                {
                    LogService.LogShowString("设备需要进行初始化");
                    return;
                }

                //判断当前设备是否处于软急停状态
                if (SDCManager.Instance.AlarmManager.IsInEMO)
                {
                    LogService.LogShowString("急停中");
                    return;
                }

                var processTempData = IoC.Get<ProcessTempData>();

                //if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
                //{
                //    RouterHelper.Jump(RouterHelper.AutoCutStart);
                //}
                //else
                //{
                //    RouterHelper.Jump(RouterHelper.CutStatus);
                //}
                if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Stop)
                {
                    RouterHelper.Jump(RouterHelper.FullAutoCut);
                }
                else
                {
                    RouterHelper.GoBack();
                }
            }
        }

        /// <summary>
        /// 界面弹出时触发
        /// </summary>
        /// <param name="args">弹出界面时传入信息</param>
        public void BeforePush(params object[] args)
        {
            if (args == null || args.Length == 0)
            {
                throw new Exception("报警信息未传入");
            }

            _alarmVMContent = args[0] as AlarmVMContent;
        }
    }
}
