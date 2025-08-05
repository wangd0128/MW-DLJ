using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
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
    /// 磨刀报警处理Vm
    /// </summary>
    public class SharpenAlarmHandleViewModel : Screen, IPage
    {
        /// <summary>
        /// initialize function
        /// </summary>
        public SharpenAlarmHandleViewModel()
        {
            _sdcManager = SDCManager.Instance;
        }

        #region Private Fields

        /// <summary>
        /// 总管理器
        /// </summary>
        private SDCManager _sdcManager;

        /// <summary>
        /// 全自动流程退出中
        /// </summary>
        private bool _abortAutoRun;

        /// <summary>
        /// 切割中止第一次点击
        /// </summary>
        private bool _firstClickCutStop = true;

        /// <summary>
        /// 流程数据
        /// </summary>
        private ProcessTempData _processTempData;

        /// <summary>
        /// 报警数据传递类
        /// </summary>
        private AlarmVMContent _alarmVMContent;
        #endregion

        #region Public Properties

        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "SharpenAlarmHandle";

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

        #endregion

        #region Private Methods

        /// <summary>
        /// 获取流程数据
        /// </summary>
        /// <returns></returns>
        private ProcessTempData GetProcessTempData()
        {
            if (_processTempData == null)
            {
                _processTempData = IoC.Get<ProcessTempData>();
            }

            return _processTempData;
        }

        /// <summary>
        /// 界面返回,true返回状态界面,false返回开始界面
        /// </summary>
        /// <param name="isProcessRunning">返回切割前/中界面</param>
        private void GoBack(bool isProcessRunning)
        {
            if (isProcessRunning)
            {
                if (GetProcessTempData().OperationType == ProcessOpType.SingleCut)
                {
                    RouterHelper.Jump(RouterHelper.CutStatus);
                }
                else if (GetProcessTempData().OperationType == ProcessOpType.ManualCut)
                {
                    RouterHelper.Jump(RouterHelper.CutStatus);
                }
                else
                {
                    //跳转至全自动运行界面
                    RouterHelper.Jump(RouterHelper.AutoCutStart);
                }
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// 界面加载
        /// </summary>
        public void ViewLoad()
        {
            _firstClickCutStop = true;
        }

        /// <summary>
        /// 全自动中止
        /// </summary>
        public void BtnProcessAbort()
        {
            if (_abortAutoRun)
            {
                LogService.LogShowString("全自动终止运行中，请稍后！");
                return;
            }

            try
            {
                TaskHelper.TaskRunWithoutToken("StopAutoProcess",() =>
                {
                    _abortAutoRun = true;
                    if (!_sdcManager.ProcessEnter.StopAutoProcess())
                    {
                        LogService.LogShowString("执行全自动终止失败！");
                    }
                }, () =>
                {
                    _abortAutoRun = false;
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 切割终止
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnCutStopClick()
        {
            TaskHelper.TaskRunWithoutToken("CutStop",() =>
            {
                if (_abortAutoRun)
                {
                    LogService.LogShowString("全自动终止运行中，请稍后！");
                    return;
                }

                try
                {
                    if (_sdcManager.DeviceManager.PLCControler.IsOnAutoRunning())
                    {
                        LogService.LogShowString("请先执行全自动终止！");
                        return;
                    }

                    if (_firstClickCutStop)
                    {
                        LogService.LogShowString("物料未完成加工，请确认是否中止切割！");
                        _firstClickCutStop = false;
                        return;
                    }
                    else
                    {
                        //强制终止当前的报警处理行为 防止终止流程卡顿
                        AlarmManager.Instance.TerminateAlarmHandle();

                        if (_sdcManager.ProcessEnter.State != Models.EnumType.ProcessState.Stop)
                        {
                            _sdcManager.ProcessEnter.Stop();
                        }

                        GoBack(false);
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
            });
        }

        /// <summary>
        /// 继续切割
        /// </summary>
        public void BtnContinue()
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
                        _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Continue);

                        _alarmVMContent.ManualResetEvent.Set();

                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            GoBack(true);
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
        /// 跳转磨刀板切割界面
        /// </summary>
        public void SharpeningTableReplaceCmd()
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
            RouterHelper.Jump(RouterHelper.SharpenTableReplace, Name, _alarmVMContent);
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
        #endregion
    }
}
