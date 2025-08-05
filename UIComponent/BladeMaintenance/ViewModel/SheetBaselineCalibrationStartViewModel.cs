using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Common;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.UIControl;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.Device.BBD;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using MXSDC2023.UIComponent.UIHelper;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 基准线切割开始VM
    /// </summary>
    public class SheetBaselineCalibrationStartViewModel : Screen, IPage, IInjectionAware
    {
        #region Fields
        private Action _baseLineCallBack = null;

        private SDCManager _sdcManager;
        private IProjectManager _projectManager;

        /// <summary>
        /// 累计补偿值
        /// </summary>
        private double _totalOffset = 0;

        /// <summary>
        /// 转低/高倍镜
        /// </summary>
        private bool _toLowCamera = false;

        /// <summary>
        /// 本次胶膜基准线的切割位置
        /// </summary>
        private Point _lastConpensatePont;

        private bool isModeChanging = false;
        #endregion

        #region Porpertys

        private bool _enablePage = true;

        /// <summary>
        /// 当前页面是否启用
        /// </summary>
        public bool EnablePage
        {
            get => _enablePage;
            set
            {
                _enablePage = value;
                NotifyOfPropertyChange(nameof(EnablePage));
            }
        }

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "SheetBaselineCalibrationStart";

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        /// <summary>
        /// 基准线辅助
        /// </summary>
        [Inject]
        public BaseLineUIHelper BaseLineHelper { get; set; }

        public Sodron_BBDDevice BBDDevice { get { return SDCManager.Instance.DeviceManager.BBDControler; } }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public SheetBaselineCalibrationStartViewModel()
        {
            _sdcManager = SDCManager.Instance;
            _projectManager = IoC.Get<IProjectManager>();
        }

        #endregion

        #region Public Function

        protected override void OnViewLoaded()
        {
            _toLowCamera = true;
            CameraVision.Device = DeviceManager.Instance.GetLowHighDeviceGroup(false);
            IoC.Get<IEventAggregator>().Publish(new CanSystemInitialEventArgs(false));

            BaseLineHelper.Initial(CameraVision);
            SwitchMode(WorkModel.Enable);

            RouterHelper.FootVM.NoShowToolBox();

            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面注销
        /// </summary>
        public void ViewUnload()
        {
            try
            {
                IoC.Get<IEventAggregator>().Publish(new CanSystemInitialEventArgs(true));

                BaseLineHelper.ReleaseMonitor();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        /// <summary>
        /// 调用方传入参数
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            if (args != null)
            {
                if (args.Length >= 1)
                {
                    if (args[0] is Point cutlineCameraPoint)
                    {
                        InitState();
                        _lastConpensatePont = cutlineCameraPoint;
                    }
                }

                if (args.Length >= 2)
                {
                    _baseLineCallBack = args[1] as Action;
                }
            }
            CameraVision.focusType = FocusType.SheetBaseLine;
            CameraVision.Device = DeviceManager.Instance.GetLowHighDeviceGroup(false);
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
                CameraVision.IsInRecipe = false;
            }
        }

        /// <summary>
        /// 返回
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            _baseLineCallBack = null;
            RouterHelper.Jump(RouterHelper.SheetBaselineCalib);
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

            RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVision.Device, false, FocusType.SheetBaseLine);
        }
        /// <summary>
        /// 执行胶膜校准并保存
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnSaveClick(object sender, RoutedEventArgs e)
        {
            try
            {
                /*当前相机对准的位置*/
                var currentPoint = GetCurrentPosition();
                var currentOffset = currentPoint.Y - _lastConpensatePont.Y;
                var baselineWarn = _sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustWarning;
                var baselineLimit = _sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustLimit;
                double totalOffsetTemp = _totalOffset + currentOffset;
                bool isY1 = _sdcManager.ParamterManager.Parameter.BaselineCalibrationParameter.SheetBaseLineItem.SelectAxis == Models.EnumType.MainAxis.Z1;
                var tips = isY1 ? "Y1" : "Y2";

                /*算上当前单次补偿的累计补偿值需要小于极限值*/
                if (Math.Abs(totalOffsetTemp) <= baselineLimit)
                {
                    /*小于警告值 直接补偿*/
                    UpdateBaseline(isY1, currentOffset);

                    /*更新累计补偿与上次补偿位置*/
                    _totalOffset = totalOffsetTemp;
                    _lastConpensatePont = currentPoint;

                    /*产品要求补偿后退出此界面，减少累计补偿的操作,减少逻辑,之前累计补偿逻辑暂不删除*/
                    _baseLineCallBack = null;
                    RouterHelper.Jump(RouterHelper.SheetBaselineCalib);
                }
                else
                {
                    CustomMessageBox.Show($"累计调整值{totalOffsetTemp:f5},大于等于调整极限{baselineLimit:f5},无法补偿!");
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 基准线缩小开始
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void ReduceBaseLineStart(object sender, MouseButtonEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.DecreaseBaseLine();
        }

        /// <summary>
        /// 基准线放大
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void IncreaseBaseLineStart(object sender, MouseButtonEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.IncreaseBaseLineWidth();
        }

        /// <summary>
        /// 基准线调整停止
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void StopAdBaseLineMouseUp(object sender, MouseButtonEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.TerminateChangeBaseLine();
        }

        /// <summary>
        /// 基准线调整停止
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void StopAdBaseLineMouseLeave(object sender, MouseEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.TerminateChangeBaseLine();
        }

        /// <summary>
        /// 光量
        /// </summary>
        public void LightAdjustmentCmd()
        {
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, FocusType.SheetBaseLine);
        }

        /// <summary>
        /// 倍率切换
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnCameraChangeClick(object sender, RoutedEventArgs e)
        {
            try
            {
                EnablePage = false;
                LogService.LogShowString("【胶膜基准线】倍率切换开始！");
                string sourceCameraId = string.Empty;
                string targetCameraId = string.Empty;
                if (_toLowCamera)
                {
                    CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
                    targetCameraId = _sdcManager.DeviceManager.Camera_Low.Id;
                    sourceCameraId = _sdcManager.DeviceManager.Camera_Hight.Id;
                }
                else
                {
                    CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
                    sourceCameraId = _sdcManager.DeviceManager.Camera_Low.Id;
                    targetCameraId = _sdcManager.DeviceManager.Camera_Hight.Id;
                }

                await TaskHelper.TaskRunWithoutToken("SafeChangeCamera",
                () =>
                {
                    try
                    {
                        SemiFrameManager.Instance.SafeMotorMotion.SyncSafeChangeCamera(sourceCameraId, targetCameraId, false, FocusType.SheetBaseLine);

                        _toLowCamera = !_toLowCamera;

                        LogService.LogShowString("【胶膜基准线】倍率切换结束！");
                    }
                    catch (Exception ex)
                    {
                        LogService.LogShowString(ex.Message);

                        CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(!_toLowCamera);
                    }
                });            
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                EnablePage = true;
            }
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 界面进入部分参数初始化状态
        /// </summary>
        private void InitState()
        {
            _totalOffset = 0;
        }

        /// <summary>
        /// 更新基准线值
        /// </summary>
        /// <param name="isZ1">Z1轴？</param>
        /// <param name="compensate">补偿值</param>
        private void UpdateBaseline(bool isZ1, double compensate)
        {
            //区分切割中与非切割中
            var processTempData = IoC.Get<ProcessTempData>();
            var cutHelper = IoC.Get<CutHelper>();

            if(processTempData.OnCutHandle.WaitOne(10))
            {
                if (isZ1)
                {
                    cutHelper.CutCmdData[cutHelper.CmdIndex].Z1Info.IsKerfManualAdjust = true;
                    cutHelper.CutCmdData[cutHelper.CmdIndex].Z1Info.KerfOffset = -compensate;
                    LogService.LogShowString($"Y1-本次补偿:{compensate:F5}");
                }
                else
                {
                    cutHelper.CutCmdData[cutHelper.CmdIndex].Z2Info.IsKerfManualAdjust = true;
                    cutHelper.CutCmdData[cutHelper.CmdIndex].Z2Info.KerfOffset = compensate;
                    LogService.LogShowString($"Y2-本次补偿:{compensate:F5}");
                }

                var ch = processTempData.CurrentChannel;
                var _cutlines = cutHelper.CutPosData.GetCHCutlineData(ch).Cutlines;
                cutHelper.UpdateCutCmdPos(cutHelper.CmdIndex + 1, cutHelper.CutCmdData, _cutlines, processTempData.CutMethod);

                //进行基准线校准后需重新下发下一道切割指令数据，将当前道切割指令标记标记为需清空数据
                _sdcManager.ProcessEnter.SetClearCutDataSignal();
            }
            else
            {
                var oldvalue = isZ1 ? _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY1 : _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY2;
                if (isZ1)
                {
                    _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY1 -= compensate;
                    LogService.LogShowString($"Y1-本次补偿:{compensate:F5}");
                    LogService.LogInfoProcess($"HA1,{_sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY1:f5},{oldvalue:f5}");
                    _sdcManager.ParamterManager.Parameter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedBaseLine = false;
                    // _sdcManager.ParamterManager.Parameter.BladeInfoParameter.Item.Z1BladeInfoItem.IsChanged = _sdcManager.ParamterManager.Parameter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedNCS;
                }
                else
                {
                    _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY2 += compensate;
                    LogService.LogShowString($"Y2-本次补偿:{compensate:F5}");
                    LogService.LogInfoProcess($"HA2,{_sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY2:f5},{oldvalue:f5}");
                    _sdcManager.ParamterManager.Parameter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedBaseLine = false;
                    // _sdcManager.ParamterManager.Parameter.BladeInfoParameter.Item.Z2BladeInfoItem.IsChanged = _sdcManager.ParamterManager.Parameter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedNCS;
                }

                var rotateCenter = Algorithm.Instance.GetPlateRotateCenterRealPos();

                //根据旋转中心和系统参数更新刀和相机偏移X
                _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1 = _sdcManager.ParamterManager.Parameter.EquipmentParameter.EquipmentInfoItem.BladeToBaseTableCenterX - rotateCenter.X;
                _sdcManager.ParamterManager.Parameter.OffsetParameter.Write();
                _sdcManager.ParamterManager.Parameter.BladeInfoParameter.Write();
                _baseLineCallBack?.Invoke();
            }
        }

        /// <summary>
        /// 获取当前位置
        /// </summary>
        /// <returns>当前切割位置</returns>
        private Point GetCurrentPosition()
        {
            double x = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X));
            double y = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1));
            return new Point(x, y);
        }

        /// <summary>
        /// 切换模式
        /// </summary>
        /// <param name="modelIndex">模式</param>
        private async void SwitchMode(WorkModel modelIndex)
        {
            if (this.isModeChanging)
            {
                return;
            }

            try
            {
                await TaskHelper.TaskRunWithoutToken("SwitchMode", () =>
                {
                    EnablePage = false;
                    this.isModeChanging = true;
                    this.BBDDevice.SwitchModel(modelIndex, 10);
                },
                () =>
                {
                    this.isModeChanging = false;
                    EnablePage = true;
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
