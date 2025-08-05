using Maxwell.SemiFramework.Data.Common;
using MaxWellData;
using MwFramework.DFTComponent.Model;
using MwFramework.ManagerService;
using MXSDC2023.Models.EnumType;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 用户定义参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class UserDefineParameter : ParameterBase
    {
        /// <summary>
        /// 用户参数设定
        /// </summary>
        [NeedFindSubPropertys]
        public UserDefineParameterItem Item { get; set; } = new UserDefineParameterItem();

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <param name="source">源</param>
        public override void Copy(IParameter source)
        {
            UserDefineParameter setting = source as UserDefineParameter;
            if (setting != null)
            {
                ReflectionExtension.Copy(this.Item, setting.Item);
            }
        }
    }

    /// <summary>
    /// 用户参数设定
    /// </summary>
    public class UserDefineParameterItem : ParameterObservable, IParameterItem
    {
        private string _machineID = "SDC";

        /// <summary>
        /// 设备编号
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "设备编号")]
        public string MachineID
        {
            get => _machineID;
            set
            {
                this.SetParameterValue(ref _machineID, value);
            }
        }

        private bool _cutSpeedChange = false;

        /// <summary>
        /// 切割速度变更
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "切割速度变更", "是否允许暂停页面修改速度")]
        public bool CutSpeedChange
        {
            get => _cutSpeedChange;
            set
            {
                this.SetParameterValue( ref _cutSpeedChange, value);
            }
        }

        private bool _cutHighChange = false;

        /// <summary>
        /// 切割高度变更
        /// </summary>
        [ParameterInfo("用户参数", "操作参数设定", "切割高度变更", "是否允许暂停页面修改高度")]
        public bool CutHighChange
        {
            get => _cutHighChange;
            set
            {
                this.SetParameterValue( ref _cutHighChange, value);
            }
        }

        private bool _firstThreeCheck = false;

        /// <summary>
        /// 前三刀检测
        /// </summary>
        [ParameterInfo("用户参数", "操作参数设定", "前三刀检测", "是否开启前三刀检测功能")]
        public bool FirstThreeCheck
        {
            get => _firstThreeCheck;
            set
            {
                this.SetParameterValue(ref _firstThreeCheck, value);
            }
        }

        private bool _adjustAfterKerf = false;

        /// <summary>
        /// 手动切割道补偿或者刀痕补偿之后是否自动Kerf
        /// </summary>
        [ParameterInfo("用户参数", "操作参数设定", "补偿后下一刀自动检测", "切割过程中手动切割道补偿/刀痕补偿，下一刀是否自动Kerf检查")]
        public bool AdjustAfterKerf
        {
            get =>_adjustAfterKerf;
            set
            {
                this.SetParameterValue(ref _adjustAfterKerf, value);
            }
        }

        private double _cutStageReleaseTime = 1;

        /// <summary>
        /// 工作台真空释放时间
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "工作台真空释放时间", "释放真空时间，下发控制器参数。")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_123")]
        public double CutStageReleaseTime
        {
            get => _cutStageReleaseTime;
            set
            {
                this.SetParameterValue(ref _cutStageReleaseTime, value);
            }
        }

        private double _cleanStageReleaseTime = 1;

        /// <summary>
        /// 清洗台真空释放时间
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "清洗台真空释放时间", "释放真空时间，下发控制器参数。")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_124")]
        public double CleanStageReleaseTime
        {
            get => _cleanStageReleaseTime;
            set
            {
                this.SetParameterValue(ref _cleanStageReleaseTime, value);
            }
        }

        private double _hairLineAdjustWarning = 0.01;

        /// <summary>
        /// 基准线调准警告
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "基准线调准警告")]
        public double HairLineAdjustWarning
        {
            get => _hairLineAdjustWarning;
            set
            {
                var tempValue=Math.Min(value, _hairLineAdjustLimit);
                this.SetParameterValue(ref _hairLineAdjustWarning, tempValue);
            }
        }

        private double _hairLineAdjustLimit = 0.05;

        /// <summary>
        /// 基准线调准极限基准线调准极限
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "基准线调准极限")]
        public double HairLineAdjustLimit
        {
            get => _hairLineAdjustLimit;
            set
            {
                var tempValue = Math.Max(value, _hairLineAdjustWarning);
                this.SetParameterValue(ref _hairLineAdjustLimit, tempValue);
            }
        }

        private double _cutPosAdjustWarning = 0.01;

        /// <summary>
        /// 切割位置校准警告
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "切割位置调准警告")]
        public double CutPosAdjustWarning
        {
            get => _cutPosAdjustWarning;
            set
            {
                var tempValue = Math.Min(value, _cutPosAdjustLimit);
                this.SetParameterValue(ref _cutPosAdjustWarning, tempValue);
            }
        }

        private double _cutPosAdjustLimit = 0.05;

        /// <summary>
        /// 切割位置调准极限
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "切割位置调准极限")]
        public double CutPosAdjustLimit
        {
            get => _cutPosAdjustLimit;
            set
            {
                var tempValue = Math.Max(value, _cutPosAdjustWarning);
                this.SetParameterValue(ref _cutPosAdjustLimit, tempValue);
            }
        }

        private double _angleLimitate = 0.005;

        /// <summary>
        /// 转面Theta角度误差
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "转面Theta角度误差")]
        public double AngleLimitate
        {
            get => _angleLimitate;
            set
            {
                this.SetParameterValue(ref _angleLimitate, value);
            }
        }

        private int _delayTime = 0;

        /// <summary>
        /// 对位延时ms
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "对位延时")]
        public int DelayTime
        {
            get => _delayTime;
            set
            {
                this.SetParameterValue(ref _delayTime, value);
            }
        }

        private int _retryCount = 0;

        /// <summary>
        /// 对位重试次数
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "对位重试次数")]
        public int RetryCount
        {
            get => _retryCount;
            set
            {
                this.SetParameterValue(ref _retryCount, value);
            }
        }

        private double _absolutelyEscapeRateZ1 = 2;

        /// <summary>
        /// Z1绝对逃逸高度
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "绝对逃逸高度Z1")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_106")]
        public double AbsolutelyEscapeRateZ1
        {
            get => _absolutelyEscapeRateZ1;
            set
            {
                this.SetParameterValue(ref _absolutelyEscapeRateZ1, value);
            }
        }

        private double _absolutelyEscapeRateZ2 = 2;

        /// <summary>
        /// Z2绝对逃逸高度
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "绝对逃逸高度Z2")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_107")]
        public double AbsolutelyEscapeRateZ2
        {
            get => _absolutelyEscapeRateZ2;
            set
            {
                this.SetParameterValue(ref _absolutelyEscapeRateZ2, value);
            }
        }

        private double _escapeRateZ1 = 2;

        /// <summary>
        /// Z1逃逸量
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "逃逸量Z1","切割区域内Z1逃逸量")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_64")]
        public double EscapeRateZ1
        {
            get => _escapeRateZ1;
            set
            {
                this.SetParameterValue(ref _escapeRateZ1, value);
            }
        }

        private double _escapeRateZ2 = 2;

        /// <summary>
        /// Z2逃逸量
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "逃逸量Z2", "切割区域内Z2逃逸量")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_65")]
        public double EscapeRateZ2
        {
            get => _escapeRateZ2;
            set
            {
                this.SetParameterValue(ref _escapeRateZ2, value);
            }
        }

        private double _externalEscapeRateZ1 = 6;

        /// <summary>
        /// 外部逃逸量Z1
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "逃逸量Z1", "切割区域外Z1逃逸量")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_67")]
        public double ExternalEscapeRateZ1
        {
            get => _externalEscapeRateZ1;
            set
            {
                this.SetParameterValue(ref _externalEscapeRateZ1, value);
            }
        }

        private double _externalEscapeRateZ2 = 6;

        /// <summary>
        /// 外部逃逸量Z2
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "逃逸量Z2", "切割区域外Z2逃逸量")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_68")]
        public double ExternalEscapeRateZ2
        {
            get => _externalEscapeRateZ2;
            set
            {
                this.SetParameterValue(ref _externalEscapeRateZ2, value);
            }
        }

        private double _clearanceStartX = 6;

        /// <summary>
        /// X轴开始切割间隙
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "X轴开始间隙", "切割区X方向开始位置外扩距离")]
        public double ClearanceStartX
        {
            get => _clearanceStartX;
            set
            {
                this.SetParameterValue(ref _clearanceStartX, value);
            }
        }

        private double _clearanceEndX = 2;

        /// <summary>
        /// X轴结束切割间隙
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "X轴结束间隙", "切割区X方向结束位置外扩距离")]
        public double ClearanceEndX
        {
            get => _clearanceEndX;
            set
            {
                this.SetParameterValue(ref _clearanceEndX, value);
            }
        }

        private double _clearanceStartY = 0;

        /// <summary>
        /// Y轴外扩间隙
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "Y轴外扩间隙", "切割区Y方向外扩距离")]
        public double ClearanceStartY
        {
            get => _clearanceStartY;
            set
            {
                this.SetParameterValue(ref _clearanceStartY, value);
            }
        }

        private CutAfterEmo _cutAfterEmo = CutAfterEmo.Current;

        /// <summary>
        /// 急停触发后动作
        /// </summary>
        [ParameterInfo("功能参数", "动作角度参数维护", "急停触发后动作")]
        public CutAfterEmo CutAfterEmo
        {
            get => _cutAfterEmo;
            set
            {
                this.SetParameterValue(ref _cutAfterEmo, value);
            }
        }

        private CleanMoveDry _cleanMoveDry = CleanMoveDry.Always;

        /// <summary>
        /// 清洗喷嘴移动(Dry)
        /// </summary>
        [ParameterInfo("功能参数", "动作角度参数维护", "清洗喷嘴移动(Dry)")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_123", ERegisterType.IntToBool)]
        public CleanMoveDry CleanMoveDry
        {
            get => _cleanMoveDry;
            set
            {
                this.SetParameterValue(ref _cleanMoveDry, value);
            }
        }

        private double _nozzleSpeed = 20;

        /// <summary>
        /// 清洗盘Nozzle转速
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "清洗盘Nozzle转速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_120")]
        public double NozzleSpeed
        {
            get => _nozzleSpeed;
            set
            {
                this.SetParameterValue(ref _nozzleSpeed, value);
            }
        }

        private BBDCheckAction _bBDCheckTime = BBDCheckAction.ReCheck;

        /// <summary>
        /// BBD发生后执行动作
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "BBD检查执行")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_124", ERegisterType.IntToBool)]
        public BBDCheckAction BBDCheckTime
        {
            get => _bBDCheckTime;
            set
            {
                this.SetParameterValue(ref _bBDCheckTime, value);
            }
        }

        private BBDErrorAction _bBDErrorAction = BBDErrorAction.CurrentCutLine;

        /// <summary>
        /// BBD破刀后开始位置
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "BBD异常后决策")]
        public BBDErrorAction BBDErrorAction
        {
            get => _bBDErrorAction;
            set
            {
                this.SetParameterValue(ref _bBDErrorAction, value);
            }
        }

        private double _bBDRecheckTime = 3;

        /// <summary>
        /// Recheck间隔S
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "Recheck间隔")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_121")]
        public double BBDRecheckTime
        {
            get => _bBDRecheckTime;
            set
            {
                this.SetParameterValue(ref _bBDRecheckTime, value);
            }
        }

        private FrameLoadDirection _frameLoadPos = FrameLoadDirection.Top;

        /// <summary>
        /// 装片开始位置
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "装片开始位置")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_125", ERegisterType.IntToBool)]
        public FrameLoadDirection FrameLoadPos
        {
            get => _frameLoadPos;
            set
            {
                this.SetParameterValue(ref _frameLoadPos, value);
            }
        }

        private FrameCheck _frameCheckStyle = FrameCheck.Sensor;

        /// <summary>
        /// SlotMapping功能启用
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "Frame检测方式")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_8", ERegisterType.EnumToInt)]
        public FrameCheck FrameCheckStyle
        {
            get => _frameCheckStyle;
            set
            {
                this.SetParameterValue(ref _frameCheckStyle, value);
            }
        }

        private double vacuumCheckTime = 3;

        /// <summary>
        /// SlotMapping功能启用
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "真空检查时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_126")]
        public double VacuumCheckTime
        {
            get => vacuumCheckTime;
            set
            {
                this.SetParameterValue(ref vacuumCheckTime, value);
            }
        }

        private BladeFinishAlarm _bladeFinishAlarm = BladeFinishAlarm.Stop;

        /// <summary>
        /// 刀片寿命报警后执行
        /// </summary>
        [ParameterInfo("用户参数", "用户参数设定", "刀片寿命报警后执行")]
        public BladeFinishAlarm BladeFinishAlarm
        {
            get => _bladeFinishAlarm;
            set
            {
                this.SetParameterValue(ref _bladeFinishAlarm, value);
            }
        }

        private double xAxisSpeed = 10;

        /// <summary>
        /// 扫描X轴速度
        /// </summary>
        [ParameterInfo("参数维护", "动作角度参数", "扫描X轴速度")]
        public double XAxisSpeed
        {
            get => this.xAxisSpeed;
            set
            {
                this.SetParameterValue(ref xAxisSpeed, value);
            }
        }

        private double yAxisSpeed = 10;

        /// <summary>
        /// 扫描Y轴速度
        /// </summary>
        [ParameterInfo("参数维护", "动作角度参数", "扫描Y轴速度")]
        public double YAxisSpeed
        {
            get => this.yAxisSpeed;
            set
            {
                this.SetParameterValue(ref yAxisSpeed, value);
            }
        }

        private double thetaAxisSpeed = 10;

        /// <summary>
        /// 扫描Theta轴速度
        /// </summary>
        [ParameterInfo("参数维护", "动作角度参数", "扫描Theta轴速度")]
        public double ThetaAxisSpeed
        {
            get => this.thetaAxisSpeed;
            set
            {
                this.SetParameterValue(ref thetaAxisSpeed, value);
            }
        }

        private double lowSpeedTime = 3;

        /// <summary>
        /// 扫描移动低速时间
        /// </summary>
        [ParameterInfo("参数维护", "动作角度参数", "扫描移动低速时间")]
        public double LowSpeedTime
        {
            get => this.lowSpeedTime;
            set
            {
                this.SetParameterValue(ref lowSpeedTime, value);
            }
        }

        private double hightSpeedTime = 2;

        /// <summary>
        /// 扫描移动高速时间
        /// </summary>
        [ParameterInfo("参数维护", "动作角度参数", "扫描移动高速时间")]
        public double HightSpeedTime
        {
            get => this.hightSpeedTime;
            set
            {
                this.SetParameterValue(ref hightSpeedTime, value);
            }
        }

        private double thicknessLimit;

        /// <summary>
        /// 人工输入厚度与自动测量出的差值进行对比
        /// </summary>
        [ParameterInfo("参数维护", "动作角度参数", "自动对焦加工物厚度检测量限值")]
        public double ThicknessLimit
        {
            get => thicknessLimit;
            set
            {
                this.SetParameterValue(ref thicknessLimit, value);
            }
        }

        private InspectionMode inspectionMode;

        /// <summary>
        /// 料盒检测
        /// </summary>
        [ParameterInfo("参数维护", "用户设定", "Inspection检测方式")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_246", ERegisterType.IntToBool)]
        public InspectionMode InspectionMode
        {
            get => inspectionMode;
            set
            {
                this.SetParameterValue(ref inspectionMode, value);
            }
        }

        private bool _isShowYLine;

        /// <summary>
        /// Y方向电子线显示
        /// </summary>
        [ParameterInfo("参数维护", "用户设定", "Y方向电子线显示")]
        public bool IsShowYLine
        {
            get => _isShowYLine;
            set
            {
                this.SetParameterValue(ref _isShowYLine, value);
            }
        }

        private bool _isShowCutLine;
        /// <summary>
        /// 双实线显示
        /// </summary>
        [ParameterInfo("参数维护", "用户设定", "双实线显示")]
        public bool IsShowCutLine
        {
            get => _isShowCutLine;
            set
            {
                this.SetParameterValue(ref _isShowCutLine, value);
            }
        }


        private bool _isTargetIndependent;

        /// <summary>
        /// 切割位置独立(Z2)
        /// </summary>
        [ParameterInfo("参数维护", "用户设定", "切割位置独立(Z2)")]
        public bool IsTargetIndependent
        {
            get => _isTargetIndependent;
            set
            {
                this.SetParameterValue(ref _isTargetIndependent, value);
            }
        }

        /// <summary>
        /// Cim系统里类型
        /// </summary>
        public ESemiType SemiVersion { get; set; } = ESemiType.Semi300;

        public IParameterItem Clone()
        {
           return this.MemberwiseClone() as IParameterItem;
        }
    }

    /// <summary>
    /// BBD发生后执行动作类型
    /// </summary>
    public enum BBDCheckAction : int
    {
        /// <summary>
        /// 停止
        /// </summary>
        Stop = 0,

        /// <summary>
        /// 重新检查
        /// </summary>
        ReCheck = 1,
    }

    /// <summary>
    /// 破刀后开始位置
    /// </summary>
    public enum BBDErrorAction : int
    {
        /// <summary>
        /// 当前刀
        /// </summary>
        CurrentCutLine=0,
        /// <summary>
        /// 下一刀
        /// </summary>
        NextCutLine,
    }

    /// <summary>
    /// 装片方向
    /// </summary>
    public enum FrameLoadDirection
    {
        /// <summary>
        /// 顶端
        /// </summary>
        Top=0,
        /// <summary>
        /// 底端
        /// </summary>
        Bottom=1,
    }

    /// <summary>
    /// 寿命报警后动作
    /// </summary>
    public enum BladeFinishAlarm
    {
        /// <summary>
        /// 继续
        /// </summary>
        Continue,
        /// <summary>
        /// 停止
        /// </summary>
        Stop,
    }

    /// <summary>
    /// Frame检测方式
    /// </summary>
    public enum FrameCheck
    {
        /// <summary>
        /// mapping
        /// </summary>
        Mapping,

        /// <summary>
        /// 逐层扫描
        /// </summary>
        Sensor,

        /// <summary>
        /// Clamp扫描方式
        /// </summary>
        Clamp,
    }

    /// <summary>
    /// 急停触发后动作
    /// </summary>
    public enum CutAfterEmo
    {
        /// <summary>
        /// 当前
        /// </summary>
        Current,
        /// <summary>
        /// 下一个
        /// </summary>
        Next,
    }

    public enum CleanMoveDry
    {
        /// <summary>
        /// 总是
        /// </summary>
        Always,

        /// <summary>
        /// 一次
        /// </summary>
        Once,
    }

    /// <summary>
    /// Inspection检测方式
    /// </summary>
    public enum InspectionMode
    {
        /// <summary>
        /// 停止
        /// </summary>
        Stop,

        /// <summary>
        /// 继续
        /// </summary>
        Continue,
    }
}
