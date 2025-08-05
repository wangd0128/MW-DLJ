using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    public class CameraErrorHandleViewModel : Screen, IPage
    {
        #region Properties

        public string Name { get; set; } = "CameraErrorHandle";

        #endregion

        #region Fields

        private AlarmVMContent _alarmVMContent;

        #endregion

        #region Initialize Function

        public CameraErrorHandleViewModel()
        {

        }

        #endregion

        #region Public Function

        /// <summary>
        /// 重启相机
        /// </summary>
        public void ReOpenCameraAction()
        {
            try
            {
                TaskHelper.TaskRunWithoutToken("ReOpenCamera", () =>
                 {
                     if (_alarmVMContent != null)
                     {
                         if (_alarmVMContent.AlarmType == Models.EAlarmType.LowCameraErrorAutoHandle)
                         {
                             LogService.LogShowString("粗定位相机重连中...");

                             Thread.Sleep(5000);

                             DriverLibResult result = SDCManager.Instance.DeviceManager.Camera_Low.Camera.ReOpen();

                             if (result == DriverLibResult.DriverLibDeviceAlreadyOpen || result == DriverLibResult.DriverLibNoError)
                             {
                                 LogService.LogShowString("粗定位相机重连成功");
                             }
                             else
                             {
                                 LogService.LogShowString($"粗定位相机重连失败，ErrorCode: {result}");
                                 return;
                             }
                         }
                         else if (_alarmVMContent.AlarmType == Models.EAlarmType.HighCameraErrorAutoHandle)
                         {
                             LogService.LogShowString("精定位相机重连中...");

                             Thread.Sleep(5000);

                             DriverLibResult result = SDCManager.Instance.DeviceManager.Camera_Hight.Camera.ReOpen();

                             if (result == DriverLibResult.DriverLibDeviceAlreadyOpen || result == DriverLibResult.DriverLibNoError)
                             {
                                 LogService.LogShowString("精定位相机重连成功");
                             }
                             else
                             {
                                 LogService.LogShowString($"精定位相机重连失败，ErrorCode: {result}");
                                 return;
                             }
                         }

                         _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Continue);
                         _alarmVMContent.ManualResetEvent.Set();

                         var processTempData = SDCManager.Instance.ProcessData;

                         Application.Current.Dispatcher.Invoke(() =>
                         {
                             if (processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
                             {
                                 RouterHelper.Jump(RouterHelper.AutoCutStart);
                             }
                             else if (processTempData.OperationType == Models.EnumType.ProcessOpType.AlignVertify ||
                                      processTempData.OperationType == Models.EnumType.ProcessOpType.Align)
                             {
                                 RouterHelper.Jump(RouterHelper.AutoAlignVision, RouterHelper.ManualAlignment, false);
                             }
                             else if (processTempData.OperationType == Models.EnumType.ProcessOpType.Sharpen)
                             {
                                 RouterHelper.Jump(RouterHelper.SharpenStart);
                             }
                             else
                             {
                                 RouterHelper.Jump(RouterHelper.CutStatus);
                             }
                         });
                     }
                 });
            }
            catch(Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 终止全自动
        /// </summary>
        public void AbortFullAutoAction()
        {
            RouterHelper.Jump(RouterHelper.AbortFullAuto, RouterHelper.CameraError);
        }

        /// <summary>
        /// 界面弹出时触发
        /// </summary>
        /// <param name="args">弹出界面时传入信息</param>
        public void BeforePush(params object[] args)
        {
            if (args == null || args.Length == 0)
            {
                LogService.LogDebugInfo("报警信息未传入");
                return;
            }

            AlarmVMContent alarmVMContent = args[0] as AlarmVMContent;

            if (alarmVMContent != null)
            {
                _alarmVMContent = alarmVMContent;
            }
        }

        #endregion
    }
}
