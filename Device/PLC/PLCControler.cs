using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Threading;
using System.Threading.Tasks;
using MaxWellData;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;

namespace MXSDC2023.Device.PLC
{
    /// <summary>
    /// PLC控制类
    /// </summary>
    public class PLCControler
    {
        #region 静态变量

        public const string ContactThetaNowName = "ContactThetaNow";

        public const string ContactThetaCompletedTimesName = "ContactThetaCompletedTimes";

        private const double Timeout = 5.0;

        /// <summary>
        /// 等待上料门锁定超时信号
        /// </summary>
        private const int WAITFORSIGNALTIMEOUT = 1000 * 5;

        private const int NCS1DONE = 0B1 << 0;

        private const int NCS2DONE = 0B1 << 1;

        private const int CS1DONE = 0B1 << 2;

        private const int CS2DONE = 0B1 << 3;

        private const int SHARPEN1DONE = 0B1 << 4;

        private const int SHARPEN2DONE = 0B1 << 5;

        private const int NCS1ERROR = 0B1 << 6;

        private const int NCS2ERROR = 0B1 << 7;

        private const int CSERROR = 0B1 << 8;

        private const int SHARPEN1ERROR = 0B1 << 9;

        private const int SHARPEN2ERROR = 0B1 << 10;
        #endregion

        #region Fields

        /// <summary>
        /// data struct
        /// </summary>
        private SDC_DATA_Struct_Block _dataStructBlock = null;

        /// <summary>
        /// 心跳检测线程
        /// </summary>
        private Task _heartbeatTask;

        /// <summary>
        /// PC心跳监控线程TOKEN
        /// </summary>
        private CancellationTokenSource _tokenSource;

        /// <summary>
        /// 参数变更事件
        /// </summary>
        private event Action<ParameterChangedEventArgs> ParameterChanged;

        /// <summary>
        /// 切割水状态监控
        /// </summary>
        private bool _isCutWaferOn = false;

        /// <summary>
        /// 等待上料门锁定信号量
        /// </summary>
        private AutoResetEvent _waitForLoadDoorLocked = new AutoResetEvent(false);

        /// <summary>
        /// 加工盘真空释放时间计时器
        /// </summary>
        private Stopwatch _ctRleaseStopwatch = new Stopwatch();

        /// <summary>
        /// 加工物真空释放时间计时器
        /// </summary>
        private Stopwatch _waferReleaseStopwatch = new Stopwatch();

        #endregion

        #region Propertys

        /// <summary>
        /// 信号灯控制
        /// </summary>
        public SignalLampControler SignalLampControler { get; private set; }
        /// <summary>
        /// 切割流程执行失败通知
        /// </summary>
        public event Action<bool> CutFailureNotify;

        /// <summary>
        /// Z1刀切割完成信号通知
        /// </summary>
        public event Action<short> Z1CutFinishIdChangedNotify;

        /// <summary>
        /// Z1刀切割中信号通知
        /// </summary>
        public event Action<short> Z1CutGoingIdChangedNotify;

        /// <summary>
        /// Z2刀切割完成信号通知
        /// </summary>
        public event Action<short> Z2CutFinishIdChangedNotify;

        /// <summary>
        /// Z2刀切割中信号通知
        /// </summary>
        public event Action<short> Z2CutGoingIdChangedNotify;

        /// <summary>
        /// PLC报警通知
        /// </summary>
        public event Action<bool> PlcAlarmChangedNotify;

        /// <summary>
        /// 破刀通知
        /// </summary>
        public event Action<short, SensorState, short, SensorState> BladeBrokenNotify;

        /// <summary>
        /// 部分IO状态监控事件
        /// </summary>
        public event Action<string> StatusChangeNotify;

        /// <summary>
        /// 切割水状态
        /// </summary>
        public bool IsCutWaterOn { get; private set; }

        /// <summary>
        /// Y1轴位置变更事件
        /// </summary>
        public event Action<float> Axis_Y1PosChanged;

        /// <summary>
        /// 加工盘锁定解除事件
        /// </summary>
        public event Action CTReleasedNotify;

        public object LockPlcConnected = new object();

        public bool IsPlcConnected { get; set; }

        /// <summary>
        /// 加工物真空解除事件
        /// </summary>
        public event Action WaferReleasedNotify;

        /// <summary>
        /// 硬急停事件
        /// </summary>
        public event Action EmergencyNotify;

        #endregion

        #region Initialize Function

        /// <summary>
        /// PLC构造函数
        /// </summary>
        public PLCControler()
        {
            OrmonDataManager.DisConnectEvent += new Action<string>(OrmonDisConnectNotify);
            OrmonDataManager.ConnectEvent += new Action<string>(OrmonConnectNotify);
            this.SignalLampControler = new SignalLampControler();

            _dataStructBlock = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block;

            _isCutWaferOn = IsCutWaterOpen();

            _tokenSource = new CancellationTokenSource();
        }
        #endregion

        #region Public Function

        public void StartStatusMonitor()
        {
            if (OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Homed)
            {
                SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsEmergencyHandling = false;
            }

            OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.PropertyChanged += SDC_STATUS_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[9].PropertyChanged += Axis_Y1StateChanged;

            TaskHelper.TaskRunWithoutToken("CTReleaseTimeTask", () =>
             {
                 while (true)
                 {
                     if (_ctRleaseStopwatch.ElapsedMilliseconds > Timeout * 1000 && _ctRleaseStopwatch.IsRunning)
                     {
                         if (!_dataStructBlock.TL_16)
                         {
                             _ctRleaseStopwatch.Stop();
                             _ctRleaseStopwatch.Reset();

                             CTReleasedNotify?.Invoke();
                         }
                     }

                     Thread.Sleep(100);
                 }
             });

            TaskHelper.TaskRunWithoutToken("WaferReleaseTimerTask", () =>
             {
                 while (true)
                 {
                     double checkTime = SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item.VacuumCheckTime;

                     if (_waferReleaseStopwatch.ElapsedMilliseconds > checkTime * 1000 && _waferReleaseStopwatch.IsRunning)
                     {
                         if (!_dataStructBlock.TL_18)
                         {
                             _waferReleaseStopwatch.Stop();
                             _waferReleaseStopwatch.Reset();

                             WaferReleasedNotify?.Invoke();
                         }
                     }

                     Thread.Sleep(100);
                 }
             });
        }

        /// <summary>
        /// 是否破刀报警
        /// </summary>
        /// <returns>false：未破刀报警；true：破刀报警</returns>
        public bool IsBreakAlarm()
        {
            return (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Alarm_20") || (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Alarm_21") ||
                         (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Alarm_22") || (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Alarm_23");
        }
        #region 全自动操作

        /// <summary>
        /// 停止全自动
        /// </summary>

#if EIP
        public void StopAuto() => OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Stop", true);
#else
        public void StopAuto()
        {
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Stop", true);
            Thread.Sleep(60);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Stop", false);
        }
#endif

        /// <summary>
        /// 继续全自动
        /// </summary>
#if EIP
        public void ContinueAuto()
        {
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Pause", true);
            Thread.Sleep(80);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Pause", false);
        }
#else
        public void ContinueAuto()
        {
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("PauseLoadWafer", true);
            Thread.Sleep(80);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("PauseLoadWafer", false);
        }
#endif

        /// <summary>
        /// 暂停全自动
        /// </summary>
        public void PauseAuto()
        {
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Pause", false);
            Thread.Sleep(90);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Pause", true);
        }


            /// <summary>
            /// 开始全自动
            /// </summary>
#if EIP
            public void StartAuto() => OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Auto", true);
#else
        public void StartAuto()
        {
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Auto", true);
            Thread.Sleep(90);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Auto", false);
        }
#endif

        /// <summary>
        /// 指示PLC是否处于全自动开始状态
        /// </summary>
        /// <returns>
        /// true : 开始
        /// <br/>
        /// false: 未开始
        /// </returns>
        public bool IsOnAutoRunning()
        {
            return OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Running;
        }

        /// <summary>
        /// 指示PLC是否处于全自动停止状态
        /// </summary>
        /// <returns>
        /// true : 停止
        /// <br/>
        /// false: 未停止
        /// </returns>
        public bool IsOnAutoStopping()
        {
            return OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Stop;
        }

        /// <summary>
        /// 指示PLC是否处于自动模式
        /// </summary>
        /// <returns>
        /// true : 处于
        /// <br/>
        /// false: 未处于
        /// </returns>
        public bool IsOnAutoMode()
        {
            return OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Auto;
        }

        /// <summary>
        /// 等待PLC全自动停止完成
        /// </summary>
        /// <param name="timeout">等待时间</param>
        /// <exception cref="Exception">超时报警</exception>
        public void WaitPLCStop(int timeout = 600 * 1000)
        {
            Stopwatch sw = new Stopwatch();
            sw.Restart();

            while (sw.ElapsedMilliseconds < timeout)
            {
                //此处需确认是否仅监视Stop信号即可，继续切割情况下Stop信号存在不会保持的现象
                if (IsOnAutoStopping() || !IsOnAutoRunning())
                {
                    sw.Stop();
                    return;
                }

                Thread.Sleep(10);
            }

            sw.Stop();

            LogService.LogDebugInfo("等待PLC停止超时");

            throw new Exception("等待PLC停止超时");
        }

        /// <summary>
        /// 等待PLC全自动运行完成
        /// </summary>
        /// <param name="timeout">等待时间</param>
        /// <exception cref="Exception">超时报警</exception>
        /// <returns>true: 等待PLC运行完成 false:等待超时</returns>
        public bool WaitPLCDone(int timeout = 600 * 1000)
        {
            Stopwatch sw = new Stopwatch();
            sw.Restart();

            while (sw.ElapsedMilliseconds < timeout)
            {
                //此处需确认是否仅监视Stop信号即可，继续切割情况下Stop信号存在不会保持的现象
                if (!IsOnAutoRunning())
                {
                    sw.Stop();
                    return true;
                }

                Thread.Sleep(10);
            }

            sw.Stop();

            LogService.LogDebugInfo("等待PLC停止超时");

            return false;
        }
        #endregion

        /// <summary>
        ///  操作NCS上盖
        /// </summary>
        /// <param name="isOpen">true:打开；false关闭</param>
        public void OperateNCSBox(bool isOpen)
        {
            try
            {
                //打开NCS上盖
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_40", isOpen);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_41", !isOpen);

                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_42", isOpen);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_43", !isOpen);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 关闭CT清洁
        /// </summary>
        public void CloseCtClean()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_210", false);
        }

