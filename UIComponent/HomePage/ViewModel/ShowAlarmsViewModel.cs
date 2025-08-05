using MaxwellFramework.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// 展示报警内容VM
    /// </summary>
    public class ShowAlarmsViewModel : IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "ShowAlarms";
    }
}
