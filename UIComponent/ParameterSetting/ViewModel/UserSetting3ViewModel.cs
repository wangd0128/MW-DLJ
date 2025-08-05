using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter.System.ExtendFunction;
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
    /// 用户设定参数3VM
    /// </summary>
    public class UserSetting3ViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "UserSetting3";

        private SDCParameter _sdcParameter;

        private SubCTExParameter _subCTExParameter;

        /// <summary>
        /// SubCT参数
        /// </summary>
        public SubCTExParameter SubCTExParameter
        {
            get => _subCTExParameter;
            set
            {
                _subCTExParameter = value;
                OnPropertyChanged(nameof(SubCTExParameter));
            }
        }

        private SubCTSetupParameterItem _subCTSetupParameterItem;

        /// <summary>
        /// SubCT测高
        /// </summary>
        public SubCTSetupParameterItem SubCTSetupParameterItem
        {
            get => _subCTSetupParameterItem;
            set
            {
                _subCTSetupParameterItem = value;
                OnPropertyChanged(nameof(SubCTSetupParameterItem));
            }
        }

        private IonizerWindParameter _ionizerWindParameter;

        /// <summary>
        /// 离子风
        /// </summary>
        public IonizerWindParameter IonizerWindParameter
        {
            get => _ionizerWindParameter;
            set
            {
                _ionizerWindParameter = value;
                OnPropertyChanged(nameof(IonizerWindParameter));
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public UserSetting3ViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        /// <summary>
        /// 加载页面
        /// </summary>
        protected override void OnViewLoaded()
        {
            SubCTExParameter = _sdcParameter.ExtendFunctionParameter.SubCTExItem.Clone() as SubCTExParameter;
            SubCTSetupParameterItem = _sdcParameter.ExtendFunctionParameter.SubCTSetupItem.Clone() as SubCTSetupParameterItem;
            IonizerWindParameter = _sdcParameter.ExtendFunctionParameter.IonizerWindParameter.Clone() as IonizerWindParameter;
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
            _sdcParameter.ExtendFunctionParameter.SubCTExItem.UpdatePartParameter(SubCTExParameter);
            _sdcParameter.ExtendFunctionParameter.SubCTSetupItem.UpdatePartParameter(SubCTSetupParameterItem);
            _sdcParameter.ExtendFunctionParameter.IonizerWindParameter.UpdatePartParameter(IonizerWindParameter);

            _sdcParameter.ExtendFunctionParameter.SubCTExItem = SubCTExParameter.Clone() as SubCTExParameter;
            _sdcParameter.ExtendFunctionParameter.SubCTSetupItem = SubCTSetupParameterItem.Clone() as SubCTSetupParameterItem;
            _sdcParameter.ExtendFunctionParameter.IonizerWindParameter = IonizerWindParameter.Clone() as IonizerWindParameter;

            _sdcParameter.ExtendFunctionParameter.SubCTSetupItem.XSubCTSetupPos = _sdcParameter.ExtendFunctionParameter.SubCTSetupItem.Z1SubCTSetupStartPos_X;
            _sdcParameter.ExtendFunctionParameter.SubCTSetupItem.YSubCTSetupPos = _sdcParameter.ExtendFunctionParameter.SubCTSetupItem.Z1SubCTSetupStartPos_Y;
            _sdcParameter.ExtendFunctionParameter.SubCTSetupItem.X2SubCTSetupPos = _sdcParameter.ExtendFunctionParameter.SubCTSetupItem.Z2SubCTSetupStartPos_X;
            _sdcParameter.ExtendFunctionParameter.SubCTSetupItem.Y2SubCTSetupPos = _sdcParameter.ExtendFunctionParameter.SubCTSetupItem.Z2SubCTSetupStartPos_Y;
            _sdcParameter.ExtendFunctionParameter.WriteAndCimReport();

            LogService.LogInfoProcess($"DMW,用户参数设定3,OK");

            SDCManager.Instance.ParamterManager.UpLoadToPLC(_sdcParameter.ExtendFunctionParameter.IonizerWindParameter);

            ParameterManager.Instance.CalcSharpenSurplus();
            LogService.LogShowString("参数保存成功!");
        }

        /// <summary>
        /// 跳转到参数1页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Param1Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.UserSetting);
        }

        /// <summary>
        /// 跳转到参数2页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Param2Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.UserSetting2);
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
    }
}
