using Maxwell.SemiFramework.Data.Common;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using Stylet;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;

namespace MXSDC2023.Models.Parameter.ManufacturerMaintenance
{
    /// <summary>
    /// 激光干涉仪补偿设置
    /// </summary>
    [Export(typeof(MwFramework.ManagerService.IParameter))]
    public class LaserInterferometerSetting : MwFramework.ManagerService.ParameterBase, INotifyPropertyChanged
    {
        /// <summary>
        /// 属性变更通知
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 干涉仪参数群
        /// </summary>
        public AxisTestItemCollection AxisTestItemCollectionItem { get; set; } = new AxisTestItemCollection();

        /// <summary>
        /// 复制参数
        /// </summary>
        /// <param name="source">目标参数</param>
        public override void Copy(MwFramework.ManagerService.IParameter source)
        {
            if (source is LaserInterferometerSetting setting)
            {
                AxisTestItemCollectionItem = setting.AxisTestItemCollectionItem.DeepClone() as AxisTestItemCollection;
            }
        }

        public void DeepClone(MwFramework.ManagerService.IParameter source)
        {
            if (source is LaserInterferometerSetting setting)
            {
                AxisTestItemCollectionItem = setting.AxisTestItemCollectionItem.DeepClone() as AxisTestItemCollection;
            }
        }
    }

    /// <summary>
    /// 轴测试参数
    /// </summary>
    public class AxisTestItemCollection : PropertyChangedBase, MwFramework.ManagerService.IParameterItem
    {
        private ObservableCollection<AxisTestItem> _axisTestItemList = new ObservableCollection<AxisTestItem>();

        /// <summary>
        /// 轴参数清单
        /// </summary>
        public ObservableCollection<AxisTestItem> AxisTestItemList
        {
            get => _axisTestItemList;
            set
            {
                if (_axisTestItemList != value)
                {
                    _axisTestItemList = value;
                    OnPropertyChanged(nameof(AxisTestItemList));
                }
            }
        }

        private AxisTestItem _selectedAxisTestItem = new AxisTestItem();

        /// <summary>
        /// 选中参数
        /// </summary>
        public AxisTestItem SelectedAxisTestItem
        {
            get => _selectedAxisTestItem;
            set
            {
                if (_selectedAxisTestItem != value)
                {
                    _selectedAxisTestItem = value;
                    OnPropertyChanged(nameof(SelectedAxisTestItem));
                }
            }
        }

        /// <summary>
        /// 参数克隆
        /// </summary>
        /// <returns>副本</returns>
        public MwFramework.ManagerService.IParameterItem Clone()
        {
            var cloneValue = new AxisTestItemCollection();
            cloneValue.AxisTestItemList = new ObservableCollection<AxisTestItem>(_axisTestItemList.Select(r => r.DeepClone() as AxisTestItem).ToList());
            cloneValue.SelectedAxisTestItem = _selectedAxisTestItem.DeepClone() as AxisTestItem;
            return this.MemberwiseClone() as MwFramework.ManagerService.IParameterItem;
        }
    }

    /// <summary>
    /// 轴干涉仪参数
    /// </summary>
    public class AxisTestItem : ParameterObservable, MwFramework.ManagerService.IParameterItem
    {
        private AxisName _axisNames = AxisName.Axis_X;
        private double _startPosition = 0.0;
        private double _endPosition = 400;
        private double _startOffset = -5;
        private double _endOffset = 5;
        private double _interval = 5;
        private double _delay = 4000.0;
        private int _times = 3;

        /// <summary>
        /// 轴名称
        /// </summary>
        [ParameterInfo("制造商维护", "激光干涉仪补偿设置", "轴名称")]
        public AxisName EAxisNames
        {
            get => _axisNames;
            set
            {
                if (_axisNames != value)
                {
                    this.SetParameterValue(ref _axisNames, value);
                }
            }
        }

        /// <summary>
        /// 起始点
        /// </summary>
        [ParameterInfo("制造商维护", "激光干涉仪补偿设置", "起始点")]
        public double StartPosition
        {
            get => _startPosition;
            set
            {
                if (_startPosition != value)
                {
                    this.SetParameterValue(ref _startPosition, value);
                }
            }
        }

        /// <summary>
        /// 起始点偏移
        /// </summary>
        [ParameterInfo("制造商维护", "激光干涉仪补偿设置", "起始点偏移")]
        public double StartOffset
        {
            get => _startOffset;
            set
            {
                if (_startOffset != value)
                {
                    this.SetParameterValue(ref _startOffset, value);
                }
            }
        }

        /// <summary>
        /// 结束点
        /// </summary>
        [ParameterInfo("制造商维护", "激光干涉仪补偿设置", "结束点")]
        public double EndPosition
        {
            get => _endPosition;
            set
            {
                if (_endPosition != value)
                {
                    this.SetParameterValue(ref _endPosition, value);
                }
            }
        }

        /// <summary>
        /// 结束点偏移
        /// </summary>
        [ParameterInfo("制造商维护", "激光干涉仪补偿设置", "结束点偏移")]
        public double EndOffset
        {
            get => _endOffset;
            set
            {
                if (_endOffset != value)
                {
                    this.SetParameterValue(ref _endOffset, value);
                }
            }
        }

        /// <summary>
        /// 测量间距
        /// </summary>
        [ParameterInfo("制造商维护", "激光干涉仪补偿设置", "测量间距")]
        public double Interval
        {
            get => _interval;
            set
            {
                if (_interval != value)
                {
                    this.SetParameterValue(ref _interval, value);
                }
            }
        }

        /// <summary>
        /// 延时
        /// </summary>
        [ParameterInfo("制造商维护", "激光干涉仪补偿设置", "延时")]
        public double Delay
        {
            get => _delay;
            set
            {
                if (_delay != value)
                {
                    this.SetParameterValue(ref _delay, value);
                }
            }
        }

        /// <summary>
        /// 测量次数
        /// </summary>
        [ParameterInfo("制造商维护", "激光干涉仪补偿设置", "测量次数")]
        public int Times
        {
            get => _times;
            set
            {
                if (_times != value)
                {
                    this.SetParameterValue(ref _times, value);
                }
            }
        }

        /// <summary>
        /// 参数克隆
        /// </summary>
        /// <returns>副本</returns>
        public MwFramework.ManagerService.IParameterItem Clone()
        {
            return this.MemberwiseClone() as MwFramework.ManagerService.IParameterItem;
        }
    }
}
