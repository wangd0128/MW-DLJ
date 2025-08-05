using Maxwell.SemiFramework.Data.DirectView;
using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.AlarmManager.Interface;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using Stylet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// NCS清洁
    /// </summary>
    public class NCSCleaningViewModel : Screen, IPage
    {
        #region Public Properties

        /// <summary>
        /// 界面名
        /// </summary>
        public string Name { get; set; } = "NCSCleaning";

        /// <summary>
        /// Ncs清洁的UI参数
        /// </summary>
        public NCSCleaningViewModelParameter Parameter { get; set; } = new NCSCleaningViewModelParameter();
        #endregion

        #region Private Fields

        /// <summary>
        /// 原界面名
        /// </summary>
        private string _sourcePageName;

        /// <summary>
        /// 界面调整上下文
        /// </summary>
        private object _jumpContext;

        /// <summary>
        /// 硬件对象
        /// </summary>
        private DeviceManager _deviceManager = null;

        #endregion

        /// <summary>
        /// initialize function
        /// </summary>
        public NCSCleaningViewModel()
        {
            _deviceManager = DeviceManager.Instance;
        }

        #region private Methods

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

        /// <summary>
        /// 界面加载自动安全操作
        /// </summary>
        /// <param name="isLoad">界面加载?</param>
        private void SafeOperator(bool isLoad)
        {
            try
            {
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                MoveToSafePos();
                _deviceManager.PLCControler.OperateNCSBox(isLoad);

                if (DeviceManager.Instance.SpindleControler.IsSpindleOn)
                {
                    _deviceManager.SpindleControler.MainAxisStop(_deviceManager.GetAxisByName(AxisName.Axis_Main_1));
                    _deviceManager.SpindleControler.MainAxisStop(_deviceManager.GetAxisByName(AxisName.Axis_Main_2));
                }
                else
                {
                    _deviceManager.PLCControler.UnlockCutDoor();
                }
                _deviceManager.PLCControler.WaitTL("TL_47", "切割门解锁", 10);
                LogService.LogShowString("NCS清洁界面打开，位置移动完成。");
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
            }
            finally
            {
                Parameter.IsViewCanOperator = true;
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
            }
        }

        /// <summary>
        /// 移动到轴避位
        /// </summary>
        private void MoveToSafePos()
        {
            double x = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[8].Pos_1;  //X轴上料位置
            double y1HomePos = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[9].Pos_0;    //Y轴原点偏移
            double y2HomePos = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[10].Pos_0;

            //XYZ轴回安全位置
            _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Z_1), 0, false);
            _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Z_2), 0, false);
            _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Y_1), y1HomePos, false);
            _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Y_2), y2HomePos, false);
            _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_X), x, false);
            DeviceManager.Instance.GetAxisByName(AxisName.Axis_X).WaitPosition(60 * 1000);
            DeviceManager.Instance.GetAxisByName(AxisName.Axis_Y_1).WaitPosition(60 * 1000);
            DeviceManager.Instance.GetAxisByName(AxisName.Axis_Z_1).WaitPosition(60 * 1000);
            DeviceManager.Instance.GetAxisByName(AxisName.Axis_Y_2).WaitPosition(60 * 1000);
            DeviceManager.Instance.GetAxisByName(AxisName.Axis_Z_2).WaitPosition(60 * 1000);
        }

        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            try
            {
                if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_100) || e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_102))
                {
                    Parameter.IsWaterOpen = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_100 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_102;
                }

                if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_101) || e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_103))
                {
                    Parameter.IsWaterOpen = !(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_101 && OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_103);
                }

                if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_60) || e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_62))
                {
                    Parameter.IsAirOpen = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_60 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_62;
                }

                if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_61) || e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_63))
                {
                    Parameter.IsAirOpen = !(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_61 && OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_63);
                }

                if (e.PropertyName.Contains("Data_54"))
                {
                    double z1SensorVoltage = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_54;
                    if (z1SensorVoltage != 0)
                    {
                        Parameter.Z1SensorVoltage = z1SensorVoltage;
                        double value = Math.Round(z1SensorVoltage / Parameter.Z1RefSensorVoltage * 100, 1);
                        if (value >= 0)
                        {
                            Parameter.Z1Schedule = value;
                        }
                    }
                }

                if (e.PropertyName.Contains("Data_55"))
                {
                    double z2SensorVoltage = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_55;
                    if (z2SensorVoltage != 0)
                    {
                        Parameter.Z2SensorVoltage = z2SensorVoltage;
                        double value = Math.Round(z2SensorVoltage / Parameter.Z2RefSensorVoltage * 100, 1);
                        if (value >= 0)
                        {
                            Parameter.Z2Schedule = value;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }
        #endregion

        #region Public Methods

        /// <summary>
        /// 界面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            Register();
            RouterHelper.FootVM.ShowDirect();
            base.OnViewLoaded();
        }

        /// <summary>
        /// Ncs吹气
        /// </summary>
        public void BtnAirOper()
        {
            try
            {
                if (Parameter.IsAirOpen)
                {
                    _deviceManager.PLCControler.CloseNCSAir();
                }
                else
                {
                    _deviceManager.PLCControler.OpenNCSAir();
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// NCS清洗水
        /// </summary>
        public void BtnWaterOper()
        {
            try
            {
                if (Parameter.IsWaterOpen)
                {
                    _deviceManager.PLCControler.CloseNCSWater();
                }
                else
                {
                    _deviceManager.PLCControler.OpenNCSWater();
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 界面Unload
        /// </summary>
        public void ViewUnload()
        {
            try
            {
      
#if Debug
#else
                /*todo:旧版本主线程同步移动轴，异步移动轴不可取，确认是否需要操作轴*/
                //_deviceManager.PLCControler.OperateNCSBox(false);
#endif
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
          
        }

        /// <summary>
        /// 界面跳转
        /// </summary>
        public void GoBack()
        {
            try
            {
                Disregister();
#if Debug
#else
                /*todo:旧版本主线程同步移动轴，异步移动轴不可取，确认是否需要操作轴*/
                _deviceManager.PLCControler.OperateNCSBox(false);
#endif
                RouterHelper.Jump(_sourcePageName, _jumpContext);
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
            if (args != null)
            {
                if (args.Length > 0)
                {
                    _sourcePageName = args[0].ToString();
                }

                if (args.Length > 1)
                {
                    _jumpContext = args[1];
                }
            }


#if Debug
#else
            Parameter.IsViewCanOperator = false;
            Parameter.IsWaterOpen = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_100 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_102;
            Parameter.IsAirOpen = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_60 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_62;
            Parameter.Z1SensorVoltage = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_54;
            Parameter.Z2SensorVoltage = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_55;
            Parameter.Z1Schedule = Math.Round(Parameter.Z1SensorVoltage / Parameter.Z1RefSensorVoltage * 100, 1);
            Parameter.Z2Schedule = Math.Round(Parameter.Z2SensorVoltage / Parameter.Z2RefSensorVoltage * 100, 1);
           

            /*todo:增加超时机制*/
            TaskHelper.TaskRunWithoutToken("NCSCleanSafeMoveingTask", () =>
            {
                SafeOperator(true);
            });
#endif
        }

        #endregion
    }

    /// <summary>
    /// NCS清洁UI参数
    /// </summary>
    public class NCSCleaningViewModelParameter : PropertyChangedBase
    {
        private string btnWaterName = "清洗水 ON";

        /// <summary>
        /// 清洗水-开关名称
        /// </summary>
        public string BtnWaterName
        {
            get { return btnWaterName; }
            private set { btnWaterName = value; NotifyOfPropertyChange(nameof(BtnWaterName)); }
        }

        private string btnAirName = "吹气 ON";

        /// <summary>
        /// NCS吹气-开关名称
        /// </summary>
        public string BtnAirName
        {
            get { return btnAirName; }
            private set { btnAirName = value; NotifyOfPropertyChange(nameof(BtnAirName)); }
        }

        private double z1RefSensorVoltage = 5;

        /// <summary>
        /// z1参考电压
        /// </summary>
        public double Z1RefSensorVoltage
        {
            get { return z1RefSensorVoltage; }
            set { z1RefSensorVoltage = value; NotifyOfPropertyChange(nameof(Z1RefSensorVoltage)); }
        }

        private double z2RefSensorVoltage = 5;

        /// <summary>
        /// z2参考电压
        /// </summary>
        public double Z2RefSensorVoltage
        {
            get { return z2RefSensorVoltage; }
            set { z2RefSensorVoltage = value; NotifyOfPropertyChange(nameof(Z2RefSensorVoltage)); }
        }

        private double z1SensorVoltage;

        /// <summary>
        /// z2传感器电压
        /// </summary>
        public double Z1SensorVoltage
        {
            get { return z1SensorVoltage; }
            set { z1SensorVoltage = value; NotifyOfPropertyChange(nameof(Z1SensorVoltage)); }
        }

        private double z2SensorVoltage;

        /// <summary>
        /// z2传感器电压
        /// </summary>
        public double Z2SensorVoltage
        {
            get { return z2SensorVoltage; }
            set { z2SensorVoltage = value; NotifyOfPropertyChange(nameof(Z2SensorVoltage)); }
        }

        private double z1Schedule;

        /// <summary>
        /// z2传感器电压 / 参考电压 * 100%
        /// </summary>
        public double Z1Schedule
        {
            get { return z1Schedule; }
            set { z1Schedule = value; NotifyOfPropertyChange(nameof(Z1Schedule)); }
        }

        private double z2Schedule;

        /// <summary>
        /// z2传感器电压 / 参考电压 * 100%
        /// </summary>
        public double Z2Schedule
        {
            get { return z2Schedule; }
            set { z2Schedule = value; NotifyOfPropertyChange(nameof(Z2Schedule)); }
        }

        private bool isWaterOpen = false;

        /// <summary>
        /// 指示切割水开启状态
        /// </summary>
        public bool IsWaterOpen
        {
            get => isWaterOpen;
            set
            {
                isWaterOpen = value;
                var name = isWaterOpen ? "清洗水 OFF" : "清洗水 ON";
                BtnWaterName = name;
            }
        }

        private bool isAirOpen;

        /// <summary>
        /// 指示Ncs吹起是否开启
        /// </summary>
        public bool IsAirOpen
        {
            get => isAirOpen;
            set
            {
                isAirOpen = value;
                var name = isAirOpen ? "吹气 OFF" : "吹气 ON";
                BtnAirName = name;
            }
        }

        private bool isViewCanOperator = true;

        /// <summary>
        /// 指示Ncs吹起是否开启
        /// </summary>
        public bool IsViewCanOperator
        {
            get => isViewCanOperator;
            set
            {
                isViewCanOperator = value;
                NotifyOfPropertyChange(nameof(IsViewCanOperator));
            }
        }
    }
}