        /// <summary>
        /// 关闭ST清洁
        /// </summary>
        public void CloseStClean()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_205", false);
        }

        /// <summary>
        /// 设置相关功能是否启用
        /// </summary>
        /// <param name="Enables">是否启用的连续标志位数组</param>
        public void SetRecipe1(params bool[] Enables)
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_1", GetBitByEnable(Enables.ToList()));
        }

        /// <summary>
        /// 指示切割水是否打开
        /// </summary>
        /// <returns>
        /// true : 打开
        /// <br/>
        /// false: 未打开
        /// </returns>
        public bool IsCutWaterOpen()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return false;
            }

            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82
                   || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_86
                   || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90
                   || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_94;
        }

        /// <summary>
        /// 指示Z1刀架是否打开
        /// </summary>
        /// <returns>
        /// true : 打开
        /// <br/>
        /// false: 未打开
        /// </returns>
        public bool IsZ1KnifeOpen()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_34;
        }

        /// <summary>
        /// 指示Z2刀架是否打开
        /// </summary>
        /// <returns>
        /// true : 打开
        /// <br/>
        /// false: 未打开
        /// </returns>
        public bool IsZ2KnifeOpen()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_36;
        }

        /// <summary>
        /// 左刀轮推杆气缸推出
        /// </summary>
        public void PushLeftBladeCylinder()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_34", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_34", false);
        }

        /// <summary>
        /// 左刀轮推杆气缸返回
        /// </summary>
        public void BackLeftBladeCylinder()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_35", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_35", false);
        }

        /// <summary>
        /// 右刀轮推杆气缸返回
        /// </summary>
        public void BackRightBladeCylinder()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_37", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_37", false);
        }

        /// <summary>
        /// 右刀轮推杆气缸
        /// </summary>
        public void PushRightBladeCylinder()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_36", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_36", false);
        }


        /// <summary>
        /// 开启Ncs切割清洁水
        /// </summary>
        public void OpenNCSWater()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_100", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_100", false);

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_102", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_102", false);
        }

        /// <summary>
        /// 关闭Ncs切割清洁水
        /// </summary>
        public void CloseNCSWater()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_101", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_101", false);

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_103", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_103", false);
        }

        /// <summary>
        /// 开启Ncs吹气
        /// </summary>
        public void OpenNCSAir()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_60", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_60", false);

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_62", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_62", false);
        }

        /// <summary>
        /// 关闭Ncs吹气
        /// </summary>
        public void CloseNCSAir()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_61", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_61", false);

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_63", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_63", false);
        }

        /// <summary>
        /// PLC切割安全门是否安全
        /// </summary>
        /// <param name="needLock">是否先执行安全门锁定</param>
        /// <returns>
        /// true ：锁定
        /// <br/>
        /// false：未锁定
        /// </returns>
        public bool IsCutSafeState(bool needLock)
        {
            if (needLock)
            {
                LockSafeDoor();
                Thread.Sleep(1000);
            }

            return (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("TL_46");
        }

        /// <summary>
        /// 锁定安全门操作
        /// </summary>
        public void LockSafeDoor()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_46", true); //切割门
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_46", false);
            //OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_1", true); //上料门
            //Thread.Sleep(30);
            //OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_1", false);
        }

        /// <summary>
        /// 解锁切割门
        /// </summary>
        public void UnlockCutDoor()
        {
            //切割门
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_47", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_47", false);
        }

        /// <summary>
        /// 解锁上料安全门
        /// </summary>
        public void UnlockLoadDoor()
        {
            //上料门
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_2", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_2", false);
        }

        /// <summary>
        /// 切割安全门是否锁定
        /// </summary>
        /// <returns>
        /// true : 锁定
        /// <br/>
        /// false: 解锁
        /// </returns>
        public bool IsCutDoorLock()
        {
            return bool.Parse(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("TL_46").ToString());
        }

        /// <summary>
        /// 过气帘标志
        /// </summary>
        /// <param name="value">true:启用 false:禁用</param>
        /// <param name="kerfOrPause">kerf/pause</param>
        public void AirFlowPass(bool value, bool kerfOrPause)
        {
            if (value)
            {
                if (kerfOrPause)
                {
                    //kerf过气帘
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_139", value);
                }
                else
                {
                    //暂停过气帘
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_140", value);
                }
            }
            else
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_140", value);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_139", value);
            }
        }

        /// <summary>
        /// 真空检查
        /// </summary>
        /// <returns>
        
        public void VacuumCheck()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_24", true);
            Thread.Sleep(100);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_24", false);
        }

        /// <summary>
        /// 获取工作台吸真空状态
        /// </summary>
        /// <returns>
        /// true : 吸住,有产品
        /// <br/>
        /// false: 未吸住
        /// </returns>
        public bool IsStageVacuumOn()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return false;
            }

            return (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("TL_18");
        }

        /// <summary>
        /// 平台压铁环气缸压紧状态
        /// </summary>
        /// <returns>
        /// true : 压紧
        /// <br/>
        /// false: 其他情况
        /// </returns>
        public bool IsStageSideVacumnOn()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return false;
            }

            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_38;
        }

        /// <summary>
        /// 是否开启了Load真空
        /// </summary>
        /// <returns>true:打开；false:未开启</returns>
        public bool IsOpenLoadAir()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_10;
        }

        /// <summary>
        /// 下料吸盘吸状态
        /// </summary>
        /// <returns>true:打开；false:未开启</returns>
        public bool IsUnLoadDrawOn()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_12;
        }

        /// <summary>
        /// 清洗盘真空吸状态
        /// </summary>
        /// <returns>true:打开；false:未开启</returns>
        public bool IsCleanBlowOn()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return false;
            }

            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_14;
        }

        /// <summary>
        /// 是否料盒更新完成
        /// </summary>
        /// <returns>
        /// true : 料盒更新完成
        /// <br/>
        /// false: 料盒未更新
        /// </returns>
        public bool IsCassetteUpdated()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_0;
        }

        /// <summary>
        /// 设定对准状态
        /// </summary>
        /// <param name="value">PC是否执行Kerf</param>
        public void SetAlignStatus()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_170", true);
            Thread.Sleep(100);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_170", false);
        }


        /// <summary>
        /// 设定Kerf状态
        /// </summary>
        /// <param name="value">PC是否执行Kerf</param>
        public void SetKerfStatus(bool value)
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_171", value);
        }

        /// <summary>
        /// 重置切割信号状态
        /// </summary>
        public void ResetCutSignal()
        {
#if EIP
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStop", true);
#else
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStart", false);
            LogService.LogInfoOperation("CutStart置false 成功");
            Thread.Sleep(50);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStop", true);
            Thread.Sleep(50);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutPause", false);
            Thread.Sleep(50);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStop", false);

#endif
        }

        /// <summary>
        /// 重置切割完成标志
        /// </summary>
        public void ResetCutDone()
        {
            OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.WritePropertyByName("CutDone", false);
        }

        /// <summary>
        /// 设定切割开始
        /// </summary>
        public void SetCutStart()
        {
#if EIP
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutPause", false);
            //此延时为EIP写入信号无法确保先后顺序添加
            Thread.Sleep(100);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStop", false);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStart", true);
#else
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutPause", false);
            Thread.Sleep(100);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStop", false);
            Thread.Sleep(100);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStart", true);
            Thread.Sleep(100);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStart", false);
#endif
        }

        /// <summary>
        /// 设定PLC切割暂停
        /// </summary>
        /// <param name="pause">true:暂停 false:继续</param>
        public void SetCutPause(bool pause)
        {
            LogService.LogDebugInfo($"CutPause = {pause}");
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutPause", pause);
            //此延时为EIP写入信号无法确保先后顺序添加
            Thread.Sleep(100);
        }


        /// <summary>
        /// 设定停止PLC切割
        /// </summary>
        public void SetCutStop()
        {
#if EIP
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStop", true);
#else
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStop", true);
            Thread.Sleep(100);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStop", false);
#endif
        }

        /// <summary>
        /// PLC是否切割完成
        /// </summary>
        /// <returns>
        /// true : 切割完成
        /// <br/>
        /// false: 未完成
        /// </returns>
        public bool IsCutDone()
        {
            bool res = false;

            // 切割流程失败报警
            res |= (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Alarm_114");
            res |= (bool)OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.ReadPropertyByName("CutDone");
            return res;
        }

        /// <summary>
        /// 是否切割进行中
        /// </summary>
        /// <returns>
        /// true : 切割中
        /// <br/>
        /// false: 未处于切割
        /// </returns>
        public bool IsCutting()
        {
            return (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("TL_200");
        }

        /// <summary>
        /// 设定主轴速度
        /// </summary>
        /// <param name="spindleRevZ1">z1轴速度</param>
        /// <param name="spindleRevZ2">z2轴速度</param>
        public void SetSpindleSpeed(float spindleRevZ1, float spindleRevZ2)
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_101", spindleRevZ1);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_102", spindleRevZ2);
        }

        public void SetCutMethod(int cutMethod)
        {
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutPara_0", cutMethod);
        }

        /// <summary>
        ///  下发切割数据到A1
        /// </summary>
        /// <param name="cutMethod">切割方式</param>
        /// <param name="z1TotalNub">z1切割总数量</param>
        /// <param name="z2TotalNub">z2切割总数量</param>
        /// <param name="z1Index">z1第几刀</param>
        /// <param name="z2Index">z2第几刀</param>
        /// <param name="moveStart">移动开始位置</param>
        /// <param name="modeEnd">移动结束位置</param>
        /// <param name="z1CutStart">z1切割开始位置</param>
        /// <param name="z1CutEnd">z1切割结束位置</param>
        /// <param name="z2CutStart">z2切割开始位置</param>
        /// <param name="z2CutEnd">z2切割结束位置</param>
        /// <param name="z1">z1高度</param>
        /// <param name="z2">z2高度</param>
        /// <param name="y1">y1位置</param>
        /// <param name="y2">y2位置</param>
        /// <param name="speed">速度</param>
        /// <param name="angle">角度</param>
        /// <param name="cutting">0：正常切割；1：SUB磨刀</param>
        /// <returns>
        /// true : 下发成功
        /// <br/>
        /// false: 下发失败
        /// </returns>
        public bool SetCuttingDataToPlcA1(
            int cutMethod,
            int z1TotalNub,
            int z2TotalNub,
            int z1Index,
            int z2Index,
            float moveStart,
            float modeEnd,
            float z1CutStart,
            float z1CutEnd,
            float z2CutStart,
            float z2CutEnd,
            float z1,
            float z2,
            float y1,
            float y2,
            float speed,
            float angle,
            bool cutting)
        {
            try
            {
                if (!SetDoneA1(false))
                {
                    LogService.LogDebugInfo("运动命令标志，写入A1信号：False,写入失败！");
                    return false;
                }
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.CutPara_0 = (short)cutMethod;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.CutPara_1 = (short)z1TotalNub;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.CutPara_2 = (short)z2TotalNub;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.CutPara_3 = (short)(cutting ? 0 : 1);
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.CutIDZ1_A1 = (short)z1Index;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.CutIDZ2_A1 = (short)z2Index;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XVelocity_A1 = speed;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XStartPosition_A1 = moveStart;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XEndPosition_A1 = modeEnd;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XCutONPosition_A1_0 = z1CutStart;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XCutOFFPosition_A1_0 = z1CutEnd;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XCutONPosition_A1_1 = z2CutStart;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XCutOFFPosition_A1_1 = z2CutEnd;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.Y1Position_A1 = y1;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.Z1Position_A1 = z1;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.Y2Position_A1 = y2;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.Z2Position_A1 = z2;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.ThetaPosition_A1 = angle;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.OnDataChanged();
                Thread.Sleep(200);
                for (int i = 0; i <= 15; i++)
                {
                    //写入完成检查
                    if (OrmonDataManager.SyncWriteOrmonDataWithReadCheck(OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block))
                    {
                        Thread.Sleep(100);
                        if (!SetDoneA1(true))
                        {
                            LogService.LogDebugInfo("运动命令标志，写入A1信号：True,写入失败！");
                            return false;
                        }
                        LogService.LogDebugInfo("运动命令标志，写入A1信号：True,写入成功！");
                        return true;
                    }
                    Thread.Sleep(100);
                }
                LogService.LogDebugInfo("运动命令写入A1，超时未写入成功！");
                return false;
            }
            catch (Exception ex)
            {
                LogService.LogShowString($"A1下发数据异常：{ex.Message}");
                return false;

            }

        }

        /// <summary>
        ///  下发切割数据到A2
        /// </summary>
        /// <param name="cutMethod">切割方式</param>
        /// <param name="z1TotalNub">z1切割总数量</param>
        /// <param name="z2TotalNub">z2切割总数量</param>
        /// <param name="z1Index">z1第几刀</param>
        /// <param name="z2Index">z2第几刀</param>
        /// <param name="moveStart">移动开始位置</param>
        /// <param name="modeEnd">移动结束位置</param>
        /// <param name="z1CutStart">z1切割开始位置</param>
        /// <param name="z1CutEnd">z1切割结束位置</param>
        /// <param name="z2CutStart">z2切割开始位置</param>
        /// <param name="z2CutEnd">z2切割结束位置</param>
        /// <param name="z1">z1高度</param>
        /// <param name="z2">z2高度</param>
        /// <param name="y1">y1位置</param>
        /// <param name="y2">y2位置</param>
        /// <param name="speed">速度</param>
        /// <param name="angle">角度</param>
        /// <param name="cutting">0：正常切割；1：SUB磨刀</param>
        /// /// <returns>
        /// true : 下发成功
        /// <br/>
        /// false: 下发失败
        /// </returns>
        public bool SetCuttingDataToPlcA2(int cutMethod,
            int z1TotalNub,
            int z2TotalNub,
            int z1Index,
            int z2Index,
            float moveStart,
            float modeEnd,
            float z1CutStart,
            float z1CutEnd,
            float z2CutStart,
            float z2CutEnd,
            float z1,
            float z2,
            float y1,
            float y2,
            float speed,
            float angle,
            bool cutting)
        {

            try
            {

                if (!SetDoneA2(false))
                {
                    return false;
                }
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.CutPara_0 = (short)cutMethod;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.CutPara_1 = (short)z1TotalNub;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.CutPara_2 = (short)z2TotalNub;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.CutPara_3 = (short)(cutting ? 0 : 1);
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.CutIDZ1_A2 = (short)z1Index;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.CutIDZ2_A2 = (short)z2Index;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XVelocity_A2 = speed;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XStartPosition_A2 = moveStart;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XEndPosition_A2 = modeEnd;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XCutONPosition_A2_0 = z1CutStart;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XCutOFFPosition_A2_0 = z1CutEnd;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XCutONPosition_A2_1 = z2CutStart;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.XCutOFFPosition_A2_1 = z2CutEnd;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.Y1Position_A2 = y1;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.Z1Position_A2 = z1;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.Y2Position_A2 = y2;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.Z2Position_A2 = z2;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.ThetaPosition_A2 = angle;
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.OnDataChanged();
                Thread.Sleep(200);
                for (int i = 0; i <= 15; i++)
                {
                    if (OrmonDataManager.SyncWriteOrmonDataWithReadCheck(OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block))
                    {
                        Thread.Sleep(100);
                        if (!SetDoneA2(true))
                        {
                            LogService.LogDebugInfo("运动命令标志，写入A2信号：True,写入失败！");
                            return false;
                        }
                        LogService.LogDebugInfo("运动命令标志，写入A2信号：True,写入成功！");
                        return true;
                    }
                    Thread.Sleep(100);
                }
                LogService.LogDebugInfo("运动命令写入A2，超时未写入成功！");
                return false;

            }
            catch (Exception ex)
            {
                LogService.LogDebugInfo($"A2下发数据异常：{ex.Message}");
                return false;
            }

        }

        /// <summary>
        /// A1是否允许写入
        /// </summary>
        /// <returns></returns>
        public bool CanWriteA1()
        {
            return (bool)OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.ReadPropertyByName("CutDataRequestA1");
        }

        /// <summary>
        /// A2是否允许写入
        /// </summary>
        /// <returns></returns>
        public bool CanWriteA2()
        {
            return (bool)OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.ReadPropertyByName("CutDataRequestA2");
        }

        /// <summary>
        /// 清理PLC切割数据
        /// </summary>
        /// <returns></returns>
        public bool ClearCutData()
        {
#if EIP
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("DataClear", true);
            Thread.Sleep(100);
#else
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("DataClear", true);
            Thread.Sleep(100);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("DataClear", false);
#endif
            return true;
        }

        /// <summary>
        /// 关闭蜂鸣器
        /// </summary>
        public void BuzzerTurnOff()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_132", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_132", false);
        }

      
        private int _oldStae = 256;

        /// <summary>
        /// 蜂鸣 + 黄灯闪烁
        /// </summary>
        public void BuzzerOnAndYellowFlashing()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }
            _oldStae = (int)OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_9;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_9", 514);
          
        }

        /// <summary>
        /// 黄灯常亮
        /// </summary>
        public void YellowOn()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_9", 256);

        }

        /// <summary>
        /// 灯状态重置
        /// </summary>
        public void ResetLights()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_9", _oldStae);
        }

        /// <summary>
        /// 写入参数到寄存器
        /// </summary>
        /// <param name="modelName">模块名称</param>
        /// <param name="blockName">blcok名称</param>
        /// <param name="registerName">寄存器地址名称</param>
        /// <param name="value">要写入的值</param>
        /// <param name="type">要写入的数值类型(当源数值类型与映射数值类型不一致时)</param>
        /// <param name="writeAtOnce">立即写入</param>
        public void SetValueToRegister(string modelName, string blockName, string registerName, object value, ERegisterType type, bool writeAtOnce = true)
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            if (type == ERegisterType.IntToBool)
            {
                value = (int)value == 1 ? true : false;
            }

            if (type == ERegisterType.EnumToInt)
            {
                value = (int)value;
            }

            var blockData = GetBaseOrmonData(modelName, blockName);
            if (writeAtOnce)
            {
                blockData.WritePropertyByName(registerName, value);
            }
            else
            {
                var properInfo = blockData.GetType().GetProperty(registerName);
                if (properInfo != null)
                {
                    if (properInfo.PropertyType == typeof(float))
                    {
                        properInfo.SetValue(blockData, float.Parse(value.ToString()));
                    }
                    else
                    {
                        properInfo.SetValue(blockData, value);
                    }
                }

                // TODO 方案需修改,所有参数设置完成后再调用，否则和立即写入没区别
                blockData.OnDataChanged();
            }
        }

        /// <summary>
        /// 读取寄存器中参数
        /// </summary>
        /// <param name="modelName">模块名称</param>
        /// <param name="blockName">blcok名称</param>
        /// <param name="registerName">寄存器地址名称</param>
        /// <param name="readAtOnce">立即读取</param>
        /// <returns>寄存器地址值内容</returns>
        public object GetValueFromRegister(string modelName, string blockName, string registerName, bool readAtOnce = true)
        {
            if (ProjectStaticResources.IsDemo)
            {
                return null;
            }

            var blockData = GetBaseOrmonData(modelName, blockName);

            if (readAtOnce)
            {
                return blockData.ReadPropertyByName(registerName);
            }
            else
            {
                var properInfo = blockData.GetType().GetProperty(registerName);
                if (properInfo != null)
                {
                    if (properInfo.PropertyType == typeof(float))
                    {
                        return (float)properInfo.GetValue(blockData);
                    }

                    return properInfo.GetValue(blockData);
                }

                return null;
            }
        }

        /// <summary>
        /// 工作台是否处于吸真空状态
        /// </summary>
        /// <returns>
        /// true : 吸真空；
        /// <br/>
        /// false: 破真空
        /// </returns>
        public bool IsStageLockOn()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_16;
        }

        /// <summary>
        /// PLC是否有报警或警告状态
        /// </summary>
        /// <returns>
        /// true : 报警
        /// <br/>
        /// false: 正常状态
        /// </returns>
        public bool IsAlarmOrWarning()
        {
            return OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Alarm || OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Warning;
        }

        /// <summary>
        /// 工作台接触式测高
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        public void SubCTSetupRun(bool isZ1)
        {
#if EIP
            if (isZ1)
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Sharpen1", true);
            }
            else
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Sharpen2", true);
            }
