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

namespace MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel
{
    /// <summary>
    /// Home VM
    /// </summary>
    public class HomeViewModel:Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "ManufacturerMaintenanceHome";

        public HomeViewModel()
        {
        }

        protected override void OnViewLoaded()
        {
            RouterHelper.FootVM.NoShowToolBox();

            base.OnViewLoaded();
        }

        /// <summary>
        /// 轴参数设定
        /// </summary>
        public void AxisParamSettingCmd()
        {
            RouterHelper.Jump(RouterHelper.AxisParamSet);
        }

        /// <summary>
        /// 激光干涉仪页面
        /// </summary>
        public void LaserInterferometerCmd()
        {
            RouterHelper.Jump(RouterHelper.LaserInterferometer);
        }

        /// <summary>
        /// 轴位置修正页面
        /// </summary>
        public void AxisPositionCorrectionCmd()
        {
            RouterHelper.Jump(RouterHelper.AxisPosCorrect);
        }

        /// <summary>
        /// 扭力设定页面
        /// </summary>
        public void TorqueSettingCmd()
        {
            RouterHelper.Jump(RouterHelper.TorqueSet);
        }

        /// <summary>
        /// Z轴重复定位页面
        /// </summary>
        public void ZAxisRepeatedPositionCmd()
        {
            RouterHelper.Jump(RouterHelper.ZAxisRepeatPos);
        }

        /// <summary>
        /// 精度补偿
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="args">参数</param>
        public void CutAccuracyVerify(object sender, RoutedEventArgs args)
        {
            RouterHelper.Jump(RouterHelper.AccuracyVerify);
            RouterHelper.FootVM.NoShowToolBox();
        }

        /// <summary>
        /// 返回Home
        /// </summary>
        public void Goback()
        {
            RouterHelper.Jump(RouterHelper.Home);
        }
    }
}
