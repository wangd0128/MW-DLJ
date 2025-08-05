using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.AlarmManager;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.AutoOperation.ViewModel;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ManualOperation.ViewModel
{
    /// <summary>
    /// 自动对准
    /// </summary>
    public class AutoAlignVisionViewModel : Screen, IPage
    {
        #region Properties

        /// <summary>
        /// 界面名
        /// </summary>
        public string Name { get; set; } = "AutoAlignVisionView";

        /// <summary>
        /// 图像结果显示
        /// </summary>
        [Inject]
        public VisionPanelViewModel VisionPanelViewModel { get; set; }

        /// <summary>
        /// 加工数据
        /// </summary>
        public ProcessTempData ProcessTempData { get; private set; }

        #endregion

        #region fields

        /// <summary>
        /// 业务逻辑管理类
        /// </summary>
        private SDCManager _sdcManager;

        /// <summary>
        /// 切入界面
        /// </summary>
        private string _enterPage;

        /// <summary>
        /// 额外上下文
        /// </summary>
        private object _context;

        private bool _isProcessHandling = false;

        #endregion

        #region initialize function

        /// <summary>
        /// initialize function
        /// </summary>
        public AutoAlignVisionViewModel()
        {
            _sdcManager = SDCManager.Instance;
            ProcessTempData = _sdcManager.ProcessData;
        }

        #endregion

        #region public function

        /// <summary>
        /// 控制全自动流程继续/暂停
        /// </summary>
        public void ProcessControlAction()
        {
            TaskHelper.TaskRunWithoutToken("ProcessControlAction", () =>
            {
                ProcessControlFunc();
            });
        }

        /// <summary>
        /// 返回至前一界面
        /// </summary>
        public void GoBack()
        {
            if (ProcessTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
            {
                if (_sdcManager.ProcessAlignMotion.State == Models.EnumType.ProcessState.Pause)
                {
                    if (_sdcManager.ProcessAlignMotion.Stop())
                    {
                        RouterHelper.Jump(_enterPage, _context);

                        return;
                    }
                }

                if (_sdcManager.ProcessAlignMotion.State != Models.EnumType.ProcessState.Stop)
                {
                    return;
                }
            }
            else if (ProcessTempData.OperationType == Models.EnumType.ProcessOpType.AlignVertify)
            {
                if (_sdcManager.ProcessAlignMotion.State == Models.EnumType.ProcessState.Pause)
                {
                    if (_sdcManager.ProcessAlignMotion.Stop())
                    {
                        RouterHelper.Jump(_enterPage, _context);

                        return;
                    }
                }

                if (_sdcManager.ProcessAlignMotion.State != Models.EnumType.ProcessState.Stop)
                {
                    return;
                }
            }
            else
            {
                //当前为软急停导致的设备暂停则需强制终止
                if (_sdcManager.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                {
                    LogService.LogShowString("强制终止流程");

                    if (_sdcManager.ProcessEnter.Stop())
                    {
                        return;
                    }
                }

                if (_sdcManager.ProcessEnter.State != Models.EnumType.ProcessState.Stop)
                {
                    return;
                }
            }

            RouterHelper.Jump(_enterPage, _context);

            //if (_enterPage == string.Empty || _enterPage == null)
            //{
            //    RouterHelper.GoBack();
            //}
            //else
            //{
            //    RouterHelper.Jump(_enterPage, _context);
            //}
        }

        /// <summary>
        /// 页面导航处理
        /// </summary>
        /// <param name="args">参数组</param>
        public void BeforePush(params object[] args)
        {
            if (args != null && args.Length > 0)
            {
                _enterPage = args[0].ToString();
            }
            
            if (args != null && args.Length > 1 && args[1] is bool isClear)
            {
                VisionPanelViewModel.IsClear = isClear;
            }

            if (args != null && args.Length > 2)
            {
                _context = args[2];
            }
            else
            {
                _context = null;
            }

            VisionPanelViewModel.ClearImage();
        }

        #endregion

        #region private function

        protected override void OnViewLoaded()
        {

            base.OnViewLoaded();
        }

        /// <summary>
        /// 继续/暂停操作
        /// </summary>
        private void ProcessControlFunc()
        {
            if (_isProcessHandling)
                return;

            try
            {
                _isProcessHandling = true;

                //设备只要存在报警未处理则无法进行暂停继续流程动作
                var alarmManager = IoC.Get<IAlarmManager>();

                if (_sdcManager.DeviceManager.PLCControler.IsAlarm() || alarmManager.UnresolvedAlarms.Count > 0)
                {
                    LogService.LogShowString("设备存在报警，请处理完报警后进行操作");
                    return;
                }

                if (_sdcManager.ProcessEnter.State == Models.EnumType.ProcessState.Running)
                {
                    LogService.LogShowString("自动对准暂停中，请完成对准");

                    _sdcManager.ProcessEnter.LogicalPause();

                    _sdcManager.ProcessData.LogPauseTime(true);
                }
                else if (_sdcManager.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                {
                    if (!_sdcManager.ProcessEnter.AlignContinue())
                    {
                        return;
                    }

                    LogService.LogShowString("自动对准恢复");

                    _sdcManager.ProcessData.LogPauseTime(false);
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                _isProcessHandling = false;
            }
        }

        #endregion
    }
}
