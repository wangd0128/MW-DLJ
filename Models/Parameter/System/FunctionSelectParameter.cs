using MwFramework.ManagerService;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stylet;
using Maxwell.SemiFramework.SecsGem;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 用户功能选择参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class FunctionSelectParameter : ParameterBase
    {
        [NeedFindSubPropertys]
        public FunctionSelectParameterItem Item { get; set; } = new FunctionSelectParameterItem();

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <param name="source">源</param>
        public override void Copy(IParameter source)
        {
            FunctionSelectParameter setting = source as FunctionSelectParameter;
            if (setting != null)
            {
                Item = setting.Item.Clone() as FunctionSelectParameterItem;
            }
        }
    }

    /// <summary>
    /// 用户功能选择配置
    /// </summary>
    public class FunctionSelectParameterItem : ParameterObservable, IParameterItem
    {
        private string GetDescription(bool value)
        {
            return value ? "Open" : "Close";
        }

        private bool _alignAutoFocus = true;

        /// <summary>
        /// 对位自动对焦
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "对准自动聚焦")]
        public bool AlignAutoFocus
        {
            get => _alignAutoFocus;
            set
            {
                this.SetParameterValue(ref _alignAutoFocus, value, GetDescription);
            }
        }

        private bool _alignIsWork = true;

        /// <summary>
        /// 是否开启对准
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "对准")]
        public bool AlignIsWork
        {
            get => _alignIsWork;
            set
            {
                this.SetParameterValue(ref _alignIsWork, value, GetDescription);
            }
        }

        private bool _cutIsWork = true;

        /// <summary>
        /// 切割启用
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "切割")]
        [PLCRegisterAddress("SDC_CMD", "SDC_CMD_Struct_Block", "Cut")]
        public bool CutIsWork
        {
            get => _cutIsWork;
            set
            {
                if (!value)
                {
                    this.CleanIsWork = true;
                }

                this.SetParameterValue(ref _cutIsWork, value, GetDescription);
            }
        }

        private bool _cleanIsWork = true;

        /// <summary>
        /// 清洗
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "清洗")]
        [PLCRegisterAddress("SDC_CMD", "SDC_CMD_Struct_Block", "Clean")]
        public bool CleanIsWork
        {
            get => _cleanIsWork;
            set
            {
                if (!value)
                {
                    this.CutIsWork = true;
                }

                this.SetParameterValue(ref _cleanIsWork, value, GetDescription);
            }
        }

        private bool _axis_Main_1IsWork = true;

        /// <summary>
        /// 主轴1启用
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "主轴1")]
        public bool Axis_Main_1IsWork
        {
            get => this._axis_Main_1IsWork;
            set
            {
                if (!value)
                {
                    this.Axis_Main_2IsWork = true;
                }

                this.SetParameterValue(ref _axis_Main_1IsWork, value, GetDescription);
            }
        }

        private bool _axis_Main_2IsWork = true;

        /// <summary>
        /// 主轴2启用
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "主轴2")]
        public bool Axis_Main_2IsWork
        {
            get => this._axis_Main_2IsWork;
            set
            {
                if (!value)
                {
                    this.Axis_Main_1IsWork = true;
                }

                this.SetParameterValue(ref _axis_Main_2IsWork, value, GetDescription);
            }
        }

        private bool _z1BBDIsWork = true;

        /// <summary>
        /// 主轴1破刀启用
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "Z1BBD")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_222")]
        public bool Z1BBDIsWork
        {
            get
            {
                return _z1BBDIsWork;
            }

            set
            {
                this.SetParameterValue(ref _z1BBDIsWork, value, GetDescription);
            }
        }

        private bool _z2BBDIsWork = true;

        /// <summary>
        /// 主轴2破刀启用
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "Z2BBD")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_223")]
        public bool Z2BBDIsWork
        {
            get => _z2BBDIsWork;
            set
            {
                this.SetParameterValue(ref _z2BBDIsWork, value, GetDescription);
            }
        }

        private bool _nCSIsWork = true;

        /// <summary>
        /// 启用自动测高
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "NCS")]
        public bool NCSIsWork
        {
            get => _nCSIsWork;
            set
            {
                // 自动测高保持True
                value = value || true;

                this.SetParameterValue(ref _nCSIsWork, value, GetDescription);
            }
        }

        private bool _uVisWork = false;

        /// <summary>
        /// 启用UV(写入PLC)
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "UV")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_115")]
        public bool UVIsWork
        {
            get => _uVisWork;
            set
            {
                this.SetParameterValue(ref _uVisWork, value, GetDescription);
            }
        }

        //NCS中刀片吹气常开

        private bool _ncsBladeBlowAlways = false;

        /// <summary>
        /// NCS中刀片吹气常开(写入PLC)
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "NCS中刀片吹气常开")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_224")]
        public bool NcsBladeBlowAlways
        {
            get => _ncsBladeBlowAlways;
            set
            {
                this.SetParameterValue(ref _ncsBladeBlowAlways, value, GetDescription);
            }
        }

        private bool _ncsBlowAlways = false;

        /// <summary>
        /// NCS中刀片吹气常开(写入PLC)
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "NCS中NCS吹气常开")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_225")]
        public bool NcsBlowAlways
        {
            get => _ncsBlowAlways;
            set
            {
                this.SetParameterValue(ref _ncsBlowAlways, value, GetDescription);
            }
        }

        private bool _barcodeIsWork = false;

        /// <summary>
        /// 启用扫码
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "扫码枪")]
        public bool BarcodeIsWork
        {
            get => _barcodeIsWork;
            set
            {
                this.SetParameterValue(ref _barcodeIsWork, value, GetDescription);
            }
        }

        private bool _cutIonicWindIsWork = true;

        /// <summary>
        /// 启用切割离子风(写入PLC)
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "上料部离子风")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_121")]
        public bool CutIonicWindIsWork
        {
            get => _cutIonicWindIsWork;
            set
            {
                this.SetParameterValue(ref _cutIonicWindIsWork, value, GetDescription);
            }
        }

        private bool _cleanIonicWindIsWork = true;

        /// <summary>
        /// 启用清洗离子风(写入PLC)
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "清洗部离子风")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_122")]
        public bool CleanIonicWindIsWork
        {
            get => _cleanIonicWindIsWork;
            set
            {
                this.SetParameterValue(ref _cleanIonicWindIsWork, value, GetDescription);
            }
        }

        private bool _typeCutHairlineAdjustIsWork = true;

        /// <summary>
        /// 胶膜上执行基准线校准(写入PLC)
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "胶膜上执行基准线校准")]
        public bool TapeCutHairlineAdjustIsWork
        {
            get => _typeCutHairlineAdjustIsWork;
            set
            {
                this.SetParameterValue(ref _typeCutHairlineAdjustIsWork, value, GetDescription);
            }
        }

        private bool _isMainAxisVoltageCheck = false;

        /// <summary>
        /// 主轴CS电压检查
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "主轴CS电压检查")]
        public bool IsMainAxisVoltageCheck
        {
            get => _isMainAxisVoltageCheck;
            set
            {
                this.SetParameterValue(ref _isMainAxisVoltageCheck, value, GetDescription);
            }
        }

        private bool _warmUpIsWork = true;

        /// <summary>
        /// 暖机功能(NotWork)
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "暖机功能")]
        public bool WarmUpIsWork
        {
            get => _warmUpIsWork;
            set
            {
                this.SetParameterValue(ref _warmUpIsWork, value, GetDescription);
            }
        }


        private bool _hydratingIsWork = false;

        /// <summary>
        /// 暖机功能(NotWork)
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "保湿功能")]
        public bool HydratingIsWork
        {
            get => _hydratingIsWork;
            set
            {
                this.SetParameterValue(ref _hydratingIsWork, value, GetDescription);
            }
        }

        private bool _bladeModelMatch = true;

        /// <summary>
        /// 是否启用刀型匹配
        /// </summary>
        [Obsolete("请使用配方内刀片匹配启用")]
        [ParameterInfo("参数设置", "功能选择", "刀片匹配启用")]
        [CimIgnore]
        public bool BladeModelMatch
        {
            get => _bladeModelMatch;
            set
            {
                this.SetParameterValue(ref _bladeModelMatch, value, GetDescription);
            }
        }

        private bool _useEscapeHeight = false;

        /// <summary>
        /// 禁用逃逸高度
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "禁用绝对逃逸高度")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_181")]
        public bool UseEscapeHeight
        {
            get => _useEscapeHeight;
            set
            {
                this.SetParameterValue(ref _useEscapeHeight, value, GetDescription);
            }
        }

        private bool _cleanCurtain = false;

        /// <summary>
        /// 清洗挡水帘
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "清洗挡水帘")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "TP_141")]
        public bool CleanCurtain
        {
            get => _cleanCurtain;
            set
            {
                this.SetParameterValue(ref _cleanCurtain, value, GetDescription);
            }
        }

        private bool _subCTFirstCutInspection = false;

        /// <summary>
        /// 自动磨刀首刀检查
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "自动磨刀首刀检查")]
        public bool SubCTFirstCutInspection
        {
            get => _subCTFirstCutInspection;
            set
            {
                this.SetParameterValue(ref _subCTFirstCutInspection, value, GetDescription);
            }
        }

        private bool _subCTPreCut = false;

        /// <summary>
        /// 自动磨刀预切割
        /// </summary>
        [ParameterInfo("参数设置", "功能选择", "自动磨刀预切割")]
        public bool SubCTPreCut
        {
            get => _subCTPreCut;
            set
            {
                this.SetParameterValue(ref _subCTPreCut, value, GetDescription);
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>返回克隆对象</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as FunctionSelectParameterItem;
        }
    }
}
