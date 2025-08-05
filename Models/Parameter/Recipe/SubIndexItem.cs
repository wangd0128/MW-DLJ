using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.SecsGem;
using MwFramework.ManagerService;
using MXSDC2023.AttributeCenter;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Xml.Serialization;

namespace MXSDC2023.Models.Parameter.Recipe
{
    /// <summary>
    /// 步进规划参数
    /// </summary>
    public class Sub_IndexItem : ParameterObservable, IRecipeParameter, ICimRecipeItem
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public Sub_IndexItem()
        {
            this._ch1Parameter = GetChParameter(EChannelType.CH1, 1, 0);
            this._ch2Parameter = GetChParameter(EChannelType.CH2, 2, 90);
            this._ch3Parameter = GetChParameter(EChannelType.CH3, 3, 0);
            this._ch4Parameter = GetChParameter(EChannelType.CH4, 4, 0);
            _ch1Parameter.ChannelBoundVisibility = Visibility.Hidden; //CH1和CH2默认隐藏
            _ch2Parameter.ChannelBoundVisibility = Visibility.Hidden; //CH1和CH2默认隐藏
            _ch3Parameter.BindingCH = _ch4Parameter.BindingCH;
        }

        /// <summary>
        /// 初始化通道参数
        /// </summary>
        /// <param name="channel">通道名</param>
        /// <param name="chIndex">通道Id</param>
        /// <returns>通道参数</returns>
        private Sub_IndexParameter GetChParameter(EChannelType channel, int chIndex, double theta)
        {
            var data = new Sub_IndexParameter() { ChannelType = channel, ChannelId = chIndex, ThetaValue = theta };
            return GetChParameter(data);
        }

        private Sub_IndexParameter GetChParameter(Sub_IndexParameter data)
        {
            //默认添加八笔切割道参数
            int index = data.CutLinesList.Count - 1 < 0 ? 0 : data.CutLinesList.Count - 1;

            for (int i = index; i < 8; i++)
            {
                data.CutLinesList.Add(new Sub_IndexCutLinePara() { Index = data.CutLinesList.Count + 1 });
            }

            if (data.BindingCH == "")
                data.BindingCH = "None";
            return data;
        }

        private int _chOrder = 1234;

        /// <summary>
        /// 切割顺序
        /// </summary>
        [NeedCheck("CH切割顺序")]

        public int ChOrder
        {
            get => _chOrder;
            set
            {
                if (StringHelper.IsFour_digit_integer(value.ToString()))
                {
                    this._chOrder = value;
                }
                else
                {
                    if (StringHelper.IsFour_digit_integer(_chOrder.ToString()))
                    {
                        this._chOrder = this._chOrder;
                    }
                    else
                    {
                        this._chOrder = 1234;
                    }
                }

                this.OnPropertyChanged();
            }
        }

        private bool _enableSubIndex = false;

        /// <summary>
        /// 启用SubIndex
        /// </summary>
        public bool EnableSubIndex
        {
            get => _enableSubIndex;
            set
            {
                this._enableSubIndex = value;
                this.OnPropertyChanged();
            }
        }

        private Sub_IndexParameter _ch1Parameter = new Sub_IndexParameter();

        /// <summary>
        /// CH1参数
        /// </summary>
        public Sub_IndexParameter CH1Parameter { get => this._ch1Parameter; set { this._ch1Parameter = GetChParameter(value); this.OnPropertyChanged(); } }

        private Sub_IndexParameter _ch2Parameter = new Sub_IndexParameter();

        /// <summary>
        /// CH2参数
        /// </summary>
        public Sub_IndexParameter CH2Parameter { get => this._ch2Parameter; set { this._ch2Parameter = GetChParameter(value); this.OnPropertyChanged(); } }

        private Sub_IndexParameter _ch3Parameter = new Sub_IndexParameter();

        /// <summary>
        /// CH3参数
        /// </summary>
        public Sub_IndexParameter CH3Parameter { get => this._ch3Parameter; set { this._ch3Parameter = GetChParameter(value); this.OnPropertyChanged(); } }

