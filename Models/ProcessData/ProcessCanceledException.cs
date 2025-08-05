using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.ProcessData
{
    /// <summary>
    /// 停止操作异常
    /// </summary>
    public class ProcessCanceledException: OperationCanceledException
    {
        private int _alarmId = -1;

        public int AlarmId
        {
            get
            {
                return _alarmId;
            }
        }

        public ProcessCanceledException()
        {

        }

        public ProcessCanceledException(int alarmId)
        {
            _alarmId = alarmId;
        }
    }
}
