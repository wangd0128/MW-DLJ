using MwFramework.ManagerService;
using MXSDC2023.Models.EnumType;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 轴位置参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class AxisPositionParameter : ParameterBase
    {
        private AxisPositionParameterItem inCh8WaferItem;
        private AxisPositionParameterItem inCh12WaferItem;
        private EWaferSize _selectWaferSize = EWaferSize.Inch_8;

        /// <summary>
        /// InCh8
        /// </summary>
        public AxisPositionParameterItem InCh8WaferItem
        {
            get => inCh8WaferItem;
            set
            {
                if (inCh8WaferItem != value)
                {
                    inCh8WaferItem = value;
                }
            }
        }

        /// <summary>
        /// InCh12
        /// </summary>
        public AxisPositionParameterItem InCh12WaferItem
        {
            get => inCh12WaferItem;
            set
            {
                if (inCh12WaferItem != value)
                {
                    inCh12WaferItem = value;
                }
            }
        }

        /// <summary>
        /// 选中晶圆尺寸
        /// </summary>
        public EWaferSize SelectWaferSize
        {
            get => _selectWaferSize;
            set
            {
                if (_selectWaferSize != value)
                {
                    _selectWaferSize = value;
                }
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public AxisPositionParameter()
        {
            InCh8WaferItem = new AxisPositionParameterItem();
            InCh12WaferItem = new AxisPositionParameterItem();
            InCh8WaferItem.WaferSize = EWaferSize.Inch_8;
            InCh12WaferItem.WaferSize = EWaferSize.Inch_12;
        }

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <param name="source">拷贝源</param>
        public override void Copy(IParameter source)
        {
            AxisPositionParameter setting = source as AxisPositionParameter;
            if (setting != null)
            {
                this.InCh8WaferItem.CopyFrom(setting.InCh8WaferItem);
                this.InCh12WaferItem.CopyFrom(setting.InCh12WaferItem);
                this.SelectWaferSize = setting.SelectWaferSize;
            }
        }
    }

    /// <summary>
    /// 轴位置参数项
    /// </summary>
    public class AxisPositionParameterItem : PropertyChangedBase, IParameterItem
    {
        private EWaferSize _waferSize = EWaferSize.Inch_8;
        private ObservableCollection<AxisPositionGroup> axisGroupItems = new ObservableCollection<AxisPositionGroup>();

        /// <summary>
        /// 晶圆尺寸
        /// </summary>
        public EWaferSize WaferSize
        {
            get { return _waferSize; }
            set { if (_waferSize != value) { _waferSize = value; OnPropertyChanged(nameof(WaferSize)); } }
        }

        /// <summary>
        /// 组集合
        /// </summary>
        public ObservableCollection<AxisPositionGroup> AxisGroupItems
        {
            get => axisGroupItems;
            set
            {
                axisGroupItems = value;
                OnPropertyChanged(nameof(AxisGroupItems));
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            AxisPositionParameterItem clon = new AxisPositionParameterItem();
            clon.AxisGroupItems = new ObservableCollection<AxisPositionGroup>();
            foreach (var item in this.AxisGroupItems)
            {
                clon.AxisGroupItems.Add(item.Clone() as AxisPositionGroup);
            }

            clon.WaferSize = this.WaferSize;
            return clon;
        }

        /// <summary>
        /// 复制源
        /// </summary>
        /// <param name="item">源</param>
        public void CopyFrom(AxisPositionParameterItem item)
        {
            this.WaferSize = item.WaferSize;
            if (this.AxisGroupItems.Count != item.AxisGroupItems.Count)
            {
                this.AxisGroupItems.Clear();
                foreach (var gp in item.AxisGroupItems)
                {
                    this.AxisGroupItems.Add(gp.Clone() as AxisPositionGroup);
                }
            }
            else
            {
                for (int i = 0; i < item.AxisGroupItems.Count; i++)
                {
                    this.AxisGroupItems[i].CopyFrom(item.AxisGroupItems[i]);
                }
            }
        }
    }

    /// <summary>
    /// 轴位置组
    /// </summary>
    public class AxisPositionGroup : PropertyChangedBase, IParameterItem
    {
        private string groupName;

        /// <summary>
        /// 组名称
        /// </summary>
        public string GroupName
        {
            get => groupName;
            set
            {
                groupName = value;
                OnPropertyChanged(nameof(GroupName));
            }
        }

        private ObservableCollection<AxisPositionItem> positions = new ObservableCollection<AxisPositionItem>();
        
        /// <summary>
        /// 位置组
        /// </summary>
        public ObservableCollection<AxisPositionItem> Positions
        {
            get => positions;
            set
            {
                positions = value;
                OnPropertyChanged(nameof(Positions));
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            AxisPositionGroup clon = new AxisPositionGroup();
            clon.Positions = new ObservableCollection<AxisPositionItem>();
            foreach (var item in this.Positions)
            {
                clon.Positions.Add(item.Clone() as AxisPositionItem);
            }
            clon.GroupName = this.GroupName;
            return clon;
        }

        /// <summary>
        /// 复制源
        /// </summary>
        /// <param name="item">源</param>
        public void CopyFrom(AxisPositionGroup item)
        {
            this.GroupName = item.GroupName;
            if (this.Positions.Count != item.Positions.Count)
            {
                this.Positions.Clear();
                foreach (var gp in item.Positions)
                {
                    this.Positions.Add(gp.Clone() as AxisPositionItem);
                }
            }
            else
            {
                for (int i = 0; i < item.Positions.Count; i++)
                {
                    this.Positions[i].CopyFrom(item.Positions[i]);
                }
            }
        }
    }

    /// <summary>
    /// 轴位置项
    /// </summary>
    public class AxisPositionItem : PropertyChangedBase, IParameterItem
    {
        private int axisId;
        /// <summary>
        /// 轴ID
        /// </summary>
        public int AxisId
        {
            get => axisId;
            set
            {
                axisId = value;
                OnPropertyChanged(nameof(AxisId));
            }
        }

        private int trigId;
        /// <summary>
        /// 
        /// </summary>
        public int TrigId
        {
            get => trigId;
            set
            {
                trigId = value;
                OnPropertyChanged(nameof(TrigId));
            }
        }

        private double position;
        /// <summary>
        /// 位置
        /// </summary>
        public double Position
        {
            get => position;
            set
            {
                position = value;
                OnPropertyChanged(nameof(Position));
            }
        }

        private double speed;
        /// <summary>
        /// 速度
        /// </summary>
        public double Speed
        {
            get => speed;
            set
            {
                speed = value;
                OnPropertyChanged(nameof(Speed));
            }
        }

        private string name;
        /// <summary>
        /// 名称
        /// </summary>
        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        private string axisName = string.Empty;
        /// <summary>
        /// 轴名称
        /// </summary>
        public string AxisName
        {
            get => axisName;
            set
            {
                axisName = value;
                OnPropertyChanged(nameof(AxisName));
            }
        }

        private double minPos;
        /// <summary>
        /// 最小位置
        /// </summary>
        public double MinPos
        {
            get => minPos;
            set
            {
                minPos = value;
                OnPropertyChanged(nameof(MinPos));
            }
        }

        private double maxPos;
        /// <summary>
        /// 最大位置
        /// </summary>
        public double MaxPos
        {
            get => maxPos;
            set
            {
                maxPos = value;
                OnPropertyChanged(nameof(MaxPos));
            }
        }

        private double minSpeed;
        /// <summary>
        /// 最小速度
        /// </summary>
        public double MinSpeed
        {
            get => minSpeed;
            set
            {
                minSpeed = value;
                OnPropertyChanged(nameof(MinSpeed));
            }
        }

        private double maxSpeed;
        /// <summary>
        /// 最大速度
        /// </summary>
        public double MaxSpeed
        {
            get => maxSpeed;
            set
            {
                maxSpeed = value;
                OnPropertyChanged(nameof(MaxSpeed));
            }
        }

        private string _unit;
        /// <summary>
        /// 单位
        /// </summary>
        public string Unit
        {
            get => _unit;
            set
            {
                _unit = value;
                OnPropertyChanged(nameof(Unit));
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            AxisPositionItem clon = new AxisPositionItem();
            if (this.Name.Contains("Theta"))
            {
                this.Unit = "°";
            }
            else
            {
                this.Unit = "mm";
            }

            clon.AxisId = this.AxisId;
            clon.TrigId = this.TrigId;
            clon.Position = this.Position;
            clon.Speed = this.Speed;
            clon.Name = this.Name;
            clon.AxisName = this.AxisName;
            clon.MinPos = this.MinPos;
            clon.maxPos = this.MaxPos;
            clon.MinSpeed = this.MinSpeed;
            clon.maxSpeed = this.maxSpeed;
            clon.Unit = this.Unit;
            return clon;
        }

        /// <summary>
        /// 复制源
        /// </summary>
        /// <param name="item">源</param>
        public void CopyFrom(AxisPositionItem item)
        {
            this.AxisId = item.AxisId;
            this.TrigId = item.TrigId;
            this.Position = item.Position;
            this.Speed = item.Speed;
            this.Name = item.Name;
            this.MinPos = item.MinPos;
            this.MaxPos = item.MaxPos;
            this.MaxSpeed = item.MaxSpeed;
            this.MinSpeed = item.MinSpeed;
        }
    }
}
