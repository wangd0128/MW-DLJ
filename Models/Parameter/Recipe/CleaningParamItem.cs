using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.SecsGem;
using MwFramework.ManagerService;
using MXSDC2023.Models.EnumType;
using System;
using System.Windows;

namespace MXSDC2023.Models.Parameter.Recipe
{
    /// <summary>
    /// 清洗参数
    /// </summary>
    public class CleaningParamItem : ParameterObservable, IRecipeParameter, ICimRecipeItem
    {
        #region Properties

        private WashRecipeItem _washRecipeItem = new WashRecipeItem();

        /// <summary>
        /// 清洗参数
        /// </summary>
        [NeedFindSubPropertys]
        public WashRecipeItem WashRecipeItem
        {
            get
            {
                return _washRecipeItem;
            }
            set
            {
                if (_washRecipeItem != value)
                {
                    this.SetParameterValue(ref _washRecipeItem, value);
                }
            }
        }

        private CutWaterRecipeItem _cutWaterRecipeItem = new CutWaterRecipeItem();

        /// <summary>
        /// 切割水参数
        /// </summary>
        [NeedFindSubPropertys]
        public CutWaterRecipeItem CutWaterRecipeItem
        {
            get
            {
                return _cutWaterRecipeItem;
            }
            set
            {
                if (_cutWaterRecipeItem != value)
                {
                    this.SetParameterValue(ref _cutWaterRecipeItem, value);
                }
            }
        }

        #region 搬运参数

