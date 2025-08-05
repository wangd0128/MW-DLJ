using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// 终止全自动
    /// </summary>
    public class ExitPorcessViewModel : Screen, IPage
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
        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "ExitPorcessView";
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public ExitPorcessViewModel()
        {
            _sdcManager = SDCManager.Instance;
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void LoadView(object sender, RoutedEventArgs e)
        {
            _firstClickCutStop = true;
        }

        /// <summary>
        /// 全自动终止
        /// 执行完当前片，流程中止（如果当前片处于上料流程直接中止）
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnAbortProcessClick(object sender, RoutedEventArgs e)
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
        public void BtnCutStopClick(object sender, RoutedEventArgs e)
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
                    _sdcManager.ProcessEnter.Stop();
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 返回
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnGoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.GoBack();
        }
        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion
    }
}
