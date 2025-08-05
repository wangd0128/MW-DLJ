using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.DataMonitor
{
    /// <summary>
    /// 设备状态监控
    /// </summary>
    public class MachineStatusMonitor
    {
        /// <summary>
        /// 开始监控
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void StartMonitor()
        {
            TaskHelper.TaskRunWithoutToken("MachineStatusMonitor", () =>
             {

             });
        }

        /// <summary>
        /// 结束监控
        /// </summary>
        public void StopMonitor()
        {

        }
    }
}
