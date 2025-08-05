using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.ManufacturerMaintenance;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel
{
    /// <summary>
    /// 可选功能VM
    /// </summary>
    public class OptionalFunctionViewModel:Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "ManufacturerMaintenanceOptionalFunction";

        private SDCParameter _sdcParameter;
        private PermissionsParameterItem _permissionsItem;
        private IEventAggregator eventAggregator;

        /// <summary>
        /// 权限
        /// </summary>
        public PermissionsParameterItem PermissionsItem
        {
            get => _permissionsItem;
            set
            {
                _permissionsItem = value;
                OnPropertyChanged(nameof(PermissionsItem));
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public OptionalFunctionViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            eventAggregator = IoC.Get<IEventAggregator>();
        }

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            PermissionsItem = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Clone() as PermissionsParameterItem;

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
            try
            {
                _sdcParameter.ManufacturerParameter.PermissionsItem.Item.UpdatePartParameter(PermissionsItem);

                _sdcParameter.ManufacturerParameter.PermissionsItem.Item = PermissionsItem.Clone() as PermissionsParameterItem;
                _sdcParameter.ManufacturerParameter.Write();

                LogService.LogInfoProcess("DMW,选配功能,OK");

                eventAggregator?.Publish(_sdcParameter.ManufacturerParameter.PermissionsItem);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 跳转到扭力设定页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void TorqueSettingCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.TorqueSet);
        }

        /// <summary>
        /// 跳转到BBD测试页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BBDTestCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.BBDTest);
        }

        /// <summary>
        /// 返回制造商维护主页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.MFRMaintHome);
        }


        #region Private Methods

       


        #endregion
    }
}
