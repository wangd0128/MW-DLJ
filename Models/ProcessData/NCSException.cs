using MXSDC2023.Models.EnumType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.ProcessData
{
    /// <summary>
    /// 测高相关异常
    /// </summary>
    public class NCSException : Exception
    {
        /// <summary>
        /// 测高动作异常主轴
        /// </summary>
        public NCSErrorType NCSErrorType { get; private set; }

        /// <summary>
        /// 报警提示信息
        /// </summary>
        public override string Message => _message;

        private string _message;

        /// <summary>
        /// initialize function
        /// </summary>
        /// <param name="ncsMainAxis">Z1 or Z2</param>
        /// <param name="message">报警信息</param>
        public NCSException(NCSErrorType ncsErrorType, string message)
        {
            NCSErrorType = ncsErrorType;
            _message = message;
        }
    }
}
