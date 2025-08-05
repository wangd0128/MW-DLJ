using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MXSDC2023.BLL.ManualOperation.ManualOperationManager;

namespace MXSDC2023.BLL.Process.Events
{
    /// <summary>
    /// 流程对于界面状态管控事件
    /// </summary>
    public class ManualOperateEvent : HandleEventArgs
    {
       
        public EManualOpStep StepType { get; set; }
        public ManualOperateEvent(EManualOpStep step)
        {
            StepType = step;
        }
    }
}
