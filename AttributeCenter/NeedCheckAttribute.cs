using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.AttributeCenter
{
    public class NeedCheckAttribute : Attribute
    {
        public string FiledName;
        /// <summary>
        /// 判断当前报警类型是否需要全自动中止按钮启用
        /// </summary>
        /// <param name="FiledName"></param>
        public NeedCheckAttribute(string FiledName)
        {
            this.FiledName = FiledName;
        }

    }
}
