using LiveCharts;
using LiveCharts.Configurations;
using MaxWellData;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.UIControl;
using MwFramework.DFTComponent.DataParse;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.UIComponent.HomePage.UC;
using Stylet;
using StyletIoC;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// 左侧工具箱-传感器VM
    /// </summary>
    /// 
    [Inject(Key = "Sensor")]
    public class SensorViewModel : Screen, IView
    {
        #region Fields

        private UserControl _userControl;
        private bool isLoaded = false;
        private bool isUpdate = false;
        private SDCParameter _sdcParameter;
        private BarometerMonitorParameter _barometerMonirorParameter = new BarometerMonitorParameter();
        
        private ObservableCollection<LineSeries> _z1TempCurrentList;
        private LineSeries _z1TempCurrentLineSeries;

        private ObservableCollection<LineSeries> _z2TempCurrentList;
        private LineSeries _z2TempCurrentLineSeries;

        private ObservableCollection<LineSeries> _z1TempSpindleList;
        private LineSeries _z1TempSpindleLineSeries;

        private ObservableCollection<LineSeries> _z2TempSpindleList;
        private LineSeries _z2TempSpindleLineSeries;

        private Dispatcher _currentDispatcher;

        private bool _isExit = false;
        private static readonly object obj = new object();

        /// <summary>
        /// 硬件对象
        /// </summary>
        private DeviceManager _deviceManager = null;

        private ObservableCollection<LineSeries> _z1CurrentList;
        private ObservableCollection<LineSeries> _z2CurrentList;
        private ObservableCollection<LineSeries> _z1SpindleList;
        private ObservableCollection<LineSeries> _z2SpindleList;
        private double _axisXMax;
        private double _axisXMin;
        private string _curvalue;
        private Func<double, string> _dateTimeFormatter;
        private double _axisStep = 10.0;
        private double _axisUnit;
        private double z1Sensitivity;
        private double z2Sensitivity;
        private PressureThresholdParameterItem _pressureThresholdParam;
        private Visibility _sTTwoFluidVisibility;
        private Visibility _cleanESDVisibility;
        private Visibility _resistivityVisibility;
        private double _cleanESDVoltage = 0d;
        private double _z1BladeLowerLimit;
        private double _z1ShowerLowerLimit;
        private double _z1SprayLowerLimit;
        private double _z2BladeLowerLimit;
        private double _z2ShowerLowerLimit;
        private double _z2SprayLowerLimit;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "Sensor";

        /// <summary>
        /// 传感器参数
        /// </summary>
        public BarometerMonitorParameter BarometerMonitorParameter
        {
            get => _barometerMonirorParameter;
            set
            {
                _barometerMonirorParameter = value;
                OnPropertyChanged(nameof(BarometerMonitorParameter));
            }
        }

        public ObservableCollection<LineSeries> Z1CurrentList
        {
            get => this._z1CurrentList;
            set
            {
                this._z1CurrentList = value;
                OnPropertyChanged(nameof(Z1CurrentList));
            }
        }

        public ObservableCollection<LineSeries> Z2CurrentList
        {
            get => this._z2CurrentList;
            set
            {
                this._z2CurrentList = value;
                OnPropertyChanged(nameof(Z2CurrentList));
            }
        }
        
        public ObservableCollection<LineSeries> Z1SpindleList
        {
            get => this._z1SpindleList;
            set
            {
                this._z1SpindleList = value;
                OnPropertyChanged(nameof(Z1SpindleList));
            }
        }
        
        public ObservableCollection<LineSeries> Z2SpindleList
        {
            get => this._z2SpindleList;
            set
            {
                this._z2SpindleList = value;
                OnPropertyChanged(nameof(Z2SpindleList));
            }
        }
        
        public double AxisXMax
        {
            get => this._axisXMax;
            set
            {
                this._axisXMax = value;
                OnPropertyChanged(nameof(AxisXMax));
            }
        }
        
        public double AxisXMin
        {
            get => this._axisXMin;
            set
            {
                this._axisXMin = value;
                OnPropertyChanged(nameof(AxisXMin));
            }
        }
        
        public string Curvalue
        {
            get => this._curvalue;
            set
            {
                this._curvalue = value;
                OnPropertyChanged(nameof(Curvalue));
            }
        }
        
        public Func<double, string> DateTimeFormatter
        {
            get => this._dateTimeFormatter;
            set
            {
                this._dateTimeFormatter = value;
                OnPropertyChanged(nameof(DateTimeFormatter));
            }
        }
        
        /// <summary>
        /// X 轴上每个数据的等距跳变（时）长
        /// </summary>
        public double AxisStep
        {
            get => this._axisStep;
            set
            {
                this._axisStep = value;
                OnPropertyChanged(nameof(AxisStep));
            }
        }
        
        /// <summary>
        /// 单位
        /// </summary>
        public double AxisUnit
        {
            get => this._axisUnit;
            set
            {
                this._axisUnit = value;
                OnPropertyChanged(nameof(AxisUnit));
            }
        }

        /// <summary>
        /// Z1灵敏度
        /// </summary>
        public double Z1Sensitivity
        {
            get { return z1Sensitivity; }
            set { z1Sensitivity = value; NotifyOfPropertyChange(nameof(Z1Sensitivity)); }
        }

        /// <summary>
        /// Z2灵敏度
        /// </summary>
        public double Z2Sensitivity
        {
            get { return z2Sensitivity; }
            set { z2Sensitivity = value; NotifyOfPropertyChange(nameof(Z2Sensitivity)); }
        }
        
        /// <summary>
        /// 传感器阈值参数
        /// </summary>
        public PressureThresholdParameterItem PressureThresholdParam
        {
            get => _pressureThresholdParam;
            set
            {
                _pressureThresholdParam = value;
                OnPropertyChanged(nameof(PressureThresholdParam));
            }
        }
        
        /// <summary>
        /// 清洗气压是否可见
        /// </summary>
        public Visibility STTwoFluidVisibility
        {
            get => _sTTwoFluidVisibility;
            set
            {
                _sTTwoFluidVisibility = value;
                OnPropertyChanged(nameof(STTwoFluidVisibility));
            }
        }

        /// <summary>
        /// 清洗气压是否可见
        /// </summary>
        public Visibility CleanESDVisibility
        {
            get => _cleanESDVisibility;
            set
            {
                _cleanESDVisibility = value;
                OnPropertyChanged(nameof(CleanESDVisibility));
            }
        }

        /// <summary>
        /// 电阻率是否可见
        /// </summary>
        public Visibility ResistivityVisibility
        {
            get => _resistivityVisibility;
            set
            {
                _resistivityVisibility = value;
                OnPropertyChanged(nameof(ResistivityVisibility));
            }
        }

        public double CleanESDVoltage
        {
            get => _cleanESDVoltage;
            set
            {
                _cleanESDVoltage = value;
                OnPropertyChanged(nameof(CleanESDVoltage));
            }
        }

        #region 切割清洗水压阈值相关

        public double Z1BladeLowerLimit
        {
            get => _z1BladeLowerLimit;
            set
            {
                _z1BladeLowerLimit = value;
                OnPropertyChanged(nameof(Z1BladeLowerLimit));
            }
        }

        public double Z1ShowerLowerLimit
        {
            get => _z1ShowerLowerLimit;
            set
            {
                _z1ShowerLowerLimit = value;
                OnPropertyChanged(nameof(Z1ShowerLowerLimit));
            }
        }
        
        public double Z1SprayLowerLimit
        {
            get => _z1SprayLowerLimit;
            set
            {
                _z1SprayLowerLimit = value;
                OnPropertyChanged(nameof(Z1SprayLowerLimit));
            }
        }
        
        public double Z2BladeLowerLimit
        {
            get => _z2BladeLowerLimit;
            set
            {
                _z2BladeLowerLimit = value;
                OnPropertyChanged(nameof(Z2BladeLowerLimit));
            }
        }
        
        public double Z2ShowerLowerLimit
        {
            get => _z2ShowerLowerLimit;
            set
            {
                _z2ShowerLowerLimit = value;
                OnPropertyChanged(nameof(Z2ShowerLowerLimit));
            }
        }
        
        public double Z2SprayLowerLimit
        {
            get => _z2SprayLowerLimit;
            set
            {
                _z2SprayLowerLimit = value;
                OnPropertyChanged(nameof(Z2SprayLowerLimit));
            }
        }

        #endregion

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public SensorViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _deviceManager = DeviceManager.Instance;
            _currentDispatcher = Dispatcher.CurrentDispatcher;

            // 初始化创建一个 X Y 轴上数据显示的图表，并确定 X Y 轴的数据结构
            var mapper = Mappers.Xy<MeasureModel>()
              .X(model => model.DateTime.Ticks)
              .Y(model => model.Value);

            // 配置这个图表，可以被其他地方（特定的方式）使用
            Charting.For<MeasureModel>(mapper);
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void LoadView(object sender, RoutedEventArgs e)
        {
            try
            {
                _userControl = (UserControl)sender;

                PressureThresholdParam = _sdcParameter.PressureThresholdParam.Item.Clone() as PressureThresholdParameterItem;

                Z1BladeLowerLimit = PressureThresholdParam.Z1BladeLowerLimit /*+ PressureThresholdParam.Z1BladeOffset*/;
                Z1ShowerLowerLimit = PressureThresholdParam.Z1ShowerLowerLimit /*+ PressureThresholdParam.Z1ShowerOffset*/;
                Z1SprayLowerLimit = PressureThresholdParam.Z1SprayLowerLimit /*+ PressureThresholdParam.Z1SprayOffset*/;
                Z2BladeLowerLimit = PressureThresholdParam.Z2BladeLowerLimit /*+ PressureThresholdParam.Z2BladeOffset*/;
                Z2ShowerLowerLimit = PressureThresholdParam.Z2ShowerLowerLimit /*+ PressureThresholdParam.Z2ShowerOffset*/;
                Z2SprayLowerLimit = PressureThresholdParam.Z2SprayLowerLimit /*+ PressureThresholdParam.Z2SprayOffset*/;

                if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.IsGeneralCutWater)
                {
                    var item = SDCManager.Instance.ParamterManager.Parameter.WashSetting.Item.CutWaterSetUpItem;
                    Z1BladeLowerLimit = item.WaterFlowBladeZ1LowerLimit /*+ PressureThresholdParam.Z1BladeOffset*/;
                    Z1ShowerLowerLimit = item.WaterFlowShowerZ1LowerLimit /* + PressureThresholdParam.Z1ShowerOffset*/;
                    Z1SprayLowerLimit = item.WaterFlowSprayZ1LowerLimit /*+ PressureThresholdParam.Z1SprayOffset*/;
                    Z2BladeLowerLimit = item.WaterFlowBladeZ2LowerLimit /*+ PressureThresholdParam.Z2BladeOffset*/;
                    Z2ShowerLowerLimit = item.WaterFlowShowerZ2LowerLimit /*+ PressureThresholdParam.Z2ShowerOffset*/;
                    Z2SprayLowerLimit = item.WaterFlowSprayZ2LowerLimit /*+ PressureThresholdParam.Z2SprayOffset*/;
                }
                else
                {
                    var item = SDCManager.Instance.ParamterManager.Parameter.CleaningRecipeItem.CutWaterRecipeItem;

                    Z1BladeLowerLimit = item.WaterFlowBladeZ1Min /*+ PressureThresholdParam.Z1BladeOffset */;
                    Z1ShowerLowerLimit = item.WaterFlowShowerZ1Min /*+ PressureThresholdParam.Z1ShowerOffset*/;
                    Z1SprayLowerLimit = item.WaterFlowSprayZ1Min /*+ PressureThresholdParam.Z1SprayOffset */;
                    Z2BladeLowerLimit = item.WaterFlowBladeZ2Min /*+ PressureThresholdParam.Z2BladeOffset */;
                    Z2ShowerLowerLimit = item.WaterFlowShowerZ2Min /*+ PressureThresholdParam.Z2ShowerOffset */;
                    Z2SprayLowerLimit = item.WaterFlowSprayZ2Min /*+ PressureThresholdParam.Z2SprayOffset */;
                }

                // 气压
                BarometerMonitorParameter.Item.AirPressure = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_40;
                BarometerMonitorParameter.Item.AirPressure1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_41;
                BarometerMonitorParameter.Item.BladeWaterPressure = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_57;

                //TODO:
                BarometerMonitorParameter.Item.CleanAirPressure = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_74;
                BarometerMonitorParameter.Item.CTWorkVacuum = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_46;
                BarometerMonitorParameter.Item.CTWorkLockVacuum = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_47;
                BarometerMonitorParameter.Item.WaterPressure = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_45;
                BarometerMonitorParameter.Item.UpperArmVacuum = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_42;
                BarometerMonitorParameter.Item.LowerArmVacuum = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_43;

                // BBD NCS 主轴
                //Z1Sensitivity = _deviceManager.BBDControler.Sensor1State.SensorValue;
                //Z2Sensitivity = _deviceManager.BBDControler.Sensor2State.SensorValue;
                BarometerMonitorParameter.Item.BladeElectricityZ1 = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].ActTrq * this._sdcParameter.EquipmentParameter.EquipmentInfoItem.RatedCurrent * 0.01;
                BarometerMonitorParameter.Item.BladeElectricityZ2 = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].ActTrq * this._sdcParameter.EquipmentParameter.EquipmentInfoItem.RatedCurrent * 0.01;
                BarometerMonitorParameter.Item.SpindleRevZ1 = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].ActPos;
                BarometerMonitorParameter.Item.SpindleRevZ2 = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].ActPos;
                BarometerMonitorParameter.Item.BladeNCSZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_54;
                BarometerMonitorParameter.Item.BladeNCSZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_55;
                BarometerMonitorParameter.Item.BladeTouchZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_52;
                BarometerMonitorParameter.Item.BladeTouchZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_53;


                // 切割/清洗水压
                BarometerMonitorParameter.Item.BladeWaterFlowZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_60;
                BarometerMonitorParameter.Item.BladeWaterCutlineFlowZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_61;
                BarometerMonitorParameter.Item.BladeWaterOutFlowZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_62;
                //barometerParameterItem.BladeWaterInFlowZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_63;
                BarometerMonitorParameter.Item.BladeWaterFlowZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_64;
                BarometerMonitorParameter.Item.BladeWaterCutlineFlowZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_65;
                BarometerMonitorParameter.Item.BladeWaterOutFlowZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_66;
                //barometerParameterItem.BladeWaterInFlowZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_67;
                BarometerMonitorParameter.Item.WaterOut = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_68;

                // 主轴冷却水
                BarometerMonitorParameter.Item.BladeWaterAxisFlowZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_69;
                BarometerMonitorParameter.Item.BladeWaterAxisFlowZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_70;


                // 温度
                BarometerMonitorParameter.Item.BladeWaterTemZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_48;
                BarometerMonitorParameter.Item.BladeAxisWaterTemZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_49;
                BarometerMonitorParameter.Item.BladeWaterTemZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_50;
                BarometerMonitorParameter.Item.BladeAxisWaterTemZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_51;


                // 磨刀台
                BarometerMonitorParameter.Item.STWorkVacuum = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_44;
                BarometerMonitorParameter.Item.STWorkVacuum2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_71;

                // 电阻率
                BarometerMonitorParameter.Item.Resistivity = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_73;

                // 排风风量
                BarometerMonitorParameter.Item.ExhaustAirCurrent = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_56;

                // 初始化曲线图数据
                InitLineData();

                // 选配功能-清洗二流体气压检测 选中 显示清洗气压
                var sTTwoFluidEnabled = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions.FirstOrDefault(s => s.ItemName == "清洗二流体气压监测").Enabled;
                STTwoFluidVisibility = sTTwoFluidEnabled ? Visibility.Visible : Visibility.Collapsed;

                // 选配功能-清洗二流体气压检测 选中 显示清洗气压
                var cleanESDEnabled = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions.FirstOrDefault(s => s.ItemName == "清洗区ESD侦测").Enabled;
                CleanESDVisibility = cleanESDEnabled ? Visibility.Visible : Visibility.Collapsed;
                var resistivityVisibility = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions.FirstOrDefault(s => s.ItemName == "电阻率监控").Enabled;
                ResistivityVisibility = resistivityVisibility ? Visibility.Visible : Visibility.Collapsed;

                _isExit = false;
                Task.Factory.StartNew(() =>
                {
                    while (!_isExit)
                    {
                        Thread.Sleep(400);
                        if (_isExit)
                            break;
                        lock(obj)
                        {
                            UpdateLineData();
                        }
                    }
                });

                Register();
                this.isLoaded = true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }
     
        /// <summary>
        /// 退出页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void UnloadView(object sender, RoutedEventArgs e)
        {
            _isExit = true;
            Disregister();
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;
            _deviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
            _deviceManager.BBDControler.LightValueChange += BBDControler_LightValueChange;
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            _deviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
        }

        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (_userControl != null)
            {
                if (_userControl.IsVisible && this.isLoaded)
                {
                    if (e.PropertyName.Contains("Data"))
                    {
                        this.UpdateSensorV();
                    }
                }
            }
        }

        /// <summary>
        /// BBD光量值更改事件
        /// </summary>
        private void BBDControler_LightValueChange(bool isZ1, int value)
        {
            App.Current.Dispatcher.Invoke(() => {
                if (isZ1)
                {
                    Z1Sensitivity = value / 100.0;
                }
                else
                {
                    Z2Sensitivity = value / 100.0;
                }
            });
        }

        /// <summary>
        /// 更新传感器参数
        /// </summary>
        private async void UpdateSensorV()
        {
            if (isUpdate)
            {
                return;
            }

            this.isUpdate = true;
            await Task.Run(() =>
            {
                try
                {
                    // 气压
                    BarometerMonitorParameter.Item.AirPressure = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_40;
                    BarometerMonitorParameter.Item.AirPressure1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_41;
                    BarometerMonitorParameter.Item.BladeWaterPressure = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_57;
                    BarometerMonitorParameter.Item.CleanAirPressure = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_74;
                    BarometerMonitorParameter.Item.CTWorkVacuum = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_46;
                    BarometerMonitorParameter.Item.CTWorkLockVacuum = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_47;
                    BarometerMonitorParameter.Item.WaterPressure = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_45;
                    BarometerMonitorParameter.Item.UpperArmVacuum = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_42;
                    BarometerMonitorParameter.Item.LowerArmVacuum = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_43;

                    // BBD NCS 主轴

                    BarometerMonitorParameter.Item.BladeElectricityZ1 = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].ActTrq * this._sdcParameter.EquipmentParameter.EquipmentInfoItem.RatedCurrent * 0.01;
                    BarometerMonitorParameter.Item.BladeElectricityZ2 = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].ActTrq * this._sdcParameter.EquipmentParameter.EquipmentInfoItem.RatedCurrent * 0.01;
                    BarometerMonitorParameter.Item.SpindleRevZ1 = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].ActPos;
                    BarometerMonitorParameter.Item.SpindleRevZ2 = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].ActPos;
                    BarometerMonitorParameter.Item.BladeNCSZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_54;
                    BarometerMonitorParameter.Item.BladeNCSZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_55;
                    BarometerMonitorParameter.Item.BladeTouchZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_52;
                    BarometerMonitorParameter.Item.BladeTouchZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_53;


                    // 切割/清洗水压
                    BarometerMonitorParameter.Item.BladeWaterFlowZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_60;
                    BarometerMonitorParameter.Item.BladeWaterCutlineFlowZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_61;
                    BarometerMonitorParameter.Item.BladeWaterOutFlowZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_62;
                    //barometerParameterItem.BladeWaterInFlowZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_63;
                    BarometerMonitorParameter.Item.BladeWaterFlowZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_64;
                    BarometerMonitorParameter.Item.BladeWaterCutlineFlowZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_65;
                    BarometerMonitorParameter.Item.BladeWaterOutFlowZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_66;
                    //barometerParameterItem.BladeWaterInFlowZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_67;
                    BarometerMonitorParameter.Item.WaterOut = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_68;

                    // 主轴冷却水
                    BarometerMonitorParameter.Item.BladeWaterAxisFlowZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_69;
                    BarometerMonitorParameter.Item.BladeWaterAxisFlowZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_70;


                    // 温度
                    BarometerMonitorParameter.Item.BladeWaterTemZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_48;
                    BarometerMonitorParameter.Item.BladeAxisWaterTemZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_49;
                    BarometerMonitorParameter.Item.BladeWaterTemZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_50;
                    BarometerMonitorParameter.Item.BladeAxisWaterTemZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_51;


                    // 磨刀台
                    BarometerMonitorParameter.Item.STWorkVacuum = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_44;
                    BarometerMonitorParameter.Item.STWorkVacuum2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_71;

                    // 电阻率
                    BarometerMonitorParameter.Item.Resistivity = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_73;

                    // 排风风量
                    BarometerMonitorParameter.Item.ExhaustAirCurrent = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_56;

                    //清洗CleanESD
                    CleanESDVoltage = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_79;
                    //刷新曲线图数据

                    //UpdateLineData();
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    this.isUpdate = false;
                }
            });
        }

        private void InitLineData()
        {
            _z1TempCurrentList = new ObservableCollection<LineSeries>();
            _z1TempCurrentLineSeries = new LineSeries();
            _z1TempCurrentLineSeries.Foreground = new SolidColorBrush(Color.FromRgb(188, 4, 6));//默认红色 

            _z2TempCurrentList = new ObservableCollection<LineSeries>();
            _z2TempCurrentLineSeries = new LineSeries();
            _z2TempCurrentLineSeries.Foreground = new SolidColorBrush(Color.FromRgb(188, 4, 6));//默认红色 

            _z1TempSpindleList = new ObservableCollection<LineSeries>();
            _z1TempSpindleLineSeries = new LineSeries();
            _z1TempSpindleLineSeries.Foreground = new SolidColorBrush(Color.FromRgb(188, 4, 6));//默认红色 


            _z2TempSpindleList = new ObservableCollection<LineSeries>();
            _z2TempSpindleLineSeries = new LineSeries();
            _z2TempSpindleLineSeries.Foreground = new SolidColorBrush(Color.FromRgb(188, 4, 6));//默认红色 


        }


        private void UpdateLineData()
        {
            _z1TempCurrentList = new ObservableCollection<LineSeries>();
            if(_z1TempCurrentLineSeries.Points.Count > 20)
            {
                _z1TempCurrentLineSeries.Points.Dequeue();
            }
            //Random rand = new Random();
            //BarometerMonitorParameter.Item.BladeElectricityZ1 = rand.Next(0, 16);
            _z1TempCurrentLineSeries.Points.Enqueue(Math.Round(BarometerMonitorParameter.Item.BladeElectricityZ1,3));
            _z1TempCurrentList.Add(_z1TempCurrentLineSeries);
          

            _z2TempCurrentList = new ObservableCollection<LineSeries>();
            if (_z2TempCurrentLineSeries.Points.Count > 20)
            {
                _z2TempCurrentLineSeries.Points.Dequeue();
            }
            //Random rand1 = new Random();
            //BarometerMonitorParameter.Item.BladeElectricityZ2 = rand1.Next(0, 16);
            _z2TempCurrentLineSeries.Points.Enqueue(Math.Round(BarometerMonitorParameter.Item.BladeElectricityZ2,3));
            _z2TempCurrentList.Add(_z2TempCurrentLineSeries);
          

            _z1TempSpindleList = new ObservableCollection<LineSeries>();
            if (_z1TempSpindleLineSeries.Points.Count > 20)
            {
                _z1TempSpindleLineSeries.Points.Dequeue();
            }
            //Random rand2 = new Random();
            //BarometerMonitorParameter.Item.SpindleRevZ1 = rand2.Next(6000, 60000);
            _z1TempSpindleLineSeries.Points.Enqueue(Math.Round(BarometerMonitorParameter.Item.SpindleRevZ1,0));
            _z1TempSpindleList.Add(_z1TempSpindleLineSeries);
          

            _z2TempSpindleList = new ObservableCollection<LineSeries>();
            if (_z2TempSpindleLineSeries.Points.Count > 20)
            {
                _z2TempSpindleLineSeries.Points.Dequeue();
            }
            //Random rand3 = new Random();
            //BarometerMonitorParameter.Item.SpindleRevZ2 = rand3.Next(6000, 60000);
            _z2TempSpindleLineSeries.Points.Enqueue(Math.Round(BarometerMonitorParameter.Item.SpindleRevZ2,0));
            _z2TempSpindleList.Add(_z2TempSpindleLineSeries);
          

            _currentDispatcher.Invoke((Action)delegate
            {
                Z1CurrentList = _z1TempCurrentList;
                Z2CurrentList = _z2TempCurrentList;
                Z1SpindleList = _z1TempSpindleList;
                Z2SpindleList = _z2TempSpindleList;
            });
        }

        /// <summary>
        /// 设置 X 轴上呈现的时间范围
        /// </summary>
        /// <param name="now"></param>
        private void SetAxisLimits(DateTime now)
        {
            // X轴显示区域的最大时间
            AxisXMax = now.Ticks + TimeSpan.FromSeconds(1).Ticks;
            // X轴显示区域的最小时间
            AxisXMin = now.Ticks - TimeSpan.FromSeconds(10).Ticks;
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
