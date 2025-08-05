using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.EnumType
{
    /// <summary>
    /// 加工物形状定义
    /// </summary>
    public enum WaferShape
    {
        /// <summary>
        /// 圆
        /// </summary>
        Round = 0,
        /// <summary>
        /// 长方形
        /// </summary>
        Rectangle = 1,
    }

    /// <summary>
    /// 晶圆尺寸
    /// </summary>
    public enum EWaferSize : int
    {
#if Inch_12
         /// <summary>
        /// 8inch
        /// </summary>
        [Description("8inch")]
        Inch_8= 2000,

        /// <summary>
        /// 12inch
        /// </summary>
        [Description("12inch")]
        Inch_12= 3000
#endif
#if Inch_8
        /// <summary>
        /// 6inch
        /// </summary>
        [Description("6inch")]
        Inch_8= 1500,
        /// <summary>
        /// 8inch
        /// </summary>
        [Description("8inch")]
        Inch_12= 2000,
#endif
    }
}
