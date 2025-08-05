using Maxwell.SemiFramework.Data.Parameters;
using Maxwell.SemiFramework.Data;
using Maxwell.SemiFramework.Models.CommonAction;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Align;
using MXSDC2023.Common;
using MXSDC2023.UIComponent.ManualOperation.View;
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
using Maxwell.SemiFramework.Data.SemiTermDef;
using MXSDC2023.Models.ProcessData;
using MwFramework.Controls.PatternTemplate.View;
using MwFramework.ManagerService;
using MXSDC2023.BLL.ParameterOperator;
using System.IO;
using Maxwell.SemiFramework.Data.Recipes;
using MwFramework.Device;
using MXSDC2023.UIComponent.UIHelper;
using MXSDC2023.BLL.SemiFramework;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using Maxwell.SemiFramework.Data.Interfaces;

namespace MXSDC2023.UIComponent.ManualOperation.ViewModel
{
    /// <summary>
    /// 单向对准
    /// </summary>
    public class UnidirectionalAlignmentViewModel : Screen, IPage, IInjectionAware
    {
        #region Fields

        /// <summary>
        /// 上一页页面名称
        /// </summary>
        private string _prePageName;

        /// <summary>
        /// SDC管理
        /// </summary>
        private SDCManager _sdcManager = null;

        /// <summary>
        /// 角度调整
        /// </summary>
        private ThetaAdjustAction _thetaAdjust;

        private string _sharpenSelectId;

        /// <summary>
        /// 对焦相机焦距
        /// </summary>

        private double _cameraFocus = double.NaN;

        private IParameterManager parameterFile;


        #region 倍率切换

        /// <summary>
        /// 正在执行动作
        /// </summary>
        private bool _isMoving = false;

        /// <summary>
        /// 是否执行过手动拉直
        /// </summary>
        private bool _isThetaAdjusted;

        /// <summary>
        /// 是否确认过切割点
        /// </summary>
        private bool _isPointConfirmed;
        #endregion

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "UnidirectionalAlignment";

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        /// <summary>
        /// 通道参数
        /// </summary>
        public ProcessTempData ProcessData { get => SDCManager.Instance.ProcessData; }

        private string _cameraName = string.Empty;

