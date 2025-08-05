using Maxwell.SemiFramework.Data.SemiTermDef;
using MwFramework.Device.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MXSDC2023.Common;

namespace MXSDC2023.BLL.Process.Events
{
    /// <summary>
    /// 全自动流程图像处理结果图片刷新事件
    /// </summary>
    public class WaferAlignImageEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 图像数据
        /// </summary>
        public CameraData Image { get; private set; }

        /// <summary>
        /// 对位图片类型
        /// </summary>
        public AlignWaferImageType ImageType { get; private set; }

        /// <summary>
        /// 当前识别/加工CH
        /// </summary>
        public EChannelType CurrentChannel { get; private set; }

        public WaferAlignImageEventArgs(CameraData image, AlignWaferImageType imageType, EChannelType currentChannel)
        {
            Image = image;
            ImageType = imageType;
            CurrentChannel = currentChannel;
        }
    }

    /// <summary>
    /// 对位图片类型
    /// </summary>
    public enum AlignWaferImageType
    {
        /// <summary>
        /// 低倍角度调整
        /// </summary>
        CCDLAngleAdjust = 0,

        /// <summary>
        /// 高倍相机角度拉直第一个点图像
        /// </summary>
        CCDHAngleAdjustFirstPoint,

        /// <summary>
        /// 高倍相机角度拉直第二个点图像
        /// </summary>
        CCDHAngleAdjustSecondPoint,

        /// <summary>
        /// Z1目标点检测
        /// </summary>
        TargetCheck_Z1,

        /// <summary>
        /// Z2目标点检测
        /// </summary>
        TargetCheck_Z2,

        /// <summary>
        /// Z1切痕检测
        /// </summary>
        KerfCheck_Z1,

        /// <summary>
        /// Z2切痕检测
        /// </summary>
        KerfCheck_Z2,

        /// <summary>
        /// 参考点
        /// </summary>
        MarkPoint,
    }
}
