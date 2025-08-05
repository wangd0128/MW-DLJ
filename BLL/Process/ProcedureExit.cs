using Maxwell.SemiFramework.Data.SemiTermDef;
using MwFramework.ManagerService;
using MwFramework.Procedure;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.Common;
using MXSDC2023.Models.ProcessData;
using StyletIoC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process
{
    /// <summary>
    /// 流程退出
    /// </summary>
    [Inject("Exit")]
    public class ProcedureExit : SimpEnumProcedure
    {
        private const int TimeOut = 600 * 1000;

        private Stopwatch _waitForPLCDone = new Stopwatch();

        protected override IEnumerable ExecuteEnumerable()
        {
            yield return null;

            //流程结束时关闭相机吹气
            SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(false);

            //流程结束时 若存在对位计时则强制终止对位计时
            var processTempData = IoC.Get<ProcessTempData>();
            processTempData.LogAlignTime(false, true);

            var cutHelper = IoC.Get<MXSDC2023.BLL.Process.Cutting.CutHelper>();

            //若流程终止时，仍处在对位流程中
            if (processTempData.OnAlignStepEvent.WaitOne(10, out _))
            {
                string recipePath = Path.Combine("Recipes", Path.GetFileName(IoC.Get<IRecipeService>().CurApplyRecipePath));
                double ch1QLevel = processTempData.GetChannelScore(EChannelType.CH1);
                double ch2QLevel = processTempData.GetChannelScore(EChannelType.CH2);
                double ch3QLevel = processTempData.GetChannelScore(EChannelType.CH3);
                double ch4QLevel = processTempData.GetChannelScore(EChannelType.CH4);

                LogService.LogInfoProcess($"ALI,{recipePath},{processTempData.AlignTime:f0},{processTempData.LowAngleAdjustScore:f0},{ch1QLevel:f0},{ch2QLevel:f0},{ch3QLevel:f0},{ch4QLevel:f0},NG");
            }

            processTempData.OnAlignStepEvent.Reset();

            if (processTempData.OperationType == Models.EnumType.ProcessOpType.SingleCut || processTempData.OperationType == Models.EnumType.ProcessOpType.ManualCut)
            {
                SDCManager.Instance.ProcessEnter.IsSetCompleteOfProcess = true;
                SDCManager.Instance.DeviceManager.PLCControler.SignalLampControler.SetCompleteOfProcess();
            }
            //else if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
            //{
            //    if (processTempData.IsSkipUnloadStep && processTempData.IsCurrentPieceNormalFinished)
            //    {
            //        SDCManager.Instance.DeviceManager.PLCControler.SignalLampControler.SetCompleteOfProcess();
            //    }
            //}

            //判定当前是否在全自动运行过程中，若在全自动运行过程中需等待PLC运行完成
            if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
            {
                if (processTempData.IsSkipUnloadStep)
                {
                    if (SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
                    {
                        LogService.LogDebugInfo("等待PLC运行停止中");

                        if (!_waitForPLCDone.IsRunning)
                        {
                            _waitForPLCDone.Restart();
                        }

                        while (_waitForPLCDone.ElapsedMilliseconds < TimeOut)
                        {
                            //此处需确认是否仅监视Stop信号即可，继续切割情况下Stop信号存在不会保持的现象
                            if (!SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
                            {
                                _waitForPLCDone.Stop();

                                if (processTempData.IsCurrentPieceNormalFinished)
                                {
                                    SDCManager.Instance.DeviceManager.PLCControler.SignalLampControler.SetCompleteOfProcess();
                                }

                                LogService.LogDebugInfo("等待PLC运行停止完成");

                                PublishEvent(0);

                                yield break;
                            }

                            yield return null;

                            Thread.Sleep(500);
                        }

                        _waitForPLCDone.Stop();
                    }

                    if (processTempData.IsCurrentPieceNormalFinished)
                    {
                        SDCManager.Instance.DeviceManager.PLCControler.SignalLampControler.SetCompleteOfProcess();
                    }
                }
            }

            yield return null;

            PublishEvent(0);

            yield break;
        }
    }
}
