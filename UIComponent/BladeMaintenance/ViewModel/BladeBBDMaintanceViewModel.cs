using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Maxwell.SemiFramework.Data.DirectView;
using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Device.BBD;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.Parameter;
using Stylet;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// BBD调整VM
    /// </summary>
    public class BladeBBDMaintanceViewModel : Screen, IPage
    {
        /// <summary>
        /// 构造器
        /// </summary>
        public BladeBBDMaintanceViewModel()
        {
            deviceManager = DeviceManager.Instance;
            _sdcManager = SDCManager.Instance;
            _safeAxisMotion = IoC.Get<SafeAxisMotion>();
        }

        #region Public Properties
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "BladeBBDMaintance";

        public SDCParameter SDCParameter { get => SDCManager.Instance.ParamterManager.Parameter; }

        public BladeManager BladeManager { get => SDCManager.Instance.BladeManager; }

        /// <summary>
        /// UI部分参数
        /// </summary>
        public BladeBBDMaintanceViewModelParameter Parameter { get; set; } = new BladeBBDMaintanceViewModelParameter();

        /// <summary>
        /// 业务入口
        /// </summary>
        private SDCManager _sdcManager = null;

        /// <summary>
        /// 页面启用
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

        #region Private Fields
        private string _enterPage;

        private bool _pageEnable = true;

        private SafeAxisMotion _safeAxisMotion;

        /// <summary>
        /// 硬件对象
        /// </summary>
        private DeviceManager deviceManager = null;

        /// <summary>
        /// 指示BBD取消调试模式异步完成?
        /// </summary>
        private bool isBBDDebugCancelOK = true;

        /// <summary>
        /// 指示BBD切换调试模式异步完成?
        /// </summary>
        private bool isBBDDebugOK = true;
        #endregion

        #region Public Methods

        /// <summary>
        /// 界面加载
        /// </summary>
        protected override void OnViewLoaded()
        {

            RouterHelper.FootVM.ShowDirect();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面注销
        /// </summary>
        public void ViewUnload()
        {
            Disregister();
            
        }

        /// <summary>
        /// 保存
        /// </summary>
        public void BtnSave()
        {
            try
            {
                /*todo:旧版写到SDCParameter.BladeBBDParameter.Item.Z1AmountOfWearPart里面了,新版没找到参数*/
                deviceManager.BBDControler.WearThreshold();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 左刀轮推杆气缸返回/推出
        /// </summary>
        public void BtnLeftBladeCylinder()
        {
            try
            {
                if (Parameter.IsLeftBladeCylinderPush)
                {
                    deviceManager.PLCControler.BackLeftBladeCylinder();
                }
                else
                {
                    deviceManager.PLCControler.PushLeftBladeCylinder();
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 右刀轮推杆气缸返回/推出
        /// </summary>
        public void BtnRightBladeCylinder()
        {
            try
            {
                if (Parameter.IsRightBladeCylinderPush)
                {
                    deviceManager.PLCControler.BackRightBladeCylinder();
                }
                else
                {
                    deviceManager.PLCControler.PushRightBladeCylinder();
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            _enterPage = args[0].ToString();

#if Debug
#else
            if (args.Length >= 2 && args[1] is bool && ((bool)args[1]))
            {
                //换刀页面跳转过来不需要移动轴
            }
            else
            {
                MoveToSafePos();
            }
            Parameter.IsLeftBladeCylinderPush = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_34;
            Parameter.IsRightBladeCylinderPush = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_36;
            Parameter.Z1Limit = deviceManager.BBDControler.Sensor1State.WearThreshoid;
            Parameter.Z2Limit = deviceManager.BBDControler.Sensor2State.WearThreshoid;

            /*todo:后续可能有补偿值*/
            Parameter.Z1Sensitivity = deviceManager.BBDControler.Sensor1State.SensorValue;
            Parameter.Z2Sensitivity = deviceManager.BBDControler.Sensor2State.SensorValue;
            Register();
            BBDDebugSelect();
            /*todo:旧版本
             * SODRON_NcsAPI.Sensor1State.WearThreshoid = (int)SDCParameter.BladeBBDParameter.Item.Z1AmountOfWearPart;
            SODRON_NcsAPI.Sensor2State.WearThreshoid = (int)SDCParameter.BladeBBDParameter.Item.Z2AmountOfWearPart;*/
#endif
        }

        #region 页面跳转

        /// <summary>
        /// 返回
        /// </summary>
        public void Goback()
        {
            BBDDebugCancel();
            if (_enterPage == RouterHelper.BladeReplace)
            {
                RouterHelper.Jump(RouterHelper.BladeReplace);
            }
            else if (_enterPage == RouterHelper.BladeMaintHome)
            {
                RouterHelper.Jump(RouterHelper.BladeMaintHome);
            }
        }
        #endregion

        #endregion

        #region Private Methods

        /// <summary>
        /// 切换BBD的Debug模式
        /// </summary>
        private void BBDDebugSelect()
        {
            if (!isBBDDebugOK)
            {
                return;
            }

            // B02942
            /*旧版本在流程中才会切换模式*/
            // if (_sdcManager.ProcessEnter.State == Models.EnumType.ProcessState.Stop)
            {
               // return;
            }

            isBBDDebugOK = false;
            TaskHelper.TaskRunWithoutToken("BBDDebugSelect",() =>
            {
                try
                {
                    if (!deviceManager.BBDControler.SwitchModel(WorkModel.Debug))
                    {
                        LogService.LogDebugInfo("BBD传感器切换调试模式失败！");
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    isBBDDebugOK = true;
                }
            });
        }

        /// <summary>
        /// 取消BBD调试模式,关闭水
        /// </summary>
        private void BBDDebugCancel()
        {
            if (!isBBDDebugCancelOK)
            {
                return;
            }

            isBBDDebugCancelOK = false;
            TaskHelper.TaskRunWithoutToken("BBDDebugCancel",() =>
            {
                try
                {


                    var waitTls = new List<string> { };
                    if (Parameter.IsRightBladeCylinderPush)
                    {
                        BtnRightBladeCylinder();
                        waitTls.Add("TL_36");
                        waitTls.Add("TL_37");
                    }

                    if (Parameter.IsLeftBladeCylinderPush)
                    {
                        BtnLeftBladeCylinder();
                        waitTls.Add("TL_34");
                        waitTls.Add("TL_35");
                    }
                    deviceManager.PLCControler.WaitTL(waitTls.ToArray());
                    if (deviceManager.BBDControler.SwitchModel(WorkModel.Enable))
                    {
                        LogService.LogDebugInfo("BBD传感器切换调试模式失败！");
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    isBBDDebugCancelOK = true;
                }
            });
        }

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;
            deviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
            deviceManager.BBDControler.LightValueChange += BBDControler_LightValueChange;
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            deviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
        }

        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_34))
            {
               Parameter.IsLeftBladeCylinderPush = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_34;
            }

            if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_36))
            {
                Parameter.IsRightBladeCylinderPush = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_36;
            }
        }

        /// <summary>
        /// BBD光量值更改事件
        /// </summary>
        private void BBDControler_LightValueChange(bool isZ1,int value)
        {
            App.Current.Dispatcher.Invoke(() => {
                if (isZ1)
                {
                    Parameter.Z1Sensitivity = value / 100.0;
                }
                else
                {
                    Parameter.Z2Sensitivity = value / 100.0;
                }
            });
        }

        /// <summary>
        /// 移动到安全位置
        /// </summary>
        private async void MoveToSafePos()
        {
            try
            {
                PageEnable = false;
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                await TaskHelper.TaskRunWithoutToken("MoveToSafePos", () =>
                {
                    LogService.LogShowString("BBD调整界面打开，安全位置移动中...");

                    // 主轴停止
                    deviceManager.GetAxisByName(AxisName.Axis_Main_1).StopMove();
                    deviceManager.GetAxisByName(AxisName.Axis_Main_2).StopMove();
                    deviceManager.PLCControler.LockSafeDoor();
                    Thread.Sleep(1000);
                    if (!deviceManager.PLCControler.IsCutDoorLock())
                    {
                        LogService.LogShowString("切割安全门打开，请关闭后重试!");
                        return;
                    }

                    var pos = deviceManager.PLCControler.GetBladeChangePosition();
                    MoveToBladeChange(pos.Item1, pos.Item2, pos.Item3, pos.Item4, _safeAxisMotion);
                    deviceManager.SpindleControler.MainAxisStop(deviceManager.GetAxisByName(AxisName.Axis_Main_1));
                    deviceManager.SpindleControler.MainAxisStop(deviceManager.GetAxisByName(AxisName.Axis_Main_2));
                    if (!deviceManager.GetAxisByName(AxisName.Axis_Main_1).State.Moving && !deviceManager.GetAxisByName(AxisName.Axis_Main_2).State.Moving)
                    {
                        deviceManager.PLCControler.UnlockCutDoor();
                        deviceManager.PLCControler.UnlockLoadDoor();
                        LogService.LogShowString("BBD调整界面打开，BBD调整位置移动完成。");
                    }
                    else
                    {
                        LogService.LogShowString("主轴停止失败，安全门打开失败！");
                        return;
                    }

                    LogService.LogShowString("已移动至BBD调整位置");
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                PageEnable = true;
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
            }
        }

        /// <summary>
        /// 移动到刀片更换位置
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y1"></param>
        /// <param name="y2"></param>
        /// <param name="trun"></param>
        /// <param name="safeAxisMotion"></param>
        private void MoveToBladeChange(double x, double y1, double y2, double trun, SafeAxisMotion safeAxisMotion)
        {
            deviceManager.SetRunSpeed();
            safeAxisMotion.SafeAbsoluteMove(deviceManager.GetAxisByName(AxisName.Axis_X), x, false);
            safeAxisMotion.SafeAbsoluteMove(deviceManager.GetAxisByName(AxisName.Axis_Y_1), y1, false);
            safeAxisMotion.SafeAbsoluteMove(deviceManager.GetAxisByName(AxisName.Axis_Y_2), y2, false);
            safeAxisMotion.SafeAbsoluteMove(deviceManager.GetAxisByName(AxisName.Axis_Z_1), 0, false);
            safeAxisMotion.SafeAbsoluteMove(deviceManager.GetAxisByName(AxisName.Axis_Z_2), 0, false);
            deviceManager.GetAxisByName(AxisName.Axis_X).WaitPosition(60 * 1000);
            deviceManager.GetAxisByName(AxisName.Axis_Y_1).WaitPosition(60 * 1000);
            deviceManager.GetAxisByName(AxisName.Axis_Y_2).WaitPosition(60 * 1000);
            deviceManager.GetAxisByName(AxisName.Axis_Z_1).WaitPosition(60 * 1000);
            deviceManager.GetAxisByName(AxisName.Axis_Z_2).WaitPosition(60 * 1000);
        }


        #endregion
    }

    /// <summary>
    /// BBD调整UI参数
    /// </summary>
    public class BladeBBDMaintanceViewModelParameter : PropertyChangedBase
    {
        private string btnLeftBladeCylinderName = "OFF";

        /// <summary>
        /// 左刀轮推杆气缸 Back/Push
        /// </summary>
        public string BtnLeftBladeCylinderName
        {
            get { return btnLeftBladeCylinderName; }
            private set { btnLeftBladeCylinderName = value; NotifyOfPropertyChange(nameof(BtnLeftBladeCylinderName)); }
        }

        private string btnRightBladeCylinderName = "OFF";

        /// <summary>
        /// 右刀轮推杆气缸 Back/Push
        /// </summary>
        public string BtnRightBladeCylinderName
        {
            get { return btnRightBladeCylinderName; }
            set { btnRightBladeCylinderName = value; NotifyOfPropertyChange(nameof(BtnRightBladeCylinderName)); }
        }

        private double z1Sensitivity;

        /// <summary>
        /// Z1灵敏度
        /// </summary>
        public double Z1Sensitivity
        {
            get { return z1Sensitivity; }
            set { z1Sensitivity = value; NotifyOfPropertyChange(nameof(Z1Sensitivity)); }
        }

        private double z2Sensitivity;

        /// <summary>
        /// Z2灵敏度
        /// </summary>
        public double Z2Sensitivity
        {
            get { return z2Sensitivity; }
            set { z2Sensitivity = value; NotifyOfPropertyChange(nameof(Z2Sensitivity)); }
        }

        private double z1Limit;

        /// <summary>
        /// Z1磨耗阈值
        /// </summary>
        public double Z1Limit
        {
            get { return z1Limit; }
            set { z1Limit = value; NotifyOfPropertyChange(nameof(Z1Limit)); }
        }

        private double z2Limit;

        /// <summary>
        /// Z2磨耗阈值
        /// </summary>
        public double Z2Limit
        {
            get { return z2Limit; }
            set { z2Limit = value; NotifyOfPropertyChange(nameof(Z2Limit)); }
        }

        private bool isLeftBladeCylinderPush;

        /// <summary>
        /// 指示左刀轮推杆气缸是否推出
        /// </summary>
        public bool IsLeftBladeCylinderPush
        {
            get => isLeftBladeCylinderPush;
            set
            {
                isLeftBladeCylinderPush = value;
                BtnLeftBladeCylinderName = isLeftBladeCylinderPush ? "OFF" : "ON";
            }
        }

        private bool isRightBladeCylinderPush;

        /// <summary>
        /// 指示右刀轮推杆气缸是否推出
        /// </summary>
        public bool IsRightBladeCylinderPush
        {
            get => isRightBladeCylinderPush;
            set
            {
                isRightBladeCylinderPush = value;
                BtnRightBladeCylinderName = isRightBladeCylinderPush ? "OFF" : "ON";
            }
        }
    }
}