#else
            if (isZ1)
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Sharpen1", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Sharpen1", false);
            }
            else
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Sharpen2", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Sharpen2", false);
            }
#endif
        }

        /// <summary>
        /// 等待子磨刀台测高完成
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <param name="autoResetFinish">取消标志</param>
        /// <param name="timeOut">超时时间</param>
        public void WaitSubCTSetupFinished(bool isZ1, AutoResetEvent autoResetFinish, int timeOut = 60 * 60 * 1000)
        {

            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Restart();
                while (sw.ElapsedMilliseconds < timeOut)
                {
                    if (autoResetFinish.WaitOne(10))
                    {
                        throw new ProcessCanceledException();
                    }

                    int bit = (int)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_35;

                    bool isSharpen1Error = (bit & SHARPEN1ERROR) == SHARPEN1ERROR;
                    bool isSharpen2Error = (bit & SHARPEN2ERROR) == SHARPEN2ERROR;

                    if (isSharpen1Error || isSharpen2Error)
                    {
                        throw new Exception("子磨刀台接触式测高失败！");
                    }

                    if (IsSubCTSetupFinished(isZ1))
                    {
                        return;
                    }

                    Thread.Sleep(10);
                }

                throw new Exception("等待子磨刀台测高完成超时");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                sw.Stop();
            }

        }

        /// <summary>
        /// 自磨刀台是否结束
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <returns>
        /// true : 结束
        /// <br/>
        /// false: 进行中
        /// </returns>
        public bool IsSubCTSetupFinished(bool isZ1)
        {
            int bit = (int)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_35;

            if (isZ1)
            {
                return (bit & SHARPEN1DONE) == SHARPEN1DONE;
            }
            else
            {
                return (bit & SHARPEN2DONE) == SHARPEN2DONE;
            }
        }

        /// <summary>
        /// 接触式测高
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        public void CTSetupRun(bool isZ1)
        {
#if EIP
            if (isZ1)
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CS1", true);
            }
            else
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CS2", true);
            }
#else
            if (isZ1)
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CS1", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CS1", false);
            }
            else
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CS2", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CS2", false);
            }
#endif

        }

        /// <summary>
        /// 等待测高完成
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <param name="autoResetFinish">取消标志</param>
        /// <param name="timeOut">超时时间</param>
        public void WaitCTSetupFinished(bool isZ1, AutoResetEvent autoResetFinish, int timeOut = 60 * 60 * 1000)
        {

            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Restart();
                while (sw.ElapsedMilliseconds < timeOut)
                {
                    if (autoResetFinish.WaitOne(10))
                    {
                        throw new ProcessCanceledException();
                    }

                    if (isZ1 && Z1CTStepUpAlarm() || !isZ1 && Z2CTStepUpAlarm() || StageStepUpAlarm())
                    {
                        throw new Exception("工作台接触式测高失败！");
                    }
                    if (IsCTSetupFinished(isZ1))
                    {

                        return;
                    }
                    Thread.Sleep(10);
                }

                throw new Exception("等待工作台测高完成超时");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                sw.Stop();
            }

        }

        /// <summary>
        ///  Z1接触式测高报警
        /// </summary>
        /// <returns>
        /// true : 有报警
        /// <br/>
        /// false: 无报警
        /// </returns>
        private bool Z1CTStepUpAlarm()
        {
            int bit = (int)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_35;

            return (bit & CSERROR) == CSERROR;
        }

        /// <summary>
        ///  Z2接触式测高报警
        /// </summary>
        /// <returns>
        /// true : 有报警
        /// <br/>
        /// false: 无报警
        /// </returns>
        private bool Z2CTStepUpAlarm()
        {
            int bit = (int)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_35;

            return (bit & CSERROR) == CSERROR;
        }

        /// <summary>
        ///  台盘接触式测高报警
        /// </summary>
        /// <returns>
        /// true : 有报警
        /// <br/>
        /// false: 无报警
        /// </returns>
        private bool StageStepUpAlarm()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_144 ||
                   OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_141;

        }


        /// <summary>
        /// 等待NCS测高完成
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <param name="autoResetFinish">取消标志</param>
        /// <param name="timeOut">延时</param>
        public void WaitNCSSetupFinished(bool isZ1, AutoResetEvent autoResetFinish, int timeOut = 60 * 60 * 1000)
        {
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Restart();
                while (sw.ElapsedMilliseconds < timeOut)
                {
                    if (autoResetFinish.WaitOne(10))
                    {
                        throw new ProcessCanceledException();
                    }

                    if (isZ1 && Z1NCSAlarm() || !isZ1 && Z2NCSAlarm())
                    {
                        throw new Exception("NCS测高失败!");
                    }
                    if (IsNCSFinished(isZ1))
                    {
                        return;
                    }
                    Thread.Sleep(10);
                }

                throw new Exception("等待NCS测高完成超时!");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                sw.Stop();
            }

        }

        /// <summary>
        /// NCS测高
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        public void NCSSetupRun(bool isZ1)
        {
#if EIP
            if (isZ1)
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("NCS1", true);
            }
            else
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("NCS2", true);
            }
#else
            if (isZ1)
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("NCS1", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("NCS1", false);
            }
            else
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("NCS2", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("NCS2", false);
            }
