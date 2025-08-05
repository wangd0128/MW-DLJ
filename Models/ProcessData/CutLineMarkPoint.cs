using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.Models.ProcessData
{
    /// <summary>
    /// 切割道特征点
    /// </summary>
    public class CutLineMarkPoint : ICloneable
    {
        /// <summary>
        /// 是否是首位位置一个不进内的切割道
        /// </summary>
        public bool EdgeLine { get; set; } = false;

        /// <summary>
        /// 当前切割道上的高倍相机拍Mark点位
        /// </summary>
        public List<Point> MarkPoints { get; set; } = new List<Point>();

        /// <summary>
        /// 对象拷贝
        /// </summary>
        /// <returns>克隆实例</returns>
        public object Clone()
        {
            var cloneData = MemberwiseClone() as CutLineMarkPoint;
            cloneData.MarkPoints = MarkPoints.Select(r => r).ToList();
            return cloneData;
        }
    }
}
