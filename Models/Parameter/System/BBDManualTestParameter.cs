using MwFramework.ManagerService;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// BBD手动测试参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class BBDManualTestParameter : ParameterBase, ICloneable
    {
        private double z1Offet;

        /// <summary>
        /// Z1开水前补偿
        /// </summary>
        public double Z1Offset
        {
            get { return z1Offet; }
            set { z1Offet = value;  }
        }

        private double z2Offet;

        /// <summary>
        /// Z2开水前补偿
        /// </summary>
        public double Z2Offset
        {
            get { return z2Offet; }
            set { z2Offet = value; }
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
