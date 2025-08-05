using MaxwellFramework.Core.Interfaces;
using MwFramework.Procedure;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.ProcessData;
using Stylet;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process
{

    /// <summary>
    /// 子流程父类
    /// </summary>
    public abstract class ProcedureBase : SimpProcedure
    {
        /// <summary>
        /// 执行器
        /// </summary>
        private IEnumerator executor;

        /// <summary>
        /// device object
        /// </summary>
        protected DeviceManager DeviceManager { get; private set; }

        /// <summary>
        /// system parameter
        /// </summary>
        protected SDCParameter Parameter { get; private set; }

        /// <summary>
        /// 流程状态数据
        /// </summary>
        protected ProcessTempData ProcessState { get; private set; }

        /// <summary>
        /// 流程中用于页面交互
        /// </summary>
        protected ShowViewHelper ShowViewHelper { get; private set; }

        /// <summary>
        /// 报警管理
        /// </summary>
        protected AlarmManager AlarmManager { get; private set; }

        /// <summary>
        /// 事件通知
        /// </summary>
        protected IEventAggregator EventPublisher { get; private set; }

        /// <summary>
        /// 框架程序管理类型
        /// </summary>
        protected IProjectManager ProjectManager { get; private set; }

        /// <summary>
        /// Cim服务
        /// </summary>
        protected CimService CimService { get; private set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ProcedureBase()
        {
            DeviceManager = DeviceManager.Instance;
            Parameter = ParameterManager.Instance.Parameter;
            ProcessState = IoC.Get<ProcessTempData>();
            ShowViewHelper = IoC.Get<ShowViewHelper>();
            AlarmManager = AlarmManager.Instance;
            EventPublisher = IoC.Get<IEventAggregator>();
            ProjectManager = IoC.Get<IProjectManager>();
            CimService = IoC.Get<CimService>();
        }

        protected abstract IEnumerable ExecuteEnumerable();

        protected sealed override void Restart()
        {
            (executor as IEnumerator<object>)?.Dispose();
            executor = ExecuteEnumerable().GetEnumerator();
        }

        protected virtual bool HandleException(Exception e)
        {
            return false;
        }

        private bool CheckPriority(object current)
        {
            if (current is int num && num < base.Context.ManualLevel)
            {
                return true;
            }

            if (current is Enum value && Convert.ToInt64(value) < base.Context.ManualLevel)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 执行流程
        /// </summary>
        protected override void ExecuteMethod()
        {
            try
            {
                if (executor == null)
                {
                    executor = ExecuteEnumerable().GetEnumerator();
                }

                while (true)
                {
                    Context.CheckPause();
                    try
                    {
                        if (!executor.MoveNext())
                        {
                            (executor as IEnumerator<object>).Dispose();
                            executor = null;
                            break;
                        }

                        if (CheckPriority(executor.Current))
                        {
                            Pause();
                        }

                        continue;
                    }
                    catch (Exception e)
                    {
                        bool flag;
                        try
                        {
                            flag = HandleException(e);
                        }
                        catch (Exception internalEx)
                        {
                            throw internalEx;
                        }

                        if (!flag)
                        {
                            throw e;
                        }

                        continue;
                    }
                }

                Context.CheckPause();
                FinishedProcedure();
            }
            catch (Exception ex)
            {
                if (!(ex is OperationCanceledException))
                {
                    FinishedProcedure();
                }
                else
                {
                    //当切入暂停时需中断当前流程处理
                    InteruptProcedure();
                }
                throw ex;
            }

        }

        /// <summary>
        /// 节点运行结束
        /// </summary>
        protected virtual void FinishedProcedure()
        {

        }

        protected virtual void InteruptProcedure()
        {
            
        }

        protected override void Dispose(bool Disposing)
        {
            (executor as IEnumerator<object>)?.Dispose();
            base.Dispose(Disposing);
        }
    }
}
