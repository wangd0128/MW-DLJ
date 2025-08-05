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

namespace MXSDC2023.UIComponent.ProjectMaintenance.ViewModel
{
    /// <summary>
    /// 工程维护主页VM
    /// </summary>
    public class HomeViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "ProjectMaintenanceHome";

        protected override void OnViewLoaded()
        {
            RouterHelper.FootVM.NoShowToolBox();

            base.OnViewLoaded();
        }

        /// <summary>
        /// IO维护
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void IOMaintanceCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.IOMaint, RouterHelper.ProjectMaintHome);
        }

        /// <summary>
        /// 轴操作
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void AxisOperationCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.AxisOperation);
        }

        /// <summary>
        /// 端面修整列表
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void EndFaceRepairListCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EndFaceList);
        }

        /// <summary>
        /// Cim测试
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void CimTestCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.CimTest);
        }

        /// <summary>
        /// IO状态
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void IOStatusCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.IOStatus);
        }

        /// <summary>
        /// 设备参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void EquipmentParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPParam);
        }

        /// <summary>
        /// 返回主页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Goback(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.Home);
        }
    }
}
