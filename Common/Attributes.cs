using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Common
{
    /// <summary>
    /// 参数修改保存Log需要打印的信息
    /// </summary>
    public class LogInfoAttribute : Attribute
    {
        /// <summary>
        /// 构造器
        /// </summary>
        public LogInfoAttribute(string message) 
        {
            Message = message;
        }

        /// <summary>
        /// 参数信息
        /// </summary>
        public string Message { get; set; }
    }
}
