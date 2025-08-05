using Maxwell.SemiFramework.Data.Common;
using MwFramework.ManagerService;
using MXSDC2023.BLL.Cim;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 清洗参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class WashParameter : ParameterBase
    {
        public WashParameterItem Item { get; set; } = new WashParameterItem();

        public override void Copy(IParameter source)
        {
            WashParameter washParameter = source as WashParameter;

            if (washParameter != null)
            {
                Item = washParameter.Item.Clone() as WashParameterItem;
            }
        }
    }

    /// <summary>
    /// 清洗参数Item
    /// </summary>
    public class WashParameterItem : PropertyChangedBase, IParameterItem
    {
        /// <summary>
        /// 切割水参数配置
        /// </summary>
        [NeedFindSubPropertys]
        public CutWaterSetUpItem CutWaterSetUpItem
        {
            get => _cutWaterSetUpItem;
            set
            {
                if (_cutWaterSetUpItem != value)
                {
                    _cutWaterSetUpItem = value;
                    OnPropertyChanged(nameof(CutWaterSetUpItem));
                }
            }
        }

        /// <summary>
        /// 清洗参数配置
        /// </summary>
        [NeedFindSubPropertys]
        public WashSetUpItem WashSetUpItem
        {
            get => _washSetUpItem;
            set
            {
                if (_washSetUpItem != value)
                {
                    _washSetUpItem = value;
                    OnPropertyChanged(nameof(WashSetUpItem));
                }
            }
        }

        /// <summary>
        /// 水工艺参数动作设定
        /// </summary>
        public WaterProcessParameters WaterProcessParameters
        {
            get => _waterProcessParameters;
            set
            {
                if (_waterProcessParameters != value)
                {
                    _waterProcessParameters = value;
                    OnPropertyChanged(nameof(WaterProcessParameters));
                }
            }
        }

        private CutWaterSetUpItem _cutWaterSetUpItem = new CutWaterSetUpItem();
        private WashSetUpItem _washSetUpItem = new WashSetUpItem();
        private WaterProcessParameters _waterProcessParameters = new WaterProcessParameters();

        public IParameterItem Clone()
        {
            WashParameterItem clone = new WashParameterItem();

            clone.CutWaterSetUpItem = this.CutWaterSetUpItem.Clone() as CutWaterSetUpItem;
            clone.WashSetUpItem = this.WashSetUpItem.Clone() as WashSetUpItem;
            clone.WaterProcessParameters = this.WaterProcessParameters.Clone() as WaterProcessParameters;

            return clone;
        }
    }

    /// <summary>
    /// 切割水参数
    /// </summary>
    public class CutWaterSetUpItem : ParameterObservable, IParameterItem
    {
        private double _waterFlowBladeZ1 = 1.2;

        /// <summary>
        /// Z1-Blade
        /// </summary>
        [ParameterInfo("扩展功能三", "切割水参数", "Z1-Blade")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_140")]
        public double WaterFlowBladeZ1
        {
            get
            {
                return _waterFlowBladeZ1;
            }

            set
            {
                this.SetParameterValue(ref _waterFlowBladeZ1, value);
                CimReport.Instance.SVIDPropertyReport(this, nameof(WaterFlowBladeZ1));
            }
        }

        private double _waterFlowBladeZ1LowerLimit = 0.5;

        /// <summary>
        /// Z1-Blade下限设定
        /// </summary>
        [ParameterInfo("扩展功能三", "切割水参数", "Z1-Blade下限设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_152")]
        public double WaterFlowBladeZ1LowerLimit
        {
            get
            {
                return _waterFlowBladeZ1LowerLimit;
            }

            set
            {
                this.SetParameterValue(ref _waterFlowBladeZ1LowerLimit, value);
            }
        }

        private double _waterFlowShowerZ1 = 1;

        /// <summary>
        /// Z1-Shower
        /// </summary>
        [ParameterInfo("扩展功能三", "切割水参数", "Z1-Shower")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_141")]
        public double WaterFlowShowerZ1
        {
            get
            {
                return _waterFlowShowerZ1;
            }

            set
            {
                this.SetParameterValue(ref _waterFlowShowerZ1, value);
                CimReport.Instance.SVIDPropertyReport(this, nameof(WaterFlowShowerZ1));
            }
        }

        private double _waterFlowShowerZ1LowerLimit = 0.5;

        /// <summary>
        /// Z1-Shower下限设定
        /// </summary>
        [ParameterInfo("扩展功能三", "切割水参数", "Z1-Shower下限设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_153")]
        public double WaterFlowShowerZ1LowerLimit
        {
            get
            {
                return _waterFlowShowerZ1LowerLimit;
            }

            set
            {
                this.SetParameterValue(ref _waterFlowShowerZ1LowerLimit, value);
            }
        }

        private double _waterFlowSprayZ1 = 1;

        /// <summary>
        /// Z1-Spray
        /// </summary>
        [ParameterInfo("扩展功能三", "切割水参数", "Z1-Spray")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_142")]
        public double WaterFlowSprayZ1
        {
            get
            {
                return _waterFlowSprayZ1;
            }

            set
            {
                this.SetParameterValue(ref _waterFlowSprayZ1, value);
                CimReport.Instance.SVIDPropertyReport(this, nameof(WaterFlowSprayZ1));
            }
        }

        private double _waterFlowSprayZ1LowerLimit = 0.5;

        /// <summary>
        /// Z1-Spray下限设定
        /// </summary>
        [ParameterInfo("扩展功能三", "切割水参数", "Z1-Spray下限设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_154")]
        public double WaterFlowSprayZ1LowerLimit
        {
            get
            {
                return _waterFlowSprayZ1LowerLimit;
            }

            set
            {
                this.SetParameterValue(ref _waterFlowSprayZ1LowerLimit, value);
            }
        }

        private double _waterFlowBladeZ2 = 1.2;

        /// <summary>
        /// Z2-Blade
        /// </summary>
        [ParameterInfo("扩展功能三", "切割水参数", "Z2-Blade")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_143")]
        public double WaterFlowBladeZ2
        {
            get
            {
                return _waterFlowBladeZ2;
            }

            set
            {
                this.SetParameterValue(ref _waterFlowBladeZ2, value);
                CimReport.Instance.SVIDPropertyReport(this, nameof(WaterFlowBladeZ2));
            }
        }

        private double _waterFlowBladeZ2LowerLimit = 0.5;

        /// <summary>
        /// Z2-Blade下限设定
        /// </summary>
        [ParameterInfo("扩展功能三", "切割水参数", "Z2-Blade下限设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_155")]
        public double WaterFlowBladeZ2LowerLimit
        {
            get
            {
                return _waterFlowBladeZ2LowerLimit;
            }

            set
            {
                this.SetParameterValue(ref _waterFlowBladeZ2LowerLimit, value);
            }
        }

        private double _waterFlowShowerZ2 = 1;

        /// <summary>
        /// Z2-Shower
        /// </summary>
        [ParameterInfo("扩展功能三", "切割水参数", "Z2-Shower")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_144")]
        public double WaterFlowShowerZ2
        {
            get
            {
                return _waterFlowShowerZ2;
            }

            set
            {
                this.SetParameterValue(ref _waterFlowShowerZ2, value);
                CimReport.Instance.SVIDPropertyReport(this, nameof(WaterFlowShowerZ2));
            }
        }

        private double _waterFlowShowerZ2LowerLimit = 0.5;

        /// <summary>
        /// Z2-Shower下限设定
        /// </summary>
        [ParameterInfo("扩展功能三", "切割水参数", "Z2-Shower下限设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_156")]
        public double WaterFlowShowerZ2LowerLimit
        {
            get
            {
                return _waterFlowShowerZ2LowerLimit;
            }

            set
            {
                this.SetParameterValue(ref _waterFlowShowerZ2LowerLimit, value);
            }
        }

        private double _waterFlowSprayZ2 = 1;

        /// <summary>
        /// Z2-Spray
        /// </summary>
        [ParameterInfo("扩展功能三", "切割水参数", "Z2-Spray")]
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
                CimReport.Instance.SVIDPropertyReport(this, nameof(WaterFlowSprayZ2));
            }
        }

        private double _waterFlowSprayZ2LowerLimit = 0.5;

        /// <summary>
        /// Z2-Spray下限设定
        /// </summary>
        [ParameterInfo("扩展功能三", "切割水参数", "Z2-Spray下限设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_157")]
        public double WaterFlowSprayZ2LowerLimit
        {
            get
            {
                return _waterFlowSprayZ2LowerLimit;
            }

            set
            {
                this.SetParameterValue(ref _waterFlowSprayZ2LowerLimit, value);
            }
        }

        public IParameterItem Clone()
        {
            CutWaterSetUpItem clone = new CutWaterSetUpItem();

            ReflectionExtension.PropertyCopy(clone, this);

            return clone;
        }
    }

    /// <summary>
    /// 清洗水参数
    /// </summary>
    public class WashSetUpItem : ParameterObservable, IParameterItem
    {
        /// <summary>
        /// 可选退料角度数组
        /// </summary>
        public static string[] ExitAngleArray { get; set; } = { "0", "90", "180", "270" };

        /// <summary>
        /// 清洗时间1
        /// </summary>
        [ParameterInfo("参数维护", "清洗参数", "清洗时间1")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_24")]
        public int WashingTime
        {
            get => _washingTime;
            set
            {
                if (_washingTime != value)
                {
                    SetParameterValue(ref _washingTime, value);
                }
            }
        }

        /// <summary>
        /// 清洗时间2
        /// </summary>
        [ParameterInfo("参数维护", "清洗参数", "清洗时间2")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_25")]
        public int RinsingTime
        {
            get => _rinsingTime;
            set
            {
                if (_rinsingTime != value)
                {
                    SetParameterValue(ref _rinsingTime, value);
                }
            }
        }

        /// <summary>
        /// 干燥时间
        /// </summary>
        [ParameterInfo("参数维护", "清洗参数", "干燥时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_27")]
        public int DryingTime
        {
            get => _dryingTime;
            set
            {
                if (_dryingTime != value)
                {
                    SetParameterValue(ref _dryingTime, value);
                }
            }
        }

        /// <summary>
        /// 清洗转速1
        /// </summary>
        [ParameterInfo("参数维护", "清洗参数", "清洗转速1")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_20")]
        public int WashingRPM
        {
            get => _washingRPM;
            set
            {
                if (_washingRPM != value)
                {
                    SetParameterValue(ref _washingRPM, value);
                }
            }
        }

        /// <summary>
        /// 清洗转速2
        /// </summary>
        [ParameterInfo("参数维护", "清洗参数", "清洗转速2")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_22")]
        public int RinsingRPM
        {
            get => _rinsingRPM;
            set
            {
                if (_rinsingRPM != value)
                {
                    SetParameterValue(ref _rinsingRPM, value);
                }
            }
        }

        /// <summary>
        /// 干燥转速
        /// </summary>
        [ParameterInfo("参数维护", "清洗参数", "干燥转速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_21")]
        public int DryingRPM
        {
            get => _dryingRPM;
            set
            {
                if (_dryingRPM != value)
                {
                    SetParameterValue(ref _dryingRPM, value);
                }
            }
        }

        /// <summary>
        /// 清洗行程
        /// </summary>
        [ParameterInfo("参数维护", "清洗参数", "清洗行程")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_28")]
        public double WashingStroke
        {
            get => _washingStroke;
            set
            {
                if (_washingStroke != value)
                {
                    SetParameterValue(ref _washingStroke, value);
                }
            }
        }

        /// <summary>
        /// 选中退料角度
        /// </summary>
        [ParameterInfo("参数维护", "清洗参数", "选中退料角度")]
        public string ExitAngle
        {
            get => _exitAngle;
            set
            {
                if (_exitAngle != value)
                {
                    SetParameterValue(ref _exitAngle, value);
                }
            }
        }

        private int _washingTime = 30;
        private int _rinsingTime = 0;
        private int _dryingTime = 10;
        private int _washingRPM = 1000;
        private int _rinsingRPM = 0;
        private int _dryingRPM = 1500;
        private double _washingStroke = 0;
        private string _exitAngle = ExitAngleArray[0];

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>克隆参数</returns>
        public IParameterItem Clone()
        {
            WashSetUpItem clone = new WashSetUpItem();

            ReflectionExtension.PropertyCopy(clone, this);

            return clone;
        }
    }

    /// <summary>
    /// 水工艺参数动作设定
    /// </summary>
    public class WaterProcessParameters : ParameterObservable, IParameterItem
    {
        private bool iding_CutWater = false;

        /// <summary>
        /// 待机时切割水
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "待机时切割水")]
        public bool Iding_CutWater
        {
            get => iding_CutWater;
            set
            {
                this.SetParameterValue(ref iding_CutWater, value);
            }
        }


        private bool iding_AirCurtain = false;

        /// <summary>
        /// 待机时气帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "待机时气帘")]
        public bool Iding_AirCurtain
        {
            get => iding_AirCurtain; set
            {
                this.SetParameterValue(ref iding_AirCurtain, value);
            }
        }

        private bool iding_WaterCurtain = false;

        /// <summary>
        /// 待机时水帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "待机时水帘")]
        public bool Iding_WaterCurtain
        {
            get => iding_WaterCurtain; set
            {
                this.SetParameterValue(ref iding_WaterCurtain, value);
            }
        }

        private bool autoStart_CutWater = false;

        /// <summary>
        /// 全自动开始时切割水
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "全自动开始时切割水")]
        public bool AutoStart_CutWater
        {
            get => autoStart_CutWater; set
            {
                this.SetParameterValue(ref autoStart_CutWater, value);
            }
        }

        private bool autoStart_AirCurtain = true;

        /// <summary>
        /// 全自动开始时气帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "全自动开始时气帘")]
        public bool AutoStart_AirCurtain
        {
            get => autoStart_AirCurtain; set
            {
                this.SetParameterValue(ref autoStart_AirCurtain, value);
            }
        }

        private bool autoStart_WaterCurtain = false;

        /// <summary>
        /// 全自动开始时水帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "全自动开始时水帘")]
        public bool AutoStart_WaterCurtain
        {
            get => autoStart_WaterCurtain; set
            {
                this.SetParameterValue(ref autoStart_WaterCurtain, value);
            }
        }

        private bool align_CutWater = false;

        /// <summary>
        /// 对准时切割水
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "对准时切割水")]
        public bool Align_CutWater
        {
            get => align_CutWater; set
            {
                this.SetParameterValue(ref align_CutWater, value);
            }
        }

        private bool align_AirCurtain = true;

        /// <summary>
        /// 对准时气帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "对准时气帘")]
        public bool Align_AirCurtain
        {
            get => align_AirCurtain; set
            {
                this.SetParameterValue(ref align_AirCurtain, value);
            }
        }

        private bool align_WaterCurtain = false;

        /// <summary>
        /// 对准时水帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "对准时水帘")]
        public bool Align_WaterCurtain
        {
            get => align_WaterCurtain; set
            {
                this.SetParameterValue(ref align_WaterCurtain, value);
            }
        }

        private bool cut_CutWater = true;

        /// <summary>
        /// 切割时切割水
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "切割时切割水")]
        public bool Cut_CutWater
        {
            get => cut_CutWater; set
            {
                this.SetParameterValue(ref cut_CutWater, value);
            }
        }

        private bool cut_AirCurtain = false;

        /// <summary>
        /// 切割时气帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "切割时气帘")]
        public bool Cut_AirCurtain
        {
            get => cut_AirCurtain; set
            {
                this.SetParameterValue(ref cut_AirCurtain, value);
            }
        }

        private bool cut_WaterCurtain = true;

        /// <summary>
        /// 切割时水帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "切割时水帘")]
        public bool Cut_WaterCurtain
        {
            get => cut_WaterCurtain; set
            {
                this.SetParameterValue(ref cut_WaterCurtain, value);
            }
        }

        private bool cutPause_CutWater = true;

        /// <summary>
        /// 切割暂停时切割水
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "切割暂停时切割水")]
        public bool CutPause_CutWater
        {
            get => cutPause_CutWater; set
            {
                this.SetParameterValue(ref cutPause_CutWater, value);
            }
        }

        private bool cutPause_AirCurtain = true;

        /// <summary>
        /// 切割暂停时气帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "切割暂停时气帘")]
        public bool CutPause_AirCurtain
        {
            get => cutPause_AirCurtain; set
            {
                this.SetParameterValue(ref cutPause_AirCurtain, value);
            }
        }

        private bool cutPause_WaterCurtain = true;

        /// <summary>
        /// 切割暂停时水帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "切割暂停时水帘")]
        public bool CutPause_WaterCurtain
        {
            get => cutPause_WaterCurtain; set
            {
                this.SetParameterValue(ref cutPause_WaterCurtain, value);
            }
        }

        private bool kerfCheck_CutWater = false;

        /// <summary>
        /// 刀痕检查时切割水
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "刀痕检查时切割水")]
        public bool KerfCheck_CutWater
        {
            get => kerfCheck_CutWater; set
            {
                this.SetParameterValue(ref kerfCheck_CutWater, value);
            }
        }

        private bool kerfCheck_AirCurtain = true;

        /// <summary>
        /// 刀痕检查时气帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "刀痕检查时气帘")]
        public bool KerfCheck_AirCurtain
        {
            get => kerfCheck_AirCurtain; set
            {
                this.SetParameterValue(ref kerfCheck_AirCurtain, value);
            }
        }

        private bool kerfCheck_WaterCurtain = false;

        /// <summary>
        /// 刀痕检查时水帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "刀痕检查时水帘")]
        public bool KerfCheck_WaterCurtain
        {
            get => kerfCheck_WaterCurtain; set
            {
                this.SetParameterValue(ref kerfCheck_WaterCurtain, value);
            }
        }

        private bool toClean_CutWater = false;

        /// <summary>
        /// 晶片移动时切割水
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "晶片移动时切割水")]
        public bool ToClean_CutWater
        {
            get => toClean_CutWater; set
            {
                this.SetParameterValue(ref toClean_CutWater, value);
            }
        }

        private bool toClean_AirCurtain = true;

        /// <summary>
        /// 晶片移动时气帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "晶片移动时气帘")]
        public bool ToClean_AirCurtain
        {
            get => toClean_AirCurtain; set
            {
                this.SetParameterValue(ref toClean_AirCurtain, value);
            }
        }

        private bool toClean_WaterCurtain = false;

        /// <summary>
        /// 晶片移动时水帘
        /// </summary>
        [ParameterInfo("扩展功能一", "水工艺参数", "晶片移动时水帘")]
        public bool ToClean_WaterCurtain
        {
            get => toClean_WaterCurtain;
            set
            {
                this.SetParameterValue(ref toClean_WaterCurtain, value);
            }
        }

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <returns>拷贝参数</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as WaterProcessParameters;
        }
    }
}
