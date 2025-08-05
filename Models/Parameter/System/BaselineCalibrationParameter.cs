using MwFramework.ManagerService;
using MXSDC2023.Models.EnumType;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 基准线调整参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class BaselineCalibrationParameter : ParameterBase
    {
        /// <summary>
        /// 基准线调整参数设定
        /// </summary>
        public BaselineCalibrationParameterItem BaseLineItem { get; set; } = new BaselineCalibrationParameterItem();

        /// <summary>
        /// 胶膜基准线校准
        /// </summary>
        public SheetBaseLineCalibParameterItem SheetBaseLineItem { get; set; } = new SheetBaseLineCalibParameterItem();

        /// <summary>
        /// 参数拷贝
        /// </summary>
        /// <param name="source">目标对象</param>
        public override void Copy(IParameter source)
        {
            BaselineCalibrationParameter setting = source as BaselineCalibrationParameter;
            if (setting != null)
            {
                BaseLineItem = setting.BaseLineItem.Clone() as BaselineCalibrationParameterItem;
                SheetBaseLineItem = setting.SheetBaseLineItem.Clone() as SheetBaseLineCalibParameterItem;
            }
        }
    }

    /// <summary>
    /// 基准线调整参数
    /// </summary>
    public class BaselineCalibrationParameterItem : ParameterObservable, IParameterItem
    {
        private MainAxis selectAxis = MainAxis.Z1;
        private WaferShape shape = WaferShape.Round;
        private double xLength = 100;
        private double thickness = 1;
        private double spinnerSpeedZ1 = 30000;
        private double spinnerSpeedZ2 = 30000;
        private double z1Height = 5;
        private double z2Height = 5;
        private double tapeThickness = 0.07;
        private double cutSpeed = 10;

        /// <summary>
        /// 切割方法
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "切割方法")]
        public MainAxis SelectAxis
        {
            get => selectAxis;
            set
            {
                this.SetParameterValue(ref selectAxis, value);
            }
        }

        /// <summary>
        /// 加工物形状
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "加工物形状")]
        public WaferShape Shape
        {
            get => shape;
            set
            {
                this.SetParameterValue(ref shape, value);
            }
        }

        /// <summary>
        /// 加工物尺寸（X方向切割行程）
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "加工物尺寸")]
        public double XLength
        {
            get => xLength;
            set
            {
                this.SetParameterValue(ref xLength, value);
            }
        }

        /// <summary>
        /// 加工物厚度
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "加工物厚度")]
        public double Thickness
        {
            get => thickness;
            set
            {
                this.SetParameterValue(ref thickness, value);
            }
        }

        /// <summary>
        /// Z1主轴转速
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "Z1主轴转速")]
        public double SpinnerSpeedZ1
        {
            get => spinnerSpeedZ1;
            set
            {
                this.SetParameterValue(ref spinnerSpeedZ1, value);
            }
        }

        /// <summary>
        /// Z2主轴转速
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "Z2主轴转速")]
        public double SpinnerSpeedZ2
        {
            get => spinnerSpeedZ2;
            set
            {
                this.SetParameterValue(ref spinnerSpeedZ2, value);
            }
        }

        /// <summary>
        /// Z1刀片高度
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "Z1刀片高度")]
        public double Z1Height
        {
            get => z1Height;
            set
            {
                this.SetParameterValue(ref z1Height, value);
            }
        }

        /// <summary>
        /// Z2刀片高度
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "Z2刀片高度")]
        public double Z2Height
        {
            get => z2Height;
            set
            {
                this.SetParameterValue(ref z2Height, value);
            }
        }

        /// <summary>
        /// 膜厚
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "膜厚")]
        public double TapeThickness
        {
            get => tapeThickness;
            set
            {
                this.SetParameterValue(ref tapeThickness, value);
            }
        }

        /// <summary>
        /// 进刀速度
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "进刀速度")]
        public double CutSpeed
        {
            get => cutSpeed;
            set
            {
                this.SetParameterValue(ref cutSpeed, value);
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>浅表</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IParameterItem;
        }
    }

    /// <summary>
    /// 胶膜基准线校准
    /// </summary>
    public class SheetBaseLineCalibParameterItem : ParameterObservable, IParameterItem
    {
        private MainAxis selectAxis = MainAxis.Z1;
        private double thickness = 1;
        private double spinnerSpeedZ1 = 30000;
        private double spinnerSpeedZ2 = 30000;
        private double z1Height = 5;
        private double z2Height = 5;
        private double tapeThickness = 0.07;
        private double cutSpeed = 10;
        /// <summary>
        /// 切割方法
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "切割方法")]
        public MainAxis SelectAxis
        {
            get => selectAxis;
            set
            {
                this.SetParameterValue(ref selectAxis, value);
            }
        }

        /// <summary>
        /// 加工物厚度
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "加工物厚度")]
        public double Thickness
        {
            get => thickness;
            set
            {
                this.SetParameterValue(ref thickness, value);
            }
        }

        /// <summary>
        /// 膜厚
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "膜厚")]
        public double TapeThickness
        {
            get => tapeThickness;
            set
            {
                this.SetParameterValue(ref tapeThickness, value);
            }
        }

        /// <summary>
        /// Z1主轴转速
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "Z1主轴转速")]
        public double SpinnerSpeedZ1
        {
            get => spinnerSpeedZ1;
            set
            {
                this.SetParameterValue(ref spinnerSpeedZ1, value);
            }
        }

        /// <summary>
        /// Z2主轴转速
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "Z2主轴转速")]
        public double SpinnerSpeedZ2
        {
            get => spinnerSpeedZ2;
            set
            {
                this.SetParameterValue(ref spinnerSpeedZ2, value);
            }
        }

        /// <summary>
        /// Z1刀片高度
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "Z1刀片高度")]
        public double Z1Height
        {
            get => z1Height;
            set
            {
                this.SetParameterValue(ref z1Height, value);
            }
        }

        /// <summary>
        /// Z2刀片高度
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "Z2刀片高度")]
        public double Z2Height
        {
            get => z2Height;
            set
            {
                this.SetParameterValue(ref z2Height, value);
            }
        }

        /// <summary>
        /// 进刀速度
        /// </summary>
        [ParameterInfo("刀片维护", "基准线校准", "进刀速度")]
        public double CutSpeed
        {
            get => cutSpeed;
            set
            {
                this.SetParameterValue(ref cutSpeed, value);
            }
        }

        /// <summary>
        /// 参数复制
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            return MemberwiseClone() as IParameterItem;
        }
    }
}
