using Maxwell.CIM.JsonSocketData;
using MaxwellFramework.Core.Attributes;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Alarm
{
    [Singleton]
    public class CustomizeAlarm
    {
        private readonly object _lockObj = new object();
        private readonly ConcurrentQueue<EAlarmType> _queue = new ConcurrentQueue<EAlarmType>();
        private ManualResetEvent mre = new ManualResetEvent(false);

        public CustomizeAlarm()
        {
            mre.Set();
        }
        /// <summary>
        /// 添加元素（有元素时阻塞后续操作）
        /// </summary>
        public void Enqueue(EAlarmType item, bool isWait = true)
        {
            lock (_lockObj)
            {
                LogService.LogDebugInfo($"Enqueue {item.ToString()}");
                _queue.Enqueue(item);
                if (isWait)
                {
                    mre.Reset();
                }
            }
        }

        /// <summary>
        /// 移除元素（若集合变空，唤醒等待的线程）
        /// </summary>
        public bool TryDequeue(out EAlarmType item)
        {
            lock (_lockObj)
            {
                if (!_queue.TryDequeue(out item))
                {
                    return false;
                }
                LogService.LogDebugInfo($"Dequeue {item.ToString()}");
                if (_queue.Count == 0)
                {
                    mre.Set();
                }
                return true;
            }

        }

        public bool IsCustomizeAlarm()
        {
            return _queue.Any();
        }


        /// <summary>
        /// 
        /// </summary>
        public void WaitCustomizeAlarm()
        {
            LogService.LogDebugInfo("WaitCustomizeAlarm start");
            mre.WaitOne();
            LogService.LogDebugInfo("WaitCustomizeAlarm end");
        }
    }
}
