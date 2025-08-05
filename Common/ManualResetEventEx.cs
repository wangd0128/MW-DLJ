using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.Common
{
    /// <summary>
    /// ManualResetEvent扩展功能类
    /// </summary>
    public class ManualResetEventEx<T>
    {
        /// <summary>
        /// 当前信号量被激活状态标识(并处于较长时间等待中)
        /// </summary>
        public bool IsAlive { get; private set; }

        public bool IsSet
        {
            get
            {
                return _manualResetEvent.WaitOne(0);
            }
        }

        private ManualResetEvent _manualResetEvent;
        private T _handleResult;

        /// <summary>
        /// initialize function
        /// </summary>
        /// <param name="initialStatus">初始状态</param>
        public ManualResetEventEx(bool initialStatus)
        {
            _manualResetEvent = new ManualResetEvent(initialStatus);
        }

        /// <summary>
        /// 设置信号量为复位
        /// </summary>
        /// <returns>true:复位成功 false:复位失败</returns>
        public bool Reset()
        {
            return _manualResetEvent.Reset();
        }

        /// <summary>
        /// 设置信号量为置位
        /// </summary>
        /// <param name="handleResult">处理</param>
        /// <returns>true:复位成功 false:复位失败</returns>
        public bool Set(T handleResult = default)
        {
            _handleResult = handleResult;

            return _manualResetEvent.Set();
        }

        public bool WaitOne()
        {
            IsAlive = true;

            bool waitResult = _manualResetEvent.WaitOne();

            IsAlive = false;

            return waitResult;
        }

        /// <summary>
        /// 等待信号量置位
        /// </summary>
        /// <param name="millisecondsTimeout">等待超时时间</param>
        /// <param name="handleResult">人工处理结果</param>
        /// <returns>AutoReset等待结果</returns>
        public bool WaitOne(int millisecondsTimeout, out T handleResult)
        {
            IsAlive = true;

            bool waitResult = _manualResetEvent.WaitOne(millisecondsTimeout);

            handleResult = _handleResult;

            IsAlive = false;

            return waitResult;
        }

        /// <summary>
        /// 等待信号量置位
        /// </summary>
        /// <param name="handleResult">人工处理结果</param>
        /// <returns>AutoReset等待结果</returns>
        public bool WaitOne(out T handleResult)
        {
            IsAlive = true;

            bool waitResult = _manualResetEvent.WaitOne();

            handleResult = _handleResult;

            IsAlive = false;

            return waitResult;
        }
    }
}
