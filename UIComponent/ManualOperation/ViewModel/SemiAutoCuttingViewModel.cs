using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.ManualOperation.Controls;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using MessageBox = MaxwellControl.Controls.MessageBox;
using Screen = Stylet.Screen;

namespace MXSDC2023.UIComponent.ManualOperation.ViewModel
{
    /// <summary>
    /// 半自动切割
    /// </summary>
    public class SemiAutoCuttingViewModel : Screen, IPage, IHandle<RefreshBladeHeightEventArgs>, IInjectionAware
    {
        #region Fields

        /// <summary>
        /// 业务端入口
        /// </summary>
        private SDCManager _sdcManager;

        /// <summary>
        /// 当前切割位置
        /// </summary>
        private Point? _cutPosition = null;

        /// <summary>
        /// 补偿方向
        /// </summary>
        private CutDirection? _offsetDirection = null;

        /// <summary>
        /// 设备管理
        /// </summary>
        private DeviceManager _deviceManager;

        private string _enterPage;

        private double z1HeightOffset = 0;
        private double z2HeightOffset = 0;
        private double cutSpeedOffset = 10;
        private CutMethod _cutMethod = CutMethod.Dual;
        private double _oDiameter;

        /// <summary>
        /// 是否进行theta
        /// </summary>
        private bool _isThetaAdjusted;

        /// <summary>
        /// 全自动流程启动处理中标识
        /// </summary>
        private bool _isStartTaskHandling = false;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "SemiAutoCutting";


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
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        /// <summary>
        /// 切割动画控件
        /// </summary>
        [Inject]
        public CuttingLineViewModel CuttingLine { get; set; }

        /// <summary>
        /// 切割动画按钮控件
        /// </summary>
        [Inject]
        public CuttingLineOpenButtonViewModel CuttingLineOpenButton { get; set; }

        #region 切割参数

        private int _lineNub = 0;

        /// <summary>
        /// 切割数量
        /// </summary>
        public int LineNub
        {
            get => _lineNub;
            set
            {
                _lineNub = value;
                NotifyOfPropertyChange(nameof(LineNub));
            }
        }

        /// <summary>
        /// Z1刀高调整值
        /// </summary>
        public double Z1HeightOffset
        {
            get => z1HeightOffset;
            set
            {
                z1HeightOffset = value;
                NotifyOfPropertyChange(nameof(Z1HeightOffset));

                if (CutMethod == CutMethod.Dual)
                {
                    Z2HeightOffset = z1HeightOffset;
                }
            }
        }

        /// <summary>
        /// Z2刀高调整值
        /// </summary>
        public double Z2HeightOffset
        {
            get => z2HeightOffset;
            set
            {
                z2HeightOffset = value;
                NotifyOfPropertyChange(nameof(Z2HeightOffset));
            }
        }

        /// <summary>
        /// 切割速度调整值
        /// </summary>
        public double CutSpeedOffset
        {
            get => cutSpeedOffset;
            set
            {
                cutSpeedOffset = value;
                NotifyOfPropertyChange(nameof(CutSpeedOffset));
            }
        }

        /// <summary>
        /// 切割位置偏移值
        /// </summary>
        public double YOffset { get; set; } = 0;

        #endregion

        #region 状态

        private PreCutState _preCutState;

        /// <summary>
        /// 预切割参数
        /// </summary>
        public PreCutState PreCutStateData
        {
            get { return _preCutState; }
            set
            {
                if (_preCutState != value)
                {
                    _preCutState = value;
                    OnPropertyChanged(nameof(PreCutStateData));
                }
            }
        }

        private CutDirection? _direction = null;

        /// <summary>
        /// 手动切割方向
        /// </summary>
        public CutDirection? Direction
        {
            get => _direction;
            set
            {
                _direction = value;
                NotifyOfPropertyChange(nameof(Direction));
            }
        }

        public ProcessTempData ProcessData { get => _sdcManager.ProcessData; }

        private double _z1CuttingHeight = 0;

        /// <summary>
        /// Z1切割中高度
        /// </summary>
        public double Z1CuttingHeight
        {
            get => _z1CuttingHeight;
            set
            {
                _z1CuttingHeight = value;
                NotifyOfPropertyChange(nameof(Z1CuttingHeight));
            }
        }

        private double _z2CuttingHeight = 0;

