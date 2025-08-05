using MwFramework.ManagerService;
using MXSDC2023.BLL.Cim;
using MXSDC2023.Models.EnumType;
using Stylet;
using System.ComponentModel.Composition;

namespace MXSDC2023.Models.Parameter.System.BladeAbout
{
    /// <summary>
    /// 测高参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class BladeSetupParameter : ParameterBase
    {
        /// <summary>
        /// z1测高信息参数
        /// </summary>
        public CutAxisSetupInfomation Z1SetupInformation { get; set; } = new CutAxisSetupInfomation();

        /// <summary>
        /// z2测高信息参数
        /// </summary>
        public CutAxisSetupInfomation Z2SetupInformation { get; set; } = new CutAxisSetupInfomation();

        /// <summary>
        /// 测高参数
        /// </summary>
        [NeedFindSubPropertys]
        public SetupParameterItem SetupParameter { get; set; } = new SetupParameterItem();

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <param name="source">源</param>
        public override void Copy(IParameter source)
        {
            BladeSetupParameter setting = source as BladeSetupParameter;
            if (setting != null)
            {
                Z1SetupInformation = setting.Z1SetupInformation.Clone() as CutAxisSetupInfomation;
                Z2SetupInformation = setting.Z2SetupInformation.Clone() as CutAxisSetupInfomation;
                SetupParameter = setting.SetupParameter.Clone() as SetupParameterItem;
            }
        }
    }

    /// <summary>
    /// 切割轴测高相关参数
    /// </summary>
    public class CutAxisSetupInfomation:PropertyChangedBase, IParameterItem
    {
        #region 状态

        /// <summary>
        /// 台盘接触面刀高
        /// </summary>
        public double High { get; set; }

        private double _ctSetupPos = 1;

        /// <summary>
        /// 工作台测高高度
        /// </summary>
        public double CTSetupPos { get => this._ctSetupPos; set { this._ctSetupPos = value; this.NotifyOfPropertyChange(); } }

        /// <summary>
        /// 新刀首次工作台测高位置缓存
        /// </summary>
        public double FirstCTSetupPosTemp { get; set; } = double.NaN;

        /// <summary>
        /// 被应用的，新刀首次工作台测高的位置缓存
        /// </summary>
        public double FirstCTSetupPosApply { get; set; } = double.NaN;

        /// <summary>
        /// 新刀首次NCS测高位置缓存
        /// </summary>
        public double FirstNCSPosTemp { get; set; } = double.NaN;

        /// <summary>
        /// 被应用的，新刀首次NCS测高位置缓存
        /// </summary>
        public double FirstNCSPosApply { get; set; } = double.NaN;

        private double _bladeNCSSetupValue = 1;
        /// <summary>
        /// 非接触式测高高度
        /// </summary>
        public double BladeNCSSetupValue { get => this._bladeNCSSetupValue; set { this._bladeNCSSetupValue = value; this.NotifyOfPropertyChange(); } }

        private double _bladeNCSSetupResult1 = 1;
        /// <summary>
        /// 非接触式测高结果1
        /// </summary>
        public double BladeNCSSetupResult1 { get => this._bladeNCSSetupResult1; set { this._bladeNCSSetupResult1 = value; this.NotifyOfPropertyChange(); } }

        private double _bladeNCSSetupResult2 = 1;
        /// <summary>
        /// 非接触式测高结果2
        /// </summary>
        public double BladeNCSSetupResult2 { get => this._bladeNCSSetupResult2; set { this._bladeNCSSetupResult2 = value; this.NotifyOfPropertyChange(); } }

        private double _bladeNCSSetupResult3 = 1;
        /// <summary>
        /// 非接触式测高结果3
        /// </summary>
        public double BladeNCSSetupResult3 { get => this._bladeNCSSetupResult3; set { this._bladeNCSSetupResult3 = value; this.NotifyOfPropertyChange(); } }

