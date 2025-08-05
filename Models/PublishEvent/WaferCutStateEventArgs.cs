using Maxwell.SemiFramework.Data.SemiTermDef;
using MaxWellGeneralLog.Extension;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.ProcessData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MXSDC2023.Models.PublishEvent
{
    /// <summary>
    /// 切割状态
    /// </summary>
    public class WaferCutStateEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 是否切割中
        /// </summary>
        public bool IsCutting { get; set; } = false;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="isCutting">切割状态</param>
        public WaferCutStateEventArgs(bool isCutting)
        {
            IsCutting = isCutting;
        }
    }

    /// <summary>
    /// 切割位置刷新参数
    /// </summary>
    public class WaferCutLineEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 切割方式
        /// </summary>
        public CutMethod CutMethod { get; private set; } = CutMethod.Z1;

        /// <summary>
        /// 切割位置集合
        /// </summary>
        public List<CutLineItem> CutlineItemList { get; private set; }

        /// <summary>
        /// 是否是切割中途修改频率重新刷新数据
        /// </summary>
        public bool IsRefresh { get; private set; } = false;

        /// <summary>
        /// 是否是切割前清空切割数据
        /// </summary>
        public bool IsClear { get; private set; } = false;

        /// <summary>
        /// 是否传的切割道信息为未排除非半切数据的整圆数据
        /// </summary>
        public bool IsSemiCutFullData { get; private set; } = false;

        /// <summary>
        /// 是否是半自动切割
        /// </summary>
        public bool IsSemiCut { get; private set; } = false;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="cutMethod">切割方式</param>
        /// <param name="cutLines">切割道信息</param>
        /// <param name="isRefresh">是否是切割中途修改频率重新刷新数据</param>
        /// <param name="isClear">是否是切割前清空切割数据</param>
        /// <param name="isSemiCut">是否是半自动切割</param>
        public WaferCutLineEventArgs(CutMethod cutMethod, List<CutLineItem> cutLines, bool isRefresh = false, bool isClear = false, bool isSemiCutFullData = false, bool isSemiCut = false)
        {
            CutMethod = cutMethod;
            CutlineItemList = cutLines;
            IsRefresh = isRefresh;
            IsClear = isClear;
            IsSemiCutFullData = isSemiCutFullData;
            IsSemiCut = isSemiCut;
        }
    }

    /// <summary>
    /// 切割顺序刷新参数
    /// </summary>
    public class CutOrderRefresh : HandleEventArgs
    {
        public string CutOrder { get; set; }
    }

    /// <summary>
    /// 切割进度条刷新参数
    /// </summary>
    public class CutProgressRefresh : HandleEventArgs
    {
        /// <summary>
        /// 选择通道
        /// </summary>
        public EChannelType EChannelType { get; set; }
        /// <summary>
        /// 切割进度
        /// </summary>
        public double Value { get; set; }
        /// <summary>
        /// 初始化所有CH的切割进度
        /// </summary>
        public bool IsClearProgress { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="eChannelType">选择通道</param>
        /// <param name="value">切割进度</param>
        /// <param name="isClearProgress">初始化所有CH的切割进度</param>
        public CutProgressRefresh(EChannelType eChannelType, double value, bool isClearProgress = false)
        {
            EChannelType = eChannelType;
            Value = value;
            IsClearProgress = isClearProgress;
        }
    }
}
