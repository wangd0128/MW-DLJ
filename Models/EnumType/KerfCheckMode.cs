using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.EnumType
{
    /// <summary>
    /// Step Z2 Kerf模式
    /// </summary>
    [Serializable]
    public enum KerfCheckMethodZ2
    {
        /// <summary>
        /// Step Z2 kerf 只检切痕宽度，不补偿
        /// </summary>
        [Description("Once")]
        Once,

        /// <summary>
        /// Step Z2 短切 Kerf检查，补偿位置
        /// </summary>
        [Description("Twice")]
        Twice,

        /// <summary>
        /// Step Z2 短切， 短切位置Kerf检查补偿、Z2非短切位置检查刀宽是否超限制
        /// </summary>
        [Description("Twice+Once")]
        TwiceOnce,
    }

    [Serializable]
    public enum KerfCheckMode_Z2
    {
        /// <summary>
        /// 无
        /// </summary>
        No,
        /// <summary>
        /// 
        /// </summary>
        Line,
        /// <summary>
        /// 
        /// </summary>
        Timing,
    }

    public enum KerfCheckPos
    {
        /// <summary>
        /// 
        /// </summary>
        Teach,
        /// <summary>
        /// 中心位置
        /// </summary>
        Center,
    }

    /// <summary>
    /// 刀痕检测算法
    /// </summary>
    public enum AlgorithmMode
    {
        /// <summary>
        /// Standard
        /// </summary>
        [Description("Standard")]
        Standard,

        /// <summary>
        /// Reflection
        /// </summary>
        [Description("Reflection")]
        Reflection,

        /// <summary>
        /// Reflection + RCC
        /// </summary>
        [Description("Reflection+RCC")]
        ReflectionRCC,
    }


    /// <summary>
    /// 处理对策1
    /// </summary>
    public enum ErrerCountermeasure1
    {
        /// <summary>
        /// 
        /// </summary>
        Call,
        /// <summary>
        /// 跳过
        /// </summary>
        Skip,
    }

    /// <summary>
    /// 处理对策2
    /// </summary>
    public enum ErrerCountermeasure2
    {
        /// <summary>
        /// 
        /// </summary>
        Call,
        /// <summary>
        /// 重试
        /// </summary>
        Retry,
        /// <summary>
        /// 预切割
        /// </summary>
        Precut,
    }

    /// <summary>
    /// 检测类型选择
    /// </summary>
    public enum KerfCheckMode
    {
        /// <summary>
        /// 自动过程中手动确认检测结果
        /// </summary>
        Operator,
        /// <summary>
        /// 自动切痕识别
        /// </summary>
        Kerf,
        /// <summary>
        /// 自动特征，切割中放射变换位置修正。
        /// </summary>
        Target,
        /// <summary>
        /// 实时位置修正+切痕识别
        /// </summary>
        Kerf_Target,
    }

    /// <summary>
    /// 图像识别类型
    /// </summary>
    public enum ImageCheckType : int
    {
        /// <summary>
        /// 低倍校正
        /// </summary>
        LowAdjust=0,
        
        /// <summary>
        /// 高倍校正
        /// </summary>
        HighAdjust=1,

        /// <summary>
        /// 步进确认
        /// </summary>
        StepConfirm=2,

        /// <summary>
        /// Target检测
        /// </summary>
        TargetCheck=3,

        /// <summary>
        /// Kerf检查
        /// </summary>
        KerfCheck=4,

        /// <summary>
        /// LGKerf 检查
        /// </summary>
        LGKerfCheck=5,
    }

    /// <summary>
    /// 切痕检测形式（主要用于Step模式下不同检测情景的区分）
    /// </summary>
    public enum EKerfCheckType
    {
        /// <summary>
        /// Z1切痕
        /// </summary>
        Z1,

        /// <summary>
        /// Z2短切
        /// </summary>
        Z2ShortCut,

        /// <summary>
        /// Z2切痕
        /// </summary>
        Z2,

        /// <summary>
        /// Z1Target检测
        /// </summary>
        Z1Target,

        /// <summary>
        /// Z2Target检测
        /// </summary>
        Z2Target,
    }
}
