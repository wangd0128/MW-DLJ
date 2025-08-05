using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Alarm;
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
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// 搬运报警处理
    /// </summary>
    public class TransportAlarmHanderViewModel : Screen, IPage
    {
        #region Fields

        private SDCManager _sdcManager = null;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get => "TransportAlarmHander"; }

        private AlarmVMContent _content;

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
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public TransportAlarmHanderViewModel()
        {
            _sdcManager = SDCManager.Instance;
        }
        #endregion

        #region Public Function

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

        /// <summary>
        /// 重试
        /// </summary>
        /// <param name="sender">ui</param>
        /// <param name="e">参数</param>
        public void RetryClick(object sender, RoutedEventArgs e)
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
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 移除异常片
        /// </summary>
        public void RemoveWaferClick()
        {
            try
            {
                if (_sdcManager.DeviceManager.PLCControler.IsAlignAreaHasWafer())
                {
                    LogService.LogShowString("请取出导轨上物料！");
                    return;
                }

                if (_sdcManager.DeviceManager.PLCControler.GetLowerArmVacumnValue() <= _sdcManager.ParamterManager.Parameter.PressureThresholdParam.Item.LowerArmVacuumLowerLimit)
                {
                    LogService.LogShowString("请取出下料盘上物料！");
                    return;
                }

                if (_sdcManager.DeviceManager.PLCControler.GetSTWorkVacumnValue() <= _sdcManager.ParamterManager.Parameter.PressureThresholdParam.Item.STWorkVacuumLowerLimit)
                {
                    LogService.LogShowString("清洗盘上有料，请初始化！");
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
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 预先对准实行(此功能暂不实现)
        /// </summary>
        public void PreAlignAction()
        {

        }

        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion

    }
}
