using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Common;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ParameterSetting.ViewModel
{
    /// <summary>
    /// 手动测量VM
    /// </summary>
    public class ManualMeasurementViewModel : Screen, IPage, IInjectionAware
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "ManualMeasurement";

        private SDCManager _sdcManager;
        private string _enterPage;

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        public ManualMeasurementViewModel()
        {
            _sdcManager = SDCManager.Instance;
        }

        protected override void OnViewLoaded()
        {
            CameraVision.focusType = FocusType.Normal;
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 图像控件加载触发
        /// </summary>
        public void ParametersInjected()
        {
            if (CameraVision.Device is null)
            {
                //初始化操作低倍
                var hardwareDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
                CameraVision.Device = hardwareDevice;
            }
        }

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            _enterPage = args[0].ToString();
        }

        /// <summary>
        /// 光量
        /// </summary>
        public void LightAdjustmentCmd()
        {
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, FocusType.Normal);
        }

        /// <summary>
        /// 对焦
        /// </summary>
        public void FocusAdjustmentCmd()
        {
            if (CameraVision.Device == _sdcManager.DeviceManager.GetLowHighDeviceGroup(true))
            {
                LogService.LogShowString("当前观测相机为粗定位相机，无法进行对焦动作");
                return;
            }

            RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVision.Device, false, FocusType.Normal);
        }

        /// <summary>
        /// 返回
        /// </summary>
        public void GoBack()
        {
            if (_enterPage == "RecipeInfo")
            {
                RouterHelper.Jump(RouterHelper.RecipeInfo);
            }
            else
            {
                RouterHelper.Jump(RouterHelper.ParamMaintHome);
            }
        }
    }
}
