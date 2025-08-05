using MwFramework.ManagerService;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 偏移参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class OffsetParameter : ParameterBase, ICloneable
    {
        private double _bladeToCameraOffsetX1 = 115;
        private double _bladeToCameraOffsetY1 = 0;
        private double _bladeToCameraOffsetY2 = 0;

        /// <summary>
        /// X1轴相对相机的偏移
        /// </summary>
        public double BladeToCameraOffsetX1
        {
            get => _bladeToCameraOffsetX1;
            set
            {
                if (_bladeToCameraOffsetX1 != value)
                {
                    _bladeToCameraOffsetX1 = value;
                }
            }
        }

        /// <summary>
        /// Z1刀相对相机的Y方向偏移
        /// </summary>
        public double BladeToCameraOffsetY1
        {
            get => _bladeToCameraOffsetY1;
            set
            {
                if (_bladeToCameraOffsetY1 != value)
                {
                    _bladeToCameraOffsetY1 = value;
                }
            }
        }

        /// <summary>
        /// Z2刀相对相机的Y方向偏移
        /// </summary>
        public double BladeToCameraOffsetY2
        {
            get => _bladeToCameraOffsetY2;
            set
            {
                if (_bladeToCameraOffsetY2 != value)
                {
                    _bladeToCameraOffsetY2 = value;
                }
            }
        }

        /// <summary>
        /// 对象复制
        /// </summary>
        /// <returns>副本</returns>
        public object Clone()
        {
            return this.MemberwiseClone();
        }

        /// <summary>
        /// 参数拷贝
        /// </summary>
        /// <param name="source">目标值</param>
        public override void Copy(IParameter source)
        {
            OffsetParameter setting = source as OffsetParameter;
            if (source != null)
            {
                this.BladeToCameraOffsetX1 = setting.BladeToCameraOffsetX1;
                this.BladeToCameraOffsetY1 = setting.BladeToCameraOffsetY1;
                this.BladeToCameraOffsetY2 = setting.BladeToCameraOffsetY2;
            }
        }
    }
}
