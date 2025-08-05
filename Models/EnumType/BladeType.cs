using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.EnumType
{

    /// <summary>
    /// 新刀OR旧刀
    /// </summary>
    public enum BladeNewOld : int
    {
        /// <summary>
        /// 新刀
        /// </summary>
        [Description("新刀")]
        New = 0,

        /// <summary>
        /// 旧刀
        /// </summary>
        [Description("旧刀")]
        Old,
    }

    /// <summary>
    /// 刀片类型
    /// </summary>
    public enum BladeHardSoft : int
    {
        /// <summary>
        /// 硬刀
        /// </summary>
        [Description("硬刀")]
        Hard = 0,

        /// <summary>
        /// 软刀
        /// </summary>
        [Description("软刀")]
        Soft,
    }

    /// <summary>
    /// 端面修整刀片类型
    /// </summary>
    public enum BladeMode
    {
        /// <summary>
        /// 硬刀刀架
        /// </summary>
        [Description("硬刀刀架")]
        Mount,

        /// <summary>
        /// 软刀法兰
        /// </summary>
        [Description("软刀法兰")]
        Flange,
    }

    /// <summary>
    /// 换刀原因
    /// </summary>
    public enum BladeChangeReason : int
    {
        /// <summary>
        /// 新装刀片
        /// </summary>
        [Description("新装刀片")]
        NewBlade = 0,

        /// <summary>
        /// 刀片破损
        /// </summary>
        [Description("刀片破损")]
        BladeBroken,

        /// <summary>
        /// 磨耗量超出
        /// </summary>
        [Description("磨耗量超出")]
        WearOut,

        /// <summary>
        /// 寿命报警
        /// </summary>
        [Description("寿命报警")]
        LifeAlarm,

        /// <summary>
        /// 崩边过大
        /// </summary>
        [Description("崩边过大")]
        Chipping,

        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Other,
    }

    /// <summary>
    /// 主轴类型
    /// </summary>
    public enum MainAxis : int
    {
        /// <summary>
        /// Z1
        /// </summary>
        [Description("Z1")]
        Z1 = 0,

        /// <summary>
        /// Z2
        /// </summary>
        [Description("Z2")]
        Z2 = 1,
    }

    /// <summary>
    /// 更换的刀片
    /// </summary>
    public enum BladeSharpenMainAxisNew
    {
        /// <summary>
        /// Z1
        /// </summary>
        Z1,
        /// <summary>
        /// Z2
        /// </summary>
        Z2,
        /// <summary>
        /// Z1 and Z2
        /// </summary>
        Z1AndZ2,
    }
}
