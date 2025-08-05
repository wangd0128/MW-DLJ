using MXSDC2023.Models.ProcessData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process
{
    /// <summary>
    /// 流程Check帮助类
    /// </summary>
    public class ProcessCheckHelper
    {
        /// <summary>
        /// TODO 判断是否可以进行加工/半自动运行
        /// </summary>
        /// <returns>
        /// true : 条件满足
        /// <br/>
        /// false: 条件不满足
        /// </returns>
        public bool CheckIfCanWork()
        {
            return true;
        }
    }
}
