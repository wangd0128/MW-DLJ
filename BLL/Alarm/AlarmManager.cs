using Maxwell.CIM.JsonSocketData;
using MaxwellFramework.Core.Events;
using MaxwellFramework.Core.Interfaces;
using MwFramework.AlarmManager;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Hydrating;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using Stylet;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Alarm
{
    /// <summary>
    /// 报警控制
    /// </summary>
    public class AlarmManager : IHandle<AlarmEvent>, IAlarmSend<string>, IAlarmResponse<HandleResult>, IHandle<AlarmClickEvent>
    {
        #region Fields


        /// <summary>
        /// 静态实例
        /// </summary>
        private static AlarmManager _instance;

        /// <summary>
        /// 框架工程类型
        /// </summary>
        private readonly IProjectManager _projectManager;

        /// <summary>
        /// 软急停执行中
        /// </summary>
        private bool _inEmerfencyStop = false;

        /// <summary>
        /// 框架报警对象
        /// </summary>
        private IAlarmManager _alarmManager;

        /// <summary>
        /// 报警处理时长监控
        /// </summary>
        private Stopwatch _alarmStopwatch = new Stopwatch();

        /// <summary>
        /// CIM服务
        /// </summary>

        private CimService _cimService;

        private static readonly object HandleAlarmLock = new object();
        #endregion

        #region Propertys

        /// <summary>
        /// 单例对象
        /// </summary>
        public static AlarmManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    CreateInstance();
                }
                return _instance;
            }
        }

        //public ConcurrentQueue<EAlarmType> CustomizeAlarms { get; set; } = new ConcurrentQueue<EAlarmType>();


        public bool IsAlignTrouble { get; set; }

        /// <summary>
        /// 是否触发急停状态
        /// </summary>
        public bool IsInEMO { get; private set; } = false;

        /// <summary>
        /// 报警显示内容
        /// </summary>
        public string SomeData { get; set; }

        /// <summary>
        /// 报警后缓存操作
        /// </summary>
        public HandleResult Code { private get; set; }

        /// <summary>
        /// 关闭蜂鸣器通知
        /// </summary>
        public event Action CloseBuzzerEvent 
        { 
            add { this._alarmManager.CloseBuzzer += value; }
            remove { this._alarmManager.CloseBuzzer -= value; } 
        }

        /// <summary>
        /// 软急停通知事件
        /// </summary>
        public event Action<bool> EmergencyStopEvent;

        /// <summary>
        /// 清除PLC报警事件
        /// </summary>
        public event Action ResetAlarmEvent
        {
            add { _alarmManager.ClearPLCAlarm += value; }
            remove { _alarmManager.ClearPLCAlarm -= value; }
        }

        /// <summary>
        /// 强制终止任一形式的报警处理
        /// </summary>
        public event Action<HandleResult> TerminateAlarmHandleEvent;

        /// <summary>
        /// 刷新当前流程状态事件
        /// </summary>
        public event Action<ProcessState> RefreshProcessStateEvent;

        /// <summary>
        /// 报警处理中
        /// </summary>
        public ManualResetEventSlim WaitForAlarmHandle { get; private set; } = new ManualResetEventSlim(true);

        /// <summary>
        /// 当前报警ID
        /// </summary>
        public EAlarmType AlarmType { get; private set; }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        private AlarmManager()
        {
            _alarmManager = IoC.Get<IAlarmManager>();
            _projectManager = IoC.Get<IProjectManager>();
            _cimService= IoC.Get<CimService>();

            //订阅通知
            var eventAggregator = IoC.Get<IEventAggregator>();
            eventAggregator.Unsubscribe(this);
            eventAggregator.Subscribe(this);
            _projectManager.EmergencyStop = new Action(this.EmergencyStopMethod);
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 触发PC报警(同步)
        /// </summary>
        /// <param name="alarmType">报警类型</param>
        /// <param name="spanTime">花费时长</param>
        /// <param name="someData">报警显示信息</param>
        /// <param name="alarmOrCall">PCAlarm/CallOperator</param>
        /// <returns>返回报警选项</returns>
        //[MethodImpl(MethodImplOptions.Synchronized)]
        public HandleResult ShowAlarm(EAlarmType alarmType, out long spanTime, string someData = "", bool alarmOrCall = true, bool isWait = true)
        {
            IoC.Get<CustomizeAlarm>().Enqueue(alarmType, isWait);

            lock (HandleAlarmLock)
            {
                try
                {
                   
                    Code = HandleResult.Stop;
                    _alarmStopwatch.Restart();
                    SomeData = someData;

                    AlarmType = alarmType;

                    WaitForAlarmHandle.Reset();

                    if (alarmOrCall)
                    {
                        //DeviceManager.Instance.PLCControler.SignalLampControler.SetStatus(SignalStatus.PCAlarm, false);
                        DeviceManager.Instance.PLCControler.SignalLampControler.SetCuttingAlarm();
                    }
                    else
                    {
                        //DeviceManager.Instance.PLCControler.SignalLampControler.SetStatus(SignalStatus.OperatorCall, false);
                        DeviceManager.Instance.PLCControler.SignalLampControler.SetOperatorCall();
                    }

                    this._alarmManager.HandleAlarm((int)alarmType, this, this);
                    IoC.Get<CustomizeAlarm>().TryDequeue(out EAlarmType _alarm);
                    LogService.LogErrorAlarm("AlarmType:" + alarmType.ToString() + SomeData + " 用户处理:" + Code.ToString());
                    //cimSocketService.ClearAlarm().Wait();
                    spanTime = _alarmStopwatch.ElapsedMilliseconds;


                    return Code;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    WaitForAlarmHandle.Set();

                    _alarmStopwatch.Stop();
                    DeviceManager.Instance.PLCControler.SignalLampControler.ResetStatus();
                }
            }

        }

        /// <summary>
        /// 处理报警通知
        /// </summary>
        /// <param name="message">平台传出报警信息内容</param>
        public void Handle(AlarmEvent message)
        {
            try
            {
                AlarmTableItem item = this._alarmManager.ToAlarmTableItem(message.AlarmID);
                LogService.LogErrorAlarm("报警ID：" + item.AlarmID.ToString() + " 内容：" + item.AlarmMessage);
            }
            catch (Exception ex)
            {
                LogService.LogDebugInfo($"AlarmManager接受框架报警{message.AlarmID}记录日志异常,{ex.Message}");
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 清除报警
        /// </summary>
        public void ClearAlarm()
        {
            _alarmManager?.ClearPLCAlarm();
        }

        /// <summary>
        /// 强制终止任一形式的报警处理
        /// </summary>
        public void TerminateAlarmHandle()
        {
            TerminateAlarmHandleEvent?.Invoke(HandleResult.Stop);
        }

        /// <summary>
        /// 将当前流程置为暂停状态
        /// </summary>
        public bool PauseProcess()
        {
            if (SDCManager.Instance.ProcessEnter.State == ProcessState.Running)
            {
                RefreshProcessStateEvent?.Invoke(ProcessState.Pause);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 将当前流程置为运行状态
        /// </summary>
        public void ContinueProcess()
        {
            if (SDCManager.Instance.ProcessEnter.State == ProcessState.Pause)
            {
                RefreshProcessStateEvent?.Invoke(ProcessState.Running);
            }
        }
        #endregion

        #region Private Function

        /// <summary>
        /// 创建单例对象
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        private static void CreateInstance()
        {
            if (_instance is null)
            {
                _instance = new AlarmManager();
            }
        }

        /// <summary>
        /// 软急停触发
        /// </summary>
        private async void EmergencyStopMethod()
        {
            if (this._inEmerfencyStop)
            {
                return;
            }

            this._inEmerfencyStop = true;

            try
            {
                await TaskHelper.TaskRunWithoutToken("EmergencyStop", () => {
                    this.IsInEMO = !this.IsInEMO;
                    this.EmergencyStopEvent?.Invoke(this.IsInEMO);
                });
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                this._inEmerfencyStop = false;
            }
        }

        /// <summary>
        /// 软急停触发恢复
        /// </summary>
        private async void EmergencyStopReset()
        {
            if (!this.IsInEMO)
                return;
            try
            {
                await TaskHelper.TaskRunWithoutToken("EmergencyStop", () => {
                    this.IsInEMO = false;
                    this.EmergencyStopEvent?.Invoke(this.IsInEMO);
                });
            }
            catch (Exception ex)
            {
                throw ex;
            }
           
        }

        /// <summary>
        /// 处理PLCWarning Alarm
        /// </summary>
        /// <param name="message">报警事件</param>
        public void Handle(AlarmClickEvent message)
        {
            //PLC报警中清除PLC报警
            //重启软件有可能报plc断开 alarm为on但是ormon.status.alarm = false导致报警请不掉 所以去掉该判断
            //if (DeviceManager.Instance.PLCControler.IsAlarmOrWarning())
            //{
            DeviceManager.Instance.PLCControler.ClearPLCAlarm();
            //}
            DeviceManager.Instance.PLCControler.SignalLampControler.SetAlarmHandle();
            DeviceManager.Instance.PLCControler.BuzzerTurnOff();

            EmergencyStopReset();
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
