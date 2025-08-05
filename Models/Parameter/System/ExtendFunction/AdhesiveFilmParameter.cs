using MwFramework.ManagerService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System.ExtendFunction
{
    /// <summary>
    /// 胶膜基准线校准参数
    /// </summary>
    public class AdhesiveFilmParameter : ParameterObservable, IParameterItem
    {
        private double _posX_8inch_Z1 = 0;
        /// <summary>
        /// 8inch用胶膜做基准线调准Z1X
        /// </summary>
        [ParameterInfo("扩展功能一", "8inch用胶膜做基准线调准", "Z1X坐标")]
        public double PosX_8inch_Z1
        {
            get => _posX_8inch_Z1; set
            {
                this.SetParameterValue(ref _posX_8inch_Z1, value);
            }
        }

        private double _posX_8inch_Z2 = 0;
        /// <summary>
        /// 8inch用胶膜做基准线调准Z2X
        /// </summary>
        [ParameterInfo("扩展功能一", "8inch用胶膜做基准线调准", "Z2X坐标")]
        public double PosX_8inch_Z2
        {
            get => _posX_8inch_Z2; set
            {
                this.SetParameterValue(ref _posX_8inch_Z2, value);
            }
        }

        private double _posY_8inch_Z1 = 0;
        /// <summary>
        /// 8inch用胶膜做基准线调准Z1Y坐标
        /// </summary>
        [ParameterInfo("扩展功能一", "8inch用胶膜做基准线调准", "Z1Y坐标")]
        public double PosY_8inch_Z1
        {
            get => _posY_8inch_Z1; set
            {
                this.SetParameterValue(ref _posY_8inch_Z1, value);
            }
        }

        private double _posY_8inch_Z2= 0;
        /// <summary>
        /// 8inch用胶膜做基准线调准Z2Y坐标
        /// </summary>
        [ParameterInfo("扩展功能一", "8inch用胶膜做基准线调准", "Z2Y坐标")]
        public double PosY_8inch_Z2
        {
            get => _posY_8inch_Z2; set
            {
                this.SetParameterValue(ref _posY_8inch_Z2, value);
            }
        }

        private double _cutHigh_8inch_Z1 = 0;
        /// <summary>
        /// 8inch用胶膜做基准线调准Z1切割高度
        /// </summary>
        [ParameterInfo("扩展功能一", "8inch用胶膜做基准线调准", "Z1切割高度")]
        public double CutHigh_8inch_Z1
        {
            get => _cutHigh_8inch_Z1; set
            {
                this.SetParameterValue(ref _cutHigh_8inch_Z1, value);
            }
        }

        private double _cutHigh_8inch_Z2 = 0;
        /// <summary>
        /// 8inch用胶膜做基准线调准Z2切割高度
        /// </summary>
        [ParameterInfo("扩展功能一", "8inch用胶膜做基准线调准", "Z2切割高度")]
        public double CutHigh_8inch_Z2
        {
            get => _cutHigh_8inch_Z2; set
            {
                this.SetParameterValue(ref _cutHigh_8inch_Z2, value);
            }
        }

        private double _cutLength_8inch_Z1 = 5;
        /// <summary>
        /// 8inch用胶膜做基准线调准Z1切割长度
        /// </summary>
        [ParameterInfo("扩展功能一", "8inch用胶膜做基准线调准", "Z1切割长度")]
        public double CutLength_8inch_Z1
        {
            get => _cutLength_8inch_Z1; set
            {
                this.SetParameterValue(ref _cutLength_8inch_Z1, value);
            }
        }

        private double _cutLength_8inch_Z2 = 5;
        /// <summary>
        /// 8inch用胶膜做基准线调准Z2切割长度
        /// </summary>
        [ParameterInfo("扩展功能一", "8inch用胶膜做基准线调准", "Z2切割长度")]
        public double CutLength_8inch_Z2
        {
            get => _cutLength_8inch_Z2; set
            {
                this.SetParameterValue(ref _cutLength_8inch_Z2, value);
            }
        }

        private double _posX_12inch_Z1 = 0;
        /// <summary>
        /// 12inch用胶膜做基准线调准Z1X坐标
        /// </summary>
        [ParameterInfo("扩展功能一", "12inch用胶膜做基准线调准", "Z1X坐标")]
        public double PosX_12inch_Z1
        {
            get => _posX_12inch_Z1; set
            {
                this.SetParameterValue(ref _posX_12inch_Z1, value);
            }
        }

        private double _posX_12inch_Z2 = 0;
        /// <summary>
        /// 12inch用胶膜做基准线调准Z2X坐标
        /// </summary>
        [ParameterInfo("扩展功能一", "12inch用胶膜做基准线调准", "Z2X坐标")]
        public double PosX_12inch_Z2
        {
            get => _posX_12inch_Z2; set
            {
                this.SetParameterValue(ref _posX_12inch_Z2, value);
            }
        }
        private double _posY_12inch_Z1 = 0;
        /// <summary>
        /// 12inch用胶膜做基准线调准Z1Y坐标
        /// </summary>
        [ParameterInfo("扩展功能一", "12inch用胶膜做基准线调准", "Z1Y坐标")]
        public double PosY_12inch_Z1
        {
            get => _posY_12inch_Z1; set
            {
                this.SetParameterValue(ref _posY_12inch_Z1, value);
            }
        }

        private double _posY_12inch_Z2 = 0;
        /// <summary>
        /// 12inch用胶膜做基准线调准Z2Y坐标
        /// </summary>
        [ParameterInfo("扩展功能一", "12inch用胶膜做基准线调准", "Z2Y坐标")]
        public double PosY_12inch_Z2
        {
            get => _posY_12inch_Z2; set
            {
                this.SetParameterValue(ref _posY_12inch_Z2, value);
            }
        }

        private double _cutHigh_12inch_Z1 = 0;
        /// <summary>
        /// 12inch用胶膜做基准线调准Z1切割高度
        /// </summary>
        [ParameterInfo("扩展功能一", "12inch用胶膜做基准线调准", "Z1切割高度")]
        public double CutHigh_12inch_Z1
        {
            get => _cutHigh_12inch_Z1; set
            {
                this.SetParameterValue(ref _cutHigh_12inch_Z1, value);
            }
        }

        private double _cutHigh_12inch_Z2 = 0;
        /// <summary>
        /// 12inch用胶膜做基准线调准Z2切割高度
        /// </summary>
        [ParameterInfo("扩展功能一", "12inch用胶膜做基准线调准", "Z2切割高度")]
        public double CutHigh_12inch_Z2
        {
            get => _cutHigh_12inch_Z2; set
            {
                this.SetParameterValue(ref _cutHigh_12inch_Z2, value);
            }
        }

        private double _cutLength_12inch_Z1 = 5;
        /// <summary>
        /// 12inch用胶膜做基准线调准Z1切割长度
        /// </summary>
        [ParameterInfo("扩展功能一", "12inch用胶膜做基准线调准", "Z1切割长度")]
        public double CutLength_12inch_Z1
        {
            get => _cutLength_12inch_Z1; set
            {
                this.SetParameterValue(ref _cutLength_12inch_Z1, value);
            }
        }

        private double _cutLength_12inch_Z2 = 5;
        /// <summary>
        /// 12inch用胶膜做基准线调准Z2切割长度
        /// </summary>
        [ParameterInfo("扩展功能一", "12inch用胶膜做基准线调准", "Z2切割长度")]
        public double CutLength_12inch_Z2
        {
            get => _cutLength_12inch_Z2; set
            {
                this.SetParameterValue(ref _cutLength_12inch_Z2, value);
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
           return this.MemberwiseClone() as AdhesiveFilmParameter;
        }
    }

}
