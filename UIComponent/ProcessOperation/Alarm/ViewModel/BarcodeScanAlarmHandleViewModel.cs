using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using Stylet;
using System;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// 扫码报警处理
    /// </summary>
    public class BarcodeScanAlarmHandleViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "BarcodeScanAlarmHandler";

        /// <summary>
        /// 绑定的条码
        /// </summary>
        public string Barcode { get; set; } = "";

        private AlarmVMContent _alarmVMContent;

        /// <summary>
        /// 重试
        /// </summary>
        public void RetryAction()
        {
            if (_alarmVMContent != null)
            {
                _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Retry);

                _alarmVMContent.ManualResetEvent.Set();

                RouterHelper.Jump(RouterHelper.AutoCutStart);
            }
        }

        /// <summary>
        /// 退回料盒
        /// </summary>
        public void ReturnAction()
        {
            if (_alarmVMContent != null)
            {
                _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Default);
                _alarmVMContent.ManualResetEvent.Set();
                RouterHelper.Jump(RouterHelper.AutoCutStart);
            }
        }

        /// <summary>
        /// 手动输入
        /// </summary>
        public void ManualInputAction()
        {
            if (_alarmVMContent != null && !string.IsNullOrEmpty(Barcode))
            {
                SDCManager.Instance.ProcessData.BarcodeString = this.Barcode;
                _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Manual);
                _alarmVMContent.ManualResetEvent.Set();
                RouterHelper.Jump(RouterHelper.AutoCutStart);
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

            Barcode = "";
            NotifyOfPropertyChange(nameof(Barcode));
            _alarmVMContent = args[0] as AlarmVMContent;
        }
    }
}