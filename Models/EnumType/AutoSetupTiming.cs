using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.EnumType
{
    /// <summary>
    /// 测高时机
    /// </summary>
    public enum AutoSetupTiming
    {
        /// <summary>
        /// 切割中
        /// </summary>
        [Description("切割中")]
        Cutting,
        //BeforeCutting = 0,
        //UnderCutting = 1,
        //AfterCutting = 2
    }

    public enum AutoSetupSimultaneously : int
    {
        /// <summary>
        /// 与Z2同时
        /// </summary>
        SimultaneouslyWithZ2 = 0,

        /// <summary>
        /// 与Z1同时
        /// </summary>
        SimultaneouslyWithZ1 = 1,

        /// <summary>
        /// 不同时
        /// </summary>
        DifferentTimes,
    }
}
