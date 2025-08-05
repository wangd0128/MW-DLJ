using MaxWellData;
using MwFramework.ManagerService;
using MXSDC2023.Models.Parameter.System.Equipment;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 设备参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class EquipmentParameter : ParameterBase, ICloneable
    {
        /// <summary>
        /// 对准参数其他
        /// </summary>
        public AlignOtherParameter AlignOtherItem { get; set; } = new AlignOtherParameter();

        /// <summary>
        /// Sub C/T测高参数
        /// </summary>
        [NeedFindSubPropertys]
        public SubCTEQParameter SubCTEQParameter { get; set; } = new SubCTEQParameter();

        /// <summary>
        /// 测高位置参数
        /// </summary>
        [NeedFindSubPropertys]
        public SetupPositionParameter SetupPosParameter { get; set; } = new SetupPositionParameter();

        /// <summary>
        /// 原点偏移参数
        /// </summary>
        [NeedFindSubPropertys]
        public OriginOffsetParameter OriginOffsetParameter { get; set; } = new OriginOffsetParameter();

        /// <summary>
        /// 设备信息参数
        /// </summary>
        [NeedFindSubPropertys]
        public EquipmentInfoParameter EquipmentInfoItem { get; set; } = new EquipmentInfoParameter();

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public object Clone()
        {
            EquipmentParameter cloneItem = new EquipmentParameter()
            {
                AlignOtherItem = AlignOtherItem.Clone() as AlignOtherParameter,
                SubCTEQParameter = SubCTEQParameter.Clone() as SubCTEQParameter,
                SetupPosParameter = SetupPosParameter.Clone() as SetupPositionParameter,
                OriginOffsetParameter = OriginOffsetParameter.Clone() as OriginOffsetParameter,
                EquipmentInfoItem = EquipmentInfoItem.Clone() as EquipmentInfoParameter,
            };
            return cloneItem;
        }

        /// <summary>
        /// 复制
        /// </summary>
        /// <param name="source">目标数据</param>
        public override void Copy(IParameter source)
        {
            EquipmentParameter copy = source as EquipmentParameter;
            if (copy != null)
            {
                AlignOtherItem = copy.AlignOtherItem.Clone() as AlignOtherParameter;
                SubCTEQParameter = copy.SubCTEQParameter.Clone() as SubCTEQParameter;
                SetupPosParameter = copy.SetupPosParameter.Clone() as SetupPositionParameter;
                OriginOffsetParameter = copy.OriginOffsetParameter.Clone() as OriginOffsetParameter;
                EquipmentInfoItem = copy.EquipmentInfoItem.Clone() as EquipmentInfoParameter;
            }
        }

    }

    /// <summary>
    /// 对位其他
    /// </summary>
    public class AlignOtherParameter : ParameterObservable, IParameterItem
    {
        private int _markerDelayed = 1000;

        /// <summary>
        /// Marker点匹配延时
        /// </summary>
        [ParameterInfo("设备参数", "对准参数其他", "Marker点匹配延时")]
        public int MarkerDelayed
        {
            get => _markerDelayed;
            set
            {
                this.SetParameterValue(ref _markerDelayed, value);
            }
        }

        private int _delayTime = 100;

        /// <summary>
        /// 对位延时
        /// </summary>
        [ParameterInfo("设备参数", "对准参数其他", "对位延时")]
        public int DelayTime
        {
            get => this._delayTime;
            set
            {
                this.SetParameterValue(ref _delayTime, value);
            }
        }

        private bool _isKerfCheckSaveImage = false;

        /// <summary>
        /// KerfCheck存图
        /// </summary>
        [ParameterInfo("设备参数", "对准参数其他", "KerfCheck存图")]
        public bool IsKerfCheckSaveImage
        {
            get
            {
                return _isKerfCheckSaveImage;
            }

            set
            {
                this.SetParameterValue(ref _isKerfCheckSaveImage, value);
            }
        }

        private bool _isPatternErrorSaveImage = false;

        /// <summary>
        /// 识别失败存图
        /// </summary>
        [ParameterInfo("设备参数", "对准参数其他", "识别失败存图")]
        public bool IsPatternErrorSaveImage
        {
            get { return _isPatternErrorSaveImage; }
            set { this.SetParameterValue(ref _isPatternErrorSaveImage, value); }
        }

        private bool _isHighAlignSaveImage = false;

        /// <summary>
        /// 高配拉直存图
        /// </summary>
        [ParameterInfo("设备参数", "对准参数其他", "高倍拉直存图")]
        public bool IsHighAlignSaveImage
        {
            get { return _isHighAlignSaveImage; }
            set { this.SetParameterValue(ref _isHighAlignSaveImage, value); }
        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as AlignOtherParameter;
        }
    }

    /// <summary>
    /// 原点偏移参数
    /// </summary>
    public class OriginOffsetParameter : ParameterObservable, IParameterItem
    {
        private double cassetteOriginOffset = 0;

        /// <summary>
        /// 料盒原点偏移
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "料盒原点偏移")]
        public double CassetteOriginOffset
        {
            get { return cassetteOriginOffset; }
            set
            {
                SetParameterValue(ref cassetteOriginOffset, value);
            }
        }

        private double upOriginOffset = 0;

        /// <summary>
        /// 上手臂原点偏移
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "上手臂原点偏移")]
        public double UpOriginOffset
        {
            get { return upOriginOffset; }
            set
            {
                SetParameterValue(ref upOriginOffset, value);
            }
        }

        private double lowerXOriginOffset = 0;

        /// <summary>
        /// 下手臂X轴原点偏移
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "下手臂X轴原点偏移")]
        public double LowerXOriginOffset
        {
            get { return lowerXOriginOffset; }
            set
            {
                SetParameterValue(ref lowerXOriginOffset, value);
            }
        }

        private double y1OriginOffset = 0;

        /// <summary>
        /// Y1轴原点偏移
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "Y1轴原点偏移")]
        public double Y1OriginOffset
        {
            get { return y1OriginOffset; }
            set
            {
                SetParameterValue(ref y1OriginOffset, value);
            }
        }

        private double y2OriginOffset = 0;

        /// <summary>
        /// Y2轴原点偏移
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "Y2轴原点偏移")]
        public double Y2OriginOffset
        {
            get { return y2OriginOffset; }
            set
            {
                SetParameterValue(ref y2OriginOffset, value);
            }
        }

        private double z1OriginOffset = 0;

        /// <summary>
        /// Z1轴原点偏移
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "Z1轴原点偏移")]
        public double Z1OriginOffset
        {
            get { return z1OriginOffset; }
            set
            {
                SetParameterValue(ref z1OriginOffset, value);
            }
        }

        private double z2OriginOffset = 0;

        /// <summary>
        /// Z2轴原点偏移
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "Z2轴原点偏移")]
        public double Z2OriginOffset
        {
            get { return z2OriginOffset; }
            set
            {
                SetParameterValue(ref z2OriginOffset, value);
            }
        }

        private double lowerZOriginOffset = 0;

        /// <summary>
        /// 下手臂Z轴原点偏移
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "下手臂Z轴原点偏移")]
        public double LowerZOriginOffset
        {
            get { return lowerZOriginOffset; }
            set
            {
                SetParameterValue(ref lowerZOriginOffset, value);
            }
        }

        private double thetaOriginOffset = 0;

        /// <summary>
        /// Theta轴原点偏移
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "Theta轴原点偏移")]
        public double ThetaOriginOffset
        {
            get { return thetaOriginOffset; }
            set
            {
                SetParameterValue(ref thetaOriginOffset, value);
            }
        }

        private double xOriginOffset = 0;

        /// <summary>
        /// X轴原点偏移
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "X轴原点偏移")]
        public double XOriginOffset
        {
            get { return xOriginOffset; }
            set
            {
                SetParameterValue(ref xOriginOffset, value);
            }
        }

        private double cleanOriginOffset = 0;

        /// <summary>
        /// 清洗旋转轴原点偏移
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "清洗旋转轴原点偏移")]
        public double CleanOriginOffset
        {
            get { return cleanOriginOffset; }
            set
            {
                SetParameterValue(ref cleanOriginOffset, value);
            }
        }

        private double cleanOriginOffset1 = 0;

        /// <summary>
        /// 清洗摆臂轴原点偏移
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "清洗摆臂轴原点偏移")]
        public double CleanOriginOffset1
        {
            get { return cleanOriginOffset1; }
            set
            {
                SetParameterValue(ref cleanOriginOffset1, value);
            }
        }

        private double _cutUnloadedOffsetX = 0;

        /// <summary>
        /// 切割下料位置补偿
        /// </summary>
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_133")]
        [ParameterInfo("设备参数", "设备信息参数", "切割下料位置补偿")]
        public double CutUnloadedOffsetX
        {
            get => this._cutUnloadedOffsetX;
            set
            {
                SetParameterValue(ref _cutUnloadedOffsetX, value);
            }
        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as OriginOffsetParameter;
        }
    }

    /// <summary>
    /// 设备信息参数
    /// </summary>
    public class EquipmentInfoParameter : ParameterObservable, IParameterItem
    {

        private string _manufacturedNo;
        /// <summary>
        /// 设备序列号
        /// </summary>
        public string ManufacturedNo
        {
            get => this._manufacturedNo;
            set
            {
                this._manufacturedNo = value;
                OnPropertyChanged(nameof(ManufacturedNo));
            }
        }
        private string _pLCNo;
        /// <summary>
        /// PLC版本号
        /// </summary>
        public string PLCNo
        {
            get => this._pLCNo;
            set
            {
                this._pLCNo = value;
                OnPropertyChanged(nameof(PLCNo));
            }
        }

        private double _distanceZ1Z2 = -94;
        /// <summary>
        /// Y1-Y2原点距离
        /// </summary>
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_60")]
        [ParameterInfo("设备参数", "设备信息参数", "Y1-Y2原点距离")]
        public double DistanceZ1Z2
        {
            get => _distanceZ1Z2;
            set
            {
                SetParameterValue(ref _distanceZ1Z2, value);
            }
        }

        private double _distanceBetweenY1Y2 = 28;
        /// <summary>
        /// Y1-Y2最小轴间距
        /// </summary>
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_61")]
        [ParameterInfo("设备参数", "设备信息参数", "Y1-Y2最小轴间距")]
        public double DistanceBetweenY1Y2
        {
            get => _distanceBetweenY1Y2;
            set
            {
                SetParameterValue(ref _distanceBetweenY1Y2, value);
            }
        }

        private double _uvRatedPower = 800;
        /// <summary>
        /// UV额定功率
        /// </summary>
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_160")]
        [ParameterInfo("设备参数", "设备信息参数", "UV额定功率")]
        public double UVRatedPower
        {
            get => _uvRatedPower;
            set
            {
                SetParameterValue(ref _uvRatedPower, value);
            }
        }

        private double _uvLight = 100;
        /// <summary>
        /// UV照射功率
        /// </summary>
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_161")]
        [ParameterInfo("设备参数", "设备信息参数", "UV照射功率")]
        public double UVLight
        {
            get => _uvLight;
            set
            {
                SetParameterValue(ref _uvLight, value);
            }
        }

        private double _nozzleToST = 49;
        /// <summary>
        /// Nozzle-清洗台中心角度
        /// </summary>
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_36")]
        [ParameterInfo("设备参数", "设备信息参数", "Nozzle-清洗台中心角度")]
        public double NozzleToST
        {
            get => _nozzleToST;
            set
            {
                SetParameterValue(ref _nozzleToST, value);
            }
        }

        private double _airCurtainStartPos_Inch12 = 450;
        /// <summary>
        /// 过气帘起始位置
        /// </summary>
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_35", ERegisterType.Default, true)]
#if Inch_8
        [ParameterInfo("设备参数", "设备信息参数", "8寸过气帘起始位置")]
#else
        [ParameterInfo("设备参数", "设备信息参数", "12寸过气帘起始位置")]
#endif
        public double AirCurtainStartPos_Inch12
        {
            get => _airCurtainStartPos_Inch12;
            set
            {
                SetParameterValue(ref _airCurtainStartPos_Inch12, value);
            }
        }

        private double _airCurtainPassagePos_Inch12 = 220;

        /// <summary>
        /// 通过气帘的位置
        /// </summary>
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_37", ERegisterType.Default, true)]
#if Inch_8
        [ParameterInfo("设备参数", "设备信息参数", "8寸通过气帘的位置")]
#else
        [ParameterInfo("设备参数", "设备信息参数", "12寸通过气帘的位置")]
#endif
        public double AirCurtainPassagePos_Inch12
        {
            get => _airCurtainPassagePos_Inch12;
            set
            {
                SetParameterValue(ref _airCurtainPassagePos_Inch12, value);
            }
        }

        private double _airCurtainStartPos_Inch8 = 450;
        /// <summary>
        /// 过气帘起始位置
        /// </summary>
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_35", ERegisterType.Default, true)]
#if Inch_8
        [ParameterInfo("设备参数", "设备信息参数", "6寸过气帘起始位置")]
#else
        [ParameterInfo("设备参数", "设备信息参数", "8寸过气帘起始位置")]
#endif
        public double AirCurtainStartPos_Inch8
        {
            get => _airCurtainStartPos_Inch8;
            set
            {
                SetParameterValue(ref _airCurtainStartPos_Inch8, value);
            }
        }

        private double _airCurtainPassagePos_Inch8 = 220;
        /// <summary>
        /// 通过气帘的位置
        /// </summary>
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_37", ERegisterType.Default, true)]
#if Inch_8
        [ParameterInfo("设备参数", "设备信息参数", "6寸通过气帘的位置")]
#else
        [ParameterInfo("设备参数", "设备信息参数", "8寸通过气帘的位置")]
#endif
        public double AirCurtainPassagePos_Inch8
        {
            get => _airCurtainPassagePos_Inch8;
            set
            {
                SetParameterValue(ref _airCurtainPassagePos_Inch8, value);
            }
        }

        private double _flangeDressingZLimit = 0;
        /// <summary>
        /// 法兰修整时Z轴下降极限
        /// </summary>
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_62")]
        [ParameterInfo("设备参数", "设备信息参数", "法兰修整时Z轴下降极限")]
        public double FlangeDressingZLimit
        {
            get => _flangeDressingZLimit;
            set
            {
                SetParameterValue(ref _flangeDressingZLimit, value);
            }
        }

        private double _ctLoadAngle = 0;
        /// <summary>
        /// 工作台上料角度
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "工作台上料角度")]
        public double CTLoadAngle
        {
            get => _ctLoadAngle;
            set
            {
                SetParameterValue(ref _ctLoadAngle, value);
            }
        }

        private double _spinerRevLimit = 6000;
        /// <summary>
        /// 主轴转速下限值
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "主轴转速下限值")]
        public double SpinnerRevLimit
        {
            get => _spinerRevLimit;
            set
            {
                SetParameterValue(ref _spinerRevLimit, value);
            }
        }

        private double _ratedCurrent = 14.69;
        /// <summary>
        /// 主轴额定电流
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "主轴额定电流")]
        public double RatedCurrent
        {
            get => _ratedCurrent;
            set
            {
                SetParameterValue(ref _ratedCurrent, value);
            }
        }

        private double _bladeToBaseTableCenterX = 0;
        /// <summary>
        /// 刀在台盘中心x轴坐标位置
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "刀在台盘中心x轴坐标位置")]
        public double BladeToBaseTableCenterX
        {
            get => _bladeToBaseTableCenterX;
            set
            {
                SetParameterValue(ref _bladeToBaseTableCenterX, value);
            }
        }

        private double _bladeToBaseTableCenterY1 = 0;
        /// <summary>
        /// 刀在台盘中心Y1轴坐标位置
        /// </summary
        [ParameterInfo("设备参数", "设备信息参数", "刀在台盘中心Y1轴坐标位置")]
        public double BladeToBaseTableCenterY1
        {
            get => _bladeToBaseTableCenterY1;
            set
            {
                SetParameterValue(ref _bladeToBaseTableCenterY1, value);
            }
        }

        private double _bladeToBaseTableCenterY2 = 0;
        /// <summary>
        /// 刀在台盘中心Y2轴坐标位置
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "刀在台盘中心Y2轴坐标位置")]
        public double BladeToBaseTableCenterY2
        {
            get => _bladeToBaseTableCenterY2;
            set
            {
                SetParameterValue(ref _bladeToBaseTableCenterY2, value);
            }
        }

        private double _dressingPosX = 0;
        /// <summary>
        /// 法兰修整位置X
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "法兰修整位置X")]
        public double DressingPosX
        {
            get => _dressingPosX;
            set
            {
                SetParameterValue(ref _dressingPosX, value);
            }
        }

        private double _dressingPosY1 = 0;
        /// <summary>
        /// 法兰修整位置Y1
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "法兰修整位置Y1")]
        public double DressingPosY1
        {
            get => _dressingPosY1;
            set
            {
                SetParameterValue(ref _dressingPosY1, value);
            }
        }

        private double _dressingPosY2 = 0;
        /// <summary>
        /// 法兰修整位置Y2
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "法兰修整位置Y2")]
        public double DressingPosY2
        {
            get => _dressingPosY2;
            set
            {
                SetParameterValue(ref _dressingPosY2, value);
            }
        }

        private double _dressingPosZ1 = 0;
        /// <summary>
        /// 法兰修整位置Z1
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "法兰修整位置Z1")]
        public double DressingPosZ1
        {
            get => _dressingPosZ1;
            set
            {
                SetParameterValue(ref _dressingPosZ1, value);
            }
        }

        private double _dressingPosZ2 = 0;
        /// <summary>
        /// 法兰修整位置Z2
        /// </summary>
        [ParameterInfo("设备参数", "设备信息参数", "法兰修整位置Z2")]
        public double DressingPosZ2
        {
            get => _dressingPosZ2;
            set
            {
                SetParameterValue(ref _dressingPosZ2, value);
            }
        }

        private double _reclaimingXSafeDistance1 = 0;

        /// <summary>
        /// 搬运轴安全距离1
        /// </summary>
        [ParameterInfo("设备参数", "搬运轴安全距离", "安全距离1")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_108")]
        public double ReclaimingXSafeDistance1
        {
            get => _reclaimingXSafeDistance1;
            set
            {
                SetParameterValue(ref _reclaimingXSafeDistance1, value);
            }
        }

        private double _reclaimingXSafeDistance2 = 0;

        /// <summary>
        /// 搬运轴安全距离2
        /// </summary>
        [ParameterInfo("设备参数", "搬运轴安全距离", "安全距离2")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_109")]
        public double ReclaimingXSafeDistance2
        {
            get => _reclaimingXSafeDistance2;
            set
            {
                SetParameterValue(ref _reclaimingXSafeDistance2, value);
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as EquipmentInfoParameter;
        }
    }
}
