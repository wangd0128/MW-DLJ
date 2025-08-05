using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL.ManualOperation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MXSDC2023.Common
{
    public static class TaskHelper
    {
        private static ITask _taskManager = IoC.Get<ITask>();

        /// <summary>
        /// 异步流程
        /// </summary>
        /// <param name="taskName">流程名称</param>
        /// <param name="action">流程</param>
        /// <param name="cancellationTokenSource">取消事件</param>
        /// <param name="completeCallback">完成后附加流程</param>
        public static Task TaskRun(string taskName, Action action, CancellationTokenSource cancellationTokenSource, Action completeCallback = null)
        {
            Task task = _taskManager.CreateTask(taskName, action, cancellationTokenSource, completeCallback);
            if (task is null)
            {
                LogService.LogShowString($"正在执行{taskName},请稍后！");
                return Task.CompletedTask;
            }
            return task;
        }

        /// <summary>
        /// 异步流程,没有报警
        /// </summary>
        /// <param name="taskName"></param>
        /// <param name="action"></param>
        /// <param name="cancellationTokenSource"></param>
        /// <param name="completeCallback"></param>
        /// <returns></returns>
        public static Task TaskRunWithoutToken(string taskName, Action action, Action completeCallback = null)
        {
            using (CancellationTokenSource token = new CancellationTokenSource())
            {
                Task task = _taskManager.CreateTask(taskName, action, token, completeCallback);
                if (task is null)
                {
                    LogService.LogShowString($"正在执行{taskName},请稍后！");
                    return Task.CompletedTask;
                }
                return task;
            }
        }
    }
}