        /// <summary>
        /// 相机名称
        /// </summary>
        public string CameraName
        {
            get => _cameraName;
            set
            {
                _cameraName = value;
                NotifyOfPropertyChange(nameof(CameraName));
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
                OnPropertyChanged(nameof(PageEnable));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="parameterFile">平台参数管控</param>
        public UnidirectionalAlignmentViewModel(IParameterManager parameterFile)
        {
            _sdcManager = SDCManager.Instance;
            this.parameterFile = parameterFile;
            _thetaAdjust = new ThetaAdjustAction(parameterFile, false);
            _thetaAdjust.RefreshRunningStatus -= ThetaAdjust_RefreshRunningStatus;
            _thetaAdjust.RefreshRunningStatus += ThetaAdjust_RefreshRunningStatus;

            //ProcessData = _sdcManager.ProcessData;
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 页面转入前处理
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            _prePageName = args[0].ToString();

            if (args.Length > 1 && args[1] != null)
            {
                _sharpenSelectId = args[1]?.ToString();
            }

      
            /*每次从手动切割界面跳转需要重新拉直*/
            if (_prePageName.Equals("SemiAutoCutting"))
            {
                _isThetaAdjusted = false;
                CameraVision.focusType = FocusType.Normal;
            }
            else if (_prePageName == RouterHelper.SharpenFormula)
            {
                CameraVision.focusType = FocusType.Sharpen;
      
               // ViewStateTransferHelper.IsDressOperate = true;

                //当从磨刀界面切入时进行过对焦动作后缓存对焦数据作为相机切换的焦点位置
                RefreshDataManager.Instance.RefreshFocusResultEvent -= RefreshDataManager_RefreshFocusResultEvent;
                RefreshDataManager.Instance.RefreshFocusResultEvent += RefreshDataManager_RefreshFocusResultEvent;
            }

            _isPointConfirmed = false;

            //移动至左侧位置
            // fix B03728 【新UI】【手动磨刀】进入手动磨刀单项对准界面，调整位置之后进入光量等界面，退出后，再次回到单项对准左点位置，且磨刀板拉直行程调用为程式设定直径行程
            // 由之前的OnviewLoaded() 移动到此处 只有从外部导航到这个页面才移动
            MoveToInitialPos();

        }

        /// <summary>
        /// 返回
        /// </summary>
        public void GoBack()
        {
            if (_isMoving)
            {
                LogService.LogShowString("动作执行中！");
                return;
            }

            _thetaAdjust.ResetData();

           // ViewStateTransferHelper.IsDressOperate = false;

            RouterHelper.Jump(_prePageName);
        }

        /// <summary>
        /// 页面切回磨刀程式
        /// </summary>
        public void EnterAction()
        {
            try
            {
                //增加防呆判断
                if (_thetaAdjust != null)
                {
                    if (_thetaAdjust.IsRunning)
                    {
                        LogService.LogShowString("角度拉直动作未执行完成，无法保存数据");
                        return;
                    }
                }

                if (_isMoving)
                {
                    LogService.LogShowString("动作执行中！");
                    return;
                }

                if (!SDCManager.Instance.DeviceManager.PLCControler.IsStageVacuumOn())
                {
                    LogService.LogShowString("台盘无真空吸附，请确认台盘产品状态");
                    return;
                }

                //匹配当前应用配方
                var paramList = IoC.Get<IParameterManager>() as IParamList;
                var recipes = paramList.GetParameter<Recipes>();
                RecipeItem recipeItem = recipes.Items.Find(x => x.PPID == recipes.CurrentRecipeName);

                string recipeParentPath = "Recipes";

                if (recipeItem != null)
                {
                    recipeParentPath = recipeItem.ParentPath;
                }

                string recipePath = Path.Combine(recipeParentPath, Path.GetFileName(IoC.Get<IRecipeService>().CurApplyRecipePath));

                MwFramework.Device.IAxis axisY1 = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);
                MwFramework.Device.IAxis axisTheta = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Theta);

                double y1Pos = SDCManager.Instance.DeviceManager.AxisMotion.GetAxisCurrentPos(axisY1);
                double thetaPos = SDCManager.Instance.DeviceManager.AxisMotion.GetAxisCurrentPos(axisTheta);

                if (_prePageName.Equals("SemiAutoCutting"))
                {
                    if (CameraVision.Device != _sdcManager.DeviceManager.GetLowHighDeviceGroup(false))
                    {
                        LogService.LogShowString("当前观测相机非精定位相机，请重新选取首刀切割点");
                        return;
                    }

                    LogService.LogInfoProcess($"ALM,{recipePath},{ProcessData.UIShowChannel},{y1Pos:f5},{thetaPos:f5}");

                    _isPointConfirmed = true;

                    //只要进行过手动确认Enter后即认为进行过人工干预Theta拉直
                    RouterHelper.Jump(RouterHelper.SemiAutoCut, GetCurrentPoint(), _isPointConfirmed);
                }
                else
                {
                    if (CameraVision.Device != _sdcManager.DeviceManager.GetLowHighDeviceGroup(false))
                    {
                        LogService.LogShowString("当前观测相机非精定位相机，请重新选取磨刀起始点");
                        return;
                    }

                    LogService.LogInfoProcess($"ALM,{recipePath},{ProcessData.UIShowChannel},{y1Pos:f5},{thetaPos:f5}");

                    _isPointConfirmed = true;

                    //ViewStateTransferHelper.IsDressOperate = false;

                    RouterHelper.Jump(RouterHelper.SharpenFormula, _sharpenSelectId, GetCurrentPoint(), _isThetaAdjusted);
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            //初始化操作低倍
            var hardwareDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
            _thetaAdjust.ResetData();
            double? _diameter = null;
            if (_prePageName == RouterHelper.SharpenFormula)
            {
                var selBladeSharpenParameter = _sdcManager.ParamterManager.Parameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == _sdcManager.ParamterManager.Parameter.BladeSharpenParameter.Item.SelectedID);

                _diameter = selBladeSharpenParameter.XLength;
            }
            _thetaAdjust.InitialData(_sdcManager.DeviceManager.GetLowHighDeviceGroup(false), _diameter);
            CameraName = hardwareDevice.Camera.Name;



            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面卸载
        /// </summary>
        /// <param name="sender">界面源</param>
        /// <param name="e">路由事件</param>
        public void UnidirectionalAlignmentView_Unloaded(object sender, RoutedEventArgs e)
        {
            RefreshDataManager.Instance.RefreshFocusResultEvent -= RefreshDataManager_RefreshFocusResultEvent;
        }

        /// <summary>
        /// 相机基准线减小
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnDecreaseCameraBaseLineStartMouseDown(object sender, MouseButtonEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.DecreaseBaseLine();
        }

        /// <summary>
        /// 相机基准线减小停止
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnCameraBaseStopChange(object sender, MouseEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.TerminateChangeBaseLine();
        }

        /// <summary>
        /// 相机基准线扩大
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnIncreaseCameraBaseLineMouseDown(object sender, MouseButtonEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.IncreaseBaseLineWidth();
        }

        /// <summary>
        /// 调整光亮
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void LightAdjustmentCmd(object sender, RoutedEventArgs e)
        {
            var focustype = _prePageName.Equals("SemiAutoCutting") ? FocusType.Normal : FocusType.Sharpen;

            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, focustype);
        }

        /// <summary>
        /// Theta角度
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnThetaAlignClick(object sender, RoutedEventArgs e)
        {
            try
            {
                _thetaAdjust.ThetaAdjust();
                _isThetaAdjusted = true;
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 倍率切换
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnCameraChangeClick(object sender, RoutedEventArgs e)
        {
            if (_isMoving)
            {
                LogService.LogShowString("正在执行轴移动请稍后！");
                return;
            }

            _isMoving = true;

            try
            {
                TaskHelper.TaskRunWithoutToken("CameraChange",() =>
                {
                    SwitchCamera();
                }, () =>
                {
                    _isMoving = false;
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 自动聚焦(修改为弹出对焦界面 无需进行相机移动至焦点操作)
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void FocusAdjustmentCmd(object sender, RoutedEventArgs e)
        {
            if (_isMoving)
            {
                LogService.LogShowString("正在执行轴移动请稍后！");
                return;
            }

            if (CameraVision.Device == _sdcManager.DeviceManager.GetLowHighDeviceGroup(true))
            {
                LogService.LogShowString("当前观测相机为粗定位相机，无法进行对焦动作");
                return;
            }

            /*每次从手动切割界面跳转需要重新拉直*/
            if (_prePageName.Equals("SemiAutoCutting"))
            {
                RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVision.Device, false, FocusType.Normal);
            }
            else if (_prePageName == RouterHelper.SharpenFormula)
            {
                RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVision.Device, false, FocusType.Sharpen);
            }

        }
        #endregion

        #region Private Function

        /// <summary>
        /// 角度调整状态变化
        /// </summary>
        /// <param name="value">运行中/结束运行</param>
        private void ThetaAdjust_RefreshRunningStatus(bool value)
        {
            _isMoving = value;
        }

        /// <summary>
        /// 转换相机
        /// </summary>
        private void SwitchCamera()
        {
            HardwareDevice sourceDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
            HardwareDevice targetDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);

            if (CameraVision.Device == _sdcManager.DeviceManager.GetLowHighDeviceGroup(true))
            {
                sourceDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
                targetDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
            }
            else
            {
                sourceDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
                targetDevice = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);
            }

            try
            {
                CameraVision.Device = targetDevice;

                SemiFrameManager.Instance.SafeMotorMotion.SyncSafeChangeCamera(sourceDevice.Camera.Id, targetDevice.Camera.Id, false, ViewStateTransferHelper.IsDressOperate ? FocusType.Sharpen : FocusType.Normal, true);

                ////移动至目标相机焦点
                //if(!double.IsNaN(_cameraFocus))
                //{
                //    if (targetDevice.Camera.Id == _sdcManager.DeviceManager.GetLowHighDeviceGroup(false).Camera.Id)
                //    {
                //        _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(targetDevice.AxisZ, _cameraFocus, true);
                //    }
                //    else
                //    {
                //        double offsetZ = _sdcManager.ParamterManager.Parameter.VisionSetting.LowItem.CameraFocus - _sdcManager.ParamterManager.Parameter.VisionSetting.HighItem.CameraFocus;

                //        _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(targetDevice.AxisZ, _cameraFocus + offsetZ, true);
                //    }
                //}
                //else
                //{
                //    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(targetDevice.Camera.Id, true, false, true);
                //}

                CameraName = CameraVision.Device.Camera.Name;

                _thetaAdjust.InitialData(CameraVision.Device);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);

                CameraVision.Device = sourceDevice;
            }
        }

        /// <summary>
        /// 获取半自动切割道
        /// </summary>
        /// <returns>切割道位置</returns>
        private Point GetCurrentPoint()
        {
            double x = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X));
            double y = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1));
            Point cutPosition = new Point(x, y);

