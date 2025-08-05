using MaxwellFramework.Core.Common;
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
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// UV相关报警异常处理
    /// </summary>
    public class UVAlarmHandlerViewModel : Screen, IPage
    {
        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "UVAlarmHandler";

        private AlarmVMContent _alarmVMContent;

        /// <summary>
        /// initialize function
        /// </summary>
        public UVAlarmHandlerViewModel()
        {
        }

        /// <summary>
        /// 重试UV照射
        /// </summary>
        public void RetryAction()
        {
            try
            {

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
        /// 跳过UV照射
        /// </summary>
        public void SkipUVAction()
        {
            
        }

        /// <summary>
        /// 全自动操作中止
        /// </summary>
        public void AbortFullAutoAction()
        {

        }

        /// <summary>
        /// 移除异常料片
        /// </summary>
        public void RemoveWaferAction()
        {
            try
            {
                

                _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Skip);
                _alarmVMContent.ManualResetEvent.Set();

                //var processTempData = IoC.Get<ProcessTempData>();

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
