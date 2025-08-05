using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Vision
{

    /// <summary>
    /// Kerf检查结果
    /// </summary>
    public class KerfCheckResult 
    {
        private double _center = 0.0;
        private double _minWidthWithoutChipp = 0.0;
        private double _maxWidthWithChipp = 0.0;
        private double _centerChippMaxDistance = 0.0;
        private double _chippSizeMaxWidth = 0.0;
        private double _chippSizeHeight = 0.0;
        private double _chippMaxArea = 0.0;

        /// <summary>
        /// 中心偏移
        /// </summary>
        public double Center
        {
            get { return _center; }
            set { if (_center != value) { _center = value; } }
        }

        /// <summary>
        /// 得分
        /// </summary>
        public double Score { get; set; } = 0;

        /// <summary>
        /// 无崩边最小宽度
        /// </summary>
        public double MinWidthWithoutChipp
        {
            get { return _minWidthWithoutChipp; }
            set { if (_minWidthWithoutChipp != value) { _minWidthWithoutChipp = value; } }
        }
        /// <summary>
        /// 含崩边最大宽度
        /// </summary>
        public double MaxWidthWithChipp
        {
            get { return _maxWidthWithChipp; }
            set { if (_maxWidthWithChipp != value) { _maxWidthWithChipp = value; } }
        }
        /// <summary>
        /// 切痕到中心线最大距离
        /// </summary>
        public double CenterChippMaxDistance
        {
            get { return _centerChippMaxDistance; }
            set { if (_centerChippMaxDistance != value) { _centerChippMaxDistance = value;} }
        }
        /// <summary>
        /// 崩边最大高度
        /// </summary>
        public double ChippSizeHeight
        {
            get { return _chippSizeHeight; }
            set { if (_chippSizeHeight != value) { _chippSizeHeight = value;  } }
        }

        /// <summary>
        /// 崩边最大宽度
        /// </summary>
        public double ChippSizeMaxWidth
        {
            get { return _chippSizeMaxWidth; }
            set { if (_chippSizeMaxWidth != value) { _chippSizeMaxWidth = value; } }
        }
        /// <summary>
        /// 崩边最大面积
        /// </summary>
        public double ChippMaxArea
        {
            get { return _chippMaxArea; }
            set { if (_chippMaxArea != value) { _chippMaxArea = value; } }
        }

    }

}
