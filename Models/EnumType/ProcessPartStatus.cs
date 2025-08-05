using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.EnumType
{
    /// <summary>
    /// 切割部状态
    /// </summary>
    public enum ECuttingPartStatus
    {
        /// <summary>
        /// 正在实施切割
        /// </summary>
        [Description("正在实施切割")]
        IsInCutting,

        /// <summary>
        /// 正在实施对准
        /// </summary>
        [Description("正在实施对准")]
        IsInAligning,

        /// <summary>
        /// 正在实施预切割
        /// </summary>
        [Description("正在实施预切割")]
        IsInPreCutting,

        /// <summary>
        /// 正在实施非接触测高
        /// </summary>
        [Description("正在实施非接触测高")]
        IsInNCS,

        /// <summary>
        /// 切割待机状态中
        /// </summary>
        [Description("切割待机状态中")]
        IsInStandingBy,
    }

    /// <summary>
    /// 清洗部状态
    /// </summary>
    public enum ECleanPartStatus
    {
        /// <summary>
        /// 正在清洗加工物
        /// </summary>
        [Description("正在清洗加工物")]
        IsInCleaningWafer,

        /// <summary>
        /// 正在清洗工作台
        /// </summary>
        [Description("正在清洗工作台")]
        IsInCleaningST,

        /// <summary>
        /// 正在干燥加工物
        /// </summary>
        [Description("正在干燥加工物")]
        IsInDryingWafer,

        /// <summary>
        /// 清洗待机状态中
        /// </summary>
        [Description("清洗待机状态中")]
        IsInStandingBy,
    }

    /// <summary>
    /// 搬运部状态
    /// </summary>
    public enum ETransportPartStatus
    {
        /// <summary>
        /// 开始装片
        /// </summary>
        [Description("开始装片")]
        IsInLoading,

        /// <summary>
        /// 开始卸片
        /// </summary>
        [Description("开始卸片")]
        IsInUnloading,

        /// <summary>
        /// 搬运待机状态中
        /// </summary>
        [Description("搬运待机状态中")]
        IsInStandingBy,
    }
}
