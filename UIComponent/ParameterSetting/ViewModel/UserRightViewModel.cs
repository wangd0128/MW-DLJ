using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ParameterSetting.ViewModel
{
    /// <summary>
    /// 用户权限界面
    /// </summary>
    public class UserRightViewModel : Screen, IPage
    {
        #region Fields

        private SDCManager _sdcManager = null;


        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "UserRight";

        #endregion

        #region Initialize Function

        /// <summary>
        /// initialize function
        /// </summary>
        public UserRightViewModel()
        {
            _sdcManager = SDCManager.Instance;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {

            RouterHelper.FootVM.ShowDirect();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 目录界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnDirectoryClick(object sender, RoutedEventArgs e)
        {
            if (IoC.Get<IUserManager>().CurrentUserName == "管理员" ||
                IoC.Get<IUserManager>().CurrentUserName == "工程师")
                RouterHelper.Jump(RouterHelper.UserRightDirectory);
        }

        /// <summary>
        /// 功能界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnFunctionClick(object sender, RoutedEventArgs e)
        {
            if (IoC.Get<IUserManager>().CurrentUserName == "管理员" ||
                IoC.Get<IUserManager>().CurrentUserName == "工程师")
                RouterHelper.Jump(RouterHelper.UserRightFunction);
        }

       

        /// <summary>
        /// 返回
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnGoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.UserSetting);

        }

        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion
    }
}
