#region 《 版 本 注 释 》
/*----------------------------------------------------------------
 * CLR版本：4.0.30319.42000
 * 命名空间：MXSDC2023.UIComponent.BladeMaintenance.UIControls
 * 唯一标识：474c1c45-5ac6-4d3a-9601-34ecad468e06
 * 文件名：BladeInfoUCBaseViewModel
 * 当前用户域：MW-NB-04709
 * 
 * 创建者：xieleilei
 * 创建时间：2025/5/13 9:24:44
 * 版本：V1.0.0
 * 描述：
 *
 * ----------------------------------------------------------------
 * 修改人：
 * 时间：
 * 修改说明：
 *
 * 版本：V1.0.1
 *----------------------------------------------------------------*/
#endregion
using System;
using System.ComponentModel;
using MaxWellData;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.System.BladeAbout;
using Stylet;

namespace MXSDC2023.UIComponent.BladeMaintenance.UIControls
{
    /// <summary>
    /// 类 名 称 : BladeInfoUCBaseViewModel
    /// 描    述 : 
    /// </summary>
    public abstract class BladeInfoUCBaseViewModel : Screen
    {

        #region 《属性》
        /// <summary>
        /// 测高Z1电压进度条
        /// </summary>
        public double Z1Schedule
        {
            get => z1Schedule;
            set
            {
                z1Schedule = value;
                NotifyOfPropertyChange(nameof(Z1Schedule));
            }
        }

        /// <summary>
        /// 测高Z1电压实际值
        /// </summary>
        public double Z1SensorVoltage
        {
            get => z1SensorVoltage;
            set
            {
                z1SensorVoltage = value;
                NotifyOfPropertyChange(nameof(Z1SensorVoltage));
            }
        }

        /// <summary>
        /// 测高Z2电压进度条
        /// </summary>
        public double Z2Schedule
        {
            get => z2Schedule;
            set
            {
                z2Schedule = value;
                NotifyOfPropertyChange(nameof(Z2Schedule));
            }
        }

        /// <summary>
        /// 测高Z2电压实际值
        /// </summary>
        public double Z2SensorVoltage
        {
            get => z2SensorVoltage;
            set
            {
                z2SensorVoltage = value;
                NotifyOfPropertyChange(nameof(Z2SensorVoltage));
            }
        }

        /// <summary>
        /// 刀片信息
        /// </summary>
        public BladeManager BladeManager
        {
            get { return _bladeManager; }
            set
            {

                _bladeManager = value;
                OnPropertyChanged(nameof(BladeManager));

            }
        }


        private BladeSetupParameter _bladeSetupParameter;
        public BladeSetupParameter BladeSetupParameter
        {
            get { return _bladeSetupParameter; }
            set
            {
                if (_bladeSetupParameter != value)
                {
                    _bladeSetupParameter = value;
                    OnPropertyChanged(nameof(BladeSetupParameter));
                }
            }
        }

        #endregion

        #region 《字段》
        private readonly double z1RefSensorVoltage = 5.0;
        private readonly double z2RefSensorVoltage = 5.0;
        private readonly string z1VoltageProperyName;
        private readonly string z2VoltageProperyName;
        private double z1Schedule = 100;
        private double z2Schedule = 100;
        private double z1SensorVoltage = 5;
        private double z2SensorVoltage = 5;
        private BladeManager _bladeManager;
        #endregion

        #region 《构造和析构》
        public BladeInfoUCBaseViewModel(string z1VoltageProperyName , string z2VoltageProperyName)
        {
            this.z1VoltageProperyName = z1VoltageProperyName;
            this.z2VoltageProperyName = z2VoltageProperyName;
        }
        #endregion

        #region 《公共方法》
        protected void SDC_DATA_Struct_Block_PropertyChanged(object sender , PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Contains(z1VoltageProperyName))
            {
                double z1SensorVoltage = GetVoltage(z1VoltageProperyName);
                if (z1SensorVoltage != 0)
                {
                    Z1SensorVoltage = z1SensorVoltage;
                    double value = Math.Round(z1SensorVoltage / z1RefSensorVoltage * 100 , 1);
                    if (value >= 0)
                    {
                        Z1Schedule = value;
                    }
                }
                if(z1VoltageProperyName.Equals(z2VoltageProperyName))
                {
                    Z2SensorVoltage = Z1SensorVoltage;
                    Z2Schedule = Z1Schedule;
                }
            }
            else if (e.PropertyName.Contains(z2VoltageProperyName))
            {
                double z2SensorVoltage = GetVoltage(z2VoltageProperyName);
                if (z2SensorVoltage != 0)
                {
                    Z2SensorVoltage = z2SensorVoltage;
                    double value = Math.Round(z2SensorVoltage / z2RefSensorVoltage * 100 , 1);
                    if (value >= 0)
                    {
                        Z2Schedule = value;
                    }
                }
            }
        }
        #endregion

        #region 《私有方法》


        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
        }

        private bool GetVoltage1(string voltagePropertyName , out float voltage , out double schedule)
        {
            voltage = (float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.GetProperty(voltagePropertyName);
            schedule = Math.Max(0 , Math.Round(voltage / z1RefSensorVoltage * 100 , 1));
            return z1VoltageProperyName.Equals(z2VoltageProperyName);
        }

        private float GetVoltage(string voltagePropertyName) => (float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.GetProperty(voltagePropertyName);
        #endregion

        #region 《重写、实现、覆盖方法》
        protected override void OnViewLoaded()
        {
#if Debug
#else
            Register();
            var equals = GetVoltage1(z1VoltageProperyName , out float voltage , out double schedule);
            Z1SensorVoltage = voltage;
            Z1Schedule = schedule;
            if (equals)
            {
                Z2SensorVoltage = Z1SensorVoltage;
                Z2Schedule = Z1Schedule;
            }
            else
            {
                GetVoltage1(z2VoltageProperyName , out voltage , out schedule);
                Z2SensorVoltage = voltage;
                Z2Schedule = schedule;
            }
#endif
            RouterHelper.FootVM.NoShowToolBox();
            BladeManager = SDCManager.Instance.BladeManager;
            BladeSetupParameter = SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter;
        }

        /// <summary>
        /// 界面注销
        /// </summary>
        public void ViewUnload()
        {
            Disregister();
        }
        #endregion
    }
}
