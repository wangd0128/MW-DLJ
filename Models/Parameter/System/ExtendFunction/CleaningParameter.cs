using MaxWellData;
using MwFramework.ManagerService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System.ExtendFunction
{
    /// <summary>
    /// 清洁参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class CleaningParameter : ParameterBase
    {
        /// <summary>
        /// 清洁参数
        /// </summary>
        [NeedFindSubPropertys]
        public CleaningParameterItem Item { get; set; } = new CleaningParameterItem();

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <param name="source">源</param>
        public override void Copy(IParameter source)
        {
            CleaningParameter parameter = source as CleaningParameter;
            if (parameter != null)
            {
                Item = parameter.Item.Clone() as CleaningParameterItem;
            }
        }
    }

    /// <summary>
    /// 清洁参数
    /// </summary>
    public class CleaningParameterItem : ParameterObservable, IParameterItem
    {
        private bool sTCleanEnable = false;
        private bool sTCleanBlowEnable = false;
        private bool cTCleanEnable = false;
        private bool cTCleanBlowEnable = false;
        private CleanMode cTCleanWay = CleanMode.Always;
        private bool cTCleanTheataEnable = false;
        private int sTCleanFrequency = 1;
        private int sTCleanTime = 10;
        private int sTCleanSpeed = 1000;
        private int sTCleanBlowTime = 10;
        private int sTCleanBlowSpeed = 1000;
        private CleanWay cleanWay = CleanWay.OnlyAirCurtain;
        private int cTCleanFrequency = 1;
        private int cTCleanNumber = 6;
        private int cTCleanSpeed = 200;
        private double xStartPosition = 0;
        private double xEndPosition = 0;
        private double vacuumPreTime = 0;
        private CleanMode sTCleanWay = CleanMode.Always;

        /// <summary>
        /// 清洁启用
        /// </summary>
        [ParameterInfo("选配功能", "S/T清洁参数", "清洁启用")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_205")]
        public bool STCleanEnable
        {
            get => sTCleanEnable; set
            {
                this.SetParameterValue(ref sTCleanEnable, value);
            }
        }

        /// <summary>
        /// 清洁启时台盘吹气启用
        /// </summary>
        [ParameterInfo("选配功能", "S/T清洁参数", "清洁启时台盘吹气启用")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_206")]
        public bool STCleanBlowEnable
        {
            get => sTCleanBlowEnable; set
            {
                this.SetParameterValue(ref sTCleanBlowEnable, value);
            }
        }

        /// <summary>
        /// 清洁频率设定
        /// </summary>
        [ParameterInfo("选配功能", "S/T清洁参数", "清洁频率设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_198", ERegisterType.EnumToInt)]
        public CleanMode STCleanWay
        {
            get => sTCleanWay; set
            {
                this.SetParameterValue(ref sTCleanWay, value);
            }
        }

        /// <summary>
        /// 清洁频率
        /// </summary>
        [ParameterInfo("选配功能", "S/T清洁参数", "清洁频率")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_185")]
        public int STCleanFrequency
        {
            get => sTCleanFrequency; set
            {
                this.SetParameterValue(ref sTCleanFrequency, value);
            }
        }

        /// <summary>
        /// 清洁清洗时间
        /// </summary>
        [ParameterInfo("选配功能", "S/T清洁参数", "清洁清洗时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_186")]
        public int STCleanTime
        {
            get => sTCleanTime; set
            {
                this.SetParameterValue(ref sTCleanTime, value);
            }
        }

        /// <summary>
        /// 清洁清洗转速
        /// </summary>
        [ParameterInfo("选配功能", "S/T清洁参数", "清洁清洗转速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_187")]
        public int STCleanSpeed
        {
            get => sTCleanSpeed; set
            {
                this.SetParameterValue(ref sTCleanSpeed, value);
            }
        }

        /// <summary>
        /// 清洁吹气时间
        /// </summary>
        [ParameterInfo("选配功能", "S/T清洁参数", "清洁吹气时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_188")]
        public int STCleanBlowTime
        {
            get => sTCleanBlowTime; set
            {
                this.SetParameterValue(ref sTCleanBlowTime, value);
            }
        }

        /// <summary>
        /// 清洁吹气转速
        /// </summary>
        [ParameterInfo("选配功能", "S/T清洁参数", "清洁吹气转速")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_189")]
        public int STCleanBlowSpeed
        {
            get => sTCleanBlowSpeed; set
            {
                this.SetParameterValue(ref sTCleanBlowSpeed, value);
            }
        }

        /// <summary>
        /// 清洁启用
        /// </summary>
        [ParameterInfo("选配功能", "C/T清洁参数", "清洁启用")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_210")]
        public bool CTCleanEnable
        {
            get => cTCleanEnable; set
            {
                this.SetParameterValue(ref cTCleanEnable, value);
            }
        }

        /// <summary>
        /// 清洁启时台盘吹气启用
        /// </summary>
        [ParameterInfo("选配功能", "C/T清洁参数", "清洁启时台盘吹气启用")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_211")]
        public bool CTCleanBlowEnable
        {
            get => cTCleanBlowEnable; set
            {
                this.SetParameterValue(ref cTCleanBlowEnable, value);
            }
        }

        /// <summary>
        /// 清洁时Theta旋转启用
        /// </summary>
        [ParameterInfo("选配功能", "C/T清洁参数", "清洁时Theta旋转启用")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_212")]
        public bool CTCleanTheataEnable
        {
            get => cTCleanTheataEnable; set
            {
                this.SetParameterValue(ref cTCleanTheataEnable, value);
            }
        }

        /// <summary>
        /// 清洁频率设定
        /// </summary>
        [ParameterInfo("选配功能", "C/T清洁参数", "清洁频率设定")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_199", ERegisterType.EnumToInt)]
        public CleanMode CTCleanWay
        {
            get => cTCleanWay; set
            {
                this.SetParameterValue(ref cTCleanWay, value);
            }
        }

        /// <summary>
        /// X轴起始位置
        /// </summary>
        [ParameterInfo("选配功能", "C/T清洁参数", "X轴起始位置")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_134")]
        public double XStartPosition
        {
            get => xStartPosition; set
            {
                this.SetParameterValue(ref xStartPosition, value);
            }
        }

        /// <summary>
        /// 清洁方式
        /// </summary>
        [ParameterInfo("选配功能", "C/T清洁参数", "清洁方式")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_194", ERegisterType.EnumToInt)]
        public CleanWay CleanWay
        {
            get => cleanWay; set
            {
                this.SetParameterValue(ref cleanWay, value);
            }
        }

        /// <summary>
        /// 清洁频率
        /// </summary>
        [ParameterInfo("选配功能", "C/T清洁参数", "清洁频率")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_195")]
        public int CTCleanFrequency
        {
            get => cTCleanFrequency; set
            {
                this.SetParameterValue(ref cTCleanFrequency, value);
            }
        }

        /// <summary>
        /// 清洁次数
        /// </summary>
        [ParameterInfo("选配功能", "C/T清洁参数", "清洁次数")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_196")]
        public int CTCleanNumber
        {
            get => cTCleanNumber; set
            {
                this.SetParameterValue(ref cTCleanNumber, value);
            }
        }

        /// <summary>
        /// X轴速度
        /// </summary>
        [ParameterInfo("选配功能", "C/T清洁参数", "X轴速度")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_197")]
        public int CTCleanSpeed
        {
            get => cTCleanSpeed; set
            {
                this.SetParameterValue(ref cTCleanSpeed, value);
            }
        }

        /// <summary>
        /// X轴结果位置
        /// </summary>
        [ParameterInfo("选配功能", "C/T清洁参数", "X轴结果位置")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_135")]
        public double XEndPosition
        {
            get => xEndPosition; set
            {
                this.SetParameterValue(ref xEndPosition, value);
            }
        }

        /// <summary>
        /// CT清洁真空预开启时间
        /// </summary>
        [ParameterInfo("选配功能", "C/T清洁参数", "CT清洁真空预开启时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_136")]
        public double VacuumPreTime
        {
            get => vacuumPreTime; set
            {
                this.SetParameterValue(ref vacuumPreTime, value);
            }
        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as CleaningParameterItem;
        }
    }

    /// <summary>
    /// 清洁方式
    /// </summary>
    public enum CleanWay
    {
        /// <summary>
        /// 仅气帘
        /// </summary>
        [Description("仅气帘")]
        OnlyAirCurtain = 0,

        /// <summary>
        /// 仅切割水
        /// </summary>
        [Description("仅切割水")]
        OnlyCutWater = 1,

        /// <summary>
        /// 气帘和水帘
        /// </summary>
        [Description("气帘和水帘")]
        CutWaterAndAirCurtain = 2,
    }

    /// <summary>
    /// 清洁频率设定
    /// </summary>
    public enum CleanMode
    {
        /// <summary>
        /// First
        /// </summary>
        [Description("First")]
        First = 0,

        /// <summary>
        /// Always
        /// </summary>
        [Description("Always")]
        Always = 1,

        /// <summary>
        /// First+Every
        /// </summary>
        [Description("First+Every")]
        FirstAndEvery = 2,

        /// <summary>
        /// Every
        /// </summary>
        [Description("Every")]
        Every = 3,
    }
}