        /// <summary>
        /// Z2切割中高度
        /// </summary>
        public double Z2CuttingHeight
        {
            get => _z2CuttingHeight;
            set
            {
                _z2CuttingHeight = value;
                NotifyOfPropertyChange(nameof(Z2CuttingHeight));
            }
        }

        private double _cuttingSpeed = 0;

        /// <summary>
        /// Z2切割中高度
        /// </summary>
        public double CuttingSpeed
        {
            get => _cuttingSpeed;
            set
            {
                _cuttingSpeed = value;
                NotifyOfPropertyChange(nameof(CuttingSpeed));
            }
        }

        /// <summary>
        /// 切割方法
        /// </summary>
        public CutMethod CutMethod
        {
            get => _cutMethod;
            set
            {
                if (_cutMethod != value)
                {
                    _cutMethod = value;
                    OnPropertyChanged(nameof(CutMethod));
                }
            }
        }

        /// <summary>
        /// 记录单向对准页面 设置的是什么通道
        /// </summary>
        private EChannelType OneWayAlignmentChannel = EChannelType.CH1;

        #region 自动切割动画弹窗相关

        private bool _popupExIsOpen = false;

        /// <summary>
        /// 和控件属性绑定
        /// </summary>
        public bool PopupExIsOpen
        {
            get { return _popupExIsOpen; }
            set
            {
                _popupExIsOpen = value;
                OnPropertyChanged(nameof(PopupExIsOpen));
            }
        }

        private bool _popupExButtonIsOpen;

        /// <summary>
        /// 窗体按钮，默认一直显示
        /// </summary>
        public bool PopupExButtonIsOpen
        {
            get { return _popupExButtonIsOpen; }
            set
            {
                _popupExButtonIsOpen = value;
                OnPropertyChanged(nameof(PopupExButtonIsOpen));
            }
        }

        private double _horOffset;
        /// <summary>
        /// 横向偏移
        /// </summary>
        public double HorOffset
        {
            get { return _horOffset; }
            set
            {
                _horOffset = value;
                OnPropertyChanged(nameof(HorOffset));
            }
        }
        private double _verOffset;
        /// <summary>
        /// 竖向偏移
        /// </summary>
        public double VerOffset
        {
            get { return _verOffset; }
            set
            {
                _verOffset = value;
                OnPropertyChanged(nameof(VerOffset));
            }

        }

