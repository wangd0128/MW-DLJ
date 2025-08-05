using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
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

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// 自动测高异常处理界面
    /// </summary>
    public class HeightGaugeAlarmHandlerViewModel : Screen, IPage
    {
        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "HeightGaugeAlarmHandler";

        private bool _pageEnable = true;

        /// <summary>
        /// 页面使能
        /// </summary>
        public bool PageEnable
        {
            get => _pageEnable;
            set
            {
                _pageEnable = value;
                NotifyOfPropertyChange(nameof(PageEnable));
            }
        }

        private AlarmVMContent _alarmVMContent;

        /// <summary>
        /// initialize function
        /// </summary>
        public HeightGaugeAlarmHandlerViewModel()
        {
        }

        /// <summary>
        /// 重试
        /// </summary>
        public void RetryAction()
        {
            Task.Run(() =>
            {
                try
                {
                    PageEnable = false;

                    if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                    {
                        SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                    }

                    if (!SDCManager.Instance.ProcessEnter.TurnToCHAngle())
                    {
                        return;
                    }

                    //SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter.Item.Z1BladeInfoItem.EnalboeNcsOp = true;

                    Thread.Sleep(100);

                    //继续上位机加工流程
                    SDCManager.Instance.ProcessEnter.ContinueProcess(true);

                    _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Retry);
                    _alarmVMContent.ManualResetEvent.Set();

                    var processTempData = IoC.Get<ProcessTempData>();

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
                        {
                            RouterHelper.Jump(RouterHelper.AutoCutStart);
                        }
                        else if(processTempData.OperationType == Models.EnumType.ProcessOpType.Sharpen)
                        {
                            RouterHelper.Jump(RouterHelper.SharpenStart);
                        }
                        else
                        {
                            RouterHelper.Jump(RouterHelper.CutStatus);
                        }
                    });
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex, true);
                }
                finally
                {
                    PageEnable = true;
                }
            });
        }

        /// <summary>
        /// 全自动操作中止
        /// </summary>
        public void AbortFullAutoAction()
        {
            RouterHelper.Jump(RouterHelper.AbortFullAuto, RouterHelper.HeightGaugeError, _alarmVMContent);

            //_alarmVMContent.HandleCallBack?.Invoke(HandleResult.Stop);
            //_alarmVMContent.ManualResetEvent.Set();

            //var processTempData = IoC.Get<ProcessTempData>();

            //if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
            //{
            //    RouterHelper.Jump(RouterHelper.AutoCutStart);
            //}
            //else if (processTempData.OperationType == Models.EnumType.ProcessOpType.SingleCut)
            //{
            //    RouterHelper.Jump(RouterHelper.AutoCut);
            //}
            //else if (processTempData.OperationType == Models.EnumType.ProcessOpType.ManualCut)
            //{
            //    RouterHelper.Jump(RouterHelper.SemiAutoCut);
            //}
        }

        /// <summary>
        /// 免除自动测高
        /// </summary>
        public void SkipAutoHeightGaugeAction()
        {
            try
            {
                if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                {
                    SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                }

                if (!SDCManager.Instance.ProcessEnter.TurnToCHAngle())
                {
                    return;
                }

                //SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter.Item.Z1BladeInfoItem.EnalboeNcsOp = true;

                Thread.Sleep(100);

                //继续上位机加工流程
                SDCManager.Instance.ProcessEnter.ContinueProcess(true);

                _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Skip);
                _alarmVMContent.ManualResetEvent.Set();

                var processTempData = IoC.Get<ProcessTempData>();

                if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
                {
                    RouterHelper.Jump(RouterHelper.AutoCutStart);
                }
                else if (processTempData.OperationType == Models.EnumType.ProcessOpType.Sharpen)
                {
                    RouterHelper.Jump(RouterHelper.SharpenStart);
                }
                else
                {
                    RouterHelper.Jump(RouterHelper.CutStatus);
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        /// <summary>
        /// 刀片情报显示
        /// </summary>
        public void ShowBladeInfoAction()
        {
            RouterHelper.Jump(RouterHelper.BladeInfo, RouterHelper.AutoAltimetryHandler, _alarmVMContent);
        }

        /// <summary>
        /// NCS清洁
        /// </summary>
        public void NCSCleanAction()
        {
            if (!DeviceManager.Instance.PLCControler.IsCutSafeState(true))
            {
                LogService.LogShowString("切割安全门打开，请关闭后重试!");
                return;
            }

            if (!DeviceManager.Instance.PLCControler.IsLoadDoorClosed())
            {
                LogService.LogShowString("上料门打开，请关闭后重试!");
                return;
            }
            RouterHelper.Jump(RouterHelper.NCSClean, RouterHelper.AutoAltimetryHandler, _alarmVMContent);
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
