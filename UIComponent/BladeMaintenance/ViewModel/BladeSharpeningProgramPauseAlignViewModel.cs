using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using Maxwell.SemiFramework.UIComponent.UIHelper;
using MaxwellControl.Language;
using MaxwellFramework.Common;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using MXSDC2023.UIComponent.UIHelper;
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

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 磨刀暂停校准
    /// </summary>
    public class BladeSharpeningProgramPauseAlignViewModel : SemiFrameViewModelBase, IPage, IInjectionAware
    {
        #region Fields

        /// <summary>
        /// 业务入口
        /// </summary>
        private SDCManager _sdcManager;

        /// <summary>
        /// 磨刀中界面UI参数
        /// </summary>
        private BladeSharpeningProgramStartViewModelParameter sharpeningParameter;

        /// <summary>
        /// 当前对应切割位置
        /// </summary>
        private CutLineItem _lineItem = null;

        private CutLineCmdItem _cutLineCmdItem = null;

        /// <summary>
        /// 磨刀参数
        /// </summary>
        private BladeSharpenParameterItem _parameterItem;

        /// <summary>
        /// 上次基准线校准的位置
        /// </summary>
        private double lastVisionY;

        /// <summary>
        /// 报警处理信息
        /// </summary>
        private AlarmVMContent _alarmVMContent;

        #endregion

        #region Porpertys

        /// <summary>
        /// 视觉控件
        /// </summary>
        [Inject]
        public CameraVisionViewModel CameraVision { get; set; }

        /// <summary>
        /// 基准线辅助
        /// </summary>
        [Inject]
        public BaseLineUIHelper BaseLineHelper { get; set; }

        /// <summary>
        /// 磨刀暂停校准 
        /// </summary>
        public string Name { get; set; } = "BladeSharpeningProgramPauseAlign";

        private double _z1Height = 0;

        /// <summary>
        /// Z1磨刀刀高
        /// </summary>
        public double Z1Height
        {
            get => _z1Height;
            set
            {
                _z1Height = value;
                NotifyOfPropertyChange(nameof(Z1Height));
            }
        }

        private double _z2Height = 0;

        /// <summary>
        /// Z2磨刀刀高
        /// </summary>
        public double Z2Height
        {
            get => _z2Height;
            set
            {
                _z2Height = value;
                NotifyOfPropertyChange(nameof(Z2Height));
            }
        }

        private double _cutCount = 0;

        /// <summary>
        /// 磨刀速度
        /// </summary>
        public double CutCount
        {
            get => _cutCount;
            set
            {
                _cutCount = value;
                NotifyOfPropertyChange(nameof(CutCount));
            }
        }

        private double _cutSpeed = 0;

        /// <summary>
        /// 磨刀速度
        /// </summary>
        public double CutSpeed
        {
            get => _cutSpeed;
            set
            {
                _cutSpeed = value;
                NotifyOfPropertyChange(nameof(CutSpeed));
            }
        }

        private int _index = 0;

        /// <summary>
        /// 磨刀进度
        /// </summary>
        public int SharpenIndex
        {
            get => _index;
            set
            {
                _index = value;
                NotifyOfPropertyChange(nameof(SharpenIndex));
            }
        }

        private double _z1BBDValue = 0;

        /// <summary>
        /// Z1BBD检测值
        /// </summary>
        public double Z1BBDValue
        {
            get => _z1BBDValue;
            set
            {
                _z1BBDValue = value;
                NotifyOfPropertyChange(nameof(Z1BBDValue));
            }
        }

        private double _z2BBDValue = 0;

        /// <summary>
        /// Z2BBD检测值
        /// </summary>
        public double Z2BBDValue
        {
            get => _z2BBDValue; set
            {
                _z2BBDValue = value;
                NotifyOfPropertyChange(nameof(Z2BBDValue));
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
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public BladeSharpeningProgramPauseAlignViewModel()
        {
            _sdcManager = SDCManager.Instance;
        }
        #endregion

        #region Public Function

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

        /// <summary>
        /// 继续磨刀
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">参数</param>
        public void BtnContinue(object sender, RoutedEventArgs e)
        {
            Task.Run(() =>
            {
                try
                {
                    PageEnable = false;

                    if (_sdcManager.ProcessEnter.Continue(_alarmVMContent))
                    {
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            RouterHelper.Jump(RouterHelper.SharpenStart, _parameterItem.ID);

                            ExitCurrentPage();
                        });

                        _sdcManager.ProcessData.LogPauseTime(false);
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
        /// 停止磨刀并退出该界面
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">参数</param>
        public void BtnStop(object sender, RoutedEventArgs e)
        {
            try
            {
                _alarmVMContent?.HandleCallBack?.Invoke(HandleResult.Stop);
                _alarmVMContent?.ManualResetEvent.Set();
                IoC.Get<ProcessTempData>().OnCutStepEvent.Reset();
                _sdcManager.ProcessEnter.Stop();

                RouterHelper.Jump(RouterHelper.SharpenFormula, _parameterItem.ID);

                ExitCurrentPage();
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 基准线校准
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void BtnBaseLineAlign()
        {
            if (_lineItem is null)
            {
                LogService.LogShowString($"当前未进行有效切割，切割道_lineItem = null");
                return;
            }

            try
            {
                var lineY = lastVisionY;
                double yNew = _sdcManager.DeviceManager.AxisMotion.GetAxisCurrentPos(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1));
                double offset = yNew - lineY;

                /*当前位置到初始位置的距离为累计补偿,判断累计补偿,使用单次补偿*/
                double sunoffset = yNew - _lineItem.GetVisionY(_parameterItem.BladeSharpenMainAxis == Models.EnumType.MainAxis.Z1);

                /*todo:大于警告值 && 小于等于极限值,需要密码框,密码框需要开发Disco后再更新，产品要求暂时逻辑为小于等于极限值，直接补偿*/
                if (Math.Abs(offset) > _sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustLimit)
                {
                    LogService.LogInfoProcess($"HAC,{_parameterItem.BladeSharpenMainAxis},{_sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustWarning:f5},{sunoffset:f5}");

                    CustomMessageBox.Show($"单次调整值{Math.Abs(offset):f5},大于等于调整极限{_sdcManager.ParamterManager.Parameter.UserDefine.Item.HairLineAdjustLimit:f5},当次调整值不生效，重新调整!");
                    
                    //if (_parameterItem.BladeSharpenMainAxis == Models.EnumType.MainAxis.Z1)
                    //{
                    //    _cutLineCmdItem.Z1Info.KerfOffset = 0;
                    //}
                    //else
                    //{
                    //    _cutLineCmdItem.Z2Info.KerfOffset = 0;
                    //}

                    return;
                }

                if (_parameterItem.BladeSharpenMainAxis == Models.EnumType.MainAxis.Z1)
                {
                    _cutLineCmdItem.Z1Info.IsKerfManualAdjust = true;
                    _cutLineCmdItem.Z1Info.KerfOffset = -offset;
                    LogService.LogDebugInfo($"【磨刀对准】Z1刀与相机Y累计补偿偏差{_cutLineCmdItem.Z1Info.KerfOffset:f5}");
                    LogService.LogDebugInfo($"【磨刀对准】Z1刀与相机Y偏差值为{_sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY1:f5}");
                }
                else
                {
                    _cutLineCmdItem.Z2Info.IsKerfManualAdjust = true;
                    _cutLineCmdItem.Z2Info.KerfOffset = offset;
                    LogService.LogDebugInfo($"【磨刀对准】Z2刀与相机Y累计补偿偏差{_cutLineCmdItem.Z2Info.KerfOffset:f5}");
                    LogService.LogDebugInfo($"【磨刀对准】Z2刀与相机Y偏差值为{_sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY2:f5}");
                }

                /*更新上次基准线位置*/
                lastVisionY = yNew;
                var oldValueZ1 = _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY1;
                var oldValueZ2 = _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY2;

                _sdcManager.ProcessEnter.SetClearCutDataSignal();

                // 手动应用当补偿 
                _sdcManager.CutHelper.UpdateCutCmdPos(_sdcManager.CutHelper.CmdIndex + 1,
                    _sdcManager.CutHelper.CutCmdData, _sdcManager.CutHelper.CutPosData.GetCHCutlineData(_sdcManager.ProcessData.CurrentChannel).Cutlines, _parameterItem.BladeSharpenMainAxis == Models.EnumType.MainAxis.Z1 ? Models.EnumType.CutMethod.Z1 : Models.EnumType.CutMethod.Z2);

                if (_parameterItem.BladeSharpenMainAxis == Models.EnumType.MainAxis.Z1)
                {
                    LogService.LogShowString($"【磨刀对准】Z1补偿值:{-sunoffset:f5},Z1刀与相机Y偏差值:{oldValueZ1:f5} => {_sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY1:f5}");
                    LogService.LogDebugInfo($"【磨刀对准】Z1刀与相机Y偏差值变为{_sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY1:f5}");
                }
                else
                {
                    LogService.LogShowString($"【磨刀对准】Z2补偿值:{sunoffset:f5},Z2刀与相机Y偏差值:{oldValueZ2:f5} => {_sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY2:f5}");
                    LogService.LogDebugInfo($"【磨刀对准】Z2刀与相机Y偏差值变为{_sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetY2:f5}");
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            lastVisionY = 0;

            if (args != null)
            {
                if (args.Length > 0)
                {
                    _alarmVMContent = args[0] as AlarmVMContent;
                }

                //需采用主动获取的方式 获取部分参数
                _parameterItem = IoC.Get<ManualSharpenDataHelper>().BladeSharpenParameterItem;
                sharpeningParameter = IoC.Get<ManualSharpenDataHelper>().BladeSharpeningProgramStartViewModelParameter;

                _cutLineCmdItem = _sdcManager.CutHelper.CutCmdData[_sdcManager.CutHelper.CmdIndex];

                if (_parameterItem.BladeSharpenMainAxis == Models.EnumType.MainAxis.Z1)
                {
                    _lineItem = _sdcManager.CutHelper.CutPosData.GetCHCutlineData(_sdcManager.ProcessData.CurrentChannel).SharpenData[_cutLineCmdItem.Z1Info.Id];
                }
                else
                {
                    _lineItem = _sdcManager.CutHelper.CutPosData.GetCHCutlineData(_sdcManager.ProcessData.CurrentChannel).SharpenData[_cutLineCmdItem.Z2Info.Id];
                }

                if (_lineItem != null)
                {
                    lastVisionY = _lineItem.GetVisionY(true);
                }

                MoveToTargetPos();
            }
            CameraVision.focusType = FocusType.Sharpen;
        }

        /// <summary>
        /// 界面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                //IoC.Get<IEventAggregator>().Publish(new CanSystemInitialEventArgs(false));

                BaseLineHelper.Initial(CameraVision, !IsFirstLoad);

                SetUIParameter();
                Register();

                RouterHelper.FootVM.NoShowToolBox();
                base.OnViewLoaded();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        private async void MoveToTargetPos()
        {
            await TaskHelper.TaskRunWithoutToken("MoveToTarget", () =>
            {
                try
                {
                    PageEnable = false;

                    SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(_sdcManager.DeviceManager.Camera_Hight.Id, FocusType.Sharpen);
                    _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X), _lineItem.MiddleX - _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1, true);
                    _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(_sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1), _lineItem.GetVisionY(true), true);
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
        /// 界面注销
        /// </summary>
        public void ViewUnload()
        {
            try
            {
                //IoC.Get<IEventAggregator>().Publish(new CanSystemInitialEventArgs(true));

                BaseLineHelper.ReleaseMonitor();

                Disregister();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
        }

        /// <summary>
        /// 光量
        /// </summary>
        public void LightAdjustmentCmd()
        {
            RouterHelper.Jump(RouterHelper.SemiVisionConfig, CameraVision.Device, FocusType.Sharpen);
        }

        /// <summary>
        /// 对焦
        /// </summary>
        public void FocusAdjustmentCmd()
        {
            if (CameraVision.Device == _sdcManager.DeviceManager.GetLowHighDeviceGroup(true))
            {
                LogService.LogShowString("当前观测相机为粗定位相机，无法进行对焦动作");
                return;
            }

            RouterHelper.Jump(RouterHelper.SemiAutoFocus, CameraVision.Device, false, FocusType.Sharpen);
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

        /// <summary>
        /// 基准线放大
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void IncreaseBaseLineStart(object sender, MouseButtonEventArgs e)
        {
            CameraVision.BaseLineChangeHelper.IncreaseBaseLineWidth();
        }
        #endregion

        #region Private Function

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            /*切割中数据事件暂不订阅,暂停界面不需要切割中的数据刷新,从磨刀中界面传递进来即可*/
            _sdcManager.DeviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
            _sdcManager.DeviceManager.BBDControler.LightValueChange += BBDControler_LightValueChange;
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            _sdcManager.DeviceManager.BBDControler.LightValueChange -= BBDControler_LightValueChange;
        }

        /// <summary>
        /// 设置UI参数
        /// </summary>
        private void SetUIParameter()
        {
            if (sharpeningParameter != null)
            {
                Z1Height = sharpeningParameter.Z1Height;
                Z2Height = sharpeningParameter.Z2Height;
                CutSpeed = sharpeningParameter.CutSpeed;
                SharpenIndex = sharpeningParameter.CutIndex;
                CutCount = sharpeningParameter.CutCount;
                Z1BBDValue = sharpeningParameter.Z1BrokeRate;
                Z2BBDValue = sharpeningParameter.Z2BrokeRate;
            }
        }

        /// <summary>
        /// 接受BBD检测光亮值
        /// </summary>
        /// <param name="isZ1">Z1/Z2</param>
        /// <param name="value">光亮值</param>
        private void BBDControler_LightValueChange(bool isZ1, int value)
        {
            if (!IsActive)
            {
                return;
            }

            if (isZ1)
            {
                Z1BBDValue = value / 100.0;
            }
            else
            {
                Z2BBDValue = value / 100.0;
            }
        }
        #endregion

        #region Destruct Function

        #endregion

    }
}
