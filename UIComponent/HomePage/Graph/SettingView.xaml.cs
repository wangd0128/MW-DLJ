using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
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
    /// SettingView.xaml 的交互逻辑
    /// </summary>
    public partial class SettingView : Window
    {
        private SDCParameter _sdcParam = SDCManager.Instance.ParamterManager.Parameter;

        public List<string> TempDatas { get; set; } = new List<string>() { "None" };

        /// <summary>
        /// 实时监控页面显示数据类型，即六个颜色选择的数据
        /// </summary>
        public SensorRealTimeMonitorDataParameter ShowMonitorDatas { get; set; } = new SensorRealTimeMonitorDataParameter();

        public SettingView()
        {
            InitializeComponent();
        }

        public SettingView(ObservableCollection<IMonitorTempData> monitorTempDatas)
        {
            ShowMonitorDatas.Copy(_sdcParam.SensorRealTimeMonitorDataParam);

            if (ShowMonitorDatas.Item.Items.Count == 0)
            {
                ShowMonitorDatas.Item.Init();
            }

            TempDatas.AddRange(monitorTempDatas.Select(s => s.Title));

            InitializeComponent();
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        private void SaveAction(object sender, RoutedEventArgs e)
        {
            var selectData = ShowMonitorDatas.Item.Items.Where(s => s.SelectedTitle != "None").Select(s => s.SelectedTitle);
            if (selectData.Count() != selectData.Distinct().Count())
            {
                MessageBox.Show("存在相同选择项！");
                return;
            }
            _sdcParam.SensorRealTimeMonitorDataParam.Copy(ShowMonitorDatas);
            _sdcParam.SensorRealTimeMonitorDataParam.Write();
            this.Close();
        }

        /// <summary>
        /// 关闭
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        private void CloseAction(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
