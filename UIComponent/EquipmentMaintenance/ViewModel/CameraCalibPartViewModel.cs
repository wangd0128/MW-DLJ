using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Data;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Events;
using MwFramework.Controls.ProductCalib;
using MwFramework.Controls.ProductCalib.CalibFramwork;
using MwFramework.Controls.ProductCalib.Model;
using MwFramework.Controls.ProductCalib.SDC.ViewModel;
using MwFramework.Device;
using MwFramework.Device.Drivers;
using MwFramework.Device.Motion;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using Stylet;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MXSDC2023.UIComponent.EquipmentMaintenance.ViewModel
{
    /// <summary>
    /// 相机标定内部控件VM
    /// </summary>
    public partial class CameraCalibPartViewModel : AbstractCalibViewModel, IHandle<RecipeChanged>
    {
        #region Fields

        private string _camIdLast = string.Empty;
        private IParamList paramList;
        private DeviceManager _deviceManager;
        private CameraCalibParam _cameraCalibParam;
        private RotateCenterCalibParam _rotateCenterCalibParam;
        private CameraFusionParam _cameraFusionParam;
        private MotionCalibParam _motionCalibParam;
        private CancellationTokenSource switchCamCancellationTS = new CancellationTokenSource();
        private WaferInfoRecipe waferInfo;
        private int selectedIndex = 0;
        private ConcurrentQueue<string> _switchCamQueue = new ConcurrentQueue<string>();
        private HardwareDevice _lowAngleCCD;
        private HardwareDevice _highAngleCCD;
        private bool isLoadParam = false;

        #endregion

        #region Porpertys

        /// <summary>
        /// 选择的页面索引
        /// </summary>
        public int SelectedIndex
        {
            get => this.selectedIndex;
            set
            {
                this.selectedIndex = value;
                OnPropertyChanged(nameof(SelectedIndex));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="p_devices">硬件</param>
        /// <param name="p_axisX">X轴</param>
        /// <param name="p_axisY">Y轴</param>
        /// <param name="p_axisZ">Z轴</param>
        /// <param name="p_axisRotate">Theta轴</param>
        /// <param name="plist">参数</param>
        /// <param name="moveStateName">移动状态名</param>
        /// <param name="atfPortNum">自动对焦端口</param>
        /// <param name="isAtf">是否自动对焦</param>
        public CameraCalibPartViewModel(List<HardwareDevice> p_devices,
            IAxis p_axisX, IAxis p_axisY, IAxis p_axisZ, IAxis p_axisRotate,
            IParamList plist, string moveStateName = "ManualRun",
            int atfPortNum = -1, bool isAtf = true)
        {
            _deviceManager = DeviceManager.Instance;

            //将本类中的属性与抽象类中的IsEnable变化建立联系
            AxisX = p_axisX;
            AxisY = p_axisY;
            AxisZ = p_axisZ;
            AxisRotate = p_axisRotate;
            InitConstruct(p_devices, plist, moveStateName, atfPortNum, isAtf);
            InitVM(plist);
            this.GetStepValue = new Func<bool, bool, Tuple<double, double>>(this.GetStepDistance);
            this.CameraChanged -= MoveToFocus;
            this.CameraChanged += MoveToFocus;
            Task.Factory.StartNew(SwitchCamTask, switchCamCancellationTS.Token);

            _lowAngleCCD = _deviceManager.GroupService.Devices.First();
            _highAngleCCD = _deviceManager.GroupService.Devices.Last();
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面进入时刷新相机相关参数状态
        /// </summary>
        protected override void OnViewLoaded()
        {
            CameraVision.focusType = FocusType.Normal;
            CameraVision.Device.UpdateDevice();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 配方变更
        /// </summary>
        /// <param name="message">变更信息</param>
        public void Handle(RecipeChanged message)
        {
            this.LoadRecipe();
        }

        /// <summary>
        /// 切换相机
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">路由事件</param>
        public void ChangeCamera(object sender, RoutedEventArgs e)
        {
            //相机切换线程
            TaskHelper.TaskRunWithoutToken("ChangeCamera",() =>
            {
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

                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        //回到主线程操作
                        SelectedHardwareDevice = targetDevice;
                    }));

                    SemiFrameManager.Instance.SafeMotorMotion.SyncSafeChangeCamera(sourceDevice.Camera.Id, targetDevice.Camera.Id);
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                    CameraVision.Device = sourceDevice;

                    Application.Current.Dispatcher.Invoke(new Action(() =>
                    {
                        //回到主线程操作
                        SelectedHardwareDevice = sourceDevice;
                    }));
                }
            });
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

        #region 页面跳转

        /// <summary>
        /// 光源界面跳转
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">路由事件</param>
        public void LightAdjustmentCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, FocusType.Normal);
        }

        #endregion
        #endregion

        #region Private Function

        private bool InitConstruct(List<HardwareDevice> p_devices, IParamList plist, string moveStateName,
            int atfPortNum = -1, bool isAtf = false)
        {
            try
            {
                _cameraCalibParam = plist.GetParameter<CameraCalibParam>();
                _cameraCalibParam.Read();
                _rotateCenterCalibParam = plist.GetParameter<RotateCenterCalibParam>();
                _rotateCenterCalibParam.Read();
                _cameraFusionParam = plist.GetParameter<CameraFusionParam>();
                _cameraFusionParam.Read();
                _motionCalibParam = plist.GetParameter<MotionCalibParam>();
                _motionCalibParam.Read();
                HardwareDevices = p_devices;
                SelectedHardwareDevice = HardwareDevices.FirstOrDefault();

                ProductCalibAlg.Init(p_devices.Select(p => p.Camera.Id).ToList());

                foreach (HardwareDevice hd in p_devices)
                {
                    MwCameraExtend cameraExtend = hd.Camera;
                    var cameraCfg = cameraExtend.Camera.ConnectId as CameraPO;
                    ProductCalibAlg.AddSensor(cameraExtend.Id, cameraCfg.PixWidth, cameraCfg.PixHeight);

                    //初始化Model，所有的Model在这里
                    CameraCalibItem calibItem = new CameraCalibItem()
                    {
                        Id = cameraExtend.Id,
                    };
                    if (cameraExtend.Camera != null)
                    {
                        calibItem.CameraWidth = cameraCfg.PixWidth;
                        calibItem.CameraHeight = cameraCfg.PixHeight;
                    }

                    if (!_cameraCalibParam.Datas.Exists(w => w.Id == cameraExtend.Id))
                    {
                        _cameraCalibParam.Datas.Add(calibItem);
                    }

                    LevelingItem levelItem = new LevelingItem()
                    {
                        Id = cameraExtend.Id,
                    };
                    if (cameraExtend.Camera != null)
                    {
                        calibItem.CameraWidth = cameraCfg.PixWidth;
                        calibItem.CameraHeight = cameraCfg.PixHeight;
                    }

                    RotateCenterCalibItem rotateItem = new RotateCenterCalibItem()
                    {
                        Id = cameraExtend.Id,
                    };

                    if (!_rotateCenterCalibParam.Datas.Exists(w => w.Id == cameraExtend.Id))
                    {
                        _rotateCenterCalibParam.Datas.Add(rotateItem);
                    }

                    if (_cameraFusionParam.FusionData is null)
                    {
                        _cameraFusionParam.FusionData = new List<FusionData>();
                    }

                    if (!_cameraFusionParam.FusionData.Exists(w => w.Id == cameraExtend.Id))
                    {
                        _cameraFusionParam.FusionData.Add(new FusionData() { Id = cameraExtend.Id });
                    }
                }

                _motionCalibParam.IsAtf = isAtf;
                if (isAtf && atfPortNum > 0)
                {
                    _motionCalibParam.ATFComPort = atfPortNum;
                }

                _motionCalibParam.MoveStateName = moveStateName;
                _motionCalibParam.CalibPageName = "相机标定";
                if (_motionCalibParam.SearchPointList is null)
                {
                    _motionCalibParam.SearchPointList = new List<MyPoint>();
                }

                if (_motionCalibParam.RealPointList is null)
                {
                    _motionCalibParam.RealPointList = new List<System.Drawing.Point>();
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 初始化参数
        /// </summary>
        private void InitializeResource()
        {
            if (!this.isLoadParam)
            {
                this.LoadRecipe();
                this.isLoadParam = true;
            }
        }

        /// <summary>
        /// 加载配方参数
        /// </summary>
        private void LoadRecipe()
        {
            this.waferInfo = paramList.GetRecipeParameter<WaferInfoRecipe>();
        }

        /// <summary>
        /// 移动相机焦点
        /// </summary>
        private void MoveToFocus()
        {
            try
            {
                lock (this)
                {
                    if (this._camIdLast != this.SelectedHardwareDevice.Camera.Id)
                    {
                        this._camIdLast = this.SelectedHardwareDevice.Camera.Id;
                        this._switchCamQueue.Enqueue(this.SelectedHardwareDevice.Camera.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 获取轴的当前点位
        /// </summary>
        /// <param name="axis">轴</param>
        /// <param name="isVisit">主动访问？</param>
        /// <returns>点位</returns>
        private double GetAxisCurrentPos(IAxis axis, bool isVisit = true)
        {
            if (axis != null)
            {
                if (isVisit)
                {
                    return axis.GetPositionImmediate();
                }
                else
                {
                    return axis.State.ActualPos;
                }
            }

            throw new Exception($"获取轴当前点位异常,轴为Null;类{this.GetType().Name}");
        }

        private void SwitchCamTask()
        {
            string camName = string.Empty;
            AxisState astate = new AxisState();
            astate = _deviceManager.GetAxisByName(AxisName.Axis_Z_1).State;
            string lastDequeueItem = string.Empty;
            while (!this.switchCamCancellationTS.Token.IsCancellationRequested)
            {
                Thread.Sleep(100);
                try
                {
                    if (_switchCamQueue.Count > 0)
                    {
                        if (_switchCamQueue.TryDequeue(out camName))
                        {
                            if (camName == this._camIdLast)
                            {
                                if (lastDequeueItem != camName)
                                {
                                    lastDequeueItem = camName;
                                    if (astate.Moving)
                                    {
                                        LogService.LogShowString("Z轴正在移动!");
                                        continue;
                                    }

                                    IoC.Get<SemiMotion>().MoveToCameraFocusPos(this.SelectedHardwareDevice.Camera.Id, true, false);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            }
        }

        /// <summary>
        /// 获取步进
        /// </summary>
        /// <param name="isXClick">是否X方向按下</param>
        /// <param name="isPMove">是否P方向步进</param>
        /// <returns>步进</returns>
        private Tuple<double, double> GetStepDistance(bool isXClick, bool isPMove)
        {
            try
            {
                this.InitializeResource();
                double currentAngle = GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_Theta));
                if (Math.Abs(currentAngle - waferInfo.AngleCH1) < 45)
                {
                    return new Tuple<double, double>(waferInfo.StepCH2, waferInfo.StepCH1);
                }
                else
                {
                    return new Tuple<double, double>(waferInfo.StepCH1, waferInfo.StepCH2);
                }
            }
            catch (Exception)
            {
                return new Tuple<double, double>(0, 0);
            }
        }

        #endregion

        #region Destruct Function

        #endregion

    }

    /// <summary>
    /// 相机标定内部控件VM
    /// </summary>
    public partial class CameraCalibPartViewModel
    {
        #region Fields

        private MatchSelectViewModel matchSelevtVM;
        private CCDCalibViewModel ccdCalibVM;
        private CameraFuseViewModel cameraFuseVM;
        private RotateCenterViewModel rotateCenterVM;

        #endregion

        #region Porpertys

        /// <summary>
        /// 视觉控件
        /// </summary>
        public CameraVisionViewModel CameraVision { get; set; }

        /// <summary>
        /// 选择模版
        /// </summary>
        public MatchSelectViewModel MatchSelectVM
        {
            get => matchSelevtVM;
            set
            {
                matchSelevtVM = value;
                NotifyOfPropertyChange();
            }
        }

        /// <summary>
        /// 标定CCD
        /// </summary>
        public CCDCalibViewModel CCDCalibVM
        {
            get => ccdCalibVM;
            set
            {
                ccdCalibVM = value;
                NotifyOfPropertyChange();
            }
        }

        /// <summary>
        /// 相机融合标定
        /// </summary>
        public CameraFuseViewModel CameraFuseVM
        {
            get { return cameraFuseVM; }
            set { cameraFuseVM = value; }
        }

        /// <summary>
        /// 旋转中心标定
        /// </summary>
        public RotateCenterViewModel RotateCenterVM
        {
            get { return rotateCenterVM; }
            set { rotateCenterVM = value; }
        }

        #endregion

        #region Initialize Function

        #endregion

        #region Public Function

        /// <summary>
        /// 初始化VM
        /// </summary>
        /// <param name="plist">参数</param>
        public void InitVM(IParamList plist)
        {
            try
            {
                paramList = plist;
                MatchSelectVM = new MatchSelectViewModel(this, plist, _cameraCalibParam);
                CCDCalibVM = new CCDCalibViewModel(this, plist, _cameraCalibParam);
                RotateCenterVM = new RotateCenterViewModel(this, plist, _rotateCenterCalibParam, _motionCalibParam);
                CameraFuseVM = new CameraFuseViewModel(this, plist, _cameraFusionParam, _motionCalibParam);
                MatchSelectVM.UsedProjectFocusMethod = true;

                //将本类中的属性与抽象类中的IsEnable变化建立联系
                BindIsEnable(MatchSelectVM, MatchSelectVM.EnableNotify);
                BindIsEnable(CCDCalibVM, CCDCalibVM.EnableNotify);
                BindIsEnable(RotateCenterVM, RotateCenterVM.EnableNotify);
                BindIsEnable(CameraFuseVM, CameraFuseVM.EnableNotify);
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 完成事件
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="args">参数</param>
        public void SaveModel(object sender, FunctionEventArgs<object> args)
        {
            _cameraCalibParam.Write();
            _motionCalibParam.Write();
            _cameraFusionParam.Write();
            _rotateCenterCalibParam.Write();
        }

        #endregion

        #region Private Function

        private void BindIsEnable(AbstractFrameViewModel sender, List<string> nameList)
        {
            this.Bind(vm => vm.IsEnable, //EnableChanged
                (s, e) =>
                {
                    if (nameList != null)
                    {
                        foreach (var name in nameList)
                        {
                            sender.SetNotify(name);
                        }
                    }
                });
        }

        #endregion

        #region Destruct Function

        /// <summary>
        /// 析构函数
        /// </summary>
        ~CameraCalibPartViewModel()
        {
            this.switchCamCancellationTS?.Cancel();
            _cameraCalibParam.Write();
            _motionCalibParam.Write();
            _cameraFusionParam.Write();
            _rotateCenterCalibParam.Write();
        }

        #endregion

    }
}
