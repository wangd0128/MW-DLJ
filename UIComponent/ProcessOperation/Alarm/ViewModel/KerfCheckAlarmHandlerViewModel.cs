using Maxwell.SemiFramework.Data.DirectView;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.ProcessData;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// 刀痕检测异常处理界面
    /// </summary>
    public class KerfCheckAlarmHandlerViewModel : Screen, IPage
    {
        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "KerfCheckAlarmHandler";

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

        private ProcessTempData _processTempData;

        /// <summary>
        /// initialize function
        /// </summary>
        public KerfCheckAlarmHandlerViewModel()
        {
            _processTempData = IoC.Get<ProcessTempData>();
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

                    if (!SDCManager.Instance.ProcessEnter.TurnToCHAngle())
                    {
                        return;
                    }

                    if (_alarmVMContent != null)
                    {
                        _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Retry);

                        _alarmVMContent.ManualResetEvent.Set();

                        var processTempData = IoC.Get<ProcessTempData>();

                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
                            {
                                RouterHelper.Jump(RouterHelper.AutoCutStart);
                            }
                            else
                            {
                                RouterHelper.Jump(RouterHelper.CutStatus);
                            }
                        });
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    PageEnable = true;
                }
            });
        }

        /// <summary>
        /// 刀痕检测参数
        /// </summary>
        public void EditKerfCheckDataAction()
        {
            //弹出暂停界面中F4界面
            RouterHelper.Jump(RouterHelper.CutPause, _alarmVMContent);
        }

        /// <summary>
        /// 暂停校正
        /// </summary>
        public void PauseAdjustAction()
        {
            //弹出暂停界面 传递当前刀痕检测模式
            MainAxis selectedMainAxis = MainAxis.Z1;

            if (_processTempData.OnKerfCheckStepEvent.WaitOne(10, out EKerfCheckType kerfCheckType))
            {
                if (kerfCheckType == EKerfCheckType.Z1 || kerfCheckType == EKerfCheckType.Z1Target)
                {
                    selectedMainAxis = MainAxis.Z1;
                }
                else if (kerfCheckType == EKerfCheckType.Z2ShortCut || kerfCheckType == EKerfCheckType.Z2 || kerfCheckType == EKerfCheckType.Z2Target)
                {
                    selectedMainAxis = MainAxis.Z2;
                }
            }
            IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
            RouterHelper.Jump(RouterHelper.CutPause, _alarmVMContent, selectedMainAxis);
        }

        /// <summary>
        /// 切割继续实行
        /// </summary>
        public void ContinueAction()
        {
            Task.Run(() =>
            {
                try
                {
                    PageEnable = false;

                    if (!SDCManager.Instance.ProcessEnter.TurnToCHAngle())
                    {
                        return;
                    }

                    if (_alarmVMContent != null)
                    {
                        _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Skip);

                        _alarmVMContent.ManualResetEvent.Set();

                        var processTempData = IoC.Get<ProcessTempData>();

                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
                            {
                                RouterHelper.Jump(RouterHelper.AutoCutStart);
                            }
                            else
                            {
                                RouterHelper.Jump(RouterHelper.CutStatus);
                            }
                        });
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    PageEnable = true;
                }
            });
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
