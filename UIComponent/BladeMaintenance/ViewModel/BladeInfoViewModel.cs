using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter.System.BladeAbout;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 刀片信息
    /// </summary>
    public class BladeInfoViewModel : Screen, IPage
    {
        private SDCManager _sdcManager;
        private string _sourcePageName;
        private object _jumpContext;

        /// <summary>
        /// 刀片信息
        /// </summary>
        public string Name { get; set; } = "BladeInfo";

        /// <summary>
        /// 参数管理
        /// </summary>
        public SDCParameter SDCParameter { get => SDCManager.Instance.ParamterManager.Parameter; }


        private BladeManager _bladeManager;
        /// <summary>
        /// 刀片管理
        /// </summary>
        public BladeManager BladeManager
        {
            get { return _bladeManager; }
            set
            {

                _bladeManager = value;
                OnPropertyChanged(nameof(BladeManager));

            }
        }

        private BladeSetupParameter _bladeSetupParameter;

        public BladeSetupParameter BladeSetupParameter
        {
            get { return _bladeSetupParameter; }
            set
            {
                if (_bladeSetupParameter != value)
                {
                    _bladeSetupParameter = value;
                    OnPropertyChanged(nameof(BladeSetupParameter));
                }
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public BladeInfoViewModel()
        {
            _sdcManager = SDCManager.Instance;
        }

        /// <summary>
        /// Z1累计切割数据清零
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnZ1DataClear(object sender, RoutedEventArgs e)
        {
            try
            {
                BladeManager.Z1BladeInfoItem.CumulativeCutLengthReset = 0;
                BladeManager.Z1BladeInfoItem.CumulativeCutLinesReset = 0;
                BladeManager.SaveBladeInformation();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// Z2累计切割数据清零
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnZ2DataClear(object sender, RoutedEventArgs e)
        {
            try
            {
                BladeManager.Z2BladeInfoItem.CumulativeCutLengthReset = 0;
                BladeManager.Z2BladeInfoItem.CumulativeCutLinesReset = 0;
                BladeManager.SaveBladeInformation();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 关闭预切
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void PreCutTurnOff(object sender, RoutedEventArgs e)
        {
            try
            {
                _sdcManager.CutHelper.StopPreCut();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 界面加载事件
        /// </summary>
        protected override void OnViewLoaded()
        {
            //界面加载时加载BladeInfo
            BladeManager = SDCManager.Instance.BladeManager;

            BladeSetupParameter = SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter;

            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 返回刀片维护首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            if (_sourcePageName.Equals("BladeBreakageHandle"))
            {
                RouterHelper.Jump(RouterHelper.BladeBreakHandle, _jumpContext);
            }
            else
            {
                RouterHelper.Jump(_sourcePageName, _jumpContext);
            }
        }

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            if (args != null)
            {
                if (args.Length > 0)
                {
                    _sourcePageName = args[0].ToString();
                }

                if (args.Length > 1)
                {
                    _jumpContext = args[1];
                }
            }
        }
    }
}
