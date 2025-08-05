using MaxWellData;
using MwFramework.ManagerService;
using MXSDC2023.Models.Parameter.ManufacturerMaintenance;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;
using Maxwell.SemiFramework.SecsGem;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 传感器阈值参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class PressureThresholdParameter : ParameterBase
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public PressureThresholdParameter()
        {
            //TODO:
            //IoC.Get<EventPool>().OnPermissionsChangedAct += PermissionsChanged;
        }

        [NeedFindSubPropertys]
        public PressureThresholdParameterItem Item { get; set; } = new PressureThresholdParameterItem();

        public override void Copy(IParameter source)
        {
            PressureThresholdParameter setting = source as PressureThresholdParameter;
            if (setting != null)
            {
                ReflectionExtension.PropertyCopy(this.Item, setting.Item);
            }
        }

        /// <summary>
        /// 权限下发响应函数
        /// </summary>
        /// <param name="items">权限集合</param>
        private void PermissionsChanged(ObservableCollection<PermissionsItem> items)
        {
            try
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].ItemName == "电阻率监控")
                    {
                        Item.ResistivityVisibility = items[i].Enabled ? Visibility.Visible : Visibility.Hidden;
                    }
                    else if (items[i].ItemName == "清洗二流体气压监测")
                    {
                        Item.CleanAirPressureVisibility = items[i].Enabled ? Visibility.Visible : Visibility.Hidden;
                    }
                }
            }
            catch (Exception)
            {

            }
        }
    }

    /// <summary>
    /// 传感器阈值参数
    /// </summary>
    public class PressureThresholdParameterItem : ParameterObservable, IParameterItem
    {
        private double airPressureLowerLimit = 0.45;
        private double airPressureLowerLimit1 = 0.45;
        private double waterPressureLowerLimit = 0.2;
        private double cTWorkVacuumLowerLimit = -60;
        private double cTWorkLockVacuumLowerLimit = -60;
        private double sTWorkVacuumLowerLimit = -60;
        private double upperArmVacuumLowerLimit = -60;
        private double lowerArmVacuumLowerLimit = -60;
        private double sTTwoFluidLowerLimit = 0.45;
        private double sTTwoFluidUpperLimit = 0.45;
        private double subCTY1LowerLimit = -60;
        private double subCTY2LowerLimit = -60;
        private double uVLowerLimit = 0;
        private double mainAxisWateUpperLimit = 25;
        private double mainAxisWaterLowerLimit = 20;
        private double mainAxisWaterOffset = 0;
        private double mainAxisWateUpperLimit1 = 25;
        private double mainAxisWaterLowerLimit1 = 20;
        private double mainAxisWaterOffset1 = 0;
        private double cutWateUpperLimit = 30;
        private double cutWaterLowerLimit = 15;
        private double cutWaterOffset = 0;
        private double cutWateUpperLimit1 = 30;
        private double cutWaterLowerLimit1 = 15;
        private double cutWaterOffset1 = 0;
        private double mainAxisCoolWaterTemperatureOffset = 0;
        private double bladeTemperatureOffset = 0;
        private double environmentUpperLimit = 25;
        private double environmentLowerLimit = 20;
        private double environmentOffset = 0;
        private double contactVoltageLowerLimit = 4.5;
        private double contactVoltageLowerLimit1 = 4.5;
        private double nCSVoltageLowerLimit = 4.5;
        private double nCSVoltageLowerLimit1 = 4.5;
        private double exhaustAirCurrentLowerLimit = 0;
        private double z1BladeOffset = 0;
        private double z1ShowerOffset = 0;
        private double z1SprayOffset = 0;
        private double z2BladeOffset = 0;
        private double z2ShowerOffset = 0;
        private double z2SprayOffset = 0;
        private double z1BladeLowerLimit = 0.5;
        private double z1ShowerLowerLimit = 0.5;
        private double z1SprayLowerLimit = 0;
        private double z2BladeLowerLimit = 0.5;
        private double z2ShowerLowerLimit = 0.5;
        private double z2SprayLowerLimit = 0;
        private double resistivityUpperLimit = 20;
        private double resistivityLowerLimit = 0.1;

        /// <summary>
        /// CDA总气压1下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "CDA总气压1下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_40")]
        public double AirPressureLowerLimit
        {
            get => airPressureLowerLimit;
            set
            {
                this.SetParameterValue(ref airPressureLowerLimit, value);
            }
        }

        /// <summary>
        /// CDA总气压2下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "CDA总气压2下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_41")]
        public double AirPressureLowerLimit1
        {
            get => airPressureLowerLimit1;
            set
            {
                this.SetParameterValue(ref airPressureLowerLimit1, value);
            }
        }

        /// <summary>
        /// 水压下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "水压下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_39")]
        public double WaterPressureLowerLimit
        {
            get => waterPressureLowerLimit;
            set
            {
                this.SetParameterValue(ref waterPressureLowerLimit, value);
            }
        }

        /// <summary>
        /// 工作台加工物真空下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "工作台加工物真空下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_46")]
        public double CTWorkVacuumLowerLimit
        {
            get => cTWorkVacuumLowerLimit;
            set
            {
                this.SetParameterValue(ref cTWorkVacuumLowerLimit, value);
            }
        }

        /// <summary>
        /// 工作台Base板真空下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "工作台Base板真空下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_47")]
        public double CTWorkLockVacuumLowerLimit
        {
            get => cTWorkLockVacuumLowerLimit;
            set
            {
                this.SetParameterValue(ref cTWorkLockVacuumLowerLimit, value);
            }
        }

        /// <summary>
        /// 清洗台加工物真空下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "清洗台加工物真空下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_45")]
        public double STWorkVacuumLowerLimit
        {
            get => sTWorkVacuumLowerLimit;
            set
            {
                this.SetParameterValue(ref sTWorkVacuumLowerLimit, value);
            }
        }

        /// <summary>
        /// 上料手臂真空下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "上料手臂真空下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_42")]
        public double UpperArmVacuumLowerLimit
        {
            get => upperArmVacuumLowerLimit;
            set
            {
                this.SetParameterValue(ref upperArmVacuumLowerLimit, value);
            }
        }

        /// <summary>
        /// 下料手臂真空下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "下料手臂真空下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_43")]
        public double LowerArmVacuumLowerLimit
        {
            get => lowerArmVacuumLowerLimit;
            set
            {
                this.SetParameterValue(ref lowerArmVacuumLowerLimit, value);
            }
        }

        /// <summary>
        /// 清洗台二流体气压下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "清洗台二流体气压下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_119")]
        public double STTwoFluidLowerLimit
        {
            get => sTTwoFluidLowerLimit;
            set
            {
                this.SetParameterValue(ref sTTwoFluidLowerLimit, value);
            }
        }

        /// <summary>
        /// 清洗台二流体气压上限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "清洗台二流体气压上限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_118")]
        public double STTwoFluidUpperLimit
        {
            get => sTTwoFluidUpperLimit;
            set
            {
                this.SetParameterValue(ref sTTwoFluidUpperLimit, value);
            }
        }

        /// <summary>
        /// Sub C/T真空(Y1)下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "Sub C/T真空(Y1)下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_44")]
        public double SubCTY1LowerLimit
        {
            get => subCTY1LowerLimit;
            set
            {
                this.SetParameterValue(ref subCTY1LowerLimit, value);
            }
        }

        /// <summary>
        /// Sub C/T真空(Y2)下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "Sub C/T真空(Y2)下限阈值")]
        public double SubCTY2LowerLimit
        {
            get => subCTY2LowerLimit;
            set
            {
                this.SetParameterValue(ref subCTY2LowerLimit, value);
            }
        }

        /// <summary>
        /// 排风风量电流阈值下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "排风风量电流阈值下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_56")]
        public double ExhaustAirCurrentLowerLimit
        {
            get => exhaustAirCurrentLowerLimit;
            set
            {
                this.SetParameterValue(ref exhaustAirCurrentLowerLimit, value);
            }
        }

        /// <summary>
        /// UVLowerLimit
        /// </summary>
        [CimIgnore]
        public double UVLowerLimit
        {
            get => uVLowerLimit;
            set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("UVLowerLimit", "传感器设置", "流量设置", "下限阈值", uVLowerLimit, value, true);
                uVLowerLimit = value;
            }
        }

        /// <summary>
        /// 主轴冷却水温度上限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "温度阈值", "主轴冷却水温度上限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_51")]
        public double MainAxisWateUpperLimit
        {
            get => mainAxisWateUpperLimit;
            set
            {
                this.SetParameterValue(ref mainAxisWateUpperLimit, value);
            }
        }

        /// <summary>
        /// 主轴冷却水温度下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "温度阈值", "主轴冷却水温度下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_50")]
        public double MainAxisWaterLowerLimit
        {
            get => mainAxisWaterLowerLimit;
            set
            {
                this.SetParameterValue(ref mainAxisWaterLowerLimit, value);
            }
        }

        /// <summary>
        /// 补偿值
        /// </summary>
        [CimIgnore]
        public double MainAxisWaterOffset
        {
            get => mainAxisWaterOffset;
            set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("MainAxisWaterOffset", "传感器设置", "流量设置", "补偿值", mainAxisWaterOffset, value, true);
                mainAxisWaterOffset = value;
            }
        }

        /// <summary>
        /// 上限阈值
        /// </summary>
        [CimIgnore]
        public double MainAxisWateUpperLimit1
        {
            get => mainAxisWateUpperLimit1; set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("MainAxisWateUpperLimit1", "传感器设置", "流量设置", "上限阈值", mainAxisWateUpperLimit1, value, true);
                mainAxisWateUpperLimit1 = value;
            }
        }

        /// <summary>
        /// 下限阈值
        /// </summary>
        [CimIgnore]
        public double MainAxisWaterLowerLimit1
        {
            get => mainAxisWaterLowerLimit1; set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("MainAxisWaterLowerLimit1", "传感器设置", "流量设置", "下限阈值", mainAxisWaterLowerLimit1, value, true);
                mainAxisWaterLowerLimit1 = value;
            }
        }

        /// <summary>
        /// 补偿值
        /// </summary>
        [CimIgnore]
        public double MainAxisWaterOffset1
        {
            get => mainAxisWaterOffset1; set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("MainAxisWaterOffset1", "传感器设置", "流量设置", "补偿值", mainAxisWaterOffset1, value, true);
                mainAxisWaterOffset1 = value;
            }
        }

        /// <summary>
        /// 主轴切割水温度上限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "主轴切割水温度上限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_49")]
        public double CutWateUpperLimit
        {
            get => cutWateUpperLimit;
            set
            {
                this.SetParameterValue(ref cutWateUpperLimit, value);
            }
        }

        /// <summary>
        /// 主轴切割水温度下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "主轴切割水温度下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_48")]
        public double CutWaterLowerLimit
        {
            get => cutWaterLowerLimit;
            set
            {
                this.SetParameterValue(ref cutWaterLowerLimit, value);
            }
        }

        /// <summary>
        /// 切割水补偿值
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "切割水补偿值")]
        [CimIgnore]
        public double CutWaterOffset
        {
            get => cutWaterOffset;
            set
            {
                this.SetParameterValue(ref cutWaterOffset, value);
            }
        }

        /// <summary>
        /// 切割水上限阈值1
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "切割水上限阈值1")]
        [CimIgnore]
        public double CutWateUpperLimit1
        {
            get => cutWateUpperLimit1;
            set
            {
                this.SetParameterValue(ref cutWateUpperLimit1, value);
            }
        }

        /// <summary>
        /// 切割水下限阈值1
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "切割水下限阈值1")]
        [CimIgnore]
        public double CutWaterLowerLimit1
        {
            get => cutWaterLowerLimit1;
            set
            {
                this.SetParameterValue(ref cutWaterLowerLimit1, value);
            }
        }

        /// <summary>
        /// 切割水补偿值1
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "切割水补偿值1")]
        [CimIgnore]
        public double CutWaterOffset1
        {
            get => cutWaterOffset1;
            set
            {
                this.SetParameterValue(ref cutWaterOffset1, value);
            }
        }

        /// <summary>
        /// 主轴冷却水温度补偿
        /// </summary>
        [ParameterInfo("传感器设置", "温度阈值", "主轴冷却水温度补偿")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_138")]
        public double MainAxisCoolWaterTemperatureOffset
        {
            get => mainAxisCoolWaterTemperatureOffset;
            set
            {
                this.SetParameterValue(ref mainAxisCoolWaterTemperatureOffset, value);
            }
        }

        /// <summary>
        /// Blade温度补偿
        /// </summary>
        [ParameterInfo("传感器设置", "温度阈值", "Blade温度补偿")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_139")]
        public double BladeTemperatureOffset
        {
            get => bladeTemperatureOffset;
            set
            {
                this.SetParameterValue(ref bladeTemperatureOffset, value);
            }
        }

        /// <summary>
        /// 环境上限阈值
        /// </summary>
        [CimIgnore]
        public double EnvironmentUpperLimit
        {
            get => environmentUpperLimit; set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("EnvironmentUpperLimit", "传感器设置", "流量设置", "上限阈值", environmentUpperLimit, value, true);
                environmentUpperLimit = value;
            }
        }

        /// <summary>
        /// 环境下限阈值
        /// </summary>
        [CimIgnore]
        public double EnvironmentLowerLimit
        {
            get => environmentLowerLimit; set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("EnvironmentLowerLimit", "传感器设置", "流量设置", "下限阈值", environmentLowerLimit, value, true);
                environmentLowerLimit = value;
            }
        }

        /// <summary>
        /// 环境补偿值
        /// </summary>
        [CimIgnore]
        public double EnvironmentOffset
        {
            get => environmentOffset; set
            {
                // ParameterChangedHelper.Instance.InputParameterChangedRecord("EnvironmentOffset", "传感器设置", "流量设置", "补偿值", environmentOffset, value, true);
                environmentOffset = value;
            }
        }

        /// <summary>
        /// 接触电压阈值下限
        /// </summary>
        [CimIgnore]
        public double ContactVoltageLowerLimit
        {
            get => contactVoltageLowerLimit; set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("Z2SparyLowerLimit", "传感器设置", "流量设置", "Z2 Shower流量阈值下限", z2SparyLowerLimit, value, true);
                contactVoltageLowerLimit = value;
            }
        }

        /// <summary>
        /// 接触电压阈值下限1
        /// </summary>
        [CimIgnore]
        public double ContactVoltageLowerLimit1
        {
            get => contactVoltageLowerLimit1; set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("Z2SparyLowerLimit", "传感器设置", "流量设置", "Z2 Shower流量阈值下限", z2SparyLowerLimit, value, true);
                contactVoltageLowerLimit1 = value;
            }
        }

        /// <summary>
        /// 非接触测高电压阈值下限
        /// </summary>
        [CimIgnore]
        public double NCSVoltageLowerLimit
        {
            get => nCSVoltageLowerLimit; set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("Z2SparyLowerLimit", "传感器设置", "流量设置", "Z2 Shower流量阈值下限", z2SparyLowerLimit, value, true);
                nCSVoltageLowerLimit = value;
            }
        }

        /// <summary>
        /// 非接触测高电压阈值下限1
        /// </summary>
        [CimIgnore]
        public double NCSVoltageLowerLimit1
        {
            get => nCSVoltageLowerLimit1; set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("Z2SparyLowerLimit", "传感器设置", "流量设置", "Z2 Shower流量阈值下限", z2SparyLowerLimit, value, true);
                nCSVoltageLowerLimit1 = value;
            }
        }

     

        /// <summary>
        /// Z1 Blade流量Offset设定补偿值
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "Z1 Blade流量Offset设定补偿值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_146")]
        public double Z1BladeOffset
        {
            get => z1BladeOffset;
            set
            {
                this.SetParameterValue(ref z1BladeOffset, value);
            }
        }

        /// <summary>
        /// Z1 Shower流量Offset设定补偿值
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "Z1 Shower流量Offset设定补偿值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_147")]
        public double Z1ShowerOffset
        {
            get => z1ShowerOffset;
            set
            {
                this.SetParameterValue(ref z1ShowerOffset, value);
            }
        }

        /// <summary>
        /// Z1 Spray流量Offset设定补偿值
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "Z1 Spray流量Offset设定补偿值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_148")]
        public double Z1SprayOffset
        {
            get => z1SprayOffset;
            set
            {
                this.SetParameterValue(ref z1SprayOffset, value);
            }
        }

        /// <summary>
        /// Z2 Blade流量Offset设定补偿值
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "Z2 Blade流量Offset设定补偿值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_149")]
        public double Z2BladeOffset
        {
            get => z2BladeOffset;
            set
            {
                this.SetParameterValue(ref z2BladeOffset, value);
            }
        }

        /// <summary>
        /// Z2 Shower流量Offset设定补偿值
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "Z2 Shower流量Offset设定补偿值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_150")]
        public double Z2ShowerOffset
        {
            get => z2ShowerOffset;
            set
            {
                this.SetParameterValue(ref z2ShowerOffset, value);
            }
        }

        /// <summary>
        /// Z2 Spray流量Offset设定补偿值
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "Z2 Spray流量Offset设定补偿值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_151")]
        public double Z2SprayOffset
        {
            get => z2SprayOffset;
            set
            {
                this.SetParameterValue(ref z2SprayOffset, value);
            }
        }

        /// <summary>
        /// Z1 Blade流量阈值下限
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "Z1 Blade流量阈值下限")]
        public double Z1BladeLowerLimit
        {
            get => z1BladeLowerLimit;
            set
            {
                this.SetParameterValue(ref z1BladeLowerLimit, value);
            }
        }

        /// <summary>
        /// Z1 Shower流量阈值下限
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "Z1 Shower流量阈值下限")]
        public double Z1ShowerLowerLimit
        {
            get => z1ShowerLowerLimit;
            set
            {
                this.SetParameterValue(ref z1ShowerLowerLimit, value);
            }
        }

        /// <summary>
        /// Z1 Spray流量阈值下限
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "Z1 Spray流量阈值下限")]
        public double Z1SprayLowerLimit
        {
            get => z1SprayLowerLimit;
            set
            {
                this.SetParameterValue(ref z1SprayLowerLimit, value);
            }
        }

        /// <summary>
        /// Z2 Blade流量阈值下限
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "Z2 Blade流量阈值下限")]
        public double Z2BladeLowerLimit
        {
            get => z2BladeLowerLimit; set
            {
                this.SetParameterValue(ref z2BladeLowerLimit, value);
            }
        }

        /// <summary>
        /// Z2 Shower流量阈值下限
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "Z2 Shower流量阈值下限")]
        public double Z2ShowerLowerLimit
        {
            get => z2ShowerLowerLimit;
            set
            {
                this.SetParameterValue(ref z2ShowerLowerLimit, value);
            }
        }

        /// <summary>
        /// Z2 Spray流量阈值下限
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "Z2 Spray流量阈值下限")]
        public double Z2SprayLowerLimit
        {
            get => z2SprayLowerLimit;
            set
            {
                this.SetParameterValue(ref z2SprayLowerLimit, value);
            }
        }

        private Visibility resistivityVisibility = Visibility.Hidden;

        /// <summary>
        /// 电阻率设置隐藏
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public Visibility ResistivityVisibility
        {
            get => resistivityVisibility;
            set
            {
                resistivityVisibility = value;
            }
        }

        private Visibility cleanAirPressureVisibility = Visibility.Hidden;

        /// <summary>
        /// 清洗二流体气压监测设置隐藏
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public Visibility CleanAirPressureVisibility
        {
            get => cleanAirPressureVisibility;
            set
            {
                cleanAirPressureVisibility = value;
            }
        }

        /// <summary>
        /// 切割水电阻率上限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "切割水电阻率上限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_158")]
        public double ResistivityUpperLimit
        {
            get => resistivityUpperLimit;
            set
            {
                this.SetParameterValue(ref resistivityUpperLimit, value);
            }
        }

        /// <summary>
        /// 切割水电阻率下限阈值
        /// </summary>
        [ParameterInfo("传感器设置", "水流量", "切割水电阻率下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_159")]
        public double ResistivityLowerLimit
        {
            get => resistivityLowerLimit;
            set
            {
                this.SetParameterValue(ref resistivityLowerLimit, value);
            }
        }

        private double _cleanESDVoltageUpperLimit;

        /// <summary>
        /// 清洗区ESD上限值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "清洗区ESD上限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_240")]
        public double CleanESDVoltageUpperLimit
        {
            get => _cleanESDVoltageUpperLimit;
            set
            {
                this.SetParameterValue(ref _cleanESDVoltageUpperLimit, value);
            }
        }

        private double _cleanESDVoltageLowerLimit;

        /// <summary>
        /// 清洗区ESD下限值
        /// </summary>
        [ParameterInfo("传感器设置", "气压阈值", "清洗区ESD下限阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_241")]
        public double CleanESDVoltageLowerLimit
        {
            get => _cleanESDVoltageLowerLimit;
            set
            {
                this.SetParameterValue(ref _cleanESDVoltageLowerLimit, value);
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>克隆参数</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IParameterItem;
        }
    }
}