        #endregion
        #endregion
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public SemiAutoCuttingViewModel()
        {
            _sdcManager = SDCManager.Instance;
            _deviceManager = DeviceManager.Instance;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面导航处理
        /// </summary>
        /// <param name="args">参数组</param>
        public void BeforePush(params object[] args)
        {
            _isThetaAdjusted = false;
            if (!ProcessData.IsAlignDone)
            {
                ResetTempData(true);
            }
            else
            {
                ResetTempData(false);
            }
            CameraVision.focusType = FocusType.Normal;
            if (args.Length > 0)
            {
                if (args[0] is Point)
                {
                    _cutPosition = (Point)args[0];
                    _isThetaAdjusted = args.Length > 1 ? (bool)args[1] : false;

                    //判定进行过单向调准后将当前角度作为当前面角度
                    if (_isThetaAdjusted)
                    {
                        IAxis axisTh = _deviceManager.GetAxisByName(AxisName.Axis_Theta);

                        double thetaAngle = _deviceManager.AxisMotion.GetAxisCurrentPos(axisTh);

                        ChannelInfoItem channelInfoItem = _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(w => w.WaferChannel == ProcessData.UIShowChannel);

                        if (channelInfoItem != null)
                        {
                            channelInfoItem.AngleOffset = thetaAngle - channelInfoItem.Angle;
                            OneWayAlignmentChannel = ProcessData.UIShowChannel;
                        }

                        var paramList = IoC.Get<IParameterManager>() as IParamList;
                        paramList.Write(_sdcManager.ParamterManager.Parameter.WaferInfoItem);
                        _sdcManager.ParamterManager.Parameter.UpdateRecipeParameter(_sdcManager.ParamterManager.Parameter.WaferInfoItem);
                    }
                }
                else
                {
                    _enterPage = args[0].ToString();
                }
            }
        }

        /// <summary>
        /// 偏移后方
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">参数</param>
        public void BtnRearOffsetClick(object sender, RoutedEventArgs e)
        {
            _offsetDirection = CutDirection.Rear;
            LogService.LogShowString("当前补偿方向设定后方！");
        }

        /// <summary>
        /// 高度调整
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">参数</param>
        public void BtnHeightAlignClick(object sender, RoutedEventArgs e)
        {
            //判断当前是否开启刀片高度修改功能
            if (!SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item.CutHighChange)
            {
                LogService.LogShowString($"修改刀片高度功能关闭，无法修改刀片高度");
                return;
            }


            if (CutMethod == CutMethod.Dual)
            {
                if (Z1HeightOffset != Z2HeightOffset)
                {
                    LogService.LogShowString("修改刀片高度失败，Daul 模式下，Z1刀片高度和Z2刀片高度必须一致！");
                    return;
                }
            }

            //对当前修正值进行判定
            double z1FinalHeight = Z1CuttingHeight + Z1HeightOffset;
            double z2FinalHeight = Z2CuttingHeight + Z2HeightOffset;

            if (z1FinalHeight < 0.01 || z1FinalHeight > 12)
            {
                LogService.LogShowString("Z1修正后刀高超过限制范围（0.01~12），不进行修正补偿");
                return;
            }

            if (z2FinalHeight < 0.01 || z2FinalHeight > 12)
            {
                LogService.LogShowString("Z2修正后刀高超过限制范围（0.01~12），不进行修正补偿");
                return;
            }

            LogService.LogInfoProcess($"HEI1,{Z1CuttingHeight:f5},{z1FinalHeight:f5}", "HEI1");
            LogService.LogInfoProcess($"HEI2,{Z2CuttingHeight:f5},{z2FinalHeight:f5}", "HEI2");

            LogService.LogDebugInfo($"切割中Z1刀高修正,{Z1CuttingHeight}->{z1FinalHeight}.");
            LogService.LogDebugInfo($"切割中Z2刀高修正,{Z2CuttingHeight}->{z2FinalHeight}.");

            /*流程前修正作用当前片,流程中修正作用当前面*/
            Z1CuttingHeight += Z1HeightOffset;
            Z2CuttingHeight += Z2HeightOffset;

            LogService.LogShowString($"【半自动切割 (2.5)】刀片高度校正，Z1调整值：{Z1HeightOffset}Z2调整值：{Z2HeightOffset}");

        }

        /// <summary>
        /// 切割速度调整
        /// </summary>
        /// <param name="sender">btn</param>
        /// <param name="e">数据</param>
        public void BtnSpeedAlignClick(object sender, RoutedEventArgs e)
        {
            //判断当前是否开启刀片切割速度修改功能
            if (!SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item.CutSpeedChange)
            {
                LogService.LogShowString($"修改切割速度功能关闭，无法修改切割速度");
                return;
            }

            /*流程前修正作用当前片,流程中修正作用当前面*/
            LogService.LogShowString($"手动切割，设定切割速度调整值:{CuttingSpeed}=>{CutSpeedOffset}");
            LogService.LogInfoProcess($"SPD,{CuttingSpeed:f5},{CutSpeedOffset:f5}", "SPD");
            CuttingSpeed = CutSpeedOffset;
        }

        /// <summary>
        /// 手动对准
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">参数</param>
        public void BtnManualAlignClick(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.UnidirectAlign, Name);
        }

        /// <summary>
        /// 偏移前方
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">参数</param>
        public void BtnFrontOffsetClick(object sender, RoutedEventArgs e)
        {
            _offsetDirection = CutDirection.Front;
            LogService.LogShowString("当前补偿方向设定前方！");
        }

        /// <summary>
        /// 返回事件
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void GoBackClick(object sender, RoutedEventArgs e)
        {
            this._sdcManager.ProcessEnter.WaitForSecondConfirm.Set(false);
            LogService.LogShowString("设备运转正常", false);
            this._sdcManager.ProcessEnter.WaitForSecondConfirm.Reset();
            //退出页面情况参数
            ResetTempData();
            if (!string.IsNullOrEmpty(_enterPage))
            {
                RouterHelper.Jump(_enterPage);
            }
        }

        /// <summary>
        /// 向后切割
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnRearCutClick(object sender, RoutedEventArgs e)
        {
            Direction = CutDirection.Rear;
        }

        /// <summary>
        /// 设定切割参数
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnCutParameterClick(object sender, RoutedEventArgs e)
        {
            RouterHelper.PageNameJumpInRecipe = RouterHelper.GetSelectedPageName();
            RouterHelper.Jump(RouterHelper.RecipeInfo, Name);
        }

