using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using MaxwellControl.Language;
using MaxwellControl.Tools;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.AlarmManager;
using MwFramework.Device;
using MwFramework.ManagerService;
using MwFramework.Procedure;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.UIHelper;
using Stylet;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.Primitives;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 磨刀动作视图模型
    /// </summary>
    public class BladeSharpeningProgramMaintanceViewModel : Screen, IPage, IHandle<RefreshBladeHeightEventArgs>
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private string _selectID;
        private CutDirection? _currentCutDirection = null;
        private double _oDiameter;

        /// <summary>
        /// 界面二次判断辅助处理信号量
        /// </summary>
        private AutoResetEventEx<bool> _waitForSecondConfirm = new AutoResetEventEx<bool>(false);

        /// <summary>
        /// 硬件对象
        /// </summary>
        private DeviceManager _deviceManager = null;

        /// <summary>
        /// 刀片信息管理
        /// </summary>
        private BladeManager _bladeManager = null;

        /// <summary>
        /// 业务入口
        /// </summary>
        private SDCManager _sdcManager = null;

        private Point? _startSharpenPoint = null;

        /// <summary>
        /// 是否进行theta
        /// </summary>
        private bool _isThetaAdjusted = false;

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator _eventAggregator;

        /// <summary>
        /// 手动磨刀辅助类
        /// </summary>
        private ManualSharpenDataHelper _manualSharpenDataHelper;

        /// <summary>
        /// 参数阈值
        /// </summary>
        private ParamThresholdSettingItem _thresholdSettingParam;

        #endregion

        #region Porpertys

        /// <summary>
        /// 磨刀程式
        /// </summary>
        public string Name { get; set; } = "BladeSharpeningProgramMaintance";

        /// <summary>
        /// 切割方向
        /// </summary>
        public CutDirection? CurrentCutDirection
        {
            get => _currentCutDirection;
            set
            {
                _currentCutDirection = value;
                OnPropertyChanged(nameof(CurrentCutDirection));
            }
        }
        /// <summary>
        /// 参数辅助
        /// </summary>
        public ParameterHelper ParameterHelper { get; set; } = new ParameterHelper();

        private BladeSharpenParameterItem _param;

        /// <summary>
        /// 磨刀参数（UI参数）
        /// </summary>
        public BladeSharpenParameterItem Param
        {
            get
            {
                return _param;
            }

            set
            {
                _param = value;
                OnPropertyChanged(nameof(Param));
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

        /// <summary>
        /// 参数阈值
        /// </summary>
        public ParamThresholdSettingItem ThresholdSettingParam
        {
            get => _thresholdSettingParam;
            set
            {
                _thresholdSettingParam = value;
                OnPropertyChanged(nameof(ThresholdSettingParam));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="eventAggregator">事件聚合器</param>
        /// <param name="manualSharpenDataHelper">手动磨刀辅助类</param>
        public BladeSharpeningProgramMaintanceViewModel(IEventAggregator eventAggregator, ManualSharpenDataHelper manualSharpenDataHelper)
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _deviceManager = DeviceManager.Instance;
            _bladeManager = BladeManager.Instance;
            _sdcManager = SDCManager.Instance;
            _eventAggregator = eventAggregator;
            _manualSharpenDataHelper = manualSharpenDataHelper;
        }

        #endregion

        #region Public Function
        #region 页面跳转

        /// <summary>
        /// 手动对准
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">路由参数</param>
        public void ManualAngleAdjustCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.UnidirectAlign, RouterHelper.SharpenFormula, this._selectID);
        }

        /// <summary>
        /// 返回
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">路由参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            _waitForSecondConfirm.Set(false);
            LogService.LogShowString("设备运转正常", false);
            _waitForSecondConfirm.Reset();
            RouterHelper.Jump(RouterHelper.SharpenFormulaList);

            _sdcManager.ProcessEnter.ProcessStateChanged -= ProcessStateChanged;

            _sdcManager.ProcessEnter.StepSolverStateChanged -= ProcessEnter_FullProcessStateChanged;

            _eventAggregator.Unsubscribe(this);
            ViewStateTransferHelper.IsDressOperate = false;
        }

        #endregion

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            try
            {
                _startSharpenPoint = null;

                _isThetaAdjusted = false;

                if (args != null && args.Length > 0)
                {
                    this._selectID = args[0].ToString();

                    if (args.Length > 1 && args[1] is Point point)
                    {
                        _startSharpenPoint = point;
                    }

                    if (args.Length > 2 && args[2] is bool isThetaAdjusted)
                    {
                        _isThetaAdjusted = isThetaAdjusted;

                        IAxis axisTh = _deviceManager.GetAxisByName(AxisName.Axis_Theta);

                        double thetaAngle = _deviceManager.AxisMotion.GetAxisCurrentPos(axisTh);

                        var processTempData = SDCManager.Instance.ProcessData;

                        ChannelInfoItem channelInfoItem = _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(w => w.WaferChannel == processTempData.UIShowChannel);

                        if (channelInfoItem != null)
                        {
                            channelInfoItem.AngleOffset = thetaAngle - channelInfoItem.Angle;
                        }

                        var paramList = IoC.Get<IParameterManager>() as IParamList;
                        paramList.Write(_sdcManager.ParamterManager.Parameter.WaferInfoItem);
                        _sdcManager.ParamterManager.Parameter.UpdateRecipeParameter(_sdcManager.ParamterManager.Parameter.WaferInfoItem);
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        protected override void OnViewLoaded()
        {
            Param = _sdcParameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == this._selectID).Clone() as BladeSharpenParameterItem;
            ThresholdSettingParam = _sdcParameter.ParamThresholdSettingParam.Item;
            //进入程式页面，切割方向默认为空
            CurrentCutDirection = null;
            ODiameter = _sdcParameter.RecipeInfoItem.ODiameter;

            RouterHelper.FootVM.NoShowToolBox();

            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);
            ViewStateTransferHelper.IsDressOperate = true;
            base.OnViewLoaded();
        }

        /// <summary>
        /// 参数保存事件
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">路由参数</param>
        public void BtnSave(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!DeviceManager.Instance.PLCControler.IsPlcConnected)
                {
                    throw new Exception("PLC断开连接，无法保存！");
                }
                _sdcParameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == this._selectID).UpdatePartParameter(_param);
                this._sdcParameter.BladeSharpenParameter.Write();
                ParameterHelper.RaiseValueAccept();

                _sdcParameter.UpdateParameter(_sdcParameter.BladeSharpenParameter);
                LogService.LogInfoProcess($"DMW,磨刀参数,OK");

                SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(DeviceManager.Instance.Camera_Hight.Id, FocusType.Sharpen, false, false);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 清除切割速度、数量设置
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">路由参数</param>
        public void BtnClear(object sender, RoutedEventArgs e)
        {
            try
            {
                Param.GetSharpenSections().ForEach(r =>
                {
                    r.Lines = 0;
                    r.Speed = 0;
                });
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 向后切
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">路由参数</param>
        public void BtnCutBackward(object sender, RoutedEventArgs e)
        {
            try
            {
                CurrentCutDirection = CutDirection.Rear;
                /*产品要求切割方向直接生效，不需要保存，此处直接写入应用缓存*/
                var applyParam = (BladeSharpenParameterItem)_sdcParameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == this._selectID);
                applyParam.CutDirection = CutDirection.Rear;
                LogService.LogDebugInfo($"手动磨刀切割方向选择:{applyParam.CutDirection}");
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 向前磨刀
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">路由参数</param>
        public void BtnCutForward(object sender, RoutedEventArgs e)
        {
            try
            {
                CurrentCutDirection = CutDirection.Front;
                /*产品要求切割方向直接生效，不需要保存，此处直接写入应用缓存*/
                var applyParam = (BladeSharpenParameterItem)_sdcParameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == this._selectID);
                applyParam.CutDirection = CutDirection.Front;
                LogService.LogDebugInfo($"手动磨刀切割方向选择:{applyParam.CutDirection}");
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 厚度测量
        /// </summary>
        public void ThicknessMeasureAction()
        {
            HardwareDevice device = DeviceManager.Instance.GetLowHighDeviceGroup(false);
            ViewStateTransferHelper.IsThicknessMeasureInBlade = true;
            RouterHelper.Jump(RouterHelper.SemiThicknessMeasure, device, Param.CoatThickness + Param.SharpenThickness, true);
        }

        #endregion

        #region Private Function
        private bool _isStart = false;

        /// <summary>
        /// 开始磨刀
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">路由参数</param>
        public void BtnStart(object sender, RoutedEventArgs e)
        {
            //if (_isStart)
            //{
            //    return;
            //}

            if (_isStart)
            {
                if (_waitForSecondConfirm.IsAlive)
                {
                    if (!_waitForSecondConfirm.WaitOne(0, out _))
                    {
                        //此时认为流程处于二次处理确认过程中
                        _waitForSecondConfirm.Set(true);

                        return;
                    }
                }
                else
                {
                    return;
                }
            }

            
            try
            {
                TaskHelper.TaskRunWithoutToken("SharpenStart",() =>
                {
                    _isStart = true;
                    _waitForSecondConfirm.Reset();

                    if (CurrentCutDirection is null)
                    {
                        LogService.LogShowString("当前未选择 “切割方向” ，请点击下方 “F5/F10” 选择切割方向后重试。");
                        return;
                    }
                    if (_startSharpenPoint == null)
                    {
                        LogService.LogShowString("当前未定位 “切割道位置” ，请点击下方 “F4” 选择切割位置后重试。");
                        return;
                    }


                    if (!_sdcManager.MotionBaseCheck.Check())
                    {
                        return;
                    }

                    double bladeLimit = 0;
                    var applyParam = _sdcParameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == this._selectID);

                    applyParam.CutDirection = CurrentCutDirection.Value;
                    // 获取台盘中心作为手动磨刀起始点
                    _startSharpenPoint = new Point(Algorithm.Instance.GetPlateRotateCenterRealPos().X - applyParam.XLength / 2, _startSharpenPoint.Value.Y);

                    if (applyParam.BladeSharpenMainAxis == MainAxis.Z1)
                    {
                        bladeLimit = applyParam.CoatThickness + applyParam.SharpenThickness + _sdcParameter.BladeSetupParameter.SetupParameter.ClearanceBetweenFlangeAndSurface - applyParam.BladeUpZ1Value;
                    }
                    else
                    {
                        bladeLimit = applyParam.CoatThickness + applyParam.SharpenThickness + _sdcParameter.BladeSetupParameter.SetupParameter.ClearanceBetweenFlangeAndSurface - applyParam.BladeUpZ2Value;
                    }

                    if (!_bladeManager.CanBladeAxisUse(applyParam.BladeSharpenMainAxis, bladeLimit))
                    {
                        return;
                    }

                    if (!_deviceManager.PLCControler.IsCutSafeState(true))
                    {
                        LogService.LogShowString("切割安全门打开，请关闭后重试!");
                        return;
                    }

                    if (_sdcManager.ProcessEnter.State != ProcessState.Stop)
                    {
                        LogService.LogShowString("流程未结束，请勿重新启动");
                        return;
                    }
                    var sections = applyParam.GetSharpenSections().Where(x => x.Speed > 0 && x.Lines > 0).ToList();
                    if (!sections.Any())
                    {
                        LogService.LogShowString("无有效磨刀数据，至少有一条数据速度和行数都大于0!");
                        return;
                    }
                    if (!Check(_startSharpenPoint, applyParam))
                    {
                        return;
                    }


                  

                    LogService.LogDebugInfo($"磨刀起始位置X：{_startSharpenPoint.Value.X:F5},Y：{_startSharpenPoint.Value.Y:F5}");
                    _sdcManager.ProcessData.SetProcessChannel(_sdcManager.ProcessData.UIShowChannel);
                    if (_sdcManager.ProcessEnter.StartSharpen(applyParam.BladeSharpenMainAxis, CurrentCutDirection.Value, _startSharpenPoint.Value, applyParam))
                    {
                        //磨刀流程正常开启后 挂接流程状态监控
                        _sdcManager.ProcessEnter.ProcessStateChanged -= ProcessStateChanged;
                        _sdcManager.ProcessEnter.ProcessStateChanged += ProcessStateChanged;

                        _sdcManager.ProcessEnter.StepSolverStateChanged -= ProcessEnter_FullProcessStateChanged;
                        _sdcManager.ProcessEnter.StepSolverStateChanged += ProcessEnter_FullProcessStateChanged;

                        RouterHelper.Jump(RouterHelper.SharpenStart, applyParam);
                    }
                }, () =>
                {
                    _isStart = false;
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 切割中数据
        /// </summary>
        /// <param name="refreshCuttingDataEventArgs">数据</param>
        public void Handle(RefreshBladeHeightEventArgs refreshCuttingDataEventArgs)
        {
            _manualSharpenDataHelper.BladeSharpeningProgramStartViewModelParameter.Z1Height = refreshCuttingDataEventArgs.Z1BladeHeight;
            _manualSharpenDataHelper.BladeSharpeningProgramStartViewModelParameter.Z2Height = refreshCuttingDataEventArgs.Z2BladeHeight;
            _manualSharpenDataHelper.BladeSharpeningProgramStartViewModelParameter.CutSpeed = refreshCuttingDataEventArgs.CutSpeed;

            /*磨刀都是单刀,切割前Z1Z2切割数量都会清除*/
            _manualSharpenDataHelper.BladeSharpeningProgramStartViewModelParameter.CutIndex = refreshCuttingDataEventArgs.Z1Index != 0 ? refreshCuttingDataEventArgs.Z1Index : refreshCuttingDataEventArgs.Z2Index;
            _manualSharpenDataHelper.BladeSharpeningProgramStartViewModelParameter.CutCount = refreshCuttingDataEventArgs.CutCount;
        }

        /// <summary>
        /// 手动磨刀运行前Check
        /// </summary>
        /// <param name="selectPoint">选择磨刀位置</param>
        /// <param name="item">磨刀item</param>
        /// <returns>满足运行条件？</returns>
        private bool Check(Point? selectPoint, BladeSharpenParameterItem item)
        {
            if (!selectPoint.HasValue)
            {
                LogService.LogDebugInfo("未确认手动磨刀位置,请先在对准界面确认磨刀位置!");
                return false;
            }

            var checkResult = true;
            Point waferCenter_Real = Algorithm.Instance.GetPlateRotateCenterRealPos();

            /*限制范围为圆的外切正方形*/
            var radius = _sdcParameter.RecipeInfoItem.ODiameter / 2.0;
            var minX = waferCenter_Real.X - radius;
            var maxX = waferCenter_Real.X + radius;
            var minY = waferCenter_Real.Y - radius;
            var maxY = waferCenter_Real.Y + radius;

            /*手动磨刀范围*/
            int totalSection = 0;

            foreach (var sharpenData in item.GetSharpenSections())
            {
                totalSection += sharpenData.Lines;
            }

            int linesCount = Math.Min(item.BladeSharpenCount, totalSection) - 1;

            var startX = selectPoint.Value.X;
            var endX = selectPoint.Value.X + item.XLength;
            var startY = selectPoint.Value.Y;
            var endY = CurrentCutDirection == CutDirection.Front ? selectPoint.Value.Y + item.Step * linesCount : selectPoint.Value.Y - item.Step * linesCount;

            /*手动磨刀范围值卡控*/
            checkResult &= RangeCheck(startX, minX, maxX, "手动磨刀起始X位置超限", !checkResult);
            checkResult &= RangeCheck(endX, minX, maxX, "手动磨刀结束X位置超限", !checkResult);
            checkResult &= RangeCheck(startY, minY, maxY, "手动磨刀起始Y位置超限", !checkResult);
            checkResult &= RangeCheck(endY, minY, maxY, "手动磨刀结束Y位置超限", !checkResult);


            if (!IsProcessEnableAfterSTChangeCheck())
            {
                return false;
            }

            if (item.BladeSharpenMainAxis == MainAxis.Z1)
            {
                if (_sdcParameter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedBaseLine)
                {
                    if (!SecondConfirm("Z1换刀后未进行基准线校准,是否确认强制切割!"))
                    {
                        return false;
                    }
                    else
                    {
                        LogService.LogDebugInfo("Z1换刀后未进行基准线校准,人工判定强制切割!");
                    }
                }
            }
            else if (item.BladeSharpenMainAxis == MainAxis.Z2)
            {
                if (_sdcParameter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedBaseLine)
                {
                    if (!SecondConfirm("Z2换刀后未进行基准线校准,是否确认强制切割!"))
                    {
                        return false;
                    }
                    else
                    {
                        LogService.LogDebugInfo("Z2换刀后未进行基准线校准,人工判定强制切割!");
                    }
                }
            }

            return checkResult;
        }

        /// <summary>
        /// 检测输入值是否在限制范围内
        /// </summary>
        /// <param name="checkValue">检测值</param>
        /// <param name="lowerLimit">范围下限</param>
        /// <param name="upperLimit">范围上限</param>
        /// <param name="tip">超限提示</param>
        /// <param name="isJumpCheck">连续检测时,中途存在失败,后续不再进行Check</param>
        /// <returns>true:未超限 false:超限</returns>
        private bool RangeCheck(double checkValue, double lowerLimit, double upperLimit, string tip, bool isJumpCheck)
        {
            if (isJumpCheck)
            {
                return false;
            }

            var checkResult = checkValue <= upperLimit && checkValue >= lowerLimit;
            if (!checkResult)
            {
                LogService.LogShowString($"{tip}:{checkValue:f5},极限位置:{lowerLimit:f5},{upperLimit:f5},无法磨刀!");
            }

            return checkResult;
        }

        /// <summary>
        /// 流程节点通知
        /// </summary>
        private void ProcessStateChanged(ProcedureState newState, ProcedureState oldState)
        {
            if (newState == ProcedureState.Finished)
            {
                if (RouterHelper.GetSelectedPageName() != RouterHelper.SharpenFormula)
                {
                    RouterHelper.Jump(RouterHelper.SharpenFormula, _selectID);
                }
            }
        }

        private void ProcessEnter_FullProcessStateChanged(ProcessState obj)
        {
            if (obj == ProcessState.Pause)
            {
                //设备只要存在报警未处理则无法进行暂停继续流程动作
                var alarmManager = IoC.Get<IAlarmManager>();

                var applyParam = _sdcParameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == _selectID);

                if (!_sdcManager.DeviceManager.PLCControler.IsAlarm() && alarmManager.UnresolvedAlarms.Count <= 0)
                {
                    CutLineItem cutLineItem = null;
                    CutLineCmdItem cutLineCmdItem = null;

                    int id = -1;

                    if (_sdcManager.CutHelper.CmdIndex >= 0 || _sdcManager.CutHelper.CmdIndex < _sdcManager.CutHelper.CutCmdData.Count)
                    {
                        cutLineCmdItem = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];

                        if (applyParam.BladeSharpenMainAxis == MainAxis.Z1)
                        {
                            id = cutLineCmdItem.Z1Info.Id;
                            cutLineItem = _sdcManager.CutHelper.CutPosData.GetCHCutlineData(_sdcManager.ProcessData.CurrentChannel).SharpenData[id];
                        }
                        else
                        {
                            id = cutLineCmdItem.Z2Info.Id;
                            cutLineItem = _sdcManager.CutHelper.CutPosData.GetCHCutlineData(_sdcManager.ProcessData.CurrentChannel).SharpenData[id];
                        }
                    }
                    else
                    {
                        LogService.LogShowString($"当前为开始磨刀或者不是有效刀，CutInIndex={_sdcManager.CutHelper.CmdIndex}");
                    }

                    //跳转到磨刀暂停界面
                    RouterHelper.Jump(RouterHelper.SharpenPause, cutLineItem, applyParam, cutLineCmdItem);
                }
            }
        }


        /// <summary>
        /// 加工盘破真空后相关操作是否执行过
        /// </summary>
        /// <returns>
        /// true : 允许加工
        /// <br/>
        /// false: 禁止加工
        /// </returns>
        private bool IsProcessEnableAfterSTChangeCheck()
        {
            RecipeInfoItem recipeInfoItem = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;

            bool isNeedStageFocus = SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.IsNeedStageFocus;
            bool isNeedSensorSetupZ1 = SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.Z1SetupInformation.IsNeedSensorSetup;
            bool isNeedSensorSetupZ2 = SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.Z2SetupInformation.IsNeedSensorSetup;

            if (isNeedStageFocus || isNeedSensorSetupZ1 || isNeedSensorSetupZ2)
            {
                StringBuilder showStringBuilder = new StringBuilder();

                if (isNeedStageFocus)
                {
                    if (showStringBuilder.Length != 0)
                    {
                        showStringBuilder.Append("、");
                    }

                    showStringBuilder.Append("焦距维护");
                }

                if (isNeedSensorSetupZ1)
                {
                    if (showStringBuilder.Length != 0)
                    {
                        showStringBuilder.Append("、");
                    }

                    showStringBuilder.Append("Z1传感器位置校准");
                }

                if (isNeedSensorSetupZ2)
                {
                    if (showStringBuilder.Length != 0)
                    {
                        showStringBuilder.Append("、");
                    }

                    showStringBuilder.Append("Z2传感器位置校准");
                }

                if (!SecondConfirm($"加工盘真空破后需要执行{showStringBuilder}"))
                {
                    return false;
                }

                return true;
            }
            else
            {
                return true;
            }
        }

        private bool SecondConfirm(string confirmMsg)
        {
            string info = $"{confirmMsg}，Start:强制跳过；Exit:重新确认";

            LogService.LogShowString(info);

            _waitForSecondConfirm.WaitOne(out bool handleResult);

            return handleResult;
        }
        #endregion

        #region Destruct Function
        #endregion
    }
}
