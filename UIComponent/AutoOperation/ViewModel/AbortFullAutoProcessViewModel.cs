using MaxwellControl.Language;
using MaxwellFramework.Common;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.ProcessData;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.AutoOperation.ViewModel
{
    /// <summary>
    /// 退出全自动加工
    /// </summary>
    public class AbortFullAutoProcessViewModel : Screen, IPage
    {
        #region Fields

        private SDCManager _sdcManager = null;

        /// <summary>
        /// 终止全自动执行中
        /// </summary>
        private bool _abortAutoRun = false;

        /// <summary>
        /// 进入界面后第一次点击切割终止
        /// </summary>
        private bool _firstClickCutStop = true;

        /// <summary>
        /// 源界面名
        /// </summary>
        private string _sourcePageName = string.Empty;

        /// <summary>
        /// 确认进行过切割停止操作标志位
        /// </summary>
        private bool _isCutStop = false;

        private ProcessTempData _processTempData = null;

        /// <summary>
        /// 停止流程处理标识
        /// </summary>
        private bool _isStopProcessHanding = false;

        /// <summary>
        /// 报警处理
        /// </summary>
        private AlarmVMContent _alarmVMContent = null;
        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "AbortFullAutoProcessView";

        #endregion

        #region Initialize Function

        /// <summary>
        /// initialize function
        /// </summary>
        public AbortFullAutoProcessViewModel()
        {
            _sdcManager = SDCManager.Instance;

            _processTempData = IoC.Get<ProcessTempData>();
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            _firstClickCutStop = true;

            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 全自动终止
        /// 执行完当前片，流程中止（如果当前片处于上料流程直接中止）
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnAbortProcessClick(object sender, RoutedEventArgs e)
        {
            _sdcManager.DeviceManager.PLCControler.StopAuto();

            if (_abortAutoRun)
            {
                LogService.LogShowString("全自动终止运行中，请稍后！");
                return;
            }

            Task.Run(() =>
            {
                try
                {
                    _abortAutoRun = true;

                    if (!_sdcManager.ProcessEnter.StopAutoProcess())
                    {
                        LogService.LogShowString("执行全自动终止失败！");
                    }
                    else
                    {
                        //Eap下发停机指令，当前片切割完成异常退出！
                        //终止全自动成功后设置标识 切割完成后直接跳转至终止流程 若当前已在切割流程中则需要将当前片切割完成标识置位
                        _processTempData.IsSkipUnloadStep = true;
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    _abortAutoRun = false;
                }
            });
        }

        /// <summary>
        /// 切割终止
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnCutStopClick(object sender, RoutedEventArgs e)
        {
            //强制进行流程终止防止流程异常
            if (_isStopProcessHanding)
            {
                AlarmManager.Instance.TerminateAlarmHandle();
            }

            if (_isCutStop)
                return;

            TaskHelper.TaskRunWithoutToken("CutStop", () =>
            {
                _isCutStop = true;

                if (_abortAutoRun && _sdcManager.DeviceManager.PLCControler.IsOnAutoRunning())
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

                    if (_sdcManager.ProcessEnter.State == Models.EnumType.ProcessState.Running)
                    {
                        LogService.LogShowString("当前切割部仍在运行中，无法终止");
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
                        if (_alarmVMContent != null)
                        {
                            if (_alarmVMContent.AlarmType == Models.EAlarmType.SharpenBladeBrokenAlarm)
                            {
                                _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Stop);
                                _alarmVMContent.ManualResetEvent.Set();

                                return;
                            }

                            if (_alarmVMContent.AlarmType == Models.EAlarmType.SamplingCardAutoOffline)
                            {
                                SDCManager.Instance.DeviceManager.BBDControler.ResetSamplingCardOffline();

                                _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Stop);
                                _alarmVMContent.ManualResetEvent.Set();
                            }
                        }

                        //强制终止当前的报警处理行为 防止终止流程卡顿
                        AlarmManager.Instance.TerminateAlarmHandle();

                        if (_sdcManager.ProcessEnter.State != Models.EnumType.ProcessState.Stop)
                        {
                            try
                            {
                                _isStopProcessHanding = true;

                                _sdcManager.ProcessEnter.Stop();
                            }
                            catch(Exception ex)
                            {
                                LogService.LogShowString(ex.Message);
                            }
                            finally
                            {
                                _isStopProcessHanding = false;
                            }

                        }

                        _processTempData.ResetKerfOffset();

                        LogService.LogShowString("切割已终止！");
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
            },
            () =>
            {
                _isCutStop = false;
            });
        }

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
        /// 返回
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnGoBack(object sender, RoutedEventArgs e)
        {
            //若当前已为停止状态 则切换至启动待机界面
            var cutHelper = IoC.Get<CutHelper>();

            if (_sdcManager.ProcessEnter.State == Models.EnumType.ProcessState.Stop)
            {
                if (cutHelper.CutPosData.ProcessOpType == Models.EnumType.ProcessOpType.SingleCut)
                {
                    RouterHelper.Jump(RouterHelper.AutoCut);
                }
                else if (cutHelper.CutPosData.ProcessOpType == Models.EnumType.ProcessOpType.ManualCut)
                {
                    RouterHelper.Jump(RouterHelper.SemiAutoCut);
                }
                else
                {
                    RouterHelper.Jump(RouterHelper.FullAutoCut);
                }
            }
            else
            {
                RouterHelper.Jump(_sourcePageName);
            }
        }

        /// <summary>
        /// 界面切入时传入名字
        /// </summary>
        /// <param name="args">传入参数</param>
        public void BeforePush(params object[] args)
        {
            if (args != null && args.Length > 0)
            {
                _sourcePageName = args[0].ToString();
            }

            if (args != null && args.Length > 1)
            {
                _alarmVMContent = args[1] as AlarmVMContent;
            }
            else
            {
                _alarmVMContent = null;
            }
        }

        #endregion

        #region Private Function

        #endregion

        #region Destruct Function





        #endregion
    }
}
