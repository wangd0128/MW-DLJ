using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MXSDC2023.Common;

namespace MXSDC2023.UIComponent.HomePage.Events
{
    /// <summary>
    /// 左侧工具栏
    /// </summary>
    public class LockViewEventArgs : HandleEventArgs
    {
        public bool IsLocked { get; private set; }

        public LockViewEventArgs(bool isLocked)
        {
            IsLocked = isLocked;
        }
    }
}
