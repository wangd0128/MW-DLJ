using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Alarm
{
    /// <summary>
    /// 报警页面传递使用类型
    /// </summary>
    public class AlarmVMContent
    {
        /// <summary>
        /// 报警标题
        /// </summary>
        public string Title { get; private set; }

        /// <summary>
        /// 报警内容
        /// </summary>
        public string Context { get; private set; }

        /// <summary>
        /// 等待信号
        /// </summary>
        public ManualResetEventSlim ManualResetEvent { get; private set; }

        /// <summary>
        /// 结果回调
        /// </summary>
        public Action<HandleResult> HandleCallBack { get; private set; }

        /// <summary>
        /// 当前报警类型
        /// </summary>
        public EAlarmType AlarmType { get; private set; }

        /// <summary>
        /// 初始化函数
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="context">内容</param>
        /// <param name="manualReset">等待标志</param>
        /// <param name="callBack">结果回调</param>
        /// <param name="alarmType">报警类型</param>
        public AlarmVMContent(string title, string context, ManualResetEventSlim manualReset, Action<HandleResult> callBack, EAlarmType alarmType)
        {
            this.Title = title;
            this.Context = context;
            this.ManualResetEvent = manualReset;
            this.HandleCallBack = callBack;
            this.AlarmType = alarmType;
        }
    }

    /// <summary>
    /// 异常结果
    /// </summary>
    public enum HandleResult : int
    {
        /// <summary>
        /// 继续
        /// </summary>
        Continue = 0,

        /// <summary>
        /// 暂停
        /// </summary>
        Pause,

        /// <summary>
        /// 重试
        /// </summary>
        Retry,

        /// <summary>
        /// 跳过
        /// </summary>
        Skip,

        /// <summary>
        /// 手动处理
        /// </summary>
        Manual,

        /// <summary>
        /// 停止
        /// </summary>
        Stop,

        /// <summary>
        /// 更换刀片
        /// </summary>
        ChangeBlade,

        /// <summary>
        /// 使用另一把刀
        /// </summary>
        UseAnotherBlade,

        /// <summary>
        /// 默认行为
        /// </summary>
        Default,

        /// <summary>
        /// 对准重试
        /// </summary>
        RetryAlign,
    }
}
