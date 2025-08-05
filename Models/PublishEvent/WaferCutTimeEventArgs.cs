using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MXSDC2023.Common;

namespace MXSDC2023.Models.PublishEvent
{
    /// <summary>
    /// 切割时间数据
    /// </summary>
    public class WaferCutTimeEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 切割时间数据类构造器
        /// </summary>
        /// <param name="cutStartTime">切割开始时刻</param>
        /// <param name="cutEndTime">切割预计结束时刻</param>
        public WaferCutTimeEventArgs(DateTime cutStartTime, DateTime cutEndTime)
        {
            CutStartTime = cutStartTime;
            CutEndTime = cutEndTime;
        }

        /// <summary>
        /// 切割开始时间
        /// </summary>
        public DateTime CutStartTime { get; private set; }

        /// <summary>
        /// 切割预计结束时间
        /// </summary>
        public DateTime CutEndTime { get; private set; }
    }
}