            /*坐标转高倍坐标*/
            Point realPoint = Algorithm.Instance.GetRealByRuler(DeviceManager.Instance.Camera_Hight.Camera.DeviceName, cutPosition);
            LogService.LogDebugInfo($"半自动切割确认切割道,[{cutPosition.X:f5},{cutPosition.Y:f5}]->[{realPoint.X:f5},{realPoint.Y:f5}],isThetaAdjust:{_isThetaAdjusted}");
            return realPoint;
        }

        /// <summary>
        /// 图像显示控件加载前触发
        /// </summary>
        public void ParametersInjected()
        {
            //初始化操作低倍
            CameraVision.Device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
        }

        /// <summary>
        /// 记录自动对焦数据
        /// </summary>
        /// <param name="arg1">相机ID</param>
        /// <param name="arg2">对焦位置</param>
        private void RefreshDataManager_RefreshFocusResultEvent(string arg1, double arg2)
        {
            //当判定相机为高倍相机时，更新高倍相机焦点位置作为后续切换相机的基础焦点
            if (arg1 == _sdcManager.DeviceManager.GetLowHighDeviceGroup(false).Camera.Id)
            {
                _cameraFocus = arg2;
            }
        }

        /// <summary>
        /// 重新移动至拍照位置
        /// </summary>
        private async void MoveToInitialPos()
        {
            await Task.Factory.StartNew(() =>
            {
                try
                {
                    PageEnable = false;

                    Point waferCenterRealPt = Algorithm.Instance.GetPlateRotateCenterRealPos();

                    //获取配方数据振幅
                    WaferInfoRecipe waferInfoRecipe = _sdcManager.ParamterManager.Parameter.WaferInfoItem;
                    double diameter = waferInfoRecipe.Diameter;

                    AlignInfoRecipe alignInfoRecipe = _sdcManager.ParamterManager.Parameter.AlignInfoItem;
                    double adjustPercent = alignInfoRecipe.ThetaAdjustXAmplitudePercent;

                    ChannelInfoItem channelInfoItem = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == EChannelType.CH1);

                    double angle = channelInfoItem.Angle + channelInfoItem.AngleOffset;

                    double range = diameter * adjustPercent / 100 / 2;

                    Point waferCenterRulerPt = Algorithm.Instance.GetRulerByReal(CameraVision.Device.Camera.Id, waferCenterRealPt);

                    _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(CameraVision.Device.AxisX, waferCenterRulerPt.X - range, false);
                    _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(CameraVision.Device.AxisY, waferCenterRulerPt.Y, false);

                    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(CameraVision.Device.Camera.Id, ViewStateTransferHelper.IsDressOperate ? FocusType.Sharpen : FocusType.Normal);

                    CameraVision.Device.AxisX.WaitPosition();
                    CameraVision.Device.AxisY.WaitPosition();
                }
                catch (Exception ex)
                {
                    //LoggerProxyService.Instance.LoggerException(ex);
                    //MessageBox.Show(ex.Message);
                    LogService.LogInfoException(ex, true);
                }
                finally
                {
                    PageEnable = true;
                }
            });
        }
        #endregion

        #region Destruct Function

        /// <summary>
        /// 析构函数
        /// </summary>
        ~UnidirectionalAlignmentViewModel()
        {
            if (_thetaAdjust != null)
            {
                _thetaAdjust.RefreshRunningStatus -= ThetaAdjust_RefreshRunningStatus;
            }
        }

        #endregion
    }
}
