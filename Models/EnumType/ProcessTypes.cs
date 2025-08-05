using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.EnumType
{
    /// <summary>
    /// 切换信号灯状态
    /// </summary>
    public enum SignalStatus : int
    {
        /// <summary>
        /// 待机0x0100
        /// </summary>
        Idle = 0,

        /// <summary>
        /// 手动切割0X0100
        /// </summary>
        ManualCut = 1,

        /// <summary>
        /// 手动对准0x0100
        /// </summary>
        ManualAlignment,

        /// <summary>
        /// 全自动0x1000
        /// </summary>
        FullAuto,

        /// <summary>
        /// 全自动暂停0x0100
        /// </summary>
        AutoPause,

        /// <summary>
        /// 工艺加工完成0x0202
        /// </summary>
        CompleteAtLoaderStop,

        /// <summary>
        /// 呼叫操作员0x0202
        /// </summary>
        OperatorCall,

        /// <summary>
        /// PC报警0x0022
        /// </summary>
        PCAlarm,
    }

    /// <summary>
    /// 流程状态
    /// </summary>
    public enum ProcessState : int
    {
        /// <summary>
        /// 运行中
        /// </summary>
        Running = 0,

        /// <summary>
        /// 停止
        /// </summary>
        Stop,

        /// <summary>
        /// 暂停
        /// </summary>
        Pause,
    }

    /// <summary>
    /// 流程操作类型
    /// </summary>
    public enum ProcessOpType : int
    {
        /// <summary>
        /// 全自动切割
        /// </summary>
        [Description("全自动切割")]
        AutoCut = 0,

        /// <summary>
        /// 手动切割
        /// </summary>
        [Description("手动切割")]
        ManualCut = 1,

        /// <summary>
        /// 磨刀
        /// </summary>
        [Description("磨刀")]
        Sharpen = 2,

        /// <summary>
        /// 自动切割
        /// </summary>
        [Description("自动切割")]
        SingleCut = 3,

        /// <summary>
        /// 对准
        /// </summary>
        [Description("对准")]
        Align = 4,

        /// <summary>
        /// 此模式用于全自动流程中进行模板验证
        /// </summary>
        [Description("对准中验证模式")]
        AlignVertify = 5,

        /// <summary>
        /// 待机模式 离开全自动切割后
        /// </summary>
        [Description("待机模式")]
        StandBy,
    }

    /// <summary>
    /// 刀片状态
    /// </summary>
    public enum SensorState
    {
        /// <summary>
        /// 完整
        /// </summary>
        [Description("完整")]
        Intact = 0,

        /// <summary>
        /// 磨损
        /// </summary>
        [Description("磨损")]
        Wear = 1,

        /// <summary>
        /// 破损
        /// </summary>
        [Description("破损")]
        Damaged = 2,
    }
}
