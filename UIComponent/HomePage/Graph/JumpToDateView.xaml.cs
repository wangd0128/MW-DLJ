using MaxwellFramework.Core.Common.Command;
using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MXSDC2023.UIComponent.HomePage.Graph
{
    /// <summary>
    /// JumpToDateView.xaml 的交互逻辑
    /// </summary>
    public partial class JumpToDateView : Window, INotifyPropertyChanged
    {
        #region Fields

        private DateTime? startDateTime;
        private DateTime? endDateTime;

        #endregion

        #region Porpertys

        #region 属性更改通知

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        #region 日期属性

        /// <summary>
        /// 日志起始日期
        /// </summary>
        public DateTime? StartDateTime
        {
            get
            {
                return startDateTime;
            }
            set
            {
                startDateTime = value;
                OnPropertyChanged(nameof(StartDateTime));
            }
        }

        /// <summary>
        /// 日志结束日期
        /// </summary>
        public DateTime? EndDateTime
        {
            get
            {
                return endDateTime;
            }
            set
            {
                endDateTime = value;
                OnPropertyChanged(nameof(EndDateTime));
            }
        }

        #endregion

        #endregion

        #region Initialize Function

        public JumpToDateView()
        {
            InitializeComponent();
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void WindowLoaded(object sender, RoutedEventArgs e)
        {

        }

        /// <summary>
        /// 应用日期时间
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ApplyDateAction(object sender, RoutedEventArgs e)
        {
            //对日期合法性进行校验
            if (EndDateTime == null || StartDateTime == null)
            {
                return;
            }

            if (StartDateTime >= EndDateTime)
            {
                LogService.LogShowString("查询起始时间晚于结束时间");
                return;
            }

            if (StartDateTime >= DateTime.Now)
            {
                LogService.LogShowString("查询起始时间晚于当前时间");
                return;
            }

            this.Close();
        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void CloseAction(object sender, RoutedEventArgs e)
        {
            //对日期合法性进行校验
            if (EndDateTime == null || StartDateTime == null)
            {
                return;
            }

            if (StartDateTime >= EndDateTime)
            {
                LogService.LogShowString("查询起始时间晚于结束时间");
                return;
            }

            if (StartDateTime >= DateTime.Now)
            {
                LogService.LogShowString("查询起始时间晚于当前时间");
                return;
            }

            this.Close();
        }

        #endregion

        #region Private Function


        #endregion

        #region Destruct Function

        #endregion

    }
}
