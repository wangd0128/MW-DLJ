using Maxwell.CIM.JsonSocketData;
using Maxwell.SemiFramework.Data.SemiTermDef;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.ManagerService;
using MwFramework.Procedure;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.InputType;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.ProcessData;
using StyletIoC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process
{
    /// <summary>
    /// 开始流程
    /// </summary>
    [Inject("StartImpl")]
    public class ProcedureStart : SimpEnumProcedure
    {

        #region Fields

        private ProcessTempData _processTempData;

        private CimService _cimService;

        private SDCParameter _sdcParameter;

        private DeviceManager _deviceManager;
        #endregion

        #region Porpertys

        #endregion

        #region Initialize Function

        public ProcedureStart()
        {
            _processTempData = SDCManager.Instance.ProcessData;
            _cimService = IoC.Get<CimService>();
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _deviceManager = SDCManager.Instance.DeviceManager;
        }

        #endregion

        #region Public Function

        #endregion

        #region Private Function

        /// <summary>
        /// 清除PLC的系统暂停
        /// </summary>
        private void Set_PLCContinue()
        {
            if (SDCManager.Instance.DeviceManager.PLCControler.IsOnPaused())
            {
                SDCManager.Instance.DeviceManager.PLCControler.ContinueAuto();
            }
        }

        /// <summary>
        /// 运行前检查
        /// </summary>
        protected override void ExecuteMethod()
        {
            base.ExecuteMethod();
        }

        /// <summary>
        /// 流程运行主题
        /// </summary>
        /// <returns>中断结束点</returns>
        protected override IEnumerable ExecuteEnumerable()
        {
            LogService.LogDebugInfo("执行流程：StartImpl开始");
            IoC.Get<ErrorRecoveryMonitor>().LoadErrorAREvent.Reset();
            Set_PLCContinue();

            yield return null;

            switch (_processTempData.OperationType)
            {
                case ProcessOpType.AutoCut:

                    LogService.LogInfoProcess("FAS");

                    _cimService.StatusReport(eOperationMode.FullAuto, eEqStatus.SETUP, string.Empty, ParameterManager.Instance.ApplyRecipeName);
                    _cimService.FullAutoStart();
                    _cimService.ControlEQStatusReply(true, null);

                    //监控错误恢复报警
                    IoC.Get<ErrorRecoveryMonitor>().AttachAlarmMonitor();

                    DeviceManager.Instance.PLCControler.SignalLampControler.SetFullAuto();
                    yield return null;
                    if (SetPLCStart())
                    {
                        //若为恢复切割流程 则直接调整
                        if (_processTempData.IsContinueCut)
                        {
                            CuttingEnterInput continueCutInput = new CuttingEnterInput(CutActionType.AutoCut, null);
                            PublishEvent(1, continueCutInput);
                        }
                        else
                        {
                            PublishEvent(5);
                        }
                    }
                    else
                    {
                        PublishEvent(2);
                    }

                    break;
                case ProcessOpType.ManualCut:
                    _cimService.StatusReport(eOperationMode.Manual, eEqStatus.SETUP, string.Empty, ParameterManager.Instance.ApplyRecipeName);
                    //this.DeviceManager.PLCControler.SignalLampControler.SetStatus(SignalStatus.ManualCut,true);
                    DeviceManager.Instance.PLCControler.SignalLampControler.SetManualCut();

                    //切割
                    CuttingEnterInput cutInput = new CuttingEnterInput(CutActionType.ManualCut,null);
                    PublishEvent(1, cutInput);
                    break;
                case ProcessOpType.Sharpen:
                    _cimService.StatusReport(eOperationMode.Manual, eEqStatus.SETUP, string.Empty, ParameterManager.Instance.ApplyRecipeName);
                    //this.DeviceManager.PLCControler.SignalLampControler.SetStatus(SignalStatus.ManualCut, true);
                    _cimService.BladeSharpeStart();
                    DeviceManager.Instance.PLCControler.SignalLampControler.SetManualCut();

                    //磨刀
                    CuttingEnterInput sharpenInput = new CuttingEnterInput(CutActionType.Sharpen, null);
                    PublishEvent(1, sharpenInput);
                    break;
                case ProcessOpType.Align:
                    PublishEvent(4);
                    DeviceManager.Instance.PLCControler.SignalLampControler.SetManualAlignment();
                    break;
                case ProcessOpType.AlignVertify:                   
                    PublishEvent(4);
                    break;
                case ProcessOpType.SingleCut:
                    /*todo:CIM*/
                    //this.DeviceManager.PLCControler.SignalLampControler.SetStatus(SignalStatus.ManualCut, true);
                    DeviceManager.Instance.PLCControler.SignalLampControler.SetManualCut();
                    CuttingEnterInput singleCutInput = new CuttingEnterInput(CutActionType.AutoCut, null);
                    PublishEvent(1, singleCutInput);
                    break;
                default:
                    //对准Or对准并切割
                    break;
            }

            //！！！！！！！！！！！！
            yield return null;

            LogService.LogDebugInfo("执行流程：StartImpl结束");
            yield break;
        }

        /// <summary>
        /// 启动PLC流程
        /// </summary>
        /// <returns>启动结果</returns>
        private bool SetPLCStart()
        {
            var safeAxisMotion = IoC.Get<SafeAxisMotion>();

            //设置轴运行速度
            safeAxisMotion.SetSpeed(_deviceManager.GetAxisByName(AxisName.Axis_X), 50);
            safeAxisMotion.SetSpeed(_deviceManager.GetAxisByName(AxisName.Axis_Y_1), 50);
            safeAxisMotion.SetSpeed(_deviceManager.GetAxisByName(AxisName.Axis_Y_2), 50);
            safeAxisMotion.SetSpeed(_deviceManager.GetAxisByName(AxisName.Axis_Theta), 30);
            safeAxisMotion.SetSpeed(_deviceManager.GetAxisByName(AxisName.Axis_Z_1), 5);
            safeAxisMotion.SetSpeed(_deviceManager.GetAxisByName(AxisName.Axis_Z_2), 5);

            //设置载台尺寸，是inch8（8寸），还是inch12（12寸）
            Models.EnumType.EWaferSize waferSize = _sdcParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize;

            DeviceManager.Instance.PLCControler.SetSubTableSize(waferSize);

            if (!DeviceManager.Instance.PLCControler.IsOnAutoRunning())
            {
                DeviceManager.Instance.PLCControler.StartAuto();
                DeviceManager.Instance.PLCControler.SetStart();

                DeviceManager.Instance.PLCControler.WaitPLCStart();

                if (!DeviceManager.Instance.PLCControler.WaitPLCStart())
                {
                    _cimService.ControlEQStatusReply(false, "PLC启动超时");
                    return false;
                }
            }

            //屏蔽复位切割指令CutPause
            //DeviceManager.Instance.PLCControler.ResetCut();

            if (DeviceManager.Instance.PLCControler.IsOnPaused())
            {
                DeviceManager.Instance.PLCControler.ContinueAuto();
            }

            //重置下料请求信号
            DeviceManager.Instance.PLCControler.SetPCToPLCStageAskForUnloadWafer(false);

            Thread.Sleep(1000);

            return true;
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
