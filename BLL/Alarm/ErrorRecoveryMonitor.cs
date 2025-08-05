using Maxwell.CIM.JsonSocketData;
using MaxWellData;
using MaxwellFramework.Core.Attributes;
using MaxwellFramework.Core.Events;
using MwFramework.AlarmManager;
using MwFramework.Device;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.BLL.Alarm
{
    /// <summary>
    /// 用于监控PLC报警处理
    /// </summary>
    [Singleton]
    public class ErrorRecoveryMonitor
    {

        /// <summary>
        /// 上料异常处理决策
        /// </summary>
        public HandleResult LoadErrorHandleResult { get; private set; }

        /// <summary>
        /// 下料异常处理决策
        /// </summary>
        public HandleResult UnloadErrorHandleResult { get; private set; }

        /// <summary>
        /// 上料异常处理防止重入信号量
        /// </summary>
        public AutoResetEvent LoadErrorAREvent { get; private set; } = new AutoResetEvent(false);

        /// <summary>
        /// 下料异常处理防止重入信号量
        /// </summary>
        public AutoResetEvent UnloadErrorAREvent { get; private set; } = new AutoResetEvent(false);

        private SDC_DATA_Struct_Block _sdcDataStruct;

        /// <summary>
        /// 搬运异常处理中标识
        /// </summary>
        private bool _isTransportErrorHandling = false;

        /// <summary>
        /// 拉料异常处理中标识
        /// </summary>
        private bool _isPushErrorHandling = false;

        /// <summary>
        /// 清洁流程异常处理中标识
        /// </summary>
        private bool _isCleanErrorHandling = false;

        /// <summary>
        /// 上料流程异常处理中标识
        /// </summary>
        private bool _isLoadBeforeErrorHandling = false;

        /// <summary>
        /// 料盒不在位异常处理中标识
        /// </summary>
        private bool _isCassetteErrorHandling = false;

        /// <summary>
        /// UV异常处理中标识
        /// </summary>
        private bool _isUVErrorHandling = false;

        /// <summary>
        /// 料片检查处理中标识
        /// </summary>
        private bool _isWaferInspectHandling = false;

        /// <summary>
        /// 是否是无法重试的PLC报警,报警前读取一次
        /// </summary>
        public bool IsCannotRetryAlarm = false;

        /// <summary>
        /// initialize function
        /// </summary>
        public ErrorRecoveryMonitor()
        {
            _sdcDataStruct = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block;
        }

        /// <summary>
        /// 挂接对于PLC内报警的监控, 切割中的
        /// </summary>
        public void AttachAlarmMonitor()
        {
            _sdcDataStruct.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            _sdcDataStruct.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;

            IoC.Get<IAlarmManager>().AddNotificationAction(AlarmHandle);
        }

        /// <summary>
        /// 挂接对于PLC内报警的监控, 所有流程
        /// </summary>
        public void AttachFullAlarmMonitor()
        {
            IoC.Get<IAlarmManager>().AddNotificationAction(FullAlarmHandle);
        }

        private void FullAlarmHandle(AlarmEvent alarmEvent)
        {
            LogService.LogDebugInfo($"AlarmHandle {alarmEvent.AlarmID} {alarmEvent.IsSolved}");
            IoC.Get<CimService>().Handle(alarmEvent);
            if (alarmEvent.AlarmID == 10384 && alarmEvent.IsSolved)
            {
                //X轴电机干涉或当前操作被禁止
                IAxis axis = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_X);

                try
                {
                    axis?.CancelWait();
                }
                catch
                {

                }
            }

            if (alarmEvent.AlarmID == 10394 && alarmEvent.IsSolved)
            {
                //Y轴电机干涉或当前操作被禁止
                IAxis axis = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);

                try
                {
                    axis?.CancelWait();
                }
                catch
                {

                }
            }

            if ((alarmEvent.AlarmID == 10070 || alarmEvent.AlarmID == 20070 || alarmEvent.AlarmID == 20072 || alarmEvent.AlarmID == 20073) && alarmEvent.IsSolved)
            {
                foreach (var axisName in new AxisName[] { AxisName.Axis_X , AxisName.Axis_Y_1 ,
                    AxisName.Axis_Y_2 , AxisName.Axis_Z_1 , AxisName.Axis_Z_2, AxisName.Axis_Theta })
                {
                    IAxis axis = SDCManager.Instance.DeviceManager.GetAxisByName(axisName);

                    try
                    {
                        axis?.CancelWait();
                    }
                    catch
                    {

                    }
                }
            }
        }


        // 处理方法
        private void AlarmHandle(AlarmEvent alarmEvent)
        {
            if(alarmEvent.AlarmID == 10108 && !alarmEvent.IsSolved)
            {
                //料盒不在位异常
                if (_sdcDataStruct.Alarm_108)
                {
                    HandleCassetteError();
                }
            }
            else if((alarmEvent.AlarmID == 10005 || alarmEvent.AlarmID == 10007 || alarmEvent.AlarmID == 10008 ) && !alarmEvent.IsSolved)
            {
                //UV照射
                if (_sdcDataStruct.Alarm_5 || _sdcDataStruct.Alarm_7 || _sdcDataStruct.Alarm_8)
                {
                    HandleUVError();
                }
            }
        }

        /// <summary>
        /// 拆离对于PLC内报警的监控
        /// </summary>
        public void DetachFullAlarmMonitor()
        {
            IoC.Get<IAlarmManager>().RemoveNotificationAction(FullAlarmHandle);
        }

        /// <summary>
        /// 拆离对于PLC内报警的监控
        /// </summary>
        public void DetachAlarmMonitor()
        {
            _sdcDataStruct.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            IoC.Get<IAlarmManager>().RemoveNotificationAction(AlarmHandle);
        }

        /// <summary>
        /// PLC报警监控事件
        /// </summary>
        /// <param name="sender">事件源</param>
        /// <param name="e">事件</param>
        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            switch(e.PropertyName)
            {
                case nameof(_sdcDataStruct.TL_217):
                    //搬运流程异常
                    if (_sdcDataStruct.TL_217)
                    {
                        IsCannotRetryAlarm = SDCManager.Instance.DeviceManager.PLCControler.IsUpperCannotRetryAlarm() || SDCManager.Instance.DeviceManager.PLCControler.IsLowerCannotRetryAlarm();
                        HandleTransportProgressError();
                    }

                    break;
                case nameof(_sdcDataStruct.TL_219):
                    //清洗流程异常
                    if (_sdcDataStruct.TL_219)
                    {
                        HandleCleanProgressError();
                    }

                    break;
                case nameof(_sdcDataStruct.TL_216):
                    //上料流程异常
                    if (_sdcDataStruct.TL_216)
                    {
                        IsCannotRetryAlarm = SDCManager.Instance.DeviceManager.PLCControler.IsUpperCannotRetryAlarm();
                        HandleLoadBeforeProgressError();
                    }

                    break;
                case nameof(_sdcDataStruct.TL_215):
                    //拉料异常报警
                    if (_sdcDataStruct.TL_215)
                    {
                        HandlePushError();
                    }

                    break;
                //case nameof(_sdcDataStruct.Alarm_108):
                //    //料盒不在位异常
                //    if (_sdcDataStruct.Alarm_108)
                //    {
                //        HandleCassetteError();
                //    }

                //    break;
                //case nameof(_sdcDataStruct.Alarm_5):
                //case nameof(_sdcDataStruct.Alarm_102):
                //case nameof(_sdcDataStruct.Alarm_7):
                //case nameof(_sdcDataStruct.Alarm_8):
                //    //UV照射
                //    if ((bool)_sdcDataStruct.GetProperty(e.PropertyName))
                //    {
                //        HandleUVError();
                //    }
                //    break;
                case nameof(_sdcDataStruct.TL_114):
                    if (_sdcDataStruct.TL_114)
                    {
                        HandleWaferInspection();
                    }
                    break;

                case nameof(_sdcDataStruct.TL_160):
                    HandleCleanStatus(_sdcDataStruct.TL_160);
                    break;
            }
        }

        /// <summary>
        /// 处理清洗状态变更
        /// </summary>
        /// <param name="isCleaning">是否清洗中</param>
        private async void HandleCleanStatus(bool isCleaning)
        {
            await Task.Run(() =>
            {
                if (isCleaning) SDCManager.Instance.CimService.CleanStart();
                else SDCManager.Instance.CimService.CleanEnd();
            });
        }

        /// <summary>
        /// 搬运过程异常处理
        /// </summary>
        private async void HandleTransportProgressError()
        {
            if (_isTransportErrorHandling)
            {
                return;
            }

            _isTransportErrorHandling = true;

            await Task.Run(() =>
            {
                try
                {
                    LogService.LogInfoProcess($"ERRSET,E0081,搬运异常", "ERRSET");

                    SDCManager.Instance.ProcessEnter.LogicalPause();

                    HandleResult handleResult = AlarmManager.Instance.ShowAlarm(Models.EAlarmType.TransportAlarmCommon, out long spanTime);
                    _isTransportErrorHandling = false;
                    LogService.LogInfoProcess($"ERR,{spanTime:f0},E{(int)EAlarmType.TransportAlarmCommon:d4},搬运异常", "ERR");
                    LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.TransportAlarmCommon:d4}", "ERRCLR");

                    if (handleResult == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERRRCV,Load,Rerty", "ERRRCV");

                        //判断是否可以重试解决
                        if (IoC.Get<ErrorRecoveryMonitor>().IsCannotRetryAlarm)
                        {
                            LogService.LogShowString("重试无效，请取出加工物后继续作业");
                            return;
                        }
                        if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                        }

                        SDCManager.Instance.DeviceManager.PLCControler.SetReset();

                        Thread.Sleep(100);

                        //继续上位机加工流程                       
                        SDCManager.Instance.ProcessEnter.Continue(null,true);

                    }
                    else if (handleResult == HandleResult.Skip)
                    {
                        LogService.LogInfoProcess($"ERRRCV,Load,RemovingWafer", "ERRRCV");                       

                        if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                        }

                        //移出异常片
                        SDCManager.Instance.DeviceManager.PLCControler.TransportRemoveWafer();

                        Thread.Sleep(100);

                        SDCManager.Instance.DeviceManager.PLCControler.SetUnLoadDrawOff();
                        SDCManager.Instance.DeviceManager.PLCControler.SetCleanBlowOff();
                        SDCManager.Instance.DeviceManager.PLCControler.SetReset();

                        Thread.Sleep(100);

                        //继续上位机加工流程                      
                        SDCManager.Instance.ProcessEnter.Continue(null, true);


                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isTransportErrorHandling = false;
                }
            });
        }

        /// <summary>
        /// 清洗流程异常处理
        /// </summary>
        private async void HandleCleanProgressError()
        {
            if (_isCleanErrorHandling)
            {
                return;
            }

            _isCleanErrorHandling = true;
            await Task.Run(() => {
                try
                {
                    LogService.LogInfoProcess($"ERRSET,K0079,清洗过程异常", "ERRSET");

                    SDCManager.Instance.ProcessEnter.LogicalPause();

                    HandleResult handleResult = AlarmManager.Instance.ShowAlarm(Models.EAlarmType.CleanAlarm, out long spanTime);
                    _isCleanErrorHandling = false;
                    if (handleResult == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime:f0},E{(int)EAlarmType.CleanAlarm:d4},清洗过程异常", "ERR");
                        LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.CleanAlarm:d4}", "ERRCLR");
                        LogService.LogInfoProcess($"ERRRCV,Cleaning,ReTtry", "ERRRCV");

                        if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                        }

                        SDCManager.Instance.DeviceManager.PLCControler.SetReset();

                        Thread.Sleep(100);

                        //继续上位机加工流程                      
                        SDCManager.Instance.ProcessEnter.Continue(null, true);
                    }
                    else if (handleResult == HandleResult.Skip)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime:f0},E{(int)EAlarmType.CleanAlarm:d4},清洗过程异常", "ERR");
                        LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.CleanAlarm:d4}", "ERRCLR");
                        LogService.LogInfoProcess($"ERRRCV,Cleaning,RemovingWafer");

                        if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                        }

                        SDCManager.Instance.DeviceManager.PLCControler.SetCleanBlowOff();
                        SDCManager.Instance.DeviceManager.PLCControler.SetCleanWaferInfoClear();
                        SDCManager.Instance.DeviceManager.PLCControler.SetReset();
                        Thread.Sleep(100);

                        //继续上位机加工流程                      
                        SDCManager.Instance.ProcessEnter.Continue(null, true);

                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isCleanErrorHandling = false;
                }
            });
        }

        /// <summary>
        /// 上料吸盘异常处理
        /// </summary>
        private async void HandleLoadBeforeProgressError()
        {
            if (_isLoadBeforeErrorHandling)
            {
                return;
            }

            _isLoadBeforeErrorHandling = true;
            await Task.Run(() => {
                try
                {
                    LogService.LogInfoProcess($"ERRSET,E0080,上料吸盘流程启动异常");

                    SDCManager.Instance.ProcessEnter.LogicalPause();

                    HandleResult handleResult = AlarmManager.Instance.ShowAlarm(Models.EAlarmType.LoadBeforeAlarm, out long spanTime);
                    _isLoadBeforeErrorHandling = false;
                    if (handleResult == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime:f0},E{(int)EAlarmType.LoadBeforeAlarm:d4},上料吸盘流程启动异常");
                        LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.LoadBeforeAlarm:d4}");
                        LogService.LogInfoProcess($"ERRRCV,Load,Rerty");

                        LoadErrorHandleResult = HandleResult.Retry;

                        if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                        }

                        SDCManager.Instance.DeviceManager.PLCControler.SetReset();
                        Thread.Sleep(100);

                        //继续上位机加工流程                       
                        SDCManager.Instance.ProcessEnter.Continue(null, true);
                    }
                    else if (handleResult == HandleResult.Skip)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime:f0},E{(int)EAlarmType.LoadBeforeAlarm:d4},上料吸盘流程启动异常");
                        LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.LoadBeforeAlarm:d4}");
                        LogService.LogInfoProcess($"ERRRCV,Load,RemovingWafer");

                        LoadErrorHandleResult = HandleResult.Skip;

                        if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                        }

                        SDCManager.Instance.DeviceManager.PLCControler.LoadAreaRemoveWafer();

                        Thread.Sleep(100);

                        SDCManager.Instance.DeviceManager.PLCControler.SetLoadDrawOff();
                        //SDCManager.Instance.DeviceManager.PLCControler.SetStageBlowOff();

                        SDCManager.Instance.DeviceManager.PLCControler.SetReset();
                        Thread.Sleep(100);

                        //继续上位机加工流程                      
                        SDCManager.Instance.ProcessEnter.Continue(null, true);

                    }
                    else if (handleResult == HandleResult.Stop)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime:f0},E{(int)EAlarmType.LoadBeforeAlarm:d4},上料吸盘流程启动异常");
                        LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.LoadBeforeAlarm:d4}");
                        LogService.LogInfoProcess($"ERRRCV,Load,Stop");

                        LoadErrorHandleResult = HandleResult.Stop;
                    }

                    LoadErrorAREvent.Set();
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isLoadBeforeErrorHandling = false;
                }
            });
        }

        /// <summary>
        /// 料盒不在位异常处理
        /// </summary>
        private async void HandleCassetteError()
        {
            if (_isCassetteErrorHandling)
            {
                return;
            }

            _isCassetteErrorHandling = true;

            await Task.Run(() =>
            {
                try
                {
                    LogService.LogInfoProcess($"ERRSET,K0044,料盒不在位");

                    SDCManager.Instance.ProcessEnter.LogicalPause();

                    HandleResult handleResult = AlarmManager.Instance.ShowAlarm(Models.EAlarmType.CassetteAlarm, out long spanTime);
                    _isCassetteErrorHandling = false;
                    if (handleResult == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime:f0},E{(int)EAlarmType.CassetteAlarm:d4},料盒不在位");
                        LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.CassetteAlarm:d4}");
                        LogService.LogInfoProcess($"ERRRCV,Load,ReStart");

                        if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                        {
                            LogService.LogShowString("确认料盒在位");

                            SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                            Thread.Sleep(500);
                        }

                        //继续上位机加工流程                 
                        SDCManager.Instance.ProcessEnter.Continue(null, true);

                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isCassetteErrorHandling = false;
                }
            });       
        }

        /// <summary>
        /// UV异常处理
        /// </summary>
        private async void HandleUVError()
        {
            if (_isUVErrorHandling)
            {
                return;
            }

            _isUVErrorHandling = true;

            await Task.Run(() =>
            {
                try
                {
                    LogService.LogInfoProcess($"ERRSET,E0082,UV异常");

                    SDCManager.Instance.ProcessEnter.LogicalPause();

                    HandleResult handleResult = AlarmManager.Instance.ShowAlarm(Models.EAlarmType.UVAlarm, out long spanTime);
                    _isUVErrorHandling = false;
                    if (handleResult == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime:f0},E{(int)EAlarmType.UVAlarm:d4},UV异常");
                        LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.UVAlarm:d4}");
                        LogService.LogInfoProcess($"ERRRCV,UV,Rerty");

                        if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                        }

                        SDCManager.Instance.DeviceManager.PLCControler.SetReset();

                        Thread.Sleep(100);

                        //继续上位机加工流程                        
                        SDCManager.Instance.ProcessEnter.Continue();

                    }
                    else if (handleResult == HandleResult.Skip)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime:f0},E{(int)EAlarmType.UVAlarm:d4},UV异常");
                        LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.UVAlarm:d4}");
                        LogService.LogInfoProcess($"ERRRCV,UV,Moveingwafer");

                        if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                        }

                        SDCManager.Instance.DeviceManager.PLCControler.RemoveUVWafer();

                        SDCManager.Instance.DeviceManager.PLCControler.SetReset();

                        Thread.Sleep(100);

                        //继续上位机加工流程                       
                        SDCManager.Instance.ProcessEnter.Continue();
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isUVErrorHandling = false;
                }
            });       
        }

        private async void HandleWaferInspection()
        {
            if (_isWaferInspectHandling)
            {
                return;
            }

            _isWaferInspectHandling = true;
            await Task.Run(() => {
                try
                {
                    SDCManager.Instance.ProcessEnter.LogicalPause();

                    HandleResult handleResult = AlarmManager.Instance.ShowAlarm(Models.EAlarmType.WaferInspectionCall, out long spanTime, string.Empty, false);
                    _isWaferInspectHandling = false;
                    if (handleResult == HandleResult.Continue)
                    {
                        LogService.LogInfoProcess($"ERRRCV,WaferInspect,Continue");
                        if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                        }
                        Thread.Sleep(100);
                        //继续上位机加工流程                      
                        SDCManager.Instance.ProcessEnter.Continue(null, true);
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isWaferInspectHandling = false;
                }
            });
        }

        /// <summary>
        /// 拉料异常报警处理
        /// </summary>
        private async void HandlePushError()
        {
            if (_isPushErrorHandling)
            {
                return;
            }

            _isPushErrorHandling = true;

            await Task.Run(() =>
            {
                try
                {
                    LogService.LogInfoProcess($"ERRSET,E{(int)EAlarmType.PushAlarmCommon:d4},拉送料异常", "ERRSET");

                    SDCManager.Instance.ProcessEnter.LogicalPause();

                    HandleResult handleResult = AlarmManager.Instance.ShowAlarm(Models.EAlarmType.PushAlarmCommon, out long spanTime);
                    _isPushErrorHandling = false;
                    LogService.LogInfoProcess($"ERR,{spanTime:f0},E{(int)EAlarmType.PushAlarmCommon:d4},拉送料异常", "ERR");
                    LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.PushAlarmCommon:d4}", "ERRCLR");

                    if (handleResult == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERRRCV,Load,Rerty", "ERRRCV");

                        //判断是否可以重试解决
                        if (IoC.Get<ErrorRecoveryMonitor>().IsCannotRetryAlarm)
                        {
                            LogService.LogShowString("重试无效，请取出加工物后继续作业");
                            return;
                        }

                        if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                        }

                        SDCManager.Instance.DeviceManager.PLCControler.SetReset();

                        Thread.Sleep(100);

                        //继续上位机加工流程                       
                        SDCManager.Instance.ProcessEnter.Continue(null, true);

                    }
                    else if (handleResult == HandleResult.Skip)
                    {
                        LogService.LogInfoProcess($"ERRRCV,Load,RemovingWafer", "ERRRCV");

                        if (SDCManager.Instance.DeviceManager.PLCControler.IsAlarmOrWarning())
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                        }

                        //移出异常片
                        SDCManager.Instance.DeviceManager.PLCControler.PushRemoveWafer();

                        Thread.Sleep(100);

                        SDCManager.Instance.DeviceManager.PLCControler.SetReset();

                        Thread.Sleep(100);

                        //继续上位机加工流程                      
                        SDCManager.Instance.ProcessEnter.Continue(null, true);


                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isPushErrorHandling = false;
                }
            });
        }
    }
}
