using Maxwell.CIM.JsonSocketData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Events;
using MwFramework.AlarmManager;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Permission;
using MXSDC2023.BLL.Process.Hydrating;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using Stylet;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MXSDC2023.BLL.Alarm
{
    /// <summary>
    /// 平台报警处理类型
    /// (处理所有报警类型，如报警有新增，范围需要重新填写)
    /// </summary>
    [AlarmID(null, 0, 200)]
    public class AlarmAsyncProcedure : AbstractAlarmAsyncProcedure, IHandle<AlarmClickEvent>
    {
        /// <summary>
        /// 报警页面处理结果
        /// </summary>
        private HandleResult? _handleResult = null;

        /// <summary>
        /// 是否发生报警
        /// </summary>
        private AutoResetEvent _isAlarm = new AutoResetEvent(false);

        /// <summary>
        /// 是否触发手动处理
        /// </summary>
        private AutoResetEvent _isManualProcess = new AutoResetEvent(false);

        private static AlarmVMContent _alarmVMContent;

        private bool _skipClickAlarm = false;

        /// <summary>
        /// 报警处理构造函数
        /// </summary>
        public AlarmAsyncProcedure()
        {
            var eventAggregator = IoC.Get<IEventAggregator>();
            eventAggregator.Unsubscribe(this);
            eventAggregator.Subscribe(this);
        }

        /// <summary>
        /// 响应报警
        /// </summary>
        /// <param name="inContext">报警输入内容</param>
        /// <param name="outContext">报警反馈内容</param>
        /// <returns>返回执行异步任务</returns>
        public override Task HandleAsync(IAlarmSend inContext = null, IAlarmResponse outContext = null)
        {
            return TaskHelper.TaskRunWithoutToken("HandleAsync",() =>
            {
                try
                {
                    AlarmManager.Instance.TerminateAlarmHandleEvent -= AlarmManager_TerminateAlarmHandleEvent;
                    AlarmManager.Instance.TerminateAlarmHandleEvent += AlarmManager_TerminateAlarmHandleEvent;

                    _isAlarm.Set();
                    HydratingController.Instance.StartHydrating(AlarmManager.Instance.AlarmType);
                    _isManualProcess.WaitOne();
                    HydratingController.Instance.StopHydrating();

                    if (!_skipClickAlarm && !SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsEmergencyHandling)
                    {
                        if (inContext is IAlarmSend<string> send && outContext is IAlarmResponse<HandleResult> ret)
                        {
                            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.None));
                            ret.Code = this.ShowAlarmDialog(AlarmInfo.AlarmMessage, send.SomeData, (EAlarmType)AlarmInfo.AlarmID);
                        }
                        else
                        {
                            throw new Exception("Alarm处理失败");
                        }
                    }
                
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    _skipClickAlarm = false;
                    _isAlarm.Reset();
                    _isManualProcess.Reset();
                    AlarmManager.Instance.TerminateAlarmHandleEvent -= AlarmManager_TerminateAlarmHandleEvent;
                    LogService.LogDebugInfo($"终止自定义报警，{AlarmInfo.AlarmMessage}");
                }
            });

        }

        /// <summary>
        /// 报警显示
        /// </summary>
        /// <param name="alarmMsg">标题</param>
        /// <param name="alarmContext">报警内容</param>
        /// <param name="alarmType">报警类型</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        private HandleResult ShowAlarmDialog(string alarmMsg, string alarmContext, EAlarmType alarmType)
        {
            try
            {
                var routerData = AttributeHelper.GetAttributeFromObj<AlarmRouterAttribute>(alarmType);
                if (routerData is null)
                {
                    throw new Exception($"未给报警类型：{alarmType}指路由页面特性！");
                }

                this._handleResult = null;
                AlarmVMContent data = new AlarmVMContent(alarmMsg, alarmContext, new ManualResetEventSlim(false), this.AlarmCallBack, alarmType);

                _alarmVMContent = data;



                //报警处理过程中将当前流程置为暂停状态
                var isSetPause = AlarmManager.Instance.PauseProcess();
              
                //判断流程内才需要处理页面
                if (SDCManager.Instance.ProcessEnter.OperateType != ProcessOpType.StandBy && IoC.Get<ProcessTempData>().OperationType != ProcessOpType.StandBy)
                {
                    IoC.Get<KerfAndTargetPermissionChecker>().Clear();
                    if (routerData.RoutePath.Equals("KerfCheckAlarmHandler"))
                    {
                        IoC.Get<KerfAndTargetPermissionChecker>().Add(KerfAndTargetPermissionType.KerfAndTarget);
                    }
                    //需要等待报警页面处理结束以及等待报警页面返回结果
                    RouterHelper.Push(routerData.RoutePath, data);
                }
                else
                {
                    data.HandleCallBack?.Invoke(HandleResult.Stop);
                    data.ManualResetEvent.Set();
                }

                DeviceManager.Instance.PLCControler.BuzzerTurnOff();

                LogService.LogShowString(alarmContext, false);

                //报警界面弹出后即认为当前报警已被人工干预 此时信息栏需恢复正常信息刷新
                IoC.Get<IEventAggregator>()?.PublishOnUIThread(new EquipmentStatusChangedEnable(false));

                data.ManualResetEvent.Wait();

                IoC.Get<IEventAggregator>()?.PublishOnUIThread(new EquipmentStatusChangedEnable(true));
                if (isSetPause)
                {
                    //报警处理过程中将当前流程置为暂停状态
                    AlarmManager.Instance.ContinueProcess();
                }

                if(IoC.Get<ProcessTempData>().OnCutHandle.WaitOne(10) || DeviceManager.Instance.PLCControler.IsOnCutStart())
                {
                    SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();
                }

                return this._handleResult.Value;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                //AlarmManager.Instance.TerminateAlarmHandleEvent -= AlarmManager_TerminateAlarmHandleEvent;
            }
        }

        private void AlarmManager_TerminateAlarmHandleEvent(HandleResult obj)
        {
            if (obj == HandleResult.Stop)
            {
                if (!_isManualProcess.WaitOne(10))
                {
                    _isManualProcess.Set();
                    _skipClickAlarm = true;
                    LogService.LogDebugInfo("终止自定义报警，跳过点击");
                }

                if (_alarmVMContent != null)
                {
                    _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Stop);
                    _alarmVMContent.ManualResetEvent.Set();
                }
            }
        }

        private void AlarmCallBack(HandleResult result)
        {
            this._handleResult = result;
        }

        /// <summary>
        /// 用户点击异常处理按钮
        /// </summary>
        /// <param name="message">异常信息</param>
        public void Handle(AlarmClickEvent message)
        {
            //PLC报警中清除PLC报警
            if (DeviceManager.Instance.PLCControler.IsAlarm() || DeviceManager.Instance.PLCControler.IsWarning())
            {
                DeviceManager.Instance.PLCControler.ClearPLCAlarm();              
            }           

            if (_isAlarm.WaitOne(10))
            {
                _isManualProcess.Set();
            }
        }

       
    }
}
