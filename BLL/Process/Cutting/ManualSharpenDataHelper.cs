using MaxwellFramework.Core.Attributes;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.BladeMaintenance.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.Cutting
{
    /// <summary>
    /// 手动磨刀数据辅助类
    /// </summary>
    [Singleton]
    public class ManualSharpenDataHelper
    {
        /// <summary>
        /// 磨刀参数
        /// </summary>
        public BladeSharpenParameterItem BladeSharpenParameterItem { get; set; }

        /// <summary>
        /// 磨刀开始界面UI参数
        /// </summary>
        public BladeSharpeningProgramStartViewModelParameter BladeSharpeningProgramStartViewModelParameter { get; set; }
    }
}
