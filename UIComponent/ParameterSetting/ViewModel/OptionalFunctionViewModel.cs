using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.Device.Drivers;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.ManufacturerMaintenance;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter.System.ExtendFunction;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace MXSDC2023.UIComponent.ParameterSetting.ViewModel
{
    /// <summary>
    /// 选配功能VM
    /// </summary>
    public class OptionalFunctionViewModel : Screen, IPage, IHandle<PermissionsParameter>
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private DeviceManager _deviceManager;
        private SetupSafeParameter _setupSafeParam;
        private ScannerParameter _scannerParam;
        private CleaningParameterItem _cleaningParam;
        private SDCManager _sdcManager;
        private IEventAggregator _eventAggregator;
        private Visibility altimetrySafetyVisib = Visibility.Visible;
        private Visibility ctCleanSafetyVisib = Visibility.Visible;
        private Visibility stCleanSafetyVisib = Visibility.Visible;
        private Visibility frameIdReaderVisib = Visibility.Visible;
        private bool _pageEnable = true;
        private AxisMoveParamItem thetaAxisParameter;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "OptionalFunction";

        /// <summary>
        /// 测高安全参数隐藏
        /// </summary>
        public Visibility AltimetrySafetyVisib
        {
            get { return altimetrySafetyVisib; }
            set { altimetrySafetyVisib = value; NotifyOfPropertyChange(nameof(AltimetrySafetyVisib)); }
        }


        /// <summary>
        /// 测高安全参数隐藏
        /// </summary>
        public Visibility CTCleanSafetyVisib
        {
            get { return ctCleanSafetyVisib; }
            set { ctCleanSafetyVisib = value; NotifyOfPropertyChange(nameof(CTCleanSafetyVisib)); }
        }


        /// <summary>
        /// 测高安全参数隐藏
        /// </summary>
        public Visibility STCleanSafetyVisib
        {
            get { return stCleanSafetyVisib; }
            set { stCleanSafetyVisib = value; NotifyOfPropertyChange(nameof(STCleanSafetyVisib)); }
        }


        /// <summary>
        /// 测高安全参数隐藏
        /// </summary>
        public Visibility FrameIdReaderVisib
        {
            get { return frameIdReaderVisib; }
            set { frameIdReaderVisib = value; NotifyOfPropertyChange(nameof(FrameIdReaderVisib)); }
        }

        /// <summary>
        /// 测高安全参数
        /// </summary>
        public SetupSafeParameter SetupSafeParam
        {
            get => _setupSafeParam;
            set
            {
                _setupSafeParam = value;
                OnPropertyChanged(nameof(SetupSafeParam));
            }
        }

        /// <summary>
        /// 扫码枪参数
        /// </summary>
        public ScannerParameter ScannerParam
        {
            get => _scannerParam;
            set
            {
                _scannerParam = value;
                OnPropertyChanged(nameof(ScannerParam));
            }
        }

        /// <summary>
        /// 清洁参数
        /// </summary>
        public CleaningParameterItem CleaningParam
        {
            get => _cleaningParam;
            set
            {
                _cleaningParam = value;
                OnPropertyChanged(nameof(CleaningParam));
            }
        }

        /// <summary>
        /// Theta轴移动参数
        /// </summary>
        public AxisMoveParamItem ThetaAxisParameter
        {
            get => thetaAxisParameter;
            set
            {
                thetaAxisParameter = value;
                OnPropertyChanged(nameof(ThetaAxisParameter));
            }
        }

        /// <summary>
        /// 页面显示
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
        public OptionalFunctionViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _sdcManager = SDCManager.Instance;
            _deviceManager = DeviceManager.Instance;
            _eventAggregator = IoC.Get<IEventAggregator>();
            Register();
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            SetupSafeParam = _sdcParameter.ExtendFunctionParameter.SetupSafeItem.Clone() as SetupSafeParameter;
            ScannerParam = _sdcParameter.ExtendFunctionParameter.ScannerItem.Clone() as ScannerParameter;
            CleaningParam = _sdcParameter.CleaningParameter.Item.Clone() as CleaningParameterItem;

            MotionMoveParameter motionParam = (IoC.Get<IParameterManager>() as IParamList).GetParameter<MotionMoveParameter>();
            IAxis axis = _deviceManager.GroupService.GetAxisId((int)AxisName.Axis_Theta);
            ThetaAxisParameter = axis?.GetAxisMoveParamItem(motionParam);

            PermissionsLoad();

            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public async void SaveData(object sender, RoutedEventArgs e)
        {
            try
            {
                PageEnable = false;
                LogService.LogShowString("参数保存中，请勿操作！");

                _sdcParameter.ExtendFunctionParameter.SetupSafeItem.UpdatePartParameter(SetupSafeParam);
                _sdcParameter.ExtendFunctionParameter.ScannerItem.UpdatePartParameter(ScannerParam);
                _sdcParameter.CleaningParameter.Item.UpdatePartParameter(CleaningParam);

                _sdcParameter.ExtendFunctionParameter.SetupSafeItem = SetupSafeParam.Clone() as SetupSafeParameter;
                _sdcParameter.ExtendFunctionParameter.ScannerItem = ScannerParam.Clone() as ScannerParameter;
                _sdcParameter.CleaningParameter.Item = CleaningParam.Clone() as CleaningParameterItem;

                await TaskHelper.TaskRunWithoutToken("WaterTechniqueParam_SaveData", () =>
                {
                    _sdcManager.ParamterManager.UpLoadToPLC(_sdcParameter.ExtendFunctionParameter.ScannerItem);
                    _sdcManager.ParamterManager.UpLoadToPLC(_sdcParameter.CleaningParameter.Item);

                    //对已启用的参数栏进行参数写入
                    bool bit0 = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions.ToList().Find(w => w.ItemName == "切割水药液").Enabled;
                    bool bit1 = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions.ToList().Find(w => w.ItemName == "清洗二流体气压监测").Enabled;
                    bool bit2 = _sdcParameter.ExtendFunctionParameter.ScannerItem.BarcodeIsUsed;
                    bool bit3 = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions.ToList().Find(w => w.ItemName == "电阻率监控").Enabled;
                    bool bit4 = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions.ToList().Find(w => w.ItemName == "自制主轴").Enabled;
                    bool bit5 = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions.ToList().Find(w => w.ItemName == "高压清洗").Enabled;
                    bool bit6 = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions.ToList().Find(w => w.ItemName == "二氧化碳发泡机").Enabled;
                    bool bit7 = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions.ToList().Find(w => w.ItemName == "清洗区ESD侦测").Enabled;

                    _sdcManager.DeviceManager.PLCControler.SetRecipe1(bit0, bit1, bit2, bit3, bit4, bit5, bit6, bit7);
                });

                _sdcParameter.ExtendFunctionParameter.WriteAndCimReport();
                _sdcParameter.CleaningParameter.WriteAndCimReport();

                LogService.LogInfoProcess($"DMW,选配功能,OK");

                LogService.LogShowString("选配功能参数保存成功");
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                PageEnable = true;
            }
        }

        /// <summary>
        /// 选配功能更改通知,此方法仅更新功能启用标志
        /// </summary>
        /// <param name="message">权限消息</param>
        public void Handle(PermissionsParameter message)
        {
            bool bit0 = false, bit1 = false, bit2 = false, bit3 = false, bit4 = false, bit5 = false, bit6 = false, bit7 = false;

            if (SetupSafeParam == null || ScannerParam == null || CleaningParam == null)
            {
                SetupSafeParam = _sdcParameter.ExtendFunctionParameter.SetupSafeItem.Clone() as SetupSafeParameter;
                ScannerParam = _sdcParameter.ExtendFunctionParameter.ScannerItem.Clone() as ScannerParameter;
                CleaningParam = _sdcParameter.CleaningParameter.Item.Clone() as CleaningParameterItem;
            }

            for (int i = 0; i < message.Item.Permissions.Count; i++)
            {
                if (message.Item.Permissions[i].ItemName.Equals("8/12inch尺寸防呆") && !message.Item.Permissions[i].Enabled)
                {
                    _sdcParameter.ExtendFunctionParameter.SetupSafeItem.SetupCheckEnable = message.Item.Permissions[i].Enabled;
                    SetupSafeParam.SetupCheckEnable = message.Item.Permissions[i].Enabled;
                }
                else if (message.Item.Permissions[i].ItemName == "C/T清洁" && !message.Item.Permissions[i].Enabled)
                {
                    _sdcParameter.CleaningParameter.Item.CTCleanEnable = message.Item.Permissions[i].Enabled;
                    CleaningParam.CTCleanEnable = message.Item.Permissions[i].Enabled;
                    _sdcManager.DeviceManager.PLCControler.CloseCtClean();
                    LogService.LogDebugInfo("选配功能关闭,CT清洁功能关闭");
                }
                else if (message.Item.Permissions[i].ItemName == "S/T清洁" && !message.Item.Permissions[i].Enabled)
                {
                    _sdcParameter.CleaningParameter.Item.STCleanEnable = message.Item.Permissions[i].Enabled;
                    CleaningParam.STCleanEnable = message.Item.Permissions[i].Enabled;
                    _sdcManager.DeviceManager.PLCControler.CloseStClean();
                    LogService.LogDebugInfo("选配功能关闭,ST清洁功能关闭");
                }
                else if (message.Item.Permissions[i].ItemName == "Frame ID reader" && !message.Item.Permissions[i].Enabled)
                {
                    ScannerParam.BarcodeIsUsed = message.Item.Permissions[i].Enabled;
                    _sdcParameter.ExtendFunctionParameter.ScannerItem.BarcodeIsUsed = message.Item.Permissions[i].Enabled;
                }
                else if (message.Item.Permissions[i].ItemName == "切割水药液")
                {
                    bit0 = message.Item.Permissions[i].Enabled;
                }
                else if (message.Item.Permissions[i].ItemName == "清洗二流体气压监测")
                {
                    bit1 = message.Item.Permissions[i].Enabled;
                }
                else if (message.Item.Permissions[i].ItemName == "电阻率监控")
                {
                    bit3 = message.Item.Permissions[i].Enabled;
                }
                else if (message.Item.Permissions[i].ItemName == "自制主轴")
                {
                    bit4 = message.Item.Permissions[i].Enabled;
                }
                else if (message.Item.Permissions[i].ItemName == "高压清洗")
                {
                    bit5 = message.Item.Permissions[i].Enabled;
                }
                else if (message.Item.Permissions[i].ItemName == "二氧化碳发泡机")
                {
                    bit6 = message.Item.Permissions[i].Enabled;
                }
                else if (message.Item.Permissions[i].ItemName == "清洗区ESD侦测")
                {
                    bit7 = message.Item.Permissions[i].Enabled;
                }

                bit2 = _sdcParameter.ExtendFunctionParameter.ScannerItem.BarcodeIsUsed;
            }

            _sdcManager.DeviceManager.PLCControler.SetRecipe1(bit0, bit1, bit2, bit3, bit4, bit5, bit6, bit7);
        }

        #region 页面跳转

        /// <summary>
        /// 跳转动作角度参数页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ActionAngleParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ActionAngleParam);
        }

        /// <summary>
        /// 跳转信号灯参数页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SignalLampParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.LampParam);
        }

        /// <summary>
        /// 跳转供水参数页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void WaterTechniqueParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.WaterParam);
        }

        /// <summary>
        /// 返回功能选择页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.FunctionSelect);
        }

        /// <summary>
        /// 清洗参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GeneralCleaningParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.GeneralCleanParam);
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 选配UI初始化隐藏
        /// </summary>
        private void PermissionsLoad()
        {
            for (int i = 0; i < _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions.Count; i++)
            {
                var item = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions[i];
                if (item.ItemName.Equals("8/12inch尺寸防呆"))
                {
                    AltimetrySafetyVisib = item.Enabled ? Visibility.Visible : Visibility.Collapsed;
                }
                else if (item.ItemName == "C/T清洁")
                {
                    CTCleanSafetyVisib = item.Enabled ? Visibility.Visible : Visibility.Collapsed;
                }
                else if (item.ItemName == "S/T清洁")
                {
                    STCleanSafetyVisib = item.Enabled ? Visibility.Visible : Visibility.Collapsed;
                }
                else if (item.ItemName == "Frame ID reader")
                {
                    FrameIdReaderVisib = item.Enabled ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            _eventAggregator.Unsubscribe(this);
        }

        #endregion

        #region Destruct Function

        /// <summary>
        /// 析构
        /// </summary>
        ~OptionalFunctionViewModel()
        {
            Disregister();
        }

        #endregion

    }
}
