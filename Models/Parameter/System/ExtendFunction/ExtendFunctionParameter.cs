using MaxWellData;
using MwFramework.ManagerService;
using MXSDC2023.Models.Parameter.System.ExtendFunction;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 扩展功能参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class ExtendFunctionParameter : ParameterBase
    {
        /// <summary>
        /// 测高安全参数
        /// </summary>
        public SetupSafeParameter SetupSafeItem { get; set; } = new SetupSafeParameter();

        /// <summary>
        /// Index检查参数
        /// </summary>
        public IndexCheckParameter IndexCheckItem { get; set; } = new IndexCheckParameter();

        /// <summary>
        /// 子磨刀台测高参数
        /// </summary>
        public SubCTSetupParameterItem SubCTSetupItem { get; set; } = new SubCTSetupParameterItem();

        /// <summary>
        /// 胶膜基准线校准参数
        /// </summary>
        public AdhesiveFilmParameter AdhesiveFilmItem { get; set; } = new AdhesiveFilmParameter();

        /// <summary>
        /// 子磨刀台磨刀参数
        /// </summary>
        [NeedFindSubPropertys]
        public SubCTExParameter SubCTExItem { get; set; } = new SubCTExParameter();

        /// <summary>
        /// 扫码枪参数
        /// </summary>
        [NeedFindSubPropertys]
        public ScannerParameter ScannerItem { get; set; } = new ScannerParameter();

        /// <summary>
        /// 离子风参数
        /// </summary>
        [NeedFindSubPropertys]
        public IonizerWindParameter IonizerWindParameter { get; set; } = new IonizerWindParameter();

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <param name="source">源</param>
        public override void Copy(IParameter source)
        {
            ExtendFunctionParameter generalParameter = source as ExtendFunctionParameter;
            if (generalParameter != null)
            {
                SetupSafeItem = generalParameter.SetupSafeItem.Clone() as SetupSafeParameter;
                IndexCheckItem = generalParameter.IndexCheckItem.Clone() as IndexCheckParameter;
                SubCTSetupItem = generalParameter.SubCTSetupItem.Clone() as SubCTSetupParameterItem;
                AdhesiveFilmItem = generalParameter.AdhesiveFilmItem.Clone() as AdhesiveFilmParameter;
                SubCTExItem = generalParameter.SubCTExItem.Clone() as SubCTExParameter;
                IonizerWindParameter = generalParameter.IonizerWindParameter.Clone() as IonizerWindParameter;
                ScannerItem = generalParameter.ScannerItem.Clone() as ScannerParameter;
            }
        }
    }

    /// <summary>
    /// 子磨刀台扩展参数
    /// </summary>
    public class SubCTExParameter : ParameterObservable, IParameterItem
    {
        private int _vacuumCheckTime = 3;
        ///// <summary>
        ///// 真空检查时间s
        ///// </summary>
        //[ParameterInfo("扩展功能一", "Sub C/T", "真空检查时间")]
        //[PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_126")]
        //public int SubCTVacuumCheckTime
        //{
        //    get => _vacuumCheckTime; 
        //    set
        //    {
        //        this.SetParameterValue(ref _vacuumCheckTime, value);
        //    }
        //}

        private double _blowTime = 1;
        /// <summary>
        /// 吹气时间
        /// </summary>
        [ParameterInfo("扩展功能一", "Sub C/T", "吹气时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_125")]
        public double BlowTime
        {
            get => _blowTime; 
            set
            {
                this.SetParameterValue(ref _blowTime, value);
            }
        }

        private double _boardChangeX = 0;
        /// <summary>
        /// 磨刀板更换位置
        /// </summary>
        [ParameterInfo("扩展功能一", "Sub C/T", "磨刀板更换位置")]
        public double BoardChangeX
        {
            get => _boardChangeX; 
            set
            {
                this.SetParameterValue(ref _boardChangeX, value);
            }
        }

        private double _clearanceStartX = 5;
        /// <summary>
        /// X方向开始位置外扩
        /// </summary>
        [ParameterInfo("扩展功能一", "Sub C/T", "X轴开始间隙")]
        public double SubCTClearanceStartX
        {
            get => _clearanceStartX; 
            set
            {
                this.SetParameterValue(ref _clearanceStartX, value);
            }
        }        

        private double _clearanceEndX = 3;
        /// <summary>
        /// X方向结束位置外扩
        /// </summary>
        [ParameterInfo("扩展功能一", "Sub C/T", "X轴结束间隙")]
        public double SubCTClearanceEndX
        {
            get => _clearanceEndX; 
            set
            {
                this.SetParameterValue(ref _clearanceEndX, value);
            }
        }         

        private double _clearanceY = 0;
        /// <summary>
        /// Y方向内缩
        /// </summary>
        [ParameterInfo("扩展功能一", "Sub C/T", "Y轴内缩距离")]
        public double SubCTClearanceY
        {
            get => _clearanceY; set
            {
                this.SetParameterValue(ref _clearanceY, value);
            }
        }

        public IParameterItem Clone()
        {
           return this.MemberwiseClone() as IParameterItem;
        }
    }

    /// <summary>
    /// 测高安全参数
    /// </summary>
    public class SetupSafeParameter :ParameterObservable, IParameterItem
    {
        #region 测高安全参数
        private bool _setupCheckEnable = false;
        /// <summary>
        /// 是否启用台盘测高前安全检测
        /// </summary>
        [ParameterInfo("扩展功能三", "测高安全扩展参数", "是否启用")]
        public bool SetupCheckEnable
        {
            get => _setupCheckEnable; set
            {
                this.SetParameterValue(ref _setupCheckEnable, value);
            }
        }

        private double _setupChekcPos_Z = 0;
        /// <summary>
        /// 测高安全位置Z
        /// </summary>
        [ParameterInfo("扩展功能三", "测高安全扩展参数", "Z")]
        public double SetupChekcPos_Z
        {
            get => _setupChekcPos_Z; set
            {
                this.SetParameterValue(ref _setupChekcPos_Z, value);
            }
        }

        private double _setupChekcPos_X = 0;
        /// <summary>
        /// 测高安全位置X
        /// </summary>
        [ParameterInfo("扩展功能三", "测高安全扩展参数", "X")]
        public double SetupChekcPos_X
        {
            get => _setupChekcPos_X; set
            {
                this.SetParameterValue(ref _setupChekcPos_X, value);
            }
        }

        private double _setupChekcPos_Y = 0;
        /// <summary>
        /// 测高安全位置Y
        /// </summary>
        [ParameterInfo("扩展功能三", "测高安全扩展参数", "Y")]
        public double SetupChekcPos_Y
        {
            get => _setupChekcPos_Y; set
            {
                this.SetParameterValue(ref _setupChekcPos_Y, value);
            }
        }

        private double _setupChekcPos_Theta = 0;
        /// <summary>
        /// 测高安全位置Y
        /// </summary>
        [ParameterInfo("扩展功能三", "测高安全扩展参数", "Theta")]
        public double SetupChekcPos_Theta
        {
            get => _setupChekcPos_Theta; set
            {
                this.SetParameterValue(ref _setupChekcPos_Theta, value);
            }
        }

        #endregion

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as SetupSafeParameter;
        }
    }

    /// <summary>
    /// Index检查参数
    /// </summary>
    public class IndexCheckParameter : ParameterObservable, IParameterItem
    {
        private int _firstCheckForPiece;

        /// <summary>
        /// index 检查首次
        /// </summary>
        [ParameterInfo("扩展功能三", "Index检查参数", "Index检查 首次")]
        public int FirstCheckForPiece
        {
            get => _firstCheckForPiece;
            set
            {
                this.SetParameterValue(ref _firstCheckForPiece, value);
            }
        }

        private int _frequenceCheckForPiece = 0;

        /// <summary>
        /// index 检查频率
        /// </summary>
        [ParameterInfo("扩展功能三", "Index检查参数", "index检查 频率")]
        public int FrequenceCheckForPiece
        {
            get => _frequenceCheckForPiece;
            set
            {
                this.SetParameterValue(ref _frequenceCheckForPiece, value);
            }
        }

        private int _checkTimes = 0;

        /// <summary>
        /// index 检查数量
        /// </summary>
        [ParameterInfo("扩展功能三", "Index检查参数", "index检查 数量")]
        public int CheckTimes
        {
            get => _checkTimes;
            set
            {
                this.SetParameterValue(ref _checkTimes, value);
            }
        }

        private int _firstCheckForCutline;

        /// <summary>
        /// 检查刀数 首次
        /// </summary>
        [ParameterInfo("扩展功能三", "Index检查参数", "检查刀数 首次")]
        public int FirstCheckForCutline
        {
            get => _firstCheckForCutline;
            set
            {
                this.SetParameterValue(ref _firstCheckForCutline, value);
            }
        }

        private int _frequenceCheckForCutline = 0;

        /// <summary>
        /// 检查刀数 频率
        /// </summary>
        [ParameterInfo("扩展功能三", "Index检查参数", "检查刀数 频率")]
        public int FrequenceCheckForCutline
        {
            get => _frequenceCheckForCutline;
            set
            {
                this.SetParameterValue(ref _frequenceCheckForCutline, value);
            }
        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IndexCheckParameter;
        }
    }

    /// <summary>
    /// 离子风参数
    /// </summary>
    public class IonizerWindParameter : ParameterObservable, IParameterItem
    {
        private double ionizerUnloadSpeed = 50;

        /// <summary>
        /// 卸片速度
        /// </summary>
        [ParameterInfo("用户设定参数3", "离子风", "卸片速度")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_127")]
        public double IonizerUnloadSpeed
        {
            get => ionizerUnloadSpeed;
            set
            {
                this.SetParameterValue(ref ionizerUnloadSpeed, value);
            }
        }

        private double ionizerWaitTime = 0;

        /// <summary>
        /// 等待时间
        /// </summary>
        [ParameterInfo("用户设定参数3", "离子风", "等待时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_128")]
        public double IonizerWaitTime
        {
            get => ionizerWaitTime;
            set
            {
                this.SetParameterValue(ref ionizerWaitTime, value);
            }
        }

        private double ionizerCutToCleanWaitTime = 10;

        /// <summary>
        /// 工作-清洗台等待时间
        /// </summary>
        [ParameterInfo("用户设定参数3", "离子风", "工作-清洗台等待时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_129")]
        public double IonizerCutToCleanWaitTime
        {
            get => ionizerCutToCleanWaitTime;
            set
            {
                this.SetParameterValue(ref ionizerCutToCleanWaitTime, value);
            }
        }

        private double spinnerIonizerWaitTime = 5;

        /// <summary>
        /// 工作-清洗台等待时间
        /// </summary>
        [ParameterInfo("用户设定参数3", "离子风", "清洗位置离子风等待时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_130")]
        public double SpinnerIonizerWaitTime
        {
            get => spinnerIonizerWaitTime;
            set
            {
                this.SetParameterValue(ref spinnerIonizerWaitTime, value);
            }
        }

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <returns>拷贝的参数</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IonizerWindParameter;
        }
    }

    /// <summary>
    /// 扫码枪参数
    /// </summary>
    public class ScannerParameter : ParameterObservable, IParameterItem
    {
        private bool barcodeIsUsed = false;

        /// <summary>
        /// 是否开启
        /// </summary>
        [ParameterInfo("选配功能", "扫码枪", "是否开启")]
        public bool BarcodeIsUsed
        {
            get => barcodeIsUsed; set
            {
                this.SetParameterValue(ref barcodeIsUsed, value);
            }
        }

        private double retryTime = 0;

        /// <summary>
        /// 重扫次数
        /// </summary>
        [ParameterInfo("选配功能", "扫码枪", "重扫次数")]
        public double RetryTime
        {
            get => retryTime; set
            {
                this.SetParameterValue(ref retryTime, value);
            }
        }

        private double posLeft_8inch = 0;

        /// <summary>
        /// 8inch左边
        /// </summary>
        [ParameterInfo("选配功能", "扫码枪", "8inch左边")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_131")]
        public double PosLeft_8inch
        {
            get => posLeft_8inch; set
            {
                this.SetParameterValue(ref posLeft_8inch, value);
            }
        }

        private double posLeft_12inch = 0;

        /// <summary>
        /// 12inch左边
        /// </summary>
        [ParameterInfo("选配功能", "扫码枪", "12inch左边")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_132")]
        public double PosLeft_12inch
        {
            get => posLeft_12inch; set
            {
                this.SetParameterValue(ref posLeft_12inch, value);
            }
        }

        private double _scanMaxWaitingTime = 30;

        /// <summary>
        /// 扫码等待时间
        /// </summary>
        [ParameterInfo("选配功能", "扫码枪", "扫码等待时间")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_137")]
        public double ScanMaxWaitingTime
        {
            get => _scanMaxWaitingTime;
            set
            {
                this.SetParameterValue(ref _scanMaxWaitingTime, value);
            }
        }

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <returns>拷贝的参数</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as ScannerParameter;
        }
    }
}
