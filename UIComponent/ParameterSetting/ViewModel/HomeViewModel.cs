using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.Common;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ParameterSetting.ViewModel
{
    /// <summary>
    /// 参数维护主页VM
    /// </summary>
    public class HomeViewModel:Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "ParameterSettingHome";

        public HomeViewModel()
        {
        }

        protected override void OnViewLoaded()
        {
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 功能参数
        /// </summary>
        public void FunctionSelectionCmd()
        {
            RouterHelper.Jump(RouterHelper.FunctionSelect);
        }

        /// <summary>
        /// 用户设定
        /// </summary>
        public void UserSettingCmd()
        {
            RouterHelper.Jump(RouterHelper.UserSetting);
        }

        /// <summary>
        /// 预切割
        /// </summary>
        public void PreCutListCmd()
        {
            RouterHelper.Jump(RouterHelper.PreCutList);
        }

        /// <summary>
        /// 手动测量
        /// </summary>
        public void ManualMeasurementCmd()
        {
            RouterHelper.FootVM.NoShowToolBox();

            //切入此界面时将底部切割参数界面禁用
            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.RecipeInfo));

            RouterHelper.Jump(RouterHelper.SemiStepMeasure, RouterHelper.ParamMaintHome, new Action(() => ReleaseRecipeView()));
        }

        /// <summary>
        /// 返回Home
        /// </summary>
        public void Goback()
        {
            RouterHelper.Jump(RouterHelper.Home);
        }

        private void ReleaseRecipeView()
        {
            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.None));
        }
    }
}
