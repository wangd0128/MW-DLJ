using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Data.Vision;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MXSDC2023.Common;

namespace MXSDC2023.BLL.Process.Events
{
    /// <summary>
    /// 高倍角度识别结果刷新事件
    /// </summary>
    public class WaferFineAdjustResultEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 识别的点位置 0：第一个点  1：第二个点  2：参考点
        /// </summary>
        public int PosIndex { get; private set; } = -1;

        /// <summary>
        /// 图像处理结果
        /// </summary>
        public ImageIdentificationResult ImageIdentificationResult { get; private set; }

        /// <summary>
        /// 当前识别/加工CH
        /// </summary>
        public EChannelType CurrentChannel { get; private set; }

        public WaferFineAdjustResultEventArgs(int posIndex, ImageIdentificationResult imageIdentificationResult, EChannelType currentChannel)
        {
            PosIndex = posIndex;
            ImageIdentificationResult = imageIdentificationResult;
            CurrentChannel = currentChannel;
        }
    }
}