        private double _uvPassingSpeed = 20;
        /// <summary>
        /// 气幕通过速度
        /// </summary>
        [ParameterInfo("清洗参数", "搬运参数", "气幕通过速度")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_38")]
        public double UVPassingSpeed
        {
            get
            {
                return _uvPassingSpeed;
            }
            set
            {
                if (_uvPassingSpeed != value)
                {
                    this.SetParameterValue(ref _uvPassingSpeed, value);
                }
            }
        }

        private double _uvTime = 60;
        /// <summary>
        /// UV照射时间
        /// </summary>
        [ParameterInfo("清洗参数", "搬运参数", "UV照射时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_11")]
        public double UVTime
        {
            get
            {
                return _uvTime;
            }
            set
            {
                if (_uvTime != value)
                {
                    this.SetParameterValue(ref _uvTime, value);
                }
            }
        }

        private double _uvIrraddiation = 500;
        /// <summary>
        /// 照度
        /// </summary>
        [ParameterInfo("清洗参数", "搬运参数", "照度")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_10")]
        public double UVIrraddiation
        {
            get
            {
                return _uvIrraddiation;
            }
            set
            {
                if (_uvIrraddiation != value)
                {
                    this.SetParameterValue(ref _uvIrraddiation, value);
                }
            }
        }

        private bool _uvN2 = false;
        /// <summary>
        /// UVN2
        /// </summary>
        [ParameterInfo("清洗参数", "搬运参数", "UVN2")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_118")]
        public bool UVN2
        {
            get
            {
                return _uvN2;
            }
            set
            {
                if (_uvN2 != value)
                {
                    this.SetParameterValue(ref _uvN2, value);
                }
            }
        }

        #endregion


        #endregion


        public CimPorperty GetPorperties()
        {
            CimHelper cimHelper = new CimHelper();
            return new CimPorperty() { Dic = cimHelper.PorpertiesValue(this), Obj = this };
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IRecipeParameter Clone()
        {
            CleaningParamItem cleaningParamItem = CommonReflectionExtension.DeepCloneRecipe(this) as CleaningParamItem;

            return cleaningParamItem;
        }
    }

    /// <summary>
    /// 将清洗参数剥离出通用清洗参数
    /// </summary>
    public class WashRecipeItem : ParameterObservable, IRecipeParameter, ICimRecipeItem
    {
        #region 清洗参数

        private int _washingTime = 30;
        /// <summary>
        /// 清洗1时间
        /// </summary>
        [ParameterInfo("清洗参数", "清洗参数", "清洗1时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_24")]
        public int WashingTime
        {
            get
            {
                return _washingTime;
            }
            set
            {
                if (_washingTime != value)
                {
                    this.SetParameterValue(ref _washingTime, value);
                }
            }
        }

        private int _washingRPM = 1000;
        /// <summary>
        /// 清洗1转速
        /// </summary>
        [ParameterInfo("清洗参数", "清洗参数", "清洗1转速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_20")]
        public int WashingRPM
        {
            get
            {
                return _washingRPM;
            }
            set
            {
                if (_washingRPM != value)
                {
                    this.SetParameterValue(ref _washingRPM, value);
                }
            }
        }

        private int _rinsingTime = 0;
        /// <summary>
        /// 清洗2时间
        /// </summary>
        [ParameterInfo("清洗参数", "清洗参数", "清洗2时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_25")]
        public int RinsingTime
        {
            get
            {
                return _rinsingTime;
            }
            set
            {
                if (_rinsingTime != value)
                {
                    this.SetParameterValue(ref _rinsingTime, value);
                }
            }
        }

        private int _rinsingRPM = 0;
        /// <summary>
        /// 清洗2转速
        /// </summary>
        [ParameterInfo("清洗参数", "清洗参数", "清洗2转速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_22")]
        public int RinsingRPM
        {
            get
            {
                return _rinsingRPM;
            }
            set
            {
                if (_rinsingRPM != value)
                {
                    this.SetParameterValue(ref _rinsingRPM, value);
                }
            }
        }

        private int _dryingTime = 10;
        /// <summary>
        /// 干燥时间
        /// </summary>
        [ParameterInfo("清洗参数", "清洗参数", "干燥时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_27")]
        public int DryingTime
        {
            get
            {
                return _dryingTime;
            }
            set
            {
                if (_dryingTime != value)
                {
                    this.SetParameterValue(ref _dryingTime, value);
                }
            }
        }

        private int _dryingRPM = 1500;
        /// <summary>
        /// 干燥转速
        /// </summary>
        [ParameterInfo("清洗参数", "清洗参数", "干燥转速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_21")]
        public int DryingRPM
        {
            get
            {
                return _dryingRPM;
            }
            set
            {
                if (_dryingRPM != value)
                {
                    this.SetParameterValue(ref _dryingRPM, value);
                }
            }
        }

        private double _washingStroke = 0;
        /// <summary>
        /// 清洗行程
        /// </summary>
        [ParameterInfo("清洗参数", "清洗参数", "清洗行程")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_28")]
        public double WashingStroke
        {
            get
            {
                return _washingStroke;
            }
            set
            {
                if (_washingStroke != value)
                {
                    this.SetParameterValue(ref _washingStroke, value);
                }
            }
        }

        /// <summary>
        /// 可选退料角度数组
        /// </summary>
        public static string[] ExitAngleArray { get; set; } = { "0", "90", "180", "270" };

        private string _exitAngle = ExitAngleArray[0];
        /// <summary>
        /// 选中退料角度
        /// </summary>
        [ParameterInfo("清洗参数", "清洗参数", "退料角度")]
        public string ExitAngle
        {
            get
            {
                return _exitAngle;
            }
            set
            {
                if (_exitAngle != value)
                {
                    this.SetParameterValue(ref _exitAngle, value);
                }
            }
        }

        #endregion

        public CimPorperty GetPorperties()
        {
            CimHelper cimHelper = new CimHelper();
            return new CimPorperty() { Dic = cimHelper.PorpertiesValue(this), Obj = this };
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IRecipeParameter Clone()
        {
            WashRecipeItem washRecipeItem = CommonReflectionExtension.DeepCloneRecipe(this) as WashRecipeItem;

            return washRecipeItem;
        }
    }

    /// <summary>
    /// 将切割水参数剥离出通用清洗参数
    /// </summary>

    public class CutWaterRecipeItem : ParameterObservable, IRecipeParameter, ICimRecipeItem
    {
        #region 切割水流量

        private double _waterFlowBladeZ1 = 1.2;
        /// <summary>
        /// Z1-Blade切割水流量
        /// </summary>
        [ParameterInfo("清洗参数", "切割水流量", "Z1-Blade")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_140")]
        public double WaterFlowBladeZ1
        {
            get
            {
                return _waterFlowBladeZ1;
            }
            set
            {
                if (_waterFlowBladeZ1 != value)
                {
                    this.SetParameterValue(ref _waterFlowBladeZ1, value);
                }
            }
        }

        private double _waterFlowBladeZ1Min = 0.5;
        /// <summary>
        /// Z1-Blade切割水流量下限
        /// </summary>
        [ParameterInfo("清洗参数", "切割水流量", "Z1-Blade下限设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_152")]
        public double WaterFlowBladeZ1Min
        {
            get
            {
                return _waterFlowBladeZ1Min;
            }
            set
            {
                if (_waterFlowBladeZ1Min != value)
                {
                    this.SetParameterValue(ref _waterFlowBladeZ1Min, value);
                }
            }
        }

        private double _waterFlowShowerZ1 = 1;
        /// <summary>
        /// Z1-Shower切割水流量
        /// </summary>
        [ParameterInfo("清洗参数", "切割水流量", "Z1-Shower")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_141")]
        public double WaterFlowShowerZ1
        {
            get
            {
                return _waterFlowShowerZ1;
            }
            set
            {
                if (_waterFlowShowerZ1 != value)
                {
                    this.SetParameterValue(ref _waterFlowShowerZ1, value);
                }
            }
        }

        private double _waterFlowShowerZ1Min = 0.5;
        /// <summary>
        /// Z1-Shower切割水流量下限
        /// </summary>
        [ParameterInfo("清洗参数", "切割水流量", "Z1-Shower下限设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_153")]
        public double WaterFlowShowerZ1Min
        {
            get
            {
                return _waterFlowShowerZ1Min;
            }
            set
            {
                if (_waterFlowShowerZ1Min != value)
                {
                    this.SetParameterValue(ref _waterFlowShowerZ1Min, value);
                }
            }
        }

        private double _waterFlowSprayZ1 = 1;
        /// <summary>
        /// Z1-Spray切割水流量
        /// </summary>
        [ParameterInfo("清洗参数", "切割水流量", "Z1-Spray")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_142")]
        public double WaterFlowSprayZ1
        {
            get
            {
                return _waterFlowSprayZ1;
            }
            set
            {
                if (_waterFlowSprayZ1 != value)
                {
                    this.SetParameterValue(ref _waterFlowSprayZ1, value);
                }
            }
        }

        private double _waterFlowSprayZ1Min = 0;
        /// <summary>
        /// Z1-Spray切割水流量下限
        /// </summary>
        [ParameterInfo("清洗参数", "切割水流量", "Z1-Spray下限设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_154")]
        public double WaterFlowSprayZ1Min
        {
            get
            {
                return _waterFlowSprayZ1Min;
            }
            set
            {
                if (_waterFlowSprayZ1Min != value)
                {
                    this.SetParameterValue(ref _waterFlowSprayZ1Min, value);
                }
            }
        }

        private double _waterFlowBladeZ2 = 1.2;
        /// <summary>
        /// Z2-Blade切割水流量
        /// </summary>
        [ParameterInfo("清洗参数", "切割水流量", "Z2-Blade")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_143")]
        public double WaterFlowBladeZ2
        {
            get
            {
                return _waterFlowBladeZ2;
            }
            set
            {
                if (_waterFlowBladeZ2 != value)
                {
                    this.SetParameterValue(ref _waterFlowBladeZ2, value);
                }
            }
        }

        private double _waterFlowBladeZ2Min = 0.5;
        /// <summary>
        /// Z2-Blade切割水流量下限
        /// </summary>
        [ParameterInfo("清洗参数", "切割水流量", "Z2-Blade下限设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_155")]
        public double WaterFlowBladeZ2Min
        {
            get
            {
                return _waterFlowBladeZ2Min;
            }
            set
            {
                if (_waterFlowBladeZ2Min != value)
                {
                    this.SetParameterValue(ref _waterFlowBladeZ2Min, value);
                }
            }
        }

        private double _waterFlowShowerZ2 = 1;
        /// <summary>
        /// Z2-Shower切割水流量
        /// </summary>
        [ParameterInfo("清洗参数", "切割水流量", "Z2-Shower")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_144")]
        public double WaterFlowShowerZ2
        {
            get
            {
                return _waterFlowShowerZ2;
            }
            set
            {
                if (_waterFlowShowerZ2 != value)
                {
                    this.SetParameterValue(ref _waterFlowShowerZ2, value);
                }
            }
        }

        private double _waterFlowShowerZ2Min = 0.5;
        /// <summary>
        /// Z2-Shower切割水流量下限
        /// </summary>
        [ParameterInfo("清洗参数", "切割水流量", "Z2-Shower下限设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_156")]
        public double WaterFlowShowerZ2Min
        {
            get
            {
                return _waterFlowShowerZ2Min;
            }
            set
            {
                if (_waterFlowShowerZ2Min != value)
                {
                    this.SetParameterValue(ref _waterFlowShowerZ2Min, value);
                }
            }
        }

        private double _waterFlowSprayZ2 = 1;
        /// <summary>
        /// Z2-Spray切割水流量
        /// </summary>
        [ParameterInfo("清洗参数", "切割水流量", "Z2-Spray")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_145")]
        public double WaterFlowSprayZ2
        {
            get
            {
                return _waterFlowSprayZ2;
            }
            set
            {
                this.SetParameterValue(ref _waterFlowSprayZ2, value);
            }
        }

        private double _waterFlowSprayZ2Min = 0;
        /// <summary>
        /// Z2-Spray切割水流量下限
        /// </summary>
        [ParameterInfo("清洗参数", "切割水流量", "Z2-Spray下限设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_157")]
        public double WaterFlowSprayZ2Min
        {
            get
            {
                return _waterFlowSprayZ2Min;
            }
            set
            {
                this.SetParameterValue(ref _waterFlowSprayZ2Min, value);
            }
        }

        #endregion

        public CimPorperty GetPorperties()
        {
            CimHelper cimHelper = new CimHelper();
            return new CimPorperty() { Dic = cimHelper.PorpertiesValue(this), Obj = this };
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IRecipeParameter Clone()
        {
            CutWaterRecipeItem cutWaterRecipeItem = CommonReflectionExtension.DeepCloneRecipe(this) as CutWaterRecipeItem;

            return cutWaterRecipeItem;
        }
    }
}
