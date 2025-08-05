using Maxwell.SemiFramework.Data.DirectView;
using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Device;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System.Equipment;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using MXSDC2023.UIComponent.ProcessOperation.Alarm.View;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.EquipmentMaintenance.ViewModel
{
    /// <summary>
    /// 磨刀台更换VM
    /// </summary>
    public class SharpeningTableReplaceViewModel : Screen, IPage
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private bool _pageEnable = true;
        private DeviceManager _deviceManager;
        private SafeAxisMotion _safeAxisMotion;
        private Visibility _isKnifeboardOFF = Visibility.Hidden;
        private Visibility _isKnifeboardOFF2 = Visibility.Hidden;
        private bool isReleaseKnifeboard = false;
        private bool isReleaseKnifeboard2 = false;
        private bool isFixedKnifeboard = false;
        private bool isFixedKnifeboard2 = false;
        private SubCTEQParameter _subCTEQParam;
        private string _z1VacuumState = "ON";
        private string _z2VacuumState = "ON";
        private BladeSharpenMainAxisNew _selectedSharpen = BladeSharpenMainAxisNew.Z1;
        private string _sourceName = string.Empty;
        /// <summary>
        /// 1是否破过真空
        /// </summary>
        private bool isHaveRelease1 = false;
        /// <summary>
        /// 2是否破过真空
        /// </summary>
        private bool isHaveRelease2 = false;
        /// <summary>
        /// 报警数据传递类
        /// </summary>
        private AlarmVMContent _alarmVMContent;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "SharpeningTableReplace";
        
        /// <summary>
        /// 界面显示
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
        /// <summary>
        /// 主轴控制
        /// </summary>
        [Inject]
        public SpindleControler SpindleControler { get; set; }

        /// <summary>
        /// 磨刀板参数
        /// </summary>
        public SubCTEQParameter SubCTEQParam
        {
            get => this._subCTEQParam;
            set
            {
                this._subCTEQParam = value;
                OnPropertyChanged(nameof(SubCTEQParam));
            }
        }

        /// <summary>
        /// 破真空使能
        /// </summary>
        public Visibility IsKnifeboardOFF
        {
            get => _isKnifeboardOFF;
            set
            {
                _isKnifeboardOFF = value;
                OnPropertyChanged(nameof(IsKnifeboardOFF));
            }
        }

        /// <summary>
        /// 破真空2使能
        /// </summary>
        public Visibility IsKnifeboardOFF2
        {
            get => _isKnifeboardOFF2;
            set
            {
                _isKnifeboardOFF2 = value;
                OnPropertyChanged(nameof(IsKnifeboardOFF2));
            }
        }

        /// <summary>
        /// Z1真空状态
        /// </summary>
        public string Z1VacuumState
        {
            get => this._z1VacuumState;
            set
            {
                this._z1VacuumState = value;
                OnPropertyChanged(nameof(Z1VacuumState));
            }
        }

        /// <summary>
        /// Z2真空状态
        /// </summary>
        public string Z2VacuumState
        {
            get => this._z2VacuumState;
            set
            {
                this._z2VacuumState = value;
                OnPropertyChanged(nameof(Z2VacuumState));
            }
        }

        /// <summary>
        /// 页面选择的磨刀台
        /// </summary>
        public BladeSharpenMainAxisNew SelectedSharpen
        {
            get => this._selectedSharpen;
            set
            {
                this._selectedSharpen = value;
                OnPropertyChanged(nameof(SelectedSharpen));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public SharpeningTableReplaceViewModel()
        {
            _deviceManager = SDCManager.Instance.DeviceManager;
            _safeAxisMotion = IoC.Get<SafeAxisMotion>();
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                MoveToExchange();
                UIDataInitial();
                SubCTEQParam = this._sdcParameter.EquipmentParameter.SubCTEQParameter.Clone() as SubCTEQParameter;
                Register();

                RouterHelper.FootVM.NoShowToolBox();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面注销
        /// </summary>
        public void UnloadView()
        {
            Disregister();
        }

        /// <summary>
        /// 移动到更换位置
        /// </summary>
        public async void MoveToExchange()
        {
            try
            {
                await TaskHelper.TaskRunWithoutToken("MoveToExchange",() =>
                {
                    PageEnable = false;
                    IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                    LogService.LogShowString("磨刀台更换界面打开，磨刀台更换位置移动中...");
                    // 主轴停止
                    _deviceManager.GetAxisByName(AxisName.Axis_Main_1).StopMove();
                    _deviceManager.GetAxisByName(AxisName.Axis_Main_2).StopMove();
                    _deviceManager.PLCControler.LockSafeDoor();
                    Thread.Sleep(1000);
                    if (!_deviceManager.PLCControler.IsCutSafeState(true))
                    {
                        LogService.LogShowString("切割安全门打开，请关闭后重试!");
                        return;
                    }

                    _safeAxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Z_1), 3, false);
                    LogService.LogDebugInfo("绝对移动指令Z1轴位置3");
                    _safeAxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Z_2), 3, false);
                    LogService.LogDebugInfo("绝对移动指令Z2轴位置3");
                    _deviceManager.GetAxisByName(AxisName.Axis_Z_1).WaitPosition(60 * 1000);
                    _deviceManager.GetAxisByName(AxisName.Axis_Z_2).WaitPosition(60 * 1000);

                    //移动至磨刀板更换位置
                    _safeAxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_X), _sdcParameter.ExtendFunctionParameter.SubCTExItem.BoardChangeX, false);
                    _deviceManager.GetAxisByName(AxisName.Axis_X).WaitPosition(60 * 1000);

                    _deviceManager.SpindleControler.MainAxisStop(_deviceManager.GetAxisByName(AxisName.Axis_Main_1));
                    _deviceManager.SpindleControler.MainAxisStop(_deviceManager.GetAxisByName(AxisName.Axis_Main_2));
                    if (!_deviceManager.GetAxisByName(AxisName.Axis_Main_1).State.Moving && !_deviceManager.GetAxisByName(AxisName.Axis_Main_2).State.Moving)
                    {
                        _deviceManager.PLCControler.UnlockCutDoor();
                        _deviceManager.PLCControler.UnlockLoadDoor();
                        LogService.LogShowString("磨刀台更换界面打开，磨刀台更换位置移动完成。");
                    }
                    else
                    {
                        LogService.LogShowString("主轴停止失败，安全门打开失败！");
                        return;
                    }
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
                //LogService.LogShowString(string.Empty);
                PageEnable = true;
            }
        }

        /// <summary>
        /// 磨刀台1破真空
        /// </summary>
        public async void BtnReleaseKnifeboardClick()
        {
            try
            {
                if (this.isReleaseKnifeboard)
                {
                    LogService.LogShowString("正在执行破真空，请稍后！");
                    return;
                }               
                if(await this.ReleaseKnifeboardAsync())
                    IsKnifeboardOFF = Visibility.Visible;
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 磨刀台2破真空
        /// </summary>
        public async void BtnReleaseKnifeboardClick2()
        {
            try
            {
                if (this.isReleaseKnifeboard2)
                {
                    LogService.LogShowString("正在执行破真空，请稍后！");
                    return;
                }
                if (await this.ReleaseKnifeboardAsync2())
                {
                    IsKnifeboardOFF2 = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 磨刀台1真空吸
        /// </summary>
        public async void BtnFixedKnifeboardClick()
        {
            try
            {
                if (this.isFixedKnifeboard)
                {
                    LogService.LogShowString("正在执行吸真空，请稍后！");
                    return;
                }

                if(await this.FixedKnifeboardAsync())
                    IsKnifeboardOFF = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 磨刀台2真空吸
        /// </summary>
        public async void BtnFixedKnifeboardClick2()
        {
            try
            {
                if (this.isFixedKnifeboard2)
                {
                    LogService.LogShowString("正在执行吸真空，请稍后！");
                    return;
                }

                if(await this.FixedKnifeboardAsync2())
                    IsKnifeboardOFF2 = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 磨刀板更换完成
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Finished(object sender, RoutedEventArgs e)
        {
            try
            {
                //判断真空状态进行提示
                if (SelectedSharpen != BladeSharpenMainAxisNew.Z1)
                {
                    //对Z2真空状态进行判断
                    if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_22)
                    {
                        LogService.LogShowString("Z2轴磨刀板真空未吸附，请检查真空状态后操作");
                        return;
                    }
                }

                if (SelectedSharpen != BladeSharpenMainAxisNew.Z2)
                {
                    //对Z1真空状态进行判断
                    if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_20)
                    {
                        LogService.LogShowString("Z1轴磨刀板真空未吸附，请检查真空状态后操作");
                        return;
                    }
                }

                if (SelectedSharpen != BladeSharpenMainAxisNew.Z1)
                {
                    if (!isHaveRelease2)
                    {
                        LogService.LogShowString("Z2轴磨刀板未破真空，保存无效！");
                        return;
                    }
                    else
                    {
                        this._sdcParameter.EquipmentParameter.SubCTEQParameter.Z2SubCTStartPos = -1;
                        this._sdcParameter.BladeSetupParameter.Z2SetupInformation.SubCTStartNub = 0;
                        this._sdcParameter.BladeSetupParameter.Z2SetupInformation.SubCTStartPos = -1;
                    }
                }

                if (SelectedSharpen != BladeSharpenMainAxisNew.Z2)
                {
                    if (!isHaveRelease1)
                    {
                        LogService.LogShowString("Z1轴磨刀板未破真空，保存无效！");
                        return;
                    }
                    else
                    {
                        this._sdcParameter.EquipmentParameter.SubCTEQParameter.Z1SubCTStartPos = -1;
                        this._sdcParameter.BladeSetupParameter.Z1SetupInformation.SubCTStartNub = 0;
                        this._sdcParameter.BladeSetupParameter.Z1SetupInformation.SubCTStartPos = -1;
                    }
                }

                ParameterManager.Instance.CalcSharpenSurplus();

                /*磨刀板替换后UI刷新*/
                SubCTEQParam.Z1SharpenSurplus = this._sdcParameter.EquipmentParameter.SubCTEQParameter.Z1SharpenSurplus;
                SubCTEQParam.Z2SharpenSurplus = this._sdcParameter.EquipmentParameter.SubCTEQParameter.Z2SharpenSurplus;
                this._sdcParameter.EquipmentParameter.WriteAndCimReport();
                this._sdcParameter.BladeSetupParameter.WriteAndCimReport();
                LogService.LogShowString("磨刀板更换成功！");
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 界面弹出时触发
        /// </summary>
        /// <param name="args">弹出界面时传入信息</param>
        public void BeforePush(params object[] args)
        {
            isHaveRelease1 = false;
            isHaveRelease2 = false;
            if (args == null || args.Length > 0)
            {
                _sourceName = args[0].ToString();
                if (args.Length > 1 && args[1] is AlarmVMContent vMContent)
                {
                    _alarmVMContent = vMContent;
                }
            }
            else
            {
                _sourceName = string.Empty;
                _alarmVMContent = null;
            }
        }

        #region 页面跳转

        /// <summary>
        /// 返回设备维护首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_sourceName) && _sourceName.Equals("SharpenAlarmHandle"))
            {
                RouterHelper.Push(RouterHelper.SharpenHandle, _alarmVMContent);
            }
            else if (!string.IsNullOrEmpty(_sourceName) && _sourceName.Equals("AutoSharpenPauseView"))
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
                RouterHelper.Push(RouterHelper.AutoSharpenPause, _alarmVMContent, true);
            }
            else
            {
                RouterHelper.Jump(RouterHelper.EQPMaintHome);
            }
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
        }

        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_20))
            {
                Z1VacuumState = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_20 ? "ON" : "OFF";
            }

            if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_22))
            {
                Z2VacuumState = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_22 ? "ON" : "OFF";
            }
        }

        /// <summary>
        /// 初始加载UI数据
        /// </summary>
        private void UIDataInitial()
        {
            Z1VacuumState = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_20 ? "ON" : "OFF";
            Z2VacuumState = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_22 ? "ON" : "OFF";
            IsKnifeboardOFF = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_20 ? Visibility.Collapsed : Visibility.Visible;
            IsKnifeboardOFF2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_22 ? Visibility.Collapsed : Visibility.Visible;
            ParameterManager.Instance.CalcSharpenSurplus();
        }

        /// <summary>
        /// 磨刀板1破真空
        /// </summary>
        private async Task<bool> ReleaseKnifeboardAsync()
        {

            this.isReleaseKnifeboard = true;
            var res = true;
            await TaskHelper.TaskRunWithoutToken("ReleaseKnifeboard1", () =>
            {
                try
                {
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_20", false);

                    Thread.Sleep(30);
                    Thread.Sleep(200);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_21", true);
                    Thread.Sleep(50);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_21", false);

                    var tick = 0;
                    while (tick < 60 * 20)
                    {
                        if (DeviceManager.Instance.PLCControler.IsAlarmOrWarning())
                        {
                            res = false;
                            break;
                        }

                        if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_21)
                        {
                            LogService.LogDebugInfo("磨刀板1破真空完成");
                            break;
                        }
                        Thread.Sleep(50);
                        tick++;
                    }
                    isHaveRelease1 = true;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    this.isReleaseKnifeboard = false;
                }
            });
            return res;
        }

        /// <summary>
        /// 磨刀板2破真空
        /// </summary>
        private async Task<bool> ReleaseKnifeboardAsync2()
        {

            this.isReleaseKnifeboard2 = true;
            var res = true;
            await TaskHelper.TaskRunWithoutToken("ReleaseKnifeboard2", () =>
            {
                try
                {
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_22", false);

                    Thread.Sleep(30);
                    Thread.Sleep(200);

                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_23", true);
                    Thread.Sleep(50);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_23", false);

                    var tick = 0;
                    while (tick < 60 * 20)
                    {
                        if (DeviceManager.Instance.PLCControler.IsAlarmOrWarning())
                        {
                            res = false ;
                            break;
                        }

                        if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_23)
                        {
                            LogService.LogDebugInfo("磨刀板2破真空完成");
                            break;
                        }
                        Thread.Sleep(50);
                        tick++;
                    }
                    isHaveRelease2 = true;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    this.isReleaseKnifeboard2 = false;
                }
            });
            return res;
        }

        /// <summary>
        /// 磨刀板1吸真空
        /// </summary>
        private async Task<bool> FixedKnifeboardAsync()
        {

            this.isFixedKnifeboard = true;
            var res = true;
            await TaskHelper.TaskRunWithoutToken("FixedKnifeboard1", () =>
            {
                try
                {
                    //关闭破真空
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_21", false);
                    Thread.Sleep(30);
                    Thread.Sleep(200);

                    //执行吸真空
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_20", true);
                    Thread.Sleep(50);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_20", false);

                    var tick = 0;
                    while (tick < 60 * 20)
                    {
                        if (DeviceManager.Instance.PLCControler.IsAlarmOrWarning())
                        {
                            res = false;
                            break;
                        }

                        if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_20)
                        {
                            LogService.LogDebugInfo("磨刀板1吸真空完成");
                            break;
                        }
                        Thread.Sleep(50);
                        tick++;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    this.isFixedKnifeboard = false;
                }
            });
            return res;
        }

        /// <summary>
        /// 磨刀板2吸真空
        /// </summary>
        private async Task<bool> FixedKnifeboardAsync2()
        {

            this.isFixedKnifeboard2 = true;
            var res = true;
            await TaskHelper.TaskRunWithoutToken("FixedKnifeboard2", () =>
            {
                try
                {
                    //关闭破真空
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_23", false);
                    Thread.Sleep(30);
                    Thread.Sleep(200);

                    //执行吸真空
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_22", true);
                    Thread.Sleep(50);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_22", false);

                    var tick = 0;
                    while (tick < 60 * 20)
                    {
                        if (DeviceManager.Instance.PLCControler.IsAlarmOrWarning())
                        {
                            res = false;
                            break;
                        }

                        if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_22)
                        {
                            LogService.LogDebugInfo("磨刀板2吸真空完成");
                            break;
                        }
                        Thread.Sleep(50);
                        tick++;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    this.isFixedKnifeboard2 = false;
                }
            });
            return res;
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
