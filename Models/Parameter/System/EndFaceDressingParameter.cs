using Maxwell.SemiFramework.Data.Common;
using MwFramework.ManagerService;
using MXSDC2023.Models.EnumType;
using Stylet;
using System.ComponentModel;
using System.ComponentModel.Composition;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 端面修整参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class EndFaceDressingParameter : ParameterBase
    {
        public EndFaceDressingParameterItemList Item { get; set; } = new EndFaceDressingParameterItemList();

        public override void Copy(IParameter source)
        {
            EndFaceDressingParameter setting = source as EndFaceDressingParameter;
            if (setting != null)
            {
                Item = setting.Item.Clone() as EndFaceDressingParameterItemList;
            }
        }
    }

    /// <summary>
    /// 端面修整参数组
    /// </summary>
    public class EndFaceDressingParameterItemList : PropertyChangedBase, IParameterItem
    {
        private bool _endFaceIsRuning = false;

        public ObservableCollectionExtension<EndFaceDressingParameterItem> Items { get; set; } = new ObservableCollectionExtension<EndFaceDressingParameterItem>();

        public string BladeModeSelectedID { get; set; } = "0";

        /// <summary>
        /// 端面修整是否运行
        /// </summary>
        public bool EndFaceIsRuning
        {
            get => _endFaceIsRuning;
            set
            {
                _endFaceIsRuning = value;
                OnPropertyChanged(nameof(EndFaceIsRuning));
            }
        }

        public IParameterItem Clone()
        {
            EndFaceDressingParameterItemList clone = new EndFaceDressingParameterItemList();
            foreach (EndFaceDressingParameterItem item in Items)
            {
                clone.Items.Add(item.Clone() as EndFaceDressingParameterItem);
            }

            clone.BladeModeSelectedID = BladeModeSelectedID;
            return clone;
        }
    }

    /// <summary>
    /// 端面修整参数Item
    /// </summary>
    public class EndFaceDressingParameterItem : ParameterObservable, IParameterItem
    {
        private string _id = "0";

        /// <summary>
        /// ID
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "ID")]
        public string ID
        {
            get => this._id;
            set
            {
                this.SetParameterValue(ref this._id, value);
            }
        }

        private string _name = "Maxwell";

        /// <summary>
        /// 名称
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "名称")]
        public string Name
        {
            get => this._name;
            set
            {
                this.SetParameterValue(ref this._name, value);
            }
        }

        private BladeMode _bladeMode = BladeMode.Mount;

        /// <summary>
        /// 刀片类型
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "刀片类型")]
        public BladeMode BladeMode
        {
            get => this._bladeMode;
            set
            {
                this.SetParameterValue(ref this._bladeMode, value);
            }
        }

        private MainAxis _mainAxis = MainAxis.Z1;

        /// <summary>
        /// 轴类型
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "轴类型")]
        public MainAxis MainAxis
        {
            get => this._mainAxis;
            set
            {
                this.SetParameterValue(ref this._mainAxis, value);
            }
        }

        private double _spindleRev = 15000;

        /// <summary>
        /// 主轴转速
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "主轴转速")]
        public double SpindleRev
        {
            get => this._spindleRev;
            set
            {
                this.SetParameterValue(ref this._spindleRev, value);
            }
        }

        private double _xstroke = 10;

        /// <summary>
        /// X轴行程
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "X轴行程")]
        public double Xstroke
        {
            get => this._xstroke;
            set
            {
                this.SetParameterValue(ref this._xstroke, value);
            }
        }

        private double _index_Y1Y2 = 0.001;

        /// <summary>
        /// Y1/Y2步进
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "Y1/Y2步进")]
        public double Index_Y1Y2
        {
            get => this._index_Y1Y2;
            set
            {
                this.SetParameterValue(ref this._index_Y1Y2, value);
            }
        }

        private double _feedSpeed = 5;

        /// <summary>
        /// 给进速度
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "给进速度")]
        public double FeedSpeed
        {
            get => this._feedSpeed;
            set
            {
                this.SetParameterValue(ref this._feedSpeed, value);
            }
        }

        private double _dwell = 100;

        /// <summary>
        /// 修整次数
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "修整次数")]
        public double Dwell
        {
            get => this._dwell;
            set
            {
                this.SetParameterValue(ref this._dwell, value);
            }
        }

        private EndFaceDressingType _dressingType = EndFaceDressingType.Single;

        /// <summary>
        /// 动作类型
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "动作类型")]
        public EndFaceDressingType DressingType
        {
            get => this._dressingType;
            set
            {
                this.SetParameterValue(ref this._dressingType, value);
            }
        }

        private double _xAxisSlowSpeed = 10;

        /// <summary>
        /// X轴慢速
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "X轴慢速")]
        public double XAxisSlowSpeed
        {
            get => this._xAxisSlowSpeed;
            set
            {
                this.SetParameterValue(ref this._xAxisSlowSpeed, value);
            }
        }

        private double _y1Y2SlowSpeed = 5;

        /// <summary>
        /// Y1/Y2低速
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "Y1/Y2低速")]
        public double Y1Y2SlowSpeed
        {
            get => this._y1Y2SlowSpeed;
            set
            {
                this.SetParameterValue(ref this._y1Y2SlowSpeed, value);
            }
        }

        private double _z1CurrentPos = 0;

        /// <summary>
        /// Z1当前位置
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "Z1当前位置")]
        public double Z1CurrentPos
        {
            get => this._z1CurrentPos;
            set
            {
                this.SetParameterValue(ref this._z1CurrentPos, value);
            }
        }

        private double _z2CurrentPos = 0;

        /// <summary>
        /// Z2当前位置
        /// </summary>
        [ParameterInfo("工程维护", "端面修整", "Z2当前位置")]
        public double Z2CurrentPos
        {
            get => this._z2CurrentPos;
            set
            {
                this.SetParameterValue(ref this._z2CurrentPos, value);
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as EndFaceDressingParameterItem;
        }
    }

    /// <summary>
    /// 动作类型
    /// </summary>
    public enum EndFaceDressingType : int
    {
        /// <summary>
        /// 单次
        /// </summary>
        [Description("单次")]
        Single = 0,

        /// <summary>
        /// 往返
        /// </summary>
        [Description("往返")]
        Reciprocate = 1,
    }
}
