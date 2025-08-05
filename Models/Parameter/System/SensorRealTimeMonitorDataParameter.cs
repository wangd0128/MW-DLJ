using MwFramework.ManagerService;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace MXSDC2023.Models.Parameter.System
{
    [Export(typeof(IParameter))]
    public class SensorRealTimeMonitorDataParameter : ParameterBase
    {
        public SensorRealTimeMonitorDataList Item { get; set; } = new SensorRealTimeMonitorDataList();

        /// <summary>
        /// 复制
        /// </summary>
        /// <param name="source">复制源</param>
        public override void Copy(IParameter source)
        {
            SensorRealTimeMonitorDataParameter setting = source as SensorRealTimeMonitorDataParameter;
            if (setting != null)
            {
                Item = setting.Item.Clone() as SensorRealTimeMonitorDataList;
                //ReflectionExtension.PropertyCopy(Item, setting.Item);
            }
        }
    }

    public class SensorRealTimeMonitorDataList : ParameterObservable, IParameterItem
    {
        public ObservableCollection<SensorRealTimeMonitorItem> Items { get; set; } = new ObservableCollection<SensorRealTimeMonitorItem>();

        public void Init()
        {
            if (Items.Count <= 0)
            {
                Items.Add(new SensorRealTimeMonitorItem() { RepresentBrush = "#FFFF0000" });
                Items.Add(new SensorRealTimeMonitorItem() { RepresentBrush = "#FFFFA500" });
                Items.Add(new SensorRealTimeMonitorItem() { RepresentBrush = "#FF90EE90" });
                Items.Add(new SensorRealTimeMonitorItem() { RepresentBrush = "#FFADD8E6" });
                Items.Add(new SensorRealTimeMonitorItem() { RepresentBrush = "#FF1E90FF" });
                Items.Add(new SensorRealTimeMonitorItem() { RepresentBrush = "#FF9370DB" });
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            SensorRealTimeMonitorDataList clone = new SensorRealTimeMonitorDataList();
            foreach (var item in Items)
            {
                clone.Items.Add(item.Clone() as SensorRealTimeMonitorItem);
            }

            return clone;
        }
    }

    public class SensorRealTimeMonitorItem : ParameterObservable, IParameterItem
    {
        /// <summary>
        /// 代表颜色
        /// </summary>
        public string RepresentBrush { get; set; }

        private string _selectedTitle = "None";
        /// <summary>
        /// 选择监控数据类型
        /// </summary>
        public string SelectedTitle
        {
            get => _selectedTitle;
            set
            {
                _selectedTitle = value;
                OnPropertyChanged(nameof(SelectedTitle));
            }
        }

        private bool _isChecked = false;
        /// <summary>
        /// 页面是否选择
        /// </summary>
        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                _isChecked = value;
                OnPropertyChanged(nameof(IsChecked));
            }
        }

        private bool _isCheckEnable = true;

        /// <summary>
        /// 同一界面显示单位制 非同一单位无法显示
        /// </summary>
        public bool IsCheckEnable
        {
            get => _isCheckEnable;
            set
            {
                _isCheckEnable = value;
                OnPropertyChanged(nameof(IsCheckEnable));
            }
        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as SensorRealTimeMonitorItem;
        }
    }
}
