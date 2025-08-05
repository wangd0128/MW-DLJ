using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.Events
{
    /// <summary>
    /// 刷新刀片信息事件
    /// </summary>
    public class RefreshBladeInfoEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 刀片信息
        /// </summary>
        public BladeInfoParameterItem BladeInfoItem { get; private set; }

        /// <summary>
        /// 构造函数中进行Clone操作
        /// </summary>
        /// <param name="bladeInfoItem">传入刀片信息对象</param>
        public RefreshBladeInfoEventArgs(BladeInfoParameterItem bladeInfoItem)
        {
            BladeInfoItem = bladeInfoItem.Clone() as BladeInfoParameterItem;
        }
    }
}