#endif
        }

        /// <summary>
        /// 设置手动NCS测高标识
        /// </summary>
        public void SetManualNCSFlag(bool isManualNCS)
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_142", isManualNCS);
        }

        /// <summary>
        /// 工作台测高
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <returns>
        /// true : 完成
        /// <br/>
        /// false: 未完成
        /// </returns>
        public bool IsCTSetupFinished(bool isZ1)
        {
            int bit = (int)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_35;

            if (isZ1)
            {
                return (bit & CS1DONE) == CS1DONE;
            }
            else
            {
                return (bit & CS2DONE) == CS2DONE;
            }
        }

        /// <summary>
        /// NCS状态
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <returns>
        /// true : 完成
        /// <br/>
        /// false: 未完成
        /// </returns>
        public bool IsNCSFinished(bool isZ1)
        {
            int bit = (int)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_35;

            if (isZ1)
            {
                return (bit & NCS1DONE) == NCS1DONE;
            }
            else
            {
                return (bit & NCS2DONE) == NCS2DONE;
            }
        }

        /// <summary>
        /// 获取工作台测高结果
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <returns>高度集合</returns>
        public List<double> GetCTSetupZValue(bool isZ1)
        {
            List<double> result = new List<double>();
            if (isZ1)
            {
                result.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_100"));
                result.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_112"));
                result.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_113"));
            }
            else
            {
                result.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_101"));
                result.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_114"));
                result.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_115"));
            }
            return result;
        }

        /// <summary>
        /// 读取自磨刀台测高结果
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <returns>测高结果</returns>
        public double GetSubCTSetupZValue(bool isZ1)
        {
            if (isZ1)
            {
                return (float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_102");
            }
            else
            {
                return (float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_103");
            }
        }

        /// <summary>
        /// 获取工作台测高结果
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <returns>高度集合</returns>
        public Tuple<List<double>, List<double>> GetNCSValue(bool isZ1)
        {
            List<double> zResult = new List<double>();
            List<double> vResult = new List<double>();
            if (isZ1)
            {
                zResult.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_105"));
                zResult.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_106"));
                zResult.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_107"));

                vResult.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_120"));
                vResult.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_121"));
                vResult.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_122"));
            }
            else
            {
                zResult.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_108"));
                zResult.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_109"));
                zResult.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_110"));

                vResult.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_123"));
                vResult.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_124"));
                vResult.Add((float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_125"));
            }
            return new Tuple<List<double>, List<double>>(zResult, vResult);
        }

        /// <summary>
        /// 获取非接触测高电压
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <returns>非接触电压</returns>
        public double GetNCSSetupVoltage(bool isZ1)
        {
            if (isZ1)
            {
                return (float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_54");
            }
            else
            {
                return (float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_55");
            }
        }


        /// <summary>
        /// 获取接触电压
        /// </summary>
        /// <returns>非接触电压</returns>
        public double GetCTSetupVoltage()
        {
            return (float)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("Data_52");
        }

        private Stopwatch _camBlowStopwatch = new Stopwatch();

        /// <summary>
        /// 开启相机吹气固定时间后关闭
        /// </summary>
        /// <param name="airBlowTime">吹起固定时间，单位：秒</param>
        public void CameraBlow(int airBlowTime)
        {
            try
            {
                if (_camBlowStopwatch.IsRunning)
                {
                    _camBlowStopwatch.Restart();
                    return;
                }

                _camBlowStopwatch.Restart();

                CameraBlow(true);

                while (_camBlowStopwatch.ElapsedMilliseconds < airBlowTime * 1000)
                {
                    Thread.Sleep(100);
                }

                CameraBlow(false);
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {

                _camBlowStopwatch.Stop();
            }
        }

        /// <summary>
        /// 控制相机吹气
        /// </summary>
        /// <param name="onOff">true: 开启 ; false: 关闭</param>
        public void CameraBlow(bool onOff)
        {
            if (onOff)
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_66", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_66", false);
                //WaitCameraCleanBlow(true);
            }
            else
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_67", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_67", false);
                //WaitCameraCleanBlow(false);
            }
        }

        /// <summary>
        /// 检查Z1子磨刀台是否吸真空
        /// </summary>
        /// <param name="vacuumCheckTime">吸真空检查间隔时间,单位：毫秒</param>
        /// <returns>
        /// true : 是
        /// <br/>
        /// false: 否
        /// </returns>
        public bool IsZ1SubCTFixed(int vacuumCheckTime)
        {
            var res = true;
            res = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_20 && !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_21;
            Thread.Sleep(vacuumCheckTime);
            res &= OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_20 && !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_21;
            return res;
        }

        /// <summary>
        /// 检查Z2子磨刀台是否吸真空
        /// </summary>
        /// <param name="vacuumCheckTime">吸真空检查间隔时间,单位：毫秒</param>
        /// <returns>
        /// true : 是
        /// <br/>
        /// false: 否
        /// </returns>
        public bool IsZ2SubCTFixed(int vacuumCheckTime)
        {
            var res = true;
            res = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_22 && !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_23;
            Thread.Sleep(vacuumCheckTime);
            res &= OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_22 && !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_23;
            return res;
        }

        /// <summary>
        /// 写入主轴速度
        /// </summary>
        /// <param name="z1Speed">z1主轴速度</param>
        /// <param name="z2Speed">z2主轴速度</param>
        public void SetCutSpeed(float z1Speed, float z2Speed)
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_101", z1Speed);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_102", z2Speed);
        }

        /// <summary>
        /// 清除PLC报警
        /// </summary>
        public void ClearPLCAlarm()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }
#if EIP
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Reset", true);
#else
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Reset", true);
            Thread.Sleep(100);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Reset", false);
#endif
        }

        /// <summary>
        /// PLC自动对焦等待开始指令
        /// </summary>
        public void WaitAutoFocusStart()
        {
            //OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_190", true);
            //Thread.Sleep(30);
            //OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_190", false);
            //Thread.Sleep(500);
            var tick = 0;
            while (tick < 200)
            {
                if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_190)
                {
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_191", true);
                    Thread.Sleep(30);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_191", false);
                    break;
                }
                Thread.Sleep(10);
            }
            if (tick >= 200)
            {
                throw new Exception("等待TL_190超时"); 
            }
        }

        /// <summary>
        /// PLC自动对焦写入数据
        /// </summary>
        /// <param name="startPos">起始位置</param>
        /// <param name="fsIntervel">间隔</param>
        /// <param name="cnt">数量</param>
        /// <param name="pulse">脉冲数</param>
        public void SetDataWhenAutoFocus(double startPos, double fsIntervel, int cnt, int pulse)
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_190 = (float)startPos;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_191 = pulse;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_192 = (float)fsIntervel;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_193 = cnt;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_190", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_190", false);
        }

        /// <summary>
        /// 写入PLC 切割ID连续检测标志
        /// </summary>
        /// <param name="value">true: 启动检测；false:屏蔽检测</param>
        public void SetCutLineCheck(bool value)
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_180", !value);
        }

        /// <summary>
        /// PLC是否在报警中
        /// </summary>
        /// <returns>
        /// true : PLC报警中
        /// <br/>
        /// false: PLC未发生报警
        /// </returns>
        public bool IsAlarm()
        {
            return OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Alarm;
        }

        /// <summary>
        /// PLC是否在Warning状态
        /// </summary>
        /// <returns>
        /// true : PLC warning中
        /// <br/>
        /// false: PLC未发生warning
        /// </returns>
        public bool IsWarning()
        {
            return OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Warning;
        }

        /// <summary>
        /// 设备是否初始化完成
        /// </summary>
        /// <returns>
        /// true : 设备初始化完成
        /// <br/>
        /// false: 设备未初始化完成
        /// </returns>
        public bool IsSystemInitialized()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return false;
            }

            return OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Homed;
        }

        /// <summary>
        /// 设备是否处于初始化运行中
        /// </summary>
        /// <returns>
        /// true : 设备初始化中
        /// <br/>
        /// false: 设备未处于初始化运行状态
        /// </returns>
        public bool IsSystemInitializing()
        {
            return OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Homing;
        }

        /// <summary>
        /// PLC是否处于切割开始状态
        /// </summary>
        /// <returns>true:设备处于开始切割状态；false:设备未处于开始切割状态</returns>
        public bool IsOnCutStart()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_200;
        }

        /// <summary>
        /// PLC是否处于暂停状态
        /// </summary>
        /// <returns>true:PLC处于暂停状态；false:PLC未处于暂停状态</returns>
        public bool IsOnPaused() => OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Pause;

        /// <summary>
        /// 切割暂停中
        /// </summary>
        /// <returns>True:切割暂停中；false:非切割暂停中</returns>
        public bool IsOnCutPaused() => OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.CutPause;

        /// <summary>
        /// PLC初始化
        /// </summary>

#if EIP
        public void Initialize() => OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Home", true);

#else
        public void Initialize()
        {
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Home", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Home", false);
        }
#endif

        /// <summary>
        /// 设备切换为手动状态
        /// </summary>

#if EIP
        public void SetManual() => OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Manual", true);

#else
        public void SetManual()
        {
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Manual", true);
            Thread.Sleep(90);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Manual", false);
        }
