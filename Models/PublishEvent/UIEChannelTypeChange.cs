using Maxwell.SemiFramework.Data.SemiTermDef;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MXSDC2023.Common;

namespace MXSDC2023.Models.PublishEvent
{
    /// <summary>
    /// 页面轴转动，CH变更通知参数
    /// </summary>
    public class UIEChannelTypeChangeEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 通知通道
        /// </summary>
        public EChannelType ChannelType { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="channelType">通道名</param>
        public UIEChannelTypeChangeEventArgs(EChannelType channelType)
        {
            ChannelType = channelType;
        }
    }
}
