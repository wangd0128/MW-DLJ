using MaxwellFramework.Common;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.Common;
using MXSDC2023.Device;
using MXSDC2023.Models.Alarm;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MXSDC2023.BLL;
using MaxWellData;
using MwFramework.AlarmManager.Interface;
using System.Windows;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.BLL.Alarm;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// 上料吸盘流程启动失败异常处理界面
    /// </summary>
    public class LoadBeforeAlarmHandlerViewModel : Screen, IPage
    {
        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "LoadBeforeAlarmHandler";

        private AlarmVMContent _alarmVMContent;

        /// <summary>
        /// initialize function
        /// </summary>
        public LoadBeforeAlarmHandlerViewModel()
        {
        }

        /// <summary>
        /// 重试
        /// </summary>
        public void RetryAction()
        {
            try
            {
                //判断是否可以重试解决
                if (IoC.Get<ErrorRecoveryMonitor>().IsCannotRetryAlarm)
                {
                    LogService.LogShowString("重试无效，请取出加工物后继续作业");
                    return;
                }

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

                _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Retry);
                _alarmVMContent.ManualResetEvent.Set();

                var processTempData = IoC.Get<ProcessTempData>();

                //if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
                //{
                //    RouterHelper.Jump(RouterHelper.AutoCutStart);
                //}
                //else
                //{
                //    RouterHelper.Jump(RouterHelper.ManualOperationHome);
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
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        /// <summary>
        /// 移出异常片
        /// </summary>
        public void RemoveWaferAction()
        {
            try
            {
                if (SDCManager.Instance.DeviceManager.PLCControler.IsAlignAreaHasWafer())
                {
                    LogService.LogShowString("请取出导轨上物料！");
                    return;
                }

                if (SDCManager.Instance.DeviceManager.PLCControler.GetLoadTableVacuumValue() <= SDCManager.Instance.ParamterManager.Parameter.PressureThresholdParam.Item.UpperArmVacuumLowerLimit)
                {
                    LogService.LogShowString("请取出上料吸盘上物料！");
                    return;
                }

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

                _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Skip);
                _alarmVMContent.ManualResetEvent.Set();

                var processTempData = IoC.Get<ProcessTempData>();

                //if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
                //{
                //    RouterHelper.Jump(RouterHelper.AutoCutStart);
                //}
                //else
                //{
                //    RouterHelper.Jump(RouterHelper.ManualOperationHome);
                //}
                RouterHelper.GoBack();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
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