#endif

        /// <summary>
        /// 复位切割中信号
        /// </summary>
        public void ResetCut()
        {
#if EIP
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutPause", false);
            LogService.LogInfoOperation(string.Format("CutPause置false 成功"));
#else
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStart", false);
            LogService.LogInfoOperation(string.Format("CutStart置false 成功"));
            Thread.Sleep(50);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStop", true);
            Thread.Sleep(50);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutPause", false);
            Thread.Sleep(50);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStop", false);
#endif
        }

        /// <summary>
        /// 切割水控制
        /// </summary>
        /// <param name="state">true: 切割水打开 false: 切割水关闭</param>
        public void CutWaterControl(bool state)
        {
            if (state)
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_80", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_80", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_82", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_82", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_84", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_84", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_86", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_86", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_88", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_88", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_90", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_90", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_92", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_92", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_94", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_94", false);

                IsCutWaterOn = true;
            }
            else
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_81", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_81", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_83", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_83", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_85", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_85", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_87", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_87", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_89", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_89", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_91", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_91", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_93", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_93", false);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_95", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_95", false);

                IsCutWaterOn = false;
            }
        }



        /// <summary>
        /// 切割水控制
        /// </summary>
        /// <param name="state">true: 切割水打开 false: 切割水关闭</param>
        public void CutWaterControlZ1(bool state)
        {
            if (state)
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_80", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_80", false);

                IsCutWaterOn = true;
            }
            else
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_81", true);
                Thread.Sleep(30);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_81", false);

                IsCutWaterOn = false;
            }
        }

        /// <summary>
        /// 停止装片
        /// </summary>
        public void PauseLoadWafer()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_177", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_177", false);
        }

        /// <summary>
        /// 继续装片
        /// </summary>
        public void ContinueLoadWafer()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_178", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_178", false);
        }

        /// <summary>
        /// 下发清洗信号
        /// </summary>
        /// <returns>True:清洗信号下发成功 False:清洗信号下发失败</returns>
        public bool SetCleanOn()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_164", true);
            Thread.Sleep(60);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_164", false);

            if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_164)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 设置料盒起始和终止层(修改为从1开始)
        /// </summary>
        /// <param name="startLayerIndex">料盒起始层</param>
        /// <param name="endLayerIndex">料盒结束层</param>
        public void SetLoadLayerIndex(int startLayerIndex, int endLayerIndex)
        {
            if (!IsOnAutoRunning())
            {
                //设置起始料盒结束层
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_6 = startLayerIndex;
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_7 = endLayerIndex;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();
        }

        /// <summary>
        /// 设置工件最大最小厚度
        /// </summary>
        /// <param name="maxThickness"></param>
        /// <param name="minThickness"></param>
        public void SetWaferThicknessExtreme(double maxThickness, double minThickness)
        {
            //设置起始料盒结束层
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_18 = (float)maxThickness;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_19 = (float)minThickness;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();
        }


        /// <summary>
        /// 单步上料
        /// </summary>
        /// <returns>根据状态判断上料信号是否发送成功</returns>
        public bool SetStageLoadOn()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_161", true);
            Thread.Sleep(60);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_161", false);

            if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_161)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 晶圆单步上料
        /// </summary>
        /// <returns>根据状态判断上料信号是否发送成功</returns>
        public bool SetWaferLoadOn()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_162", true);
            Thread.Sleep(60);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_162", false);

            if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_162)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 台盘上料请求信号
        /// </summary>
        /// <param name="loadRequest">上料请求</param>
        /// <returns>信号发送结果</returns>
        public bool SetStageAskForWafer(bool loadRequest)
        {
            try
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("LoadRequest", loadRequest);

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// 载台切割中信号
        /// </summary>
        /// <param name="isCutting">true: 载台切割中 ; false:载台无料切割</param>
        /// <returns>信号发送结果</returns>
        public bool SetStageInCut(bool isCutting)
        {
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Cutting", false);

            return true;
        }

        /// <summary>
        /// 台盘下料请求信号
        /// </summary>
        /// <param name="unloadRequest">下料请求信号</param>
        /// <returns>信号发送结果</returns>
        public bool SetPCToPLCStageAskForUnloadWafer(bool unloadRequest)
        {
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("UnloadRequest", unloadRequest);

            return true;
        }

        /// <summary>
        /// 放置到清洗盘
        /// </summary>
        /// <returns>根据状态判断放置到清洗盘信号是否发送成功</returns>
        public bool SetToCleanStage()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_163", true);
            Thread.Sleep(60);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_163", false);

            if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_163)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// UV照射
        /// </summary>
        /// <returns>根据状态判断UV照射信号是否发送成功</returns>
        public bool SetUV()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_5", true);
            Thread.Sleep(60);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_5", false);

            if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_5)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 卸片
        /// </summary>
        /// <returns>根据状态判断卸片信号是否发送成功</returns>
        public bool SetStageUnLoad()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_166", true);
            Thread.Sleep(60);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_166", false);

            if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_166)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 手动清洗
        /// </summary>
        /// <returns>根据状态判断手动清洗是否完成</returns>
        public bool SetManualClean()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_160", true);
            Thread.Sleep(60);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_160", false);

            if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_160)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 上手臂移动
        /// </summary>
        public void UpperArmMove()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_28", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_28", false);
        }

        /// <summary>
        /// 下手臂移动
        /// </summary>
        public void LowerArmMove()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_29", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_29", false);
        }

        /// <summary>
        /// 启动PLC流程
        /// </summary>
        public void SetStart()
        {
#if EIP
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Start", true);
#else
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Start", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Start", false);
#endif
        }

        /// <summary>
        /// 置位Reset标识
        /// </summary>
        public void SetReset()
        {
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("Reset", true);
        }

        /// <summary>
        /// 导轨上物料情况
        /// </summary>
        /// <returns>
        /// true : 导轨上有料
        /// <br/>
        /// false: 导轨上无料
        /// </returns>
        public bool IsAlignAreaHasWafer()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_8;
        }

        /// <summary>
        /// 获取下料盘当前真空值
        /// </summary>
        /// <returns>下料盘真空值</returns>
        public double GetLowerArmVacumnValue()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_43;
        }

        /// <summary>
        /// 获取清洗盘当前真空值
        /// </summary>
        /// <returns>清洗盘当前真空值</returns>
        public double GetSTWorkVacumnValue()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_45;
        }

        /// <summary>
        /// 获取上料盘真空值
        /// </summary>
        /// <returns>上料盘真空值</returns>
        public double GetLoadTableVacuumValue()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_42;
        }

        /// <summary>
        /// 搬运流程异常处理->移除异常片
        /// </summary>
        public void TransportRemoveWafer()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_153", true);
            Thread.Sleep(500);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_153", false);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_151", true);
            Thread.Sleep(500);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_151", false);
        }

        /// <summary>
        /// 上料吸盘流程异常->移除异常片
        /// </summary>
        public void LoadAreaRemoveWafer()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_152", true);
            Thread.Sleep(500);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_152", false);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_151", true);
            Thread.Sleep(500);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_151", false);
        }

        /// <summary>
        /// 下料吸盘破
        /// </summary>
        public void SetUnLoadDrawOff()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_13", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_13", false);
        }

        /// <summary>
        /// 拉料流程异常 -> 移除异常片
        /// </summary>
        public void PushRemoveWafer()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_150", true);
            Thread.Sleep(500);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_150", false);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_151", true);
            Thread.Sleep(500);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_151", false);
        }

        /// <summary>
        /// 清洗盘真空吸
        /// </summary>
        public void SetCleanBlowOn()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_14", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_14", false);
        }

        /// <summary>
        /// 清洗盘真空破
        /// </summary>
        public void SetCleanBlowOff()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_15", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_15", false);
        }

        /// <summary>
        /// 移除清洗盘异常片
        /// </summary>
        public void SetCleanWaferInfoClear()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_155", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_155", false);
        }

        /// <summary>
        /// 移除UV区域异常料片
        /// </summary>
        public void RemoveUVWafer()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_156", true);
            Thread.Sleep(500);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_156", false);
        }

        /// <summary>
        /// 上料吸盘破
        /// </summary>
        public void SetLoadDrawOff()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_11", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_11", false);
        }

        /// <summary>
        /// 加工盘真空破
        /// </summary>
        public void SetStageBlowOff()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_19", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_19", false);
        }

        /// <summary>
        /// 平台压铁环气缸释放指令
        /// </summary>
        public void SetStageSideBlowOn()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_39", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_39", false);
        }

        /// <summary>
        /// 加工盘真空吸
        /// </summary>
        public void SetStageVacuumOn()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_18", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_18", false);
        }

        /// <summary>
        /// 平台压铁环气缸夹紧指令
        /// </summary>
        public void SetStageSideVacuumOn()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_38", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_38", false);
        }

        /// <summary>
        /// 更新料盒
        /// </summary>
        public void SetNewBoxOn()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_0", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_0", false);
        }

        /// <summary>
        /// 开启PC心跳检测
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void StartPCHeartbeatCheck()
        {
            if (this._heartbeatTask != null)
            {
                return;
            }

            this._heartbeatTask = new Task(this.PCAliveCheckTask, this._tokenSource.Token, TaskCreationOptions.LongRunning);
            this._heartbeatTask.Start();
        }

        /// <summary>
        /// 关闭PC心跳检测
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void StopPCHeartbeatCheck()
        {
            try
            {
                this._tokenSource?.Cancel();

                if (_heartbeatTask != null)
                {
                    if (!this._heartbeatTask.IsCanceled)
                    {
                        this._heartbeatTask.Wait();
                    }
                }
            }
            catch(Exception)
            {

            }
        }

        /// <summary>
        /// 正常切割完成，为true
        /// </summary>
        public void ResetCurrentWaferAbnormal()
        {
            for (int i = 0; i < 5; i++)
            {
                if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_110)
                {
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_110", true);
                    Thread.Sleep(100);
                }
            }

            if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_110)
            {
                LogService.LogDebugInfo("TP_110设定true失败，尝试超过5次!");
            }

            for (int i = 0; i < 5; i++)
            {
                if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_111)
                {
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_111", false);
                    Thread.Sleep(100);
                }
            }

            if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_111)
            {
                LogService.LogDebugInfo("TP_111设定false失败，尝试超过5次!");
            }

            LogService.LogDebugInfo("设置为正常料片");
        }

        /// <summary>
        /// 上料完成信号状态
        /// </summary>
        /// <returns>true:上料完成 false:上料未完成</returns>
        public bool IsLoadFinished()
        {
            return OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.LoadDone;
        }

        /// <summary>
        /// 获取当前设备（PLC）是否存在物流段报警
        /// </summary>
        /// <returns>
        /// true : 存在物流段报警
        /// <br/>
        /// false: 物流段无报警
        /// </returns>
        public bool GetPLCProcedureAlarm()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_106 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_111 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_113
                || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_118 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_330
                || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_331 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_332
                || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_333 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_334
                || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_335 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_336
                || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_337 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_338
                || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_339 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_340
                || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_341 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_342
                || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_343 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_344
                || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_345 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_346
                || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_347 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_348
                || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_349 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Alarm_108;
        }

        /// <summary>
        /// 下料完成信号
        /// </summary>
        /// <returns>true:下料完成 false:下料未完成</returns>
        public bool IsPLCToPCUnloadFinished()
        {
            return OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.UnloadDone;
        }

        /// <summary>
        /// Base盘释放状态
        /// </summary>
        /// <returns>Base盘真空破状态</returns>
        public bool IsBaseTableUnlock()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_17;
        }

        /// <summary>
        /// 锁定Base盘
        /// </summary>
        public void LockBaseTable()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_16", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_16", false);
        }

        /// <summary>
        /// 解锁base盘
        /// </summary>
        public void UnlockBaseTable()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_17", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_17", false);
        }

        /// <summary>
        /// 获取刀片更换位置
        /// </summary>
        /// <returns>x,y1,y2,theta</returns>
        public Tuple<double, double, double, double> GetBladeChangePosition()
        {
            double x = (float)OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[8].ReadPropertyByName("Pos_1");  //X轴上料位置
            double trun = (float)OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[7].ReadPropertyByName("Pos_1");  //Theta轴上料位置
            double y1 = (float)OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[9].ReadPropertyByName("Pos_0");  //Y1轴原点偏移
            double y2 = (float)OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[10].ReadPropertyByName("Pos_0");  //Y2轴原点偏移
            return new Tuple<double, double, double, double>(x, y1, y2, trun);
        }

        /// <summary>
        /// PLC是否单步模式
        /// TODO:PLC模式切换应该给统一的标签TODO:需确认
        /// </summary>
        /// <returns>true:处于单步模式下 false:非单步模式</returns>
        public bool IsSingleStep()
        {
            return (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("TL_161");
        }

        /// <summary>
        /// 机台有料标志(只用于料盒更新)
        /// </summary>
        /// <returns>true:</returns>
        public bool IsAllStationsExist()
        {
            return (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("TL_3");
        }

        /// <summary>
        /// 设置料盒检测起始层+检测间隔 起始层设为0时则认为不启用料片检测
        /// </summary>
        /// <param name="startLayer">料检起始层</param>
        /// <param name="inspectInterval">料检结束层</param>
        public void SetInspectLayer(int startLayer, int inspectInterval)
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_2", startLayer);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_3", inspectInterval);

            if (startLayer == 0)
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_113", false);
            }
            else
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_113", true);
            }
        }

        /// <summary>
        /// 获取产品是否切割
        /// </summary>
        /// <returns>
        /// true : 已经切割
        /// <br/>
        /// false: 未切割
        /// </returns>
        public bool GetProductionCut()
        {
            return (bool)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("TL_251");
        }

        /// <summary>
        /// Z1磨刀板是否已固定
        /// </summary>
        /// <param name="vacumnCheckTime">真空检测时间间隔,单位：毫秒</param>
        /// <returns>检测结果</returns>
        public bool IsZ1SubTCFixed(int vacumnCheckTime)
        {
            var res = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_20 && !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_21;
            Thread.Sleep(vacumnCheckTime);
            res &= OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_20 && !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_21;
            return res;
        }

        /// <summary>
        /// Z2磨刀板是否已固定
        /// </summary>
        /// <param name="vacumnCheckTime">真空检测时间间隔</param>
        /// <returns>检测结果</returns>
        public bool IsZ2SubTCFixed(int vacumnCheckTime)
        {
            var res = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_22 && !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_23;
            Thread.Sleep(vacumnCheckTime);
            res &= OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_22 && !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_23;
            return res;
        }

        /// <summary>
        /// Z1磨刀板真空是否开
        /// </summary>
        /// <returns>Z1磨刀板真空状态</returns>
        public bool IsSharpenBlowZ1On()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_20;
        }

        /// <summary>
        /// Z2磨刀板真空是否开
        /// </summary>
        /// <returns>Z2磨刀板真空状态</returns>
        public bool IsSharpenBlowZ2On()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_22;
        }

        /// <summary>
        /// 设置加工载台的台盘尺寸(此处兼容1C/2A设备) Inch8对应小尺寸 Inch12对应大尺寸
        /// </summary>
        /// <param name="waferSize">载台尺寸</param>
        public void SetSubTableSize(EWaferSize waferSize)
        {
            float type = 1.0F;

            if (waferSize == EWaferSize.Inch_8)
            {
                type = 2.0F;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_0 = type;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();
        }

        /// <summary>
        /// 等待PLC切换为启动状态
        /// </summary>
        /// <param name="timeout">等待超时时间，单位：毫秒</param>
        /// <returns>
        /// true : 启动成功
        /// <br/>
        /// false: 启动失败
        /// </returns>
        public bool WaitPLCStart(int timeout = 10 * 1000)
        {
            Stopwatch sw = new Stopwatch();
            sw.Restart();
            while (sw.ElapsedMilliseconds < timeout)
            {
                if (IsOnAutoRunning())
                {
                    sw.Stop();
                    return true;
                }

                Thread.Sleep(10);
            }

            sw.Stop();

            LogService.LogShowString("PLC启动超时,流程退出!");
            return false;
        }

        /// <summary>
        /// 读取切割完成ID
        /// </summary>
        /// <param name="mainAxis">主轴类型</param>
        /// <returns>切割完成的id</returns>
        public int GetCutFinishedId(MainAxis mainAxis)
        {
            int id = -1;
            if (mainAxis == MainAxis.Z1)
            {
                id = int.Parse(OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.ReadPropertyByName("Z1CutFinishID").ToString());
            }
            else
            {
                id = int.Parse(OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.ReadPropertyByName("Z2CutFinishID").ToString());
            }

            return id;
        }

        /// <summary>
        /// 主轴1是否锁定
        /// </summary>
        /// <returns>是否锁定</returns>
        public bool IsMainAxis1Lock()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_70;
        }

        /// <summary>
        /// 主轴2是否锁定
        /// </summary>
        /// <returns>是否锁定</returns>
        public bool IsMainAxis2Lock()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_72;
        }

        /// <summary>
        /// 主轴一关闭
        /// </summary>
        public void SetMainAxis1Lock()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_70", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_70", false);
        }

        /// <summary>
        /// 主轴一打开
        /// </summary>
        public void SetMainAxis1UnLock()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_71", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_71", false);
        }

        /// <summary>
        /// 主轴二关闭
        /// </summary>
        public void SetMainAxis2Lock()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_72", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_72", false);
        }

        /// <summary>
        /// 主轴二打开
        /// </summary>
        public void SetMainAxis2UnLock()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_73", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_73", false);
        }

        /// <summary>
        /// 更新原点偏移参数至PLC
        /// </summary>
        /// <param name="parameter">原点偏移参数</param>
        public void UpdateOriginOffsetParamPLC(OriginOffsetParameter parameter)
        {
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[0].Pos_0 = (float)parameter.CassetteOriginOffset;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[2].Pos_0 = (float)parameter.UpOriginOffset;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[3].Pos_0 = (float)parameter.LowerXOriginOffset;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[9].Pos_0 = (float)parameter.Y1OriginOffset;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[10].Pos_0 = (float)parameter.Y2OriginOffset;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[11].Pos_0 = (float)parameter.Z1OriginOffset;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[12].Pos_0 = (float)parameter.Z2OriginOffset;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[4].Pos_0 = (float)parameter.LowerZOriginOffset;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[7].Pos_0 = (float)parameter.ThetaOriginOffset;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[8].Pos_0 = (float)parameter.XOriginOffset;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[13].Pos_0 = (float)parameter.CleanOriginOffset;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[14].Pos_0 = (float)parameter.CleanOriginOffset1;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.OnDataChanged();
            //更新切割下料位置补偿值
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Write_Recipe_133((float)parameter.CutUnloadedOffsetX);

        }

        /// <summary>
        /// 轴参数读取
        /// </summary>
        /// <param name="item">轴参数</param>
        public void ReadPlcPos(AxisPositionItem item)
        {
            switch (item.TrigId)
            {
                case 0:
                    //item.Position = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_0;
                    //LogService.LogDebugInfo($"轴参数设置界面，读取参数: {item.Name}：{(float)item.Position}");
                    break;
                case 1:
                    item.Position = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_1;
                    LogService.LogDebugInfo($"轴参数设置界面，读取参数: {item.Name}：{(float)item.Position}");
                    break;
                case 2:
                    item.Position = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_2;
                    LogService.LogDebugInfo($"轴参数设置界面，读取参数: {item.Name}：{(float)item.Position}");
                    break;
                case 3:
                    item.Position = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_3;
                    LogService.LogDebugInfo($"轴参数设置界面，读取参数: {item.Name}：{(float)item.Position}");
                    break;
                case 4:
                    item.Position = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_4;
                    LogService.LogDebugInfo($"轴参数设置界面，读取参数: {item.Name}：{(float)item.Position}");
                    break;
                case 5:
                    item.Position = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_5;
                    LogService.LogDebugInfo($"轴参数设置界面，读取参数: {item.Name}：{(float)item.Position}");
                    break;
                case 6:
                    item.Position = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_6;
                    LogService.LogDebugInfo($"轴参数设置界面，读取参数: {item.Name}：{(float)item.Position}");
                    break;
                case 7:
                    item.Position = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_7;
                    LogService.LogDebugInfo($"轴参数设置界面，读取参数: {item.Name}：{(float)item.Position}");
                    break;
                case 8:
                    item.Position = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_8;
                    LogService.LogDebugInfo($"轴参数设置界面，读取参数: {item.Name}：{(float)item.Position}");
                    break;
                case 9:
                    item.Position = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_9;
                    LogService.LogDebugInfo($"轴参数设置界面，读取参数: {item.Name}：{(float)item.Position}");
                    break;
                case 10:
                    item.Position = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_10;
                    LogService.LogDebugInfo($"轴参数设置界面，读取参数: {item.Name}：{(float)item.Position}");
                    break;
            }
        }

        /// <summary>
        /// 轴参数写入
        /// </summary>
        /// <param name="item">点位参数</param>
        /// <param name="name">名称</param>
        /// <param name="isWriteOnce">是否仅写一次</param>
        public void WritePlcPos(AxisPositionItem item, string name = "", bool isWriteOnce = false)
        {
            double oldValue = -1;
            switch (item.TrigId)
            {
                case 0:
                    //oldValue = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_0;
                    //if (oldValue!= item.Position)
                    //{
                    //    ParameterChangedHelper.Instance.InputParameterChangedRecord(item.Name, "轴位置设置", name, item.Name, Double.Parse(oldValue.ToString("0.000")), Double.Parse(item.Position.ToString("0.000")), true);
                    //    OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_0 = (float)item.Position;
                    //}

                    //LogService.LogDebugInfo($"轴参数设置界面，保存参数: {item.Name}：{(float)item.Position}");
                    break;
                case 1:
                    oldValue = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_1;
                    if (oldValue != item.Position)
                    {
                        ParameterChanged?.Invoke(new ParameterChangedEventArgs("轴位置设置", name, item.Name, double.Parse(oldValue.ToString("0.000")), double.Parse(item.Position.ToString("0.000"))));
                        WritePLCValue(OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId], 1, (float)item.Position, isWriteOnce);

                        LogService.LogInfoProcess($"DMC,轴参数设置,轴位置,{item.Name},{oldValue:f5},{(float)item.Position}");
                    }
                    break;
                case 2:
                    oldValue = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_2;
                    if (oldValue != item.Position)
                    {
                        ParameterChanged?.Invoke(new ParameterChangedEventArgs("轴位置设置", name, item.Name, double.Parse(oldValue.ToString("0.000")), double.Parse(item.Position.ToString("0.000"))));
                        WritePLCValue(OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId], 2, (float)item.Position, isWriteOnce);

                        LogService.LogInfoProcess($"DMC,轴参数设置,轴位置,{item.Name},{oldValue:f5},{(float)item.Position}");
                    }
                    break;
                case 3:
                    oldValue = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_3;
                    if (oldValue != item.Position)
                    {
                        ParameterChanged?.Invoke(new ParameterChangedEventArgs("轴位置设置", name, item.Name, double.Parse(oldValue.ToString("0.000")), double.Parse(item.Position.ToString("0.000"))));
                        WritePLCValue(OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId], 3, (float)item.Position, isWriteOnce);

                        LogService.LogInfoProcess($"DMC,轴参数设置,轴位置,{item.Name},{oldValue:f5},{(float)item.Position}");
                    }
                    break;
                case 4:
                    oldValue = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_4;
                    if (oldValue != item.Position)
                    {
                        ParameterChanged?.Invoke(new ParameterChangedEventArgs("轴位置设置", name, item.Name, double.Parse(oldValue.ToString("0.000")), double.Parse(item.Position.ToString("0.000"))));
                        WritePLCValue(OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId], 4, (float)item.Position, isWriteOnce);

                        LogService.LogInfoProcess($"DMC,轴参数设置,轴位置,{item.Name},{oldValue:f5},{(float)item.Position}");
                    }
                    break;
                case 5:
                    oldValue = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_5;
                    if (oldValue != item.Position)
                    {
                        ParameterChanged?.Invoke(new ParameterChangedEventArgs("轴位置设置", name, item.Name, double.Parse(oldValue.ToString("0.000")), double.Parse(item.Position.ToString("0.000"))));
                        WritePLCValue(OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId], 5, (float)item.Position, isWriteOnce);

                        LogService.LogInfoProcess($"DMC,轴参数设置,轴位置,{item.Name},{oldValue:f5},{(float)item.Position}");
                    }
                    break;
                case 6:
                    oldValue = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_6;
                    if (oldValue != item.Position)
                    {
                        ParameterChanged?.Invoke(new ParameterChangedEventArgs("轴位置设置", name, item.Name, double.Parse(oldValue.ToString("0.000")), double.Parse(item.Position.ToString("0.000"))));
                        WritePLCValue(OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId], 6, (float)item.Position, isWriteOnce);

                        LogService.LogInfoProcess($"DMC,轴参数设置,轴位置,{item.Name},{oldValue:f5},{(float)item.Position}");
                    }
                    break;
                case 7:
                    oldValue = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_7;
                    if (oldValue != item.Position)
                    {
                        ParameterChanged?.Invoke(new ParameterChangedEventArgs("轴位置设置", name, item.Name, double.Parse(oldValue.ToString("0.000")), double.Parse(item.Position.ToString("0.000"))));
                        WritePLCValue(OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId], 7, (float)item.Position, isWriteOnce);

                        LogService.LogInfoProcess($"DMC,轴参数设置,轴位置,{item.Name},{oldValue:f5},{(float)item.Position}");
                    }
                    break;
                case 8:
                    oldValue = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_8;
                    if (oldValue != item.Position)
                    {
                        ParameterChanged?.Invoke(new ParameterChangedEventArgs("轴位置设置", name, item.Name, double.Parse(oldValue.ToString("0.000")), double.Parse(item.Position.ToString("0.000"))));
                        WritePLCValue(OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId], 8, (float)item.Position, isWriteOnce);

                        LogService.LogInfoProcess($"DMC,轴参数设置,轴位置,{item.Name},{oldValue:f5},{(float)item.Position}");
                    }
                    break;
                case 9:
                    oldValue = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_9;
                    if (oldValue != item.Position)
                    {
                        ParameterChanged?.Invoke(new ParameterChangedEventArgs("轴位置设置", name, item.Name, double.Parse(oldValue.ToString("0.000")), double.Parse(item.Position.ToString("0.000"))));
                        WritePLCValue(OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId], 9, (float)item.Position, isWriteOnce);

                        LogService.LogInfoProcess($"DMC,轴参数设置,轴位置,{item.Name},{oldValue:f5},{(float)item.Position}");
                    }
                    break;
                case 10:
                    oldValue = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Pos_10;
                    if (oldValue != item.Position)
                    {
                        ParameterChanged?.Invoke(new ParameterChangedEventArgs("轴位置设置", name, item.Name, double.Parse(oldValue.ToString("0.000")), double.Parse(item.Position.ToString("0.000"))));
                        WritePLCValue(OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId], 10, (float)item.Position, isWriteOnce);

                        LogService.LogInfoProcess($"DMC,轴参数设置,轴位置,{item.Name},{oldValue:f5},{(float)item.Position}");
                    }
                    break;
            }
        }

        /// <summary>
        /// 获取X轴下料点位(默认轴号为8，点位为1)
        /// </summary>
        /// <returns>X轴点位</returns>
        public double GetUnloadXPos()
        {
            double x = (float)OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[8].ReadPropertyByName("Pos_1");

            return x;
        }

        /// <summary>
        /// 获取Y1轴实时位置
        /// </summary>
        /// <returns>Y1轴实时位置</returns>
        public double GetY1Pos()
        {
            double y1Pos = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[9].ActPos;

            return y1Pos;
        }

        /// <summary>
        /// 获取相机吹气状态
        /// </summary>
        /// <returns>true:相机吹气中；false:相机未在吹气</returns>
        public bool GetCameraBlowStatus()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_66;
        }

        /// <summary>
        /// 循环写值给PLC.直到读出的值和写入的值一致才break
        /// </summary>
        /// <param name="model">plc</param>
        /// <param name="posIndex">点位序号</param>
        /// <param name="position">点位值</param>
        /// <param name="isWriteOnce">是否仅写一次</param>
        private void WritePLCValue(AxisMotionPara model, int posIndex, float position, bool isWriteOnce)
        {
            bool isFinish = false;
            while (true)
            {
                switch (posIndex)
                {
                    case 1:
                        if (model.Pos_1 != position)
                        {
                            model.Pos_1 = position;
                        }
                        else
                        {
                            isFinish = true;
                        }

                        break;
                    case 2:
                        if (model.Pos_2 != position)
                        {
                            model.Pos_2 = position;
                        }
                        else
                        {
                            isFinish = true;
                        }

                        break;
                    case 3:
                        if (model.Pos_3 != position)
                        {
                            model.Pos_3 = position;
                        }
                        else
                        {
                            isFinish = true;
                        }

                        break;
                    case 4:
                        if (model.Pos_4 != position)
                        {
                            model.Pos_4 = position;
                        }
                        else
                        {
                            isFinish = true;
                        }

                        break;
                    case 5:
                        if (model.Pos_5 != position)
                        {
                            model.Pos_5 = position;
                        }
                        else
                        {
                            isFinish = true;
                        }

                        break;
                    case 6:
                        if (model.Pos_6 != position)
                        {
                            model.Pos_6 = position;
                        }
                        else
                        {
                            isFinish = true;
                        }

                        break;
                    case 7:
                        if (model.Pos_7 != position)
                        {
                            model.Pos_7 = position;
                        }
                        else
                        {
                            isFinish = true;
                        }

                        break;
                    case 8:
                        if (model.Pos_8 != position)
                        {
                            model.Pos_8 = position;
                        }
                        else
                        {
                            isFinish = true;
                        }

                        break;
                    case 9:
                        if (model.Pos_9 != position)
                        {
                            model.Pos_9 = position;
                        }
                        else
                        {
                            isFinish = true;
                        }

                        break;
                    case 10:
                        if (model.Pos_10 != position)
                        {
                            model.Pos_10 = position;
                        }
                        else
                        {
                            isFinish = true;
                        }

                        break;
                    default:
                        break;
                }

                Thread.Sleep(100);
                if (isFinish || isWriteOnce)
                {
                    break;
                }
            }
        }

        /// <summary>
        /// 读取plc轴速度
        /// </summary>
        /// <param name="item">轴参数</param>
        public void ReadPlcVel(AxisPositionItem item)
        {
            item.Speed = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Vel_0;
            LogService.LogDebugInfo($"轴参数设置界面，读取参数: {item.AxisName}位置速度：{(float)item.Speed} ");
        }

        /// <summary>
        /// 轴速度写入plc
        /// </summary>
        /// <param name="item">轴参数</param>
        public void WritePlcVel(AxisPositionItem item)
        {
            while (true)
            {
                double oldValue = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Vel_0;
                if (oldValue != item.Speed)
                {
                    ParameterChanged?.Invoke(new ParameterChangedEventArgs("轴速度设置", "轴列表", item.AxisName, oldValue, item.Speed));
                    OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[item.AxisId].Vel_0 = (float)item.Speed;

                    LogService.LogInfoProcess($"DMC,轴参数设置,轴速度,{item.AxisName}位置速度,{oldValue:f5},{(float)item.Speed}");
                }
                else
                {
                    break;
                }

                Thread.Sleep(200);
            }
        }

        /// <summary>
        /// 设置清洗退料角度
        /// </summary>
        /// <param name="angle">角度</param>
        public void SetCleanUnloadAngle(float angle)
        {
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[13].Pos_1 = angle;
        }

        /// <summary>
        /// 获取测高时θ角度
        /// </summary>
        /// <returns>测高时θ角度</returns>
        public double GetContactThetaNow()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_58;
        }

        /// <summary>
        /// 获取测高时θ角度
        /// </summary>
        /// <returns>θ转角执行次数</returns>
        public double GetContactThetaCompletedTimes()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_59;
        }

        /// <summary>
        /// 搬运安全门是否打开
        /// </summary>
        /// <returns>搬运安全门状态</returns>
        public bool IsTransformDoorOpen()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_2;
        }

        /// <summary>
        /// 搬运安全门是否关闭
        /// </summary>
        /// <returns>搬运安全门状态</returns>
        public bool IsTransformDoorClose()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_1;
        }

        /// <summary>
        /// 返回料片至料盒并继续全自动加工流程
        /// </summary>
        public void SetWaferInspectionDone()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_114", true);
            Thread.Sleep(100);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_119", false);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_119", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_119", false);
        }

        /// <summary>
        /// 是否是无法重试的PLC报警(上手臂掉料)
        /// </summary>
        /// <returns>
        /// true : 是无法重试的PLC报警
        /// <br/>
        /// false: 不是无法重试的PLC报警
        /// </returns>
        public bool IsUpperCannotRetryAlarm()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_137;
        }

        /// <summary>
        /// 是否是无法重试的PLC报警(下手臂掉料)
        /// </summary>
        /// <returns>
        /// true : 是无法重试的PLC报警
        /// <br/>
        /// false: 不是无法重试的PLC报警
        /// </returns>
        public bool IsLowerCannotRetryAlarm()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_138;
        }

        /// <summary>
        /// 修改测高时主轴转速（用于处理全自动测高时主轴转速与手动测高时的区别）
        /// </summary>
        /// <param name="mainAxis">主轴</param>
        /// <param name="rev">主轴转速</param>
        public void ModifySetUpRev(MainAxis mainAxis, double rev)
        {
            if (mainAxis == MainAxis.Z1)
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_80", (float)rev);
            }
            else if (mainAxis == MainAxis.Z2)
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_81", (float)rev);
            }
        }

        /// <summary>
        /// 获取X轴运行时速度
        /// </summary>
        /// <returns>X轴运行速度</returns>
        public double GetAxisXSpeed()
        {
            return OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[8].Vel_0;
        }

        //料盒参数写入
        public void WriteBoxParmeterSettingToPLC(FrameSizeItem SelectedFrameSizeItem)
        {
            float type = 1.0F; //1 是12寸 2 是8寸
            if (SelectedFrameSizeItem.WaferSize == EWaferSize.Inch_8)
            {
                type = 2.0F;
                //工作台测高位置
            }
            else
            {
                type = 1.0F;
            }
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_0 = type;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_4 = (float)SelectedFrameSizeItem.ProdectFloorDistance;
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_5 = (float)SelectedFrameSizeItem.Floor;
            SetWaferThicknessExtreme(SelectedFrameSizeItem.MaxThickness, SelectedFrameSizeItem.MinThickness);

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.OnDataChanged();

            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[0].Pos_3 = (float)SelectedFrameSizeItem.ProdectFirstFloorUnLoadLocation;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[0].Pos_4 = (float)SelectedFrameSizeItem.ProdectFirstFloorCheckLocation;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[0].Pos_6 = (float)SelectedFrameSizeItem.ProdectFirstFloorLoadLocation;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.OnDataChanged();
        }

        /// <summary>
        /// 获取清洗参数（实际应用的）
        /// </summary>
        /// <param name="sprayTime1">清洗喷水时间1</param>
        /// <param name="sprayTableRPM1">清洗喷水转盘速度1</param>
        /// <param name="sprayTime2">清洗喷水时间2</param>
        /// <param name="sprayTableRPM2">清洗喷水转盘速度2</param>
        /// <param name="blowTime">清洗吹气时间</param>
        /// <param name="blowTableRPM">清洗吹起转盘速度</param>
        public void GetCleanParam(out double sprayTime1, out double sprayTableRPM1, out double sprayTime2, out double sprayTableRPM2, out double blowTime, out double blowTableRPM)
        {
            sprayTime1 = OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_24;
            sprayTableRPM1 = OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_20;
            sprayTime2 = OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_25;
            sprayTableRPM2 = OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_22;
            blowTime = OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_27;
            blowTableRPM = OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.Recipe_21;
        }

        public void Z1OpenProtectionCover()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_34", false);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_34", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_34", false);
        }

        public void Z2OpenProtectionCover()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_36", false);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_36", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_36", false);
        }

        public bool IsZ1ProtectionCoverOpen()
        {
            return !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_34;
        }

        public bool IsZ2ProtectionCoverOpen()
        {
            return !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_36;
        }

        public void Z1CloseProtectionCover()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_35", false);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_35", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_35", false);
        }

        public void Z2CloseProtectionCover()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_37", false);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_37", true);
            Thread.Sleep(30);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_37", false);
        }

        public bool IsZ1ProtectionCoverClose()
        {
            return !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_35;
        }

        public bool IsZ2ProtectionCoverClose()
        {
            return !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_37;
        }


        public bool WaitTL(string[] tlNames, string operateName = "", int timeout = 20)
        {
            var tick = 0;
            while (tick < 60 * timeout)
            {
                if (DeviceManager.Instance.PLCControler.IsAlarmOrWarning())
                {
                    return false;
                }
                var res = true;
                foreach (var tlName in tlNames)
                {
                    res &= (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.GetProperty(tlName) is bool _tl && _tl);
                }
                if (res)
                {
                    return true;
                }
                Thread.Sleep(50);
                tick++;
            }
            return false;
        }

        public bool WaitTL(string tlName, string operateName = "", int timeout = 20)
        {
            var tick = 0;
            while (tick < 60 * timeout)
            {
                if (DeviceManager.Instance.PLCControler.IsAlarmOrWarning())
                {
                    return false;
                }

                if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.GetProperty(tlName) is bool _tl && _tl)
                {
                    LogService.LogDebugInfo($"{operateName} {tlName}完成");
                    return true;
                }
                Thread.Sleep(50);
                tick++;
            }
            return false;
        }

        #endregion

        #region 扫码相关
        /// <summary>
        /// 是否有扫码请求
        /// </summary>
        /// <returns>
        /// true : 有扫码请求
        /// <br/>
        /// false: 没有扫码请求
        /// </returns>
        public bool IsBarcodeScanOn() => OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_126;

        /// <summary>
        /// 设置扫码结果
        /// </summary>
        /// <param name="result">扫码结果 0成功 1重试 2退回料盒</param>
        /// <returns>设置是否成功</returns>
        public bool SetBarcodeResult(int result)
        {
            string tp = "";
            switch (result)
            {
                // P00438 
                case 0: tp = "TP_126"; break;
                case 1: tp = "TP_133"; break;
                case 2: tp = "TP_127"; break;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName(tp, true);

            // 给出扫码结果后PLC会将TL_126置False
            int time = 0;
            while (IsBarcodeScanOn())
            {
                Thread.Sleep(100);
                if (time++ > 100)
                {
                    LogService.LogDebugInfo($"扫码异常:等待 TL_126超时");
                    break;
                }
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName(tp, false);
            return true;
        }

        /// <summary>
        /// 通知PLC扫码弹窗报警
        /// </summary>
        public void SetScanAlarm()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_131", true);
            Thread.Sleep(50);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_131", false);
        }

        /// <summary>
        /// 急停后上抬轴操作信号（上升沿）
        /// </summary>
        public void SetZEMGUP() => OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("ZEMGUP", true);

        /// <summary>
        /// 触发软件报警来实现 蜂鸣器报警开，只会蜂鸣器和闪灯,没有其他影响
        /// </summary>
        public void TurnOnBeen()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_130", false);
            Thread.Sleep(100);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_130", true);
        }

        /// <summary>
        /// 主动尝试锁定上料门，若上料门锁定成功则判定上料门正常关闭，若失败则判定上料门未锁定
        /// </summary>
        /// <returns>true:上料门锁定 false:上料门解锁</returns>
        public bool IsLoadDoorClosed(bool needWait = true)
        {
            _waitForLoadDoorLocked.Reset();

            if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_1)
            {
                return true;
            }
            else
            {
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_1", true);
                Thread.Sleep(100);
                OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_1", false);

                int timeoutCounter = 0;

                while(true)
                {
                    if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_1)
                    {
                        return true;
                    }

                    if (!needWait)
                    {
                        return false;
                    }

                    Thread.Sleep(50);

                    timeoutCounter += 50;

                    if(timeoutCounter > WAITFORSIGNALTIMEOUT)
                    {
                        OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_2", true);
                        Thread.Sleep(100);
                        OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_2", false);

                        return false;
                    }
                }

                //if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_1)
                //{
                //    _waitForLoadDoorLocked.Reset();

                //    return true;
                //}
                //else
                //{
                //    if (!needWait)
                //    {
                //        return false;
                //    }

                //    if (!_waitForLoadDoorLocked.WaitOne(WAITFORSIGNALTIMEOUT))
                //    {
                //        OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_2", true);
                //        Thread.Sleep(100);
                //        OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_2", false);

                //        _waitForLoadDoorLocked.Reset();

                //        return false;
                //    }
                //    else
                //    {
                //        _waitForLoadDoorLocked.Reset();

                //        return true;
                //    }
                //}
            }
        }

        /// <summary>
        ///  Z1非接触式测高报警
        /// </summary>
        /// <returns>
        /// true : 有报警
        /// <br/>
        /// false: 无报警
        /// </returns>
        public bool Z1NCSAlarm()
        {
            int bit = (int)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_35;

            return (bit & NCS1ERROR) == NCS1ERROR;
        }

        /// <summary>
        ///  Z2非接触式测高报警
        /// </summary>
        /// <returns>
        /// true : 有报警
        /// <br/>
        /// false: 无报警
        /// </returns>
        public bool Z2NCSAlarm()
        {
            int bit = (int)OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_35;

            return (bit & NCS2ERROR) == NCS2ERROR;
        }

        /// <summary>
        /// 是否发生软件急停报警
        /// </summary>
        /// <returns>true : 有报警 false: 无报警</returns>
        public bool IsSoftEMO()
        {
            return OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Warning_52;
        }

        /// <summary>
        /// 设置料片加工状态
        /// </summary>
        /// <param name="isAbnormal">true:异常 false:正常</param>
        public void SetWaferStatus(bool isAbnormal)
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_111", isAbnormal);
        }

        /// <summary>
        /// 检测预约
        /// </summary>
        public void InspectAppointment()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_247", true);
            Thread.Sleep(50);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_247", false);
        }

        /// <summary>
        /// 归还料片后继续加工
        /// </summary>
        public void ReturnWaferAndContinue()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_248", true);
            Thread.Sleep(50);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_248", false);
        }

        /// <summary>
        /// 检查时继续加工
        /// </summary>
        public void ContinueWithoutReturnWafer()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_249", true);
            Thread.Sleep(50);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_249", false);
        }

        /// <summary>
        /// 移动料片至检查层位置
        /// </summary>
        public void MoveCassetteToInspectPos()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_250", true);
            Thread.Sleep(50);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_250", false);
        }

        /// <summary>
        /// 移除检查层料片信息
        /// </summary>
        public void RemoveInspectWafer()
        {
            if (ProjectStaticResources.IsDemo)
            {
                return;
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_252", true);
            Thread.Sleep(50);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_252", false);
        }

        #endregion

        #region Private Function

        private void Axis_Y1StateChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ActPos")
            {
                Axis_Y1PosChanged?.Invoke(OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[9].ActPos);
            }
        }

        /// <summary>
        /// 根据功能启用状态转化为float写入PLC
        /// </summary>
        /// <param name="bitEnables">启用禁用集合</param>
        /// <returns>float值</returns>
        private float GetBitByEnable(List<bool> bitEnables)
        {
            float value = 0;
            for (int i = 0; i < bitEnables.Count; i++)
            {
                if (bitEnables[i])
                {
                    value += 1 << i;
                }
            }

            return value;
        }

        /// <summary>
        /// 命令变更通知
        /// </summary>
        /// <param name="sender">PLC对象</param>
        /// <param name="e">参数</param>
        private void SDC_STATUS_Struct_Block_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName.Contains("Z1CutGoingID"))
            {
                Z1CutGoingIdChangedNotify?.Invoke(OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Z1CutGoingID);
            }

            if (e.PropertyName.Contains("Z1CutFinishID"))
            {
                Z1CutFinishIdChangedNotify?.Invoke(OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Z1CutFinishID);
            }

            if (e.PropertyName.Contains("Z2CutGoingID"))
            {
                Z2CutGoingIdChangedNotify?.Invoke(OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Z2CutGoingID);
            }

            if (e.PropertyName.Contains("Z2CutFinishID"))
            {
                Z2CutFinishIdChangedNotify?.Invoke(OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Z2CutFinishID);
            }

            if (e.PropertyName.Contains("Alarm"))
            {
                PlcAlarmChangedNotify?.Invoke(OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Alarm);
            }

            if (e.PropertyName == nameof(OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Homed))
            {
                StatusChangeNotify?.Invoke("IsSystemIntialized");

                if (OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Homed)
                {
                    LogService.LogInfoProcess("INI,COMPLETE");

                    SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsEmergencyHandling = false;
                }
            }
        }

        /// <summary>
        /// 数据变更
        /// </summary>
        /// <param name="sender">PLC</param>
        /// <param name="e">回调参数</param>
        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_dataStructBlock.Alarm_20) || e.PropertyName == nameof(_dataStructBlock.Alarm_21) ||
         e.PropertyName == nameof(_dataStructBlock.Alarm_22) || e.PropertyName == nameof(_dataStructBlock.Alarm_23))
            {
                #region 刀片检测异常[20][21][22][23]
                if ((!_dataStructBlock.TL_34 && (_dataStructBlock.Alarm_20 || _dataStructBlock.Alarm_21))
                    || (!_dataStructBlock.TL_36 && (_dataStructBlock.Alarm_22 || _dataStructBlock.Alarm_23)))
                {
                    var z1State = _dataStructBlock.Alarm_20 ? SensorState.Wear : (_dataStructBlock.Alarm_21 ? SensorState.Damaged : SensorState.Intact);
                    var z2State = _dataStructBlock.Alarm_22 ? SensorState.Wear : (_dataStructBlock.Alarm_23 ? SensorState.Damaged : SensorState.Intact);
                    BladeBrokenNotify?.Invoke(OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Z1CutGoingID, z1State,
                   OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.Z2CutGoingID, z2State);
                }
                #endregion
            }
            if (e.PropertyName == nameof(_dataStructBlock.Alarm_114))
            {
                #region 切割流程执行失败
                var _tl = _dataStructBlock.TL_218;
                CutFailureNotify?.Invoke(_tl);
                #endregion
            }
            else if (e.PropertyName == nameof(_dataStructBlock.Message))
            {
                LogService.LogShowString(_dataStructBlock.Message);
            }
            else if (e.PropertyName == nameof(_dataStructBlock.TL_18))
            {
                if (!_dataStructBlock.TL_18)
                {
                    if (_waferReleaseStopwatch != null)
                    {
                        _waferReleaseStopwatch.Restart();
                    }
                }
                else
                {
                    if (_waferReleaseStopwatch != null)
                    {
                        if (_waferReleaseStopwatch.IsRunning)
                        {
                            _waferReleaseStopwatch.Stop();
                            _waferReleaseStopwatch.Reset();
                        }
                    }
                }

                StatusChangeNotify?.Invoke("IsWorkTableVacuumOn");
            }
            else if (e.PropertyName == nameof(_dataStructBlock.TL_14))
            {
                StatusChangeNotify?.Invoke("IsCleanVacuumOn");
            }
            else if (e.PropertyName == nameof(_dataStructBlock.TL_80)
                  || e.PropertyName == nameof(_dataStructBlock.TL_82)
                  || e.PropertyName == nameof(_dataStructBlock.TL_84)
                  || e.PropertyName == nameof(_dataStructBlock.TL_86)
                  || e.PropertyName == nameof(_dataStructBlock.TL_88)
                  || e.PropertyName == nameof(_dataStructBlock.TL_90)
                  || e.PropertyName == nameof(_dataStructBlock.TL_92)
                  || e.PropertyName == nameof(_dataStructBlock.TL_94))
            {
                bool isCurrentWaterOn = _dataStructBlock.TL_80 || _dataStructBlock.TL_82 || _dataStructBlock.TL_84 || _dataStructBlock.TL_86
                                        || _dataStructBlock.TL_88 || _dataStructBlock.TL_90 || _dataStructBlock.TL_92 || _dataStructBlock.TL_94;

                if (_isCutWaferOn != isCurrentWaterOn)
                {
                    _isCutWaferOn = isCurrentWaterOn;
                    StatusChangeNotify?.Invoke("CutWaterIsOn");
                }
            }
            else if (e.PropertyName == nameof(_dataStructBlock.TL_16))
            {
                if (!_dataStructBlock.TL_16)
                {
                    if (_ctRleaseStopwatch != null)
                    {
                        _ctRleaseStopwatch.Restart();
                    }
                }
                else
                {
                    if (_ctRleaseStopwatch != null)
                    {
                        if (_ctRleaseStopwatch.IsRunning)
                        {
                            _ctRleaseStopwatch.Stop();
                            _ctRleaseStopwatch.Reset();
                        }
                    }
                }
            }
            else if (e.PropertyName == nameof(_dataStructBlock.TL_1))
            {
                if (_dataStructBlock.TL_1)
                {
                    _waitForLoadDoorLocked.Set();
                }
            }
            else if (e.PropertyName == nameof(_dataStructBlock.Data_58))
            {
                StatusChangeNotify?.Invoke(ContactThetaNowName);
            }
            else if (e.PropertyName == nameof(_dataStructBlock.Data_59))
            {
                StatusChangeNotify?.Invoke(ContactThetaCompletedTimesName);
            }
            else if(e.PropertyName == nameof(_dataStructBlock.Alarm_99))
            {
                EmergencyNotify?.Invoke();
            }
        }

        /// <summary>
        /// 等待相机吹气信号设定成功
        /// </summary>
        /// <param name="value">true:开启；false:关闭</param>
        /// <param name="timeout">延时时间</param>
        private void WaitCameraCleanBlow(bool value, int timeout = 10 * 1000)
        {
            Stopwatch sw = new Stopwatch();
            sw.Restart();
            while (sw.ElapsedMilliseconds < timeout)
            {
                if (value)
                {
                    if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_66)
                    {
                        sw.Stop();
                        return;
                    }
                }
                else
                {
                    if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_67)
                    {
                        sw.Stop();
                        return;
                    }

                }

                Thread.Sleep(10);
            }

            sw.Stop();
            throw new Exception("等待左侧精相机吹气开启超时");
        }

        /// <summary>
        /// 写入A1完成标志
        /// </summary>
        /// <param name="isWriteDone_A">写入值</param>
        /// <returns>成功/失败</returns>
        private bool SetDoneA1(bool isWriteDone_A)
        {
#if EIP
            bool res = !isWriteDone_A, finished = false;
            int count = 0;
            if (!isWriteDone_A)
            {
                return true; // EIP处理
            }
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutWriteDone_A1", true);
            while (!finished && count < 5)
            {
                Thread.Sleep(100);
                finished = !CanWriteA1();
                count++;
            }

            return finished;
#else
            bool res = !isWriteDone_A, finished = false;
            int count = 0;
            while (!finished && count < 5)
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutWriteDone_A1", isWriteDone_A);
                Thread.Sleep(100);
                res = (bool)OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.ReadPropertyByName("CutWriteDone_A1");
                finished = res == isWriteDone_A;
                count++;
            }

            return finished;
