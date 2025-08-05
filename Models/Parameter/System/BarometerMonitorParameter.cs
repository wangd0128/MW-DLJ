using MwFramework.ManagerService;
using MXSDC2023.Models.Parameter.ManufacturerMaintenance;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 传感器参数
    /// </summary>
    public class BarometerMonitorParameter : ParameterBase
    {
        public BarometerParameterItem Item { get; set; } = new BarometerParameterItem();

        public override void Copy(IParameter source)
        {
            BarometerMonitorParameter setting = source as BarometerMonitorParameter;
            if (setting != null)
            {
                Item = setting.Item.Clone() as BarometerParameterItem;
            }
        }
    }

    public class BarometerParameterItem : ParameterObservable, IParameterItem
    {
        public BarometerParameterItem()
        {
            //TODO:
            //IoC.Get<EventPool>().OnPermissionsChangedAct += PermissionsChanged;
        }

        /// <summary>
        /// 权限下发响应函数
        /// </summary>
        /// <param name="items"></param>
        private void PermissionsChanged(ObservableCollection<PermissionsItem> items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].ItemName == "电阻率监控")
                {
                    ResistivityVisibility = items[i].Enabled ? Visibility.Visible : Visibility.Hidden;
                }
                else if (items[i].ItemName == "清洗二流体气压监测")
                {
                    CleanAirPressureVisibility = items[i].Enabled ? Visibility.Visible : Visibility.Hidden;
                }
            }
        }

        #region 气压

        private double _airPressure = 0;

        /// <summary>
        /// CDA总气压1
        /// </summary>
        public double AirPressure
        {
            get => this._airPressure;
            set
            {
                this._airPressure = value;
                OnPropertyChanged(nameof(AirPressure));
            }
        }

        private double _airPressure1 = 0;

        /// <summary>
        /// CDA总气压2
        /// </summary>
        public double AirPressure1
        {
            get => this._airPressure1;
            set
            {
                this._airPressure1 = value;
                OnPropertyChanged(nameof(AirPressure1));
            }
        }

        private double _bladeWaterPressure = 0;

        /// <summary>
        /// 厂务水压
        /// </summary>
        public double BladeWaterPressure
        {
            get => this._bladeWaterPressure;
            set
            {
                this._bladeWaterPressure = value;
                OnPropertyChanged(nameof(BladeWaterPressure));
            }
        }

        private double _cleanAirPressure = 0;

        /// <summary>
        /// 清洗气压
        /// </summary>
        public double CleanAirPressure
        {
            get => this._cleanAirPressure;
            set
            {
                this._cleanAirPressure = value;
                OnPropertyChanged(nameof(CleanAirPressure));
            }
        }

        private double _ctWorkLockVacuum = 0;

        /// <summary>
        /// 加工盘真空
        /// </summary>
        public double CTWorkLockVacuum
        {
            get => this._ctWorkLockVacuum;
            set
            {
                this._ctWorkLockVacuum = value;
                OnPropertyChanged(nameof(CTWorkLockVacuum));
            }
        }

        private double _ctWorkVacuum = 0;

        /// <summary>
        /// 加工物真空
        /// </summary>
        public double CTWorkVacuum
        {
            get => this._ctWorkVacuum;
            set
            {
                this._ctWorkVacuum = value;
                OnPropertyChanged(nameof(CTWorkVacuum));
            }
        }

        private double _waterPressure = 0;

        /// <summary>
        /// 清洗吸盘真空
        /// </summary>
        public double WaterPressure
        {
            get => this._waterPressure;
            set
            {
                this._waterPressure = value;
                OnPropertyChanged(nameof(WaterPressure));
            }
        }

        private double _upperArmVacuum = 0;

        /// <summary>
        /// 上料手臂真空
        /// </summary>
        public double UpperArmVacuum
        {
            get => this._upperArmVacuum;
            set
            {
                this._upperArmVacuum = value;
                OnPropertyChanged(nameof(UpperArmVacuum));
            }
        }

        private double _lowerArmVacuum = 0;

        /// <summary>
        /// 下料手臂真空
        /// </summary>
        public double LowerArmVacuum
        {
            get => this._lowerArmVacuum;
            set
            {
                this._lowerArmVacuum = value;
                OnPropertyChanged(nameof(LowerArmVacuum));
            }
        }

        #endregion

        #region BBD NCS 主轴

        private double _bladeBBDZ1 = 0;

        /// <summary>
        /// 主轴1BBD
        /// </summary>
        public double BladeBBDZ1
        {
            get => this._bladeBBDZ1;
            set
            {
                this._bladeBBDZ1 = value;
                OnPropertyChanged(nameof(BladeBBDZ1));
            }
        }

        private double _bladeBBDZ2 = 0;

        /// <summary>
        /// 主轴2BBD
        /// </summary>
        public double BladeBBDZ2
        {
            get => this._bladeBBDZ2;
            set
            {
                this._bladeBBDZ2 = value;
                OnPropertyChanged(nameof(BladeBBDZ2));
            }
        }

        private double _bladeElectricityZ1 = 0;

        /// <summary>
        /// 主轴1电流
        /// </summary>
        public double BladeElectricityZ1
        {
            get => this._bladeElectricityZ1;
            set
            {
                this._bladeElectricityZ1 = value;
                OnPropertyChanged(nameof(BladeElectricityZ1));
            }
        }

        private double _bladeElectricityZ2 = 0;

        /// <summary>
        /// 主轴2电流
        /// </summary>
        public double BladeElectricityZ2
        {
            get => this._bladeElectricityZ2;
            set
            {
                this._bladeElectricityZ2 = value;
                OnPropertyChanged(nameof(BladeElectricityZ2));
            }
        }

        private double _spindleRevZ1 = 6000;

        /// <summary>
        /// 主轴1转速
        /// </summary>
        public double SpindleRevZ1
        {
            get => this._spindleRevZ1;
            set
            {
                this._spindleRevZ1 = value;
                OnPropertyChanged(nameof(SpindleRevZ1));
            }
        }

        private double _spindleRevZ2 = 6000;

        /// <summary>
        /// 主轴2转速
        /// </summary>
        public double SpindleRevZ2
        {
            get => this._spindleRevZ2;
            set
            {
                this._spindleRevZ2 = value;
                OnPropertyChanged(nameof(SpindleRevZ2));
            }
        }

        private double _bladeNCSZ1 = 0;

        /// <summary>
        /// 主轴1NCS电压
        /// </summary>
        public double BladeNCSZ1
        {
            get => this._bladeNCSZ1;
            set
            {
                this._bladeNCSZ1 = value;
                OnPropertyChanged(nameof(BladeNCSZ1));
            }
        }

        private double _bladeNCSZ2 = 0;

        /// <summary>
        /// 主轴2NCS电压
        /// </summary>
        public double BladeNCSZ2
        {
            get => this._bladeNCSZ2;
            set
            {
                this._bladeNCSZ2 = value;
                OnPropertyChanged(nameof(BladeNCSZ2));
            }
        }

        private double _bladeTouchZ1 = 0;

        /// <summary>
        /// 接触测高电压
        /// </summary>
        public double BladeTouchZ1
        {
            get => this._bladeTouchZ1;
            set
            {
                this._bladeTouchZ1 = value;
                OnPropertyChanged(nameof(BladeTouchZ1));
            }
        }

        #endregion

        #region 切割/清洗水压

        private double _bladeWaterFlowZ1 = 0;

        /// <summary>
        /// Z1 BLADE流量
        /// </summary>
        public double BladeWaterFlowZ1
        {
            get => this._bladeWaterFlowZ1;
            set
            {
                this._bladeWaterFlowZ1 = value;
                OnPropertyChanged(nameof(BladeWaterFlowZ1));
            }
        }

        private double _bladeWaterCutlineFlowZ1 = 0;

        /// <summary>
        /// Z1 SHOWER流量
        /// </summary>
        public double BladeWaterCutlineFlowZ1
        {
            get => this._bladeWaterCutlineFlowZ1;
            set
            {
                this._bladeWaterCutlineFlowZ1 = value;
                OnPropertyChanged(nameof(BladeWaterCutlineFlowZ1));
            }
        }

        private double _bladeWaterOutFlowZ1 = 0;

        /// <summary>
        /// Z1 SPRAY流量
        /// </summary>
        public double BladeWaterOutFlowZ1
        {
            get => this._bladeWaterOutFlowZ1;
            set
            {
                this._bladeWaterOutFlowZ1 = value;
                OnPropertyChanged(nameof(BladeWaterOutFlowZ1));
            }
        }

        private double _bladeWaterFlowZ2 = 0;

        /// <summary>
        /// Z2 BLADE流量
        /// </summary>
        public double BladeWaterFlowZ2
        {
            get => this._bladeWaterFlowZ2;
            set
            {
                this._bladeWaterFlowZ2 = value;
                OnPropertyChanged(nameof(BladeWaterFlowZ2));
            }
        }

        private double _bladeWaterCutlineFlowZ2 = 0;

        /// <summary>
        /// Z2 SHOWER流量
        /// </summary>
        public double BladeWaterCutlineFlowZ2
        {
            get => this._bladeWaterCutlineFlowZ2;
            set
            {
                this._bladeWaterCutlineFlowZ2 = value;
                OnPropertyChanged(nameof(BladeWaterCutlineFlowZ2));
            }
        }

        private double _bladeWaterOutFlowZ2 = 0;

        /// <summary>
        /// Z2 SPRAY流量
        /// </summary>
        public double BladeWaterOutFlowZ2
        {
            get => this._bladeWaterOutFlowZ2;
            set
            {
                this._bladeWaterOutFlowZ2 = value;
                OnPropertyChanged(nameof(BladeWaterOutFlowZ2));
            }
        }

        private double _waterOut = 0;

        /// <summary>
        /// 清洗水流量
        /// </summary>
        public double WaterOut
        {
            get => this._waterOut;
            set
            {
                this._waterOut = value;
                OnPropertyChanged(nameof(WaterOut));
            }
        }

        #endregion

        #region 主轴冷却水

        private double _bladeWaterAxisFlowZ1 = 0;

        /// <summary>
        /// Z1 主轴冷却水流量
        /// </summary>
        public double BladeWaterAxisFlowZ1
        {
            get => this._bladeWaterAxisFlowZ1;
            set
            {
                this._bladeWaterAxisFlowZ1 = value;
                OnPropertyChanged(nameof(BladeWaterAxisFlowZ1));
            }
        }

        private double _bladeWaterAxisFlowZ2 = 0;

        /// <summary>
        /// Z2 主轴冷却水流量
        /// </summary>
        public double BladeWaterAxisFlowZ2
        {
            get => this._bladeWaterAxisFlowZ2;
            set
            {
                this._bladeWaterAxisFlowZ2 = value;
                OnPropertyChanged(nameof(BladeWaterAxisFlowZ2));
            }
        }

        #endregion

        #region 温度

        private double _bladeWaterTemZ1 = 0;

        /// <summary>
        /// Z1 BLADE温度
        /// </summary>
        public double BladeWaterTemZ1
        {
            get => this._bladeWaterTemZ1;
            set
            {
                this._bladeWaterTemZ1 = value;
                OnPropertyChanged(nameof(BladeWaterTemZ1));
            }
        }

        private double _bladeAxisWaterTemZ1 = 0;

        /// <summary>
        /// Z1 主轴冷却水温度
        /// </summary>
        public double BladeAxisWaterTemZ1
        {
            get => this._bladeAxisWaterTemZ1;
            set
            {
                this._bladeAxisWaterTemZ1 = value;
                OnPropertyChanged(nameof(BladeAxisWaterTemZ1));
            }
        }

        private double _bladeWaterTemZ2 = 0;

        /// <summary>
        /// Z2 BLADE温度
        /// </summary>
        public double BladeWaterTemZ2
        {
            get => this._bladeWaterTemZ2;
            set
            {
                this._bladeWaterTemZ2 = value;
                OnPropertyChanged(nameof(BladeWaterTemZ2));
            }
        }

        private double _bladeAxisWaterTemZ2 = 0;

        /// <summary>
        /// Z2 主轴冷却水温度
        /// </summary>
        public double BladeAxisWaterTemZ2
        {
            get => this._bladeAxisWaterTemZ2;
            set
            {
                this._bladeAxisWaterTemZ2 = value;
                OnPropertyChanged(nameof(BladeAxisWaterTemZ2));
            }
        }

        #endregion

        #region 磨刀台

        private double _stWorkVacuum = 0;

        /// <summary>
        /// 磨刀板1真空
        /// </summary>
        public double STWorkVacuum
        {
            get => this._stWorkVacuum;
            set
            {
                this._stWorkVacuum = value;
                OnPropertyChanged(nameof(STWorkVacuum));
            }
        }

        private double _stWorkVacuum2 = 0;

        /// <summary>
        /// 磨刀板2真空
        /// </summary>
        public double STWorkVacuum2
        {
            get => this._stWorkVacuum2;
            set
            {
                this._stWorkVacuum2 = value;
                OnPropertyChanged(nameof(STWorkVacuum2));
            }
        }

        #endregion

        #region 电阻率

        private double _resistivity = 0;

        /// <summary>
        /// 电阻率
        /// </summary>
        public double Resistivity
        {
            get => this._resistivity;
            set
            {
                this._resistivity = value;
                OnPropertyChanged(nameof(Resistivity));
            }
        }

        #endregion

        #region 其他

        public double ExhaustAirCurrent { get; set; } = 0;

        public double BladeTouchZ2 { get; set; } = 0;

        public double BladeWaterInFlowZ1 { get; set; } = 0;

        public double BladeWaterInFlowZ2 { get; set; } = 0;

        [XmlIgnore]
        private Visibility resistivityVisibility = Visibility.Hidden;

        [XmlIgnore]
        public Visibility ResistivityVisibility
        {
            get => resistivityVisibility;
            set
            {
                resistivityVisibility = value;
                OnPropertyChanged(nameof(ResistivityVisibility));
            }
        }

        [XmlIgnore]
        private Visibility cleanAirPressureVisibility = Visibility.Hidden;

        [XmlIgnore]
        public Visibility CleanAirPressureVisibility
        {
            get => cleanAirPressureVisibility;
            set
            {
                cleanAirPressureVisibility = value;
                OnPropertyChanged(nameof(CleanAirPressureVisibility));
            }
        }

        #endregion

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>克隆参数</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as BarometerParameterItem;
        }
    }
}
