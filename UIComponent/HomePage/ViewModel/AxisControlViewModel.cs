using Maxwell.SemiFramework.Data.SemiTermDef;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Device;
using MXSDC2023.Models.PublishEvent;
using Stylet;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Maxwell.SemiFramework.Data.Events;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using StyletIoC;
using MwFramework.Device.Drivers;
using MXSDC2023.BLL.ManualOperation;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.EnumType;
using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.Data.Recipes;
using MXSDC2023.Models.ProcessData;
using MaxwellFramework.Common;
using MaxwellFramework.Core.Common;
using System.Windows;
using MXSDC2023.UIComponent.UIHelper;
using MXSDC2023.BLL.Alarm;
using Maxwell.SemiFramework.Data.DirectView;
using MXSDC2023.Models.Alarm;
using static MXSDC2023.BLL.ManualOperation.ManualOperationManager;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Models.Parameter.Extension;
using MXSDC2023.Models.Parameter;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// 轴运动控件
    /// </summary>
    public class AxisControlViewModel : Screen, IHandle<ForbidDirectViewEventArgs>
    {
        #region Fields

        /// <summary>
        /// 业务入口
        /// </summary>
        private SDCManager _sdcManager = null;
        private GroupService _groupService;
        private IAxis _axisX;
        private IAxis _axisY;
        private IAxis _axisZ;
        private IAxis _axisTheta;
        private Func<bool, bool, Tuple<double, double>> _getStepValue;
        private Func<bool, Tuple<double>> _getStepZValue;
        private Func<bool, bool, Tuple<double>> _getStepThetaValue;
        private Func<bool, bool, Tuple<double, double>> _getSCRStepValue;
        private EChannelType _eChannelType = EChannelType.CH1;
        private double _setStep = 0;
        private bool _directViewEnable = true;

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator _eventAggregator;

        #endregion

        #region Porpertys

        /// <summary>
        /// X轴
        /// </summary>
        public IAxis AxisX
        {
            get { return _axisX; }
            set { SetAndNotify(ref _axisX, value); }
        }

        /// <summary>
        /// Y轴
        /// </summary>
        public IAxis AxisY
        {
            get { return _axisY; }
            set { SetAndNotify(ref _axisY, value); }
        }

        /// <summary>
        /// Z轴
        /// </summary>
        public IAxis AxisZ
        {
            get { return _axisZ; }
            set { SetAndNotify(ref _axisZ, value); }
        }

        /// <summary>
        /// theta轴
        /// </summary>
        public IAxis AxisTheta
        {
            get { return _axisTheta; }
            set { SetAndNotify(ref _axisTheta, value); }
        }

        /// <summary>
        /// 获取步进
        /// </summary>
        public Func<bool, bool, Tuple<double, double>> GetStepValue
        {
            get { return _getStepValue; }
            set { SetAndNotify(ref _getStepValue, value); }
        }

        /// <summary>
        /// 获取Z方向步进
        /// </summary>
        public Func<bool, Tuple<double>> GetStepZValue
        {
            get { return _getStepZValue; }
            set { SetAndNotify(ref _getStepZValue, value); }
        }

        /// <summary>
        /// 获取Theta轴步进
        /// </summary>
        public Func<bool, bool, Tuple<double>> GetStepThetaValue
        {
            get { return _getStepThetaValue; }
            set { SetAndNotify(ref _getStepThetaValue, value); }
        }

        /// <summary>
        /// 获取SCR步进
        /// </summary>
        public Func<bool, bool, Tuple<double, double>> GetSCRStepValue
        {
            get { return _getSCRStepValue; }
            set { SetAndNotify(ref _getSCRStepValue, value); }
        }

        private Func<IAxis, Tuple<double, double, double>> _axisPOVelocity;

        /// <summary>
        /// 不同相机不同轴速度
        /// </summary>
        public Func<IAxis, Tuple<double, double, double>> AxisPOVelocity
        {
            get { return _axisPOVelocity; }
            set { SetAndNotify(ref _axisPOVelocity, value); }
        }

        private bool _isMovingEnable = false;

        public bool IsMovingEnable
        {
            get { return _isMovingEnable; }
            set { SetAndNotify(ref _isMovingEnable, value); }
        }

        private Action _stepReachAction;

        public Action StepReachAction
        {
            get { return _stepReachAction; }
            set { SetAndNotify(ref _stepReachAction, value); }
        }

        /// <summary>
        /// 当前底部显示页面
        /// </summary>
        public bool DirectViewEnable
        {
            get => _directViewEnable;
            set
            {
                _directViewEnable = value;
                OnPropertyChanged(nameof(DirectViewEnable));
            }
        }

        private bool _isThetaEnable = false;
        public bool ThetaEnable
        {
            get => _isThetaEnable;
            set
            {
                _isThetaEnable = value;
                OnPropertyChanged(nameof(ThetaEnable));
            }
        }

        /// <summary>
        /// initialize function
        /// </summary>
        /// <param name="eventAggregator">事件聚合器</param>
        public AxisControlViewModel(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;

            _sdcManager = SDCManager.Instance;
            _groupService = IoC.Get<GroupService>();
            AxisX = _groupService.GetAxisId(8);
            AxisY = _groupService.GetAxisId(9);
            AxisZ = _groupService.GetAxisId(11);
            AxisTheta = _groupService.GetAxisId(7);
            AxisTheta.StateChanged -= AxisTheta_StateChanged;
            AxisTheta.StateChanged += AxisTheta_StateChanged;
            this.GetStepValue = new Func<bool, bool, Tuple<double, double>>(GetStepDistance);
            this.GetStepZValue = new Func<bool, Tuple<double>>(GetStepZDistance);
            this.GetStepThetaValue = new Func<bool, bool, Tuple<double>>(GetStepThetaAngle);
            this.GetSCRStepValue = new Func<bool, bool, Tuple<double, double>>(GetStepSCRValue);
            this.AxisPOVelocity = new Func<IAxis, Tuple<double, double, double>>(GetAxisPOVel);
            _stepReachAction = new Action(StepReach);

            RefreshDataManager.Instance.RefreshSetStepEvent -= RefreshSetStepEvent;
            RefreshDataManager.Instance.RefreshSetStepEvent += RefreshSetStepEvent;

            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 升降机移动到检测位置
        /// </summary>
        public void MoveCassetteToInspectPos()
        {
            if (InspectOperationManager.Instance.IsRunning)
            {
                LogService.LogShowString("料检操作运行中，请勿操作料盒动作");
                return;
            }
            if (!ManualOperationManager.Instance.Check(true))
            {
                return;
            }
            InspectOperationManager.Instance.MoveCassetteToInspectPos();
        }

        /// <summary>
        /// 返回步进值
        /// </summary>
        /// <param name="isXClick">x/y触发运动</param>
        /// <param name="isPositive">正方向/反方向</param>
        /// <returns>步进值</returns>
        public Tuple<double, double> GetStepDistance(bool isXClick, bool isPositive)
        {
            try
            {
                _eventAggregator?.PublishOnUIThread(new CameraContinueShowEvent());

                //double currentAngle = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Theta));
                //var chParameter = _sdcManager.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList.Find(r => r.WaferChannel == EChannelType.CH1);
                //double angle = chParameter.Angle + chParameter.AngleOffset;
                //double tem = currentAngle % 90.0;
                ProcessTempData processTempData = IoC.Get<ProcessTempData>();
                var commonInfo = IoC.Get<CommonInfo>();

                if (_sdcManager.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                {

                    if (SDCManager.Instance.ProcessEnter.IsAutoSharpening)
                    {
                        var Sub_CTPitch_Z1 = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Sub_CTPitch_Z1));
                        var Sub_CTPitch_Z2 = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Sub_CTPitch_Z2));
                        var step = SDCManager.Instance.CutHelper.AutoSharpenMainAxisType == MainAxis.Z1 ? Sub_CTPitch_Z1 : Sub_CTPitch_Z2;
                        return new Tuple<double, double>(step, step);
                    }
                    var channel = _sdcManager.ProcessData.CurrentChannel;
                    if (commonInfo.PageName == RouterHelper.ManualAlignment || AlarmManager.Instance.IsAlignTrouble )
                    {
                        channel = _sdcManager.ProcessData.UIShowChannel;
                    }
                    if (processTempData.OperationType == ProcessOpType.Sharpen)
                    {
                        double step = processTempData.CHStepDic[channel];
                        return new Tuple<double, double>(step, step);
                    }
                
                    else if (_sdcManager.ParamterManager.Parameter.RecipeInfoItem.CutMode == CutMode.A || _sdcManager.ParamterManager.Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.A_UP )
                    {
                        double step = processTempData.CHStepDic[channel];

                        if (channel == EChannelType.CH1)
                        {
                            return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index, step);
                        }
                        else
                        {
                            return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index, step);
                        }
                        //if (_sdcManager.ProcessData.UIShowChannel == EChannelType.CH1)
                        //{
                        //    return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index, _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index);
                        //}
                        //else
                        //{
                        //    return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index, _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index);
                        //}
                    }
                    else
                    {
                        Sub_IndexItem sub_IndexItem = _sdcManager.ParamterManager.Parameter.Sub_IndexItem;
                        var subindexDic = _sdcManager.ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic();
                        if (channel == EChannelType.CH1)
                        {
                            return new Tuple<double, double>(sub_IndexItem.CH2Parameter.StepTotal, sub_IndexItem.CH1Parameter.StepTotal);
                        }
                        else if (channel == EChannelType.CH2)
                        {
                            return new Tuple<double, double>(sub_IndexItem.CH1Parameter.StepTotal, sub_IndexItem.CH2Parameter.StepTotal);
                        }
                        else if (channel == EChannelType.CH3)
                        {
                            var otherStep = sub_IndexItem.CH2Parameter.StepTotal;
                            if (subindexDic.ContainsKey(channel))
                            {
                                if(subindexDic[channel].BindingCH == "CH2")
                                {
                                    otherStep = sub_IndexItem.CH1Parameter.StepTotal;
                                }
                            }
                            return new Tuple<double, double>(otherStep, sub_IndexItem.CH3Parameter.StepTotal);
                        }
                        else 
                        {
                            var otherStep = sub_IndexItem.CH1Parameter.StepTotal;
                            if (subindexDic.ContainsKey(channel))
                            {
                                if (subindexDic[channel].BindingCH == "CH1")
                                {
                                    otherStep = sub_IndexItem.CH2Parameter.StepTotal;
                                }
                            }
                            return new Tuple<double, double>(otherStep, sub_IndexItem.CH4Parameter.StepTotal);
                        }
                    }              
                }
                else
                {
                    if (commonInfo.PageName != null && commonInfo.PageName == RouterHelper.SemiStepMeasure)
                    {
                        if (ViewStateTransferHelper.IsDressOperate)
                        {
                            //获取磨刀参数步进
                            var selectId = _sdcManager.ParamterManager.Parameter.BladeSharpenParameter.Item.SelectedID;
                            var sharpenParam = _sdcManager.ParamterManager.Parameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == selectId);

                            if (sharpenParam != null)
                            {
                                return new Tuple<double, double>(sharpenParam.Step, sharpenParam.Step);
                            }
                            else
                            {
                                if (_sdcManager.ProcessData.UIShowChannel == EChannelType.CH1)
                                {
                                    return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index, _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index);
                                }
                                else
                                {
                                    return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index, _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index);
                                }
                            }
                        }
                        else
                        {
                            if (_eChannelType == EChannelType.CH1)
                                return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index, _setStep);
                            else
                                return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index, _setStep);
                        }
                    }
                    else if (commonInfo.PageName == RouterHelper.UnidirectAlign || commonInfo.PageName == RouterHelper.SemiVisionConfig
                        || commonInfo.PageName == RouterHelper.SemiThicknessMeasure || commonInfo.PageName == RouterHelper.SemiAutoFocus)
                    {
                        //单向对准
                        if (ViewStateTransferHelper.IsDressOperate)
                        {
                            //获取磨刀参数步进
                            var selectId = _sdcManager.ParamterManager.Parameter.BladeSharpenParameter.Item.SelectedID;
                            var sharpenParam = _sdcManager.ParamterManager.Parameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == selectId);

                            if (sharpenParam != null)
                            {
                                return new Tuple<double, double>(sharpenParam.Step, sharpenParam.Step);
                            }
                            else
                            {
                                if (_sdcManager.ProcessData.UIShowChannel == EChannelType.CH1)
                                {
                                    return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index, _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index);
                                }
                                else
                                {
                                    return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index, _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index);
                                }
                            }
                        }
                        else
                        {
                            if (_sdcManager.ProcessData.UIShowChannel == EChannelType.CH1)
                            {
                                return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index, _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index);
                            }
                            else
                            {
                                return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index, _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index);
                            }
                        }
                    }
                    else
                    {
                        if (_sdcManager.ProcessData.UIShowChannel == EChannelType.CH1)
                        {
                            return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index, _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index);
                        }
                        else
                        {
                            return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index, _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return new Tuple<double, double>(0, 0);
            }
        }

        /// <summary>
        /// 返回Z轴步进值
        /// </summary>
        /// <param name="isPositive">正/反方向</param>
        /// <returns>步进值</returns>
        public Tuple<double> GetStepZDistance(bool isPositive)
        {
            _eventAggregator?.PublishOnUIThread(new CameraContinueShowEvent());

            return new Tuple<double>(0.08);
        }

        /// <summary>
        /// 返回Theta轴步进
        /// </summary>
        /// <param name="isSCR">是否为SCR</param>
        /// <param name="isPositive">正/反方向</param>
        /// <returns>步进值</returns>
        public Tuple<double> GetStepThetaAngle(bool isSCR, bool isPositive)
        {
            _eventAggregator?.PublishOnUIThread(new CameraContinueShowEvent());

            //SCR为1°步进 Index为90°步进
            if (isSCR)
            {
                return new Tuple<double>(1);
            }
            else
            {
                return new Tuple<double>(90);
            }
        }

        /// <summary>
        /// 返回SCR步进
        /// </summary>
        /// <param name="isXClick">是否是X轴</param>
        /// <param name="isPositive">正/反方向</param>
        /// <returns>步进值</returns>
        public Tuple<double, double> GetStepSCRValue(bool isXClick, bool isPositive)
        {
            _eventAggregator?.PublishOnUIThread(new CameraContinueShowEvent());

            double width = 0d;
            double height = 0d;

            //获取相机ROI大小 计算九宫格步进
            long px = 0;
            long py = 0;
            long pcx = 0;
            long pcy = 0;

            // TODO:获取视野长宽
            if (Maxwell.SemiFramework.UIComponent.UIHelper.CameraVisionHelper.CameraId == _sdcManager.DeviceManager.Camera_Low.Id)
            {
                _sdcManager.DeviceManager.Camera_Low.Camera.GetRoi(ref px, ref py, ref pcx, ref pcy);

                Algorithm.Instance.GetCameraScale(_sdcManager.DeviceManager.Camera_Low.Id, out double scaleX, out double scaleY);

                width = Math.Abs(scaleX * (pcx - px));
                height = Math.Abs(scaleY * (pcy - py));
            }
            else if (Maxwell.SemiFramework.UIComponent.UIHelper.CameraVisionHelper.CameraId == _sdcManager.DeviceManager.Camera_Hight.Id)
            {
                _sdcManager.DeviceManager.Camera_Hight.Camera.GetRoi(ref px, ref py, ref pcx, ref pcy);

                Algorithm.Instance.GetCameraScale(_sdcManager.DeviceManager.Camera_Hight.Id, out double scaleX, out double scaleY);

                width = Math.Abs(scaleX * (pcx - px));
                height = Math.Abs(scaleY * (pcy - py));
            }

            return new Tuple<double, double>(width, height);
        }


        /// <summary>
        /// 根据轴获得Scan移动速度
        /// </summary>
        /// <param name="axis">当前轴</param>
        /// <returns>速度</returns>
        public Tuple<double, double, double> GetAxisPOVel(IAxis axis)
        {
            _eventAggregator?.PublishOnUIThread(new CameraContinueShowEvent());

            var selectCameraID = Maxwell.SemiFramework.UIComponent.UIHelper.CameraVisionHelper.CameraId;

            double highVel = _sdcManager.ParamterManager.Parameter.UserDefine.Item.XAxisSpeed;

            if (axis == _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X))
            {
                highVel = _sdcManager.ParamterManager.Parameter.UserDefine.Item.XAxisSpeed;
            }
            else if (axis == _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1))
            {
                highVel = _sdcManager.ParamterManager.Parameter.UserDefine.Item.YAxisSpeed;
            }
            else if (axis == _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Theta))
            {
                highVel = _sdcManager.ParamterManager.Parameter.UserDefine.Item.ThetaAxisSpeed;
            }

            double lowVel = highVel / 10.0;
            double midVel = highVel / 2.0;

            if (selectCameraID.Equals(this._sdcManager.DeviceManager.Camera_Hight.Id))
            {
                return new Tuple<double, double, double>(lowVel / 10, midVel / 10, highVel / 10);
            }
            else if (selectCameraID.Equals(this._sdcManager.DeviceManager.Camera_Low.Id))
            {
                return new Tuple<double, double, double>(lowVel, midVel, highVel);
            }
            else
            {
                return new Tuple<double, double, double>(0, 0, 0);
            }
        }

        /// <summary>
        /// 上手臂移动
        /// </summary>
        public void UpperArmMoveAction()
        {
            try
            {
                //if (ManualOperationManager.Instance.IsRunning)
                //{
                //    LogService.LogShowString("手动操作运行中，请勿操作其他界面");
                //    return;
                //}
                IoC.Get<IEventAggregator>().Publish(new ManualOperateEvent(EManualOpStep.UpperArmMove));
                //TaskHelper.TaskRunWithoutToken("UpperArmMove", () => { ManualOperationManager.Instance.UpperArmMove(); });
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 下手臂移动
        /// </summary>
        public void LowerArmMoveAction()
        {
            try
            {
                //if (ManualOperationManager.Instance.IsRunning)
                //{
                //    LogService.LogShowString("手动操作运行中，请勿操作其他界面");
                //    return;
                //}
                IoC.Get<IEventAggregator>().Publish(new ManualOperateEvent(EManualOpStep.LowerArmMove));
                //_eventAggregator
                //TaskHelper.TaskRunWithoutToken("LowerArmMove", () => { ManualOperationManager.Instance.LowerArmMove(); });
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }
        /// <summary>
        /// CTS Standby
        /// </summary>
        public void CTSStandbyMoveAction()
        {
            try
            {
                if (ManualOperationManager.Instance.IsRunning)
                {
                    LogService.LogShowString("手动操作运行中，请勿操作其他界面");
                    return;
                }

                TaskHelper.TaskRunWithoutToken("CTSStandbyMove", () => { ManualOperationManager.Instance.CTSStandbyMove(); });
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }
        
        /// <summary>
        /// 轴步进运动到位后触发相机吹气
        /// </summary>
        private void StepReach()
        {
            if (_sdcManager.ProcessEnter.State != ProcessState.Pause)
            {
                return;
            }

            Task.Run(() =>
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

        public void Handle(ForbidDirectViewEventArgs message)
        {
            DirectViewEnable = !message.IsForbid;
        }


        /// <summary>
        /// 析构函数
        /// </summary>
        ~AxisControlViewModel()
        {
            RefreshDataManager.Instance.RefreshSetStepEvent -= RefreshSetStepEvent;
            _eventAggregator.Unsubscribe(this);
        }

        #region 页面跳转

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 后台的页面加载时机
        /// </summary>
        protected override void OnViewLoaded()
        {
            //IsMovingEnable = _sdcManager.ProcessEnter.State != Models.EnumType.ProcessState.Running && _sdcManager.ProcessAlignMotion.State != Models.EnumType.ProcessState.Running;
            CheckMovingEnable();
            _sdcManager.ProcessEnter.FullProcessStateChanged -= ProcessEnter_FullProcessStateChanged;
            _sdcManager.ProcessEnter.FullProcessStateChanged += ProcessEnter_FullProcessStateChanged;

            _sdcManager.ProcessAlignMotion.FullProcessStateChanged -= ProcessAlignMotion_FullProcessStateChanged;
            _sdcManager.ProcessAlignMotion.FullProcessStateChanged += ProcessAlignMotion_FullProcessStateChanged;

            AxisTheta_StateChanged(string.Empty);

            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面Unload
        /// </summary>
        public void UnloadView()
        {
            _sdcManager.ProcessEnter.FullProcessStateChanged -= ProcessEnter_FullProcessStateChanged;

            _sdcManager.ProcessAlignMotion.FullProcessStateChanged -= ProcessAlignMotion_FullProcessStateChanged;
        }

        /// <summary>
        /// 刷新设置步进数据
        /// </summary>
        /// <param name="arg1">晶圆编号</param>
        /// <param name="arg2">步进参数</param>
        private void RefreshSetStepEvent(Maxwell.SemiFramework.Data.SemiTermDef.EChannelType arg1, double arg2)
        {
            _eChannelType = arg1;
            _setStep = arg2;
        }

        /// <summary>
        /// 监控Theta轴变更
        /// </summary>
        /// <param name="obj">输入参数 </param>
        private void AxisTheta_StateChanged(string obj)
        {
            var currentAngle = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(this.AxisTheta);

            //规避角度大于135的情况，CH1:（~，45] && (135,225]、CH2：（45,135] && （225,~）
            currentAngle = currentAngle - 135.0 > 0 ? currentAngle - 135 : currentAngle;
            EChannelType channelType;
            var temp = currentAngle / 45;
            var remainder = currentAngle % 45;
            channelType = temp < 1 || (temp > 3 && temp < 5) || ((temp == 1.0 || temp == 5.0) && (remainder == 0.0)) ? EChannelType.CH1 : EChannelType.CH2;
            if (_sdcManager.ProcessData.UIShowChannel != channelType)
            {
                App.Current.Dispatcher?.Invoke(() =>
                {
                    _sdcManager.ProcessData.UIShowChannel = channelType;
                });
            }
        }

        /// <summary>
        /// 目标识别验证流程状态变化事件
        /// </summary>
        /// <param name="obj">变化后状态</param>
        private void ProcessAlignMotion_FullProcessStateChanged(Models.EnumType.ProcessState obj)
        {
            CheckMovingEnable();
            //IsMovingEnable = _sdcManager.ProcessEnter.State != Models.EnumType.ProcessState.Running && _sdcManager.ProcessAlignMotion.State != Models.EnumType.ProcessState.Running;
        }

        /// <summary>
        /// 全自动流程状态变化事件
        /// </summary>
        /// <param name="obj">变化后状态</param>
        private void ProcessEnter_FullProcessStateChanged(Models.EnumType.ProcessState obj)
        {
            CheckMovingEnable();
            //IsMovingEnable = _sdcManager.ProcessEnter.State != Models.EnumType.ProcessState.Running && _sdcManager.ProcessAlignMotion.State != Models.EnumType.ProcessState.Running;
        }

        /// <summary>
        /// 轴操作防呆判断
        /// </summary>
        private void CheckMovingEnable()
        {
            IsMovingEnable = _sdcManager.ProcessEnter.State != Models.EnumType.ProcessState.Running
                && _sdcManager.ProcessAlignMotion.State != Models.EnumType.ProcessState.Running
                && !_sdcManager.IsPreventAxisControl;

            ThetaEnable = !(_sdcManager.ProcessEnter.State == Models.EnumType.ProcessState.Pause
                || _sdcManager.ProcessAlignMotion.State == Models.EnumType.ProcessState.Pause);

        }

        #endregion

    }
}
