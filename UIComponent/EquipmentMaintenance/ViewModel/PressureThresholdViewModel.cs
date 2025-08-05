using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.EquipmentMaintenance.ViewModel
{
    /// <summary>
    /// 气压阈值VM
    /// </summary>
    public class PressureThresholdViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "PressureThreshold";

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

        private bool _isCleanESDFixed;

        /// <summary>
        /// 清洗区ESD功能是否启用
        /// </summary>
        public bool IsCleanESDFixed
        {
            get => _isCleanESDFixed;
            set
            {
                _isCleanESDFixed = value;
                OnPropertyChanged(nameof(IsCleanESDFixed));
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public PressureThresholdViewModel()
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

            IsCleanESDFixed = _paramManager.Parameter.ManufacturerParameter.PermissionsItem.Item.Permissions.First(w => w.ItemName == "清洗区ESD侦测").Enabled;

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

            LogService.LogInfoProcess("DMW,气压阈值,OK");
        }

        /// <summary>
        /// 跳转温度阈值页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void TemperatureThresholdCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.TEMPThreshold);
        }

        /// <summary>
        /// 跳转水流量阈值页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void WaterDischargeCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.WaterDischarge);
        }

        /// <summary>
        /// 返回设备维护首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPMaintHome);
        }
    }
}
