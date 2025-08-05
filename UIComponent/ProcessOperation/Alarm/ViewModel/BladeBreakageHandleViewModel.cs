using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.ProcessData;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Device.BBD;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// 故障排除-刀片破损
    /// </summary>
    public class BladeBreakageHandleViewModel : Screen, IPage
    {
        /// <summary>
        /// initialize function
        /// </summary>
        public BladeBreakageHandleViewModel()
        {
            _processState = IoC.Get<ProcessTempData>();
            deviceManager = DeviceManager.Instance;
            _bladeManager = BladeManager.Instance;
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        #region Private Fields

        private double z1Sensitivity;
        private double z2Sensitivity;
        private DeviceManager deviceManager;
        private AlarmVMContent _alarmVMContent;
        private ProcessTempData _processState;
        private BladeManager _bladeManager;
        private Visibility btnUseIntactBladeVisib = Visibility.Hidden;
        private SDCParameter _sdcParameter;
        private bool isModeChanging = false;
        private bool _switchModeResult;

        #endregion

        #region Public Properties

        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "BladeBreakageHandle";

        /// <summary>
        /// 使用未破刀是否显示
        /// </summary>
        public Visibility BtnUseIntactBladeVisib
        {
            get => btnUseIntactBladeVisib;

            set
            {
                btnUseIntactBladeVisib = value;
                NotifyOfPropertyChange(nameof(BtnUseIntactBladeVisib));
            }
        }

        /// <summary>
        /// Z1光亮值
        /// </summary>
        public double Z1Sensitivity
        {
            get => z1Sensitivity;

            set
            {
                z1Sensitivity = value;
                NotifyOfPropertyChange(nameof(Z1Sensitivity));
            }
        }

        /// <summary>
        /// Z2光亮值
        /// </summary>
        public double Z2Sensitivity
        {
            get => z2Sensitivity;

            set
            {
                z2Sensitivity = value;
                NotifyOfPropertyChange(nameof(Z2Sensitivity));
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

        /// <summary>
        /// BBD控制器
        /// </summary>
        public Sodron_BBDDevice BBDDevice { get => SDCManager.Instance.DeviceManager.BBDControler; }

        #endregion

        #region Private Methods

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            deviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
            deviceManager.BBDControler.LightValueChange += BBDControler_LightValueChange;
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            deviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
        }

        /// <summary>
        /// BBD光量值更改事件
        /// </summary>
        /// <param name="isZ1">Z1?</param>
        /// <param name="value">光量值</param>
        private void BBDControler_LightValueChange(bool isZ1, int value)
        {
            App.Current.Dispatcher.Invoke(() => {
                if (isZ1)
                {
                    Z1Sensitivity = Math.Round(value / 100.0, 5);
                }
                else
                {
                    Z2Sensitivity = Math.Round(value / 100.0, 5);
                }
            });
        }

        /// <summary>
        /// 获取当前的人工操作的返回值
        /// </summary>
        /// <returns>人工操作的返回值</returns>
        private HandleResult GetHandleResult()
        {
            HandleResult handleResult = HandleResult.Continue;

            if (_processState.CutMethod == CutMethod.Z1)
            {
                if (_bladeManager.Z1BladeInfoItem.Broken == SensorState.Intact)
                {
                    handleResult = HandleResult.ChangeBlade;
                }
            }
            else if (_processState.CutMethod == CutMethod.Z2)
            {
                if (_bladeManager.Z2BladeInfoItem.Broken == SensorState.Intact)
                {
                    handleResult = HandleResult.ChangeBlade;
                }
            }
            else
            {
                if (_bladeManager.Z1BladeInfoItem.Broken == SensorState.Intact && _bladeManager.Z2BladeInfoItem.Broken == SensorState.Intact)
                {
                    handleResult = HandleResult.ChangeBlade;
                }
            }

            return handleResult;
        }

        /// <summary>
        /// 换刀状态Check
        /// </summary>
        /// <returns>能否继续切割?</returns>
        private bool Check()
        {
            if (_processState.CutMethod != CutMethod.Z2)
            {
                if (_bladeManager.Z1BladeInfoItem.Broken == SensorState.Intact && _bladeManager.Z1BladeInfoItem.NeedNCS)
                {
                    LogService.LogShowString("Z1换刀后未测高,请先进行测高!");
                    return false;
                }

                //换刀后不再强制要求进行基准线校准 可在首刀切割完成后进行基准线调准
                //if (_sdcParameter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedBaseLine)
                //{
                //    LogService.LogShowString("Z1换刀后未进行基准线校准！");
                //    return false;
                //}
            }

            if (_processState.CutMethod != CutMethod.Z1)
            {
                if (_bladeManager.Z2BladeInfoItem.Broken == SensorState.Intact && _bladeManager.Z2BladeInfoItem.NeedNCS)
                {
                    LogService.LogShowString("Z2换刀后未测高,请先进行测高!");
                    return false;
                }

                //换刀后不再强制要求进行基准线校准 可在首刀切割完成后进行基准线调准
                //if (_sdcParameter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedBaseLine)
                //{
                //    LogService.LogShowString("Z2换刀后未进行基准线校准！");
                //    return false;
                //}
            }

            return true;
        }

        private void GoBack(bool isAbortProcess)
        {
            if (isAbortProcess)
            {
                if (_processState.OperationType == ProcessOpType.SingleCut)
                {
                    RouterHelper.Jump(RouterHelper.AutoCut);
                }
                else if (_processState.OperationType == ProcessOpType.ManualCut)
                {
                    RouterHelper.Jump(RouterHelper.SemiAutoCut);
                }
                else if (_processState.OperationType == ProcessOpType.Sharpen)
                {
                    RouterHelper.Jump(RouterHelper.SharpenFormula);
                }
                else
                {
                     RouterHelper.Jump(RouterHelper.FullAutoCut);
                }
            }
            else
            {
                if (_processState.OperationType == ProcessOpType.SingleCut || _processState.OperationType == ProcessOpType.ManualCut)
                {
                    RouterHelper.Jump(RouterHelper.CutStatus);
                }
                else if (_processState.OperationType == ProcessOpType.Sharpen)
                {
                    RouterHelper.Jump(RouterHelper.SharpenStart);
                }
                else
                {
                    RouterHelper.Jump(RouterHelper.AutoCutStart);
                }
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
                    _switchModeResult = this.BBDDevice.SwitchModel(modelIndex, 10);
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

        #region Public Methods

        /// <summary>
        /// 界面加载
        /// </summary>
        public void ViewLoad()
        {
            /*todo:后续可能有补偿值*/
            //Z1Sensitivity = deviceManager.BBDControler.Sensor1State.SensorValue;
            //Z2Sensitivity = deviceManager.BBDControler.Sensor2State.SensorValue;

            /*磨刀破刀无使用未破刀片*/
            //新添两把刀都破不显示
            //新添一把刀破了并且换了不显示
            if (_processState.CutMethod == CutMethod.Dual && !_alarmVMContent.Context.Contains("磨刀中刀片异常报警")
                && !_bladeManager.Z1BladeInfoItem.IsChanged && !_bladeManager.Z2BladeInfoItem.IsChanged)
            {
                BtnUseIntactBladeVisib = Visibility.Visible;
            }
            else
            {
                BtnUseIntactBladeVisib = Visibility.Hidden;
            }

            this.SwitchMode(WorkModel.Debug);
            Register();
        }

        /// <summary>
        /// 界面注销
        /// </summary>
        public void ViewUnload()
        {
            Disregister();
        }

        /// <summary>
        /// 继续切割
        /// </summary>
        public void BtnContinue()
        {
            Task.Run(() =>
            {
                try
                {
                    PageEnable = false;

                    if (_alarmVMContent != null)
                    {
                        if (Check())
                        {
                            if (!SDCManager.Instance.ProcessEnter.TurnToCHAngle())
                            {
                                return;
                            }

                            this.SwitchMode(WorkModel.Enable);

                            if (!_switchModeResult)
                            {
                                LogService.LogShowString("工作模式切换失败！");
                                return;
                            }

                            _alarmVMContent.HandleCallBack?.Invoke(GetHandleResult());

                            _alarmVMContent.ManualResetEvent.Set();

                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                GoBack(false);
                            });
                        }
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
        }

        /// <summary>
        /// 全自动中止
        /// </summary>
        public void BtnProcessAbort()
        {
            this.SwitchMode(WorkModel.Enable);

            if (!_switchModeResult)
            {
                LogService.LogShowString("BBD工作模式切换至使能模式失败！");
            }

            RouterHelper.Jump(RouterHelper.AbortFullAuto, RouterHelper.BladeBreakHandle, _alarmVMContent);
        }

        /// <summary>
        /// 刀片更换
        /// </summary>
        public void BtnBladeChange()
        {
            RouterHelper.Jump(RouterHelper.BladeReplace,  _alarmVMContent, RouterHelper.BladeBreakHandle, true);
        }

        /// <summary>
        /// 刀片信息
        /// </summary>
        public void BtnBladeInfo()
        {
            RouterHelper.Jump(RouterHelper.BladeInfo, RouterHelper.BladeBreakHandle, _alarmVMContent);
        }

        /// <summary>
        /// 基准线
        /// </summary>
        public void BtnBaseline()
        {
            RouterHelper.Jump(RouterHelper.BaselineCalib, RouterHelper.BladeBreakHandle, _alarmVMContent);
        }

        /// <summary>
        /// 使用未破损刀片
        /// </summary>
        public void BtnUseIntactBlade()
        {
            Task.Run(() =>
            {
                try
                {
                    PageEnable = false;

                    if (!SDCManager.Instance.ProcessEnter.TurnToCHAngle())
                    {
                        return;
                    }

                    this.SwitchMode(WorkModel.Enable);

                    if (!_switchModeResult)
                    {
                        LogService.LogShowString("工作模式切换失败！");
                        return;
                    }

                    _alarmVMContent.HandleCallBack?.Invoke(HandleResult.UseAnotherBlade);

                    _alarmVMContent.ManualResetEvent.Set();

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        GoBack(false);
                    });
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
        /// 界面弹出时触发
        /// </summary>
        /// <param name="args">弹出界面时传入信息</param>
        public void BeforePush(params object[] args)
        {
            if (args == null || args.Length == 0)
            {
                throw new Exception("报警信息未传入");
            }

            _alarmVMContent = args[0] as AlarmVMContent;
        }
        #endregion
    }
}