        private double _ncsSetupVoltage = 0;
        /// <summary>
        /// 非接触式测高电压值
        /// </summary>
        public double NCSSetupVoltage { get => this._ncsSetupVoltage; set { this._ncsSetupVoltage = value; this.NotifyOfPropertyChange(); } }

        private double _ctSetupVoltage = 0;
        /// <summary>
        /// 接触式台盘测高电压值
        /// </summary>
        public double CTSetupVoltage { get => this._ctSetupVoltage; set { this._ctSetupVoltage = value; this.NotifyOfPropertyChange(); } }

        private double _subCTSetupVoltage = 0;
        /// <summary>
        /// 接触式子磨刀台测高电压值
        /// </summary>
        public double SubCTSetupVoltage { get => this._subCTSetupVoltage; set { this._subCTSetupVoltage = value; this.NotifyOfPropertyChange(); } }

        private double _ctToNCSZDistance = 0;
        /// <summary>
        /// 工作台-NCS间距
        /// </summary>
        public double CTToNCSZDistance { get => this._ctToNCSZDistance; set { this._ctToNCSZDistance = value; this.NotifyOfPropertyChange(); } }

        private double _ctToSubZDistance = 0;
        /// <summary>
        /// 工作台-子磨刀台间距
        /// </summary>
        public double CTToSubZDistance { get => this._ctToSubZDistance; set { this._ctToSubZDistance = value; this.NotifyOfPropertyChange(); } }

        /// <summary>
        /// 更换过尺寸或台盘，需要做传感器位置校准
        /// （不更新磨耗）
        /// </summary>
        public bool IsNeedSensorSetup { get; set; } =false;

        /// <summary>
        /// 更换过尺寸或台盘，需要台盘接触式测高
        /// </summary>
        public bool NeedCTSetup { get; set; } = false;

        /// <summary>
        /// 更换过尺寸或台盘，需要做子磨刀台测高
        /// </summary>
        public bool IsNeedSubCTSetup { get; set; } = false;

        /// <summary>
        /// SubCT磨刀当前id
        /// </summary>
        public int SubCTStartNub { get; set; } = 0;

        /// <summary>
        /// SubCT磨刀Z1当前开始位置。
        /// </summary>
        public double SubCTStartPos { get; set; } = -1;

