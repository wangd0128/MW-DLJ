using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Models.CommonAction;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.PatternTemplate.View;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.TargetKerf;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.ProcessData;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ProcessOperation.Pause.ViewModel
{
    /// <summary>
    /// 切割暂停页面2
    /// </summary>
    public class CutPause2ViewModel : PauseModifyViewModelBase, IPage, IInjectionAware
    {

        #region Fields

        /// <summary>
        /// 首次基准线调整
        /// </summary>
        private bool _firstBaseLineAdjust = true;

        /// <summary>
        /// 运行中标识
        /// </summary>
        private bool _isRunning;

        /// <summary>
        /// 移动到目标位置
        /// </summary>
        private MoveToTargetPointAction _moveToTarget = new MoveToTargetPointAction();

        private HardwareDevice _lowCCD;
        private HardwareDevice _highCCD;

        /// <summary>
        /// 清零记录位置X
        /// </summary>
        private double _resetPosX = 0d;

        /// <summary>
        /// 清零记录位置Y1
        /// </summary>
        private double _resetPosY1 = 0d;

        /// <summary>
        /// 清零记录位置Y2
        /// </summary>
        private double _resetPosY2 = 0d;

        /// <summary>
        /// X轴
        /// </summary>
        private IAxis _axisX;

        /// <summary>
        /// Y1轴
        /// </summary>
        private IAxis _axisY1;

        /// <summary>
        /// Y2轴
        /// </summary>
        private IAxis _axisY2;

        /// <summary>
        /// 轴切换点击次数，在不可以切换时计数
        /// </summary>
        private int _clicknum = 0;

        /// <summary>
        /// X轴进界面时位置
        /// </summary>
        private double _axisXpos = 0;

        /// <summary>
        /// Y1轴进界面时位置
        /// </summary>
        private double _axisY1pos = 0;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "CutPause2View";

        /// <summary>
        /// 相机界面
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVisionViewModel { get; set; }

        private double _refPosX = 0;

        /// <summary>
        /// 轴当前位置X
        /// </summary>
        public double RefPosX
        {
            get => _refPosX;
            set
            {
                if (_refPosX != value)
                {
                    _refPosX = value;
                    NotifyOfPropertyChange(nameof(RefPosX));
                }
            }
        }

        private double _refPosY1;

        /// <summary>
        /// 轴当前位置Y1
        /// </summary>
        public double RefPosY1
        {
            get => _refPosY1;
            set
            {
                if (_refPosY1 != value)
                {
                    _refPosY1 = value;
                    NotifyOfPropertyChange(nameof(RefPosY1));
                }
            }
        }

        private double _refPosY2;

        /// <summary>
        /// 轴当前位置Y2
        /// </summary>
        public double RefPosY2
        {
            get => _refPosY2;
            set
            {
                if (_refPosY2 != value)
                {
                    _refPosY2 = value;
                    NotifyOfPropertyChange(nameof(RefPosY2));
                }
            }
        }

        /// <summary>
        /// 流程状态
        /// </summary>
        public ProcessTempData ProcessData { get => _sdcManager.ProcessData; }

        #endregion

        #region Initialize Function

        /// <summary>
        /// initialize function
        /// </summary>
        public CutPause2ViewModel()
        {
            _sdcManager = SDCManager.Instance;
            _axisX = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
            _axisY1 = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);
            _axisY2 = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_2);
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 界面加载事件
        /// </summary>
        protected override void OnViewLoaded()
        {
            CameraVisionViewModel.focusType = FocusType.Normal;
            _resetPosX = _axisX.State.ActualPos;
            _resetPosY1 = _axisY1.State.ActualPos;
            _resetPosY2 = _axisY2.State.ActualPos;

            _refPosX = 0;
            _refPosY1 = 0;
            _refPosY2 = 0;

            _axisX.StateChanged -= AxisX_StateChanged;
            _axisX.StateChanged += AxisX_StateChanged;

            _axisY1.StateChanged -= AxisY1_StateChanged;
            _axisY1.StateChanged += AxisY1_StateChanged;

            _axisY2.StateChanged -= AxisY2_StateChanged;
            _axisY2.StateChanged += AxisY2_StateChanged;

            RouterHelper.FootVM.NoShowToolBox();

            _clicknum = 0;
            _axisXpos = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X).State.ActualPos;
            _axisY1pos = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1).State.ActualPos;

            try
            {
                if (PageEnable)
                {
                    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(GetCurrentCamId(), FocusType.Normal, false, false);
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            //string currentCamId = GetCurrentCamId();
            //SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(currentCamId, FocusType.Normal, false, false);
            base.OnViewLoaded();
        }

        /// <summary>
        /// Unloaded事件
        /// </summary>
        public void CutPause2ViewUnloaded()
        {
            _axisX.StateChanged -= AxisX_StateChanged;
            _axisY1.StateChanged -= AxisY1_StateChanged;
            _axisY2.StateChanged -= AxisY2_StateChanged;

            UnloadView();
        }

        /// <summary>
        /// 终止全自动
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnAbortOPClick(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.AbortFullAuto, "CutPause2View");
        }

        /// <summary>
        /// 切换至暂停界面1
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnShowPause1Click(object sender, RoutedEventArgs e)
        {
            string cameraName = CameraVisionViewModel.Device.Camera.Name;
            bool isLowCamera = cameraName == _sdcManager.DeviceManager.GetLowHighDeviceGroup(true).Camera.Name;
            RouterHelper.Jump(RouterHelper.CutPause, _alarmVMContent, _mainAxisType, false, _currentCutLine, RouterHelper.CutPause2, isLowCamera);
        }

        /// <summary>
        /// 显示胶片基准线校准界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnShowBaselineAdjustClick(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.SheetBaselineCalib, RouterHelper.CutPause2, new Action(() => { BaseLineAdjustCallBack(); }));
        }

        /// <summary>
        /// 显示刀片更换界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnShowBladeChangeClick(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.BladeReplace, RouterHelper.CutPause2, true);
        }

        /// <summary>
        /// 显示光量界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnShowVisionConfigClick(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVisionViewModel.Device, FocusType.Normal);
        }

        /// <summary>
        /// 显示对焦界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnAutoFocusClick(object sender, RoutedEventArgs e)
        {
            if (CameraVisionViewModel.Device == _sdcManager.DeviceManager.GetLowHighDeviceGroup(true))
            {
                LogService.LogShowString("当前观测相机为粗定位相机，无法进行对焦动作");
                return;
            }

            RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVisionViewModel.Device, false, FocusType.Normal);
        }

        /// <summary>
        /// 清零
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnResetZeroClick(object sender, RoutedEventArgs e)
        {
            _resetPosX = _axisX.State.ActualPos;
            _resetPosY1 = _axisY1.State.ActualPos;
            _resetPosY2 = _axisY2.State.ActualPos;

            RefPosX = 0;
            RefPosY1 = 0;
            RefPosY2 = 0;
        }

        /// <summary>
        /// 切换相机
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnChangeCameraClick(object sender, RoutedEventArgs e)
        {
            //相机切换线程
            TaskHelper.TaskRunWithoutToken("ChangeCamera",() =>
            {
                _isRunning = true;

                HardwareDevice sourceDevice = _lowCCD;
                HardwareDevice targetDevice = _highCCD;

                if (CameraVisionViewModel.Device == _lowCCD)
                {
                    sourceDevice = _lowCCD;
                    targetDevice = _highCCD;
                }
                else
                {
                    sourceDevice = _highCCD;
                    targetDevice = _lowCCD;
                }

                try
                {
                    CameraVisionViewModel.Device = targetDevice;

                    SemiFrameManager.Instance.SafeMotorMotion.SyncSafeChangeCamera(sourceDevice.Camera.Id, targetDevice.Camera.Id);
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);

                    CameraVisionViewModel.Device = sourceDevice;
                }
                finally
                {
                    _isRunning = false;
                }
            });
        }

        /// <summary>
        /// 切换轴
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnExchangeAxisClick(object sender, RoutedEventArgs e)
        {
            try
            {
                //TwiceOnce模式下 检测Z2全切道时禁用切换轴移动功能
                if (_sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2 == KerfCheckMethodZ2.TwiceOnce
                    && ProcessData.CutMethod == CutMethod.Step)
                {
                    if (_processTempData.OnKerfCheckStepEvent.WaitOne(10, out EKerfCheckType kerfCheckType))
                    {
                        if (kerfCheckType == EKerfCheckType.Z2)
                        {
                            LogService.LogShowString("当前检测道为Z2全切道，无法进行切换轴操作");
                            return;
                        }
                    }
                }

                if (_mainAxisType == MainAxis.Z1)
                {
                    if (!CheckNeedMoveBack(MainAxis.Z2))
                        return;
                    MoveCurrentCutLinePos(MainAxis.Z2, true);
                }
                else
                {
                    if (!CheckNeedMoveBack(MainAxis.Z1))
                        return;
                    MoveCurrentCutLinePos(MainAxis.Z1, true);
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 该类中所有Inject注入对象注入完成后触发
        /// </summary>
        public void ParametersInjected()
        {
            _lowCCD = IoC.Get<IDeviceConfig>().GetLowAngleCCD();
            _highCCD = IoC.Get<IDeviceConfig>().GetHighAngleCCD();

            CameraVisionViewModel.Device = _highCCD;
        }
        #endregion

        #region Private Function
        /// <summary>
        /// 检测是否需要第二次点击移回原来位置
        /// </summary>
        /// <param name="mainAxis">主轴类型</param>
        private bool CheckNeedMoveBack(MainAxis mainAxis)
        {
            if (_sdcManager.CutHelper.CutCmdData.Count <= _sdcManager.CutHelper.CmdIndex || _sdcManager.CutHelper.CmdIndex < 0)
            {
                LogService.LogShowString($"【切割暂停】当前CmdIndex={_sdcManager.CutHelper.CmdIndex}。在是有效范围0~{_sdcManager.CutHelper.CutCmdData.Count}");
                return false;
            }
            var cutCmd = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];

            if (mainAxis == MainAxis.Z1)
            {
                if (!cutCmd.Z1Info.Enable)
                {
                    _clicknum++;
                    if (_clicknum >= 2)
                    {
                        _clicknum = 0;
                        MoveCurrentCutLinePos(_mainAxisType, true);
                        return false;
                    }
                    LogService.LogShowString("【切割暂停】当前切割道Z1不进行实切，不进行位置移动！再次点击返回原位置");
                    return false;
                }
            }
            else
            {
                if (_processTempData.CutMethod != CutMethod.Step)
                {
                    if (!cutCmd.Z2Info.Enable)
                    {
                        _clicknum++;
                        if (_clicknum >= 2)
                        {
                            _clicknum = 0;
                            MoveCurrentCutLinePos(_mainAxisType, true);
                            return false;
                        }
                        LogService.LogShowString("【切割暂停】当前切割道Z2不进行实切，不进行位置移动！再次点击返回原位置");
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 基准线调整后处理
        /// 使用时需要注意
        /// </summary>
        private void BaseLineAdjustCallBack(bool reset = false)
        {
            if (reset)
            {
                _firstBaseLineAdjust = true;
            }

            if (!_firstBaseLineAdjust)
            {
                return;
            }

            _sdcManager.ProcessEnter.SetClearCutDataSignal();

            if (_sdcManager.ParamterManager.Parameter.UserDefine.Item.AdjustAfterKerf)
            {
                _sdcManager.CutHelper.SetLastKerfEnable(_sdcManager.ProcessData.CurrentChannel, _mainAxisType == MainAxis.Z1);
            }

            _firstBaseLineAdjust = false;
        }

        /// <summary>
        /// Y1轴状态变化事件
        /// </summary>
        /// <param name="obj">属性名</param>
        private void AxisY1_StateChanged(string obj)
        {
            RefPosY1 = _axisY1.State.ActualPos - _resetPosY1;
        }

        /// <summary>
        /// X轴状态变化事件
        /// </summary>
        /// <param name="obj">属性名</param>
        private void AxisX_StateChanged(string obj)
        {
            RefPosX = _axisX.State.ActualPos - _resetPosX;
        }

        /// <summary>
        /// Y2轴状态变化事件
        /// </summary>
        /// <param name="obj">属性名</param>
        private void AxisY2_StateChanged(string obj)
        {
            RefPosY2 = _axisY2.State.ActualPos - _resetPosY2;
        }

        protected override string GetCurrentCamId()
        {
            return this.CameraVisionViewModel.Device.Camera.Id;
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
