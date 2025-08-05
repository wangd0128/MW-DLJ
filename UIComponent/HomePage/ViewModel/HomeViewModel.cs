using Maxwell.SemiFramework.Data.SemiTermDef;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Events;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// 主页面视图模型
    /// </summary>
    public class HomeViewModel : Screen, IPage
    {
        #region Fields

        private IUserManager _userManager = null;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "Home";

        private Visibility _manufacturerMaintenanceVisibility = Visibility.Visible;

        public Visibility ManufacturerMaintenanceVisibility
        {
            get => _manufacturerMaintenanceVisibility;
            set
            {
                if (_manufacturerMaintenanceVisibility != value)
                {
                    _manufacturerMaintenanceVisibility = value;
                    OnPropertyChanged(nameof(ManufacturerMaintenanceVisibility));
                }
            }
        }

        #endregion

        #region Initialize Function

        public HomeViewModel()
        {
            _userManager = IoC.Get<IUserManager>();
        }

        #endregion

        #region Public Function

        #region 页面跳转

        /// <summary>
        /// 全自动切割
        /// </summary>
        public void AutoCutStandByViewCmd()
        {
            //切入全自动切割界面时确认部分配方数据
            var processTempData = SDCManager.Instance.ProcessData;
            var sdcParameter = SDCManager.Instance.ParamterManager.Parameter;

            var item = sdcParameter.RecipeInfoItem;
            var aitem = sdcParameter.AlignInfoItem;
            //TODO SubIndex
            if (item != null && aitem != null)
            {
                processTempData.SetCuttingParameter(EChannelType.CH1, item.DownLengthZ1, item.DownLengthZ2, item.CutSpeed, item.CutMethod, item.CutMode, item.CutDirection, aitem.AlignModel);
                processTempData.SetCuttingParameter(EChannelType.CH2, item.DownLengthZ1, item.DownLengthZ2, item.CutSpeed, item.CutMethod, item.CutMode, item.CutDirection, aitem.AlignModel);
            }
            RouterHelper.Jump(RouterHelper.FullAutoCut);
        }

        /// <summary>
        /// 手动操作
        /// </summary>
        public void ShowManualOperation()
        {
            RouterHelper.Jump(RouterHelper.ManualOperationHome);
        }

        /// <summary>
        /// 切割参数（程式配方）
        /// </summary>
        public void ShowRecipe()
        {
            RouterHelper.Jump(RouterHelper.RecipeList, RouterHelper.Home);
            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.RecipeInfo));
        }

        /// <summary>
        /// 刀片维护
        /// </summary>
        public void ShowBladeMaintenance()
        {
            RouterHelper.Jump(RouterHelper.BladeMaintHome);
        }

        /// <summary>
        /// 参数维护
        /// </summary>
        public void ShowParameterSetting()
        {
            RouterHelper.Jump(RouterHelper.ParamMaintHome);
        }

        /// <summary>
        /// 设备维护
        /// </summary>
        public void ShowEquipmentMaintenance()
        {
            RouterHelper.Jump(RouterHelper.EQPMaintHome);
        }

        /// <summary>
        /// 工程维护
        /// </summary>
        public void ShowProjectMaintenance()
        {
            RouterHelper.Jump(RouterHelper.ProjectMaintHome);
        }

        /// <summary>
        /// 制造商维护
        /// </summary>
        public void ShowManufacturerMaintenanceHome()
        {
            RouterHelper.Jump(RouterHelper.MFRMaintHome);
        }

        #endregion
        #endregion

        #region Private Function

        protected override void OnViewLoaded()
        {
            if (_userManager.CurrentRoleId != null)
            {
                if (_userManager.CurrentRoleId.Value <= (int)UserRoleType.Administrator)
                {
                    ManufacturerMaintenanceVisibility = Visibility.Visible;
                }
                else
                {
                    ManufacturerMaintenanceVisibility = Visibility.Hidden;
                }
            }

          

            RouterHelper.FootVM.ShowDirect();

            base.OnViewLoaded();
        }
    
        #endregion

        #region Destruct Function

        #endregion

    }
}
