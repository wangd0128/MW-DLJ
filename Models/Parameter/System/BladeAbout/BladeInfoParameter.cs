using Maxwell.SemiFramework.SecsGem;
using MwFramework.ManagerService;
using MXSDC2023.BLL.Cim;
using MXSDC2023.Models.EnumType;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Xml.Serialization;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 刀片信息参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class BladeInfoParameter : ParameterBase, INotifyPropertyChanged
    {
        private BladeInfoParameterItem _item = new BladeInfoParameterItem();
        public BladeInfoParameterItem Item
        {
            get => _item;
            set
            {
                _item = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Item)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public override void Copy(IParameter source)
        {
            BladeInfoParameter bladeInfoParameter = source as BladeInfoParameter;

            if (bladeInfoParameter != null)
            {
                Item = bladeInfoParameter.Item.Clone() as BladeInfoParameterItem;
            }
        }
    }

    /// <summary>
    /// Z1/Z2刀片信息参数集合
    /// </summary>
    public class BladeInfoParameterItem : PropertyChangedBase, IParameterItem
    {
        /// <summary>
        /// Z1刀片信息
        /// </summary>
        public BladeInfoItem Z1BladeInfoItem
        {
            get
            {
                return _z1BladeInfoItem;
            }

            set
            {
                if (_z1BladeInfoItem != value)
                {
                    _z1BladeInfoItem = value;
                    OnPropertyChanged(nameof(Z1BladeInfoItem));
                }
            }
        }

        /// <summary>
        /// Z2刀片信息
        /// </summary>
        public BladeInfoItem Z2BladeInfoItem
        {
            get
            {
                return _z2BladeInfoItem;
            }

            set
            {
                if (_z2BladeInfoItem != value)
                {
                    _z2BladeInfoItem = value;
                    OnPropertyChanged(nameof(Z2BladeInfoItem));
                }
            }
        }

        private BladeInfoItem _z1BladeInfoItem = new BladeInfoItem();
        private BladeInfoItem _z2BladeInfoItem = new BladeInfoItem();

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            BladeInfoParameterItem clone = new BladeInfoParameterItem();
            clone.Z1BladeInfoItem = Z1BladeInfoItem.Clone() as BladeInfoItem;
            clone.Z2BladeInfoItem = Z2BladeInfoItem.Clone() as BladeInfoItem;

            return clone;
        }
    }

    /// <summary>
    /// 刀片信息
    /// </summary>
    public class BladeInfoItem : PropertyChangedBase, IParameterItem
    {
        #region 参数

        private string _id = string.Empty;

        /// <summary>
        /// 刀片Id(刀片别名)
        /// </summary>
        public string ID
        {
            get
            {
                return _id;
            }
            set
            {
                _id = value;
                NotifyOfPropertyChange(nameof(ID));
            }
        }

        private string _model = string.Empty;
        /// <summary>
        /// 类型
        /// </summary>
        public string Model
        {
            get
            {
                return _model;
            }
            set
            {
                _model = value;
                NotifyOfPropertyChange(nameof(Model));
            }
        }

        private BladeNewOld _bladeNewOld = BladeNewOld.New;
        /// <summary>
        /// 新刀还是旧刀
        /// </summary>
        public BladeNewOld BladeNewOld
        {
            get => _bladeNewOld;
            set
            {
                _bladeNewOld = value;
                NotifyOfPropertyChange();
            }
        }

        private BladeHardSoft _bladeHardSoft = BladeHardSoft.Hard;
        /// <summary>
        /// 软刀还是硬刀
        /// </summary>
        public BladeHardSoft BladeHardSoft
        {
            get => _bladeHardSoft;
            set
            {
                _bladeHardSoft = value;
                NotifyOfPropertyChange();
            }
        }


        private double _bladeDiameter = 55.56;
        /// <summary>
        /// 刀片外径(直径)
        /// </summary>
        public double BladeDiameter
        {
            get => _bladeDiameter;
            set
            {
                _bladeDiameter = value;
                NotifyOfPropertyChange();
            }
        }

        private double _flankDiameter = 49.4;
        /// <summary>
        /// 法兰盘外径（直径）
        /// </summary>
        public double FlangeDiameter 
        { 
            get => _flankDiameter; 
            set
            {
                _flankDiameter = value;
                NotifyOfPropertyChange();
            } 
        }

        private double _bladeOutTotal = 0;
        /// <summary>
        /// 新刀刀刃露出量
        /// </summary>
        public double BladeOutTotal
        {
            get => _bladeOutTotal;
            set
            {
                _bladeOutTotal = value;
                NotifyOfPropertyChange();
            }
        }

        private double _bladeThickness = 0;
        /// <summary>
        /// 刀片厚度
        /// </summary>
        public double BladeThickness
        {
            get => _bladeThickness;
            set
            {
                _bladeThickness = value;
                NotifyOfPropertyChange();
            }
        }

        private double _maxSpeed = 0;
        /// <summary>
        /// 最高主轴转速
        /// </summary>
        public double MaxSpeed
        {
            get => _maxSpeed;
            set
            {
                _maxSpeed = value;
                NotifyOfPropertyChange();
            }
        }

        private BladeChangeReason _changeReason = BladeChangeReason.NewBlade;

        /// <summary>
        /// 更换刀片原因
        /// </summary>
        public BladeChangeReason ChangeReason 
        { 
            get => this._changeReason;
            set 
            { 
                this._changeReason = value;
                NotifyOfPropertyChange();
            } 
        }

        private double _cutNum = 0;

        /// <summary>
        /// 最大切割道数量
        /// </summary>
        public double CutNum
        {
            get
            {
                return _cutNum;
            }
            set
            {
                _cutNum = value;
                NotifyOfPropertyChange(nameof(CutNum));
            }
        }

        public double _cutLength = 0;

        /// <summary>
        /// 最大切割长度
        /// </summary>
        public double CutLength
        {
            get
            {
                return _cutLength;
            }
            set
            {
                _cutLength = value;
                NotifyOfPropertyChange(nameof(CutLength));
            }
        }

        private double _spinnerRev = 60000;
        /// <summary>
        /// 刀片最大转速
        /// </summary>
        public double SpinnerRev
        {
            get
            {
                return _spinnerRev;
            }
            set
            {
                _spinnerRev = value;
                NotifyOfPropertyChange(nameof(SpinnerRev));
            }
        }

        private double _amountOfWear = 0;
        /// <summary>
        /// 磨损量管控
        /// </summary>
        public double AmountOfWear
        {
            get
            {
                return _amountOfWear;
            }
            set
            {
                _amountOfWear = value;
                NotifyOfPropertyChange(nameof(AmountOfWear));
            }
        }

        private double _bladeChangeCount = 0;
        /// <summary>
        /// 刀片更换次数
        /// </summary>
        public double BladeChangeCount
        {
            get => _bladeChangeCount;
            set
            {
                _bladeChangeCount = value;
                NotifyOfPropertyChange();
            }
        }

        #endregion

        #region 状态
        private double wearAmountTotal = 0;

        /// <summary>
        /// 新刀刀刃累计磨耗量
        /// </summary>
        public double WearAmountTotal
        {
            get => wearAmountTotal;
            set
            {
                wearAmountTotal = value;
                NotifyOfPropertyChange(nameof(WearAmountTotal));
                CimReport.Instance.SVIDPropertyReport(this , nameof(WearAmountTotal));
            }
        }

        private double wearAmountLastSetup = 0;

        /// <summary>
        /// 上次测高后刀刃累计磨耗量
        /// </summary>
        public double WearAmountLastSetup
        {
            get => wearAmountLastSetup;
            set
            {
                wearAmountLastSetup = value;
                NotifyOfPropertyChange(nameof(WearAmountLastSetup));
            }
        }

        private double _bladeOutNow = 0.0;

        /// <summary>
        /// 当前刀刃露出量
        /// </summary>
        public double BladeOutNow
        {
            get
            {
                return this._bladeOutNow;
            }

            set
            {
                this._bladeOutNow = value;
                NotifyOfPropertyChange(nameof(BladeOutNow));
                NotifyOfPropertyChange(nameof(WearLimit));
                CimReport.Instance.SVIDPropertyReport(this , nameof(BladeOutNow));
            }
        }

        private double _bladeLimit = 0;

        /// <summary>
        /// 刀刃必需值(切割当前产品所需要的最小露出量)
        /// </summary>
        public double BladeLimit
        {
            get
            {
                return _bladeLimit;
            }

            set
            {
                _bladeLimit = value;
                NotifyOfPropertyChange(nameof(BladeLimit));
                NotifyOfPropertyChange(nameof(WearLimit));
            }
        }

        /// <summary>
        /// 磨耗极限值 = 当前刀刃露出量-刀刃必需值
        /// </summary>
        public double WearLimit { get => BladeOutNow - BladeLimit; }

        private SensorState _break = SensorState.Intact;

        /// <summary>
        /// 是否发生破刀
        /// </summary>
        public SensorState Broken 
        { 
            get => this._break; 
            set 
            { 
                this._break = value;
                NotifyOfPropertyChange();
            } 
        }

        private bool _needBaseLine = true;

        /// <summary>
        /// 是否需要做基准线校准
        /// </summary>
        public bool NeedBaseLine 
        { 
            get => this._needBaseLine; 
            set 
            { 
                _needBaseLine = value;
                NotifyOfPropertyChange();
            } 
        }

        private bool _isChanged = true;
        /// <summary>
        /// 是否为更换后刀片（区分IsNew 无论更换为新刀/旧刀均认为执行过换刀操作）
        /// </summary>
        public bool IsChanged
        {
            get => _isChanged;
            set
            {
                _isChanged = value;
                if (_isChanged)
                {
                    SkipExpirationCheck = false;
                }
                NotifyOfPropertyChange();
            }
        }

        private bool isNew = true;

        /// <summary>
        /// 换刀后未磨刀/切割都是新换刀
        /// </summary>
        public bool IsNew
        {
            get => isNew;
            set
            {
                isNew = value;
                NotifyOfPropertyChange();
            }
        }

        private bool _isSubSharpenFinished = false;
        /// <summary>
        /// 是否执行过磨刀动作
        /// </summary>
        public bool IsSubSharpenFinished
        {
            get => _isSubSharpenFinished;
            set
            {
                _isSubSharpenFinished = value;
                NotifyOfPropertyChange();
            }
        }

        /// <summary>
        /// 上次继续跳过的寿命报警内容
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public string LastExpirationMsg { get; set; } = "";

        /// <summary>
        /// 跳过寿命检查
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public bool SkipExpirationCheck { get; set; } = false;

        private bool _firstSharpen = true;
        /// <summary>
        /// 是否换刀后首次磨刀
        /// </summary>
        public bool FirstSharpen
        {
            get => _firstSharpen;
            set
            {
                _firstSharpen = value;
                NotifyOfPropertyChange();
            }
        }

        private bool _needNCS = true;

        /// <summary>
        /// 换刀后首次NCS
        /// </summary>
        public bool NeedNCS 
        { 
            get => _needNCS; 
            set 
            { 
                this._needNCS = value;
                NotifyOfPropertyChange();
            } 
        }

        private double _cumulativeCutLength = 0;
        private int _cumulativeCutLines = 0;
        private double _cumulativeCutLengthSetup = 0;
        private int _cumulativeCutLinesSetup = 0;
        private double _cumulativeCutLengthReset = 0;
        private int _cumulativeCutLinesReset = 0;

        /// <summary>
        /// 新装刀片开始,刀片累计切割长度
        /// </summary>
        public double CumulativeCutLength
        {
            get
            {
                return _cumulativeCutLength;
            }

            set
            {
                if (_cumulativeCutLength != value)
                {
                    _cumulativeCutLength = value;
                    OnPropertyChanged(nameof(CumulativeCutLength));
                    CimReport.Instance.SVIDPropertyReport(this , nameof(CumulativeCutLength));
                }
            }
        }

        /// <summary>
        /// 新装刀片开始,刀片累计切割道数
        /// </summary>
        public int CumulativeCutLines
        {
            get
            {
                return _cumulativeCutLines;
            }

            set
            {
                if (_cumulativeCutLines != value)
                {
                    _cumulativeCutLines = value;
                    OnPropertyChanged(nameof(CumulativeCutLines));
                }
            }
        }

        /// <summary>
        /// 上次测高开始,累计切割长度
        /// </summary>
        public double CumulativeCutLengthSetup
        {
            get
            {
                return _cumulativeCutLengthSetup;
            }

            set
            {
                if (_cumulativeCutLengthSetup != value)
                {
                    _cumulativeCutLengthSetup = value;
                    OnPropertyChanged(nameof(CumulativeCutLengthSetup));
                }
            }
        }

        /// <summary>
        /// 上次测高开始,累计切割道数
        /// </summary>
        public int CumulativeCutLinesSetup
        {
            get
            {
                return _cumulativeCutLinesSetup;
            }

            set
            {
                if (_cumulativeCutLinesSetup != value)
                {
                    _cumulativeCutLinesSetup = value;
                    OnPropertyChanged(nameof(CumulativeCutLinesSetup));
                }
            }
        }

        /// <summary>
        /// 清零开始,累计切割长度
        /// </summary>
        public double CumulativeCutLengthReset
        {
            get
            {
                return _cumulativeCutLengthReset;
            }

            set
            {
                if (_cumulativeCutLengthReset != value)
                {
                    _cumulativeCutLengthReset = value;
                    OnPropertyChanged(nameof(CumulativeCutLengthReset));
                }
            }
        }

        /// <summary>
        /// 清零开始,累计切割道数
        /// </summary>
        public int CumulativeCutLinesReset
        {
            get
            {
                return _cumulativeCutLinesReset;
            }

            set
            {
                if (_cumulativeCutLinesReset != value)
                {
                    _cumulativeCutLinesReset = value;
                    OnPropertyChanged(nameof(CumulativeCutLinesReset));
                }
            }
        }

        private int _cumulativeCutLinesLastSharpen = 0;

        /// <summary>
        /// 上一次磨刀后的累计切割刀数
        /// </summary>
        public int CumulativeCutLinesLastSharpen
        {
            get => _cumulativeCutLinesLastSharpen;
            set
            {
                this._cumulativeCutLinesLastSharpen = value;
                OnPropertyChanged(nameof(CumulativeCutLinesLastSharpen));
            }
        }

        private double _cumulativeCutLengthLastSharpen = 0.0;

        /// <summary>
        /// 上一次磨刀后的累计切割长度
        /// </summary>
        public double CumulativeCutLengthLastSharpen
        {
            get => _cumulativeCutLengthLastSharpen;
            set
            {
                _cumulativeCutLengthLastSharpen = value;
                OnPropertyChanged(nameof(CumulativeCutLengthLastSharpen));
            }
        }

        #endregion

        /// <summary>
        /// 复制
        /// </summary>
        /// <returns>备份对象</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as BladeInfoItem;
        }
    }
}
