using Maxwell.SemiFramework.Data.DirectView;
using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;

namespace MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel
{
    /// <summary>
    /// Z轴重复定位VM
    /// </summary>
    public class ZAxisRepeatedPositionViewModel : Screen, IPage
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private RepeatLocationParameterItem _repeatLocationParam;
        private CancellationTokenSource ct = null;
        private DeviceManager _deviceManager;
        private double _actualposZ1 = 0;
        private double _actualposZ2 = 0;
        private bool _isStart;
        private bool _isFinished = true;
        private bool _isStop;
        private IAxis _axisZ1 = null;
        private IAxis _axisZ2 = null;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "ZAxisRepeatedPosition";

        /// <summary>
        /// 重复定位参数项
        /// </summary>
        public RepeatLocationParameterItem RepeatLocationParam
        {
            get => _repeatLocationParam;
            set
            {
                _repeatLocationParam = value;
                OnPropertyChanged(nameof(RepeatLocationParam));
            }
        }

        /// <summary>
        /// 是否开始
        /// </summary>
        public bool IsStart
        {
            get => _isStart;
            set
            {
                _isStart = value;
                OnPropertyChanged(nameof(IsStart));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public ZAxisRepeatedPositionViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _deviceManager = DeviceManager.Instance;
            _axisZ1 = _deviceManager.GetAxisByName(AxisName.Axis_Z_1);
            _axisZ2 = _deviceManager.GetAxisByName(AxisName.Axis_Z_2);
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 界面弹出时触发
        /// </summary>
        /// <param name="args">弹出界面时传入信息</param>
        public void BeforePush(params object[] args)
        {
            RepeatLocationParam = _sdcParameter.RepeatLocationParameter.Item.Clone() as RepeatLocationParameterItem;
            RepeatLocationParam.CurrentTime = 0;

            IsStart = false;
            RepeatLocationParam.IsEnabled = true;
            RouterHelper.FootVM.NoShowToolBox();
        }

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 轴重复定位开始
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public async void BtnStartCmd(object sender, RoutedEventArgs e)
        {
            try
            {
                SDCManager.Instance.SetUserRight(ProcessState.Running);

                IsStart = true;
                RepeatLocationParam.IsEnabled = false;

                RepeatLocationParam.CurrentTime = 0;
                this.ct = new CancellationTokenSource();
                await Task.Run(() => {
                    
                    if (!Check())
                    {
                        return;
                    }
                    IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                    LogService.LogShowString("轴重复定位开始...");
                    _actualposZ1 = _deviceManager.AxisMotion.GetAxisCurrentPos(_axisZ1);
                    _actualposZ2 = _deviceManager.AxisMotion.GetAxisCurrentPos(_axisZ2);
                    for (int i = 0; i < RepeatLocationParam.MeasureTime; i++)
                    {
                        if (ct.IsCancellationRequested)
                        {
                            return;
                        }

                        //Check EMO
                        if (AlarmManager.Instance.IsInEMO)
                        {
                            return;
                        }

                        RepeatLocationParam.CurrentTime++;
                        MotionMoveParameter parameter = (IoC.Get<IParameterManager>() as IParamList).GetParameter<MotionMoveParameter>();
                        var z1AxisMoveParam = _axisZ1?.GetAxisMoveParamItem(parameter);
                        var z2AxisMoveParam = _axisZ2?.GetAxisMoveParamItem(parameter);

                        if (RepeatLocationParam.MainAxis == MainAxis.Z1)
                        {
                            var pos = _actualposZ1 + RepeatLocationParam.DropDistance;
                            if (pos > z1AxisMoveParam.MaxPosition || pos < z1AxisMoveParam.MinPosition)
                            {
                                LogService.LogShowString("Z1轴移动超过限位！");
                                return;
                            }

                            _deviceManager.AxisMotion.SafeAbsoluteMove(_axisZ1, pos, true);
                            Thread.Sleep(RepeatLocationParam.WaitTime * 1000);
                            _deviceManager.AxisMotion.SafeAbsoluteMove(_axisZ1, _actualposZ1, true);
                        }
                        if (RepeatLocationParam.MainAxis == MainAxis.Z2)
                        {
                            var pos = _actualposZ2 + RepeatLocationParam.DropDistance;
                            if (pos > z2AxisMoveParam.MaxPosition || pos < z2AxisMoveParam.MinPosition)
                            {
                                LogService.LogShowString("Z2轴移动超过限位！");
                                return;
                            }

                            _deviceManager.AxisMotion.SafeAbsoluteMove(_axisZ2, pos, true);
                            Thread.Sleep(RepeatLocationParam.WaitTime * 1000);
                            _deviceManager.AxisMotion.SafeAbsoluteMove(_axisZ2, _actualposZ2, true);
                        }

                        Thread.Sleep(RepeatLocationParam.WaitTime * 1000);

                        Thread.Sleep(1000);
                    }

                    LogService.LogShowString("轴重复定位完成！");
                });
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                SDCManager.Instance.SetUserRight(ProcessState.Stop);

                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
                IsStart = false;
                RepeatLocationParam.IsEnabled = true;
            }
        }

        /// <summary>
        /// 轴重复定位停止
        /// </summary>
        public void BtnStopCmd()
        {
            ct?.Cancel();
            Thread.Sleep(1000);
            IsStart = false;
            RepeatLocationParam.IsEnabled = true;
            LogService.LogShowString("轴重复定位停止！");
        }

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            _sdcParameter.RepeatLocationParameter.Item.UpdatePartParameter(RepeatLocationParam);

            _sdcParameter.RepeatLocationParameter.Item = RepeatLocationParam.Clone() as RepeatLocationParameterItem;
            _sdcParameter.RepeatLocationParameter.Write();

            LogService.LogInfoProcess("DMW,Z轴重复定位,OK");
        }

        #region 页面跳转

        /// <summary>
        /// 跳转气缸示教页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void CylinderTeachingCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.CylinderTeach);
        }

        /// <summary>
        /// 返回制造商维护首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.MFRMaintHome);
        }

        /// <summary>
        /// 轴操作
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ToAxisOperation(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.AxisOperation, RouterHelper.ZAxisRepeatPos);
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 轴移动前检查
        /// </summary>
        /// <returns>是否可移动</returns>
        private bool Check()
        {
            _deviceManager.PLCControler.LockSafeDoor();
            Thread.Sleep(1000);
            if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_46)
            {
                LogService.LogShowString("切割安全门打开，请关闭后重试!");
                return false;
            }

            if (!_axisZ1.State.Servo)
            {
                LogService.LogShowString("Z1轴未上使能");
                return false;
            }

            if (!_axisZ2.State.Servo)
            {
                LogService.LogShowString("Z2轴未上使能");
                return false;
            }

            if (!_axisZ1.State.AlreadyHome)
            {
                LogService.LogShowString("Z1轴未回原点");
                return false;
            }

            if (!_axisZ2.State.AlreadyHome)
            {
                LogService.LogShowString("Z2轴未回原点");
                return false;
            }

            return true;
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
