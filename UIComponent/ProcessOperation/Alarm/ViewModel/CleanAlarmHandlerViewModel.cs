using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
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
    /// 清洗相关报警
    /// </summary>
    public class CleanAlarmHandlerViewModel : Screen, IPage
    {
        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "CleanAlarmHandler";


        /// <summary>
        /// 报警上下文
        /// </summary>
        public AlarmVMContent Content
        {
            get => _content;
            set
            {
                _content = value;
                NotifyOfPropertyChange(nameof(Content));
            }
        }

        private AlarmVMContent _content;

        /// <summary>
        /// Initialize Function
        /// </summary>
        public CleanAlarmHandlerViewModel()
        {
        }

        /// <summary>
        /// 重试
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

                _content.HandleCallBack?.Invoke(HandleResult.Retry);
                _content.ManualResetEvent.Set();

                // RouterHelper.Jump(RouterHelper.AutoCutStart);
                RouterHelper.GoBack();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        /// <summary>
        /// 取出加工物后继续清洗
        /// </summary>
        public void RemoveWaferAction()
        {
            try
            {
                //TODO:这个应该从plc哪里直接获取结果
                if (SDCManager.Instance.DeviceManager.PLCControler.GetSTWorkVacumnValue() <= SDCManager.Instance.ParamterManager.Parameter.PressureThresholdParam.Item.STWorkVacuumLowerLimit)
                {
                    LogService.LogShowString("请取走清洗盘上物料！");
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

                _content.HandleCallBack?.Invoke(HandleResult.Skip);
                _content.ManualResetEvent.Set();

                //RouterHelper.Jump(RouterHelper.AutoCutStart);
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
        /// 卸片
        /// </summary>
        public void UnloadWaferAction()
        {

        }

        /// <summary>
        /// 卸片并终止全自动
        /// </summary>
        public void AbortFullAutoAction()
        {

        }

        /// <summary>
        /// 页面转入
        /// </summary>
        /// <param name="args">传入参数</param>
        public void BeforePush(params object[] args)
        {
            if (args.Length > 0)
            {
                Content = args[0] as AlarmVMContent;
            }
        }
    }
}
