using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.EnumType
{

    /// <summary>
    /// 切割动作类型
    /// </summary>
    public enum CutActionType : int
    {
        /// <summary>
        /// 自动切割
        /// </summary>
        AutoCut = 0,

        /// <summary>
        /// 手动切割
        /// </summary>
        ManualCut = 1,

        /// <summary>
        /// 磨刀
        /// </summary>
        Sharpen = 2,
    }

    /// <summary>
    /// 切割模式
    /// </summary>
    public enum CutMode
    {
        /// <summary>
        /// A模式
        /// </summary>
        A = 0,
        /// <summary>
        /// A-UP 模式
        /// </summary>
        A_UP,
        /// <summary>
        /// Sub_Index
        /// </summary>
        Sub_Index,
    }

    /// <summary>
    /// 切割方向
    /// </summary>
    public enum CutDirection
    {
        /// <summary>
        /// 反向
        /// </summary>
        Rear = 0,

        /// <summary>
        /// 正向
        /// </summary>
        Front = 1,
    }

    /// <summary>
    /// 切割顺序
    /// </summary>
    public enum CHOrder
    {
        /// <summary>
        /// CH1—>CH2
        /// </summary>
        [Description("CH1—>CH2")]
        CH1isFirst,

        /// <summary>
        /// CH2—>CH1
        /// </summary>
        [Description("CH2—>CH1")]
        CH2isFirst,
    }

    /// <summary>
    /// 切割方式
    /// </summary>
    public enum CutMethod : int
    {
        /// <summary>
        /// 只是用Z1
        /// </summary>
        Z1 = 0,
        /// <summary>
        /// 只是用z2
        /// </summary>
        Z2 = 1,
        /// <summary>
        /// 相同刀片同时工作（从两侧向内/从中心向两侧）
        /// </summary>
        Dual = 2,
        /// <summary>
        /// 不同刀片Z1先切，Z2在Z1切痕上再切一刀。
        /// </summary>
        Step = 3,
    }
}
