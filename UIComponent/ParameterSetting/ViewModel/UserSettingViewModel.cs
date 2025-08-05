using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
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
    /// 用户设定1VM
    /// </summary>
    public class UserSettingViewModel : Screen, IPage
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private UserDefineParameterItem _userDefineParam;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "UserSetting";

        /// <summary>
        /// 参数
        /// </summary>
        public UserDefineParameterItem UserDefineParam
        {
            get => _userDefineParam;
            set
            {
                _userDefineParam = value;
                OnPropertyChanged(nameof(UserDefineParam));
            }
        }

        private double _ODiameter = 0;

        public double ODiameter
        {
            get => _ODiameter;
            set
            {
                _ODiameter = value;
                OnPropertyChanged(nameof(ODiameter));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public UserSettingViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            _sdcParameter.UserDefine.Item.UpdatePartParameter(UserDefineParam);

            _sdcParameter.UserDefine.Item = UserDefineParam.Clone() as UserDefineParameterItem;
            _sdcParameter.UserDefine.WriteAndCimReport();

            LogService.LogInfoProcess($"DMW,用户参数设定1,OK");

            SDCManager.Instance.ParamterManager.UpLoadToPLC(_sdcParameter.UserDefine.Item);

            LogService.LogShowString("参数保存成功!");
        }

        #region 页面跳转

        /// <summary>
        /// 跳转参数2页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Param2Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.UserSetting2);
        }

        /// <summary>
        /// 跳转参数3页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Param3Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.UserSetting3);
        }

        /// <summary>
        /// 返回参数维护首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ParamMaintHome);
        }

        /// <summary>
        /// 跳转用户密码页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void UserRightCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.UserRight);
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 页面加载事件
        /// </summary>
        protected override void OnViewLoaded()
        {
            UserDefineParam = _sdcParameter.UserDefine.Item.Clone() as UserDefineParameterItem;
            this.ODiameter = (IoC.Get<IParameterManager>() as IParamList).GetRecipeParameter<RecipeInfoItem>().ODiameter;
            RouterHelper.FootVM.NoShowToolBox();
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
