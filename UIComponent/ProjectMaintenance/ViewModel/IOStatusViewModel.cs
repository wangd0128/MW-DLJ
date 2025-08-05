using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.Common;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ProjectMaintenance.ViewModel
{
    public class IOStatusViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "IOStatus";

        public IDIO IOProp { get; private set; }

        public IOStatusViewModel(IDeviceManager manager)
        {
            IOProp = (manager as IDeviceList).GetDevices<IDIO>().FirstOrDefault();
        }

        /// <summary>
        /// 返回工程维护界面
        /// </summary>
        public void GoBack()
        {
            RouterHelper.Jump(RouterHelper.ProjectMaintHome);
        }
    }
}
