using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.UIControl;
using MXSDC2023.Common;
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
    /// 光源控制VM
    /// </summary>
    public class LightControllerViewModel: Conductor<Screen>, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "LightController";

        public LightControllerViewModel(LighterViewModel manager)
        {
            manager.PageChangeBarVisibility = Visibility.Collapsed;
            ActiveItem = manager;
        }

        protected override void OnViewLoaded()
        {
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 返回设备维护首页
        /// </summary>
        public void Goback()
        {
            RouterHelper.Jump(RouterHelper.EQPMaintHome);
        }
    }
}
