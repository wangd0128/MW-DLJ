using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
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
    /// 通用清洗参数VM
    /// </summary>
    public class GeneralCleaningParamViewModel : Screen, IPage
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private WashSetUpItem _washSetUpItem;
        private double _oDiameter;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "GeneralCleaningParam";

        /// <summary>
        /// 清洗水参数
        /// </summary>
        public WashSetUpItem WashSetUpItem
        {
            get => _washSetUpItem;
            set
            {
                _washSetUpItem = value;
                OnPropertyChanged(nameof(WashSetUpItem));
            }
        }

        /// <summary>
        /// 晶圆直径
        /// </summary>
        public double ODiameter
        {
            get => _oDiameter;
            set
            {
                _oDiameter = value;
                OnPropertyChanged(nameof(ODiameter));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public GeneralCleaningParamViewModel()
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
            _sdcParameter.WashSetting.Item.WashSetUpItem.UpdatePartParameter(WashSetUpItem);

            _sdcParameter.WashSetting.Item.WashSetUpItem = WashSetUpItem.Clone() as WashSetUpItem;
            _sdcParameter.WashSetting.WriteAndCimReport();

            LogService.LogInfoProcess($"DMW,通用清洗参数,OK");

            if (_sdcParameter.RecipeInfoItem.IsGeneralCutWash)
            {
                SDCManager.Instance.ParamterManager.UpLoadToPLC(_sdcParameter.WashSetting.Item.WashSetUpItem);

                float unloadAngle = (float)(SDCManager.Instance.ParamterManager.Parameter.EquipmentParameter.EquipmentInfoItem.CTLoadAngle + float.Parse(_sdcParameter.WashSetting.Item.WashSetUpItem.ExitAngle));

                SDCManager.Instance.DeviceManager.PLCControler.SetCleanUnloadAngle(unloadAngle);
            }
        }

        #region 页面跳转

        /// <summary>
        /// 返回功能选择页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.FunctionSelect);
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            WashSetUpItem = _sdcParameter.WashSetting.Item.WashSetUpItem.Clone() as WashSetUpItem;
            ODiameter = _sdcParameter.RecipeInfoItem.ODiameter;
            RouterHelper.FootVM.ShowDirect();
            base.OnViewLoaded();
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
