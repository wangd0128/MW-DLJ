using MaxwellFramework.Core.Interfaces;
using Stylet;
using MwFramework.AlarmManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MaxwellFramework.Core.Common;
using MXSDC2023.Common;
using MaxwellControl.Language;
using System.IO;
using System.Windows;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// 报警分析VM
    /// </summary>
    public class AlarmAnalysisViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "AlarmAnalysis";

        private AlarmStatisticsViewModel _alarmStatistics;

        public AlarmStatisticsViewModel AlarmStatistics
        {
            get => _alarmStatistics;
            set => SetAndNotify(ref _alarmStatistics, value);
        }

        public AlarmAnalysisViewModel(IAlarmManager alarmManager)
        {
            AlarmStatistics = new AlarmStatisticsViewModel(alarmManager);
        }

        /// <summary>
        /// 导出当前页
        /// </summary>
        public void ExportCurrentPageToExcel()
        {
            AlarmStatistics.ExportCurrentPageToExcel();
           
        }

        /// <summary>
        /// 导出全部
        /// </summary>
        public void ExportAllPageToExcel()
        {
            AlarmStatistics.ExportAllPageToExcel();
        }


        /// <summary>
        /// 返回
        /// </summary>
        public void GoBack()
        {
            RouterHelper.GoBack();//.Jump(RouterHelper.PageNameJumpInAlarm);

            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.None));
        }
    }
}
