using MXSDC2023.BLL;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Interop;

namespace MXSDC2023.LongRunningTask
{
    internal class LongRunningTaskCollection : IDisposable
    {
        private static Lazy<LongRunningTaskCollection> lazy = new Lazy<LongRunningTaskCollection>();
        public static LongRunningTaskCollection Instance = lazy.Value;
        public LongRunningTaskCollection()
        {
            taskList = new ConcurrentDictionary<Task, CancellationTokenSource>();
        }

        private ConcurrentDictionary<Task, CancellationTokenSource> taskList;

        [MethodImpl(MethodImplOptions.Synchronized)]
        public void RunPlcConnectCheck()
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            var cts = new CancellationTokenSource();
            TaskRun(() =>
            {
                if (DeviceManager.Instance.PLCControler.IsPlcConnected)
                {
                    stopwatch.Restart();
                }
                else
                {
                    if (stopwatch.ElapsedMilliseconds >= 15 * 1000)
                    {
                        PlcOverTime();
                        DeviceManager.Instance.PLCControler.IsPlcConnected = true;
                    }
                }
            }, 2000);
        }


        /// <summary>
        /// PLC断开，连接PLC超时
        /// </summary>
        private void PlcOverTime()
        {
            string errorMsg = $"PLC连接超时";
            LogService.LogInfoProcess($"ERRSET,{errorMsg}");
            HandleResult ret = AlarmManager.Instance.ShowAlarm(EAlarmType.PlcConnectOverTime, out long spanTime, $"{errorMsg}", true, false);
            LogService.LogInfoProcess($"ERR,{spanTime},{errorMsg}");
            LogService.LogInfoProcess($"ERRCLR,B{(int)EAlarmType.PlcConnectOverTime:d4}");
        }



        private void TaskRun(Action action, int millisecondsTimeout)
        {
            var cts = new CancellationTokenSource();
            var task = new Task(() =>
            {
                while (!cts.IsCancellationRequested)
                {
                    try
                    {
                        action?.Invoke();   
                    }
                    catch (Exception ex)
                    {
                        LogService.LogInfoException(ex);
                    }
                    finally
                    {
                        Thread.Sleep(millisecondsTimeout);
                    }
                }
            }, cts.Token);
            task.Start();
            taskList.TryAdd(task, cts);
        }


        public void Dispose()
        {
            foreach (var task in taskList.Keys)
            {
                if(taskList.TryGetValue(task, out CancellationTokenSource cts))
                {
                    cts.Cancel();
                    //if (task != null)
                    //{
                    //    if (!task.IsCanceled)
                    //    {
                    //        task.Wait();
                    //    }
                    //}
                }
            }
        }
    }
}
