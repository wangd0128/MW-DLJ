using MaxwellFramework.Core.Common;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.TargetKerf;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.ProcessData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace MXSDC2023.BLL.Process.Align
{
    /// <summary>
    /// 曝光增益设定
    /// </summary>
    public class VisionSetAction : ActionBase<VisionSetActionInput, object>
    {
        /// <summary>
        /// 名称
        /// </summary>
        public override string Name { get; } = "相机光源设定";

        public bool IsManual { get; set; } = false;

        private bool _isAlign = false;

        /// <summary>
        /// initialize function
        /// </summary>
        /// <param name="isAlign">true:对位过程 false:刀痕/镭痕检测</param>
        public VisionSetAction(bool isAlign)
        {
            _isAlign = isAlign;
        }

        /// <summary>
        /// 设定曝光增益、光源亮度
        /// </summary>
        protected override void Run()
        {
            try
            {
                MwCamera camera = null;
                List<MwLight> lights = null;
                if (InputData.LowOrHighCam)
                {
                    camera = DeviceManager.Camera_Low.Camera;
                    lights = DeviceManager.GroupService.LowCameraLights;
                }
                else
                {
                    camera = DeviceManager.Camera_Hight.Camera;
                    lights = DeviceManager.GroupService.HighCameraLights;
                }

                if (this.SetExposure(camera))
                {
                    if (this.SetGain(camera))
                    {
                        SetLightValue(lights);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 设定曝光
        /// </summary>
        /// <param name="camera">相机</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        /// <exception cref="ProcessCanceledException">曝光设置失败</exception>
        private bool SetExposure(MwCamera camera)
        {
            while (true)
            {
                double exposureTime = 0;
                DriverLibResult d_ret = camera.GetExposureTime(ref exposureTime);

                if (d_ret == DriverLibResult.DriverLibNoError)
                {
                    if (exposureTime != InputData.Exposure)
                    {
                        d_ret = camera.SetExposureTime(InputData.Exposure);
                    }
                }

                if (d_ret != DriverLibResult.DriverLibNoError)
                {
                    if (IsManual)
                    {
                        LogService.LogShowString("相机曝光参数设置失败");

                        return false;
                    }
                    else
                    {
                        EAlarmType alarmType = EAlarmType.AlignSetExposureFail;

                        if (_isAlign)
                        {
                            alarmType = EAlarmType.AlignSetExposureFail;
                        }
                        else
                        {
                            alarmType = EAlarmType.KerfSetExposureFail;
                        }

                        LogService.LogInfoProcess($"ERRSET,A{(int)alarmType:d4},相机曝光参数设置失败");
                        HandleResult ret = AlarmManager.ShowAlarm(alarmType, out long spanTime);
                        LogService.LogInfoProcess($"ERR,{spanTime},A{(int)alarmType:d4},相机曝光参数设置失败");
                        LogService.LogInfoProcess($"ERRCLR,A{(int)alarmType:d4}");
                        if (ret == HandleResult.Manual)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Manual");
                            return true;
                        }
                        else if (ret == HandleResult.Retry)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Retry");
                            continue;
                        }
                        else if (ret == HandleResult.Stop)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Cancel");
                            throw new ProcessCanceledException((int)alarmType);
                        }
                        else if (alarmType == EAlarmType.KerfSetExposureFail && ret == HandleResult.Continue)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Continue");
                            return false;
                        }
                        else if (alarmType == EAlarmType.KerfSetExposureFail && ret == HandleResult.Skip)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Skip");
                            return false;
                        }
                    }
                }
                else
                {
                    LogService.LogDebugInfo("相机曝光参数设置成功,曝光:" + InputData.Exposure);
                    return true;
                }
            }
        }

        /// <summary>
        /// 设定增益
        /// </summary>
        /// <param name="camera">相机</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        /// <exception cref="ProcessCanceledException">增益设置失败</exception>
        private bool SetGain(MwCamera camera)
        {
            while (true)
            {
                CheckCancel();
                double currentGain = 0;
                DriverLibResult d_ret = DriverLibResult.DriverLibNoError;
                d_ret = camera.GetGain(ref currentGain);

                if (d_ret == DriverLibResult.DriverLibNoError)
                {
                    if (currentGain != InputData.Gain)
                    {
                        d_ret = camera.SetGain(InputData.Gain);
                    }
                }

                if (d_ret != DriverLibResult.DriverLibNoError)
                {
                    if (IsManual)
                    {
                        LogService.LogShowString("相机增益参数设置失败");
                        return false;
                    }
                    else
                    {
                        EAlarmType alarmType = EAlarmType.AlignSetGainFail;

                        if (_isAlign)
                        {
                            alarmType = EAlarmType.AlignSetGainFail;
                        }
                        else
                        {
                            alarmType = EAlarmType.KerfSetGainFail;
                        }

                        LogService.LogInfoProcess($"ERRSET,A{(int)alarmType:d4},相机增益参数设置失败");
                        HandleResult ret = AlarmManager.ShowAlarm(alarmType, out long spanTime);
                        LogService.LogInfoProcess($"ERR,{spanTime},A{(int)alarmType:d4},相机增益参数设置失败");
                        LogService.LogInfoProcess($"ERRCLR,A{(int)alarmType:d4}");

                        if (ret == HandleResult.Manual)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Manual");
                            return true;
                        }
                        else if (ret == HandleResult.Retry)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Retry");
                            continue;
                        }
                        else if (ret == HandleResult.Stop)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Cancel");
                            LogService.LogDebugInfo("相机增益参数设置失败");
                            throw new ProcessCanceledException((int)alarmType);
                        }
                        else if (alarmType == EAlarmType.KerfSetExposureFail && ret == HandleResult.Continue)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Continue");
                            return false;
                        }
                        else if (alarmType == EAlarmType.KerfSetExposureFail && ret == HandleResult.Skip)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Skip");
                            return false;
                        }
                    }
                }
                else
                {
                    LogService.LogDebugInfo("相机增益参数设置成功,增益:" + InputData.Gain);
                    return true;
                }
            }
        }

        /// <summary>
        /// 设定光源亮度
        /// </summary>
        /// <param name="lights">光源</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        /// <exception cref="ProcessCanceledException">光源打开失败</exception>
        private bool SetLightValue(List<MwLight> lights)
        {
            while (true)
            {
                bool flag = true;
                try
                {
                    DeviceManager.SetLightIntensity(lights[0], InputData.DirLight);
                    DeviceManager.SetLightIntensity(lights[1], InputData.OblLightX);
                    DeviceManager.SetLightIntensity(lights[2], InputData.OblLightY);
                    LogService.LogDebugInfo("相机光源亮度设定成功!");
                }
                catch (Exception ex)
                {
                    LogService.LogDebugInfo("相机光源亮度设定失败:" + ex.Message);
                    flag = false;
                }

                if (!flag)
                {
                    if (IsManual)
                    {
                        LogService.LogDebugInfo("相机光源亮度设定失败");
                        return false;
                    }
                    else
                    {
                        LogService.LogInfoProcess($"ERRSET,A{EAlarmType.SetLightFail:d4},相机光源打开失败");
                        HandleResult ret = AlarmManager.ShowAlarm(EAlarmType.SetLightFail, out long spanTime);
                        LogService.LogInfoProcess($"ERR,{spanTime},A{EAlarmType.SetLightFail:d4},相机光源打开失败");
                        LogService.LogInfoProcess($"ERRCLR,A{EAlarmType.SetLightFail:d4}");
                        if (ret == HandleResult.Manual)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Manual");
                            return true;
                        }
                        else if (ret == HandleResult.Retry)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Retry");
                            continue;
                        }
                        else if (ret == HandleResult.Stop)
                        {
                            LogService.LogInfoProcess($"ERRRCV,{Name},Cancel");
                            throw new ProcessCanceledException((int)EAlarmType.SetLightFail);
                        }
                    }
                }
                else
                {
                    return true;
                }
            }
        }
    }

    /// <summary>
    /// 相机、光源参数
    /// </summary>
    public class VisionSetActionInput
    {
        /// <summary>
        /// true:粗相机;false:精相机
        /// </summary>
        public bool LowOrHighCam { get; set; } = true;

        /// <summary>
        /// 增益
        /// </summary>
        public int Gain { get; set; } = 1;

        /// <summary>
        /// 曝光
        /// </summary>
        public int Exposure { get; set; } = 500;

        /// <summary>
        /// 直光亮度
        /// </summary>
        public int DirLight { get; set; } = 255;

        /// <summary>
        /// 斜光X
        /// </summary>
        public int OblLightX { get; set; } = 255;

        /// <summary>
        /// 斜光Y
        /// </summary>
        public int OblLightY { get; set; } = 255;
    }
}
