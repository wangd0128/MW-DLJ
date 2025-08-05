using Maxwell.SemiFramework.Data.Common;
using MwFramework.ManagerService;
using MXSDC2023.Models.EnumType;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Reflection;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 磨刀参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class BladeSharpenParameter : ParameterBase
    {
        public BladeSharpenParameterList Item { get; set; } = new BladeSharpenParameterList();

        public override void Copy(IParameter source)
        {
            BladeSharpenParameter setting = source as BladeSharpenParameter;
            if (setting != null)
            {
                Item = setting.Item.Clone() as BladeSharpenParameterList;
            }
        }
    }

    public class BladeSharpenParameterList : PropertyChangedBase, IParameterItem
    {
        /// <summary>
        /// 当前选中切割参数ID
        /// </summary>
        public string SelectedID { get; set; } = "0";

        /// <summary>
        /// 磨刀参数组
        /// </summary>
        public ObservableCollectionExtension<BladeSharpenParameterItem> Items { get; set; } = new ObservableCollectionExtension<BladeSharpenParameterItem>();

        public IParameterItem Clone()
        {
            BladeSharpenParameterList clone = new BladeSharpenParameterList();
            foreach (var item in Items)
            {
                clone.Items.Add(item.Clone() as BladeSharpenParameterItem);
            }

            clone.SelectedID = SelectedID;
            return clone;
        }
    }

    /// <summary>
    /// 磨刀参数对象
    /// </summary>
    public class BladeSharpenParameterItem : ParameterObservable, IParameterItem
    {
        private string _id = "0";
        private string name = "1";
        private CutMode cutMode = CutMode.A;
        private double spinnerSpeedZ1 = 35000;
        private double spinnerSpeedZ2 = 35000;
        private double sharpenThickness = 0.07;
        private double coatThickness = 1;
        private double bladeUpZ1Value = 5;
        private double bladeUpZ2Value = 5;
        private MainAxis bladeSharpenMainAxis = MainAxis.Z1;
        private int bladeSharpenCount = 40;
        private double xLength = 100;
        private double yLength = 100;
        private double step = 0.5;
        private CutDirection cutDirection = CutDirection.Front;
        private double _autoSetupInterval_LengthZ1 = 0;
        private double _autoSetupInterval_LengthZ2 = 0;
        private int _autoSetupInterval_LinesZ1 = 0;
        private int _autoSetupInterval_LinesZ2 = 0;

        /// <summary>
        /// 磨刀程序ID
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "ID")]
        public string ID
        {
            get => _id;
            set { this.SetParameterValue(ref _id, value); }
        }

        /// <summary>
        /// 磨刀程序名称
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "磨刀程式名称")]
        public string Name
        {
            get => name;
            set { this.SetParameterValue(ref name, value); }
        }

        /// <summary>
        /// 切割模式
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "切割模式")]
        public CutMode CutMode
        {
            get => cutMode;
            set { this.SetParameterValue(ref cutMode, value); }
        }

        /// <summary>
        /// Z1主轴转速
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "Z1主轴转速")]
        public double SpinnerSpeedZ1
        {
            get => spinnerSpeedZ1;
            set { this.SetParameterValue(ref spinnerSpeedZ1, value); }
        }

        /// <summary>
        /// Z2主轴转速
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "Z2主轴转速")]
        public double SpinnerSpeedZ2
        {
            get => spinnerSpeedZ2;
            set { this.SetParameterValue(ref spinnerSpeedZ2, value); }
        }

        /// <summary>
        /// 磨刀板厚度
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "磨刀板厚度")]
        public double SharpenThickness
        {
            get => sharpenThickness;
            set { this.SetParameterValue(ref sharpenThickness, value); }
        }

        /// <summary>
        /// 胶片厚度
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "胶片厚度")]
        public double CoatThickness
        {
            get => coatThickness;
            set { this.SetParameterValue(ref coatThickness, value); }
        }

        /// <summary>
        /// z1磨刀时上抬高度
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "刀片高度Z1")]
        public double BladeUpZ1Value
        {
            get => bladeUpZ1Value;
            set { this.SetParameterValue(ref bladeUpZ1Value, value); }
        }

        /// <summary>
        /// z2磨刀时上抬高度
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "刀片高度Z2")]
        public double BladeUpZ2Value
        {
            get => bladeUpZ2Value;
            set { this.SetParameterValue(ref bladeUpZ2Value, value); }
        }

        /// <summary>
        /// 动作轴
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "轴")]
        public MainAxis BladeSharpenMainAxis
        {
            get => bladeSharpenMainAxis;
            set { this.SetParameterValue(ref bladeSharpenMainAxis, value); }
        }

        /// <summary>
        /// 磨刀刀数
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "切割条数")]
        public int BladeSharpenCount
        {
            get => bladeSharpenCount;
            set { this.SetParameterValue(ref bladeSharpenCount, value); }
        }

        /// <summary>
        /// X轴行程
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "X轴行程")]
        public double XLength
        {
            get => xLength;
            set { this.SetParameterValue(ref xLength, value); }
        }

        /// <summary>
        /// Y轴行程
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "Y轴行程")]
        public double YLength
        {
            get => yLength;
            set { this.SetParameterValue(ref yLength, value); }
        }

        /// <summary>
        /// 步进
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "步进")]
        public double Step
        {
            get => step;
            set { this.SetParameterValue(ref step, value); }
        }

        /// <summary>
        /// 切割方向
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "切割方向")]
        public CutDirection CutDirection
        {
            get => cutDirection;
            set { this.SetParameterValue(ref cutDirection, value); }
        }

        /// <summary>
        /// Z1自动测高长度间隔
        /// </summary>
        [ParameterInfo("磨刀参数", "自动测高", "Z1间隔(米数)")]
        public double AutoSetupInterval_LengthZ1
        {
            get
            {
                return _autoSetupInterval_LengthZ1;
            }
            set
            {
                if (_autoSetupInterval_LengthZ1 != value)
                {
                    this.SetParameterValue(ref _autoSetupInterval_LengthZ1, value);
                }
            }
        }

        /// <summary>
        /// Z2自动测高长度间隔
        /// </summary>
        [ParameterInfo("磨刀参数", "自动测高", "Z2间隔(米数)")]
        public double AutoSetupInterval_LengthZ2
        {
            get
            {
                return _autoSetupInterval_LengthZ2;
            }
            set
            {
                if (_autoSetupInterval_LengthZ2 != value)
                {
                    this.SetParameterValue(ref _autoSetupInterval_LengthZ2, value);
                }
            }
        }

        /// <summary>
        /// Z1自动测高道数间隔
        /// </summary>
        [ParameterInfo("磨刀参数", "自动测高", "Z1间隔(行数)")]
        public int AutoSetupInterval_LinesZ1
        {
            get
            {
                return _autoSetupInterval_LinesZ1;
            }
            set
            {
                if (_autoSetupInterval_LinesZ1 != value)
                {
                    this.SetParameterValue(ref _autoSetupInterval_LinesZ1, value);
                }
            }
        }

        /// <summary>
        /// Z2自动测高道数间隔
        /// </summary>
        [ParameterInfo("磨刀参数", "自动测高", "Z2间隔(行数)")]
        public int AutoSetupInterval_LinesZ2
        {
            get
            {
                return _autoSetupInterval_LinesZ2;
            }
            set
            {
                if (_autoSetupInterval_LinesZ2 != value)
                {
                    this.SetParameterValue(ref _autoSetupInterval_LinesZ2, value);
                }
            }
        }
        /// <summary>
        /// 第1段磨刀参数
        /// </summary>
        public SharpenSectionParam Section1 { get; set; } = new SharpenSectionParam() { Speed = 3 };

        /// <summary>
        /// 第2段磨刀参数
        /// </summary>
        public SharpenSectionParam Section2 { get; set; } = new SharpenSectionParam() { Speed = 5 };

        /// <summary>
        /// 第3段磨刀参数
        /// </summary>
        public SharpenSectionParam Section3 { get; set; } = new SharpenSectionParam() { Speed = 10 };

        /// <summary>
        /// 第4段磨刀参数
        /// </summary>
        public SharpenSectionParam Section4 { get; set; } = new SharpenSectionParam() { Speed = 20 };

        /// <summary>
        /// 第5段磨刀参数
        /// </summary>
        public SharpenSectionParam Section5 { get; set; } = new SharpenSectionParam() { Speed = 30 };

        /// <summary>
        /// 第6段磨刀参数
        /// </summary>
        public SharpenSectionParam Section6 { get; set; } = new SharpenSectionParam() { Speed = 40 };

        /// <summary>
        /// 第7段磨刀参数
        /// </summary>
        public SharpenSectionParam Section7 { get; set; } = new SharpenSectionParam() { Speed = 50 };

        /// <summary>
        /// 第8段磨刀参数
        /// </summary>
        public SharpenSectionParam Section8 { get; set; } = new SharpenSectionParam() { Speed = 60 };

        /// <summary>
        /// 第9段磨刀参数
        /// </summary>
        public SharpenSectionParam Section9 { get; set; } = new SharpenSectionParam() { Speed = 80 };

        /// <summary>
        /// 第10段磨刀参数
        /// </summary>
        public SharpenSectionParam Section10 { get; set; } = new SharpenSectionParam() { Speed = 100 };

        private List<SharpenSectionParam> _sharpenSections = null;

        /// <summary>
        /// 获取磨刀分段参数
        /// </summary>
        /// <returns>分段磨刀参数</returns>
        public List<SharpenSectionParam> GetSharpenSections()
        {
            if (_sharpenSections is null)
            {
                _sharpenSections = new List<SharpenSectionParam>()
                {
                    Section1, Section2, Section3, Section4, Section5, Section6, Section7, Section8, Section9, Section10,
                };
            }
            else
            {
                _sharpenSections.Clear();
                _sharpenSections.Add(Section1);
                _sharpenSections.Add(Section2);
                _sharpenSections.Add(Section3);
                _sharpenSections.Add(Section4);
                _sharpenSections.Add(Section5);
                _sharpenSections.Add(Section6);
                _sharpenSections.Add(Section7);
                _sharpenSections.Add(Section8);
                _sharpenSections.Add(Section9);
                _sharpenSections.Add(Section10);
            }

            return _sharpenSections;
        }

        /// <summary>
        /// 对象克隆
        /// </summary>
        /// <returns>克隆实例</returns>
        public IParameterItem Clone()
        {
            var clone = this.MemberwiseClone() as BladeSharpenParameterItem;
            clone.Section1 = this.Section1.Clone() as SharpenSectionParam;
            clone.Section2 = this.Section2.Clone() as SharpenSectionParam;
            clone.Section3 = this.Section3.Clone() as SharpenSectionParam;
            clone.Section4 = this.Section4.Clone() as SharpenSectionParam;
            clone.Section5 = this.Section5.Clone() as SharpenSectionParam;
            clone.Section6 = this.Section6.Clone() as SharpenSectionParam;
            clone.Section7 = this.Section7.Clone() as SharpenSectionParam;
            clone.Section8 = this.Section8.Clone() as SharpenSectionParam;
            clone.Section9 = this.Section9.Clone() as SharpenSectionParam;
            clone.Section10 = this.Section10.Clone() as SharpenSectionParam;
            return clone;
        }
    }

    /// <summary>
    /// 磨刀分段参数
    /// </summary>
    public class SharpenSectionParam : ParameterObservable, ICloneable
    {
        private double _speed = 0;

        /// <summary>
        /// 速度
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "速度")]
        public double Speed
        {
            get => _speed;
            set
            {
                this.SetParameterValue(ref _speed, value);
                this.OnPropertyChanged();
            }
        }

        private int _lines = 10;

        /// <summary>
        /// 磨刀刀数
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "条数")]
        public int Lines
        {
            get => _lines;
            set
            {
                this.SetParameterValue(ref _lines, value);
                this.OnPropertyChanged();
            }
        }

        /// <summary>
        /// 克隆对象
        /// </summary>
        /// <returns>克隆实例</returns>
        public object Clone()
        {
            return MemberwiseClone();
        }
    }
}
