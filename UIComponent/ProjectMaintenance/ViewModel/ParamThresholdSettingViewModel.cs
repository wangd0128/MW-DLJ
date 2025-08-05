using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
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

namespace MXSDC2023.UIComponent.ProjectMaintenance.ViewModel
{
    /// <summary>
    /// 参数阈值设定VM
    /// </summary>
    public class ParamThresholdSettingViewModel : Screen, IPage
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private ParamThresholdSettingItem _paramThresholdSettingItem;

        #endregion

        #region Porpertys

        /// <summary>
        /// 参数阈值设定
        /// </summary>
        public string Name { get; set; } = "ParamThresholdSetting";

        /// <summary>
        /// 参数缓存
        /// </summary>
        public ParamThresholdSettingItem ParamThresholdSettingItem
        {
            get => this._paramThresholdSettingItem;
            set
            {
                this._paramThresholdSettingItem = value;
                OnPropertyChanged(nameof(ParamThresholdSettingItem));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public ParamThresholdSettingViewModel()
        {
            this._sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            ParamThresholdSettingItem = this._sdcParameter.ParamThresholdSettingParam.Item.Clone() as ParamThresholdSettingItem;
            RouterHelper.FootVM.NoShowToolBox();
        }

        /// <summary>
        /// 修改保存
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            try
            {
                _sdcParameter.ParamThresholdSettingParam.Item.UpdatePartParameter(ParamThresholdSettingItem);

                this._sdcParameter.ParamThresholdSettingParam.Item = ParamThresholdSettingItem.Clone() as ParamThresholdSettingItem;
                this._sdcParameter.ParamThresholdSettingParam.Write();

                LogService.LogInfoProcess($"DMW,参数阈值设定,OK");

                LogService.LogShowString("保存成功！");
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #region 页面跳转

        /// <summary>
        /// 跳转设备参数1页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void EquipmentParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPParam);
        }

        /// <summary>
        /// 跳转设备参数2页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void EquipmentParam2Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPParam2);
        }

        /// <summary>
        /// 跳转设备参数3页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void EquipmentParam3Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPParam3);
        }

        /// <summary>
        /// 返回上级页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ProjectMaintHome);
        }

        #endregion

        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion
    }
}
