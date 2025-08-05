using Maxwell.SemiFramework.Models.Helper;
using MwFramework.Device;
using MwFramework.Device.Interface;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.Common;
using MXSDC2023.Device;
using MXSDC2023.Device.BBD;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.ProcessData;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace MXSDC2023.BLL.DeviceOperator
{

    /// <summary>
    /// 设备工厂
    /// </summary>
    public class DeviceManager
    {

        #region Fields
        #region 默认程序速度
        private const double _xSpeed = 200;
        private const double _ySpeed = 120;
        private const double _zSpeed = 5;
        private const double _tSpeed = 30;
        #endregion
        private static DeviceManager _instance;


        private static object _lockLight = new object();
        /// <summary>
        /// 框架硬件对象
        /// </summary>
        private IDeviceManager _frameDevcieManager = null;

        /// <summary>
        /// 轴对象
        /// </summary>
        private Dictionary<AxisName, IAxis> _axisDictionary = new Dictionary<AxisName, IAxis>();

        /// <summary>
        /// BBD光亮值开启中
        /// </summary>
        private bool isBBDLightReading = false;
        #endregion

        #region Propertys

        /// <summary>
        /// 单例对象
        /// </summary>
        public static DeviceManager Instance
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

        /// <summary>
        /// BBD控制器
        /// </summary>
        public Sodron_BBDDevice BBDControler { get; private set; }

        /// <summary>
        /// 低倍相机
        /// </summary>
        public MwCameraExtend Camera_Low { get; private set; }

        /// <summary>
        /// 高倍相机
        /// </summary>
        public MwCameraExtend Camera_Hight { get; private set; }

        /// <summary>
        /// 手动扫码枪
        /// </summary>
        public IBarcodeScanner BarcodeScanner { get; private set; }

        /// <summary>
        /// 自动扫码枪
        /// </summary>
        public IBarcodeScanner BarcodeScannerAuto { get; private set; }

        /// <summary>
        /// PLC控制器
        /// </summary>
        public PLCControler PLCControler { get; private set; }

        /// <summary>
        /// 轴移动控制
        /// </summary>
        public SafeAxisMotion AxisMotion { get; private set; }

        /// <summary>
        /// 光源等资源
        /// </summary>
        public GroupService GroupService { get; private set; }

        /// <summary>
        /// 主轴控制
        /// </summary>
        public SpindleControler SpindleControler { get; private set; }

        /// <summary>
        /// 料盒相关控制
        /// </summary>
        public CassetteControl CassetteControl { get; private set; }

        /// <summary>
        /// 直光光源控制器
        /// </summary>
        public Dictionary<MwLight, MwLamp> LightMap { get; set; } = new Dictionary<MwLight, MwLamp>();

        /// <summary>
        /// 斜光光源控制器
        /// </summary>
        //public MwLamp ObliqueControllor { get; set; }

        #endregion

        #region Initialize Function
        private DeviceManager()
        {
            this.BBDControler = new Sodron_BBDDevice();
            this.PLCControler = new PLCControler();
            this._frameDevcieManager = IoC.Get<IDeviceManager>();
            this.AxisMotion = IoC.Get<SafeAxisMotion>();
            GroupService = IoC.Get<IGroupService>() as GroupService;
            SpindleControler = IoC.Get<SpindleControler>();
            CassetteControl = IoC.Get<CassetteControl>();
        }
        #endregion

        #region Public Function

        /// <summary>
        ///  开启光亮值读取
        /// </summary>
        /// <param name="z1BBDWork">z1传感器启用</param>
        /// <param name="z2BBDWork">z2传感器启用</param>
        public void StartLightRead(bool z1BBDWork, bool z2BBDWork)
        {
            if (isBBDLightReading)
            {
                LogService.LogShowString("BBD光亮值读取任务开启中,请稍后操作");
                return;
            }

            isBBDLightReading = true;
            Task.Factory.StartNew(() =>
            {
                BBDControler.StopLightRead();
                BBDControler.StartLightRead(z1BBDWork, z2BBDWork);
                isBBDLightReading = false;
            });
        }

        /// <summary>
        /// 获取相机群组硬件
        /// </summary>
        /// <param name="lowCamra">低/高相机</param>
        /// <returns>对应相机群组</returns>
        public HardwareDevice GetLowHighDeviceGroup(bool lowCamra)
        {
            HardwareDevice res = null;
            if (lowCamra)
            {
                res = GroupService.Devices.Find(r => r.Camera.Id == Camera_Low.Id);
            }
            else
            {
                res = GroupService.Devices.Find(r => r.Camera.Id == Camera_Hight.Id);
            }

            return res;
        }

        /// <summary>
        /// 设置运行速度
        /// </summary>
        public void SetRunSpeed()
        {
            AxisMotion.SetSpeed(GetAxisByName(AxisName.Axis_X), _xSpeed);
            AxisMotion.SetSpeed(GetAxisByName(AxisName.Axis_Y_1), _ySpeed);
            AxisMotion.SetSpeed(GetAxisByName(AxisName.Axis_Y_2), _ySpeed);
            AxisMotion.SetSpeed(GetAxisByName(AxisName.Axis_Theta), _tSpeed);
            AxisMotion.SetSpeed(GetAxisByName(AxisName.Axis_Z_1), _zSpeed);
            AxisMotion.SetSpeed(GetAxisByName(AxisName.Axis_Z_2), _zSpeed);
        }

        /// <summary>
        /// 设定相机曝光
        /// </summary>
        /// <param name="camera">相机</param>
        /// <param name="exposure">曝光值</param>
        /// <returns>是否设定成功</returns>
        public bool SetExposureTime(MwCamera camera ,double exposure)
        {
            double exposureTime = 0;
            var res = camera.GetExposureTime(ref exposureTime);
            if (res != DriverLibResult.DriverLibDeviceError && exposure != exposureTime)
            {
                res = camera.SetExposureTime(exposure);
                Thread.Sleep(100);
            }

            return res != DriverLibResult.DriverLibDeviceError;
        }

        /// <summary>
        /// 设定相机增益值
        /// </summary>
        /// <param name="camera">相机</param>
        /// <param name="gain">增益</param>
        /// <returns>是否设定成功</returns>
        public bool SetGain(MwCamera camera, double gain)
        {
            double oldGain = 0;
            var res = camera.GetGain(ref oldGain);
            if (res != DriverLibResult.DriverLibDeviceError && gain != oldGain)
            {
                res = camera.SetGain(gain);
                Thread.Sleep(100);
            }

            return res != DriverLibResult.DriverLibDeviceError;
        }

        /// <summary>
        /// 开启光源
        /// </summary>
        /// <param name="mwLight">光源列表</param>
        public void TurnOnLight(params MwLight[] mwLight)
        {
            foreach (MwLight lamp in mwLight)
            {
                lock (_lockLight)
                {
                    RetryLight(lamp, () =>
                    {
                        lamp.IsTurnOff = false;
                        return true;
                    });
                }
            }
        }

        /// <summary>
        /// 关闭光源
        /// </summary>
        /// <param name="mwLight">光源列表</param>
        public void TurnOffLight(params MwLight[] mwLight)
        {
            foreach (MwLight lamp in mwLight)
            {
                lock (_lockLight)
                {
                    RetryLight(lamp, () =>
                    {
                        lamp.IsTurnOff = true;
                        return true;
                    });
                }
            }
        }

        /// <summary>
        /// 设定光源亮度
        /// </summary>
        /// <param name="mwLight">光源</param>
        /// <param name="intensity">亮度</param>
        public void SetLightIntensity(MwLight mwLight, int intensity)
        {
            lock (_lockLight)
            {
                bool setResult = RetryLight(mwLight, () =>
                {
                    mwLight.IsTurnOff = false;
                    return mwLight.SetIntensity(intensity);
                });

                if (!setResult)
                {
                    throw new Exception($"光源{mwLight.Name}设置光强{intensity}异常");
                }
            }
        }

        public bool SetSemiLightIntensity(MwLight mwLight, int intensity)
        {
            lock (_lockLight)
            {
                bool setResult = RetryLight(mwLight, () =>
                {
                    mwLight.IsTurnOff = false;
                    return mwLight.SetIntensity(intensity);
                });
                return setResult;
            }
        }

        public bool RetryLight(MwLight mwLight, Func<bool> action)
        {
            return RetryOperate(() =>
            {
                return action.Invoke();
            }, 3,
                () =>
                {
                    Thread.Sleep(50);
                    if (LightMap != null && LightMap.ContainsKey(mwLight))
                    {
                        LightMap[mwLight].Close();
                        Thread.Sleep(50);
                        LightMap[mwLight].Open();
                        LogService.LogDebugInfo($"光源{mwLight.Name}关闭重连");
                    }
                    Thread.Sleep(50);
                    LogService.LogDebugInfo($"光源{mwLight.Name}重试");
                });
        }

        /// <summary>
        /// 重试机制
        /// </summary>
        /// <param name="action"></param>
        /// <param name="retryCount"></param>
        /// <returns></returns>
        public bool RetryOperate(Func<bool> action, int retryCount, Action restartAction = null)
        {
            for (int i = 0; i < retryCount; i++)
            {
                var res = false;
                try
                {
                    res = action();
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex, false);
                    res = false;
                }
                if (res)
                {
                    return true;
                }
                restartAction?.Invoke();

            }
            return false;
        }

        /// <summary>
        /// 检查轴是否可用
        /// </summary>
        /// <param name="axisName">待检查轴列表</param>
        /// <returns>
        /// true : 检查完成，处于可用状态
        /// <br/>
        /// false: 有部分轴处于不可用状态
        /// </returns>
        public bool AxisCheck(params AxisName[] axisName)
        {
            foreach (var item in axisName)
            {
                if (!_axisDictionary[item].State.Servo)
                {
                    LogService.LogShowString($"{item}轴未上使能！");
                    return false;
                }
                if (!_axisDictionary[item].State.AlreadyHome)
                {
                    LogService.LogShowString($"{item}轴未回零！");
                    return false;
                }
                if (!_axisDictionary[item].State.CanMove)
                {
                    LogService.LogShowString($"{item}轴正在移动，请稍后！");
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 开启相机抓流
        /// </summary>
        /// <param name="isLowCam">true: 低倍相机 false: 高倍相机</param>
        public void StartGarbbing(bool isLowCam, bool isManual)
        {
            DriverLibResult driverLibResult = DriverLibResult.DriverLibNoError;
            MwCamera camera = Camera_Low.Camera;
            Models.EAlarmType manualAlarmType = Models.EAlarmType.LowCamErrorManualHandle;
            Models.EAlarmType autoAlarmType = Models.EAlarmType.LowCameraErrorAutoHandle;

            bool isStartGrabOp = true;

            if (isLowCam)
            {
                if (Camera_Hight.Camera.IsGrabbing)
                {
                    driverLibResult = Camera_Hight.Camera.StopGrabbing();

                    camera = Camera_Hight.Camera;

                    manualAlarmType = Models.EAlarmType.HighCamErrorManualHandle;
                    autoAlarmType = Models.EAlarmType.HighCameraErrorAutoHandle;

                    isStartGrabOp = false;
                }

                if (!Camera_Low.Camera.IsGrabbing)
                {
                    driverLibResult = Camera_Low.Camera.StartGrabbing();

                    camera = Camera_Low.Camera;

                    manualAlarmType = Models.EAlarmType.LowCamErrorManualHandle;
                    autoAlarmType = Models.EAlarmType.LowCameraErrorAutoHandle;

                    isStartGrabOp = true;
                }
            }
            else
            {
                if (Camera_Low.Camera.IsGrabbing)
                {
                    manualAlarmType = Models.EAlarmType.LowCamErrorManualHandle;
                    autoAlarmType = Models.EAlarmType.LowCameraErrorAutoHandle;

                    driverLibResult = Camera_Low.Camera.StopGrabbing();

                    camera = Camera_Low.Camera;

                    isStartGrabOp = false;
                }

                if (!Camera_Hight.Camera.IsGrabbing)
                {
                    manualAlarmType = Models.EAlarmType.HighCamErrorManualHandle;
                    autoAlarmType = Models.EAlarmType.HighCameraErrorAutoHandle;

                    driverLibResult = Camera_Hight.Camera.StartGrabbing();

                    camera = Camera_Hight.Camera;

                    isStartGrabOp = true;
                }
            }

            if (driverLibResult != DriverLibResult.DriverLibNoError && driverLibResult != DriverLibResult.DriverLibDeviceAlreadyGrabbing
                && driverLibResult != DriverLibResult.DriverLibDeviceNotGrabbing)
            {
                if (isManual)
                {
                    AlarmManager.Instance.ShowAlarm(manualAlarmType, out _);
                }
                else
                {
                    HandleResult handleResult = AlarmManager.Instance.ShowAlarm(autoAlarmType, out _);

                    if (handleResult == HandleResult.Stop)
                    {
                        throw new ProcessCanceledException((int)autoAlarmType);
                    }
                }
            }
        }

        /// <summary>
        /// 初始化硬件对象
        /// </summary>
        public void InitializeDevcie()
        {
            IDeviceList dlist = (IDeviceList)_frameDevcieManager;
            this.Camera_Low = new MwCameraExtend(dlist.GetDevice<MwCamera>("粗定位相机"), "粗定位相机", "Low_CCD");
            this.Camera_Hight = new MwCameraExtend(dlist.GetDevice<MwCamera>("精定位相机1"), "精定位相机1", "High_CCD1");
            Camera_Low.Camera.CameraLostConnect += Camera_CameraLostConnect;
            this.BarcodeScanner = dlist.GetDevice<IBarcodeScanner>("BarcodeScanner");
            this.BarcodeScannerAuto = dlist.GetDevice<IBarcodeScanner>("BarcodeScannerAuto");
            var car = dlist.GetDevice<MwCard>("card1");

#if SDC_1D
            var axisNum = 16;
#else
            var axisNum = 15;
#endif

            //添加轴
            for (int i = 0; i < axisNum; i++)
            {
                var axis = car.Axises.Find(r => r.AxisPO.ID == i.ToString());
                if (axis != null)
                {
                    if (!this._axisDictionary.ContainsKey((AxisName)i))
                    {
                        this._axisDictionary.Add((AxisName)i,axis);
                    }
                    else
                    {
                        this._axisDictionary[(AxisName)i] = axis;
                    }
                }
                else
                {
                    throw new NullReferenceException($"card1 查询ID={i}轴对象不存在！");
                }
            }

            //初始化相机参数
            if (Camera_Low.Camera != null)
            {
                Camera_Low.Camera.SetExposureTime(600);
                Camera_Low.Camera.SetGain(1);
                //触发关、设置为Line1
                Camera_Low.Camera.SetTriggerSource(CameraTriggerSource.Hardware);
                Camera_Low.Camera.SetTriggerMode(CameraTriggerMode.Off);
            }

            if (Camera_Hight.Camera != null)
            {
                Camera_Hight.Camera.SetExposureTime(600);
                Camera_Hight.Camera.SetGain(1);

                Camera_Hight.Camera.SetTriggerSource(CameraTriggerSource.Hardware);
                Camera_Hight.Camera.SetTriggerMode(CameraTriggerMode.Off);
            }

            SpindleControler.Initialize();
            SpindleControler.AttachStatusMonitor();

            CassetteControl.Initialize();
            CassetteControl.AttachStatusMonitor();
            GroupService.Load();


            bool isSpindleZ1Moving = SpindleControler.IsSpindleZ1Moving;
            bool isSpindleZ2Moving = SpindleControler.IsSpindleZ2Moving;

            this.BBDControler.SendCutState(isSpindleZ1Moving, isSpindleZ2Moving);

            ushort z1SpindleRPM = (ushort)SpindleControler.Z1SpindleRPM;
            ushort z2SpindleRPM = (ushort)SpindleControler.Z2SpindleRPM;

            this.BBDControler.SendSpindleRPM(z1SpindleRPM, z2SpindleRPM);

            SpindleControler.PropertyChanged -= SpindleControler_PropertyChanged;
            SpindleControler.PropertyChanged += SpindleControler_PropertyChanged;
        }

        private void Camera_CameraLostConnect()
        {
            LogService.LogDebugInfo("相机掉线");
            TaskHelper.TaskRunWithoutToken("相机重连", () =>
            {
                DeviceExtensionHelper.Instance.CameraReconnet(SDCManager.Instance.DeviceManager.Camera_Low.Camera);
            });
        }

        /// <summary>
        /// 粗相机断线重连
        /// </summary>
        public void LowCameraReConnect()
        {
            try
            {
                //LogService.LogShowString(string.Empty);
                DriverLibResult res = DriverLibResult.DriverLibNoError;
                //if (this.Camera_Low.Camera.IsOpen)
                //{
                //    res = this.Camera_Low.Camera.Close();
                //    if (res != DriverLibResult.DriverLibNoError)
                //    {
                //        LogService.LogShowString($"Camera_Low Close 异常，ErrorCode:{res.ToString()}");
                //        return;
                //    }
                //    Thread.Sleep(200);
                //}
                res = this.Camera_Low.Camera.ReOpen();
                if (res != DriverLibResult.DriverLibNoError)
                {
                    LogService.LogShowString($"Camera_Low Close 异常，ErrorCode:{res.ToString()}");
                    return;
                }
                else
                {
                    LogService.LogShowString("Camera_Low 相机初始化成功！");
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 精相机断线重连
        /// </summary>
        public void HighCameraReConnect()
        {
            try
            {
                //LogService.LogShowString(string.Empty);
                DriverLibResult res = DriverLibResult.DriverLibNoError;
                //if (this.Camera_Hight.Camera.IsOpen)
                //{
                //    res = this.Camera_Hight.Camera.Close();
                //    if (res != DriverLibResult.DriverLibNoError)
                //    {
                //        LogService.LogShowString($"Camera_High1 Close 异常，ErrorCode:{res.ToString()}");
                //        return;
                //    }
                //    Thread.Sleep(200);
                //}
                res = this.Camera_Hight.Camera.ReOpen();
                if (res != DriverLibResult.DriverLibNoError)
                {
                    LogService.LogShowString($"Camera_High1 Close 异常，ErrorCode:{res.ToString()}");
                    return;
                }
                else
                {
                    LogService.LogShowString("Camera_High1 机初始化成功！");
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 获取轴对象
        /// </summary>
        /// <param name="axisType">轴类型</param>
        /// <returns>对应轴对象</returns>
        public IAxis GetAxisByName(AxisName axisType)
        {
            if(this._axisDictionary.ContainsKey(axisType))
            {
                return this._axisDictionary[axisType];
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 获取相机图像
        /// </summary>
        /// <param name="lowOrHighCam">true:低倍相机 false:高倍相机</param>
        /// <returns>相机图像</returns>
        public CameraData GetCameraData(bool lowOrHighCam)
        {
            var camera = lowOrHighCam ? Camera_Low.Camera : Camera_Hight.Camera;
            CameraData img = null;
            int count = 0;
            while (img is null)
            {
                if (!camera.IsGrabbing)
                {
                    camera.StartGrabbing();
                }

                img = camera.SnapImage();

                if (img is null)
                {
                    if (lowOrHighCam)
                    {
                        LowCameraReConnect();
                    }
                    else
                    {
                        HighCameraReConnect();
                    }
                    Thread.Sleep(100);
                    if (!camera.IsGrabbing)
                    {
                        DriverLibResult driverLibResult = camera.StartGrabbing();

                        if (driverLibResult != DriverLibResult.DriverLibNoError && driverLibResult != DriverLibResult.DriverLibDeviceAlreadyGrabbing)
                        {
                            return null;
                        }

                        Thread.Sleep(100);
                    }
                }
                count++;
                if (count > 5)
                {
                    return null;
                }
                Thread.Sleep(100);
            }
            return img;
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
                _instance = new DeviceManager();
            }
        }

        /// <summary>
        /// 主轴状态变化事件
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件</param>
        private void SpindleControler_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(SpindleControler.Z1SpindleRPM))
            {
                ushort z1SpindleRPM = (ushort)SpindleControler.Z1SpindleRPM;

                this.BBDControler.Z1SpindleRPMQueue.Enqueue(z1SpindleRPM);
            }
            else if (e.PropertyName == nameof(SpindleControler.Z2SpindleRPM))
            {
                ushort z2SpindleRPM = (ushort)SpindleControler.Z2SpindleRPM;

                this.BBDControler.Z2SpindleRPMQueue.Enqueue(z2SpindleRPM);
            }
            else if (e.PropertyName == nameof(SpindleControler.IsSpindleZ1Moving))
            {
                bool isSpindleZ1Moving = SpindleControler.IsSpindleZ1Moving;
                bool isSpindleZ2Moving = SpindleControler.IsSpindleZ2Moving;

                this.BBDControler.SendCutState(isSpindleZ1Moving, isSpindleZ2Moving);
            }
            else if (e.PropertyName == nameof(SpindleControler.IsSpindleZ2Moving))
            {
                bool isSpindleZ1Moving = SpindleControler.IsSpindleZ1Moving;
                bool isSpindleZ2Moving = SpindleControler.IsSpindleZ2Moving;

                this.BBDControler.SendCutState(isSpindleZ1Moving, isSpindleZ2Moving);
            }
        }

        #endregion

        #region Destruct Function

        /// <summary>
        /// destruct function
        /// </summary>
        ~DeviceManager()
        {
            SpindleControler.DeteachStatusMonitor();
            CassetteControl.DetachStatusMonitor();
        }

        #endregion
    }

    /// <summary>
    /// SDC轴名称
    /// </summary>
    public enum AxisName : int
    {
        /// <summary>
        /// 料盒升降轴
        /// </summary>
        Axis_Cassette = 0,
        /// <summary>
        /// 导轨轴
        /// </summary>
        Axis_Rail,
        /// <summary>
        /// 上料Z轴
        /// </summary>
        Axis_Load_Z,
        /// <summary>
        /// 搬运X轴
        /// </summary>
        Axis_Transport_X,
        /// <summary>
        /// 搬运Z轴
        /// </summary>
        Axis_Transport_Z,
        /// <summary>
        /// 主轴1 
        /// </summary>
        Axis_Main_1,
        /// <summary>
        /// 主轴2
        /// </summary>
        Axis_Main_2,
        /// <summary>
        /// Theta轴
        /// </summary>
        Axis_Theta,
        /// <summary>
        /// X轴
        /// </summary>
        Axis_X,
        /// <summary>
        /// Y1轴
        /// </summary>
        Axis_Y_1,
        /// <summary>
        /// Y2轴
        /// </summary>
        Axis_Y_2,
        /// <summary>
        /// Z1轴
        /// </summary>
        Axis_Z_1,
        /// <summary>
        /// Z2轴
        /// </summary>
        Axis_Z_2,
        /// <summary>
        /// 清洗旋转轴
        /// </summary>
        Axis_Cleaning_Turn,
        /// <summary>
        /// 清洗摆臂轴
        /// </summary>
        Axis_Cleaning_Cover,

#if SDC_1D

        /// <summary>
        /// 取料手臂轴
        /// </summary>
        Axis_Reclaiming_X,
#endif
    }
}
