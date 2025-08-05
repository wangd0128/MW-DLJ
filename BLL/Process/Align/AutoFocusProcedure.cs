using Maxwell.SemiFramework.Models.FullAutoMotion.Interfaces;
using Maxwell.SemiFramework.Models.Helper;
using MwFramework.Procedure;
using MXSDC2023.Common;
using MXSDC2023.Models.ProcessData;
using StyletIoC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.Align
{
    [Inject("AutoFocusProcedure")]
    public class AutoFocusProcedure : SimpEnumProcedure
    {
        protected override IEnumerable ExecuteEnumerable()
        {
            LogService.LogDebugInfo("流程引擎-ReFocusState-Start");

            yield return null;

            int nextProcedureIndex = (int)Context.Data;

            AutoFocusAction autoFocusAction = new AutoFocusAction();
            autoFocusAction.SetInput(false);
            autoFocusAction.Do();

            EAutoFocusResult focusResult = (EAutoFocusResult)autoFocusAction.GetOutput();
            var _tempData = IoC.Get<ProcessTempData>();
            if (focusResult == EAutoFocusResult.Normal)
            {
                _tempData.OnAlignStepEvent.Set(SDCManager.Instance.DeviceManager.Camera_Hight.Id);
                LogService.LogDebugInfo("流程引擎-ReFocusState-nextProcedureIndex-End");

                yield return null;

                PublishEvent(nextProcedureIndex);
                yield break;
            }
            else if (focusResult == EAutoFocusResult.Manual)
            {
                LoggerProxyService.Instance.LoggerDebugInfo("流程引擎-ReFocusState-SkipEvent-Skip");

                PublishEvent(5);
                yield break;
            }
            else if (focusResult == EAutoFocusResult.AlignRetry)
            {
                LoggerProxyService.Instance.LoggerDebugInfo("流程引擎-ReFocusState-AlignRetryEvent-End");

                PublishEvent(4);
                yield break;
            }
            else
            {
                _tempData.OnAlignStepEvent.Reset();
                LogService.LogDebugInfo("流程引擎-ReFocusState-TerminateEvent-End");

                yield return null;

                PublishEvent(1);
                yield break;
            }
        }
    }
}
