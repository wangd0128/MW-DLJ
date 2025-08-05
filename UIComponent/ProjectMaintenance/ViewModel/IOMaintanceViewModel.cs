using MaxwellControl.Controls;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.UIControl.ViewModel;
using MwFramework.ManagerService;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.UIComponent.Recipe.View;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ProjectMaintenance.ViewModel
{
    /// <summary>
    /// IO维护VM
    /// </summary>
    public class IOMaintanceViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "IOMaintance";

        private string _enterPage;

        public IOMaintainSDCViewModel Service { get; set; }

        public IOMaintanceViewModel(IOMaintainSDCViewModel service)
        {
            Service = service;
        }

        protected override void OnViewLoaded()
        {
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            try
            {
                if (args != null && args.Count() > 0)
                {
                    _enterPage = args[0].ToString();
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 返回
        /// </summary>
        public void GoBack()
        {
            RouterHelper.Jump(_enterPage);
        }
    }
}
