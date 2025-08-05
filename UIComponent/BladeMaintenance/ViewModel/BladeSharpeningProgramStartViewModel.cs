using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellControl.Tools;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.AlarmManager;
using MwFramework.Controls.PatternTemplate.View;
using MwFramework.Device;
using MwFramework.ManagerService;
using MwFramework.Procedure;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Device.BBD;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 磨刀状态
    /// </summary>
    public class BladeSharpeningProgramStartViewModel : Screen, IPage, IInjectionAware
    {
        #region Fields

        /// <summary>
        /// 业务入口
        /// </summary>
        private SDCManager _sdcManager;

        private IEventAggregator _eventAggregator;

        private SafeAxisMotion safeAxisMotion;

        /// <summary>
        /// 磨刀参数
        /// </summary>
        private BladeSharpenParameterItem _parameterItem;

        private BladeSharpeningProgramStartViewModelParameter parameter = new BladeSharpeningProgramStartViewModelParameter();

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator eventAggregator;

        private bool isModeChanging = false;
        private bool _pageEnable = true;

        #endregion

        #region Porpertys

        /// <summary>
        /// 轴移动
        /// </summary>
        public SafeAxisMotion SafeAxisMotion
        {
            get
            {
                if (safeAxisMotion == null)
                {
                    safeAxisMotion = IoC.Get<SafeAxisMotion>();
                }

                return safeAxisMotion;
            }
        }

        /// <summary>
        /// 磨刀开始界面UI参数
        /// </summary>
        public BladeSharpeningProgramStartViewModelParameter Parameter
        {
            get => parameter;
            set
            {
                parameter = value;
                NotifyOfPropertyChange(nameof(Parameter));
            }
        }

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        /// <summary>
        /// 磨刀状态
        /// </summary>
        public string Name { get; set; } = "BladeSharpeningProgramStart";

        private double _z1BBDValue = 0;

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

        #region Initialize Function

        /// <summary>
        /// 磨刀状态
        /// </summary>
        public BladeSharpeningProgramStartViewModel()
        {
            _sdcManager = SDCManager.Instance;
            eventAggregator = IoC.Get<IEventAggregator>();
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 界面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                Parameter.Z1BrokeRate = _sdcManager.DeviceManager.BBDControler.Sensor1State.SensorValue / 100.0;
                Parameter.Z2BrokeRate = _sdcManager.DeviceManager.BBDControler.Sensor2State.SensorValue / 100.0;

                Register();

                SwitchMode(WorkModel.Enable);

                RouterHelper.FootVM.NoShowToolBox();

                CameraVision.IsMenuVisibile = false;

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
                Disregister();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            if (args != null)
            {
                if (args.Length > 0)
                {
                    _parameterItem = (BladeSharpenParameterItem)(args[0] as BladeSharpenParameterItem).Clone();
                }
            }

            //此界面加载时即需给手动磨刀参数赋值
            IoC.Get<ManualSharpenDataHelper>().BladeSharpenParameterItem = _parameterItem;
            IoC.Get<ManualSharpenDataHelper>().BladeSharpeningProgramStartViewModelParameter = Parameter;
            CameraVision.focusType = FocusType.Sharpen;
        }

        private bool _executingPause = false;

        /// <summary>
        /// 磨刀暂停
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnStop(object sender, RoutedEventArgs e)
        {
            if (_executingPause)
            {
                LogService.LogShowString("磨刀暂停动作执行中，请稍后！");
                return;
            }

            //设备只要存在报警未处理则无法进行暂停继续流程动作
            var alarmManager = IoC.Get<IAlarmManager>();
            var deviceManager = DeviceManager.Instance;
            if (deviceManager.PLCControler.IsAlarm() || alarmManager.UnresolvedAlarms.Count > 0)
            {
                LogService.LogShowString("设备存在报警，请处理完报警后进行操作");
                return;
            }

            _executingPause = true;

            try
            {
                await TaskHelper.TaskRunWithoutToken("SharpenPause", () =>
                 {
                     if (SDCManager.Instance.ProcessEnter.State == ProcessState.Running)
                     {
                         LogService.LogShowString("设备暂停中，请等待磨刀暂停完成");

                         _sdcManager.ProcessEnter.Pause();

                         _sdcManager.ProcessData.LogPauseTime(true);
                     }
                     else if (SDCManager.Instance.ProcessEnter.State == ProcessState.Pause)
                     {
                         if (!SDCManager.Instance.ProcessEnter.Continue())
                         {
                             return;
                         }

                         _sdcManager.ProcessData.LogPauseTime(false);

                         LogService.LogShowString("磨刀加工恢复");
                     }
                 });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                _executingPause = false;
            }
        }

        private void ProcessEnter_FullProcessStateChanged(ProcessState obj)
        {
            if(obj == ProcessState.Pause)
            {
                //设备只要存在报警未处理则无法进行暂停继续流程动作
                var alarmManager = IoC.Get<IAlarmManager>();

                if (!_sdcManager.DeviceManager.PLCControler.IsAlarm() && alarmManager.UnresolvedAlarms.Count <= 0)
                {
                    CutLineItem cutLineItem = null;
                    CutLineCmdItem cutLineCmdItem = null;
                    int id = -1;

                    if (_sdcManager.CutHelper.CmdIndex >= 0 || _sdcManager.CutHelper.CmdIndex < _sdcManager.CutHelper.CutCmdData.Count)
                    {
                        cutLineCmdItem = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];

                        if (_parameterItem.BladeSharpenMainAxis == Models.EnumType.MainAxis.Z1)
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
                    if (IoC.Get<ProcessTempData>().OnCutStepEvent.WaitOne(10))
                    {
                        //跳转到磨刀暂停界面
                        RouterHelper.Jump(RouterHelper.SharpenPause, cutLineItem, _parameterItem, cutLineCmdItem, Parameter);
                    }
                }
            }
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
            }
        }
        #endregion

        #region Private Function

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            _sdcManager.DeviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
            _sdcManager.DeviceManager.BBDControler.LightValueChange += BBDControler_LightValueChange;
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        public void Disregister()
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
            if (isZ1)
            {
                Parameter.Z1BrokeRate = value / 100.0;
            }
            else
            {
                Parameter.Z2BrokeRate = value / 100.0;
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
                    this.BBDDevice.SwitchModel(modelIndex, 10);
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

        #region Destruct Function

        /// <summary>
        /// 析构函数
        /// </summary>
        ~BladeSharpeningProgramStartViewModel()
        {
            _sdcManager.DeviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
            _sdcManager.ProcessEnter.StepSolverStateChanged -= ProcessEnter_FullProcessStateChanged;
        }

        #endregion

    }

    /// <summary>
    /// 磨刀中界面参数
    /// </summary>
    public class BladeSharpeningProgramStartViewModelParameter : PropertyChangedBase
    {
        private double z1Height;

        /// <summary>
        /// Z1刀高
        /// </summary>
        public double Z1Height
        {
            get { return z1Height; }
            set { z1Height = value; NotifyOfPropertyChange(nameof(Z1Height)); }
        }

        private double z2Height;

        /// <summary>
        /// Z2刀高
        /// </summary>
        public double Z2Height
        {
            get { return z2Height; }
            set { z2Height = value; NotifyOfPropertyChange(nameof(Z2Height)); }
        }

        private double cutSpeed;

        /// <summary>
        /// 切割速度
        /// </summary>
        public double CutSpeed
        {
            get { return cutSpeed; }
            set { cutSpeed = value; NotifyOfPropertyChange(nameof(CutSpeed)); }
        }

        private int cutIndex;

        /// <summary>
        /// 当前切割ID
        /// </summary>
        public int CutIndex
        {
            get { return cutIndex; }
            set { cutIndex = value; NotifyOfPropertyChange(nameof(CutIndex)); }
        }

        private int cutCount;

        /// <summary>
        /// 切割总条数
        /// </summary>
        public int CutCount
        {
            get { return cutCount; }
            set { cutCount = value; NotifyOfPropertyChange(nameof(CutCount)); }
        }

        private double z1BrokeRate;

        /// <summary>
        /// Z1刀破损率
        /// </summary>
        public double Z1BrokeRate
        {
            get { return z1BrokeRate; }
            set { z1BrokeRate = value; NotifyOfPropertyChange(nameof(Z1BrokeRate)); }
        }

        private double z2BrokeRate;

        /// <summary>
        /// Z1刀破损率
        /// </summary>
        public double Z2BrokeRate
        {
            get { return z2BrokeRate; }
            set { z2BrokeRate = value; NotifyOfPropertyChange(nameof(Z2BrokeRate)); }
        }

        private double baselineWidth;

        /// <summary>
        /// 基准线宽度
        /// </summary>
        public double BaselineWidth
        {
            get { return baselineWidth; }
            set { baselineWidth = value; NotifyOfPropertyChange(nameof(BaselineWidth)); }
        }
    }
}