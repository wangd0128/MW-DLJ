using MXSDC2023.Models.ProcessData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MXSDC2023.Common;

namespace MXSDC2023.BLL.Process.Events
{
    /// <summary>
    /// 切割道信息刷新事件
    /// </summary>
    public class WaferLineInfoUpdateEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 当前切割道开始标记
        /// </summary>
        public bool IsStart { get; private set; }

        /// <summary>
        /// 当前切割道ID
        /// </summary>
        public int CurrentCutlineIndex { get; private set; }

        /// <summary>
        /// 切割道总数量
        /// </summary>
        public int TotalCount { get; private set; }

        /// <summary>
        /// 切割速度
        /// </summary>
        public double Speed { get; private set; }

        /// <summary>
        /// 重复次数
        /// </summary>
        public int RepeatCount { get; private set; }

        /// <summary>
        /// 当前切割道是否为Z1切割
        /// </summary>
        public bool IsZ1 { get; private set; }

        /// <summary>
        /// 切割当前道所需时间，单位:s
        /// </summary>
        public double Time { get; private set; }

        /// <summary>
        /// 当前切割道刀高
        /// </summary>
        public double BladeHeight { get; private set; }

        /// <summary>
        /// 当前切割道信息
        /// </summary>
        public CutLineBladeData CurrentCutLine { get; private set; }

        /// <summary>
        /// 切割信息通知类型构造函数
        /// </summary>
        /// <param name="isStart">是否开始</param>
        /// <param name="currentCutlineIndex">当前刀Id</param>
        /// <param name="repeatCount">重复次数</param>
        /// <param name="totalCount">切割总数量</param>
        /// <param name="speed">切割速度</param>
        /// <param name="isZ1">Z1/Z2</param>
        /// <param name="time">切割时长</param>
        /// <param name="bladeHeight">当前切割刀高</param>
        /// <param name="currentCutLine">当前切割道信息</param>
        public WaferLineInfoUpdateEventArgs(bool isStart, int currentCutlineIndex, int repeatCount, int totalCount, double speed, bool isZ1, double time, double bladeHeight, CutLineBladeData currentCutLine = null)
        {
            IsStart = isStart;
            CurrentCutlineIndex = currentCutlineIndex;
            RepeatCount = repeatCount;
            TotalCount = totalCount;
            Speed = speed;
            IsZ1 = isZ1;
            Time = Math.Abs(time);
            BladeHeight = bladeHeight;
            CurrentCutLine = currentCutLine;
        }
    }
}
