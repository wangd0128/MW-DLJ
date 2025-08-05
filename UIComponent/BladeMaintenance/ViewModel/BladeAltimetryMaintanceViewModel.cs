using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.Common;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 测高选择页面VM
    /// </summary>
    public class BladeAltimetryMaintanceViewModel: Screen, IPage
    {
        /// <summary>
        /// 刀片测高
        /// </summary>
        public string Name { get; set; } = "BladeAltimetryMaintance";

        public BladeAltimetryMaintanceViewModel()
        {
        }

        protected override void OnViewLoaded()
        {
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        #region 页面跳转

        /// <summary>
        /// 返回刀片维护首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.BladeMaintHome);
        }

        /// <summary>
        /// 跳转非接触测高
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ShowBladeNonContactAltimetryMaintance()
        {
            RouterHelper.Jump(RouterHelper.NonContactAltimetry, RouterHelper.AltimetryHome);
        }

        /// <summary>
        /// 跳转工作台测高
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ShowBladeContactAltimetryMaintance()
        {
            RouterHelper.Jump(RouterHelper.ContactAltimetry, RouterHelper.AltimetryHome);
        }

        /// <summary>
        /// 跳转传感器位置调准测高
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ShowBladeSensorAltimetryMaintance()
        {
            RouterHelper.Jump(RouterHelper.SensorAltimetry, RouterHelper.AltimetryHome);
        }

        /// <summary>
        /// 跳转磨刀台测高
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ShowBladeSharpeningAltimetryMaintance()
        {
            RouterHelper.Jump(RouterHelper.SharpenAltimetry, RouterHelper.AltimetryHome);
        }

        #endregion
    }
}
