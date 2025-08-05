using Maxwell.SemiFramework.Controls.Models;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace MXSDC2023.UIComponent.AutoOperation.ViewModel
{
    /// <summary>
    /// 料盒界面显示ViewModel
    /// </summary>
    public class WaferBoxConditionViewModel : Screen, IPage
    {
        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "WaferBoxCondition";

        /// <summary>
        /// 晶圆状态刷新辅助类
        /// </summary>
        [Inject]
        public CassetteStatusRefreshHelper CassetteStatusRefreshHelper { get; set; }

        /// <summary>
        /// initialize function
        /// </summary>
        /// <param name="router">界面路由</param>
        public WaferBoxConditionViewModel()
        {
        }

        /// <summary>
        /// 返回之前界面
        /// </summary>
        public void GoBack()
        {
            //RouterHelper.Jump(RouterHelper.FullAutoCut);
            RouterHelper.GoBack();
        }

        /// <summary>
        /// 加载界面
        /// </summary>
        protected override void OnViewLoaded()
        {
            CassetteStatusRefreshHelper.AttachStatusMonitor();

            RouterHelper.FootVM.NoShowToolBox();

            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面Unload事件
        /// </summary>
        public void WaferBoxConditionViewUnloaded()
        {
            CassetteStatusRefreshHelper.DetachStatusMonitor();
        }
    }
}
