using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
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
    /// 设备参数3VM
    /// </summary>
    public class EquipmentParam3ViewModel : Screen, IPage
    {
        #region Fields

        private ParameterManager _parameterManager;
        private SDCParameter _sdcParameter;
        private DeviceManager _deviceManager;
        private OriginOffsetParameter _originOffsetParam;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "EquipmentParam3";

        /// <summary>
        /// 原点偏移参数缓存
        /// </summary>
        public OriginOffsetParameter OriginOffsetParam
        {
            get => _originOffsetParam;
            set
            {
                _originOffsetParam = value;
                OnPropertyChanged(nameof(OriginOffsetParam));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public EquipmentParam3ViewModel()
        {
            this._parameterManager = SDCManager.Instance.ParamterManager;
            this._sdcParameter = this._parameterManager.Parameter;
            this._deviceManager = SDCManager.Instance.DeviceManager;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            OriginOffsetParam = _sdcParameter.EquipmentParameter.OriginOffsetParameter.Clone() as OriginOffsetParameter;
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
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
                _sdcParameter.EquipmentParameter.OriginOffsetParameter.UpdatePartParameter(OriginOffsetParam);

                _sdcParameter.EquipmentParameter.OriginOffsetParameter = OriginOffsetParam.Clone() as OriginOffsetParameter;
                this._parameterManager.UpLoadToPLCUseBuff(_sdcParameter.EquipmentParameter.OriginOffsetParameter);
                _deviceManager.PLCControler.UpdateOriginOffsetParamPLC(_sdcParameter.EquipmentParameter.OriginOffsetParameter);

                _sdcParameter.EquipmentParameter.Write();

                LogService.LogInfoProcess($"DMW,设备参数3,OK");
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #region 页面跳转

        /// <summary>
        /// 跳转到设备参数1页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void EquipmentParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPParam);
        }

        /// <summary>
        /// 跳转到设备参数2页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void EquipmentParam2Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPParam2);
        }

        /// <summary>
        /// 跳转参数阈值设定页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ParamRangeSetting(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ParamThresholdSet);
        }

        /// <summary>
        /// 返回工程维护页面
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
