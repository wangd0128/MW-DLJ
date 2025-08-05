using MaxwellFramework.Core.Common;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.ProcessData;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process
{
    /// <summary>
    /// 动作基类
    /// </summary>
    public abstract class ActionBase<T, T1>
    {
        #region fields

        /// <summary>
        /// 耗时监控
        /// </summary>
        private Stopwatch _stopwatch = new Stopwatch();

        /// <summary>
        /// 异步对象
        /// </summary>
        private Task _executeTask = null;

        /// <summary>
        /// 暂停信号
        /// </summary>
        private ManualResetEventSlim _pauseEvent = new ManualResetEventSlim(true);

        /// <summary>
        /// 停止信号
        /// </summary>
        private AutoResetEvent _cancelEvent = new AutoResetEvent(false);

        #endregion

        #region propertys

        /// <summary>
        /// 输入参数
        /// </summary>
        protected T InputData { get; set; }

        /// <summary>
        /// 结果数据
        /// </summary>
        protected T1 ResultData { get; set; }

        /// <summary>
        /// 临时数据
        /// </summary>
        protected ProcessTempData ProcessTempData { get; set; }

        /// <summary>
        /// 硬件
        /// </summary>
        protected DeviceManager DeviceManager { get; set; }

        /// <summary>
        /// 报警管理
        /// </summary>
        protected AlarmManager AlarmManager { get; set; }

        /// <summary>
        /// 参数
        /// </summary>
        protected SDCParameter Parameter { get; set; }

        /// <summary>
        /// 参数管理
        /// </summary>
        protected ParameterManager ParameterManager { get; set; }

        /// <summary>
        /// 导航
        /// </summary>
        protected IRouter Router { get; set; }

        /// <summary>
        /// cim 通讯
        /// </summary>
        protected CimService CimService { get; set; }

        /// <summary>
        /// 动作名称
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// 运行状态
        /// </summary>
        public ProcessState State { get; private set; } = ProcessState.Stop;

        /// <summary>
        /// 运行耗时(ms)
        /// </summary>
        public long RunTimeSpan { get { return _stopwatch.ElapsedMilliseconds; } }

        public bool PauseSkip { get; set; }

        #region 扩展状态

        /// <summary>
        /// 是否系统触发暂停
        /// </summary>
        public bool IsProcessPause { get { return !ProcessTempData.PauseResetEvent.IsSet; } }

        #endregion

        #endregion

        #region initialize function

        /// <summary>
        /// 行动父类构造函数
        /// </summary>
        public ActionBase()
        {
            ProcessTempData = IoC.Get<ProcessTempData>();
            DeviceManager = DeviceManager.Instance;
            AlarmManager = AlarmManager.Instance;
            ParameterManager = ParameterManager.Instance;
            Parameter = ParameterManager.Instance.Parameter;
            Router = IoC.Get<IRouter>();
            CimService = IoC.Get<CimService>();
        }
        #endregion

        #region public function

        /// <summary>
        /// 同步执行
        /// </summary>
        public void Do()
        {
            if (State != ProcessState.Stop)
            {
                return;
            }

            if (!Check())
            {
                return;
            }

            try
            {
                State = ProcessState.Running;
                Run();
            }
            catch (TaskCanceledException)
            {
                return;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                Finish();
                _pauseEvent.Set();
                State = ProcessState.Stop;
                _cancelEvent.Reset();
            }
        }

        /// <summary>
        /// 异步执行
        /// </summary>
        public async Task DoAsync()
        {
            if (State != ProcessState.Stop)
            {
                return;
            }

            if (!Check())
            {
                return;
            }

            try
            {
                State = ProcessState.Running;
                _executeTask = Task.Run(() =>
                {
                    Run();
                });
                await _executeTask;
            }
            catch (TaskCanceledException)
            {
                return;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _executeTask = null;
                Finish();
                _pauseEvent.Set();
                State = ProcessState.Stop;
                _cancelEvent.Reset();
            }
        }

        /// <summary>
        /// 暂停执行
        /// </summary>
        public void Pause()
        {
            if (State != ProcessState.Stop)
            {
                _pauseEvent.Reset();
                State = ProcessState.Pause;
            }
        }

        /// <summary>
        /// 继续执行
        /// </summary>
        public void Continue()
        {
            if (State != ProcessState.Stop)
            {
                _pauseEvent.Set();
            }
        }

        /// <summary>
        /// 停止运行
        /// </summary>
        public void Stop()
        {
            if (State != ProcessState.Stop)
            {
                _cancelEvent.Set();
            }
        }

        /// <summary>
        /// 等待异步结束
        /// </summary>
        public void WaitAsyncFinish()
        {
            _executeTask?.Wait();
        }

        /// <summary>
        /// 设定输入参数
        /// </summary>
        /// <param name="param">输入参数</param>
        public void SetInput(T param)
        {
            InputData = param;
        }

        /// <summary>
        /// 获取执行结果
        /// </summary>
        /// <returns>输出结果</returns>
        public T1 GetOutput()
        {
            return ResultData;
        }

        #endregion

        #region private function

        /// <summary>
        /// 检查是否触发暂停
        /// </summary>
        protected void CheckPause()
        {
            ProcessTempData.PauseResetEvent.WaitOne();
            _pauseEvent.Wait();
        }

        /// <summary>
        /// 检查是否触发终止
        /// </summary>
        protected void CheckCancel()
        {
            if (ProcessTempData.CancelResetEvent.WaitOne(10))
            {
                //手动取消流程
                throw new ProcessCanceledException();
            }

            if (_cancelEvent.WaitOne(10))
            {
                throw new TaskCanceledException($"手动取消任务{Name}!");
            }
        }

        /// <summary>
        /// 执行前检查
        /// </summary>
        /// <returns>通过/不通过</returns>
        protected virtual bool Check()
        {
            return true;
        }

        /// <summary>
        /// 执行体
        /// </summary>
        protected virtual void Run()
        {
        }

        /// <summary>
        /// 结束执行内容
        /// </summary>
        protected virtual void Finish()
        {
        }
        #endregion

        #region destruct function

        #endregion
    }
}
