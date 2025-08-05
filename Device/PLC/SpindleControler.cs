using MaxWellData;
using MwFramework.Device;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.Device.PLC
{
    /// <summary>
    /// 主轴控制
    /// </summary>
    [Export(typeof(SpindleControler))]
    public class SpindleControler : PropertyChangedBase
    {
        #region Fields

        private double _axisXSpeed;
        private double _z1SpindleRPM;
        private double _z2SpindleRPM;
        private bool _isSpindleZ1Moving = false;
        private bool _isSpindleZ2Moving = false;
        private bool _isSpindleOn = false;

        /// <summary>
        /// 主轴Z1
        /// </summary>
        private IAxis _axisMain1;

        /// <summary>
        /// 主轴Z2
        /// </summary>
        private IAxis _axisMain2;

        #endregion

        #region Properties


        /// <summary>
        /// X轴速度
        /// </summary>
        public double AxisXSpeed
        {
            get => _axisXSpeed;
            set
            {
                if (_axisXSpeed != value)
                {
                    _axisXSpeed = value;
                    OnPropertyChanged(nameof(AxisXSpeed));
                }
            }
        }

        /// <summary>
        /// Z1主轴转速
        /// </summary>
        public double Z1SpindleRPM
        {
            get => _z1SpindleRPM;
            set
            {
                if (_z1SpindleRPM != value)
                {
                    _z1SpindleRPM = value;
                    OnPropertyChanged(nameof(Z1SpindleRPM));
                }
            }
        }

        /// <summary>
        /// Z2主轴转速
        /// </summary>
        public double Z2SpindleRPM
        {
            get => _z2SpindleRPM;
            set
            {
                if (_z2SpindleRPM != value)
                {
                    _z2SpindleRPM = value;
                    OnPropertyChanged(nameof(Z2SpindleRPM));
                }
            }
        }

        /// <summary>
        /// 主轴1运行状态
        /// </summary>
        public bool IsSpindleZ1Moving
        {
            get => _isSpindleZ1Moving;
            set
            {
                if (_isSpindleZ1Moving != value)
                {
                    _isSpindleZ1Moving = value;

                    if (!_isSpindleZ1Moving)
                    {
                        SpindleIdleTimeStatistics(AxisName.Axis_Main_1);
                    }

                    IsSpindleOn = _isSpindleZ1Moving || _isSpindleZ2Moving;

                    OnPropertyChanged(nameof(IsSpindleZ1Moving));
                }
            }
        }

        /// <summary>
        /// 主轴2运行状态
        /// </summary>
        public bool IsSpindleZ2Moving
        {
            get => _isSpindleZ2Moving;
            set
            {
                if (_isSpindleZ2Moving != value)
                {
                    _isSpindleZ2Moving = value;

                    if (!_isSpindleZ2Moving)
                    {
                        SpindleIdleTimeStatistics(AxisName.Axis_Main_2);
                    }

                    IsSpindleOn = _isSpindleZ1Moving || _isSpindleZ2Moving;

                    OnPropertyChanged(nameof(IsSpindleZ2Moving));
                }
            }
        }

        /// <summary>
        /// 主轴启动
        /// </summary>
        public bool IsSpindleOn
        {
            get => _isSpindleOn;
            set
            {
                if (_isSpindleOn != value)
                {
                    _isSpindleOn = value;

                    OnPropertyChanged(nameof(IsSpindleOn));
                }
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// initialize function
        /// </summary>
        public SpindleControler()
        {

        }

        #endregion

        #region Public Function

        /// <summary>
        /// 初始化主轴变量
        /// </summary>
        public void Initialize()
        {
            AxisXSpeed = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[8].ActVel;

            Z1SpindleRPM = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].ActPos;
            Z2SpindleRPM = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].ActPos;

            _axisMain1 = DeviceManager.Instance.GetAxisByName(AxisName.Axis_Main_1);
            _axisMain2 = DeviceManager.Instance.GetAxisByName(AxisName.Axis_Main_2);

            IsSpindleZ1Moving = _axisMain1.State.Moving;
            IsSpindleZ2Moving = _axisMain2.State.Moving;
        }

        /// <summary>
        /// 挂接主轴状态监控事件
        /// </summary>
        public void AttachStatusMonitor()
        {
            OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[8].PropertyChanged -= AxisXControler_PropertyChanged;
            OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[8].PropertyChanged += AxisXControler_PropertyChanged;

            OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].PropertyChanged -= SpindleZ1Controler_PropertyChanged;
            OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].PropertyChanged += SpindleZ1Controler_PropertyChanged;

            OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].PropertyChanged -= SpindleZ2Controler_PropertyChanged;
            OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].PropertyChanged += SpindleZ2Controler_PropertyChanged;

            OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.PropertyChanged -= SDC_STATUS_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.PropertyChanged += SDC_STATUS_Struct_Block_PropertyChanged;

            if (_axisMain1 != null)
            {
                _axisMain1.StateChanged -= AxisMain1_StateChanged;
                _axisMain1.StateChanged += AxisMain1_StateChanged;
            }

            if (_axisMain2 != null)
            {
                _axisMain2.StateChanged -= AxisMain2_StateChanged;
                _axisMain2.StateChanged += AxisMain2_StateChanged;
            }
        }

        private void SDC_STATUS_Struct_Block_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Homed))
            {
                if (!OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Homed)
                {
                    //TaskHelper.TaskRunWithoutToken("SDC_STATUS_Struct_Block_PropertyChanged",() =>
                    //{
                    //    if (_axisMain1 != null)
                    //    {
                    //        _axisMain1.StopMove();
                    //    }

                    //    if (_axisMain2 != null)
                    //    {
                    //        _axisMain2.StopMove();
                    //    }

                    //    //主轴停下后解锁设备安全门？
                    //    SDCManager.Instance.DeviceManager.PLCControler.UnlockCutDoor();
                    //    SDCManager.Instance.DeviceManager.PLCControler.UnlockLoadDoor();
                    //});
                }
            }
        }

        /// <summary>
        /// 拆离主轴状态监控事件
        /// </summary>
        public void DeteachStatusMonitor()
        {
            OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].PropertyChanged -= SpindleZ1Controler_PropertyChanged;
            OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].PropertyChanged -= SpindleZ2Controler_PropertyChanged;
            OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.PropertyChanged -= SDC_STATUS_Struct_Block_PropertyChanged;

            if (_axisMain1 != null)
            {
                _axisMain1.StateChanged -= AxisMain1_StateChanged;
            }

            if (_axisMain2 != null)
            {
                _axisMain2.StateChanged -= AxisMain2_StateChanged;
            }
        }

        /// <summary>
        /// 主轴运动
        /// </summary>
        /// <param name="axis">主轴对象</param>
        /// <param name="speed">主轴转速</param>
        public void MainAxisRun(IAxis axis, double speed)
        {
            //主轴运动前需锁定安全门
            SDCManager.Instance.DeviceManager.PLCControler.LockSafeDoor();

            Thread.Sleep(1000);

            if (!SDCManager.Instance.DeviceManager.PLCControler.IsCutDoorLock())
            {
                LogService.LogShowString("切割安全门打开，请关闭后重试!");
                return;
            }

            AxisName axisName = (AxisName)axis.AxisIndex;

            while (true)
            {
                if (SDCManager.Instance.DeviceManager.PLCControler.IsCutDoorLock())
                {
                    if (axisName == AxisName.Axis_Main_1)
                    {
                        axis.Param.Velocity = speed;
                        axis.IssueParam();

                        Thread.Sleep(500);

                        OrmonDataManager.SDC_AXIS_CMD.SDC_AXIS_CMD_Struct_Block.ListOfAxisCMDStruct[5].WritePropertyByName("VelMove_sw", true);
                        Thread.Sleep(100);
                        OrmonDataManager.SDC_AXIS_CMD.SDC_AXIS_CMD_Struct_Block.ListOfAxisCMDStruct[5].WritePropertyByName("VelMove_sw", false);

                        break;
                    }
                    else if (axisName == AxisName.Axis_Main_2)
                    {
                        axis.Param.Velocity = speed;
                        axis.IssueParam();

                        Thread.Sleep(500);
                        OrmonDataManager.SDC_AXIS_CMD.SDC_AXIS_CMD_Struct_Block.ListOfAxisCMDStruct[6].WritePropertyByName("VelMove_sw", true);
                        Thread.Sleep(100);
                        OrmonDataManager.SDC_AXIS_CMD.SDC_AXIS_CMD_Struct_Block.ListOfAxisCMDStruct[6].WritePropertyByName("VelMove_sw", false);

                        break;
                    }
                }
            }
        }

        /// <summary>
        /// 主轴停止
        /// </summary>
        /// <param name="axis">主轴对象</param>
        public void MainAxisStop(IAxis axis)
        {
            axis.StopMove();
        }

        #endregion

        #region Private Function

        private void AxisXControler_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ActVel")
            {
                AxisXSpeed = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[8].ActVel;
            }
        }

        private void SpindleZ1Controler_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ActPos")
            {
                Z1SpindleRPM = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].ActPos;
            }
        }

        private void SpindleZ2Controler_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ActPos")
            {
                Z2SpindleRPM = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].ActPos;
            }
        }

        /// <summary>
        /// 主轴1状态刷新事件
        /// </summary>
        /// <param name="obj">刷新属性名</param>
        private void AxisMain1_StateChanged(string obj)
        {
            IsSpindleZ1Moving = _axisMain1.State.Moving;
        }

        /// <summary>
        /// 主轴2状态刷新事件
        /// </summary>
        /// <param name="obj">刷新属性名</param>
        private void AxisMain2_StateChanged(string obj)
        {
            IsSpindleZ2Moving = _axisMain2.State.Moving;
        }

        /// <summary>
        /// 主轴停止时间统计
        /// </summary>
        private void SpindleIdleTimeStatistics(AxisName axisName)
        {
            /*任何时刻只要关闭一个主轴就算主轴停止时刻*/
            if (axisName == AxisName.Axis_Main_1)
            {
                LogService.LogDebugInfo($"主轴1停止时刻:{DateTime.Now.ToString("yyyy/MM/dd-HH:mm:ss")}");
                SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.StopTime_Axis = DateTime.Now;
            }
            else if (axisName == AxisName.Axis_Main_2)
            {
                LogService.LogDebugInfo($"主轴2停止时刻:{DateTime.Now.ToString("yyyy/MM/dd-HH:mm:ss")}");
                SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.StopTime_Axis = DateTime.Now;
            }
        }

        #endregion

        #region Destruct Function
        
        /// <summary>
        /// destruct function
        /// </summary>
        ~SpindleControler()
        {
            OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].PropertyChanged -= SpindleZ1Controler_PropertyChanged;
            OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].PropertyChanged -= SpindleZ2Controler_PropertyChanged;

            if (_axisMain1 != null)
            {
                _axisMain1.StateChanged -= AxisMain1_StateChanged;
            }

            if (_axisMain2 != null)
            {
                _axisMain2.StateChanged -= AxisMain2_StateChanged;
            }
        }

        #endregion 
    }
}
