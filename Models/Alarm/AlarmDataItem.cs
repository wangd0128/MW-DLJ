using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Alarm
{
    public class AlarmData
    {
        public List<AlarmDataItem> AlarmDataList { get; set; } = new List<AlarmDataItem>();
    }

    /// <summary>
    /// 报警信息基础数据结构
    /// </summary>
    public class AlarmDataItem
    {
        /// <summary>
        /// 报警ID
        /// </summary>
        public int AlarmID { get; set; }

        /// <summary>
        /// 报警信息
        /// </summary>
        public string AlarmMessage { get; set; }

        /// <summary>
        /// 报警原因
        /// </summary>
        public string AlarmReason { get; set; }

        /// <summary>
        /// 报警解决方法
        /// </summary>
        public string AlarmSolution { get; set; }

        /// <summary>
        /// 报警类型
        /// </summary>
        public string AlarmType { get; set; }

        /// <summary>
        /// 报警等级
        /// </summary>
        public string AlarmLevel { get; set; }

        /// <summary>
        /// 带参构造函数
        /// </summary>
        /// <param name="alarmID">报警ID</param>
        /// <param name="alarmMessage">报警信息</param>
        /// <param name="alarmReason">报警原因</param>
        /// <param name="alarmSolution">报警解决方法</param>
        /// <param name="alarmType">报警类型</param>
        /// <param name="alarmLevel">报警等级</param>
        public AlarmDataItem(int alarmID, string alarmMessage, string alarmReason, string alarmSolution, string alarmType, string alarmLevel)
        {
            AlarmID = alarmID;
            AlarmMessage = alarmMessage;
            AlarmReason = alarmReason;
            AlarmSolution = alarmSolution;
            AlarmType = alarmType;
            AlarmLevel = alarmLevel;
        }

        /// <summary>
        /// 无参
        /// </summary>
        public AlarmDataItem()
        {

        }
    }
}
