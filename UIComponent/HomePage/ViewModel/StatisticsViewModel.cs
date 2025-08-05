using MaxwellFramework.Core.Interfaces;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// 报警统计VM
    /// </summary>
    [Inject(Key = "Statistics")]
    public class StatisticsViewModel : IView
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "Statistics";
    }
}
