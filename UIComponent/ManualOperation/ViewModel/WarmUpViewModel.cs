using MwFramework.Device;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using Stylet;
using System;
using System.Threading;
using System.Windows;

namespace MXSDC2023.UIComponent.ManualOperation.ViewModel
{
    /// <summary>
    /// 暖机界面ViewModel
    /// </summary>
    public class WarmUpViewModel : Screen
    {
        /// <summary>
        /// 暖机进度
        /// </summary>
        public double WarmUpProgress
        {
            get => _warmUpProgress;
            set
            {
                if (_warmUpProgress != value)
                {
                    _warmUpProgress = value;
                    OnPropertyChanged(nameof(WarmUpProgress));
                }
            }
        }

        /// <summary>
        /// 暖机进行中
        /// </summary>
        public bool IsWarmingUp
        {
            get => _isWarmingUp;
            set
            {
                if (_isWarmingUp != value)
                {
                    _isWarmingUp = value;
                    OnPropertyChanged(nameof(IsWarmingUp));
                }
            }
        }

        private double _warmUpProgress;
        private bool _isWarmingUp;

        private AutoResetEvent _terminateEvent;

        /// <summary>
        /// Initialize Function
        /// </summary>
        public WarmUpViewModel()
        {
            _terminateEvent = new AutoResetEvent(false);
            AlarmManager.Instance.EmergencyStopEvent -= Instance_EmergencyStopEvent;
            AlarmManager.Instance.EmergencyStopEvent += Instance_EmergencyStopEvent;
        }

        /// <summary>
        /// 急停事件
        /// </summary>
        /// <param name="obj">是否停止</param>
        private void Instance_EmergencyStopEvent(bool obj)
        {
            if (obj)
            {
                QuitWarmWhenEmo();
            }
        }

        /// <summary>
        /// 开始暖机
        /// </summary>
        public void StartWarmUp()
        {
            if (!SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.WarmUpIsWork)
            {
                LogService.LogShowString("暖机功能未开启，无法进行暖机工作");
                return;
            }

            if (!SDCManager.Instance.DeviceManager.PLCControler.IsSystemInitialized())
            {
                LogService.LogShowString("系统未初始化");
                return;
            }

            if (!IsWarmingUp)
            {
                WarmUp();
            }
        }

        /// <summary>
        /// 当EMO触发时停止暖机
        /// </summary>
        public void QuitWarmWhenEmo()
        {
            if (SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.WarmUpIsWork
                && IsWarmingUp)
            {
                LogService.LogDebugInfo("软急停触发,暖机操作退出!");

                TerminateWarmUp();
            }
        }

        /// <summary>
        /// 终止暖机动作
        /// </summary>
        public void TerminateWarmUp()
        {
            // 如果在暖机过程中，由暖机流程负责中止流程关闭页面
            if (IsWarmingUp)
            {
                _terminateEvent.Set();
            }
            else
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    this.RequestClose();
                });
            }

            /*关闭暖机切割水*/

            /* 终止暖机只设置信号量，等待 暖机流程检测信号量
            DeviceManager.Instance.PLCControler.CutWaterControl(false);
            Application.Current.Dispatcher.Invoke(() =>
            {
                this.RequestClose();
            });
            */
        }

        /// <summary>
        /// 暖机
        /// </summary>
        private async void WarmUp()
        {
            await TaskHelper.TaskRunWithoutToken("WarmUp",() =>
            {
                WarmUpFunc();
            });
        }

        /// <summary>
        /// 暖机动作
        /// </summary>
        private void WarmUpFunc()
        {
            //获取暖机时间
            double warmUpTime = SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.WarmTime;

            DateTime warmUpStartTime = DateTime.Now;

            IsWarmingUp = true;

            //打开暖机切割水
            SDCManager.Instance.DeviceManager.PLCControler.CutWaterControl(true);

            //获取主轴对象
            IAxis axisMain1 = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Main_1);
            IAxis axisMain2 = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Main_2);

            //获取配方主轴转速
            double spindleRevZ1 = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.SpindleRevZ1;
            double spindleRevZ2 = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.SpindleRevZ1;

            //按照配方主轴转速启动主轴
            SDCManager.Instance.DeviceManager.SpindleControler.MainAxisRun(axisMain1, spindleRevZ1);
            SDCManager.Instance.DeviceManager.SpindleControler.MainAxisRun(axisMain2, spindleRevZ2);

            while (true)
            {
                //判断是否手动退出暖机流程
                if (_terminateEvent.WaitOne(10))
                {
                    SDCManager.Instance.DeviceManager.PLCControler.CutWaterControl(false);

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        WarmUpProgress = 0;

                        this.RequestClose();
                    });

                    break;
                }

                //更新暖机进度
                if (SDCManager.Instance.DeviceManager.PLCControler.IsCutWaterOn && SDCManager.Instance.DeviceManager.SpindleControler.IsSpindleOn)
                {
                    var processBarValue = Math.Round((DateTime.Now - warmUpStartTime).TotalMinutes / warmUpTime, 3) * 100;
                    processBarValue = processBarValue >= 100 ? 100 : processBarValue;

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        WarmUpProgress = processBarValue;
                    });
                }

                //判断当前暖机进度是否满足正常暖机结束
                if ((DateTime.Now - warmUpStartTime).TotalMinutes >= warmUpTime)
                {
                    SDCManager.Instance.DeviceManager.PLCControler.CutWaterControl(false);

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        WarmUpProgress = 0;

                        this.RequestClose();
                    });

                    break;
                }

                Thread.Sleep(1000);
            }
        }

        /// <summary>
        /// Destruct Function
        /// </summary>
        ~WarmUpViewModel()
        {
            AlarmManager.Instance.EmergencyStopEvent -= Instance_EmergencyStopEvent;
        }
    }
}
