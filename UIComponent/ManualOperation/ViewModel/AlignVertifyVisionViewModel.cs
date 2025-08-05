using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using MaxwellFramework.Core.Interfaces;
using MwFramework.AlarmManager;
using MwFramework.Controls.UIControl;
using MwFramework.Device;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.SemiFramework;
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
    /// 目标识别验证
    /// </summary>
    public class AlignVertifyVisionViewModel : Screen, IPage
    {
        #region Properties

        /// <summary>
        /// 界面名
        /// </summary>
        public string Name { get; set; } = "AlignVertifyVision";

        /// <summary>
        /// 图像结果显示
        /// </summary>
        [Inject]
        public VisionPanelViewModel VisionPanelViewModel { get; set; }

        /// <summary>
        /// 加工数据
        /// </summary>
        public ProcessTempData ProcessTempData { get; private set; }

        private bool _isPageEnable = true;

        /// <summary>
        /// 界面可操作
        /// </summary>
        public bool IsPageEnable
        {
            get => _isPageEnable;
            set
            {
                if (_isPageEnable != value)
                {
                    _isPageEnable = value;
                    OnPropertyChanged(nameof(IsPageEnable));
                }
            }
        }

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
        public AlignVertifyVisionViewModel()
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
            else if(_sdcManager.ProcessAlignMotion.State != Models.EnumType.ProcessState.Stop)
            {
                if (_sdcManager.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                {
                    if (_sdcManager.ProcessEnter.Stop())
                    {
                        RouterHelper.Jump(_enterPage, _context);

                        return;
                    }
                }

                if (_sdcManager.ProcessEnter.State != Models.EnumType.ProcessState.Stop)
                {
                    return;
                }
            }

            if (ProcessTempData.IsAlignDone)
            {
                TaskHelper.TaskRunWithoutToken("MoveToCenterCutline", () =>
                {
                    try
                    {
                        LogService.LogShowString($"移动至首刀切割位置...");

                        IsPageEnable = false;

                        IAxis xAxis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
                        IAxis y1Axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);
                        IAxis z1Axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Z_1);
                        IAxis thetaAxis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Theta);

                        var cutHelper = IoC.Get<CutHelper>();
                        var cutAlignData = cutHelper.CutPosData.ChannelAlignDataList.Find(w => w.ChannelType == EChannelType.CH1);

                        double culineX = cutAlignData.FirstCutlineX;
                        double culineY = cutAlignData.FirstCutlineY;

                        var chParameter = _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(r => r.WaferChannel == EChannelType.CH1);
                        double angle = chParameter.Angle + chParameter.AngleOffset;

                        var semiMotion = IoC.Get<SemiMotion>();

                        _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(thetaAxis, angle, false);
                        semiMotion.MoveToCameraFocusPos(_sdcManager.DeviceManager.Camera_Hight.Id, FocusType.Normal, false, false);
                        _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(xAxis, culineX, false);
                        _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(y1Axis, culineY, false);

                        thetaAxis.WaitPosition(60 * 1000);
                        xAxis.WaitPosition(60 * 1000);
                        y1Axis.WaitPosition(60 * 1000);
                        z1Axis.WaitPosition(60 * 1000);

                        LogService.LogDebugInfo($"移动切割道位置成功({culineX:f5},{culineY:f5})");

                        RouterHelper.Jump(_enterPage, _context);
                    }
                    catch (Exception ex)
                    {
                        LogService.LogInfoException(ex);
                    }
                    finally
                    {
                        IsPageEnable = true;
                    }
                });
            }
            else
            {
                RouterHelper.Jump(_enterPage, _context);
            }
            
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

                if (!SDCManager.Instance.AlarmManager.WaitForAlarmHandle.Wait(0))
                {
                    if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Stop)
                    {
                        if (_sdcManager.DeviceManager.PLCControler.IsAlarm() || alarmManager.UnresolvedAlarms.Count > 0)
                        {
                            LogService.LogShowString("设备存在报警，请处理完报警后进行操作");
                            return;
                        }
                    }
                    else
                    {
                        if (_sdcManager.DeviceManager.PLCControler.IsAlarm())
                        {
                            LogService.LogShowString("设备存在报警，请处理完报警后进行操作");
                            return;
                        }
                    }
                }
                else
                {
                    if (_sdcManager.DeviceManager.PLCControler.IsAlarm() || alarmManager.UnresolvedAlarms.Count > 0)
                    {
                        LogService.LogShowString("设备存在报警，请处理完报警后进行操作");
                        return;
                    }
                }

                if (_sdcManager.ProcessAlignMotion.State == Models.EnumType.ProcessState.Running)
                {
                    LogService.LogShowString("目标识别验证暂停中，请完成验证");

                    _sdcManager.ProcessAlignMotion.AlignVertifyPause();

                    _sdcManager.ProcessData.LogPauseTime(true);
                }
                else if (_sdcManager.ProcessAlignMotion.State == Models.EnumType.ProcessState.Pause)
                {
                    if (!_sdcManager.ProcessAlignMotion.AlignVertifyContinue())
                    {
                        return;
                    }

                    LogService.LogShowString("目标识别验证恢复");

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
