using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.ManualOperation;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.UIComponent.UIHelper;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.EquipmentMaintenance.ViewModel
{
    /// <summary>
    /// 焦距维护VM
    /// </summary>
    public class FocusMaintenanceViewModel : Screen, IPage, IInjectionAware
    {
        #region Fields

        private SDCManager _sdcManager;

        /// <summary>
        /// 设备运行中标识
        /// </summary>
        private bool _isRunning = false;

        /// <summary>
        /// 低倍相机
        /// </summary>
        private HardwareDevice _lowAngleCCD;

        /// <summary>
        /// 高倍相机
        /// </summary>
        private HardwareDevice _highAngleCCD;

        /// <summary>
        /// 组合轴移动相关
        /// </summary>
        private SemiMotion _semiMotion;

        private bool _isFirst;

        #endregion

        #region Properties


        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "FocusMaintenance";

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        private CameraFocusItem _cameraFocusItem;

        /// <summary>
        /// 视觉参数配置
        /// </summary>
        public CameraFocusItem CameraFocusItem
        {
            get
            {
                return _cameraFocusItem;
            }
            set
            {
                if (_cameraFocusItem != value)
                {
                    _cameraFocusItem = value;
                    OnPropertyChanged(nameof(CameraFocusItem));
                }
            }
        }

        public bool IsRunning
        {
            get => _isRunning;
            set
            {
                if (_isRunning != value)
                {
                    _isRunning = value;
                    OnPropertyChanged(nameof(IsRunning));
                }
            }
        }

        #endregion

        #region Initialize function

        /// <summary>
        /// 构造函数
        /// </summary>
        public FocusMaintenanceViewModel()
        {
            _sdcManager = SDCManager.Instance;
            _semiMotion = IoC.Get<SemiMotion>();

            _lowAngleCCD = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
            _highAngleCCD = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
        }

        #endregion


        #region Public Function

        protected override void OnViewLoaded()
        {
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }


        public void BeforePush(params object[] args)
        {
            if (args.Length > 0 && args[0] != null && bool.TryParse(args[0]?.ToString(), out bool isFirst))
            {
                _isFirst = isFirst;
            }

            if (_isFirst)
            {
                BtnMoveToStageCenter();
            }

            CameraVision.focusType = FocusType.None;
        }

        /// <summary>
        /// 界面注销
        /// </summary>
        public void ViewUnload()
        {
           
        }

        /// <summary>
        ///X轴移到上料位
        /// </summary>
        public void AxisXLoadMove()
        {
            try
            {
              
                TaskHelper.TaskRunWithoutToken("AxisXLoadMove", () => { ManualOperationManager.Instance.AxisXLoadMove(); });
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }


        /// <summary>
        /// 移动到台盘中心
        /// </summary>
        public void BtnMoveToStageCenter()
        {
            try
            {
                TaskHelper.TaskRunWithoutToken("MoveToStageCenter",
                    () =>
                    {
                        try
                        {
                            //台盘上有料时不进行真空移动
                            if (SDCManager.Instance.DeviceManager.PLCControler.IsStageVacuumOn())
                            {
                                LogService.LogShowString("台盘上有料，取消移动至台盘中心动作");

                                return;
                            }

                            IsRunning = true;

                            _semiMotion.MoveToStageCenter(CameraVision.Device.Camera.Id);
                        }
                        catch (Exception ex)
                        {
                            LogService.LogDebugInfo(ex.ToString());
                        }
                        finally
                        {
                            IsRunning = false;
                        }
                    },
                    () =>
                {

                });
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 跳转光量页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void LightPage(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, FocusType.None);
        }

        /// <summary>
        /// 跳转对焦页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void FocusPage(object sender, RoutedEventArgs e)
        {
            _isFirst = false;
            RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVision.Device, true, FocusType.None);
        }

        /// <summary>
        /// 返回尺寸切换页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            AxisXLoadMove();
            RouterHelper.Jump(RouterHelper.SizeSwitch);
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">路由事件</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            double focus = CameraVision.Device.AxisZ.GetPositionImmediate();

            //将当前监视相机的数据保存
            if (CameraVision.Device == _highAngleCCD)
            {
                _sdcManager.ParamterManager.Parameter.VisionSetting.HighItem.CameraFocus = focus;

                _sdcManager.ParamterManager.Parameter.VisionSetting.Write();

                LogService.LogShowString($"高倍相机工作台焦距成功设定为{focus:F4}");

                //设置完工作台焦距后复位标记
                _sdcManager.ParamterManager.Parameter.ProcessSettingParameter.Item.IsNeedStageFocus = false;
                _sdcManager.ParamterManager.Parameter.ProcessSettingParameter.Write();
                _sdcManager.ParamterManager.Parameter.UpdateParameter(_sdcManager.ParamterManager.Parameter.ProcessSettingParameter);
            }
            else if (CameraVision.Device == _lowAngleCCD)
            {
                _sdcManager.ParamterManager.Parameter.VisionSetting.LowItem.CameraFocus = focus;

                _sdcManager.ParamterManager.Parameter.VisionSetting.Write();

                LogService.LogShowString($"低倍相机工作台焦距成功设定为{focus:F4}");
            }
        }

        /// <summary>
        /// 切换相机
        /// </summary>
        public void ChangeCamera()
        {
            if (_isRunning)
            {
                return;
            }

            //相机切换线程
            TaskHelper.TaskRunWithoutToken("ChangeCamera", () =>
            {
                _isRunning = true;

                HardwareDevice sourceDevice = _lowAngleCCD;
                HardwareDevice targetDevice = _highAngleCCD;

                if (CameraVision.Device == _lowAngleCCD)
                {
                    sourceDevice = _lowAngleCCD;
                    targetDevice = _highAngleCCD;
                }
                else
                {
                    sourceDevice = _highAngleCCD;
                    targetDevice = _lowAngleCCD;
                }

                try
                {
                    CameraVision.Device = targetDevice;

                    SemiFrameManager.Instance.SafeMotorMotion.SyncSafeChangeCamera(sourceDevice.Camera.Id, targetDevice.Camera.Id, false, FocusType.None);

                    if (targetDevice == _lowAngleCCD)
                    {
                        CameraFocusItem = _sdcManager.ParamterManager.Parameter.VisionSetting.LowItem;
                    }
                    else if (targetDevice == _highAngleCCD)
                    {
                        CameraFocusItem = _sdcManager.ParamterManager.Parameter.VisionSetting.HighItem;
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);

                    CameraVision.Device = sourceDevice;
                }
                finally
                {
                    _isRunning = false;
                }
            });
        }
        #endregion


        /// <summary>
        /// 属性注入后触发的事件
        /// </summary>
        public void ParametersInjected()
        {
            if (CameraVision.Device is null)
            {
                //初始化操作低倍
                var hardwareDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);

                CameraVision.Device = hardwareDevice;

                CameraFocusItem = _sdcManager.ParamterManager.Parameter.VisionSetting.LowItem;
            }
        }
    }
}
