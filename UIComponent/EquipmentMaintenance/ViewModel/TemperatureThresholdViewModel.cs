using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MXSDC2023.BLL;
using System.Windows;
using MXSDC2023.Common;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.ParameterOperator;

namespace MXSDC2023.UIComponent.EquipmentMaintenance.ViewModel
{
    /// <summary>
    /// 温度阈值VM
    /// </summary>
    public class TemperatureThresholdViewModel:Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "TemperatureThreshold";

        private ParameterManager _paramManager;

        private PressureThresholdParameterItem _param;

        /// <summary>
        /// <inheritdoc cref="MXSDC2023.Models.Parameter.System.PressureThresholdParameterItem"/>
        /// </summary>
        public PressureThresholdParameterItem PressureThresholdParam
        {
            get => _param;
            set
            {
                _param = value;
                OnPropertyChanged(nameof(PressureThresholdParam));
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public TemperatureThresholdViewModel()
        {
            _paramManager = SDCManager.Instance.ParamterManager;
        }

        /// <summary>
        /// 加载页面
        /// </summary>
        protected override void OnViewLoaded()
        {
            PressureThresholdParam = _paramManager.Parameter.PressureThresholdParam.Item.Clone() as PressureThresholdParameterItem;
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            _paramManager.Parameter.PressureThresholdParam.Item.UpdatePartParameter(PressureThresholdParam);

            _paramManager.Parameter.PressureThresholdParam.Item = PressureThresholdParam.Clone() as PressureThresholdParameterItem;
            _paramManager.UpLoadToPLC(_paramManager.Parameter.PressureThresholdParam.Item);
            _paramManager.Parameter.PressureThresholdParam.WriteAndCimReport();

            LogService.LogInfoProcess("DMW,温度阈值,OK");
        }

        /// <summary>
        /// 跳转压力传感器页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void PressureThresholdCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.PressureThreshold);
        }

        /// <summary>
        /// 跳转流量传感器页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void WaterDischargeCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.WaterDischarge);
        }

        /// <summary>
        /// 返回设备维护页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPMaintHome);
        }
    }
}