#endif

        }

        /// <summary>
        /// 写入A2完成标志
        /// </summary>
        /// <param name="isWriteDone_A">写入值</param>
        /// <returns>成功/失败</returns>
        private bool SetDoneA2(bool isWriteDone_A)
        {
#if EIP
            bool res = !isWriteDone_A, finished = false;
            int count = 0;
            if (!isWriteDone_A)
            {
                return true; // EIP处理
            }
            OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutWriteDone_A2", true);
            while (!finished && count < 5)
            {
                Thread.Sleep(100);
                finished = !CanWriteA2();
                count++;
            }

            return finished;
#else
            bool res = !isWriteDone_A, finished = false;
            int count = 0;
            while (!finished && count < 5)
            {
                OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutWriteDone_A2", isWriteDone_A);
                Thread.Sleep(100);
                res = (bool)OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.ReadPropertyByName("CutWriteDone_A2");
                finished = res == isWriteDone_A;
                count++;
            }

            return finished;
#endif

        }

        /// <summary>
        /// 记录PLC断开状态
        /// </summary>
        /// <param name="message">连接状态提示</param>
        private void OrmonDisConnectNotify(string message)
        {
            lock (LockPlcConnected)
            {
                IsPlcConnected = false;
            }
            LogService.LogDebugInfo($"OrmonDataManager DisConnect Change: {message}");
        }

        /// <summary>
        /// 记录PLC连接状态
        /// </summary>
        /// <param name="message">连接状态提示</param>
        private void OrmonConnectNotify(string message)
        {
            lock (LockPlcConnected)
            {
                IsPlcConnected = true;
            }
            LogService.LogDebugInfo($"OrmonDataManager Connect Change: {message}");
        }

        /// <summary>
        /// 获取PLC指定区域数据
        /// </summary>
        /// <param name="modelName">模块名</param>
        /// <param name="blockName">块名</param>
        /// <returns>指定区域数据</returns>
        /// <exception cref="Exception">未找到指定区域</exception>
        private BaseOrmonData GetBaseOrmonData(string modelName, string blockName)
        {
            var mode = ObjectHelper.GetProperty(typeof(OrmonDataManager), modelName);
            var blockData = ObjectHelper.GetProperty(mode, blockName) as BaseOrmonData;
            if (blockData is null)
            {
                throw new Exception($"未在类型OrmonDataManager中找到{modelName}.{blockName}");
            }
            return blockData;
        }

        /// <summary>
        /// PC心跳检测
        /// </summary>
        private void PCAliveCheckTask()
        {
            bool error = false, value = true;
            while (!this._tokenSource.Token.IsCancellationRequested)
            {
                try
                {
                    if (!ProjectStaticResources.IsDemo)
                    {
                        OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_255", value);
                        value = !value;
                        error = false;
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogDebugInfo(ex.ToString());
                    error = true;
                }

                Thread.Sleep(1000);
            }
        }

        #endregion

#region Destruct Function

        /// <summary>
        /// PLC控制器析构方法
        /// </summary>
        ~PLCControler()
        {
            OrmonDataManager.SDC_STATUS.SDC_STATUS_Struct_Block.PropertyChanged -= SDC_STATUS_Struct_Block_PropertyChanged;

            _tokenSource?.Cancel();
        }
#endregion

    }
}
