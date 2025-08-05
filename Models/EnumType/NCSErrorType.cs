using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.EnumType
{
    /// <summary>
    /// NCS异常类型
    /// </summary>
    public enum NCSErrorType
    {
        /// <summary>
        /// 仅Z1异常
        /// </summary>
        OnlyZ1,

        /// <summary>
        /// 仅Z2异常
        /// </summary>
        OnlyZ2,

        /// <summary>
        /// Z1 Z2均异常
        /// </summary>
        Z1AndZ2,
    }
}