        private Sub_IndexParameter _ch4Parameter = new Sub_IndexParameter();

        /// <summary>
        /// CH4参数
        /// </summary>
        public Sub_IndexParameter CH4Parameter { get => this._ch4Parameter; set { this._ch4Parameter = GetChParameter(value); this.OnPropertyChanged(); } }

        private Dictionary<EChannelType, Sub_IndexParameter> _subIndexDic = null;

        /// <summary>
        /// 获取SubIndex参数字典
        /// </summary>
        /// <returns>通道SubIndex参数字典</returns>
        public Dictionary<EChannelType, Sub_IndexParameter> GetSubIndexDic()
        {
            //if (_subIndexDic is null)
            //{
                _subIndexDic = new Dictionary<EChannelType, Sub_IndexParameter>()
                {
                    { EChannelType.CH1, this._ch1Parameter },
                    { EChannelType.CH2, this._ch2Parameter },
                    { EChannelType.CH3, this._ch3Parameter },
                    { EChannelType.CH4, this._ch4Parameter },
                };
            //}

            return _subIndexDic;
        }

        /// <summary>
        /// 参数克隆
        /// </summary>
        /// <returns>对象副本</returns>
        IRecipeParameter IRecipeParameter.Clone()
        {
            var cloneData = this.MemberwiseClone() as Sub_IndexItem;
            cloneData.CH1Parameter = this.CH1Parameter.Clone() as Sub_IndexParameter;
            cloneData.CH2Parameter = this.CH2Parameter.Clone() as Sub_IndexParameter;
            cloneData.CH3Parameter = this.CH3Parameter.Clone() as Sub_IndexParameter;
            cloneData.CH4Parameter = this.CH4Parameter.Clone() as Sub_IndexParameter;
            return cloneData;
        }

        /// <summary>
        /// Cim 数据上传需要
        /// </summary>
        /// <returns>Cim上传对象</returns>
        public CimPorperty GetPorperties()
        {
            CimHelper cimHelper = new CimHelper();
            return new CimPorperty() { Dic = cimHelper.PorpertiesValue(this), Obj = this };
        }

