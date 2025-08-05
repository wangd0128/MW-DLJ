using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.EnumType
{
    /// <summary>
    /// 操作面板类型
    /// </summary>
    public enum ToolBoxTypeEnum
    {
        /// <summary>
        /// 数字键盘面板
        /// </summary>
        NumberKeyPad = 0,
        /// <summary>
        /// 字母键盘面板
        /// </summary>
        StringKeyPad = 1,
        /// <summary>
        /// 轴控制面板
        /// </summary>
        AxisControl = 2,
        /// <summary>
        /// 直接控制面板
        /// </summary>
        Direct = 3,
    }
}
