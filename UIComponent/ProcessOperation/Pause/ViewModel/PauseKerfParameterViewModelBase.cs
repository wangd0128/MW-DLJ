using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.FullAutoMotion.Interfaces;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellControl.Tools;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.Device.Communications;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Align;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Vision;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.Vision;
using Stylet;
using StyletIoC;
using System;
using System.CodeDom;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.ProcessOperation.Pause.ViewModel
{
    /// <summary>
    /// 刀痕检测参数界面基类
    /// </summary>
    public class PauseKerfParameterViewModelBase : PauseModifyViewModelBase, IInjectionAware
    {
        #region Fields

        /// <summary>
        /// 算法对象
        /// </summary>
        private VisionManager _visionManager = null;

        /// <summary>
        /// 刀痕检测参数
        /// </summary>
        private BladeKerfCheckParameter _bladeKerfCheckParameter;

        /// <summary>
        /// 切痕调整切割道ID
        /// </summary>
        private int _cutLineID = -1;

        /// <summary>
        /// 晶圆直径
        /// </summary>
        private double _oDiameter;

        /// <summary>
        /// 触发写光源参数动作
        /// </summary>
        private Action _writeVisionToRecipe;

        private bool _kerfCheckRunning = false;

        #endregion

        #region Porpertys

        /// <summary>
        /// 记录切入界面名称
        /// </summary>
        public static string PrePageName = string.Empty;

        /// <summary>
        /// 图像显示控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVisionViewModel { get; set; }

        private KerfCheckDataItem _parameter;

        /// <summary>
        /// 配方刀痕参数
        /// </summary>
        public KerfCheckDataItem Parameter
        {
            get => _parameter;
            set
            {
                if (_parameter != value)
                {
                    _parameter = value;
                    OnPropertyChanged(nameof(Parameter));
                }
            }
        }

        private LGKerfCheckItem _lgKerfCheckItem;

        /// <summary>
        /// 配方镭痕检测参数
        /// </summary>
        public LGKerfCheckItem LGKerfCheckParam
        {
            get => _lgKerfCheckItem;
            set
            {
                if (_lgKerfCheckItem != value)
                {
                    _lgKerfCheckItem = value;
                    OnPropertyChanged(nameof(LGKerfCheckParam));
                }
            }
        }

        /// <summary>
        /// 晶圆直径
        /// </summary>
        public double ODiameter
        {
            get => _oDiameter;
            set
            {
                _oDiameter = value;
                OnPropertyChanged(nameof(ODiameter));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// initialize function
        /// </summary>
        public PauseKerfParameterViewModelBase()
        {
            _sdcManager = SDCManager.Instance;
            _visionManager = IoC.Get<VisionManager>();
            _writeVisionToRecipe += WriteVisionEvent;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 界面Load事件
        /// </summary>
        protected override void OnViewLoaded()
        {
            Parameter = SDCManager.Instance.ParamterManager.Parameter.KerfCheckItem.Clone() as KerfCheckDataItem;
            LGKerfCheckParam = SDCManager.Instance.ParamterManager.Parameter.LGKerfCheckItem.Clone() as LGKerfCheckItem;
            ODiameter = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.ODiameter;
            Parameter.MultiCheckIntervalCh1Max = ODiameter - Parameter.MultiCheckIntervalCh2 - Parameter.MultiCheckIntervalCh3 - Parameter.MultiCheckIntervalCh4;
            Parameter.MultiCheckIntervalCh2Max = ODiameter - Parameter.MultiCheckIntervalCh1 - Parameter.MultiCheckIntervalCh3 - Parameter.MultiCheckIntervalCh4;
            Parameter.MultiCheckIntervalCh3Max = ODiameter - Parameter.MultiCheckIntervalCh1 - Parameter.MultiCheckIntervalCh2 - Parameter.MultiCheckIntervalCh4;
            Parameter.MultiCheckIntervalCh4Max = ODiameter - Parameter.MultiCheckIntervalCh1 - Parameter.MultiCheckIntervalCh2 - Parameter.MultiCheckIntervalCh3;

            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 切入刀痕检测参数1界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnShowPara1Click(object sender, RoutedEventArgs e)
        {
            PrePageName = RouterHelper.PauseKerfParam1;

            RouterHelper.Jump(RouterHelper.PauseKerfParam1, _alarmVMContent, _mainAxisType, false, _currentCutLine);
        }

        /// <summary>
        /// 切入刀痕检测参数2界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnShowPara2Click(object sender, RoutedEventArgs e)
        {
            PrePageName = RouterHelper.PauseKerfParam2;

            RouterHelper.Jump(RouterHelper.PauseKerfParam2, _alarmVMContent, _mainAxisType, false, _currentCutLine);
        }

        /// <summary>
        /// 切入刀痕检测参数3界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnShowPara3Click(object sender, RoutedEventArgs e)
        {
            PrePageName = RouterHelper.PauseKerfParam3;

            RouterHelper.Jump(RouterHelper.PauseKerfParam3, _alarmVMContent, _mainAxisType, false, _currentCutLine);
        }

        /// <summary>
        /// 切入刀痕检测参数4界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnShowPara4Click(object sender, RoutedEventArgs e)
        {
            PrePageName = RouterHelper.PauseKerfParam4;

            RouterHelper.Jump(RouterHelper.PauseKerfParam4, _alarmVMContent, _mainAxisType, false, _currentCutLine);
        }

        /// <summary>
        /// (暂停页面)实施自动刀痕检测
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnKerfCheck(object sender, RoutedEventArgs e)
        {
            if (_kerfCheckRunning)
            {
                return;
            }

            TaskHelper.TaskRunWithoutToken("KerfPause_KerfCheck", () =>
            {
                _kerfCheckRunning = true;
                CameraData imge = null;

                try
                {
                    PageEnable = false;

                    if (_sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2 == KerfCheckMethodZ2.Once
                        && _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2)
                    {
                        LogService.LogShowString($"【刀痕检测参数1】{_sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2}模式下不允许对Once检测道进行切痕识别!");
                        return;
                    }

                    IAxis axisX = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
                    IAxis axisY1 = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

                    Point currentPoint = new Point(axisX.GetPositionImmediate(), axisY1.GetPositionImmediate());
                    Point currentRealPoint = Algorithm.Instance.GetRealByRuler(_sdcManager.DeviceManager.Camera_Hight.Id, currentPoint);

                    //获取当前面切割道数据
                    var cutLine = this.GetMeasureLine(currentRealPoint, _mainAxisType == MainAxis.Z1);
                    var cutCmd = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];

                    if (cutLine == null)
                    {
                        return;
                    }

                    CutLineBladeData cutLineBlade = null;
                    if (_mainAxisType == MainAxis.Z1)
                    {
                        cutLineBlade = cutCmd.Z1Info;
                    }
                    else
                    {
                        cutLineBlade = cutCmd.Z2Info;
                    }

                    double shortCutPos = 0;

                    //主要区分Twice下Step Z2短切 Z2全切 若未进行过短切则移动在Z1 Z2之间跳转
                    EKerfCheckType kerfCheckType = EKerfCheckType.Z1;

                    bool isZ2Step = _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2 && cutCmd.IsKerfZ2Finished;

                    if (_processTempData.OnKerfCheckStepEvent.WaitOne(10, out kerfCheckType))
                    {
                        isZ2Step = kerfCheckType != EKerfCheckType.Z2 && _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2 && cutCmd.IsKerfZ2Finished;
                    }

                    if (isZ2Step)
                    {
                        var ratio = cutLine.CutStartX < cutLine.CutEndX ? 1 : -1;
                        if (_sdcManager.ProcessData.Z2KerfPosConvert != double.NaN && _sdcManager.ProcessData.Z2KerfPosConvert > 0.001)
                        {
                            shortCutPos = cutLine.CutStartX + ratio * _sdcManager.ProcessData.KerfCheckTempData.Z2KerfPos * _sdcManager.ProcessData.Z2ShortCutKerfPosConvert;
                        }
                        else
                        {
                            shortCutPos = cutLine.CutStartX + ratio * _sdcManager.ProcessData.KerfCheckTempData.Z2KerfPos;
                        }
                    }

                    if (cutLine is null)
                    {
                        return;
                    }

                    var cloneItem = cutLine.Clone() as CutLineItem;

                    //移动到切痕检查位置
                    _sdcManager.ProcessEnter.MoveToKerfPosition(cutLine, false, isZ2Step, shortCutPos, _mainAxisType == MainAxis.Z1, true);

                    int cutLineId = cutLine.Id;

                    #region 镭痕检测

                    if (LGKerfCheckParam.EnableLGKerf)
                    {
                        if (!LaserGrovingCheck(cutLineId, currentPoint, cutLineBlade, isNeedRefreshResult: true))
                        {
                            LogService.LogShowString("镭痕检测补偿失败");
                            return;
                        }
                    }

                    #endregion

                    #region 刀痕检测

                    if (!KerfCheck(cutLineId, currentPoint, cutLineBlade, isZ2Step, isNeedRefreshResult: true))
                    {
                        LogService.LogShowString("刀痕检测补偿失败");
                        return;
                    }

                    #endregion
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex, true);
                }
                finally
                {
                    PageEnable = true;

                    imge?.Dispose();
                    _kerfCheckRunning = false;
                }
            });
        }

        /// <summary>
        /// 显示光量调整界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnShowVisionConfigClick(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVisionViewModel.Device, FocusType.Normal, _writeVisionToRecipe);
        }

        /// <summary>
        /// 显示镭痕参数1界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void ShowLaserKerfParam1Click(object sender, RoutedEventArgs e)
        {
            PrePageName = RouterHelper.LaserGrovingParam1;

            RouterHelper.Jump(RouterHelper.LaserGrovingParam1, _alarmVMContent, _mainAxisType, false, _currentCutLine);
        }

        /// <summary>
        /// 显示镭痕参数2界面
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void ShowLaserKerfParam2Click(object sender, RoutedEventArgs e)
        {
            PrePageName = RouterHelper.LaserGrovingParam2;

            RouterHelper.Jump(RouterHelper.LaserGrovingParam2, _alarmVMContent, _mainAxisType, false, _currentCutLine);
        }

        /// <summary>
        /// 实施位置变更
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">数据</param>
        public void BtnChangeKerfCheckPosClick(object sender, RoutedEventArgs e)
        {
            //STEP Z2 Once 看不到Z2切痕故补偿位置和基准线位置
            if (_sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2 == KerfCheckMethodZ2.Once
                && _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2)
            {
                LogService.LogShowString($"【刀痕检测参数1】{_sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2}模式下不允许对Once检测道进行位置补偿!");
                return;
            }

            try
            {
                IAxis axis = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
                IAxis axisY1 = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);
                double x = axis.GetPositionImmediate();
                double y = axisY1.GetPositionImmediate();
                RecipeInfoItem recipeInfoItem = _sdcManager.ParamterManager.Parameter.RecipeInfoItem;

                //获取当前切割道
                CutLineCmdItem cutLineCmdItem = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];
                var isZ1 = _mainAxisType == MainAxis.Z1;
                CutLineItem cutline = GetMeasureLine(new Point(x, y), isZ1);

                if (cutline == null)
                {
                    LogService.LogShowString("切割数据索引异常");
                    return;
                }

                if (_sdcManager.ProcessData.CurrentChannel == EChannelType.CH1 && Math.Abs(y - cutline.GetVisionY(isZ1)) >= Math.Min(recipeInfoItem.Ch1Index, 0.5) ||
                    _sdcManager.ProcessData.CurrentChannel == EChannelType.CH2 && Math.Abs(y - cutline.GetVisionY(isZ1)) >= Math.Min(recipeInfoItem.Ch2Index, 0.5))
                {
                    LogService.LogShowString("当前Y偏移过大，请重新指定");
                    return;
                }

                //需判断当前切割模式为A/A_UP
                if (cutline.CutStartX < cutline.CutEndX)
                {
                    if (x + _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1 < cutline.CutStartX
    || x + _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1 > cutline.CutEndX)
                    {
                        LogService.LogShowString("当前指定的X位置不合法，不在当前切割道的切割区域内");
                        return;
                    }
                }
                else
                {
                    if (x + _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1 > cutline.CutStartX
|| x + _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1 < cutline.CutEndX)
                    {
                        LogService.LogShowString("当前指定的X位置不合法，不在当前切割道的切割区域内");
                        return;
                    }
                }


                double tempV = Math.Abs(x + _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1 - cutline.CutStartX) / Math.Abs(cutline.CutEndX - cutline.CutStartX);

                if (tempV > 1)
                {
                    LogService.LogShowString("指定Kerf检查位置失败，请重新指定");
                    return;
                }

                //主要区分Twice下Step Z2短切 Z2全切 若未进行过短切则移动在Z1 Z2之间跳转
                EKerfCheckType kerfCheckType = EKerfCheckType.Z1;

                bool isZ2Step = _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2 && _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].IsKerfZ2Finished;

                if (_processTempData.OnKerfCheckStepEvent.WaitOne(10, out kerfCheckType))
                {
                    isZ2Step = kerfCheckType != EKerfCheckType.Z2 && _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2 && _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].IsKerfZ2Finished;
                }

                if (_mainAxisType == MainAxis.Z1)
                {
                    _sdcManager.ProcessData.Z1KerfPosConvert = tempV;
                }
                else if (_mainAxisType == MainAxis.Z2)
                {
                    if (_sdcManager.ProcessData.CutMethod == CutMethod.Step && _sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2 != KerfCheckMethodZ2.Once && isZ2Step)
                    {
                        tempV = Math.Abs(x + _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1 - cutline.CutStartX) / _sdcManager.ProcessData.KerfCheckTempData.Z2KerfPos;
                        _sdcManager.ProcessData.Z2ShortCutKerfPosConvert = tempV;
                    }
                    else
                    {
                        _sdcManager.ProcessData.Z2KerfPosConvert = tempV;
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        /// <summary>
        /// 当前位置实施切痕检测
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">数据</param>
        public void BtnCurrentPosKerfCheckClick(object sender, RoutedEventArgs e)
        {
            CameraData imge = null;

            if (_kerfCheckRunning)
            {
                return;
            }

            TaskHelper.TaskRunWithoutToken("CurrentPosKerfCheck",() =>
            {
                try
                {
                    PageEnable = false;

                    _kerfCheckRunning = true;
                    if (_sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2 == KerfCheckMethodZ2.Once
                        && _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2)
                    {
                        LogService.LogShowString($"【刀痕检测参数1】{_sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2}模式下不允许对Once检测道进行切痕识别!");
                        return;
                    }

                    IAxis axisX = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
                    IAxis axisY1 = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

                    Point currentPoint = new Point(axisX.GetPositionImmediate(), axisY1.GetPositionImmediate());
                    Point currentRealPoint = Algorithm.Instance.GetRealByRuler(_sdcManager.DeviceManager.Camera_Hight.Id, currentPoint);

                    //获取当前面切割道数据
                    var cutLine = this.GetMeasureLine(currentRealPoint, _mainAxisType == MainAxis.Z1);
                    var cutCmd = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];

                    CutLineBladeData cutLineBlade = null;

                    if (_mainAxisType == MainAxis.Z1)
                    {
                        cutLineBlade = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info;
                    }
                    else
                    {
                        cutLineBlade = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info;
                    }

                    //主要区分Twice下Step Z2短切 Z2全切 若未进行过短切则移动在Z1 Z2之间跳转
                    EKerfCheckType kerfCheckType = EKerfCheckType.Z1;

                    bool isZ2Step = _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2 && cutCmd.IsKerfZ2Finished;

                    if (_processTempData.OnKerfCheckStepEvent.WaitOne(10, out kerfCheckType))
                    {
                        isZ2Step = kerfCheckType != EKerfCheckType.Z2 && _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2 && cutCmd.IsKerfZ2Finished;
                    }

                    double shortCutPos = 0;

                    if (isZ2Step)
                    {
                        var ratio = cutLine.CutStartX < cutLine.CutEndX ? 1 : -1;
                        if (_sdcManager.ProcessData.Z2KerfPosConvert != double.NaN && _sdcManager.ProcessData.Z2KerfPosConvert > 0.001)
                        {
                            shortCutPos = cutLine.CutStartX + ratio * _sdcManager.ProcessData.KerfCheckTempData.Z2KerfPos * _sdcManager.ProcessData.Z2ShortCutKerfPosConvert;
                        }
                        else
                        {
                            shortCutPos = cutLine.CutStartX + ratio * _sdcManager.ProcessData.KerfCheckTempData.Z2KerfPos;
                        }
                    }

                    if (cutLine is null)
                    {
                        return;
                    }

                    int cutLineId = cutLine.Id;

                    #region 镭痕检测

                    if (LGKerfCheckParam.EnableLGKerf)
                    {
                        if (!LaserGrovingCheck(cutLineId, currentPoint, cutLineBlade, isNeedRefreshResult: false))
                        {
                            LogService.LogShowString("镭痕检测异常");
                            return;
                        }
                    }

                    #endregion

                    #region 刀痕检测

                    if (!KerfCheck(cutLineId, currentPoint, cutLineBlade, isZ2Step, isNeedRefreshResult: false))
                    {
                        LogService.LogShowString("刀痕检测异常");
                        return;
                    }

                    #endregion
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex, true);
                }
                finally
                {
                    PageEnable = true;

                    _kerfCheckRunning = false;
                    imge?.Dispose();
                }
            });
        }

        /// <summary>
        /// 该类中所有Inject注入对象注入完成后触发
        /// </summary>
        public void ParametersInjected()
        {
            CameraVisionViewModel.Device = IoC.Get<IDeviceConfig>().GetHighAngleCCD();
        }

        /// <summary>
        /// 界面切入时触发事件
        /// </summary>
        /// <param name="args">传入参数</param>
        public new void BeforePush(params object[] args)
        {
            if (args != null && args.Length > 0)
            {
                _alarmVMContent = args[0] as AlarmVMContent;
            }

            if (args != null && args.Length > 1)
            {
                MainAxisType = (MainAxis)args[1];

                _bladeKerfCheckParameter = _sdcManager.ParamterManager.Parameter.KerfCheckItem.GetKerfCheckParameter(_mainAxisType);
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
        }

        /// <summary>
        /// 暂停页面保存参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Parameter.CheckFirstLineCh1 != _sdcManager.ParamterManager.Parameter.KerfCheckItem.CheckFirstLineCh1 || Parameter.CheckFrequencyCh1 != _sdcManager.ParamterManager.Parameter.KerfCheckItem.CheckFrequencyCh1 ||
                Parameter.CheckFirstLineCh2 != _sdcManager.ParamterManager.Parameter.KerfCheckItem.CheckFirstLineCh2 || Parameter.CheckFrequencyCh2 != _sdcManager.ParamterManager.Parameter.KerfCheckItem.CheckFrequencyCh2 ||
                Parameter.CheckFirstLineCh3 != _sdcManager.ParamterManager.Parameter.KerfCheckItem.CheckFirstLineCh3 || Parameter.CheckFrequencyCh3 != _sdcManager.ParamterManager.Parameter.KerfCheckItem.CheckFrequencyCh3 ||
                 Parameter.CheckFirstLineCh4 != _sdcManager.ParamterManager.Parameter.KerfCheckItem.CheckFirstLineCh4 || Parameter.CheckFrequencyCh4 != _sdcManager.ParamterManager.Parameter.KerfCheckItem.CheckFrequencyCh4 ||
                 Parameter.CheckPerPiece != _sdcManager.ParamterManager.Parameter.KerfCheckItem.CheckPerPiece || Parameter.CheckPerLine != _sdcManager.ParamterManager.Parameter.KerfCheckItem.CheckPerLine ||
                  Parameter.KerfCheckMode != _sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMode ||
                 Parameter.KerfCheckModelZ2 != _sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckModelZ2 ||
                 Parameter.KerfCheckModelZ2Start != _sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckModelZ2Start || Parameter.KerfCheckMeode_Z2Fre != _sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMeode_Z2Fre)
                {
                    _sdcManager.ParamterManager.Parameter.KerfCheckItem.UpdatePartRecipeParameter(Parameter);

                    _sdcManager.ParamterManager.UpdateApplyRecipeParameter(Parameter);

                    _sdcManager.CutHelper.UpdateKerfFrequence(_sdcManager.CutHelper.CmdIndex, _processTempData.CutMethod);

                    Parameter = SDCManager.Instance.ParamterManager.Parameter.KerfCheckItem.Clone() as KerfCheckDataItem;
                }
                else
                {
                    _sdcManager.ParamterManager.Parameter.KerfCheckItem.UpdatePartRecipeParameter(Parameter);

                    _sdcManager.ParamterManager.UpdateApplyRecipeParameter(Parameter);

                    Parameter = SDCManager.Instance.ParamterManager.Parameter.KerfCheckItem.Clone() as KerfCheckDataItem;
                }

                _sdcManager.ParamterManager.Parameter.LGKerfCheckItem.UpdatePartRecipeParameter(LGKerfCheckParam);

                _sdcManager.ParamterManager.UpdateApplyRecipeParameter(LGKerfCheckParam);
                LGKerfCheckParam = SDCManager.Instance.ParamterManager.Parameter.LGKerfCheckItem.Clone() as LGKerfCheckItem;

                _bladeKerfCheckParameter = _sdcManager.ParamterManager.Parameter.KerfCheckItem.GetKerfCheckParameter(_mainAxisType);

                _sdcManager.ProcessData.SetKerfAndShortCutParam(Parameter);

                //更新暂停参数到流程
                LogService.LogShowString("【切割暂停】应用Kerf参数成功！");
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 退出暂停参数保存页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Exit(object sender, RoutedEventArgs e)
        {
            PrePageName = RouterHelper.CutPause;

            RouterHelper.Jump(RouterHelper.CutPause, _alarmVMContent, _mainAxisType, false, _currentCutLine);
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 把光量调整后的值写进配方
        /// </summary>
        private void WriteVisionEvent()
        {
            try
            {
                if (PrePageName != RouterHelper.LaserGrovingParam1 && PrePageName != RouterHelper.LaserGrovingParam2)
                {
                    //主要区分Twice下Step Z2短切 Z2全切 若未进行过短切则移动在Z1 Z2之间跳转
                    EKerfCheckType kerfCheckType = EKerfCheckType.Z1;
                    var cutCmd = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];
                    bool isZ2Step = _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2 && cutCmd.IsKerfZ2Finished;

                    if (_processTempData.OnKerfCheckStepEvent.WaitOne(10, out kerfCheckType))
                    {
                        isZ2Step = kerfCheckType != EKerfCheckType.Z2 && _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2 && cutCmd.IsKerfZ2Finished;
                    }

                    if (kerfCheckType != EKerfCheckType.Z1Target && kerfCheckType != EKerfCheckType.Z2Target)
                    {
                        if (isZ2Step)
                        {
                            Parameter = _sdcManager.ParamterManager.Parameter.KerfCheckItem.Clone() as KerfCheckDataItem;

                            Parameter.Gain_Z2 = (int)CameraVisionViewModel.Device.Gain;
                            Parameter.Exposure_Z2 = (int)CameraVisionViewModel.Device.Exposure;
                            Parameter.DirLight_Z2 = CameraVisionViewModel.Device.Lights[0].Intensity;
                            Parameter.OblLight_Z2 = CameraVisionViewModel.Device.Lights[1].Intensity;
                            Parameter.OblLightY_Z2 = CameraVisionViewModel.Device.Lights[2].Intensity;
                        }
                        else
                        {
                            Parameter = _sdcManager.ParamterManager.Parameter.KerfCheckItem.Clone() as KerfCheckDataItem;

                            Parameter.Gain = (int)CameraVisionViewModel.Device.Gain;
                            Parameter.Exposure = (int)CameraVisionViewModel.Device.Exposure;
                            Parameter.DirLight = CameraVisionViewModel.Device.Lights[0].Intensity;
                            Parameter.OblLight = CameraVisionViewModel.Device.Lights[1].Intensity;
                            Parameter.OblLightY = CameraVisionViewModel.Device.Lights[2].Intensity;
                        }

                        _sdcManager.ParamterManager.UpdateApplyRecipeParameter(Parameter);
                    }
                }
                else
                {
                    LGKerfCheckParam = _sdcManager.ParamterManager.Parameter.LGKerfCheckItem.Clone() as LGKerfCheckItem;

                    LGKerfCheckParam.Gain_LG = (int)CameraVisionViewModel.Device.Gain;
                    LGKerfCheckParam.Exposure_LG = (int)CameraVisionViewModel.Device.Exposure;
                    LGKerfCheckParam.DirLight_LG = CameraVisionViewModel.Device.Lights[0].Intensity;
                    LGKerfCheckParam.OblLightX_LG = CameraVisionViewModel.Device.Lights[1].Intensity;
                    LGKerfCheckParam.OblLightY_LG = CameraVisionViewModel.Device.Lights[2].Intensity;

                    _sdcManager.ParamterManager.UpdateApplyRecipeParameter(LGKerfCheckParam);
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 切痕结果检测复判
        /// </summary>
        /// <param name="inspectResult">切痕检测结果</param>
        /// <param name="axis">Z1/Z2</param>
        /// <param name="score">得分</param>
        /// <returns>判定结果</returns>
        private bool CheckKerfResults(KerfCheckResult inspectResult, MainAxis axis, double score)
        {
            var kerfParameter = Parameter.GetKerfCheckParameter(_sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2 == KerfCheckMethodZ2.Once ? MainAxis.Z1 : _mainAxisType);
            if (Math.Abs(inspectResult.Center) > kerfParameter.CenterErrorThreshold)
            {
                LogService.LogShowString($"【切割暂停】{_mainAxisType}切痕检测，中心偏移:{inspectResult.Center:f5}大于中心偏移呼叫阈值:{kerfParameter.CenterErrorThreshold:f5}!");
                return false;
            }

            if (score < kerfParameter.ScoreThreshold.Threshold)
            {
                LogService.LogShowString($"【切割暂停】{_mainAxisType}切痕检测，得分:{score} 小于得分阈值:{kerfParameter.ScoreThreshold.Threshold}!");
                return false;
            }

            //补偿值小于自动调整阈值,不补偿
            if (Math.Abs(inspectResult.Center) < kerfParameter.KerfAutoAdjustThreshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{_mainAxisType}切痕检测，中心偏移:{inspectResult.Center:f5}小于自动补偿阈值:{kerfParameter.CenterErrorThreshold:f5}!");
                return false;
            }

            if (inspectResult.MinWidthWithoutChipp > kerfParameter.MaxWidthThreshold.Threshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{_mainAxisType}切痕检测，无崩边宽度:{inspectResult.MinWidthWithoutChipp:f5}大于阈值:{kerfParameter.MaxWidthThreshold.Threshold:f5}!");
                return false;
            }

            if (inspectResult.MinWidthWithoutChipp < kerfParameter.MinWidthThreshold.Threshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{_mainAxisType}切痕检测，无崩边宽度:{inspectResult.MinWidthWithoutChipp:f5}小于阈值:{kerfParameter.MinWidthThreshold.Threshold:f5}!");
                return false;
            }

            if (inspectResult.MaxWidthWithChipp > kerfParameter.WidthChippingThreshold.Threshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{_mainAxisType}切痕检测，含崩边宽度:{inspectResult.MaxWidthWithChipp:f5}大于阈值:{kerfParameter.WidthChippingThreshold.Threshold:f5}!");
                return false;
            }

            if (inspectResult.CenterChippMaxDistance > kerfParameter.CenterChippingThreshold.Threshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{_mainAxisType}切痕检测，切痕到中心线距离:{inspectResult.CenterChippMaxDistance:f5}大于阈值:{kerfParameter.CenterChippingThreshold.Threshold:f5}!");
                return false;
            }

            if (inspectResult.ChippSizeHeight > kerfParameter.SizeChippingThreshold.Threshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{_mainAxisType}切痕检测，Chipping高度:{inspectResult.ChippSizeHeight:f5}大于阈值:{kerfParameter.SizeChippingThreshold.Threshold:f5}!");
                return false;
            }

            if (inspectResult.ChippMaxArea > kerfParameter.AreaChippingThreshold.Threshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{_mainAxisType}切痕检测，Chipping面积:{inspectResult.ChippMaxArea:f5}大于阈值:{kerfParameter.AreaChippingThreshold.Threshold:f5}!");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 获取测量切割道信息
        /// </summary>
        /// <param name="currentRealPoint">当前位置真值点坐标</param>
        /// <returns>测量切割道信息</returns>
        private CutLineItem GetMeasureLine(Point currentRealPoint, bool isZ1)
        {
            CutLineItem item = null;

            //获取当前切割完的切割道数据
            CutLineCmdItem cutLineCmdItem = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];

            //主要区分Twice下Step Z2短切 Z2全切 若未进行过短切则移动在Z1 Z2之间跳转
            EKerfCheckType kerfCheckType = EKerfCheckType.Z1;

            bool isZ2Step = _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2 && cutLineCmdItem.IsKerfZ2Finished;

            if (_processTempData.OnKerfCheckStepEvent.WaitOne(10, out kerfCheckType))
            {
                isZ2Step = kerfCheckType != EKerfCheckType.Z2 && _sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2 && cutLineCmdItem.IsKerfZ2Finished;
            }

            if (_sdcManager.ProcessData.CutMethod == CutMethod.Step && _mainAxisType == MainAxis.Z2 && _sdcManager.ParamterManager.Parameter.KerfCheckItem.KerfCheckMethodZ2 != KerfCheckMethodZ2.Once)
            {
                if (isZ2Step)
                {
                    //判断下一道Z1是否启用
                    if (_sdcManager.CutHelper.CutCmdData.Count < _sdcManager.CutHelper.CmdIndex + 1 ||
                        !_sdcManager.CutHelper.GetNextLineSub(_sdcManager.CutHelper.CmdIndex, true).Z1Info.Enable)
                    {
                        LogService.LogShowString($"channelCutlineData.Cutlines 未匹配到当前切割道数据！");
                        return null;
                    }

                    item = _sdcManager.CutHelper.GetCutLineItem(_sdcManager.ProcessData.CurrentChannel, _sdcManager.CutHelper.GetNextLineSub(_sdcManager.CutHelper.CmdIndex, true).Z1Info.Id);
                }
                else
                {
                    //判断当前道Z2是否启用
                    if (!_sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info.Enable)
                    {
                        LogService.LogShowString($" channelCutlineData.Cutlines 未匹配到当前切割道数据！");
                        return null;
                    }

                    item = _sdcManager.CutHelper.GetCutLineItem(_sdcManager.ProcessData.CurrentChannel, _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info.Id);
                }
            }
            else
            {
                if (_mainAxisType == MainAxis.Z1 && !cutLineCmdItem.Z1Info.Enable || _mainAxisType == MainAxis.Z2 && !cutLineCmdItem.Z2Info.Enable)
                {
                    LogService.LogShowString($"{_mainAxisType}对应当前切割道Id=-1!当前道不进行{_mainAxisType}刀切割！");
                    return null;
                }

                int id = _mainAxisType == MainAxis.Z1 ? _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info.Id : _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info.Id;
                item = _sdcManager.CutHelper.GetCutLineItem(_sdcManager.ProcessData.CurrentChannel, id);
            }

            if (item is null)
            {
                LogService.LogShowString($" channelCutlineData.Cutlines 未匹配到当前切割道数据！");
                return null;
            }
            else if (Math.Abs(currentRealPoint.Y - item.GetVisionY(isZ1)) > _sdcManager.ProcessData.CHStepDic[_sdcManager.ProcessData.CurrentChannel])
            {
                LogService.LogShowString($"当前位置，不在当前切割道附近，请先移动刀切割道附近！");
                return null;
            }

            return item;
        }

        /// <summary>
        /// 镭痕检测
        /// </summary>
        /// <param name="cutLineId">当前检测道ID</param>
        /// <param name="currentPoint">当前检测位置坐标</param>
        /// <param name="cutLineBlade">当前检测道切割数据对象</param>
        /// <param name="isNeedRefreshResult">是否需要刷新切割数据</param>
        /// <returns>true:OK false:NG</returns>
        private bool LaserGrovingCheck(int cutLineId, Point currentPoint, CutLineBladeData cutLineBlade, bool isNeedRefreshResult)
        {
            CameraData image = null;

            try
            {
                VisionSetAction visionSetAction = new VisionSetAction(false);

                visionSetAction.SetInput(new VisionSetActionInput()
                {
                    LowOrHighCam = false,
                    Exposure = LGKerfCheckParam.Exposure_LG,
                    Gain = LGKerfCheckParam.Gain_LG,
                    DirLight = LGKerfCheckParam.DirLight_LG,
                    OblLightX = LGKerfCheckParam.OblLightX_LG,
                    OblLightY = LGKerfCheckParam.OblLightY_LG,
                });

                visionSetAction.Do();

                MwCameraExtend highCCD = _sdcManager.DeviceManager.Camera_Hight;

                if (!highCCD.Camera.IsGrabbing)
                {
                    DriverLibResult startGrabbingResult = highCCD.Camera.StartGrabbing();

                    if (startGrabbingResult != DriverLibResult.DriverLibNoError && startGrabbingResult != DriverLibResult.DriverLibDeviceAlreadyGrabbing)
                    {
                        LogService.LogShowString("相机开启连续采集失败！");
                        return false;
                    }
                }

                Thread.Sleep(100);

                image = highCCD.Camera.SnapImage();

                //相机重连
                if (image is null)
                {
                    _sdcManager.DeviceManager.HighCameraReConnect();

                    Thread.Sleep(100);

                    image = highCCD.Camera.SnapImage();
                }

                //保存原始图片
                if (_sdcManager.ParamterManager.Parameter.EquipmentParameter.AlignOtherItem.IsKerfCheckSaveImage)
                {
                    string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                    string directory = "D:\\LGKefCheckImage\\" + dateTime;
                    image.SaveResultImage(null, directory, cutLineId);
                }

                if (image == null)
                {
                    LogService.LogShowString("请切换至高精度相机确认图像！");
                    return false;
                }

                double bladeThickness = 0;

                if (_mainAxisType == MainAxis.Z1)
                {
                    bladeThickness = BladeManager.Instance.Z1BladeInfoItem.BladeThickness;
                }
                else
                {
                    bladeThickness = BladeManager.Instance.Z2BladeInfoItem.BladeThickness;
                }

                CameraData resultImg = null;
                KerfCheckResult inspectResult = null;

                var sensitivity = _mainAxisType == MainAxis.Z1 ? Parameter.Z1Sensitivity : Parameter.Z2Sensitivity;
                double centerOffsetThreshold = Parameter.KerfCheckMode == KerfCheckMode.Kerf_Target ? LGKerfCheckParam.PermissionByTargget : LGKerfCheckParam.PermissionByKerf;
                BladeKerfCheckParameter bladeLGKerfCheckParameter = LGKerfCheckParam.GetKerfCheckParameter(_mainAxisType);

                if (_visionManager.LGKerCheckReturnImg(image, highCCD.Id, currentPoint.X, currentPoint.Y, _mainAxisType, sensitivity, centerOffsetThreshold, Parameter.Yoffset, bladeLGKerfCheckParameter,
                    null, null, null,
                    out inspectResult, out _, out resultImg))
                {
                    if (inspectResult == null)
                    {
                        LogService.LogShowString("识别失败，结果为空");
                        return false;
                    }
                }
                else
                {
                    inspectResult = null;
                    LogService.LogShowString("识别失败");
                    return false;
                }

                Application.Current.Dispatcher.Invoke(() =>
                {
                    CameraVisionViewModel.SetImage(resultImg);
                });

                double yOffset = inspectResult.Center;

                double currentYOffset = yOffset - cutLineBlade.TargetOffset;

                if (!CheckLGKerfResults(inspectResult, _mainAxisType, inspectResult.Score))
                {
                    return false;
                }

                LogService.LogShowString($"【切割暂停】手动镭痕检测本次偏移值：{currentYOffset:f5}");

                if (isNeedRefreshResult)
                {
                    double cutPosAdjustWarning = _sdcManager.ParamterManager.Parameter.UserDefine.Item.CutPosAdjustWarning;
                    double cutPosAdjustLimit = _sdcManager.ParamterManager.Parameter.UserDefine.Item.CutPosAdjustLimit;

                    if (Math.Abs(yOffset) >= cutPosAdjustWarning)
                    {
                        if (Math.Abs(yOffset) < cutPosAdjustLimit)
                        {
                            if (MessageBox.Show($"【切割暂停】镭痕补偿值:{yOffset:f5}大于基准线调准警告值{cutPosAdjustWarning:f5}！确认(继续)，取消(不补偿)", null, "补偿警告", MessageBoxButton.OKCancel, MessageBoxImage.Warning, MessageBoxResult.Cancel) != MessageBoxResult.OK)
                            {
                                return false;
                            }

                            LogService.LogInfoProcess($"POSC,{_mainAxisType},{cutPosAdjustWarning:F5},{yOffset:f5}");
                        }
                        else
                        {
                            CustomMessageBox.Show($"【切割暂停】镭痕切割位置校正，补偿值:{yOffset:f5}超过极限！无法进行补偿");
                           // MessageBox.Show(($"【切割暂停】镭痕切割位置校正，补偿值:{yOffset:f5}超过极限！无法进行补偿", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                            //LogService.LogShowString($"【切割暂停】镭痕切割位置校正，补偿值:{yOffset:f5}超过极限！无法进行补偿");
                            return false;
                        }
                    }
                    else
                    {
                        LogService.LogShowString($"【切割暂停】当前累计补偿值为{yOffset:f5},小于警告值，直接补偿!");
                    }

                    var paramList = IoC.Get<IParameterManager>() as IParamList;
                    var recipes = paramList.GetParameter<Recipes>();
                    RecipeItem recipeItem = recipes.Items.Find(x => x.PPID == recipes.CurrentRecipeName);

                    string recipeParentPath = "Recipes";

                    if (recipeItem != null)
                    {
                        recipeParentPath = recipeItem.ParentPath;
                    }

                    string recipePath = Path.Combine(recipeParentPath, Path.GetFileName(IoC.Get<IRecipeService>().CurApplyRecipePath));

                    LogService.LogInfoProcess($"POS{(_mainAxisType == MainAxis.Z1 ? string.Empty : "2")},{recipePath},{yOffset:f5}");

                    LogService.LogShowString($"【切割暂停】当前检测道{_sdcManager.CutHelper.CmdIndex}，修正数据{yOffset:f5}");
                    SetTargetOffset(yOffset);
                    //if (_mainAxisType == MainAxis.Z1)
                    //{
                    //    if (_sdcManager.CutHelper.CmdIndex < _sdcManager.CutHelper.CutCmdData.Count)
                    //    {
                    //        _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info.TargetOffset = yOffset;
                    //        _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info.IsTargetManualAdjust = true;
                    //    }

                    //    //Step模式下在对Z1切割道进行切割位置校正时 当前道对应的Z2同步补偿
                    //    if (_processTempData.CutMethod == CutMethod.Step)
                    //    {
                    //        int cmdIndex = _sdcManager.CutHelper.CmdIndex;

                    //        if (cmdIndex < _sdcManager.CutHelper.CutCmdData.Count)
                    //        {
                    //            var cutLineCmdItem = _sdcManager.CutHelper.CutCmdData.Find(w => w.Z2Info.Id == _sdcManager.CutHelper.CutCmdData[cmdIndex].Z1Info.Id);

                    //            cutLineCmdItem.Z2Info.TargetOffset = yOffset;
                    //            cutLineCmdItem.Z2Info.IsTargetManualAdjust = true;
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    //若当前为Step模式
                    //    if (_processTempData.CutMethod == CutMethod.Step)
                    //    {
                    //        //当前切割道执行过短切，则认为当前观测道为短切切割道 短切切割道位置校正时生效至当前Z1切割道
                    //        if (_sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].IsKerfZ2Finished)
                    //        {
                    //            if (_sdcManager.CutHelper.CmdIndex < _sdcManager.CutHelper.CutCmdData.Count)
                    //            {
                    //                _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info.TargetOffset = yOffset;
                    //                _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info.IsTargetManualAdjust = true;

                    //                int cmdIndex = _sdcManager.CutHelper.CmdIndex + 1;

                    //                if (cmdIndex < _sdcManager.CutHelper.CutCmdData.Count)
                    //                {
                    //                    //Step模式下在对Z1切割道进行切割位置校正时 当前道对应的Z2同步补偿
                    //                    var cutLineCmdItem = _sdcManager.CutHelper.CutCmdData.Find(w => w.Z2Info.Id == _sdcManager.CutHelper.CutCmdData[cmdIndex].Z1Info.Id);

                    //                    cutLineCmdItem.Z2Info.TargetOffset = yOffset;
                    //                    cutLineCmdItem.Z2Info.IsTargetManualAdjust = true;
                    //                }
                    //            }
                    //        }
                    //    }
                    //    else
                    //    {
                    //        if (_sdcManager.CutHelper.CmdIndex < _sdcManager.CutHelper.CutCmdData.Count)
                    //        {
                    //            _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info.TargetOffset = yOffset;
                    //            _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info.IsTargetManualAdjust = true;
                    //        }
                    //    }
                    //}

                    //进行切割位置校正后需重新下发下一道切割指令数据，将当前道切割指令标记标记为需清空数据
                    _sdcManager.ProcessEnter.SetClearCutDataSignal();
                }
                else
                {
                    LogService.LogShowString($"手动镭痕识别偏移值：{yOffset:f5}，不进行切割位置补偿，请点击F5进行切割位置补偿");
                }

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
            finally
            {
                image?.Dispose();
            }
        }

        /// <summary>
        /// 切痕检测
        /// </summary>
        /// <param name="cutLineId">当前检测道ID</param>
        /// <param name="currentPoint">当前检测位置坐标</param>
        /// <param name="cutLineBlade">当前检测道切割数据对象</param>
        /// <param name="isZ2Step">是否为Z2短切道检测</param>
        /// <param name="isNeedRefreshResult">是否需要刷新切割数据</param>
        /// <returns>true:OK false:NG</returns>
        private bool KerfCheck(int cutLineId, Point currentPoint, CutLineBladeData cutLineBlade,bool isZ2Step,bool isNeedRefreshResult)
        {
            CameraData imge = null;

            try
            {
                VisionSetAction visionSetAction = new VisionSetAction(false);

                if (isZ2Step)
                {
                    visionSetAction.SetInput(new VisionSetActionInput()
                    {
                        LowOrHighCam = false,
                        Exposure = Parameter.Exposure_Z2 == 0 ? Parameter.Exposure : Parameter.Exposure_Z2,
                        Gain = Parameter.Gain_Z2 == 0 ? Parameter.Gain : Parameter.Gain_Z2,
                        DirLight = Parameter.DirLight_Z2,
                        OblLightX = Parameter.OblLight_Z2,
                        OblLightY = Parameter.OblLightY_Z2,
                    });
                }
                else
                {
                    visionSetAction.SetInput(new VisionSetActionInput()
                    {
                        LowOrHighCam = false,
                        Exposure = Parameter.Exposure,
                        Gain = Parameter.Gain,
                        DirLight = Parameter.DirLight,
                        OblLightX = Parameter.OblLight,
                        OblLightY = Parameter.OblLightY,
                    });
                }

                visionSetAction.Do();

                KerfCheckResult inspectResult = null;

                MwCameraExtend highCCD = _sdcManager.DeviceManager.Camera_Hight;

                if (!highCCD.Camera.IsGrabbing)
                {
                    DriverLibResult startGrabbingResult = highCCD.Camera.StartGrabbing();

                    if (startGrabbingResult != DriverLibResult.DriverLibNoError && startGrabbingResult != DriverLibResult.DriverLibDeviceAlreadyGrabbing)
                    {
                        LogService.LogShowString("相机开启连续采集失败！");
                        return false;
                    }
                }

                Thread.Sleep(100);

                imge = highCCD.Camera.SnapImage();

                //相机重连
                if (imge is null)
                {
                    _sdcManager.DeviceManager.HighCameraReConnect();

                    Thread.Sleep(100);

                    imge = highCCD.Camera.SnapImage();
                }

                //保存原始图片
                if (_sdcManager.ParamterManager.Parameter.EquipmentParameter.AlignOtherItem.IsKerfCheckSaveImage)
                {
                    string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                    string directory = "D:\\KefCheckImage\\" + dateTime;
                    imge.SaveResultImage(null, directory, cutLineId);
                }

                if (imge == null)
                {
                    LogService.LogShowString("请切换至高精度相机确认图像！");
                    return false;
                }

                double bladeThickness = 0;

                if (_mainAxisType == MainAxis.Z1)
                {
                    bladeThickness = BladeManager.Instance.Z1BladeInfoItem.BladeThickness;
                }
                else
                {
                    bladeThickness = BladeManager.Instance.Z2BladeInfoItem.BladeThickness;
                }

                CameraData resultImg = null;
                var sensitivity = _mainAxisType == MainAxis.Z1 ? Parameter.Z1Sensitivity : Parameter.Z2Sensitivity;
                if (_visionManager.KerCheck_ReturnImg(imge, highCCD.Id, _mainAxisType, currentPoint.X, currentPoint.Y, _bladeKerfCheckParameter, Parameter.Yoffset, sensitivity, bladeThickness,
                                                      null, null, null, null, null, out inspectResult, out resultImg))
                {
                    if (inspectResult == null)
                    {
                        LogService.LogShowString("识别失败，结果为空");
                        return false;
                    }
                }
                else
                {
                    inspectResult = null;
                    LogService.LogShowString("识别失败");
                    return false;
                }

                Application.Current.Dispatcher.Invoke(() =>
                {
                    CameraVisionViewModel.SetImage(resultImg);
                });

                double yOffset = inspectResult.Center;

                double currentYOffset = yOffset - cutLineBlade.KerfOffset;

                if (!CheckKerfResults(inspectResult, this._mainAxisType, inspectResult.Score))
                {
                    return false;
                }

                LogService.LogShowString($"【切割暂停】手动切痕识别本次偏移值：{currentYOffset:f5}");

                if (isNeedRefreshResult)
                {
                    double hairLineAdjustWarning = _sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustWarning;
                    double hairLineAdjustLimit = _sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustLimit;

                    if (Math.Abs(yOffset) >= hairLineAdjustWarning)
                    {
                        if (MessageBox.Show($"【切割暂停】累计补偿值:{yOffset:f5}大于基准线调准警告值{hairLineAdjustWarning:f5}！确认(继续)，取消(不补偿)", null, "补偿警告", MessageBoxButton.OKCancel, MessageBoxImage.Warning, MessageBoxResult.Cancel) != MessageBoxResult.OK)
                        {
                            return false;
                        }
                    }

                    if (Math.Abs(yOffset) >= hairLineAdjustLimit)
                    {
                        LogService.LogShowString($"【切割暂停】{_mainAxisType}补偿值累计达到基准线调准极限，无法进行补偿！");
                        return false;
                    }

                    if (_mainAxisType == MainAxis.Z1)
                    {
                        cutLineBlade.KerfOffset = yOffset * (-1);
                        cutLineBlade.IsKerfManualAdjust = true;
                    }
                    else
                    {
                        cutLineBlade.KerfOffset = yOffset;
                        cutLineBlade.IsKerfManualAdjust = true;
                    }

                    LogService.LogShowString($"【切割暂停】实施自动刀痕检测补偿值{yOffset:f5}");

                    //进行刀痕检测补偿后需重新下发下一道切割指令数据，将当前道切割指令标记标记为需清空数据
                    _sdcManager.ProcessEnter.SetClearCutDataSignal();
                }
                else
                {
                    LogService.LogShowString($"手动切痕识别偏移值：{yOffset:f5}，不进行基准线补偿，请点击F5进行基准线补偿");
                }

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
            finally
            {
                imge?.Dispose();
            }
        }

        /// <summary>
        /// 镭痕结果检测复判
        /// </summary>
        /// <param name="inspectResult">切痕检测结果</param>
        /// <param name="mainAxisType">所选轴</param>
        /// <param name="score">得分</param>
        /// <returns>判定结果</returns>
        private bool CheckLGKerfResults(KerfCheckResult inspectResult, MainAxis mainAxisType, double score)
        {
            var kerfParameter = LGKerfCheckParam.GetKerfCheckParameter(mainAxisType);

            string errorMsg = Parameter.KerfCheckMode == KerfCheckMode.Kerf_Target ? "基于Target" : "基于Kerf";
            double centerOffsetThreshold = Parameter.KerfCheckMode == KerfCheckMode.Kerf_Target ? LGKerfCheckParam.PermissionByTargget : LGKerfCheckParam.PermissionByKerf;

            if (Math.Abs(inspectResult.Center) > centerOffsetThreshold)
            {
                LogService.LogShowString($"【切割暂停】{mainAxisType}镭痕检测，中心偏移:{inspectResult.Center:f5}大于{errorMsg}中心偏移呼叫阈值:{centerOffsetThreshold:f5}!");
                return false;
            }

            if (score < kerfParameter.ScoreThreshold.Threshold)
            {
                LogService.LogShowString($"【切割暂停】{mainAxisType}镭痕检测，得分:{score} 小于得分阈值:{kerfParameter.ScoreThreshold.Threshold}!");
                return false;
            }

            if (inspectResult.MinWidthWithoutChipp > kerfParameter.MaxWidthThreshold.Threshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{mainAxisType}镭痕检测，无崩边宽度:{inspectResult.MinWidthWithoutChipp:f5}大于阈值:{kerfParameter.MaxWidthThreshold.Threshold:f5}!");
                return false;
            }

            if (inspectResult.MinWidthWithoutChipp < kerfParameter.MinWidthThreshold.Threshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{mainAxisType}镭痕检测，无崩边宽度:{inspectResult.MinWidthWithoutChipp:f5}小于阈值:{kerfParameter.MinWidthThreshold.Threshold:f5}!");
                return false;
            }

            if (inspectResult.MaxWidthWithChipp > kerfParameter.WidthChippingThreshold.Threshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{mainAxisType}镭痕检测，含崩边宽度:{inspectResult.MaxWidthWithChipp:f5}大于阈值:{kerfParameter.WidthChippingThreshold.Threshold:f5}!");
                return false;
            }

            if (inspectResult.CenterChippMaxDistance > kerfParameter.CenterChippingThreshold.Threshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{mainAxisType}镭痕检测，切痕到中心线距离:{inspectResult.CenterChippMaxDistance:f5}大于阈值:{kerfParameter.CenterChippingThreshold.Threshold:f5}!");
                return false;
            }

            if (inspectResult.ChippSizeHeight > kerfParameter.SizeChippingThreshold.Threshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{mainAxisType}镭痕检测，Chipping尺寸:{inspectResult.ChippSizeHeight:f5}大于阈值:{kerfParameter.SizeChippingThreshold.Threshold:f5}!");
                return false;
            }

            if (inspectResult.ChippMaxArea > kerfParameter.AreaChippingThreshold.Threshold)
            {
                LogService.LogDebugInfo($"【切割暂停】{mainAxisType}镭痕检测，Chipping面积:{inspectResult.ChippMaxArea:f5}大于阈值:{kerfParameter.AreaChippingThreshold.Threshold:f5}!");
                return false;
            }

            return true;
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