        /// <summary>
        /// 获取SubIndex模式下的最小刀高
        /// </summary>
        /// <param name="axisType">Z1 or Z2</param>
        /// <returns>最小刀高</returns>
        public double GetMinDownLength(MainAxis axisType)
        {
            double minDownLength = double.NaN;

            List<double> downLengthList = new List<double>();

            foreach (var item in GetSubIndexDic())
            {
                if (item.Value.EnableCH)
                {
                    double subMinDownLength = item.Value.GetMinDownLength(axisType);

                    if (!double.IsNaN(subMinDownLength))
                    {
                        downLengthList.Add(subMinDownLength);
                    }
                }
            }

            if (downLengthList.Count > 0)
            {
                minDownLength = downLengthList.Min();
            }

            return minDownLength;
        }
    }

    /// <summary>
    /// CH通道步进参数
    /// </summary>
    public class Sub_IndexParameter : ParameterObservable, IRecipeParameter
    {
        #region Properties

        private bool _enableCH = false;
        /// <summary>
        /// 是否启用通道
        /// </summary>
        [NeedCheck("启用CH")]
        [ParameterInfo("SubIndex", "通道参数", "通道启用")]
        public bool EnableCH { get { return _enableCH; } set { this.SetParameterValue(ref _enableCH, value); } }

        /// <summary>
        /// 通道Id
        /// </summary>
        public int ChannelId { get; set; } = 0;

        /// <summary>
        /// CH名称
        /// </summary>
        public EChannelType ChannelType { get; set; }

        private double _thetaValue = 0;
        /// <summary>
        /// Theta角度
        /// </summary>
        [NeedCheck("CH对位角度")]
        [ParameterInfo("SubIndex", "通道参数", "θ")]
        public double ThetaValue { get { return _thetaValue; } set { this.SetParameterValue(ref _thetaValue, value); } }

        /// <summary>
        /// Theta角度偏移
        /// </summary>
        public double ThetaOffset { get; set; } = 0;

        private int index = 0;
        /// <summary>
        /// 执行顺序
        /// </summary>
        [ParameterInfo("SubIndex", "通道参数", "切割顺序")]
        public int Index { get { return this.index; } set { this.SetParameterValue(ref index, value); } }

        /// <summary>
        /// 步进数量(扩展)
        /// </summary>
        [XmlIgnore]
        public int StepNub { get; set; } = 0;

        /// <summary>
        /// 总步进值
        /// </summary>
        [CimIgnore]
        public double StepTotal { get; set; } = 0;

        private int lineTotalNub = 0;

        /// <summary>
        /// 切割道总数量
        /// </summary>
        [ParameterInfo("SubIndex", "通道参数", "切割条数")]
        public int LineTotalNub
        {
            get
            {
                return this.lineTotalNub;
                //if (lineTotalNub > 0) { return this.lineTotalNub; }
                //else { return this.StepNub == 0 ? this.StepNub : this.StepNub + 1; }
            }
            set { this.SetParameterValue(ref lineTotalNub, value); }
        }

        private CutMode_Sub _cutMode = CutMode_Sub.A;
        /// <summary>
        /// 切割模式
        /// </summary>
        [NeedCheck("切割模式")]
        [ParameterInfo("SubIndex", "通道参数", "切割模式")]
        public CutMode_Sub CutMode { get { return _cutMode; } set { this.SetParameterValue(ref _cutMode, value); } }

        private CutMethod cutMethod = CutMethod.Z1;

        /// <summary>
        /// 切割方法
        /// </summary>
        [NeedCheck("切割方法")]
        [ParameterInfo("SubIndex", "通道参数", "切割方法")]
        public CutMethod CutMethod
        {
            get => this.cutMethod;

            set
            {
                this.SetParameterValue(ref cutMethod, value);

                if (value == CutMethod.Step)
                {
                    CutDirection = CutDirection.Rear;
                    CutDirectionEnable = false;
                }
                else
                {
                    CutDirectionEnable = true;
                }

                for (int i = 0; i < cutLinesList.Count; i++)
                {
                    cutLinesList[i].Z2Enable = value != CutMethod.Z1 && value != CutMethod.Dual;
                    if (!cutLinesList[i].Z2Enable)
                    {
                        cutLinesList[i].Z2CutHight = cutLinesList[i].Z1CutHight;
                    }
                }
            }
        }

        private bool cutDirectionEnable = true;

        /// <summary>
        /// 启用切割方式(UI扩展)
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public bool CutDirectionEnable
        {
            get { return cutDirectionEnable; }
            set
            {
                cutDirectionEnable = value;
                OnPropertyChanged(nameof(CutDirectionEnable));
            }
        }

        private CutDirection _cutDirection = CutDirection.Front;
        /// <summary>
        /// 切割方向
        /// </summary>
        [ParameterInfo("SubIndex", "通道参数", "切割方向")]
        public CutDirection CutDirection
        {
            get => _cutDirection;
            set
            {
                this.SetParameterValue(ref _cutDirection, value);
            }
        }

        private SubStartNo startNo = SubStartNo.Auto;
        /// <summary>
        /// 开始NO
        /// </summary>
        [ParameterInfo("SubIndex", "通道参数", "切割开始No")]
        public SubStartNo StartNo
        {
            get => startNo;
            set
            {
                this.SetParameterValue(ref startNo, value);
            }
        }

        private double alignYOffset = 0;
        /// <summary>
        /// 拉直点Y方向向前或向后偏移多少为切割开始位置
        /// </summary>
        [NeedCheck("对位偏移")]
        [ParameterInfo("SubIndex", "通道参数", "偏移量")]
        public double AlignYOffset
        {
            get => alignYOffset;
            set
            {
                this.SetParameterValue(ref alignYOffset, value);
            }
        }

        private ObservableCollection<Sub_IndexCutLinePara> cutLinesList = new ObservableCollection<Sub_IndexCutLinePara>();

        /// <summary>
        /// 切割道参数数据
        /// </summary>
        public ObservableCollection<Sub_IndexCutLinePara> CutLinesList { get { return this.cutLinesList; } set { this.cutLinesList = value; OnPropertyChanged(nameof(CutLinesList)); } }

        private string _bindingCH = "None";

        /// <summary>
        /// Binding CH通道
        /// </summary>
        [NeedCheck("绑定通道")]
        [ParameterInfo("SubIndex", "通道参数", "绑定通道")]
        public string BindingCH
        {
            get
            {
                if (_bindingCH == "")
                    _bindingCH = "None";
                return _bindingCH;
            }
            set
            {
                if (value == "")
                    value = "None";

                this.SetParameterValue(ref _bindingCH, value);
            }
        }

        private List<string> _bindingCHList = new List<string> { "None", "CH1", "CH2" };

        /// <summary>
        /// Binding CH通道
        /// </summary>
        [XmlIgnore]
        public List<string> BindingCHList
        {
            get => _bindingCHList;
            set
            {
                _bindingCHList = value;
                OnPropertyChanged(nameof(BindingCHList));
            }
        }

        private Visibility channelBoundVisibility;

        /// <summary>
        /// 隐藏CH的Bound选择，目前CH1和CH2默认隐藏
        /// </summary>
        public Visibility ChannelBoundVisibility
        {
            get => channelBoundVisibility;
            set
            {
                channelBoundVisibility = value;
                this.OnPropertyChanged(nameof(ChannelBoundVisibility));
            }
        }

        #endregion

        #region Initialize Function

        public Sub_IndexParameter()
        {
            cutLinesList.CollectionChanged += CutLinesList_CollectionChanged;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 获取多步进的最大刀高
        /// </summary>
        /// <param name="axisType">Z1 or Z2</param>
        /// <returns>刀片高度</returns>
        public double GetMinDownLength(MainAxis axisType)
        {
            double minDownLength = double.NaN;

            List<double> downLengthList = new List<double>();

            if (axisType == MainAxis.Z1)
            {
                if (cutMethod != CutMethod.Z2)
                {
                    foreach (var item in CutLinesList)
                    {
                        if (ValueCompareHelper.DoubleEqualityCompare(item.Speed, 0))
                        {
                            break;
                        }

                        downLengthList.Add(item.Z1CutHight);
                    }
                }
            }
            else
            {
                if (cutMethod != CutMethod.Z1)
                {
                    foreach (var item in CutLinesList)
                    {
                        if (ValueCompareHelper.DoubleEqualityCompare(item.Speed, 0))
                        {
                            break;
                        }

                        downLengthList.Add(item.Z2CutHight);
                    }
                }
            }

            if (downLengthList.Count > 0)
            {
                minDownLength = downLengthList.Min();
            }

            return minDownLength;
        }

        public IRecipeParameter Clone()
        {
            Sub_IndexParameter sub_IndexParameter = CommonReflectionExtension.DeepCloneRecipe(this) as Sub_IndexParameter;

            return sub_IndexParameter;
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 切割数据集合变更通知
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        private void CutLinesList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    foreach (var item in e.NewItems)
                    {
                        var data = item as Sub_IndexCutLinePara;
                        data.Z2Enable = this.CutMethod != CutMethod.Z1;
                        data.NubChanged += Sub_IndexParameter_NubChanged;
                        this.Sub_IndexParameter_NubChanged(data.CutCount);
                    }
                    break;
                case NotifyCollectionChangedAction.Remove:
                    foreach (var item in e.OldItems)
                    {
                        var data = item as Sub_IndexCutLinePara;

                        data.NubChanged -= Sub_IndexParameter_NubChanged;
                        this.Sub_IndexParameter_NubChanged(-data.CutCount);
                    }
                    break;
                case NotifyCollectionChangedAction.Replace:
                    break;
                case NotifyCollectionChangedAction.Move:
                    break;
                case NotifyCollectionChangedAction.Reset:
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// 变更切割道总数量
        /// </summary>
        /// <param name="value">扩展数量</param>
        private void Sub_IndexParameter_NubChanged(int value)
        {
            this.StepNub += value;
            this.OnPropertyChanged(nameof(LineTotalNub));
        }

        #endregion
    }

    /// <summary>
    /// 切割道步进参数
    /// </summary>
    public class Sub_IndexCutLinePara : ParameterObservable, IRecipeParameter
    {
        public event Action<int> NubChanged;
        public int Index { get; set; } = 1;

        private double z1CutHight = 5;
        /// <summary>
        /// Z1切割高度
        /// </summary>
        [NeedCheck("Z1切割高度")]
        [ParameterInfo("SubIndex", "通道参数", "Z1刀高")]
        public double Z1CutHight 
        {
            get 
            {
                return this.z1CutHight;
            }
            set 
            {
                if (this.z1CutHight != value)
                {
                    this.SetParameterValue(ref z1CutHight, value);

                    if (!this.z2Enable)
                        this.Z2CutHight = value;
                }
            } 
        }

        private double z2CutHight = 5;
        /// <summary>
        /// Z2切割高度
        /// </summary>
        [NeedCheck("Z2切割高度")]
        [ParameterInfo("SubIndex", "通道参数", "Z2刀高")]
        public double Z2CutHight { get { return this.z2CutHight; } set { this.SetParameterValue(ref z2CutHight, value); } }

        private bool z2Enable = false;
        /// <summary>
        /// 扩展
        /// </summary>
        public bool Z2Enable { get { return this.z2Enable; } set { this.z2Enable = value; this.OnPropertyChanged(nameof(Z2Enable)); } }

        private float _speed = 0;
        /// <summary>
        /// 切割速度
        /// </summary>
        [NeedCheck("切割速度")]
        [ParameterInfo("SubIndex", "通道参数", "切割速度")]
        public float Speed { get { return this._speed; } set { this.SetParameterValue(ref _speed, value); } }

        private double stepShow = 0;
        /// <summary>
        /// 切割步进显示
        /// </summary>
        public double StepShow { get { return this.stepShow; } set { this.stepShow = value; this.OnPropertyChanged(nameof(StepShow)); } }

        private double step = 0;
        /// <summary>
        /// 切割步进
        /// </summary>
        [NeedCheck("Y步进距离")]
        [ParameterInfo("SubIndex", "通道参数", "Y步进")]
        public double Step
        {
            get { return this.step; }
            set
            {
                this.SetParameterValue(ref step, value);

                this.StepShow = value;
                this.OnPropertyChanged(nameof(StepShow));
            }
        }

        /// <summary>
        /// 对准中计算的步进补偿
        /// </summary>
        [XmlIgnore]
        public List<CutLineOffsetParam> StepOffsetAndTheta { get; set; } = new List<CutLineOffsetParam>();

        private int cutCount = 0;
        /// <summary>
        /// 间隔数量
        /// </summary>
        [NeedCheck("切割刀数")]
        public int CutCount { get { return this.cutCount; } set { this.NubChanged?.Invoke(value - this.cutCount); this.SetParameterValue(ref cutCount, value); } }

        public IRecipeParameter Clone()
        {
            Sub_IndexCutLinePara sub_IndexCutLinePara = CommonReflectionExtension.DeepCloneRecipe(this) as Sub_IndexCutLinePara;

            return sub_IndexCutLinePara;
        }
    }

    /// <summary>
    /// 切割道位置补偿参数
    /// </summary>
    public class CutLineOffsetParam
    {
        /// <summary>
        /// 步进偏移
        /// </summary>
        public double StepOffset { get; set; } = 0;

        /// <summary>
        /// 切割道角度
        /// </summary>
        public double Angle { get; set; } = 0;

    }
}
