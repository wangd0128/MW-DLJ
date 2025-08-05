using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.ControlCanvas.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using Stylet;
using StyletIoC;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.EquipmentMaintenance.ViewModel
{
    /// <summary>
    /// 相机标定VM
    /// </summary>
    public class CameraCalibViewModel : Screen, IPage, IInjectionAware
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "CameraCalib";

        private SDCManager _sdcManager;
        private IParameterManager _pManager;
        private IGroupService _groupService;

        /// <summary>
        /// 设备
        /// </summary>
        private DeviceManager DeviceManager { get => DeviceManager.Instance; }

        /// <summary>
        /// 相机校准 VM
        /// </summary>
        public CameraCalibPartViewModel CameraCalibPartVM { get; set; }

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        public CameraCalibViewModel(IGroupService gs, IParameterManager pmanger)
        {
            _sdcManager = SDCManager.Instance;
            _pManager = pmanger;
            _groupService = gs;
        }

        /// <summary>
        /// 所有Inject注入对象注入完成后触发
        /// </summary>
        public void ParametersInjected()
        {
            CameraCalibPartVM = new CameraCalibPartViewModel(_groupService.Devices,
               DeviceManager.GetAxisByName(AxisName.Axis_X),
               DeviceManager.GetAxisByName(AxisName.Axis_Y_1),
               DeviceManager.GetAxisByName(AxisName.Axis_Z_1),
               DeviceManager.GetAxisByName(AxisName.Axis_Theta),
               _pManager as IParamList, "ProductCalibRun");

            CameraCalibPartVM.CameraVision = CameraVision;

            if (CameraCalibPartVM.CameraVision.Device is null)
            {
                //初始化操作低倍
                CameraCalibPartVM.CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
            }

            CameraCalibPartVM.Regions = CameraCalibPartVM.CameraVision.Regions;
            CameraCalibPartVM.CameraVision.IsCrossingLineVisible = true;

            CameraCalibPartVM.InitVM(_pManager as IParamList);
        }

        protected override void OnViewLoaded()
        {
            CameraVision.focusType = FocusType.Normal;
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 返回设备维护首页
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPMaintHome);
        }
    }
}
