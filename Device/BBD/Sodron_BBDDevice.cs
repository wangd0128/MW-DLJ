using MaxWellData;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.Cim;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using Sodron_BBD;
using Stylet;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.Device.BBD
{
    /// <summary>
    /// Sodron BBD类
    /// </summary>
    public class Sodron_BBDDevice : PropertyChangedBase
    {
        #region Fields

        /// <summary>
        /// 默认计数，BBD反馈报文后开始计数
        /// </summary>
        private const int _heartDefaultTick = -1;

        /// <summary>
        /// 心跳计数最大值 (未开BBDZ11BBDZ2情况下仅有6S的心跳存在)
        /// </summary>
        private const int _heartTickMax = 12;

        /// <summary>
        /// 暂停心跳检测
        /// </summary>
        private bool _heartCheckPause = false;

        /// <summary>
        /// 读取光亮值取消
        /// </summary>
        private CancellationTokenSource _lightReadCancellationTk = null;

        /// <summary>
        /// 取消通知
        /// </summary>
        private CancellationTokenSource _cancellationTokenSource;

        /// <summary>
        /// BBD控制器
        /// </summary>
        private BoardManager _boardManager;

        /// <summary>
        /// 心跳计数
        /// </summary>
        private int _heartTick = -1;

        /// <summary>
        /// 默认计数持续计数
        /// </summary>
        private int _defaultHeartTick = 0;

        private bool _isZ1BBDUsed = false;

        private bool _isZ2BBDUsed = false;

        /// <summary>
        /// Z1刀架状态 true:推出 false:返回
        /// </summary>
        private bool _isZ1Knife = false;

        /// <summary>
        /// Z2刀架状态 true:推出 false:返回
        /// </summary>
        private bool _isZ2Knife = false;

        /// <summary>
        /// Z1水状态 true:打开 false:关闭
        /// </summary>
        private bool _isZ1SprayOn = false;

        /// <summary>
        /// Z2水状态 true:打开 false:关闭
        /// </summary>
        private bool _isZ2SprayOn = false;

        /// <summary>
        /// Z1主轴状态 true:打开 false:关闭
        /// </summary>
        private bool _isZ1SpindleOn = false;

        /// <summary>
        /// Z2主轴状态 true:打开 false:关闭
        /// </summary>
        private bool _isZ2SpindleOn = false;

        /// <summary>
        /// Z1主轴转速
        /// </summary>
        private ushort _z1SpindleRPM = 0;

        /// <summary>
        /// Z2主轴转速
        /// </summary>
        private ushort _z2SpindleRPM = 0;

        /// <summary>
        /// 发送主轴转速线程
        /// </summary>
        private Task _sendSpindleRPMTask = null;

        /// <summary>
        /// 主轴1转速队列
        /// </summary>
        public ConcurrentQueue<ushort> Z1SpindleRPMQueue { get; private set; }

        /// <summary>
        /// 主轴2转速队列
        /// </summary>
        public ConcurrentQueue<ushort> Z2SpindleRPMQueue { get; private set; }

        #endregion

        #region Propertys

        /// <summary>
        /// 光亮值变更事件
        /// </summary>
        public event Action<bool, int> LightValueChange;

        /// <summary>
        /// 连接异常通知
        /// </summary>
        public event Action ConnecteErrorNotify;

        /// <summary>
        /// BBD光亮值补偿
        /// </summary>
        public event Func<int, bool, int> ValueCompensationCallBack;

        /// <summary>
        /// 采集卡掉线事件
        /// </summary>
        public event Action SamplingCardOfflineAction;

        /// <summary>
        /// 传感器1状态
        /// </summary>
        public SensorStatus Sensor1State { get; set; } = new SensorStatus();

        /// <summary>
        /// 传感器2状态
        /// </summary>
        public SensorStatus Sensor2State { get; set; } = new SensorStatus();

        private WorkModel _model = WorkModel.Low_Power;

        /// <summary>
        /// 工作模式
        /// </summary>
        public WorkModel Model
        {
            get
            {
                return this._model;
            }

            set
            {
                this._model = value;
                this.NotifyOfPropertyChange();
            }
        }

        private OutputModel resetModel = OutputModel.ManualReset;

        /// <summary>
        /// 输出模式
        /// </summary>
        public OutputModel ResetModel
        {
            get
            {
                return this.resetModel;
            }

            set
            {
                this.resetModel = value;
                this.NotifyOfPropertyChange();
            }
        }

        private bool connected = false;

        /// <summary>
        /// 连接状态
        /// </summary>
        public bool Connected
        {
            get
            {
                return this.connected;
            }

            set
            {
                this.connected = value;
                this.NotifyOfPropertyChange();
            }
        }

        public bool IsSamplingCardNormal { get; private set; } = true;

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public Sodron_BBDDevice()
        {
            this._lightReadCancellationTk = new CancellationTokenSource();
            this._cancellationTokenSource = new CancellationTokenSource();
            this._boardManager = BoardManager.GetInstance();
            _boardManager.CommandFinish += CommandFinish;
            _boardManager.CommandError += CommandError;

            Z1SpindleRPMQueue = new ConcurrentQueue<ushort>();
            Z2SpindleRPMQueue = new ConcurrentQueue<ushort>();
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 暂停或继续心跳检测
        /// </summary>
        /// <param name="pause">true:暂停；false:继续</param>
        public void HeartCheckOperate(bool pause)
        {
            this._heartCheckPause = pause;
        }

        private object _lightReadLock = new object();
        private Task _lightReadTask = null;

        /// <summary>
        ///  开启光亮值读取
        /// </summary>
        /// <param name="z1BBDWork">z1传感器启用</param>
        /// <param name="z2BBDWork">z2传感器启用</param>
        public void StartLightRead(bool z1BBDWork, bool z2BBDWork)
        {
            lock (_lightReadLock)
            {
                if (this._lightReadCancellationTk.IsCancellationRequested)
                {
                    this._lightReadCancellationTk = new CancellationTokenSource();
                }

                _lightReadTask = TaskHelper.TaskRun("StartLightRead",() =>
                {
                    _isZ1BBDUsed = z1BBDWork;
                    _isZ2BBDUsed = z2BBDWork;
                    this.AutoReadLightVTask(z1BBDWork, z2BBDWork);
                }, this._lightReadCancellationTk);
            }
        }

        /// <summary>
        /// 停止光亮值读取
        /// </summary>
        public void StopLightRead()
        {
            lock (_lightReadLock)
            {
                if (!this._lightReadCancellationTk.IsCancellationRequested)
                {
                    this._lightReadCancellationTk.Cancel();
                    if (_lightReadTask != null)
                    {
                        _lightReadTask.Wait();
                        _lightReadTask = null;
                    }
                }
            }
        }

        /// <summary>
        /// 初始化BBD
        /// </summary>
        public void InitializeBBD()
        {
            if (!ProjectStaticResources.IsDemo)
            {
                //建立连接
                _boardManager.SetTarget("192.168.250.66", 8087);

                //开启心跳监控
                TaskHelper.TaskRunWithoutToken("BBDHeartTick", () =>
                 {
                     StartHeartTickDetection();
                 });

                TaskHelper.TaskRunWithoutToken("", () => 
                {
                    StartUpdateSpindleRPM();
                });

                //更新状态
                this.ReadOutputModel();
                this.ReadModel();
                this.ReadWearThreshold();

                InitialKnifeStatus();

                OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
                OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;
            }
        }

        /// <summary>
        /// 自动示教
        /// </summary>
        /// <param name="y1BBD">y1/y2传感器</param>
        public void AutoTeach(bool y1BBD)
        {
            if (y1BBD)
            {
                this._boardManager.Y1Autoteach();
            }
            else
            {
                this._boardManager.Y2Autoteach();
            }
        }

        /// <summary>
        /// 切换工作模式
        /// </summary>
        /// <param name="value">3:调试模式，2:工作模式，1:低功耗模式</param>
        /// <param name="retryTime">重试次数</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public bool SwitchModel(WorkModel value, int retryTime = 5)
        {
            for (int i = 0; i < retryTime; i++)
            {
                if (this._model == value)
                {
                    return true;
                }

                switch (value)
                {
                    case WorkModel.Low_Power:
                        _boardManager.LowpowerMode_Set();
                        break;
                    case WorkModel.Enable:
                        _boardManager.workMode_Set();
                        break;
                    case WorkModel.Debug:
                        _boardManager.DebugMode_Set();
                        break;
                    default:
                        break;
                }

                Thread.Sleep(200);
            }

            LogService.LogInfoOperation($"BBD切换模式失败，当前模式{this._model}=>目标模式{value}");
            return false;
        }

        /// <summary>
        /// 读取工作模式
        /// </summary>
        public void ReadModel()
        {
            this._boardManager.GetNowWorkMode();
        }

        /// <summary>
        /// 读取输出模式
        /// </summary>
        public void ReadOutputModel()
        {
            this._boardManager.GetNowOutMode();
        }

        /// <summary>
        /// 设定输出模式
        /// </summary>
        /// <param name="autoReset">自复位/自锁</param>
        public void SwitchOutputModel(bool autoReset = false)
        {
            if (autoReset)
            {
                this._boardManager.OutSelfresetMode();
            }
            else
            {
                this._boardManager.OutSelflockingMode();
            }
        }

        /// <summary>
        /// 读取磨损阈值
        /// </summary>
        public void ReadWearThreshold()
        {
            this._boardManager.ReadWearThValue();
        }

        /// <summary>
        /// 磨损阈值设定
        /// </summary>
        public void WearThreshold()
        {
            this._boardManager.WriteWearThValue(this.Sensor1State.WearThreshoid * 100, this.Sensor2State.WearThreshoid * 100);
        }

        /// <summary>
        /// 读取光感量阈值
        /// </summary>
        /// <param name="isY1">y1/y2传感器</param>
        public void ReadSensorThreshold(bool isY1)
        {
            if (isY1)
            {
                _boardManager.UpdatePredictedValueY1();
            }
            else
            {
                _boardManager.UpdatePredictedValueY2();
            }
        }

        /// <summary>
        /// 报警复位
        /// </summary>
        public void AlarmReset()
        {
            LogService.LogDebugInfo("报警复位Start");
            _boardManager.alarmReset();

            //点击报警复位后，保证可以及时刷新BBD状态（BBD厂商要求添加）
            _boardManager.GetAlarmState();
            LogService.LogDebugInfo("报警复位End");
        }

        /// <summary>
        /// 重启BBD控制器
        /// </summary>
        public void ReStart()
        {
            _heartTick = _heartDefaultTick;
            _defaultHeartTick = 0;
            string exePath = Path.Combine(Environment.CurrentDirectory, "reboot.exe");
            if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath))
            {
                throw new Exception("reboot.exe不存在");
            }

            Process p = new Process();
            p.StartInfo.FileName = exePath;
            p.StartInfo.WorkingDirectory = Path.GetDirectoryName(exePath);
            p.StartInfo.UseShellExecute = false;
            p.Start();
            p.WaitForExit(60 * 1000);
            LogService.LogDebugInfo("重启BBD控制器" + (p.ExitCode == 0 ? "成功" : "失败"));
        }

        /// <summary>
        /// 重置心跳监控
        /// </summary>
        public void ResetHeartTick()
        {
            _heartTick = _heartDefaultTick;
            _defaultHeartTick = 0;
        }

        /// <summary>
        /// 重置BBD采集卡离线报警
        /// </summary>
        public void ResetSamplingCardOffline()
        {
            _lastErrorCode = -1;
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 开启心跳检测
        /// </summary>
        private void StartHeartTickDetection()
        {
            while (!this._cancellationTokenSource.Token.IsCancellationRequested)
            {
                try
                {
                    if (this._heartCheckPause)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }

                    if (_heartTick == _heartDefaultTick)
                    {
                        if (_defaultHeartTick++ >= 60)
                        {
                            _defaultHeartTick = 0;
                            LogService.LogDebugInfo("BBD信号超时,60s内未接收到信号");

                            this.ConnecteErrorNotify?.Invoke();
                        }
                    }
                    else if (_heartTick++ > _heartTickMax)
                    {
                        _heartTick = 0;
                        LogService.LogDebugInfo("BBD离线报警");

                        this.ConnecteErrorNotify?.Invoke();
                    }
                }
                catch (Exception e)
                {
                    LogService.LogInfoException(e);
                }

                Thread.Sleep(1000);
            }
        }

        /// <summary>
        /// 开启主轴RPM监控
        /// </summary>
        private void StartUpdateSpindleRPM()
        {
            while (true)
            {
                if (Z1SpindleRPMQueue.TryDequeue(out ushort z1SpindleRPM))
                {
                    _z1SpindleRPM = z1SpindleRPM;
                }

                if (Z2SpindleRPMQueue.TryDequeue(out ushort z2SpindleRPM))
                {
                    _z2SpindleRPM = z2SpindleRPM;
                }

                _boardManager.SendRotateSpeed(_z1SpindleRPM, _z2SpindleRPM);

                Thread.Sleep(10);
            }
        }

        private int _lastErrorCode = -1;

        /// <summary>
        /// BBD命令异常
        /// </summary>
        /// <param name="ecode">故障</param>
        private void CommandError(ErrorEvent ecode)
        {
            if (this._lastErrorCode != ecode.code)
            {
                this._lastErrorCode = ecode.code;

                string codeString = ecode.code.ToString();
                switch (ecode.code)
                {
                    case 1:
                        codeString = "尝试连接BBD控制器出错，此帧异常";
                        break;
                    case 2:
                        codeString = "发送队列阻塞";
                        break;
                    case 3:
                        codeString = "目标服务器有误，请检查";
                        break;
                    case 4:
                        codeString = "此帧数据接收异常";
                        break;
                    case 5:
                        codeString = "此连接断开，等待重连";
                        break;
                    case 6:
                        codeString = "采集卡掉线";

                        IsSamplingCardNormal = false;

                        SamplingCardOfflineAction?.Invoke();

                        break;
                    case 7:
                        codeString = "采集卡正常";

                        IsSamplingCardNormal = true;

                        break;
                    case 8:
                        codeString = "BBD Socket重连成功";
                        IoC.Get<BBDConfigWatcher>().Init();
                        break;
                }

                LogService.LogInfoOperation($"BBD命令：{codeString}");
            }

            this._boardManager.ResetcommandError();
        }

        /// <summary>
        /// 命令接受
        /// </summary>
        /// <param name="rsp">返回数据</param>
        private void CommandFinish(Response rsp)
        {

            //recvTarget_txbx.Text = rsp.target.ToString("X");
            //recvCode_txbx.Text = rsp.code.ToString("X");
            //recvData_txbx.Text = rsp.data.ToString("X");
            //在此解析接收到的指令并刷新UI

            //00 AA 01 01 1E AA FF FF
            try
            {
                _heartTick = 0;
                if (rsp.target == 0x00AA && rsp.code == 0x0101 && rsp.end == 0xffff)
                {
                    //Y1光亮值
                    this.Sensor1State.SensorValue = rsp.data;
                    int sensorvalue;
                    if (this.ValueCompensationCallBack != null)
                    {
                        sensorvalue = this.ValueCompensationCallBack(this.Sensor1State.SensorValue, true);
                    }
                    else
                    {
                        sensorvalue = this.Sensor1State.SensorValue;
                    }

                    if (_isZ1BBDUsed)
                    {
                        this.LightValueChange?.Invoke(true, Convert.ToInt32(sensorvalue));
                    }
                    else
                    {
                        this.LightValueChange?.Invoke(true, 0);
                    }
                }

                //00 66 01 01 1E AA FF FF
                else if (rsp.target == 0x0066 && rsp.code == 0x0101 && rsp.end == 0xffff)
                {

                    //Y2光感值
                    this.Sensor2State.SensorValue = rsp.data;
                    int sensorvalue;
                    if (this.ValueCompensationCallBack != null)
                    {
                        sensorvalue = this.ValueCompensationCallBack(this.Sensor2State.SensorValue, false);
                    }
                    else
                    {
                        sensorvalue = this.Sensor2State.SensorValue;
                    }

                    if (_isZ2BBDUsed)
                    {
                        this.LightValueChange?.Invoke(false, Convert.ToInt32(sensorvalue));
                    }
                    else
                    {
                        this.LightValueChange?.Invoke(false, 0);
                    }
                }

                //00 66 01 02 F0 00 FF FF 传感器监测到Y1刀片磨损
                else if (rsp.target == 0x0066 && rsp.code == 0x0102 && rsp.end == 0xffff)
                {
                    AlarmStateCheck(rsp.data);
                }

                //00 66 01 03 00 01 FF FF 当前工作模式为低功耗模式
                else if (rsp.target == 0x0066 && rsp.code == 0x0103 && rsp.end == 0xffff)
                {
                    this.Model = (WorkModel)rsp.data;
                }

                //00 66 01 05 00 01 FF FF 当前的输出模式为自锁模式
                else if (rsp.target == 0x0066 && rsp.code == 0x0105 && rsp.end == 0xffff)
                {
                    this.ResetModel = (OutputModel)rsp.data;
                }

                //读取Y1磨损阈值    00 AA 01 04 21 34 FF FF
                else if (rsp.target == 0x00AA && rsp.code == 0x0104 && rsp.end == 0xffff)
                {
                    this.Sensor1State.WearThreshoid = rsp.data / 100;
                }

                //读取Y2磨损阈值    00 66 01 04 21 34 FF FF
                else if (rsp.target == 0x0066 && rsp.code == 0x0104 && rsp.end == 0xffff)
                {
                    this.Sensor2State.WearThreshoid = rsp.data / 100;
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoOperation($"发布BBD数据异常,Ex:{ex.Message}");
            }
        }

        //private double GetBBDValue(int value, bool IsZ1)
        //{
        //    double newValue = value;
        //    if (this.produceMotion == null)
        //    {
        //        produceMotion = IoC.Get<ProduceMotion>();
        //    }
        //    if (isFristLoad)
        //    {
        //        CommonPara.Instance.Load();
        //        isFristLoad = false;
        //    }
        //    if (!produceMotion.CutWaterIsOn)
        //    {
        //        if (IsZ1)
        //        {
        //            newValue += CommonPara.Instance.BBDZ1Offset * 100;
        //        }
        //        else
        //        {
        //            newValue += CommonPara.Instance.BBDZ2Offset * 100;
        //        }
        //    }
        //    return newValue;
        //}

        /// <summary>
        /// 报警状态解析
        /// </summary>
        /// <param name="temp">指令</param>
        private void AlarmStateCheck(int temp)
        {
            byte[] alarm_flag = ConvertHex(temp);

            //高8位是Y1
            var y1_wear_break_flag = alarm_flag[1];

            //低8位是Y2
            var y2_wear_break_flag = alarm_flag[0];

            if (y1_wear_break_flag == 0xff)
            {
                this.Sensor1State.State = SensorState.Damaged;
            }
            else if (y1_wear_break_flag == 0xf0)
            {
                this.Sensor1State.State = SensorState.Wear;
            }
            else if (y1_wear_break_flag == 0x0f)
            {
                this.Sensor1State.State = SensorState.Damaged;
            }
            else
            {
                this.Sensor1State.State = SensorState.Intact;
            }

            //LogService.LogDebugInfo($"PC收到BBD破刀信息：{(true ? "Z1" : "Z2")} 状态：{this.Sensor1State.State}！");

            //this.ShowAlarmAsync(true, this.Sensor1State.State);
            if (y2_wear_break_flag == 0xff)
            {
                this.Sensor2State.State = SensorState.Damaged;
            }
            else if (y2_wear_break_flag == 0xf0)
            {
                this.Sensor2State.State = SensorState.Wear;
            }
            else if (y2_wear_break_flag == 0x0f)
            {
                this.Sensor2State.State = SensorState.Damaged;
            }
            else
            {
                this.Sensor2State.State = SensorState.Intact;
            }

            //LogService.LogDebugInfo($"PC收到BBD破刀信息：{(false ? "Z1" : "Z2")} 状态：{this.Sensor1State.State}！");
        }

        /// <summary>
        /// 将int转换为字节数组
        /// </summary>
        /// <param name="vel">int值</param>
        /// <returns>byte数组</returns>
        private byte[] ConvertHex(int vel)
        {
            int velocity = vel;
            byte[] hex = new byte[2];
            hex[0] = (byte)(velocity & 0xff);

            //先右移再与操作
            hex[1] = (byte)((velocity >> 8) & 0xff);
            return hex;
        }

        /// <summary>
        /// 报警处理中
        /// </summary>
        private bool _isAlarm = false;

        /// <summary>
        /// 缓存上一次状态
        /// </summary>
        private Dictionary<bool, SensorState> _lastSensorState = new Dictionary<bool, SensorState>();

        /// <summary>
        /// 异步报警
        /// </summary>
        /// <param name="isSensor1">y1/y2传感器</param>
        /// <param name="sensorState">传感器状态</param>
        [Obsolete]
        private async void ShowAlarmAsync(bool isSensor1, SensorState sensorState)
        {
            if (sensorState == SensorState.Intact)
            {
                return;
            }

            if (this._isAlarm)
            {
                return;
            }

            this._isAlarm = true;
            await TaskHelper.TaskRunWithoutToken("ShowAlarmAsync",() =>
            {
                try
                {
                    if (!this._lastSensorState.ContainsKey(isSensor1) || this._lastSensorState[isSensor1] != sensorState)
                    {
                        this._lastSensorState[isSensor1] = sensorState;

                        //TODO:显示报警
                        LogService.LogDebugInfo($"PC收到BBD破刀信息：{(isSensor1 ? "Z1" : "Z2")} 状态：{sensorState}！");
                    }

                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    this._isAlarm = false;
                }

            });

        }

        private bool _isY1BBD = true;

        /// <summary>
        /// 光亮值读取任务
        /// </summary>
        /// <param name="z1BBDWork">y1启用</param>
        /// <param name="z2BBDWork">y2启用</param>
        private void AutoReadLightVTask(bool z1BBDWork, bool z2BBDWork)
        {
            int count = 0;
            while (!this._lightReadCancellationTk.Token.IsCancellationRequested)
            {

                try
                {
                    //发送访问指令
                    if (z1BBDWork && _isY1BBD)
                    {
                        this.ReadSensorThreshold(_isY1BBD);
                    }

                    if (z2BBDWork && !_isY1BBD)
                    {
                        this.ReadSensorThreshold(_isY1BBD);
                    }

                    this._isY1BBD = !this._isY1BBD;
                    if (count >= 20)
                    {
                        this._boardManager.GetAlarmState();
                        count = 0;
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }

                //if (this._model == WorkModel.Enable)
                //{
                //    Thread.Sleep(300);
                //}
                //else
                //{
                //    Thread.Sleep(200);
                //}

                count++;
            }
        }

        /// <summary>
        /// 刀架状态变化事件通知
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_34))
            {
                //z1刀架打开
                bool isZ1Knife = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_34;
                bool isZ2Knife = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_36;

                SendKnifeSignal(isZ1Knife, isZ2Knife);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_35))
            {
                //Z1刀架关闭
                bool isZ1Knife = !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_35;
                bool isZ2Knife = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_36;

                SendKnifeSignal(isZ1Knife, isZ2Knife);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_36))
            {
                //z2刀架打开
                bool isZ1Knife = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_34;
                bool isZ2Knife = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_36;

                SendKnifeSignal(isZ1Knife, isZ2Knife);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_37))
            {
                //Z2刀架关闭
                bool isZ1Knife = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_34;
                bool isZ2Knife = !OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_37;

                SendKnifeSignal(isZ1Knife, isZ2Knife);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80))
            {
                //Z1Balde打开
                bool isZ1SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84;
                bool isZ2SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92;

                SendSprayState(isZ1SprayOn, isZ2SprayOn);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_81))
            {
                bool isZ1SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84;
                bool isZ2SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92;

                SendSprayState(isZ1SprayOn, isZ2SprayOn);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82))
            {
                //Z1Balde打开
                bool isZ1SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84;
                bool isZ2SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92;

                SendSprayState(isZ1SprayOn, isZ2SprayOn);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_83))
            {
                //Z1Balde打开
                bool isZ1SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84;
                bool isZ2SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92;

                SendSprayState(isZ1SprayOn, isZ2SprayOn);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84))
            {
                //Z1Balde打开
                bool isZ1SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84;
                bool isZ2SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92;

                SendSprayState(isZ1SprayOn, isZ2SprayOn);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_85))
            {
                //Z1Balde打开
                bool isZ1SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84;
                bool isZ2SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92;

                SendSprayState(isZ1SprayOn, isZ2SprayOn);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88))
            {
                //Z1Balde打开
                bool isZ1SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84;
                bool isZ2SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92;

                SendSprayState(isZ1SprayOn, isZ2SprayOn);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_89))
            {
                //Z1Balde打开
                bool isZ1SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84;
                bool isZ2SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92;

                SendSprayState(isZ1SprayOn, isZ2SprayOn);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90))
            {
                //Z1Balde打开
                bool isZ1SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84;
                bool isZ2SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92;

                SendSprayState(isZ1SprayOn, isZ2SprayOn);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_91))
            {
                //Z1Balde打开
                bool isZ1SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84;
                bool isZ2SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92;

                SendSprayState(isZ1SprayOn, isZ2SprayOn);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92))
            {
                //Z1Balde打开
                bool isZ1SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84;
                bool isZ2SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92;

                SendSprayState(isZ1SprayOn, isZ2SprayOn);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_93))
            {
                //Z1Balde打开
                bool isZ1SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_80 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_82 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_84;
                bool isZ2SprayOn = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_88 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_90 || OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_92;

                SendSprayState(isZ1SprayOn, isZ2SprayOn);
            }
        }

        private void InitialKnifeStatus()
        {
            try
            {
                //z1刀架打开
                bool isZ1Knife = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_34;
                bool isZ2Knife = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_36;

                SendKnifeSignal(isZ1Knife, isZ2Knife);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 发送刀片状态 增加异常捕获 防止影响状态刷新，同时此步骤异步处理，避免影响信号量步骤
        /// </summary>
        /// <param name="isZ1Knife"></param>
        /// <param name="isZ2Knife"></param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        private void SendKnifeSignal(bool isZ1Knife, bool isZ2Knife)
        {
            if (_isZ1Knife == isZ1Knife && _isZ2Knife == isZ2Knife)
            {
                return;
            }
            else
            {
                _isZ1Knife = isZ1Knife;
                _isZ2Knife = isZ2Knife;
            }

            Task.Run(() =>
            {
                try
                {
                    if (_boardManager != null)
                    {
                        _boardManager.SendPLC_Sign(isZ1Knife, isZ2Knife);
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            });
        }

        /// <summary>
        /// 发送主轴转速
        /// </summary>
        /// <param name="z1SpindleRPM">Z1主轴转速</param>
        /// <param name="z2SpindleRPM">Z2主轴转速</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void SendSpindleRPM(ushort z1SpindleRPM, ushort z2SpindleRPM)
        {
            if (_z1SpindleRPM == z1SpindleRPM && _z2SpindleRPM == z2SpindleRPM)
            {
                return;
            }
            else
            {
                _z1SpindleRPM = z1SpindleRPM;
                _z2SpindleRPM = z2SpindleRPM;
            }

            try
            {
                if (_boardManager != null)
                {
                    _boardManager.SendRotateSpeed(z1SpindleRPM, z2SpindleRPM);
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 发送主轴水状态
        /// </summary>
        /// <param name="isZ1SprayOn">Z1主轴水状态</param>
        /// <param name="isZ2SprayOn">Z2主轴水状态</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void SendSprayState(bool isZ1SprayOn, bool isZ2SprayOn)
        {
            if (_isZ1SprayOn == isZ1SprayOn && _isZ2SprayOn == isZ2SprayOn)
            {
                return;
            }
            else
            {
                _isZ1SprayOn = isZ1SprayOn;
                _isZ2SprayOn = isZ2SprayOn;
            }

            Task.Run(() =>
            {
                try
                {
                    if (_boardManager != null)
                    {
                        _boardManager.SendSprayState(isZ1SprayOn, isZ2SprayOn);
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            });
        }

        /// <summary>
        /// 发送主轴开关状态
        /// </summary>
        /// <param name="isZ1SpindleOn">Z1主轴开关状态</param>
        /// <param name="isZ2SpindleOn">Z2主轴开关状态</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void SendCutState(bool isZ1SpindleOn, bool isZ2SpindleOn)
        {
            if (_isZ1SpindleOn == isZ1SpindleOn && _isZ2SpindleOn == isZ2SpindleOn)
            {
                return;
            }
            else
            {
                _isZ1SpindleOn = isZ1SpindleOn;
                _isZ2SpindleOn = isZ2SpindleOn;
            }

            Task.Run(() =>
            {
                try
                {
                    if (_boardManager != null)
                    {
                        _boardManager.SendCutState(isZ1SpindleOn, isZ2SpindleOn);
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            });
        }

        #endregion

        /// <summary>
        /// 析构函数
        /// </summary>
        ~Sodron_BBDDevice()
        {
            this._cancellationTokenSource?.Cancel();

            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
        }
    }

    #region Other

    /// <summary>
    /// 通讯指令解析
    /// </summary>
    public class ClientCmdCode
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="functionCode">指令类型</param>
        public ClientCmdCode(FunctionCode functionCode)
        {
            this.functionCode = functionCode;
            data2Code[0] = 0xFF;
            data2Code[1] = 0xFF;
        }

        private byte[] serialCodeY1 = new byte[2] { 0x00, 0x55 };
        private byte[] serialCodeY2 = new byte[2] { 0x00, 0x99 };
        private byte idCode = 0x01;
        private FunctionCode functionCode;
        private byte[] data1Code = new byte[2];
        private byte[] data2Code = new byte[2];

        /// <summary>
        /// 获取指令码
        /// </summary>
        /// <param name="isY1BBD">true: Y1 false:Y2</param>
        /// <returns>指令码</returns>
        public byte[] GetAllCode(bool isY1BBD)
        {
            // byte[] all = new byte[8];
            List<byte> btes = new List<byte>();
            if (isY1BBD)
            {
                btes.Add(serialCodeY1[0]);
                btes.Add(serialCodeY1[1]);
            }
            else
            {
                btes.Add(serialCodeY2[0]);
                btes.Add(serialCodeY2[1]);
            }

            btes.Add(idCode);
            btes.Add((byte)functionCode);
            btes.Add(data1Code[0]);
            btes.Add(data1Code[1]);
            btes.Add(data2Code[0]);
            btes.Add(data2Code[1]);
            return btes.ToArray();
        }
    }

    /// <summary>
    /// 传感器状态
    /// </summary>
    public class SensorStatus : INotifyPropertyChanged
    {

        private int sensorValue = 0;

        /// <summary>
        /// 感光量
        /// </summary>
        public int SensorValue { get { return this.sensorValue; } 
            set { 
                this.sensorValue = value;
                CimReport.Instance.SVIDPropertyReport(this, nameof(SensorValue));
            } }

        private SensorState state = SensorState.Intact;

        /// <summary>
        /// 检测状态
        /// </summary>
        public SensorState State
        {
            get
            {
                return this.state;
            }

            set
            {
                this.state = value;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(State)));
            }
        }

        private int wearThreshoid = 50;

        /// <summary>
        /// 磨损阈值
        /// </summary>
        public int WearThreshoid
        {
            get
            {
                return this.wearThreshoid;
            }

            set
            {
                this.wearThreshoid = value;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(WearThreshoid)));
            }
        }

        /// <summary>
        /// 属性通知
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
    }

    /// <summary>
    /// 指令类型
    /// </summary>
    public enum FunctionCode : byte
    {
        /// <summary>
        /// 感光量
        /// </summary>
        SensorValue = 0x01,

        /// <summary>
        /// 报警值
        /// </summary>
        SensorAlarm = 0x02,

        /// <summary>
        /// 自动示教
        /// </summary>
        AutoTeach = 0x03,

        /// <summary>
        /// 设定磨损阈值
        /// </summary>
        SetWearThreshold = 0x04,
        /// <summary>
        /// 读取磨损阈值
        /// </summary>
        GetWearThreshold = 0x05,
        /// <summary>
        /// 自锁模式报警复位
        /// </summary>
        AlarmReset = 0x06,

        /// <summary>
        /// 切换工作模式
        /// </summary>
        StateSwitch = 0x07,

        /// <summary>
        /// 切换输出模式
        /// </summary>
        SwitchOutputModel = 0x08,

        /// <summary>
        /// 读取感光量
        /// </summary>
        GetThreshoid = 0x09,

        /// <summary>
        /// 读取工作模式
        /// </summary>
        GetWorkModel = 0x0b,

        /// <summary>
        /// 读取输出模式
        /// </summary>
        GetOutputModel = 0x0c,
    }

    /// <summary>
    /// 工作模式
    /// </summary>
    public enum WorkModel : int
    {
        /// <summary>
        /// 低功耗
        /// </summary>
        [Description("低功耗模式")]
        Low_Power = 1,

        /// <summary>
        /// 使能模式
        /// </summary>
        [Description("使能模式")]
        Enable = 2,

        /// <summary>
        /// 调试模式
        /// </summary>
        [Description("调试模式")]
        Debug = 3,
    }

    /// <summary>
    /// 输出模式
    /// </summary>
    public enum OutputModel : int
    {
        /// <summary>
        /// 手动复位模式
        /// </summary>
        [Description("自锁模式")]
        ManualReset = 1,

        /// <summary>
        /// 自动复位模式
        /// </summary>
        [Description("自动复位模式")]
        AutoReset = 2,
    }

    #endregion
}
