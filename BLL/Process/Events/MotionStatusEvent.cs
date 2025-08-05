using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.Events
{
    /// <summary>
    /// 流程对于界面状态管控事件
    /// </summary>
    public class MotionStatusEvent : HandleEventArgs
    {
        /// <summary>
        /// 是否已经开始
        /// </summary>
        public bool IsStart { get; private set; }

        /// <summary>
        /// 是否已经结束
        /// </summary>
        public bool IsFinished { get; private set; }

        /// <summary>
        /// initiliaze function
        /// </summary>
        /// <param name="isStart">是否开始</param>
        /// <param name="isFinished">是否结束</param>
        public MotionStatusEvent(bool isStart, bool isFinished)
        {
            IsStart = isStart;
            IsFinished = isFinished;
        }
    }
}
