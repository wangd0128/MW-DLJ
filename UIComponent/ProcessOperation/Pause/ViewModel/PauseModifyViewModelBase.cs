using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.Device.Communications;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Align;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.BLL.Process.TargetKerf;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using MXSDC2023.UIComponent.UIHelper;
using Stylet;
using StyletIoC;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MXSDC2023.UIComponent.ProcessOperation.Pause.ViewModel
{
    /// <summary>
    /// 暂停界面基类
    /// </summary>
    public abstract class PauseModifyViewModelBase : Screen
    {
        #region Properties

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

        /// <summary>
        /// 主轴类型
        /// </summary>
        public MainAxis MainAxisType
        {
            get => _mainAxisType;
            set
            {
                _mainAxisType = value;
                NotifyOfPropertyChange(nameof(MainAxisType));
            }
        }

        #endregion

        #region Fields

        /// <summary>
        /// 界面传入报警数据
        /// </summary>
        protected AlarmVMContent _alarmVMContent;

        /// <summary>
        /// 业务逻辑集合
        /// </summary>
        protected SDCManager _sdcManager;

        /// <summary>
        /// 临时加工数据
        /// </summary>
        protected ProcessTempData _processTempData;

        /// <summary>
        /// 当前观测切割道
        /// </summary>
        protected CutLineItem _currentCutLine = null;

        /// <summary>
        /// 当前主轴
        /// </summary>
        protected MainAxis _mainAxisType;
        
        /// <summary>
        /// 是否需要移动至指定切割位置（暂停界面间跳转时无需移动）
        /// </summary>
        protected bool _isNeedMoveToCutlinePos = true;

        #endregion

        #region initialize function

        /// <summary>
        /// initialize function
        /// </summary>
        public PauseModifyViewModelBase()
        {
            _sdcManager = SDCManager.Instance;
            _processTempData = _sdcManager.ProcessData;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 继续切割
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnContinueCutClick(object sender, RoutedEventArgs e)
        {
            Task.Run(() =>
            {
                Continue();
            });
        }

        public bool Continue()
        {

            try
            {
                PageEnable = false;

                if (!IsIndexCheckFinish())
                {
                    return false;
                }

                //对位过程中恢复时
                if (_processTempData.OnAlignStepEvent.WaitOne(10, out string cameraId))
                {
                    IoC.Get<IEventAggregator>()?.Publish(new RefreshContinousImageEventArgs(cameraId));
                }

                //切割流程恢复时需要旋转至指定角度
                if (_processTempData.OnCutHandle.WaitOne(10))
                {
                    var chParameter = _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(r => r.WaferChannel == _processTempData.CurrentChannel);
                    double angle = chParameter.Angle + chParameter.AngleOffset;

                    if (!TurnToChAngle(_processTempData.CurrentChannel, angle))
                    {
                        //流程动作中已包含提示信息,此处无需再额外显示信息
                        return false;
                    }
                }

                if (!_sdcManager.ProcessEnter.Continue(_alarmVMContent))
                {
                    return false;
                }

                //重置基准线补偿数据
                _processTempData.ResetKerfOffset();

                if (_processTempData.OperationType == ProcessOpType.SingleCut)
                {
                    RouterHelper.Jump(RouterHelper.CutStatus);
                }
                else if (_processTempData.OperationType == ProcessOpType.ManualCut)
                {
                    RouterHelper.Jump(RouterHelper.CutStatus);
                }
                else if (_processTempData.OperationType == ProcessOpType.Sharpen)
                {
                    RouterHelper.Jump(RouterHelper.CutStatus);
                }
                else
                {
                    //跳转至全自动运行界面
                    RouterHelper.Jump(RouterHelper.AutoCutStart);
                }

                SDCManager.Instance.ProcessData.LogPauseTime(false);
                return true;
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                PageEnable = true;
            }
            return false;

        }

        /// <summary>
        /// 界面切入时触发事件
        /// </summary>
        /// <param name="args">传入参数</param>
        public void BeforePush(params object[] args)
        {
            //默认传递的第二个参数为报警信息
            if (args.Length > 0)
            {
                _alarmVMContent = args[0] as AlarmVMContent;
            }

            if (args.Length > 1)
            {
                MainAxisType = (MainAxis)args[1];
            }
            else
            {
                MainAxisType = MainAxis.Z1;
                if (_processTempData.CutMethod == CutMethod.Z2)
                {
                    MainAxisType = MainAxis.Z2;
                }
                else if (_processTempData.CutMethod == CutMethod.Step)
                {
                    if (_sdcManager.CutHelper.CutCmdData.Count <= _sdcManager.CutHelper.CmdIndex || _sdcManager.CutHelper.CmdIndex < 0)
                    {
                        LogService.LogShowString($"【切割暂停】当前CmdIndex={_sdcManager.CutHelper.CmdIndex}。在是有效范围0~{_sdcManager.CutHelper.CutCmdData.Count}");
                    }
                    else
                    {
                        var cutCmd = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];
                        if (!cutCmd.Z1Info.Enable) MainAxisType = MainAxis.Z2;
                    }
                }
                else if (_processTempData.CutMethod == CutMethod.Dual)
                {
                    if (_sdcManager.CutHelper.CutCmdData.Count <= _sdcManager.CutHelper.CmdIndex || _sdcManager.CutHelper.CmdIndex < 0)
                    {
                        LogService.LogShowString($"【切割暂停】当前CmdIndex={_sdcManager.CutHelper.CmdIndex}。在是有效范围0~{_sdcManager.CutHelper.CutCmdData.Count}");
                    }
                    else
                    {
                        var cutCmd = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];
                        if (!cutCmd.Z1Info.Enable) MainAxisType = MainAxis.Z2;
                    }
                }

                //判定当前是否处于切痕检测流程中且当前检测模式为Operator
                if (_processTempData.OnKerfCheckStepEvent.WaitOne(10, out EKerfCheckType kerfCheckType) && _sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMode == KerfCheckMode.Operator)
                {
                    if (kerfCheckType == EKerfCheckType.Z1)
                    {
                        MainAxisType = MainAxis.Z1;
                    }
                    else
                    {
                        MainAxisType = MainAxis.Z2;
                    }
                }
            }

            //暂停界面内互相跳转时无需切割道移动动作 需传递切割道赋值
            if (args.Length > 2)
            {
                bool isNeedMoveToCutlinePos = (bool)args[2];

                _isNeedMoveToCutlinePos = isNeedMoveToCutlinePos;
            }
            else
            {
                _isNeedMoveToCutlinePos = true;
            }

            if (!_isNeedMoveToCutlinePos)
            {
                if (args.Length > 3)
                {
                    _currentCutLine = args[3] as CutLineItem;
                }
            }
           
            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.None));
            
        }

        public async Task SetVisionAsync(MainAxis mainAxis, bool isZ2Step)
        {
            await TaskHelper.TaskRunWithoutToken("SetVision", () =>
            {
                try
                {
                    var _visionSetAction = new VisionSetAction(false);
                    if (isZ2Step)
                    {

                        _visionSetAction.SetInput(new VisionSetActionInput()
                        {
                            LowOrHighCam = false,
                            Exposure = _sdcManager.ParamterManager.Parameter.KerfCheckItem.Exposure_Z2
                             == 0 ? _sdcManager.ParamterManager.Parameter.KerfCheckItem.Exposure:
                             _sdcManager.ParamterManager.Parameter.KerfCheckItem.Exposure_Z2,
                            Gain = _sdcManager.ParamterManager.Parameter.KerfCheckItem.Gain_Z2
                             == 0 ? _sdcManager.ParamterManager.Parameter.KerfCheckItem.Gain :
                             _sdcManager.ParamterManager.Parameter.KerfCheckItem.Gain_Z2,
                            DirLight = _sdcManager.ParamterManager.Parameter.KerfCheckItem.DirLight_Z2,
                            OblLightX = _sdcManager.ParamterManager.Parameter.KerfCheckItem.OblLight_Z2,
                            OblLightY = _sdcManager.ParamterManager.Parameter.KerfCheckItem.OblLightY_Z2,
                        });
                    }
                    else
                    {
                        _visionSetAction.SetInput(new VisionSetActionInput()
                        {
                            LowOrHighCam = false,
                            Exposure = _sdcManager.ParamterManager.Parameter.KerfCheckItem.Exposure,
                            Gain = _sdcManager.ParamterManager.Parameter.KerfCheckItem.Gain,
                            DirLight = _sdcManager.ParamterManager.Parameter.KerfCheckItem.DirLight,
                            OblLightX = _sdcManager.ParamterManager.Parameter.KerfCheckItem.OblLight,
                            OblLightY = _sdcManager.ParamterManager.Parameter.KerfCheckItem.OblLightY,
                        });

                    }
                    _visionSetAction.Do();
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
            });
        }

        /// <summary>
        /// 界面Unload方法
        /// </summary>
        public void UnloadView()
        {
           // SDCManager.Instance.ProcessEnter.FullProcessStateChanged -= ProcessEnter_FullProcessStateChanged;
        }

        /// <summary>
        /// 移动至切割起始位置
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件对象</param>
        public void MoveToStartPosClick(object sender, RoutedEventArgs e)
        {
            TaskHelper.TaskRunWithoutToken("MoveToStartPos", () =>
            {
                try
                {
                    PageEnable = false;

                    var cutLine = GetCurrentCutLine(_mainAxisType);

                    if (cutLine is null)
                    {
                        LogService.LogShowString($"【切割暂停】获取切割位置异常！");
                        return;
                    }

                    if (!SDCManager.Instance.ProcessEnter.TurnToCHAngle(true))
                    {
                        return;
                    }

                    IAxis axisX = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_X);
                    IAxis axisY = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

                    double cutLineStartX = cutLine.CutStartX - SDCManager.Instance.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1;

                    string currentCamId = GetCurrentCamId();

                    Point realPos = Algorithm.Instance.GetRealByRuler(_sdcManager.DeviceManager.Camera_Hight.Id, new Point(cutLineStartX, cutLine.GetVisionY(MainAxisType == MainAxis.Z1)));
                    Point targetPos = Algorithm.Instance.GetRulerByReal(currentCamId, realPos);

                    SDCManager.Instance.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, targetPos.X, false);
                    SDCManager.Instance.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, targetPos.Y, false);

                    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(currentCamId, FocusType.Normal, false, true);

                    axisX.WaitPosition();
                    axisY.WaitPosition();
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    PageEnable = true;
                }
            });
        }


        public void SetTargetOffset(double yOffset)
        {
            if (_mainAxisType == MainAxis.Z1)
            {
                if (_sdcManager.CutHelper.CmdIndex < _sdcManager.CutHelper.CutCmdData.Count)
                {
                    _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info.TargetOffset = yOffset;
                    _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info.IsTargetManualAdjust = true;
                }

                //Step模式下在对Z1切割道进行切割位置校正时 当前道对应的Z2同步补偿
                if (_sdcManager.ProcessData.CutMethod == CutMethod.Step && !ParameterManager.Instance.Parameter.UserDefine.Item.IsTargetIndependent)
                {
                    int cmdIndex = _sdcManager.CutHelper.CmdIndex;

                    if (cmdIndex < _sdcManager.CutHelper.CutCmdData.Count && cmdIndex >= 0)
                    {
                        var cutLineCmdItem = _sdcManager.CutHelper.CutCmdData.Find(w => w.Z2Info.Id == _sdcManager.CutHelper.CutCmdData[cmdIndex].Z1Info.Id);

                        cutLineCmdItem.Z2Info.TargetOffset = yOffset;
                        cutLineCmdItem.Z2Info.IsTargetManualAdjust = true;

                        LogService.LogShowString($"【切割暂停】当前Z2检测道{cutLineCmdItem.Z2Info.Id}，修正数据{yOffset:f5}");
                    }
                }
            }
            else
            {
                //若当前为Step模式
                if (_sdcManager.ProcessData.CutMethod == CutMethod.Step)
                {
                    //当前切割道执行过短切，则认为当前观测道为短切切割道 短切切割道位置校正时生效至当前Z1切割道
                    if (ParameterManager.Instance.Parameter.UserDefine.Item.IsTargetIndependent ||
                        _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].IsKerfZ2Finished)
                    {
                        if (_sdcManager.CutHelper.CmdIndex < _sdcManager.CutHelper.CutCmdData.Count)
                        {
                            if (ParameterManager.Instance.Parameter.UserDefine.Item.IsTargetIndependent)
                            {
                                if (_sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info.Enable)
                                {
                                    _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info.TargetOffset = yOffset;
                                    _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info.IsTargetManualAdjust = true;
                                }
                                else
                                {
                                    var _z2info = _sdcManager.CutHelper.CutCmdData.FirstOrDefault(p => p.Z2Info.Enable)?.Z2Info;
                                    if (_z2info != null)
                                    {
                                        _z2info.TargetOffset = yOffset;
                                        _z2info.IsTargetManualAdjust = true;
                                    }
                                }
             

                            }
                            else
                            {
                                _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info.TargetOffset = yOffset;
                                _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info.IsTargetManualAdjust = true;

                                int cmdIndex = _sdcManager.CutHelper.CmdIndex;

                                //Step模式下在对Z1切割道进行切割位置校正时 当前道对应的Z2同步补偿
                                var cutLineCmdItem = _sdcManager.CutHelper.CutCmdData.Find(w => w.Z2Info.Id == _sdcManager.CutHelper.CutCmdData[cmdIndex].Z1Info.Id);

                                cutLineCmdItem.Z2Info.TargetOffset = yOffset;
                                cutLineCmdItem.Z2Info.IsTargetManualAdjust = true;
                            }
                        }
                    }
                }
                else
                {
                    if (_sdcManager.CutHelper.CmdIndex < _sdcManager.CutHelper.CutCmdData.Count)
                    {
                        _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info.TargetOffset = yOffset;
                        _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info.IsTargetManualAdjust = true;
                    }
                }
            }
        }

        /// <summary>
        /// 移动至切割中点位置
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件对象</param>
        public void MoveToMidPosClick(object sender, RoutedEventArgs e)
        {
            TaskHelper.TaskRunWithoutToken("MoveToMidPos", () =>
            {
                try
                {
                    PageEnable = false;

                    var cutLine = GetCurrentCutLine(_mainAxisType);

                    if (cutLine is null)
                    {
                        LogService.LogShowString($"【切割暂停】获取切割位置异常！");
                        return;
                    }

                    if (!SDCManager.Instance.ProcessEnter.TurnToCHAngle(true))
                    {
                        return;
                    }

                    IAxis axisX = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_X);
                    IAxis axisY = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

                    double midPos = (cutLine.CutStartX + cutLine.CutEndX) / 2 - SDCManager.Instance.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1;

                    string currentCamId = GetCurrentCamId();

                    Point realPos = Algorithm.Instance.GetRealByRuler(_sdcManager.DeviceManager.Camera_Hight.Id, new Point(midPos, cutLine.GetVisionY(MainAxisType == MainAxis.Z1)));
                    Point targetPos = Algorithm.Instance.GetRulerByReal(currentCamId, realPos);

                    SDCManager.Instance.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, targetPos.X, false);
                    SDCManager.Instance.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, targetPos.Y, false);

                    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(currentCamId, FocusType.Normal, false, true);

                    axisX.WaitPosition();
                    axisY.WaitPosition();
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    PageEnable = true;
                }
            });
        }

        /// <summary>
        /// 移动至切割终点位置
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件对象</param>
        public void MoveToEndPosClick(object sender, RoutedEventArgs e)
        {
            TaskHelper.TaskRunWithoutToken("MoveToEndPos", () =>
            {
                try
                {
                    PageEnable = false;

                    var cutLine = GetCurrentCutLine(_mainAxisType);

                    if (cutLine is null)
                    {
                        LogService.LogShowString($"【切割暂停】获取切割位置异常！");
                        return;
                    }

                    if (!SDCManager.Instance.ProcessEnter.TurnToCHAngle(true))
                    {
                        return;
                    }

                    IAxis axisX = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_X);
                    IAxis axisY = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

                    double cutEndX = cutLine.CutEndX - SDCManager.Instance.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1;

                    string currentCamId = GetCurrentCamId();

                    Point realPos = Algorithm.Instance.GetRealByRuler(_sdcManager.DeviceManager.Camera_Hight.Id, new Point(cutEndX, cutLine.GetVisionY(_mainAxisType == MainAxis.Z1)));
                    Point targetPos = Algorithm.Instance.GetRulerByReal(currentCamId, realPos);

                    SDCManager.Instance.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, targetPos.X, false);
                    SDCManager.Instance.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, targetPos.Y, false);

                    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(currentCamId, FocusType.Normal, false, true);

                    axisX.WaitPosition();
                    axisY.WaitPosition();
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    PageEnable = true;
                }
            });
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 获取当前观测相机ID
        /// </summary>
        /// <returns>相机ID</returns>
        protected abstract string GetCurrentCamId();

        /// <summary>
        /// 界面加载方法
        /// </summary>
        protected override void OnViewLoaded()
        {
            //SDCManager.Instance.ProcessEnter.FullProcessStateChanged -= ProcessEnter_FullProcessStateChanged;
            //SDCManager.Instance.ProcessEnter.FullProcessStateChanged += ProcessEnter_FullProcessStateChanged;
            CimService.AutoContinueEvent -= CimService_AutoContinueEvent;
            CimService.AutoContinueEvent += CimService_AutoContinueEvent;
            base.OnViewLoaded();
        }

        private bool CimService_AutoContinueEvent()
        {
            try
            {
                return Continue();
            }
            catch(Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            return false;
        }

        /// <summary>
        /// 移动到对应轴的切割位置
        /// </summary>
        /// <param name="mainAxis">主轴类型</param>
        protected async Task MoveCurrentCutLinePos(MainAxis mainAxis, bool isVision = false)
        {
            //判断切割数据
            if (!_sdcManager.CutHelper.CutPosData.ChannelDataDicLst.Any())
            {
                LogService.LogShowString("【切割暂停】切割数据已清除");
                return;
            }

            if (_sdcManager.CutHelper.CutCmdData.Count <= _sdcManager.CutHelper.CmdIndex || _sdcManager.CutHelper.CmdIndex < 0)
            {
                LogService.LogShowString($"【切割暂停】当前CmdIndex={_sdcManager.CutHelper.CmdIndex}。在是有效范围0~{_sdcManager.CutHelper.CutCmdData.Count}");
                return;
            }

            var cutCmd = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];

            //主要区分Twice下Step Z2短切 Z2全切 若未进行过短切则移动在Z1 Z2之间跳转
            EKerfCheckType kerfCheckType = EKerfCheckType.Z1;

            bool isZ2Step = _processTempData.CutMethod == CutMethod.Step && mainAxis == MainAxis.Z2 && cutCmd.IsKerfZ2Finished;

            if (_processTempData.OnKerfCheckStepEvent.WaitOne(10, out kerfCheckType))
            {
                isZ2Step = kerfCheckType != EKerfCheckType.Z2 && _processTempData.CutMethod == CutMethod.Step && mainAxis == MainAxis.Z2 && cutCmd.IsKerfZ2Finished;
            }

            if (isVision)
            {
                SetVisionAsync(mainAxis, isZ2Step);
            }

            CutLineBladeData bladeItem = null;
            if (mainAxis == MainAxis.Z1)
            {
                if (!cutCmd.Z1Info.Enable)
                {
                    LogService.LogShowString("【切割暂停】当前切割道Z1不进行实切，不进行位置移动！");
                    return;
                }

                bladeItem = cutCmd.Z1Info;
            }
            else
            {
                if (_processTempData.CutMethod == CutMethod.Step)
                {
                    if (isZ2Step)
                    {
                        if (_sdcManager.CutHelper.CutCmdData.Count <= _sdcManager.CutHelper.CmdIndex + 1 || !_sdcManager.CutHelper.GetNextLineSub(_sdcManager.CutHelper.CmdIndex, true).Z1Info.Enable)
                        {
                            LogService.LogShowString("【切割暂停】Step 模式 下一刀没有有效切割位置，不进行Z2位置移动");
                            return;
                        }
                    }

                    //Step模式下需要移动至短切切割位置若当前道执行过短切则移动至短切位置
                    if (isZ2Step)
                    {
                        //获取短切切割道数据
                        bladeItem = _sdcManager.CutHelper.GetNextLineSub(_sdcManager.CutHelper.CmdIndex, true).Z1Info;
                    }
                    else
                    {
                        if (!cutCmd.Z2Info.Enable)
                        {
                            LogService.LogShowString("【切割暂停】当前切割道Z2不进行实切，不进行位置移动！");
                            return;
                        }

                        bladeItem = cutCmd.Z2Info;
                    }
                }
                else
                {
                    if (!cutCmd.Z2Info.Enable)
                    {
                        LogService.LogShowString("【切割暂停】当前切割道Z2不进行实切，不进行位置移动！");
                        return;
                    }

                    bladeItem = cutCmd.Z2Info;
                }
            }

            var cutLine = _sdcManager.CutHelper.GetCutLineItem(_processTempData.CurrentChannel, bladeItem.Id);

            if (cutLine is null)
            {
                LogService.LogShowString($"【切割暂停】获取切割位置异常！");
                return;
            }

            var cloneItem = cutLine.Clone() as CutLineItem;

            double z2StepXPos = 0;

            if (isZ2Step)
            {
                var ratio = cutLine.CutStartX < cutLine.CutEndX ? 1 : -1;
                if (_processTempData.Z2ShortCutKerfPosConvert != double.NaN && _processTempData.Z2ShortCutKerfPosConvert > 0.001)
                {
                    z2StepXPos = cutLine.CutStartX + ratio * _processTempData.KerfCheckTempData.Z2KerfPos * _processTempData.Z2ShortCutKerfPosConvert;
                }
                else
                {
                    z2StepXPos = cutLine.CutStartX + ratio * _processTempData.KerfCheckTempData.Z2KerfPos;
                }
            }

            ////临时计算补偿后位置
            //if (mainAxis == MainAxis.Z1)
            //{
            //    cloneItem.VisionY = cloneItem.VisionY + cutCmd.Z1Info.TargetOffset;
            //}
            //else
            //{
            //    if (_processTempData.CutMethod != CutMethod.Step)
            //    {
            //        cloneItem.VisionY = cloneItem.VisionY + cutCmd.Z2Info.TargetOffset;
            //    }
            //}

            await TaskHelper.TaskRunWithoutToken("MoveToTarget", () =>
            {
                try
                {
                    PageEnable = false;

                    _currentCutLine = cutLine.Clone() as CutLineItem;

                    if (!_sdcManager.DeviceManager.PLCControler.IsLoadDoorClosed())
                    {
                        LogService.LogShowString($"【切割暂停】上料门未锁定，无法移动至切割道位置！");
                        return;
                    }

                    //切割流程恢复时需要旋转至指定角度
                    if (_processTempData.OnCutHandle.WaitOne(10))
                    {
                        var chParameter = _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(r => r.WaferChannel == _processTempData.CurrentChannel);
                        double angle = chParameter.Angle + chParameter.AngleOffset;

                        if (!TurnToChAngle(_processTempData.CurrentChannel, angle))
                        {
                            //流程动作中已包含提示信息,此处无需再额外显示信息
                            return;
                        }
                    }

                    MoveToTargetPointAction moveToTarget = new MoveToTargetPointAction();
                    moveToTarget.SetInput(new MoveTargetData(cloneItem, false, isZ2Step, z2StepXPos, 0, mainAxis == MainAxis.Z1, true));
                    moveToTarget.Do();

                    MainAxisType = mainAxis;
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    PageEnable = true;
                }
            });

            TaskHelper.TaskRunWithoutToken("CameraBlow", () =>
            {
                try
                {
                    _sdcManager.DeviceManager.PLCControler.CameraBlow(_sdcManager.ParamterManager.Parameter.KerfCheckItem.AirBlowTime);
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
            });
        }

        /// <summary>
        /// Index检查
        /// </summary>
        /// <returns>Index检查完成</returns>
        private bool IsIndexCheckFinish()
        {
            //判断当前界面切入形式 若为首刀检测时不进行Index检查判断
            if (_alarmVMContent != null)
            {
                if (_alarmVMContent.AlarmType != Models.EAlarmType.FirstThreeCheck)
                {
                    return true;
                }
            }

            /*todo:Index检查应该是全自动生效,手动切割不生效，目前验证不增加全自动的判断，后续增加*/
            if (_alarmVMContent != null)
            {
                int checkTimes = _sdcManager.ParamterManager.Parameter.ExtendFunctionParameter.IndexCheckItem.CheckTimes;

                if (checkTimes <= 0)
                {
                    return true;
                }

                if (_sdcManager.CutHelper.CutCmdData.Count <= _sdcManager.CutHelper.CmdIndex || _sdcManager.CutHelper.CmdIndex < 0)
                {
                    LogService.LogShowString($"【切割暂停】当前CmdIndex={_sdcManager.CutHelper.CmdIndex}。在是有效范围0~{_sdcManager.CutHelper.CutCmdData.Count}");
                    return false;
                }

                var cutCmd = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];
                CutLineBladeData bladeItem = null;
                if (_mainAxisType == MainAxis.Z1)
                {
                    if (!cutCmd.Z1Info.Enable)
                    {
                        LogService.LogShowString("【切割暂停】当前切割道Z1不进行实切，无法进行Index检查！");
                        return false;
                    }

                    bladeItem = cutCmd.Z1Info;
                }
                else
                {
                    if (!cutCmd.Z2Info.Enable)
                    {
                        LogService.LogShowString("【切割暂停】当前切割道Z2不进行实切，无法进行Index检查！");
                        return false;
                    }

                    bladeItem = cutCmd.Z2Info;
                }

                var cutLine = _sdcManager.CutHelper.GetCutLineItem(_sdcManager.ProcessData.CurrentChannel, bladeItem.Id);
                if (cutLine is null)
                {
                    LogService.LogShowString($"【切割暂停】获取切割位置异常！");
                    return false;
                }

                var currentPoint = GetCurrentPosition();
                Point currentHighPoint = Algorithm.Instance.GetRulerByReal(SDCManager.Instance.DeviceManager.Camera_Hight.Id, currentPoint);

                var cutLineVisionY = cutLine.GetVisionY(_mainAxisType == MainAxis.Z1);

                ////临时计算补偿后位置
                //if (_mainAxisType == MainAxis.Z1)
                //{
                //    cutLineVisionY = cutLineVisionY + cutCmd.Z1Info.TargetOffset;
                //}
                //else
                //{
                //    cutLineVisionY = cutLineVisionY + cutCmd.Z2Info.TargetOffset;
                //}

                double step = _processTempData.CHStepDic[_processTempData.CurrentChannel];
                var distance = Math.Round(Math.Abs(currentHighPoint.Y - cutLineVisionY) / step, MidpointRounding.AwayFromZero);
                if (distance < checkTimes)
                {
                    LogService.LogShowString($"当前Index检查未完成,还需要检测{checkTimes - distance}道!");
                    return false;
                }
            }

            return true;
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
        /// 加工完成控制界面跳转至待机状态
        /// </summary>
        /// <param name="obj">新状态</param>
        private void ProcessEnter_FullProcessStateChanged(ProcessState obj)
        {
            if (obj == ProcessState.Stop)
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (this.View.IsVisible)
                    {
                        RouterHelper.Jump(RouterHelper.FullAutoCut);
                    }
                });
            }
        }

        /// <summary>
        /// 转到ch设定角度
        /// </summary>
        /// <param name="channelType">通道类型</param>
        /// <param name="angle">角度值</param>
        /// <returns>
        /// true : 通过
        /// <br/>
        /// false: 停止流程
        /// </returns>
        private bool TurnToChAngle(EChannelType channelType, double angle)
        {
            try
            {
                TurnToChannelAction turnToChannelAction = new TurnToChannelAction();
                turnToChannelAction.SetInput(new TurnToChannelInput(channelType, angle));
                turnToChannelAction.Do();
                return true;
            }
            catch (ProcessCanceledException)
            {
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private CutLineItem GetCurrentCutLine(MainAxis mainAxis)
        {
            var cutCmd = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];

            //主要区分Twice下Step Z2短切 Z2全切 若未进行过短切则移动在Z1 Z2之间跳转
            EKerfCheckType kerfCheckType = EKerfCheckType.Z1;

            bool isZ2Step = _processTempData.CutMethod == CutMethod.Step && mainAxis == MainAxis.Z2 && cutCmd.IsKerfZ2Finished;

            if (_processTempData.OnKerfCheckStepEvent.WaitOne(10, out kerfCheckType))
            {
                isZ2Step = kerfCheckType != EKerfCheckType.Z2 && _processTempData.CutMethod == CutMethod.Step && mainAxis == MainAxis.Z2 && cutCmd.IsKerfZ2Finished;
            }

            CutLineBladeData bladeItem = null;

            if (mainAxis == MainAxis.Z1)
            {
                if (!cutCmd.Z1Info.Enable)
                {
                    LogService.LogShowString("【切割暂停】当前切割道Z1不进行实切，不进行位置移动！");
                    return null;
                }

                bladeItem = cutCmd.Z1Info;
            }
            else
            {
                if (_processTempData.CutMethod == CutMethod.Step)
                {
                    if (isZ2Step)
                    {
                        if (_sdcManager.CutHelper.CutCmdData.Count <= _sdcManager.CutHelper.CmdIndex + 1 || !_sdcManager.CutHelper.GetNextLineSub(_sdcManager.CutHelper.CmdIndex, true).Z1Info.Enable)
                        {
                            LogService.LogShowString("【切割暂停】Step 模式 下一刀没有有效切割位置，不进行Z2位置移动");
                            return null;
                        }
                    }

                    //Step模式下需要移动至短切切割位置若当前道执行过短切则移动至短切位置
                    if (isZ2Step)
                    {
                        //获取短切切割道数据
                        bladeItem = _sdcManager.CutHelper.GetNextLineSub(_sdcManager.CutHelper.CmdIndex, true).Z1Info;

                        var cutLineShort = _sdcManager.CutHelper.GetCutLineItem(_processTempData.CurrentChannel, bladeItem.Id);

                        CutLineItem cutlineItem = new CutLineItem();
                        cutlineItem.CutStartX = _sdcManager.CutHelper.ShortCutLineCmdItem.Z2Info.CuttingStartX;
                        cutlineItem.CutEndX = _sdcManager.CutHelper.ShortCutLineCmdItem.Z2Info.CuttingStopX;
                        cutlineItem.VisionY = cutLineShort.GetVisionY(mainAxis == MainAxis.Z1);

                        return cutlineItem;
                    }
                    else
                    {
                        if (!cutCmd.Z2Info.Enable)
                        {
                            LogService.LogShowString("【切割暂停】当前切割道Z2不进行实切，不进行位置移动！");
                            return null;
                        }

                        bladeItem = cutCmd.Z2Info;
                    }
                }
                else
                {
                    if (!cutCmd.Z2Info.Enable)
                    {
                        LogService.LogShowString("【切割暂停】当前切割道Z2不进行实切，不进行位置移动！");
                        return null;
                    }

                    bladeItem = cutCmd.Z2Info;
                }
            }

            var cutLine = _sdcManager.CutHelper.GetCutLineItem(_processTempData.CurrentChannel, bladeItem.Id);

            return cutLine;
        }

        #endregion
    }
}
