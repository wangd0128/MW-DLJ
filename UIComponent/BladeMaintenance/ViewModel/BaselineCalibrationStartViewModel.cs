using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.PatternTemplate.View;
using MwFramework.Device;
using MXSDC2023.BLL;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Maxwell.SemiFramework.Models.CommonAction;
using MXSDC2023.Models.ProcessData;
using System.Windows;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using Maxwell.SemiFramework.Models.Helper;
using MXSDC2023.Models.Alarm;
using MXSDC2023.UIComponent.UIHelper;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using MXSDC2023.BLL.Process.Cutting;
using System.Reflection;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using Maxwell.SemiFramework.Data.Interfaces;
using MXSDC2023.Device.BBD;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 基准线校准Start VM
    /// </summary>
    public class BaselineCalibrationStartViewModel : Screen, IPage, IInjectionAware
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "BaselineCalibrationStart";

        /// <summary>
        /// 构造器
        /// </summary>
        public BaselineCalibrationStartViewModel()
        {
            _sdcManager = SDCManager.Instance;
            _deviceManager = DeviceManager.Instance;
            _projectManager = IoC.Get<IProjectManager>();

            _axisY1 = _deviceManager.GetAxisByName(AxisName.Axis_Y_1);
        }

        #region Private Fields

        /// <summary>
        /// 指示是否在相机切换移动中
        /// </summary>
        private bool isMoving;

        /// <summary>
        /// 设备管理
        /// </summary>
        private DeviceManager _deviceManager;

        private IProjectManager _projectManager;

        /// <summary>
        /// 累计补偿值
        /// </summary>
        private double cumulativeCompensation;

        /// <summary>
        /// 上次点击基准线补偿的位置
        /// </summary>
        private Point _lastConpensatePont;

        /// <summary>
        /// 切割相机位置
        /// </summary>
        private Point _cutlineCameraPoint;

        /// <summary>
        /// 业务对象
        /// </summary>
        private SDCManager _sdcManager;

        /// <summary>
        /// 转低/高倍镜
        /// </summary>
        private bool _toLowCamera = false;

        private string _sourcePageName = string.Empty;
        private object _jumpContext = null;

        private double _offset = 0;

        /// <summary>
        /// 实时Y轴坐标
        /// </summary>
        private double _yPos = double.NaN;

        /// <summary>
        /// Y1轴
        /// </summary>
        private IAxis _axisY1;
        #endregion

        #region Public Properties

        /// <summary>
        /// 当前Y1轴到切痕相机位置的距离
        /// </summary>
        public double Offset
        {
            get => _offset;
            set
            {
                _offset = value;
                NotifyOfPropertyChange(nameof(Offset));
            }
        }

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

        private bool isModeChanging = false;
        private bool _pageEnable = true;

        /// <summary>
        /// 页面使能
        /// </summary>
        public bool PageEnable
        {
            get => _pageEnable;
            set
            {
                _pageEnable = value;
                NotifyOfPropertyChange(nameof(PageEnable));
            }
        }

        public Sodron_BBDDevice BBDDevice { get { return SDCManager.Instance.DeviceManager.BBDControler; } }

        #endregion

        #region Public Bind Methods

        /// <summary>
        /// 界面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                IoC.Get<IEventAggregator>().Publish(new CanSystemInitialEventArgs(false));

                CameraVision.focusType = FocusType.BaseLine;

                BaseLineHelper.Initial(CameraVision);

                Register();
                _deviceManager.PLCControler.CameraBlow(true);

                SwitchMode(WorkModel.Enable);

                RouterHelper.FootVM.NoShowToolBox();

                _toLowCamera = true;
                CameraVision.Device = _deviceManager.GetLowHighDeviceGroup(false);
                SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(_deviceManager.Camera_Hight.Id, FocusType.BaseLine, false, false);
                base.OnViewLoaded();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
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

                Disregister();
                _deviceManager.PLCControler.CameraBlow(false);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        /// <summary>
        /// 界面返回
        /// </summary>
        public void GoBack()
        {
            if (!string.IsNullOrEmpty(_sourcePageName) && _sourcePageName.Equals("BladeBreakageHandle"))
            {
                RouterHelper.Push(RouterHelper.BladeBreakHandle, _jumpContext);
            }
            else
            {
                RouterHelper.Jump(RouterHelper.BaselineCalib);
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
        /// 倍率切换
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnCameraChangeClick(object sender, RoutedEventArgs e)
        {
            if (isMoving)
            {
                LogService.LogShowString("轴移动中，请稍后。");
                return;
            }

            isMoving = true;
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

            TaskHelper.TaskRunWithoutToken("SafeChangeCamera",
                () =>
                {
                    try
                    {
                        SemiFrameManager.Instance.SafeMotorMotion.SyncSafeChangeCamera(sourceCameraId, targetCameraId, false, FocusType.BaseLine);

                        _toLowCamera = !_toLowCamera;

                        LogService.LogShowString("相机切换完成");
                    }
                    catch (Exception ex)
                    {
                        LogService.LogShowString(ex.Message);

                        CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(!_toLowCamera);
                    }
                    finally
                    {
                        isMoving = false;
                    }
                });
        }

        /// <summary>
        /// 光量
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void LightAdjustmentCmd(object sender, RoutedEventArgs e)
        {
            if (isMoving)
            {
                LogService.LogShowString("轴移动中，请稍后。");
                return;
            }
            
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, FocusType.BaseLine);

        }


        /// <summary>
        /// 对焦
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void FocusAdjustmentCmd(object sender, RoutedEventArgs e)
        {
            if (isMoving)
            {
                LogService.LogShowString("轴移动中，请稍后。");
                return;
            }

            if (CameraVision.Device == _sdcManager.DeviceManager.GetLowHighDeviceGroup(true))
            {
                LogService.LogShowString("当前观测相机为粗定位相机，无法进行对焦动作");
                return;
            }

            CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
            RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVision.Device, false, FocusType.BaseLine);
        }


        /// <summary>
        /// 调用方传入参数
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            if (args != null && args.Length >= 1)
            {
                if (args[0] is Point cutlineCameraPoint)
                {
                    /*目前仅从基准线切割界面进入才刷新累计补偿值*/
                    Init();
                    _lastConpensatePont = cutlineCameraPoint;
                    _cutlineCameraPoint = cutlineCameraPoint;
                }

                if (args.Length > 1)
                {
                    _sourcePageName = args[1].ToString();
                }

                if (args.Length > 2)
                {
                    _jumpContext = args[2];
                }
            }
           
           // SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(_deviceManager.Camera_Hight.Id, FocusType.BaseLine, false, false);

        }

        /// <summary>
        /// 基准线补偿保存
        /// </summary>
        public void BtnSave()
        {
            try
            {
                if (!DeviceManager.Instance.PLCControler.IsPlcConnected)
                {
                    throw new Exception("PLC断开连接，无法保存！");
                }
                /*当前相机对准的位置*/
                var currentPoint = GetCurrentPosition();
                var singleCompensate = currentPoint.Y - _lastConpensatePont.Y;
                var baselineWarn = _sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustWarning;
                var baselineLimit = _sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustLimit;
                var sumCompensate = cumulativeCompensation + singleCompensate;
                bool isY1 = _sdcManager.ParamterManager.Parameter.BaselineCalibrationParameter.BaseLineItem.SelectAxis == Models.EnumType.MainAxis.Z1;
                var tips = isY1 ? "Y1" : "Y2";

                /*算上当前单次补偿的累计补偿值需要小于极限值*/
                if (Math.Abs(sumCompensate) <= baselineLimit)
                {
                    /*大于等于警告值 需要密码验证 -产品要求目前小于极限值直接补偿,等密码框和disco一致后再判断警告值*/
                    if (/*Math.Abs(singleCompensate) >= baselineWarn*/false)
                    {
#pragma warning disable CS0162 // 检测到无法访问的代码
                        var res = _projectManager.CheckSecurityPassword($"{tips}本次补偿:{singleCompensate:F5}", true);
                        if (res.HasValue)
                        {
                            if (res == true)
                            {
                                UpdateBaseline(isY1, singleCompensate);

                                /*更新累计补偿与上次补偿位置*/
                                cumulativeCompensation = sumCompensate;
                                _lastConpensatePont = currentPoint;
                            }
                        }
#pragma warning restore CS0162 // 检测到无法访问的代码
                    }
                    else
                    {
                        /*小于警告值 直接补偿*/
                        UpdateBaseline(isY1, singleCompensate);

                        /*更新累计补偿与上次补偿位置*/
                        cumulativeCompensation = sumCompensate;
                        _lastConpensatePont = currentPoint;

                        /*产品要求只补偿一次，之前累积补偿的逻辑暂时不删除*/
                        GoBack();
                    }
                }
                else
                {
                    CustomMessageBox.Show($"累计调整值{sumCompensate:f5},大于等于调整极限{baselineLimit:f5},无法补偿!");
                }
            }
            catch(Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        /// <summary>
        /// 更新基准线值
        /// </summary>
        /// <param name="isZ1">Z1轴？</param>
        /// <param name="compensate">补偿值</param>
        private void UpdateBaseline(bool isZ1, double compensate)
        {
            var _processTempData = IoC.Get<ProcessTempData>();
            var _cutHelper = IoC.Get<CutHelper>();

            //切割中
            if (_processTempData.OnCutHandle.WaitOne(10))
            {
                if (isZ1)
                {
                    _cutHelper.CutCmdData[_cutHelper.CmdIndex].Z1Info.IsKerfManualAdjust = true;
                    _cutHelper.CutCmdData[_cutHelper.CmdIndex].Z1Info.KerfOffset = -compensate;
                    LogService.LogShowString($"Y1-本次补偿:{compensate:F5}");
                }
                else
                {
                    _cutHelper.CutCmdData[_cutHelper.CmdIndex].Z2Info.IsKerfManualAdjust = true;
                    _cutHelper.CutCmdData[_cutHelper.CmdIndex].Z2Info.KerfOffset = compensate;
                    LogService.LogShowString($"Y2-本次补偿:{compensate:F5}");
                }
                var ch = _processTempData.CurrentChannel;
                var _cutlines = _cutHelper.CutPosData.GetCHCutlineData(ch).Cutlines;
                _cutHelper.UpdateCutCmdPos(_cutHelper.CmdIndex + 1, _cutHelper.CutCmdData, _cutlines, _processTempData.CutMethod);
            }
            //非切割中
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
            }

            if (isZ1)
            {
                _sdcManager.ParamterManager.Parameter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedBaseLine = false;
            }
            else
            {
                _sdcManager.ParamterManager.Parameter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedBaseLine = false;
            }
        }

        #endregion

        #region Private Mthods

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            _yPos = _axisY1.State.ActualPos;
            Offset = _yPos - _cutlineCameraPoint.Y;

            _axisY1.StateChanged -= AxisY1_StateChanged;
            _axisY1.StateChanged += AxisY1_StateChanged;
        }

        /// <summary>
        /// Y1轴状态变化事件
        /// </summary>
        /// <param name="obj">轴状态变化变量</param>
        private void AxisY1_StateChanged(string obj)
        {
            _yPos = _axisY1.State.ActualPos;

            Offset = _yPos - _cutlineCameraPoint.Y;
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            _axisY1.StateChanged -= AxisY1_StateChanged;
        }

        /// <summary>
        /// 界面进入部分参数初始化状态
        /// </summary>
        private void Init()
        {
            cumulativeCompensation = 0;
            Offset = 0;
        }

        /// <summary>
        /// 获取当前位置
        /// </summary>
        /// <returns>当前切割位置</returns>
        private Point GetCurrentPosition()
        {
            double x = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_X));
            double y = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_Y_1));
            return new Point(x, y);
        }

        /// <summary>
        /// 图像控件加载触发
        /// </summary>
        public void ParametersInjected()
        {
            if (CameraVision.Device is null)
            {
                //初始化操作低倍
                var hardwareDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
                CameraVision.Device = hardwareDevice;
                CameraVision.IsInRecipe = false;
                _toLowCamera = true;
            }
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
                    PageEnable = false;
                    this.isModeChanging = true;
                    this._deviceManager.BBDControler.SwitchModel(modelIndex, 10);
                },
                () =>
                {
                    this.isModeChanging = false;
                    PageEnable = true;
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        #endregion
    }
}
