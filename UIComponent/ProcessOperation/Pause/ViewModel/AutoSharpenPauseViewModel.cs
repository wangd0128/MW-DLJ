using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellFramework.Core.Interfaces;
using MwFramework.DFTComponent.Model;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Extension;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.BladeMaintenance.ViewModel;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using MXSDC2023.UIComponent.UIHelper;
using SemiconductorVisionAlgorithm.SemiOCR;
using Stylet;
using StyletIoC;
using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MXSDC2023.UIComponent.ProcessOperation.Pause.ViewModel
{
    /// <summary>
    /// 磨刀暂停校准
    /// </summary>
    public class AutoSharpenPauseViewModel : Screen, IPage, IInjectionAware
    {
        #region Fields

        /// <summary>
        /// 业务入口
        /// </summary>
        private SDCManager _sdcManager;

        /// <summary>
        /// 磨刀中界面UI参数
        /// </summary>
        private BladeSharpeningProgramStartViewModelParameter sharpeningParameter;

        /// <summary>
        /// 当前对应切割指令
        /// </summary>
        private CutLineCmdItem _cutLineCmdItem = null;


        /// <summary>
        /// 磨刀参数
        /// </summary>
        private BladeSharpenParameterItem _parameterItem;

        #endregion

        #region Porpertys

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

        /// <summary>
        /// 磨刀暂停校准 
        /// </summary>
        public string Name { get; set; } = "AutoSharpenPauseView";


        private MainAxis _mainAxisType;
        /// <summary>
        /// 当前主轴
        /// </summary>
        public MainAxis MainAxisType
        {
            get => _mainAxisType;
            set
            {
                _mainAxisType = value;
                SDCManager.Instance.CutHelper.AutoSharpenMainAxisType = value;
                NotifyOfPropertyChange(nameof(MainAxisType));
            }
        }

        private double _z1Height = 0;

        /// <summary>
        /// Z1磨刀刀高
        /// </summary>
        public double Z1Height
        {
            get => _z1Height;
            set
            {
                _z1Height = value;
                NotifyOfPropertyChange(nameof(Z1Height));
            }
        }

        private double _z2Height = 0;

        /// <summary>
        /// Z2磨刀刀高
        /// </summary>
        public double Z2Height
        {
            get => _z2Height;
            set
            {
                _z2Height = value;
                NotifyOfPropertyChange(nameof(Z2Height));
            }
        }


        private double _cutSpeed = 0;

        /// <summary>
        /// 磨刀速度
        /// </summary>
        public double CutSpeed
        {
            get => _cutSpeed;
            set
            {
                _cutSpeed = value;
                NotifyOfPropertyChange(nameof(CutSpeed));
            }
        }

        private int _Z1SharpenIndex = 0;

        /// <summary>
        /// z1磨刀进度
        /// </summary>
        public int Z1SharpenIndex
        {
            get => _Z1SharpenIndex;
            set
            {
                _Z1SharpenIndex = value;
                NotifyOfPropertyChange(nameof(Z1SharpenIndex));
            }
        }

        private double _Z1CutCount = 0;

        /// <summary>
        /// 磨刀总数
        /// </summary>
        public double Z1CutCount
        {
            get => _Z1CutCount;
            set
            {
                _Z1CutCount = value;
                NotifyOfPropertyChange(nameof(Z1CutCount));
            }
        }


        private int _Z2SharpenIndex = 0;

        /// <summary>
        /// z1磨刀进度
        /// </summary>
        public int Z2SharpenIndex
        {
            get => _Z2SharpenIndex;
            set
            {
                _Z2SharpenIndex = value;
                NotifyOfPropertyChange(nameof(Z2SharpenIndex));
            }
        }

        private double _Z2CutCount = 0;

        /// <summary>
        /// 磨刀总数
        /// </summary>
        public double Z2CutCount
        {
            get => _Z2CutCount;
            set
            {
                _Z2CutCount = value;
                NotifyOfPropertyChange(nameof(Z2CutCount));
            }
        }

        private double _Z1SharpenSurplus = 0;

        /// <summary>
        /// Z1磨刀台状态
        /// </summary>
        public double Z1SharpenSurplus
        {
            get => _Z1SharpenSurplus;
            set
            {
                _Z1SharpenSurplus = value;
                NotifyOfPropertyChange(nameof(Z1SharpenSurplus));
            }
        }

        private double _Z2SharpenSurplus = 0;

        /// <summary>
        /// Z2磨刀台状态
        /// </summary>
        public double Z2SharpenSurplus
        {
            get => _Z2SharpenSurplus;
            set
            {
                _Z2SharpenSurplus = value;
                NotifyOfPropertyChange(nameof(Z2SharpenSurplus));
            }
        }

        private double _z1BBDValue = 0;

        /// <summary>
        /// Z1BBD检测值
        /// </summary>
        public double Z1BBDValue
        {
            get => _z1BBDValue;
            set
            {
                _z1BBDValue = value;
                NotifyOfPropertyChange(nameof(Z1BBDValue));
            }
        }

        private double _z2BBDValue = 0;

        /// <summary>
        /// Z2BBD检测值
        /// </summary>
        public double Z2BBDValue
        {
            get => _z2BBDValue; set
            {
                _z2BBDValue = value;
                NotifyOfPropertyChange(nameof(Z2BBDValue));
            }
        }

        private double _dirLight;

        /// <summary>
        /// 直光
        /// </summary>
        public double DirLight
        {
            get => _dirLight;
            set
            {
                _dirLight = value;
                NotifyOfPropertyChange(nameof(DirLight));
            }
        }

        private double _oblLight;

        /// <summary>
        /// 斜光光
        /// </summary>
        public double OblLight
        {
            get => _oblLight;
            set
            {
                _oblLight = value;
                NotifyOfPropertyChange(nameof(OblLight));
            }
        }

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
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public AutoSharpenPauseViewModel()
        {
            _sdcManager = SDCManager.Instance;
        }
        #endregion

        #region Public Function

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
                CameraVision.focusType = FocusType.AutoSharpen;
            }
        }

         /// <summary>
         /// 继续切割
         /// </summary>
         /// <param name="sender">ui对象</param>
         /// <param name="e">参数</param>
        public async void BtnContinue(object sender, RoutedEventArgs e)
        {
            await Task.Run(() =>
            {
                try
                {
                    PageEnable = false;
                    var cutLineCmdItem = SDCManager.Instance.CutHelper.AutoSharpenCutCmdData[SDCManager.Instance.CutHelper.AutoSharpenCutCmdDataIndex];
                    if(SDCManager.Instance.CutHelper.AutoSharpenCutCmdDataIndex < SDCManager.Instance.CutHelper.AutoSharpenCutCmdData.Count - 1)
                    {
                        var next = SDCManager.Instance.CutHelper.AutoSharpenCutCmdData[SDCManager.Instance.CutHelper.AutoSharpenCutCmdDataIndex + 1];
                        if (next.Z1Info.Enable && !DeviceManager.Instance.PLCControler.IsZ1SubCTFixed((int)ParameterManager.Instance.Parameter.UserDefine.Item.VacuumCheckTime))
                        {
                            throw new Exception("Z1磨刀板真空打开异常");
                        }
                        if (next.Z2Info.Enable && !DeviceManager.Instance.PLCControler.IsZ2SubCTFixed((int)ParameterManager.Instance.Parameter.UserDefine.Item.VacuumCheckTime))
                        {
                            throw new Exception("Z1磨刀板真空打开异常");
                        }
                    }

                    if (!_sdcManager.ProcessEnter.Continue())
                    {
                        return;
                    }

                    if (_sdcManager.ProcessData.OperationType == ProcessOpType.SingleCut)
                    {
                        RouterHelper.Jump(RouterHelper.CutStatus);
                    }
                    else if (_sdcManager.ProcessData.OperationType == ProcessOpType.ManualCut)
                    {
                        RouterHelper.Jump(RouterHelper.CutStatus);
                    }
                    else
                    {
                        //跳转至全自动运行界面
                        RouterHelper.Jump(RouterHelper.AutoCutStart);
                    }

                    _sdcManager.ProcessData.LogPauseTime(false);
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
        /// 停止磨刀并退出该界面
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">参数</param>
        public void BtnStop(object sender, RoutedEventArgs e)
        {
            try
            {
                _sdcManager.ProcessEnter.Stop();
                RouterHelper.GoBack();
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }


        /// <summary>
        /// 切换轴
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnExchangeAxisClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var cutLineCmdItem = SDCManager.Instance.CutHelper.AutoSharpenCutCmdData[SDCManager.Instance.CutHelper.AutoSharpenCutCmdDataIndex];
                if (_sdcManager.ProcessData.CutMethod != CutMethod.Z1 && _sdcManager.ProcessData.CutMethod != CutMethod.Z2
                    && cutLineCmdItem.Z1Info.Enable && cutLineCmdItem.Z2Info.Enable)
                {
                    MainAxisType = MainAxisType == MainAxis.Z1 ? MainAxis.Z2 : MainAxis.Z1;
                    await MoveCurrentCutLinePos(MainAxisType);
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }
        /// <summary>
        /// 终止操作
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnAbortOPClick(object sender, RoutedEventArgs e)
        {
            try
            {
                RouterHelper.Jump(RouterHelper.AbortFullAuto, RouterHelper.AutoSharpenPause);
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 跳转磨刀板切割界面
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
            RouterHelper.Jump(RouterHelper.SharpenTableReplace, Name);
        }

        /// <summary>
        /// 基准线校准
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnBaseLineAlign()
        {

            if (_cutLineCmdItem is null)
            {
                LogService.LogShowString($"【切割暂停】请将位置移动到对应{MainAxisType}切割位置下！");
                return;
            }

            try
            {
                double currentX = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X));
                double currentY = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1));
                CutLineBladeData cutLineBlade = null;
                if (MainAxisType == MainAxis.Z1)
                {
                    cutLineBlade = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z1Info;
                }
                else
                {
                    cutLineBlade = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex].Z2Info;
                }

                Point currentRulerPoint = new Point(currentX, currentY);
                Point currentRealPoint = Algorithm.Instance.GetRealByRuler(_sdcManager.DeviceManager.Camera_Hight.Id, currentRulerPoint);
                var visionY = GetVisionY(MainAxisType);
                double yOffset = currentRealPoint.Y - visionY;
                var _parameter = _sdcManager.ParamterManager.Parameter;
                var chStep = SDCManager.Instance.CutHelper.AutoSharpenMainAxisType == MainAxis.Z1 ?
                  _parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(_parameter.RecipeInfoItem.Sub_CTPitch_Z1))//_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Sub_CTPitch_Z1
                  : _parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(_parameter.RecipeInfoItem.Sub_CTPitch_Z2));// _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Sub_CTPitch_Z2;

                if (Math.Abs(yOffset) >= chStep)
                {
                    LogService.LogShowString($"【自动磨刀暂停】切割位置：{visionY:f5}和当前位置：{currentRealPoint.Y:f5}距离大于{_sdcManager.ProcessData.CurrentChannel}下的一个步进{chStep}，无法补偿！");
                    return;
                }

                if (Math.Abs(yOffset) < _sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustWarning)
                {
                    LogService.LogShowString($"【自动磨刀暂停】当前累计补偿值为{yOffset:f5},小于警告值，直接补偿");
                }
                else
                {
                    if (Math.Abs(yOffset) < _sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustLimit)
                    {
                        var res = IoC.Get<IProjectManager>().CheckSecurityPassword($"【自动磨刀暂停】基准线校正,补偿值:{yOffset:f5}!", true);
                        if (!res.HasValue)
                        {
                            return;
                        }

                        if (!res.Value)
                        {
                            LogService.LogShowString("密码输入错误");
                            return;
                        }
                    }
                    else
                    {
                        CustomMessageBox.Show($"【自动磨刀暂停】基准线调准，{MainAxisType}累计补偿值：{yOffset:f5}达到极限！无法进行补偿");
                       // LogService.LogShowString($"【自动磨刀暂停】基准线调准，{MainAxisType}累计补偿值：{yOffset:f5}达到极限！无法进行补偿");
                        return;
                    }
                }
                
                if (MainAxisType == MainAxis.Z1)
                {
                    cutLineBlade.IsKerfManualAdjust = true;
                    cutLineBlade.KerfOffset = -yOffset;
                }
                else
                {
                    cutLineBlade.IsKerfManualAdjust = true;
                    cutLineBlade.KerfOffset = yOffset;
                }
                //手动应用当切割补偿, 磨刀补偿在磨刀流程中
                _sdcManager.CutHelper.UpdateCutCmdPos(_sdcManager.CutHelper.CmdIndex + 1,
                    _sdcManager.CutHelper.CutCmdData, _sdcManager.CutHelper.CutPosData.GetCHCutlineData(_sdcManager.ProcessData.CurrentChannel).Cutlines, MainAxisType == Models.EnumType.MainAxis.Z1 ? Models.EnumType.CutMethod.Z1 : Models.EnumType.CutMethod.Z2);

                LogService.LogShowString($"【自动磨刀暂停】基准线调准，第{_sdcManager.CutHelper.CmdIndex + 1}切割道{MainAxisType}设定补偿值：{cutLineBlade.KerfOffset:f5}");

                //进行基准线校准后需重新下发下一道切割指令数据，将当前道切割指令标记标记为需清空数据
                _sdcManager.ProcessEnter.SetClearCutDataSignal();

                //if (_sdcManager.ParamterManager.Parameter.UserDefine.Item.AdjustAfterKerf)
                //{
                //    _sdcManager.CutHelper.SetLastKerfEnable(_processTempData.CurrentChannel);
                //}
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        public void UpdateCutCmdPos()
        {

        }

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            if (args.Length >= 2 && args[1] is bool && ((bool)args[1]))
            {
                var ProcessData = _sdcManager.ProcessData;

                SDCManager.Instance.CutHelper.SetSubCTStartPos();
                var cutLineCmdItem = SDCManager.Instance.CutHelper.AutoSharpenCutCmdData[SDCManager.Instance.CutHelper.AutoSharpenCutCmdDataIndex];

                ParameterManager.Instance.CalcSharpenSurplus();
                Z1Height = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Sub_CTBladeHigh_Z1));
                Z2Height = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Sub_CTBladeHigh_Z2));
                if (cutLineCmdItem.Z1Info.Enable)
                {
                    CutSpeed = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Z1SubTCSharpenSpeed));
                }
                else
                {
                    CutSpeed = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Z2SubTCSharpenSpeed));
                }
                Z1BBDValue = _sdcManager.DeviceManager.BBDControler.Sensor1State.SensorValue / 100.0;
                Z2BBDValue = _sdcManager.DeviceManager.BBDControler.Sensor2State.SensorValue / 100.0;

                //Z1CutCount = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Sub_CTLinesCutting_Z1;
                //Z2CutCount = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Sub_CTLinesCutting_Z2;

                var index = cutLineCmdItem.IsFinished ? (SDCManager.Instance.CutHelper.AutoSharpenCutCmdDataIndex + 1) : SDCManager.Instance.CutHelper.AutoSharpenCutCmdDataIndex;

                if (cutLineCmdItem.Z1Info.Enable)
                {
                    Z1CutCount = SDCManager.Instance.CutHelper.AutoSharpenCutCmdData.Count(p => p.Z1Info.Enable);
                    Z1SharpenIndex = index <= (int)Z1CutCount ? index : (int)Z1CutCount;
                    Z1CutCount += SDCManager.Instance.CutHelper.Z1DressLines;
                    Z1SharpenIndex += SDCManager.Instance.CutHelper.Z1DressLines;
                }
                else
                {
                    Z1CutCount = 0;
                    Z1SharpenIndex = 0;
                }

                if (cutLineCmdItem.Z2Info.Enable)
                {
                    Z2CutCount = SDCManager.Instance.CutHelper.AutoSharpenCutCmdData.Count(p => p.Z2Info.Enable);
                    Z2SharpenIndex = index <= (int)Z2CutCount ? index : (int)Z2CutCount;
                    Z2CutCount += SDCManager.Instance.CutHelper.Z2DressLines;
                    Z2SharpenIndex += SDCManager.Instance.CutHelper.Z2DressLines;
                }
                else
                {
                    Z2CutCount = 0;
                    Z2SharpenIndex = 0;
                }
                Z1SharpenSurplus = _sdcManager.ParamterManager.Parameter.EquipmentParameter.SubCTEQParameter.Z1SharpenSurplus;
                Z2SharpenSurplus = _sdcManager.ParamterManager.Parameter.EquipmentParameter.SubCTEQParameter.Z2SharpenSurplus;
                //BaseLineHelper.Initial(CameraVision);



                if (cutLineCmdItem.Z1Info.Enable)
                {
                    MainAxisType = MainAxis.Z1;
                }
                else
                {
                    MainAxisType = MainAxis.Z2;
                }
                MoveCurrentCutLinePos(MainAxisType);
            }
        }

        /// <summary>
        /// 页面加载
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void LoadView(object sender, RoutedEventArgs e)
        {
            var hardwareDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
            CameraVision.Device = hardwareDevice;
            CameraVision.IsInRecipe = false;
            CameraVision.focusType = FocusType.AutoSharpen;
            BaseLineHelper.Initial(this.CameraVision, true);
            Register();

            RouterHelper.FootVM.NoShowToolBox();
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
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        /// <summary>
        /// 光量
        /// </summary>
        public void LightAdjustmentCmd()
        {
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, FocusType.AutoSharpen);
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

            RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVision.Device, false, FocusType.AutoSharpen);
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
        /// 基准线放大
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void IncreaseBaseLineStart(object sender, MouseButtonEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.IncreaseBaseLineWidth();
        }
        #endregion

        #region Private Function

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            /*切割中数据事件暂不订阅,暂停界面不需要切割中的数据刷新,从磨刀中界面传递进来即可*/
            _sdcManager.DeviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
            _sdcManager.DeviceManager.BBDControler.LightValueChange += BBDControler_LightValueChange;
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            _sdcManager.DeviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
        }


        /// <summary>
        /// 接受BBD检测光亮值
        /// </summary>
        /// <param name="isZ1">Z1/Z2</param>
        /// <param name="value">光亮值</param>
        private void BBDControler_LightValueChange(bool isZ1, int value)
        {
            if (!IsActive)
            {
                return;
            }

            if (isZ1)
            {
                Z1BBDValue = value / 100.0;
            }
            else
            {
                Z2BBDValue = value / 100.0;
            }
        }

        private async Task MoveCurrentCutLinePos(MainAxis mainAxis)
        {
            await TaskHelper.TaskRunWithoutToken("AutoSharpen_MoveCurrentCutLinePos", () =>
            {
                try
                {
                    PageEnable = false;
                    var count = SDCManager.Instance.CutHelper.AutoSharpenCutCmdData?.Count ?? 0;
                    var index = SDCManager.Instance.CutHelper.AutoSharpenCutCmdDataIndex;
                    if (index >= 0 && index < count)
                    {
                        //var yAxis = mainAxis == MainAxis.Z1 ? AxisName.Axis_Y_1 : AxisName.Axis_Y_2;
                        //DeviceManager.Instance.GetAxisByName(AxisName.Axis_X).WaitPosition(60 * 1000);
                        //DeviceManager.Instance.GetAxisByName(yAxis).WaitPosition(60 * 1000);
                       // IoC.Get<SemiMotion>().MoveToCameraFocusPos(DeviceManager.Instance.Camera_Hight.Id, true);
                        _cutLineCmdItem = SDCManager.Instance.CutHelper.AutoSharpenCutCmdData[SDCManager.Instance.CutHelper.AutoSharpenCutCmdDataIndex];
                        //移动到Kerf检查位置 todo:此方法有问题(行业平台中 未将对象引用到实例)，暂时增加轴绝对移动，待解决后再验证
                        //_sdcManager.ProcessEnter.MoveToKerfPosition(cutLineItem);
                        SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(_sdcManager.DeviceManager.Camera_Hight.Id, FocusType.AutoSharpen);
                        float midX = 0;
                        if (mainAxis == MainAxis.Z1)
                        { 
                            midX = (_cutLineCmdItem.Z1Info.MoveStartX + _cutLineCmdItem.Z1Info.MoveStopX) / 2; 
                        }
                        else
                        {
                            midX = (_cutLineCmdItem.Z2Info.MoveStartX + _cutLineCmdItem.Z2Info.MoveStopX) / 2;
                        }
                        IoC.Get<SafeAxisMotion>().SafeAbsoluteMove(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X), midX - _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1, false);
                        var visionY = GetVisionY(mainAxis);
                        IoC.Get<SafeAxisMotion>().SafeAbsoluteMove(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1), visionY, false);
                        DeviceManager.Instance.GetAxisByName(AxisName.Axis_X).WaitPosition(60 * 1000);
                        DeviceManager.Instance.GetAxisByName(AxisName.Axis_Y_1).WaitPosition(60 * 1000);
                    }
                  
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


        private double GetVisionY(MainAxis mainAxis)
        {
            _cutLineCmdItem = _cutLineCmdItem ?? SDCManager.Instance.CutHelper.AutoSharpenCutCmdData[SDCManager.Instance.CutHelper.AutoSharpenCutCmdDataIndex];
            return mainAxis == MainAxis.Z1 ? (_cutLineCmdItem.Z1Info.Y - _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY1) :
                (_sdcManager.ParamterManager.Parameter.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - _cutLineCmdItem.Z2Info.Y + _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY2);
        }
        #endregion

        #region Destruct Function

        #endregion

    }
}
