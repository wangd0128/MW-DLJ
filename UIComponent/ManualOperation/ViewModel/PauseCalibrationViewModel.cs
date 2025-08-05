using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ManualOperation.ViewModel
{
    /// <summary>
    /// 暂停校正VM
    /// </summary>
    public class PauseCalibrationViewModel : Screen, IPage, IInjectionAware
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "PauseCalibration";

        private SDCManager _sdcManager;

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public PauseCalibrationViewModel()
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
        /// 图像控件加载前触发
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
        /// 开始，回到切割状态页面
        /// </summary>
        public void StartCmd()
        {
            RouterHelper.Jump(RouterHelper.CutStatus);
        }

        /// <summary>
        /// 终止全自动
        /// </summary>
        public void AbortOperationCmd()
        {
            RouterHelper.Jump(RouterHelper.AutoCut);
        }

        /// <summary>
        /// 暂停2
        /// </summary>
        public void PauseCalibration2Cmd()
        {
            RouterHelper.Jump(RouterHelper.PauseCalib2);
        }
    }
}
