using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using MXSDC2023.Common;

namespace MXSDC2023.BLL.Process.Events
{
    /// <summary>
    /// 更新刀片高度
    /// </summary>
    public class RefreshBladeHeightEventArgs : HandleEventArgs
    {
        /// <summary>
        /// Z1切割到第几刀
        /// </summary>
        public int Z1Index { get;private set; }

        /// <summary>
        /// Z2切割到第几刀
        /// </summary>
        public int Z2Index { get; private set; }

        /// <summary>
        /// Z1刀高
        /// </summary>
        public double Z1BladeHeight { get; private set; } = double.NaN;

        /// <summary>
        /// Z2刀高
        /// </summary>
        public double Z2BladeHeight { get; private set; } = double.NaN;

        /// <summary>
        /// 切割速度
        /// </summary>
        public double CutSpeed { get; private set; }

        /// <summary>
        /// 切割总数
        /// </summary>
        public int CutCount { get; private set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="z1Index">Z1已切割序号</param>
        /// <param name="z2Index">Z2已切割序号</param>
        /// <param name="z1BladeHeight">z1切割中刀片高度</param>
        /// <param name="z2BladeHeight">z2切割中刀片高度</param>
        /// <param name="cutSpeed">切割速度</param>
        /// <param name="cutCount">切割总数</param>
        public RefreshBladeHeightEventArgs(int z1Index, int z2Index, double z1BladeHeight, double z2BladeHeight, double cutSpeed, int cutCount)
        {
            Z1Index = z1Index;
            Z2Index = z2Index;
            Z1BladeHeight = z1BladeHeight;
            Z2BladeHeight = z2BladeHeight;
            CutSpeed = cutSpeed;
            CutCount = cutCount;
        }
    }
}
