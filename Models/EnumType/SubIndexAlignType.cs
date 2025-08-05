using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.EnumType
{

    /// <summary>
    /// 开始
    /// </summary>
    public enum SubStartNo : int
    {
        /// <summary>
        /// 自动计算
        /// </summary>
        Auto = 0,
    }

    /// <summary>
    /// SubIndex 切割模式
    /// </summary>
    public enum CutMode_Sub:int
    {
        /// <summary>
        /// A
        /// </summary>
        A = 0,
        /// <summary>
        /// A_UP
        /// </summary>
        A_UP,
    }
}