        #endregion
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as CutAxisSetupInfomation;
        }
    }

    /// <summary>
    /// 测高设定参数
    /// </summary>
    public class SetupParameterItem : ParameterObservable, IParameterItem
    {
        private SetupMode _setupMode = SetupMode.NCS;
        /// <summary>
        /// 测高方式
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "测高方式")]
        public SetupMode SetupMode
        {
            get
            {
                return _setupMode;
            }
            set
            {
                this.SetParameterValue(ref _setupMode, value);
            }
        }

        private double _z1Rev = 20000;
        /// <summary>
        /// z1轴转速
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "Z1轴主轴转速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_80")]
        public double Z1Rev
        {
            get
            {
                return _z1Rev;
            }
            set
            {
                this.SetParameterValue(ref _z1Rev, value);
            }
        }

        private double _z2Rev = 20000;
        /// <summary>
        /// z2轴转速
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "Z2轴主轴转速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_81")]
        public double Z2Rev
        {
            get
            {
                return _z2Rev;
            }
            set
            {
                this.SetParameterValue(ref _z2Rev, value);
            }
        }

        private double _spinnerRevLimit = 6000;

        /// <summary>
        /// 主轴转速下限值
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "主轴转速下限值")]
        public double SpinnerRevLimit
        {
            get => this._spinnerRevLimit;
            set
            {
                this.SetParameterValue(ref _spinnerRevLimit, value);
            }
        }

        private double _z1ExcessiveWear = 0.01;
        /// <summary>
        /// z1磨耗增加量阈值
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "Z1磨耗增加量阈值")]
        public double Z1ExcessiveWear
        {
            get
            {
                return _z1ExcessiveWear;
            }
            set
            {
                this.SetParameterValue(ref _z1ExcessiveWear, value);
                //CimReport.Instance.SVIDPropertyReport(this, nameof(Z1ExcessiveWear));
            }
        }

        private double _z2ExcessiveWear = 0.01;
        /// <summary>
        /// z2磨耗增加量阈值
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "Z2磨耗增加量阈值")]
        public double Z2ExcessiveWear
        {
            get
            {
                return _z2ExcessiveWear;
            }
            set
            {
                this.SetParameterValue(ref _z2ExcessiveWear, value);
                //CimReport.Instance.SVIDPropertyReport(this, nameof(Z2ExcessiveWear));
            }
        }
  
        private double _z1InsufficientWear = 0.01;
        /// <summary>
        /// z1磨耗减小量阈值
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "Z1磨耗减少量阈值")]
        public double Z1InsufficientWear
        {
            get
            {
                return _z1InsufficientWear;
            }
            set
            {
                this.SetParameterValue(ref _z1InsufficientWear, value);
                //CimReport.Instance.SVIDPropertyReport(this, nameof(Z1InsufficientWear));
            }
        }

        private double _z2InsufficientWear = 0.01;
        /// <summary>
        /// z2磨耗减小量阈值
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "Z2磨耗减少量阈值")]
        public double Z2InsufficientWear
        {
            get
            {
                return _z2InsufficientWear;
            }
            set
            {
                this.SetParameterValue(ref _z2InsufficientWear, value);
                //CimReport.Instance.SVIDPropertyReport(this, nameof(Z2InsufficientWear));
            }
        }

        private double _z1ErrorPermission = 0.01;
        /// <summary>
        /// z1直径误差允许值
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "Z1直径允许误差")]
        public double Z1ErrorPermission
        {
            get
            {
                return _z1ErrorPermission;
            }
            set
            {
                this.SetParameterValue(ref _z1ErrorPermission, value);
            }
        }

        private double _z2ErrorPermission = 0.01;
        /// <summary>
        /// z2直径误差允许值
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "Z2直径允许误差")]
        public double Z2ErrorPermission
        {
            get => _z2ErrorPermission;
            set
            {
                this.SetParameterValue(ref _z2ErrorPermission, value);
            }
        }

        private int _setupTimesNcs = 3;

        /// <summary>
        /// 非接触式测高次数
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "NCS测高次数")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_84")]
        public int SetupTimesNCS
        {
            get => _setupTimesNcs;
            set
            {
                this.SetParameterValue(ref _setupTimesNcs, value);
            }
        }

        private int _setupTimesCT = 2;
        /// <summary>
        /// 接触式测高次数
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "CT测高次数")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_115")]
        public int SetupTimesCT
        {
            get
            {
                return _setupTimesCT;
            }
            set
            {
                this.SetParameterValue(ref _setupTimesCT, value);
            }
        }

        private double _reappearanceAmountNCS = 0.005;
        /// <summary>
        /// 非接触式测高重复度
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "NCS测高重复度")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_69")]
        public double ReappearanceAmountNCS
        {
            get
            {
                return _reappearanceAmountNCS;
            }
            set
            {
                this.SetParameterValue(ref _reappearanceAmountNCS, value);
            }
        }

        private double _reappearanceAmountCT = 0.005;
        /// <summary>
        /// 接触式测高重复度
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "C/T测高重复度")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_116")]
        public double ReappearanceAmountCT
        {
            get
            {
                return _reappearanceAmountCT;
            }
            set
            {
                this.SetParameterValue(ref _reappearanceAmountCT, value);
            }
        }
 
        private double _bladeBlowTimeNCS = 3;
        /// <summary>
        /// 非接触式测高刀片吹气时间
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "NCS刀片吹气时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_85")]
        public double BladeBlowTimeNCS
        {
            get
            {
                return _bladeBlowTimeNCS;
            }
            set
            {
                this.SetParameterValue(ref _bladeBlowTimeNCS, value);
            }
        }

        private double _bladeBlowTimeCT = 5;
        /// <summary>
        /// 接触式测高刀片吹气时间
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "C/T刀片吹气时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_86")]
        public double BladeBlowTimeCT
        {
            get
            {
                return _bladeBlowTimeCT;
            }
            set
            {
                this.SetParameterValue(ref _bladeBlowTimeCT, value);
            }
        }
        private double _blowTimeNCS = 3;
        /// <summary>
        /// NCS吹气时间
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "NCS吹气时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_82")]
        public double BlowTimeNCS
        {
            get
            {
                return _blowTimeNCS;
            }
            set
            {
                this.SetParameterValue(ref _blowTimeNCS, value);
            }

        }
        private double _cleanTimeNCS = 3;
        /// <summary>
        /// NCS清洗时间
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "NCS清洗时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_83")]
        public double CleanTimeNCS
        {
            get
            {
                return _cleanTimeNCS;
            }
            set
            {
                this.SetParameterValue(ref _cleanTimeNCS, value);
            }
        }
 
        private double _clearanceBetweenFlangeAndSurface = 0.05;
        /// <summary>
        /// 法兰盘-加工物表面的间距
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "法兰盘-加工物表面的间距")]
        public double ClearanceBetweenFlangeAndSurface
        {
            get
            {
                return _clearanceBetweenFlangeAndSurface;
            }
            set
            {
                this.SetParameterValue(ref _clearanceBetweenFlangeAndSurface, value);
            }
        }


        private bool _ncsAfterPreCut = false;
        /// <summary>
        /// 预切割完成后执行NCS
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "预切割完成后执行NCS")]
        public bool NcsAfterPreCut
        {
            get
            {
                return _ncsAfterPreCut;
            }
            set
            {
                this.SetParameterValue(ref _ncsAfterPreCut, value);
            }
        }

        private bool _setupBeforeStarting = false;
        /// <summary>
        /// 全自动开始前执行测高
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "全自动开始前执行测高")]
        public bool SetupBeforeStarting
        {
            get
            {
                return _setupBeforeStarting;
            }
            set
            {
                this.SetParameterValue(ref _setupBeforeStarting, value);
            }
        }

        private bool _setupDeviceChange = false;
        /// <summary>
        /// 刀高更改后执行测高
        /// </summary>
        [ParameterInfo("测高设置", "测高参数", "刀高更改后执行测高")]
        public bool SetupDeviceChange
        {
            get
            {
                return _setupDeviceChange;
            }
            set
            {
                this.SetParameterValue(ref _setupDeviceChange, value);
            }
        }

        private double _contactHighSpeed = 20;
        /// <summary>
        /// 接触式测高参数设定_高速
        /// </summary>
        [ParameterInfo("测高设置", "接触式测高参数设定", "高速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_88")]
        public double ContactHighSpeed
        {
            get
            {
                return _contactHighSpeed;
            }
            set
            {
                this.SetParameterValue(ref _contactHighSpeed, value);
            }
        }
        private double _contactLowSpeed = 0.3;
        /// <summary>
        /// 接触式测高参数设定_低速
        /// </summary>
        [ParameterInfo("测高设置", "接触式测高参数设定", "低速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_89")]
        public double ContactLowSpeed
        {
            get
            {
                return _contactLowSpeed;
            }
            set
            {
                this.SetParameterValue(ref _contactLowSpeed, value);
            }
        }

        private double _contactLowSpeedStroke = 1;
        /// <summary>
        /// 接触式测高参数设定_低速行程
        /// </summary>
        [ParameterInfo("测高设置", "接触式测高参数设定", "低速行程")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_90")]
        public double ContactLowSpeedStroke
        {
            get
            {
                return _contactLowSpeedStroke;
            }
            set
            {
                this.SetParameterValue(ref _contactLowSpeedStroke, value);
            }
        }
        private double _contactThetaSetup = 0.2;
        /// <summary>
        /// 测高时Θ转角
        /// </summary>
        [ParameterInfo("测高设置", "接触式测高参数设定", "测高时Θ转角")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_59")]
        public double ContactThetaSetup
        {
            get
            {
                return _contactThetaSetup;
            }
            set
            {
                this.SetParameterValue(ref _contactThetaSetup, value);
            }
        }
        private double _contactThetaStart = 10;
        /// <summary>
        /// 测高时Θ开始位置
        /// </summary>
        [ParameterInfo("测高设置", "接触式测高参数设定", "测高时Θ开始位置")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_57")]
        public double ContactThetaStart
        {
            get
            {
                return _contactThetaStart;
            }
            set
            {
                this.SetParameterValue(ref _contactThetaStart, value);
            }
        }
        private double _contactThetaEnd = 150;
        /// <summary>
        /// 测高时Θ结束位置
        /// </summary>
        [ParameterInfo("测高设置", "接触式测高参数设定", "测高时Θ结束位置")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_58")]
        public double ContactThetaEnd
        {
            get
            {
                return _contactThetaEnd;
            }
            set
            {
                this.SetParameterValue(ref _contactThetaEnd, value);
            }
        }
        private double _contactThetaNow = 0;
        /// <summary>
        /// 当前接触式测高旋转位置
        /// </summary>
        [ParameterInfo("测高设置", "接触式测高参数设定", "测高时Θ现在位置")]
        public double ContactThetaNow
        {
            get
            {
                return _contactThetaNow;
            }
            set
            {
                this.SetParameterValue(ref _contactThetaNow, value);
            }
        }
        private double _contactThetaCompletedTimes = 0;
        /// <summary>
        /// 当前接触式测高旋转次数
        /// </summary>
        [ParameterInfo("测高设置", "接触式测高参数设定", "Θ转角执行次数")]
        public double ContactThetaCompletedTimes
        {
            get
            {
                return _contactThetaCompletedTimes;
            }
            set
            {
                this.SetParameterValue(ref _contactThetaCompletedTimes, value);
            }
        }

        private double _nonContactHighSpeed = 20;
        /// <summary>
        /// 非接触式测高参数设定_高速
        /// </summary>
        [ParameterInfo("测高设置", "非接触式测高参数设定", "高速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_91")]
        public double NonContactHighSpeed
        {

            get
            {
                return _nonContactHighSpeed;
            }
            set
            {
                this.SetParameterValue(ref _nonContactHighSpeed, value);
            }

        }
        private double _nonContactLowSpeed = 0.3;
        /// <summary>
        /// 非接触式测高参数设定_低速
        /// </summary>
        [ParameterInfo("测高设置", "非接触式测高参数设定", "低速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_92")]
        public double NonContactLowSpeed
        {
            get
            {
                return _nonContactLowSpeed;
            }
            set
            {
                this.SetParameterValue(ref _nonContactLowSpeed, value);
            }
        }
        private double _nonContactLowSpeedStroke = 1.5;
        /// <summary>
        /// 非接触式测高参数设定_低速
        /// </summary>
        [ParameterInfo("测高设置", "非接触式测高参数设定", "低速行程")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_93")]
        public double NonContactLowSpeedStroke
        {
            get
            {
                return _nonContactLowSpeedStroke;
            }
            set
            {
                this.SetParameterValue(ref _nonContactLowSpeedStroke, value);
            }
        }
        private double _nonContactEscUpStroke = 0.7;
        /// <summary>
        /// 逃逸行程
        /// </summary>
        [ParameterInfo("测高设置", "非接触式测高参数设定", "逃逸行程")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_94")]
        public double NonContactEscUpStroke
        {
            get
            {
                return _nonContactEscUpStroke;
            }
            set
            {
                this.SetParameterValue(ref _nonContactEscUpStroke, value);
            }
        }

        private double _nonContactVoltLimit = 100;
        /// <summary>
        /// 稳态电压波动阈值
        /// </summary>
        [ParameterInfo("测高设置", "非接触式测高参数设定", "电压稳态阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_95")]
        public double NonContactVoltLimit
        {
            get
            {
                return _nonContactVoltLimit;
            }
            set
            {
                this.SetParameterValue(ref _nonContactVoltLimit, value);
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as SetupParameterItem;
        }
    }
}
