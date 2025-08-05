using Maxwell.SemiFramework.SecsGem;
using MwFramework.ManagerService;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MXSDC2023.Models.Parameter.System.ExtendFunction
{
    /// <summary>
    /// 子磨刀台测高参数
    /// </summary>
    public class SubCTSetupParameterItem : ParameterObservable, IParameterItem
    {
        private double _z1SubCTX = 0;
        private double _z1SubCTY = 0;
        private double _z2SubCTX = 0;
        private double _z2SubCTY = 0;
        private double _z1SubCTSetupAPos_X = 0;
        private double _z1SubCTSetupAPos_Y = 0;
        private double _z1SubCTSetupBPos_X = 0;
        private double _z1SubCTSetupBPos_Y = 0;
        private double _z2SubCTSetupAPos_X = 0;
        private double _z2SubCTSetupAPos_Y = 0;
        private double _z2SubCTSetupBPos_X = 0;
        private double _z2SubCTSetupBPos_Y = 0;
        private double _step_X = 0.1;
        private double _step_Y = 0.1;
        private double xIndex = 0;
        private double yIndex = 0;
        private double xIndex2 = 0;
        private double yIndex2 = 0;

        /// <summary>
        /// Z1子磨刀台中心坐标X
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Z1-Sub C/T中心位置 X")]
        public double Z1SubCTX
        {
            get => _z1SubCTX; set
            {
                this.SetParameterValue(ref _z1SubCTX, value);
            }
        }

        /// <summary>
        /// Z1子磨刀台中心坐标Y
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Z1-Sub C/T中心位置 Y")]
        public double Z1SubCTY
        {
            get => _z1SubCTY; set
            {
                this.SetParameterValue(ref _z1SubCTY, value);
            }
        }

        /// <summary>
        /// Z2子磨刀台中心坐标X
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Z2-Sub C/T中心位置 X")]
        public double Z2SubCTX
        {
            get => _z2SubCTX; set
            {
                this.SetParameterValue(ref _z2SubCTX, value);
            }
        }

        /// <summary>
        /// Z2子磨刀台中心坐标Y
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Z2-Sub C/T中心位置 X")]
        public double Z2SubCTY
        {
            get => _z2SubCTY; set
            {
                this.SetParameterValue(ref _z2SubCTY, value);
            }
        }

        /// <summary>
        /// Z1磨刀板测高A点X
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Z1-Sub C/T-A点 X")]
        public double Z1SubCTSetupAPos_X
        {
            get => _z1SubCTSetupAPos_X; set
            {
                this.SetParameterValue(ref _z1SubCTSetupAPos_X, value);
            }
        }

        /// <summary>       
        /// Z1磨刀板测高A点Y
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Z1-Sub C/T-A点 Y")]
        public double Z1SubCTSetupAPos_Y
        {
            get => _z1SubCTSetupAPos_Y; set
            {
                this.SetParameterValue(ref _z1SubCTSetupAPos_Y, value);
            }
        }

        /// <summary>
        /// Z1磨刀板测高B点X
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Z1-Sub C/T-B点 X")]
        public double Z1SubCTSetupBPos_X
        {
            get => _z1SubCTSetupBPos_X; set
            {
                this.SetParameterValue(ref _z1SubCTSetupBPos_X, value);
            }
        }

        /// <summary>
        /// Z1磨刀板测高B点Y
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Z1-Sub C/T-B点 Y")]
        public double Z1SubCTSetupBPos_Y
        {
            get => _z1SubCTSetupBPos_Y; set
            {
                this.SetParameterValue(ref _z1SubCTSetupBPos_Y, value);
            }
        }

        /// <summary>
        /// Z2磨刀板测高A点X
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Z2-Sub C/T-A点 X")]
        public double Z2SubCTSetupAPos_X
        {
            get => _z2SubCTSetupAPos_X; set
            {
                this.SetParameterValue(ref _z2SubCTSetupAPos_X, value);
            }
        }

        /// <summary>
        /// Z2磨刀板测高A点Y
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Z2-Sub C/T-A点 Y")]
        public double Z2SubCTSetupAPos_Y
        {
            get => _z2SubCTSetupAPos_Y; set
            {
                this.SetParameterValue(ref _z2SubCTSetupAPos_Y, value);
            }
        }

        /// <summary>
        /// Z2磨刀板测高B点X
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Z2-Sub C/T-B点 X")]
        public double Z2SubCTSetupBPos_X
        {
            get => _z2SubCTSetupBPos_X; set
            {
                this.SetParameterValue(ref _z2SubCTSetupBPos_X, value);
            }
        }

        /// <summary>
        /// Z2磨刀板测高B点Y
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Z2-Sub C/T-B点 Y")]
        public double Z2SubCTSetupBPos_Y
        {
            get => _z2SubCTSetupBPos_Y; set
            {
                this.SetParameterValue(ref _z2SubCTSetupBPos_Y, value);
            }
        }

        /// <summary>
        /// Z1磨刀板测高开始点X
        /// </summary>
        [CimIgnore]
        [XmlIgnore]
        public double Z1SubCTSetupStartPos_X
        {
            get => Math.Min(_z1SubCTSetupAPos_X,_z1SubCTSetupBPos_X);
        }

        /// <summary>
        /// Z1磨刀板测高开始点Y
        /// </summary>
        [CimIgnore]
        [XmlIgnore]
        public double Z1SubCTSetupStartPos_Y
        {
            get => Math.Min(_z1SubCTSetupAPos_Y, _z1SubCTSetupBPos_Y);
        }

        /// <summary>
        /// Z1磨刀板测高结束点X
        /// </summary>
        [CimIgnore]
        [XmlIgnore]
        public double Z1SubCTSetupEndPos_X
        {
            get => Math.Max(_z1SubCTSetupAPos_X, _z1SubCTSetupBPos_X);
        }

        /// <summary>
        /// Z1磨刀板测高结束点Y
        /// </summary>
        [CimIgnore]
        [XmlIgnore]
        public double Z1SubCTSetupEndPos_Y
        {
            get => Math.Max(_z1SubCTSetupAPos_Y, _z1SubCTSetupBPos_Y);
        }

        /// <summary>
        /// Z2磨刀板测高开始点X
        /// </summary>
        [CimIgnore]
        [XmlIgnore]
        public double Z2SubCTSetupStartPos_X
        {
            get => Math.Min(_z2SubCTSetupAPos_X, _z2SubCTSetupBPos_X);
        }

        /// <summary>
        /// Z2磨刀板测高开始点X
        /// </summary>
        [CimIgnore]
        [XmlIgnore]
        public double Z2SubCTSetupStartPos_Y
        {
            get => Math.Min(_z2SubCTSetupAPos_Y, _z2SubCTSetupBPos_Y);
        }

        /// <summary>
        /// Z2磨刀板测高结束点X
        /// </summary>
        [CimIgnore]
        [XmlIgnore]
        public double Z2SubCTSetupEndPos_X
        {
            get => Math.Max(_z2SubCTSetupAPos_X, _z2SubCTSetupBPos_X);
        }

        /// <summary>
        /// Z2磨刀板测高结束点Y
        /// </summary>
        [CimIgnore]
        [XmlIgnore]
        public double Z2SubCTSetupEndPos_Y
        {
            get => Math.Max(_z2SubCTSetupAPos_Y, _z2SubCTSetupBPos_Y);
        }

        /// <summary>
        /// X测高步进
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "X步进")]
        public double Step_X
        {
            get => _step_X; set
            {
                this.SetParameterValue(ref _step_X, value);
            }
        }

        /// <summary>
        /// Y测高步进
        /// </summary>
        [ParameterInfo("扩展功能二", "磨刀板测高参数设置", "Y步进")]
        public double Step_Y
        {
            get => _step_Y; set
            {
                this.SetParameterValue(ref _step_Y, value);
            }
        }

        /// <summary>
        /// Z1上次磨刀板测高结束x
        /// </summary>
        [CimIgnore]
        public double XSubCTSetupPos
        {
            get => xIndex; set
            {
                xIndex = value;
            }
        }

        /// <summary>
        /// Z1上次磨刀板测高结束Y
        /// </summary>
        [CimIgnore]
        public double YSubCTSetupPos
        {
            get => yIndex; set
            {
                yIndex = value;
            }
        }

        /// <summary>
        /// Z2上次磨刀板测高结束X
        /// </summary>
        [CimIgnore]
        public double X2SubCTSetupPos
        {
            get => xIndex2; set
            {
                xIndex2 = value;
            }
        }

        /// <summary>
        /// Z2上次磨刀板测高结束Y
        /// </summary>
        [CimIgnore]
        public double Y2SubCTSetupPos
        {
            get => yIndex2; set
            {
                yIndex2 = value;
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IParameterItem;
        }
    }
}
