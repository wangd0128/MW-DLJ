using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.EnumType
{
    /// <summary>
    /// 跟随模式
    /// </summary>
    public enum ParameterSetModel : int
    {
        /// <summary>
        /// 跟随Z1
        /// </summary>
        FollowZ1 = 0,

        /// <summary>
        /// 跟随Z2
        /// </summary>
        FollowZ2 = 1,

        /// <summary>
        /// 独立设置
        /// </summary>
        Independent,
    }

    /// <summary>
    /// 预切割统计类型
    /// </summary>
    public enum PreCutUnitType : int 
    {
        /// <summary>
        /// 长度计算
        /// </summary>
        Length=0,
        /// <summary>
        /// 行数计算
        /// </summary>
        Line,
    }

    /// <summary>
    /// 测高方式
    /// </summary>
    public enum SetupMode
    {
        /// <summary>
        /// NCS
        /// </summary>
        NCS,
        /// <summary>
        /// CT
        /// </summary>
        CT,
    }
}
