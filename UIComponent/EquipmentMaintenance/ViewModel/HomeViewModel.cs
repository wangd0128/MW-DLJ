using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.EquipmentMaintenance.ViewModel
{
    /// <summary>
    /// Home VM
    /// </summary>
    public class HomeViewModel:Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "EquipmentMaintenanceHome";

        public HomeViewModel()
        {
        }

        protected override void OnViewLoaded()
        {
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 料盒设置
        /// </summary>
        public void CassetteParamCmd()
        {
            RouterHelper.Jump(RouterHelper.CassetteParam);
        }

        /// <summary>
        /// 尺寸切换
        /// </summary>
        public void SizeSwitchCmd()
        {
            RouterHelper.Jump(RouterHelper.SizeSwitch);
        }

        /// <summary>
        /// 轴位置
        /// </summary>
        public void AxisPositionCmd()
        {
            RouterHelper.Jump(RouterHelper.AxisPos);
        }

        /// <summary>
        /// 气压阈值
        /// </summary>
        public void PressureThresholdCmd()
        {
            RouterHelper.Jump(RouterHelper.PressureThreshold);
        }

        /// <summary>
        /// 相机标定
        /// </summary>
        public void CameraCalibCmd()
        {
            RouterHelper.Jump(RouterHelper.CameraCalib);
        }

        /// <summary>
        /// 光源控制
        /// </summary>
        public void LightControllerCmd()
        {
            RouterHelper.Jump(RouterHelper.LightController);
        }

        /// <summary>
        /// 磨刀台更换
        /// </summary>
        public void SharpeningTableReplaceCmd()
        {
            if (!DeviceManager.Instance.PLCControler.IsCutSafeState(true))
            {
                LogService.LogShowString("切割安全门打开，请关闭后重试!");
                return;
            }

            if (!DeviceManager.Instance.PLCControler.IsLoadDoorClosed())
            {
                LogService.LogShowString("上料门打开，请关闭后重试!");
                return;
            }
            RouterHelper.Jump(RouterHelper.SharpenTableReplace);
        }

        /// <summary>
        /// 返回Home
        /// </summary>
        public void Goback()
        {
            RouterHelper.Jump(RouterHelper.Home);
        }
    }
}