        /// <summary>
        /// 开始预切割
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnPreCut(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_sdcManager.PreCutManager.IsRunning)
                {
                    _sdcManager.CutHelper.StopPreCut();
                }
                else
                {
                    _sdcManager.CutHelper.StartPreCut();
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 向前切割
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnFrontCutClick(object sender, RoutedEventArgs e)
        {
            Direction = CutDirection.Front;
        }

        /// <summary>
        /// 流程执行前状态检测
        /// </summary>
        /// <returns>流程状态满足？</returns>
        private bool Check(Point? currentPos)
        {
            var param = _sdcManager.ParamterManager.Parameter;

            if (!param.FunctionSelectParameter.Item.CutIsWork)
            {
                LogService.LogShowString("当前切割未启用!");
                return false;
            }

            /*检查逻辑*/
            if (_deviceManager.PLCControler.IsAlarmOrWarning())
            {
                LogService.LogShowString("请先清除报警!");
                return false;
            }

            if (!_deviceManager.PLCControler.IsStageLockOn())
            {
                LogService.LogShowString("加工盘未吸真空");
                return false;
            }

            if (!_deviceManager.PLCControler.IsStageVacuumOn())
            {
                LogService.LogShowString("加工物未吸真空");
                return false;
            }

            if (!_deviceManager.PLCControler.IsCutSafeState(true))
            {
                LogService.LogShowString("切割安全门打开，请关闭后重试!");
                return false;
            }

            if (param.RecipeInfoItem.CutMethod != CutMethod.Z1 && !param.FunctionSelectParameter.Item.Axis_Main_2IsWork)
            {
                LogService.LogShowString("主轴2状态未开启");
                return false;
            }

            if (param.RecipeInfoItem.CutMethod != CutMethod.Z2 && !param.FunctionSelectParameter.Item.Axis_Main_1IsWork)
            {
                LogService.LogShowString("主轴1状态未开启");
                return false;
            }

            if (!_deviceManager.PLCControler.IsSystemInitialized())
            {
                LogService.LogShowString("系统未初始化");
                return false;
            }

            //半自动切割前不再强制进行单向拉直动作 若对准启用的情况下需判断当前角度与拉直角度是否一致
            if (_sdcManager.ParamterManager.Parameter.FunctionSelectParameter.Item.AlignIsWork)
            {
                if(ProcessData.IsAlignDone || _isThetaAdjusted)
                {
                    IAxis axisTheta = _deviceManager.GetAxisByName(AxisName.Axis_Theta);

                    double currentAngle = double.NaN;

                    if (axisTheta != null)
                    {
                        currentAngle = axisTheta.GetPositionImmediate();
                    }

                    double channelAngle = 0d;
                    if (!_isThetaAdjusted)
                    {
                        OneWayAlignmentChannel = ProcessData.UIShowChannel;
                    }

                    ChannelInfoItem channelInfoItem = param.WaferInfoItem.ChannelInfoItemList.Find(w => w.WaferChannel == OneWayAlignmentChannel);

                    if (channelInfoItem != null)
                    {
                        channelAngle = channelInfoItem.Angle + channelInfoItem.AngleOffset;
                    }
                    else
                    {
                        LogService.LogShowString("对位数据异常，请进行手动对准");
                        return false;
                    }

                    if (Math.Abs(channelAngle - currentAngle) > param.AlignInfoItem.ThetaLimit)
                    {
                        LogService.LogShowString("当前角度与对位角度差异过大，请进行手动拉直");
                        return false;
                    }
                }
                else
                {
                    LogService.LogShowString("半自动切割前请先进行手动拉直/自动对准!");
                    return false;
                }
            }

            //if (_sdcManager.ParamterManager.Parameter.FunctionSelectParameter.Item.AlignIsWork && !_isThetaAdjusted)
            //{
            //    LogService.LogShowString("半自动切割前请先进行手动拉直!");
            //    return false;
            //}

            if (!currentPos.HasValue)
            {
                LogService.LogShowString("未确认切割位置,请先在对准界面确认切割道!");
                return false;
            }

            if (!Direction.HasValue)
            {
                LogService.LogShowString("请选择半自动切割方向!");
                return false;
            }

            /*基准线选取位置防呆*/
            Point waferCenter_Real = Algorithm.Instance.GetPlateRotateCenterRealPos();
            var minY = waferCenter_Real.Y - param.RecipeInfoItem.ODiameter / 2.0;
            var maxY = waferCenter_Real.Y + param.RecipeInfoItem.ODiameter / 2.0;
            if (currentPos?.Y > maxY || currentPos?.Y < minY)
            {
                LogService.LogShowString($"选取Y位置:{currentPos?.Y:f5},极限位置:{minY:f5},{maxY:f5},请重新选取切割起始位置");
                return false;
            }

            /*todo:刀片状态检查，motion中存在部分此检查，未检测磨耗量*/
            return true;
        }

        /// <summary>
        /// 开始手动切割
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnStartManualCutClick(object sender, RoutedEventArgs e)
        {
            if (_isStartTaskHandling)
            {
                if (SDCManager.Instance.ProcessEnter.WaitForSecondConfirm.IsAlive)
                {
                    if (!SDCManager.Instance.ProcessEnter.WaitForSecondConfirm.WaitOne(0, out _))
                    {
                        //此时认为流程处于二次处理确认过程中
                        SDCManager.Instance.ProcessEnter.WaitForSecondConfirm.Set(true);

                        return;
                    }
                }
                else
                {
                    return;
                }
            }

            TaskHelper.TaskRunWithoutToken("StartManualCut", () =>
            {
                _isStartTaskHandling = true;

                SDCManager.Instance.ProcessEnter.WaitForSecondConfirm.Reset();

                try
                {
                    //判断是否于手动拉直界面确认过起点位置 若未进行过手动拉直则
                    if (!_isThetaAdjusted)
                    {
                        double x = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X));
                        double y = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1));
                        _cutPosition = new Point(x, y);
                    }

                    if (!Check(_cutPosition))
                    {
                        return;
                    }

                    if (!_sdcManager.DeviceManager.PLCControler.IsLoadDoorClosed())
                    {
                        LogService.LogShowString("上料门未锁定，请检查上料门状态");
                        return;
                    }

                    //设定切割刀数为0刀时默认全切
                    if (_lineNub < 0)
                    {
                        LogService.LogShowString("请先设定有效切割刀数！");
                        return;
                    }

                    //获取配方内当前CH步进
                    double step = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index;

                    ProcessData.SetProcessChannel(OneWayAlignmentChannel);

                    if (OneWayAlignmentChannel == EChannelType.CH1)
                    {
                        step = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index;
                    }
                    else
                    {
                        step = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index;
                    }

                    //若在Dual模式下，需判断首尾切割道间隔是否符合双刀需求
                    //if (ProcessData.CutMethod == CutMethod.Dual)
                    //{
                    //    double shaftSpacing = this.GetShaftSpacing();

                    //    if ((_lineNub - 1) * step < shaftSpacing * 2)
                    //    {
                    //        LogService.LogShowString("当前设定切割道数无法使用Dual模式切割");
                    //        return;
                    //    }
                    //}

                    var param = _sdcManager.ParamterManager.Parameter.RecipeInfoItem;
                    double offset = 0;
                    if (_offsetDirection.HasValue)
                    {
                        offset = _offsetDirection.Value == CutDirection.Rear ? -Math.Abs(YOffset) : Math.Abs(YOffset);
                    }
                    else
                    {
                        if (YOffset != 0)
                        {
                            LogService.LogDebugInfo("未选择偏移方向!");
                        }
                    }
                    if (_sdcManager.ProcessEnter.StartManualCut(_cutPosition.Value, _lineNub, this.Direction.Value, OneWayAlignmentChannel, param, _sdcManager.ParamterManager.Parameter.Sub_IndexItem, Z1CuttingHeight, Z2CuttingHeight, CuttingSpeed, offset))
                    {
                        LogService.LogShowString($"通道:{OneWayAlignmentChannel},起始Y:{_cutPosition.Value.Y:f5},开始手动切割成功!");
                        RouterHelper.Jump(RouterHelper.CutStatus);
                    }
                    //else
                    //{
                    //    LogService.LogShowString("开始手动切割失败!");
                    //}
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    _isStartTaskHandling = false;
                }
            });
        }

        /// <summary>
        /// 界面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            UpdateUiData();
            PreCutStateData = ParameterManager.Instance.Parameter.PreCutParameter.PreCutState;
            ODiameter = ParameterManager.Instance.Parameter.RecipeInfoItem.ODiameter;
            PopupExButtonIsOpen = true;

            CuttingLineOpenButton.OpenCuttingLineViewAct -= GroupHeaderDoubleClick;
            CuttingLineOpenButton.OpenCuttingLineViewAct += GroupHeaderDoubleClick;
            ProcessData.UIShowChannelChanged -= ProcessData_UIShowChannelChanged;
            ProcessData.UIShowChannelChanged += ProcessData_UIShowChannelChanged;
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        private void ProcessData_UIShowChannelChanged()
        {
            GetSubIndexHeight();
        }

        /// <summary>
        /// 界面Unload事件
        /// </summary>
        public void ViewUnloaded()
        {
            this._sdcManager.ProcessEnter.WaitForSecondConfirm.Set(false);
            LogService.LogShowString("设备运转正常", false);
            this._sdcManager.ProcessEnter.WaitForSecondConfirm.Reset();

            CuttingLineOpenButton.OpenCuttingLineViewAct -= GroupHeaderDoubleClick;
            ProcessData.UIShowChannelChanged -= ProcessData_UIShowChannelChanged;
        }

        /// <summary>
        /// 更新切割信息
        /// </summary>
        /// <param name="message">切割信息参数</param>
        public void Handle(RefreshBladeHeightEventArgs message)
        {
            if (!IsActive)
            {
                return;
            }

            Z1CuttingHeight = message.Z1BladeHeight;
            Z2CuttingHeight = message.Z2BladeHeight;
            CuttingSpeed = message.CutSpeed;
        }

        /// <summary>
        /// 硬件注入
        /// </summary>
        public void ParametersInjected()
        {
            if (CameraVision.Device is null)
            {
                //初始化操作低倍
                var hardwareDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
                CameraVision.Device = hardwareDevice;
            }
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 更新UI界面参数
        /// </summary>
        private void UpdateUiData()
        {
            var param = _sdcManager.ParamterManager.Parameter.RecipeInfoItem;
            Z1CuttingHeight = param.DownLengthZ1;
            Z2CuttingHeight = param.DownLengthZ2;
            CuttingSpeed = param.CutSpeed;
            Direction = null;
            CutMethod = param.CutMethod;

            if(param.CutMode == CutMode.Sub_Index)
            {
                GetSubIndexHeight();
            }
        }

        private void GetSubIndexHeight()
        {
            var param = _sdcManager.ParamterManager.Parameter.RecipeInfoItem;
            if (param.CutMode == CutMode.Sub_Index)
            {
                Sub_IndexParameter _sub = _sdcManager.ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic()[ProcessData.UIShowChannel];
                var _firstSub = _sub.CutLinesList.OrderBy(p => p.Index).FirstOrDefault(p => p.Speed > 0);
                Z1CuttingHeight = _firstSub?.Z1CutHight ?? 0;
                Z2CuttingHeight = _firstSub?.Z2CutHight ?? 0;
                CuttingSpeed = _firstSub?.Speed ?? 0;
            }
        }
        /// <summary>
        /// 重置补偿
        /// </summary>
        private void ResetTempData(bool resetAlignData = false)
        {
            if (resetAlignData)
            {
                _cutPosition = null;
                _isThetaAdjusted = false;
            }

            _offsetDirection = null;
            CutSpeedOffset = 10;
            Z1HeightOffset = 0;
            Z2HeightOffset = 0;
        }

        /// <summary>
        /// 计算半自动切割Z2跳刀轴间距
        /// </summary>
        /// <returns>间距</returns>
        private double GetShaftSpacing()
        {
            //TODO:对准完成后需要使用对准参数
            double step = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index;

            if (ProcessData.UIShowChannel == EChannelType.CH1)
            {
                step = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index;
            }
            else
            {
                step = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index;
            }

            double minimumShaftSpacing = _sdcManager.ParamterManager.Parameter.EquipmentParameter.EquipmentInfoItem.DistanceBetweenY1Y2
                + Math.Max(0, _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY1 + _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY2);
            if (minimumShaftSpacing / step != 0 && !double.IsNaN(minimumShaftSpacing / step))
            {
                return ((minimumShaftSpacing / step) + 1) * step;
            }
            else
            {
                return minimumShaftSpacing;
            }
        }

        /// <summary>
        /// 切割动画按钮点击事件
        /// </summary>
        private void GroupHeaderDoubleClick()
        {
            PopupExButtonIsOpen = false;
            PopupExIsOpen = !PopupExIsOpen;
            PopupExButtonIsOpen = true;
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
