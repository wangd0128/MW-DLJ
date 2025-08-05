using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.SecsGem;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Xml.Serialization;

namespace MXSDC2023.Models.Parameter.Recipe
{
    /// <summary>
    /// 切割参数
    /// </summary>
    public class RecipeInfoItem : ParameterObservable, IRecipeParameter, ICimRecipeItem
    {
        #region Properties

        [XmlIgnore]
        [CimIgnore]
        [Browsable(false)]
        public SDCParameter SDCParameter { get => SDCManager.Instance.ParamterManager.Parameter; }


        /// <summary>
        /// 边缘识别是否可见
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        [Browsable(false)]
        public bool IsEdgeEnableVisible
        {
            get
            {
                return _isEdgeEnableVisible;
            }
            set
            {
                if (_isEdgeEnableVisible != value)
                {
                    this.SetParameterValue(ref _isEdgeEnableVisible, value);
                }
            }
        }

        #region 切割参数1

        /// <summary>
        /// 程式路径
        /// </summary>
        [ParameterInfo("切割参数1", "程式信息", "程式路径")]
        public string RecipePath
        {
            get
            {
                return _recipePath;
            }
            set
            {
                if (_recipePath != value)
                {
                    this.SetParameterValue(ref _recipePath, value);
                }
            }
        }

        /// <summary>
        /// 程式PPID
        /// </summary>
        [ParameterInfo("切割参数1", "程式信息", "程式PPID")]
        public string RecipePPID
        {
            get
            {
                return _recipePPID;
            }
            set
            {
                if (_recipePPID != value)
                {
                    this.SetParameterValue(ref _recipePPID, value);
                }
            }
        }

        /// <summary>
        /// 程式名称
        /// </summary>
        [ParameterInfo("切割参数1", "程式信息", "程式名")]
        public string RecipeName
        {
            get
            {
                return _recipeName;
            }
            set
            {
                if (_recipeName != value)
                {
                    this.SetParameterValue(ref _recipeName, value);
                }
            }
        }

        /// <summary>
        /// Z1转速
        /// </summary>
        [ParameterInfo("切割参数1", "主轴转速", "Z1转速")]
        public int SpindleRevZ1
        {
            get
            {
                return _spindleRevZ1;
            }
            set
            {
                if (_spindleRevZ1 != value)
                {
                    this.SetParameterValue(ref _spindleRevZ1, value);
                }
            }
        }

        /// <summary>
        /// Z2转速
        /// </summary>
        [ParameterInfo("切割参数1", "主轴转速", "Z2转速")]
        public int SpindleRevZ2
        {
            get
            {
                return _spindleRevZ2;
            }
            set
            {
                if (_spindleRevZ2 != value)
                {
                    this.SetParameterValue(ref _spindleRevZ2, value);
                }
            }
        }

        /// <summary>
        /// CH切割顺序启用标志
        /// </summary>
        [ParameterInfo("切割参数1", "工艺参数", "CH切割顺序启用标志")]
        public bool IsSubIndexAndNormalDisEnable
        {
            get { return isSubIndexAndNormalDisEnable; }
            set
            {
                this.SetParameterValue(ref isSubIndexAndNormalDisEnable, value);
            }
        }

        /// <summary>
        /// 切割模式
        /// </summary>
        [ParameterInfo("切割参数1", "工艺参数", "切割模式")]
        public CutMode CutMode
        {
            get
            {
                return _cutMode;
            }
            set
            {
                if (_cutMode != value)
                {
                    this.SetParameterValue(ref _cutMode, value);
                    IsSubIndexAndNormalDisEnable = _cutMode != CutMode.Sub_Index;
                }
            }
        }

        /// <summary>
        /// 切割方法
        /// </summary>
        [ParameterInfo("切割参数1", "工艺参数", "切割方法")]
        public CutMethod CutMethod
        {
            get => _cutMethod;
            set
            {
                if (_cutMethod != value)
                {
                    this.SetParameterValue(ref _cutMethod, value);
                }
            }
        }

        private CutDirection _cutDirection = CutDirection.Front;

        /// <summary>
        /// 切割方向
        /// </summary>
        [ParameterInfo("切割参数1", "工艺参数", "切割方向")]
        public CutDirection CutDirection
        {
            get => _cutDirection;
            set
            {
                SetParameterValue(ref _cutDirection, value);
            }
        }

        #region 加工物形状及尺寸

        /// <summary>
        /// 加工物形状
        /// </summary>
        [ParameterInfo("切割参数1", "加工物形状及尺寸", "加工物形状")]
        public WaferShape WaferShape
        {
            get
            {
                return _waferShape;
            }
            set
            {
                if (_waferShape != value)
                {
                    this.SetParameterValue(ref _waferShape, value);
                }
            }
        }

        /// <summary>
        /// 圆形直径mm
        /// </summary>
        [ParameterInfo("切割参数1", "加工物形状及尺寸", "直径")]
        public double ODiameter
        {
            get
            {
                return _oDiameter;
            }

            set
            {
                if (_oDiameter != value)
                {
                    this.SetParameterValue(ref _oDiameter, value);
                }
            }
        }

        /// <summary>
        /// 直径范围
        /// </summary>
        [ParameterInfo("切割参数1", "加工物形状及尺寸", "直径范围")]
        public double ODiameterRange
        {
            get
            {
#if Inch_12
                if (OWaferSize == EWaferSize.Inch_8)
                {
                    _oDiameterRange = 210;
                }
                else
                {
                    _oDiameterRange = 310;
                }
#else
                if (OWaferSize == EWaferSize.Inch_8)
                {
                    _oDiameterRange = 160;
                }
                else
                {
                    _oDiameterRange = 210;
                }
#endif


                return _oDiameterRange;
            }

            set
            {
                if (_oDiameterRange != value)
                {
                    this.SetParameterValue(ref _oDiameterRange, value);
                }
            }
        }

        /// <summary>
        /// 方形CH1
        /// </summary>
        [ParameterInfo("切割参数1", "加工物形状及尺寸", "方形CH1")]
        public double SquareCH1
        {
            get
            {
                return _squareCH1;
            }
            set
            {
                if (_squareCH1 != value)
                {
                    this.SetParameterValue(ref _squareCH1, value);
                }
            }
        }

        /// <summary>
        /// 方形CH2
        /// </summary>
        [ParameterInfo("切割参数1", "加工物形状及尺寸", "方形CH2")]
        public double SquareCH2
        {
            get
            {
                return _squareCH2;
            }
            set
            {
                if (_squareCH2 != value)
                {
                    this.SetParameterValue(ref _squareCH2, value);
                }
            }
        }

        #endregion

        /// <summary>
        /// 产品厚度
        /// </summary>
        [ParameterInfo("切割参数1", "厚度", "片厚")]
        public double WorkThickness
        {
            get
            {
                return _workThickness;
            }
            set
            {
                if (_workThickness != value)
                {
                    this.SetParameterValue(ref _workThickness, value);
                }
            }
        }

        /// <summary>
        /// 膜厚度
        /// </summary>
        [ParameterInfo("切割参数1", "厚度", "膜厚")]
        public double TapeThickness
        {
            get
            {
                return _tapeThickness;
            }
            set
            {
                if (_tapeThickness != value)
                {
                    this.SetParameterValue(ref _tapeThickness, value);
                }
            }
        }

        /// <summary>
        /// 通用清洗参数启用开关
        /// </summary>
        [ParameterInfo("切割参数1", "参数启用", "通用清洗参数启用")]
        public bool IsGeneralCutWash
        {
            get
            {
                return _isGeneralCutWash;
            }
            set
            {
                if (_isGeneralCutWash != value)
                {
                    this.SetParameterValue(ref _isGeneralCutWash, value);
                }
            }
        }

        /// <summary>
        /// 通用切割水参数启用开关
        /// </summary>
        [ParameterInfo("切割参数1", "参数启用", "通用切割水参数启用")]
        public bool IsGeneralCutWater
        {
            get
            {
                return _isGeneralCutWater;
            }
            set
            {
                if (_isGeneralCutWater != value)
                {
                    this.SetParameterValue(ref _isGeneralCutWater, value);
                }
            }
        }

        /// <summary>
        /// CH切割顺序
        /// </summary>
        [ParameterInfo("切割参数1", "切割顺序", "CH切割顺序")]
        public CHOrder CHOrder
        {
            get { return _chOrder; }
            set
            {
                if (_chOrder != value)
                {
                    this.SetParameterValue(ref _chOrder, value);
                }
            }
        }

        /// <summary>
        /// Z1刀片高度
        /// </summary>
        [ParameterInfo("切割参数1", "工艺参数", "Z1刀片高度")]
        public double DownLengthZ1
        {
            get
            {
                return _downLengthZ1;
            }
            set
            {
                if (_downLengthZ1 != value)
                {
                    this.SetParameterValue(ref _downLengthZ1, value);

                    if (CutMethod == CutMethod.Dual)
                    {
                        DownLengthZ2 = _downLengthZ1;
                    }
                }
            }
        }

        /// <summary>
        /// Z2刀片高度
        /// </summary>
        [ParameterInfo("切割参数1", "工艺参数", "Z2刀片高度")]
        public double DownLengthZ2
        {
            get
            {
                return _downLengthZ2;
            }
            set
            {
                if (_downLengthZ2 != value)
                {
                    this.SetParameterValue(ref _downLengthZ2, value);
                }
            }
        }

        /// <summary>
        /// 进刀速度
        /// </summary>
        [ParameterInfo("切割参数1", "工艺参数", "进刀速度")]
        public double CutSpeed
        {
            get
            {
                return _cutSpeed;
            }
            set
            {
                if (_cutSpeed != value)
                {
                    this.SetParameterValue(ref _cutSpeed, value);
                }
            }
        }

        public double Ch1IndexShow
        {
            get; set;
        } = 5;

        /// <summary>
        /// CH1步进
        /// </summary>
        [ParameterInfo("切割参数1", "工艺参数", "CH1步进")]
        public double Ch1Index
        {
            get
            {
                return _ch1Index;
            }
            set
            {
                if (_ch1Index != value)
                {
                    this.SetParameterValue(ref _ch1Index, value);
                    Ch1IndexShow = value;
                    OnPropertyChanged(nameof(Ch1IndexShow));
                }
            }
        }

        public double Ch2IndexShow
        {
            get; set;
        } = 5;

        /// <summary>
        /// CH2步进
        /// </summary>
        [ParameterInfo("切割参数1", "工艺参数", "CH2步进")]
        public double Ch2Index
        {
            get
            {
                return _ch2Index;
            }
            set
            {
                if (_ch2Index != value)
                {
                    this.SetParameterValue(ref _ch2Index, value);
                    Ch2IndexShow = value;
                    OnPropertyChanged(nameof(Ch2IndexShow));
                }
            }
        }

        /// <summary>
        /// 预切参数
        /// </summary>
        [ParameterInfo("切割参数1", "工艺参数", "预切参数")]
        public string PreCutParam
        {
            get
            {
                return _preCutParam;
            }
            set
            {
                if (_preCutParam != value)
                {
                    this.SetParameterValue(ref _preCutParam, value);
                }
            }
        }

        /// <summary>
        /// 切割类型 包括环切和R-CSP
        /// </summary>
        [ParameterInfo("切割参数1", "工艺参数", "切割类型")]
        public CutType SelectedCutType
        {
            get
            {
                return _selectedCutType;
            }
            set
            {
                if (_selectedCutType != value)
                {
                    this.SetParameterValue(ref _selectedCutType, value);
                }
            }
        }

        #region 自动测高

        /// <summary>
        /// 测高时机
        /// </summary>
        [ParameterInfo("切割参数1", "自动测高", "测高时机")]
        public AutoSetupTiming AutoSetupTiming
        {
            get
            {
                return _autoSetupTiming;
            }
            set
            {
                if (_autoSetupTiming != value)
                {
                    this.SetParameterValue(ref _autoSetupTiming, value);
                }
            }
        }

        /// <summary>
        /// Z1自动测高长度间隔
        /// </summary>
        [ParameterInfo("切割参数1", "自动测高", "Z1间隔(米数)")]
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
        [ParameterInfo("切割参数1", "自动测高", "Z2间隔(米数)")]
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
        [ParameterInfo("切割参数1", "自动测高", "Z1间隔(行数)")]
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
        [ParameterInfo("切割参数1", "自动测高", "Z2间隔(行数)")]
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
        /// Z1 Z2测高数据是否同步（不再进行数值变更）
        /// </summary>
        [ParameterInfo("切割参数1", "自动测高", "同步")]
        public AutoSetupSimultaneously AutoSetupSimultaneously
        {
            get { return this._autoSetupSimultaneously; }
            set
            {
                if (_autoSetupSimultaneously != value)
                {
                    this.SetParameterValue(ref _autoSetupSimultaneously, value);

                    //产品要求选中项切换时不再进行参数变更
                    //if (_autoSetupSimultaneously == AutoSetupSimultaneously.SimultaneouslyWithZ1)
                    //{
                    //    AutoSetupInterval_LengthZ2 = AutoSetupInterval_LengthZ1;
                    //    AutoSetupInterval_LinesZ2 = AutoSetupInterval_LinesZ1;
                    //}
                    //else if (_autoSetupSimultaneously == AutoSetupSimultaneously.SimultaneouslyWithZ2)
                    //{
                    //    AutoSetupInterval_LengthZ1 = AutoSetupInterval_LengthZ2;
                    //    AutoSetupInterval_LinesZ1 = AutoSetupInterval_LinesZ2;
                    //}
                }
            }
        }
        #endregion


        #region 自动降刀


        /// <summary>
        /// Z1自动降刀长度间隔
        /// </summary>
        [ParameterInfo("切割参数1", "自动降刀", "Z1降刀间隔(米数)")]
        public double AutoDropInterval_LengthZ1
        {
            get
            {
                return _autoDropInterval_LengthZ1;
            }
            set
            {
                if (_autoDropInterval_LengthZ1 != value)
                {
                    this.SetParameterValue(ref _autoDropInterval_LengthZ1, value);
                }
            }
        }

        /// <summary>
        /// Z2自动降刀长度间隔
        /// </summary>
        [ParameterInfo("切割参数1", "自动测高", "Z2降刀间隔(米数)")]
        public double AutoDropInterval_LengthZ2
        {
            get
            {
                return _autoDropInterval_LengthZ2;
            }
            set
            {
                if (_autoDropInterval_LengthZ2 != value)
                {
                    this.SetParameterValue(ref _autoDropInterval_LengthZ2, value);
                }
            }
        }

        /// <summary>
        /// Z1降刀下降量
        /// </summary>
        [ParameterInfo("切割参数1", "自动降刀", "Z1降刀下降量")]
        public double AutoDrop_StepZ1
        {
            get
            {
                return _autoDrop_StepZ1;
            }
            set
            {
                if (_autoDrop_StepZ1 != value)
                {
                    this.SetParameterValue(ref _autoDrop_StepZ1, value);
                }
            }
        }

        /// <summary>
        /// Z2降刀下降量
        /// </summary>
        [ParameterInfo("切割参数1", "自动降刀", "Z2降刀下降量")]
        public double AutoDrop_StepZ2
        {
            get
            {
                return _autoDrop_StepZ2;
            }
            set
            {
                if (_autoDrop_StepZ2 != value)
                {
                    this.SetParameterValue(ref _autoDrop_StepZ2, value);
                }
            }
        }

        #endregion

        #endregion

        #region 切割参数2

        #region Sub_CT
        /// <summary>
        /// 启用磨刀功能
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "刀片磨刀")]
        public bool BladeConditioning
        {
            get
            {
                return _bladeConditioning;
            }
            set
            {
                if (_bladeConditioning != value)
                {
                    this.SetParameterValue(ref _bladeConditioning, value);
                }
            }
        }

        /// <summary>
        /// 执行磨刀前测高动作
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "磨片前测高")]
        public bool AutoSetupBefore
        {
            get
            {
                return _autoSetupBefore;
            }
            set
            {
                if (_autoSetupBefore != value)
                {
                    this.SetParameterValue(ref _autoSetupBefore, value);
                }
            }
        }

        /// <summary>
        /// 执行磨刀后测高动作
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "磨片后测高")]
        public bool AutoSetupAfter
        {
            get
            {
                return _autoSetupAfter;
            }
            set
            {
                if (_autoSetupAfter != value)
                {
                    this.SetParameterValue(ref _autoSetupAfter, value);
                }
            }
        }

        /// <summary>
        /// 刀片跟随
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "刀片跟随")]
        public ParameterSetModel SetModel
        {
            get
            {
                return this.setModel;
            }
            set
            {
                this.SetParameterValue(ref setModel, value);
            }
        }

        private bool _z1IsEnable = true;

        /// <summary>
        /// 是否启用z1
        /// </summary>
        public bool Z1IsEnable
        {
            get => _z1IsEnable;
            set
            {
                _z1IsEnable = value;
                OnPropertyChanged(nameof(Z1IsEnable));
            }
        }

        private bool _z2IsEnable = true;

        /// <summary>
        /// 是否启用z2
        /// </summary>
        public bool Z2IsEnable
        {
            get => _z2IsEnable;
            set
            {
                _z2IsEnable = value;
                OnPropertyChanged(nameof(Z2IsEnable));
            }
        }

        /// <summary>
        /// Z1主轴转速
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z1主轴转速")]
        public int Sub_CTSpindleRevZ1
        {
            get { return this._sub_CTSpindleRevZ1; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ1)
                //{
                //    this.Sub_CTSpindleRevZ2 = value;
                //}
                this.SetParameterValue(ref _sub_CTSpindleRevZ1, value);
            }
        }

        /// <summary>
        /// Z2主轴转速
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z2主轴转速")]
        public int Sub_CTSpindleRevZ2
        {
            get { return this._sub_CTSpindleRevZ2; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ2)
                //{
                //    this.Sub_CTSpindleRevZ1 = value;
                //}
                this.SetParameterValue(ref _sub_CTSpindleRevZ2, value);
            }
        }

        /// <summary>
        /// Z1磨刀切割长度上限
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z1磨刀间隔Length")]
        public double Sub_CTLength_Z1
        {
            get { return this.sub_CTLength_Z1; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ1)
                //{
                //    this.Sub_CTLength_Z2 = value;
                //}
                this.SetParameterValue(ref sub_CTLength_Z1, value);
            }
        }

        /// <summary>
        /// Z2磨刀切割长度上限
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z2磨刀间隔Length")]
        public double Sub_CTLength_Z2
        {
            get { return this.sub_CTLength_Z2; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ2)
                //{
                //    this.Sub_CTLength_Z1 = value;
                //}
                this.SetParameterValue(ref sub_CTLength_Z2, value);
            }
        }

        /// <summary>
        /// Z1磨刀间隔Line
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z1磨刀间隔Line")]
        public int Sub_CTLines_Z1
        {
            get { return this.sub_CTLines_Z1; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ1)
                //{
                //    this.Sub_CTLines_Z2 = value;
                //}
                this.SetParameterValue(ref sub_CTLines_Z1, value);
            }
        }

        /// <summary>
        /// Z2磨刀间隔Line
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z2磨刀间隔Line")]
        public int Sub_CTLines_Z2
        {
            get { return this.sub_CTLines_Z2; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ2)
                //{
                //    this.Sub_CTLines_Z1 = value;
                //}
                this.SetParameterValue(ref sub_CTLines_Z2, value);
            }
        }

        /// <summary>
        /// Z1磨刀Y方向平移间隔
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z1步进")]
        public double Sub_CTPitch_Z1
        {
            get { return this.sub_CTPitch_Z1; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ1)
                //{
                //    this.Sub_CTPitch_Z2 = value;
                //}
                this.SetParameterValue(ref sub_CTPitch_Z1, value);
            }
        }

        /// <summary>
        /// Z2磨刀Y方向平移间隔
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z2步进")]
        public double Sub_CTPitch_Z2
        {
            get { return this.sub_CTPitch_Z2; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ2)
                //{
                //    this.Sub_CTPitch_Z1 = value;
                //}
                this.SetParameterValue(ref sub_CTPitch_Z2, value);
            }
        }

        /// <summary>
        /// Z1磨刀时Z轴坐标
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z1磨刀刀高")]
        public double Sub_CTBladeHigh_Z1
        {
            get { return this.sub_CTBladeHigh_Z1; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ1) Sub_CTBladeHigh_Z2 = value;
                this.SetParameterValue(ref sub_CTBladeHigh_Z1, value);
            }
        }

        /// <summary>
        /// Z2磨刀时Z轴坐标
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z2磨刀刀高")]
        public double Sub_CTBladeHigh_Z2
        {
            get { return this.sub_CTBladeHigh_Z2; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ2) Sub_CTBladeHigh_Z1 = value;
                this.SetParameterValue(ref sub_CTBladeHigh_Z2, value);
            }
        }

        /// <summary>
        /// Z1换刀执行磨刀的行数
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z1换刀磨刀刀数")]
        public int Sub_CTLinesBladeChange_Z1
        {
            get { return this.sub_CTLinesBladeChange_Z1; }
            set
            {
                if (Sub_CTLinesCutting_Z1 <= 0 && value <= 0)
                {
                    LogService.LogShowString("磨刀刀数不能同时为0");
                }
                else
                {
                    this.SetParameterValue(ref sub_CTLinesBladeChange_Z1, value);
                    // if (this.SetModel == ParameterSetModel.FollowZ1) Sub_CTLinesBladeChange_Z2 = value;
                }
            }
        }

        /// <summary>
        /// Z2换刀执行磨刀的行数
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z2换刀磨刀刀数")]
        public int Sub_CTLinesBladeChange_Z2
        {
            get { return this.sub_CTLinesBladeChange_Z2; }
            set
            {
                if (Sub_CTLinesCutting_Z2 <= 0 && value <= 0)
                {
                    LogService.LogShowString("磨刀刀数不能同时为0");
                }
                else
                {
                    this.SetParameterValue(ref sub_CTLinesBladeChange_Z2, value);
                    //if (this.SetModel == ParameterSetModel.FollowZ2) Sub_CTLinesBladeChange_Z1 = value;
                }

            }
        }

        /// <summary>
        /// Z1使用时执行磨刀的行数
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z1切割中磨刀刀数")]
        public int Sub_CTLinesCutting_Z1
        {
            get { return this.sub_CTLinesCutting_Z1; }
            set
            {
                if (Sub_CTLinesBladeChange_Z1 <= 0 && value <= 0)
                {
                    LogService.LogShowString("磨刀刀数不能同时为0");
                }
                else
                {
                    this.SetParameterValue(ref sub_CTLinesCutting_Z1, value);
                    //if (this.SetModel == ParameterSetModel.FollowZ1) Sub_CTLinesCutting_Z2 = value;
                }
            }
        }

        /// <summary>
        /// Z2使用时执行磨刀的行数
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z2切割中磨刀刀数")]
        public int Sub_CTLinesCutting_Z2
        {
            get { return this.sub_CTLinesCutting_Z2; }
            set
            {
                if (Sub_CTLinesBladeChange_Z2 <= 0 && value <= 0)
                {
                    LogService.LogShowString("磨刀刀数不能同时为0");
                }
                else
                {
                    this.SetParameterValue(ref sub_CTLinesCutting_Z2, value);
                    //if (this.SetModel == ParameterSetModel.FollowZ2) Sub_CTLinesCutting_Z1 = value;
                }
            }
        }

        /// <summary>
        /// 子磨刀台磨刀速度Z1
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z1切割中磨刀速度")]
        public double Z1SubTCSharpenSpeed
        {
            get { return this.z1SubTCSharpenSpeed; }
            set
            {
                // if (this.SetModel == ParameterSetModel.FollowZ1) Z2SubTCSharpenSpeed = value;
                this.SetParameterValue(ref z1SubTCSharpenSpeed, value);
            }
        }

        /// <summary>
        /// 子磨刀台磨刀速度Z2
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z2切割中磨刀速度")]
        public double Z2SubTCSharpenSpeed
        {
            get { return this.z2SubTCSharpenSpeed; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ2) Z1SubTCSharpenSpeed = value;
                this.SetParameterValue(ref z2SubTCSharpenSpeed, value);
            }
        }

        private EWaferSize _waferSize = EWaferSize.Inch_12;

        /// <summary>
        /// Z1磨刀片数Pieces
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z1磨刀间隔片数")]
        public int Sub_CTPieces_Z1
        {
            get { return this.sub_CTPieces_Z1; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ1)
                //{
                //    this.Sub_CTPieces_Z2 = value;
                //}
                this.SetParameterValue(ref sub_CTPieces_Z1, value);
            }
        }

        /// <summary>
        /// Z2磨刀片数Pieces
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "Z2磨刀间隔片数")]
        public int Sub_CTPieces_Z2
        {
            get { return this.sub_CTPieces_Z2; }
            set
            {
                //if (this.SetModel == ParameterSetModel.FollowZ2)
                //{
                //    this.Sub_CTPieces_Z1 = value;
                //}
                this.SetParameterValue(ref sub_CTPieces_Z2, value);
            }
        }

        /// <summary>
        /// 晶圆尺寸
        /// </summary>
        [ParameterInfo("切割参数1", "加工物形状及尺寸", "晶圆尺寸")] // 区别行业平台晶圆尺寸名称，否则CIM无法处理
        public EWaferSize OWaferSize
        {
            get
            {
                return this._waferSize;
            }
            set
            {
                this.SetParameterValue(ref _waferSize, value);

#if Inch_12
                if (OWaferSize == EWaferSize.Inch_8)
                {
                    ODiameterRange = 210;
                }
                else
                {
                    ODiameterRange = 310;
                }
#else
                if (OWaferSize == EWaferSize.Inch_8)
                {
                    ODiameterRange = 160;
                }
                else
                {
                    ODiameterRange = 210;
                }
#endif
            }
        }

        private bool _isDirFollowCutMode = false;

        /// <summary>
        /// 用于单独设置磨刀方向（为false时默认为A方向，true时跟随切割参数的切割方向）
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "磨刀方向跟随")]
        public bool IsDirFollowCutMode
        {
            get { return this._isDirFollowCutMode; }
            set
            {
                this.SetParameterValue(ref _isDirFollowCutMode, value);
            }
        }

        private bool _isMultiSegAutoDress = false;

        /// <summary>
        /// 用于设置是否自动磨刀为多段磨刀（true时为多段磨刀，）
        /// </summary>
        [ParameterInfo("切割参数2", "Sub_CT", "多段磨刀")]
        public bool IsMultiSegAutoDress
        {
            get { return this._isMultiSegAutoDress; }
            set
            {
                this.SetParameterValue(ref _isMultiSegAutoDress, value);
            }
        }

        private ObservableCollectionExtension<AutoDressSectionItem> _sub_CTSectionsCutting_Z1 = new ObservableCollectionExtension<AutoDressSectionItem>();

        /// <summary>
        /// 切割中Z1多段切割参数
        /// </summary>
        public ObservableCollectionExtension<AutoDressSectionItem> Sub_CTSectionsCutting_Z1
        {
            get { return this._sub_CTSectionsCutting_Z1; }
            set
            {
                this.SetParameterValue(ref _sub_CTSectionsCutting_Z1, value);
            }
        }

        private ObservableCollectionExtension<AutoDressSectionItem> _sub_CTSectionsCutting_Z2 = new ObservableCollectionExtension<AutoDressSectionItem>();

        /// <summary>
        /// 切割中Z2多段切割参数
        /// </summary>
        public ObservableCollectionExtension<AutoDressSectionItem> Sub_CTSectionsCutting_Z2
        {
            get { return this._sub_CTSectionsCutting_Z2; }
            set
            {
                this.SetParameterValue(ref _sub_CTSectionsCutting_Z2, value);
            }
        }

        private ObservableCollectionExtension<AutoDressSectionItem> _sub_CTSectionsReplace_Z1 = new ObservableCollectionExtension<AutoDressSectionItem>();

        /// <summary>
        /// 换刀后Z1多段切割参数
        /// </summary>
        public ObservableCollectionExtension<AutoDressSectionItem> Sub_CTSectionsReplace_Z1
        {
            get { return this._sub_CTSectionsReplace_Z1; }
            set
            {
                this.SetParameterValue(ref _sub_CTSectionsReplace_Z1, value);
            }
        }

        private ObservableCollectionExtension<AutoDressSectionItem> _sub_CTSectionsReplace_Z2 = new ObservableCollectionExtension<AutoDressSectionItem>();

        /// <summary>
        /// 换刀后Z2多段切割参数
        /// </summary>
        public ObservableCollectionExtension<AutoDressSectionItem> Sub_CTSectionsReplace_Z2
        {
            get { return this._sub_CTSectionsReplace_Z2; }
            set
            {
                this.SetParameterValue(ref _sub_CTSectionsReplace_Z2, value);
            }
        }

        #endregion

        #region 刀片型号

        /// <summary>
        /// 刀片匹配启用
        /// </summary>
        [ParameterInfo("切割参数2", "刀片型号", "刀片匹配启用")]
        public bool BladeMatchingEnabled
        {
            get
            {
                return _bladeMatchingEnabled;
            }
            set
            {
                if (_bladeMatchingEnabled != value)
                {
                    this.SetParameterValue(ref _bladeMatchingEnabled, value);
                }
            }
        }

        /// <summary>
        /// 刀片型号Z1
        /// </summary>
        [ParameterInfo("切割参数2", "刀片型号", "刀片型号Z1")]
        public string BladeSelectedNameZ1
        {
            get
            {
                return _bladeSelectedNameZ1;
            }
            set
            {
                if (_bladeSelectedNameZ1 != value)
                {
                    this.SetParameterValue(ref _bladeSelectedNameZ1, value);
                }
            }
        }

        /// <summary>
        /// 刀片型号Z2
        /// </summary>
        [ParameterInfo("切割参数2", "刀片型号", "刀片型号Z2")]
        public string BladeSelectedNameZ2
        {
            get
            {
                return _bladeSelectedNameZ2;
            }
            set
            {
                if (_bladeSelectedNameZ2 != value)
                {
                    this.SetParameterValue(ref _bladeSelectedNameZ2, value);
                }
            }
        }

        /// <summary>
        /// Edge启用
        /// </summary>
        [ParameterInfo("切割参数", "参数启用", "Edge启用")]
        public bool IsEdgeEnable
        {
            get
            {
                return _isEdgeEnable;
            }
            set
            {
                if (_isEdgeEnable != value)
                {
                    this.SetParameterValue(ref _isEdgeEnable, value);
                }
            }
        }

        #endregion

        #endregion

        #endregion

        #region Fields

        private string _recipePath = "--Default--";
        private string _recipePPID = "Default";
        private string _recipeName = "MaxWell";
        private int _spindleRevZ1 = 30000;
        private int _spindleRevZ2 = 30000;
        private bool isSubIndexAndNormalDisEnable = true;
        private CutMode _cutMode = CutMode.A;
        private CutMethod _cutMethod = CutMethod.Dual;
        private WaferShape _waferShape = WaferShape.Round;
#if Inch_8
        private double _oDiameter = 200;
#else
        private double _oDiameter = 300;
#endif
        private double _oDiameterRange = 210;
        private double _squareCH1 = 200;
        private double _squareCH2 = 300;
        private double _workThickness = 0.0;
        private double _tapeThickness = 0;
        private bool _isGeneralCutWash = false;
        private bool _isGeneralCutWater = false;
        private CHOrder _chOrder = CHOrder.CH1isFirst;
        private double _downLengthZ1 = 5;
        private double _downLengthZ2 = 5;
        private double _cutSpeed = 10;
        private double _ch1Index = 5;
        private double _ch2Index = 5;
        private string _preCutParam = string.Empty;
        private AutoSetupTiming _autoSetupTiming = AutoSetupTiming.Cutting;
        private double _autoSetupInterval_LengthZ1 = 0;
        private double _autoSetupInterval_LengthZ2 = 0;
        private int _autoSetupInterval_LinesZ1 = 0;
        private int _autoSetupInterval_LinesZ2 = 0;

        private double _autoDropInterval_LengthZ1 = 0;
        private double _autoDropInterval_LengthZ2 = 0;
        private double _autoDrop_StepZ1 = 0;
        private double _autoDrop_StepZ2 = 0;
        private AutoSetupSimultaneously _autoSetupSimultaneously = AutoSetupSimultaneously.DifferentTimes;
        private bool _bladeConditioning = true;
        private bool _autoSetupBefore = true;
        private bool _autoSetupAfter = true;
        private ParameterSetModel setModel = ParameterSetModel.FollowZ1;
        private double sub_CTLength_Z1 = 0;
        private double sub_CTLength_Z2 = 0;
        private int sub_CTLines_Z1 = 0;
        private int sub_CTLines_Z2 = 0;
        private int sub_CTPieces_Z1 = 0;
        private int sub_CTPieces_Z2 = 0;
        private double sub_CTPitch_Z1 = 0.5;
        private double sub_CTPitch_Z2 = 0.5;
        private double sub_CTBladeHigh_Z1 = 0.7;
        private double sub_CTBladeHigh_Z2 = 0.7;
        private int sub_CTLinesBladeChange_Z1 = 5;
        private int sub_CTLinesBladeChange_Z2 = 5;
        private int sub_CTLinesCutting_Z1 = 2;
        private int sub_CTLinesCutting_Z2 = 2;
        private double z1SubTCSharpenSpeed = 5;
        private double z2SubTCSharpenSpeed = 5;
        private bool _bladeMatchingEnabled;
        private string _bladeSelectedNameZ1 = "";
        private string _bladeSelectedNameZ2 = "";
        private bool _isEdgeEnable = false;
        private CutType _selectedCutType = CutType.FullCut;
        private bool _isEdgeEnableVisible = true;
        private int _sub_CTSpindleRevZ1 = 30000;
        private int _sub_CTSpindleRevZ2 = 30000;

        #endregion

        public RecipeInfoItem()
        {
            //属性变化
            this.Bind(x => x.SetModel, (sender, eventArgs) =>
            {
                switch (SetModel)
                {
                    case ParameterSetModel.FollowZ1:
                        this.Z2IsEnable = false;
                        this.Z1IsEnable = true;
                        break;
                    case ParameterSetModel.FollowZ2:
                        this.Z2IsEnable = true;
                        this.Z1IsEnable = false;
                        break;
                    case ParameterSetModel.Independent:
                    default:
                        this.Z2IsEnable = true;
                        this.Z1IsEnable = true;
                        break;
                }
            });
        }

        public CimPorperty GetPorperties()
        {
            CimHelper cimHelper = new CimHelper();
            return new CimPorperty() { Dic = cimHelper.PorpertiesValue(this), Obj = this };
        }

        public void Initial()
        {
            if (Sub_CTSectionsCutting_Z1 == null)
            {
                Sub_CTSectionsCutting_Z1 = new ObservableCollectionExtension<AutoDressSectionItem>();
            }

            if (Sub_CTSectionsReplace_Z1 == null)
            {
                Sub_CTSectionsReplace_Z1 = new ObservableCollectionExtension<AutoDressSectionItem>();
            }

            if (Sub_CTSectionsCutting_Z2 == null)
            {
                Sub_CTSectionsCutting_Z2 = new ObservableCollectionExtension<AutoDressSectionItem>();
            }

            if (Sub_CTSectionsReplace_Z2 == null)
            {
                Sub_CTSectionsReplace_Z2 = new ObservableCollectionExtension<AutoDressSectionItem>();
            }

            if (Sub_CTSectionsCutting_Z1.Count == 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    Sub_CTSectionsCutting_Z1.Add(new AutoDressSectionItem());
                }
            }

            if (Sub_CTSectionsReplace_Z1.Count == 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    Sub_CTSectionsReplace_Z1.Add(new AutoDressSectionItem());
                }
            }

            if (Sub_CTSectionsCutting_Z2.Count == 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    Sub_CTSectionsCutting_Z2.Add(new AutoDressSectionItem());
                }
            }

            if (Sub_CTSectionsReplace_Z2.Count == 0)
            {
                for (int i = 0; i < 10; i++)
                {
                    Sub_CTSectionsReplace_Z2.Add(new AutoDressSectionItem());
                }
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        IRecipeParameter IRecipeParameter.Clone()
        {
            RecipeInfoItem recipeInfoItem = CommonReflectionExtension.DeepCloneRecipe(this) as RecipeInfoItem;

            return recipeInfoItem;
        }
    }

    /// <summary>
    /// 更新切割模式事件
    /// </summary>
    public class RefreshCutModeEventArgs : HandleEventArgs
    {
        public CutMode CurrentCutMode { get; private set; }
        public bool IsUpdatePara { get; private set; }

        public RefreshCutModeEventArgs(CutMode currentCutMode, bool isUpdatePara)
        {
            CurrentCutMode = currentCutMode;
            IsUpdatePara = isUpdatePara;
        }
    }

    /// <summary>
    /// Sub C/T启用更新事件
    /// </summary>
    public class RefreshSubCTEnableStatusEventArgs : HandleEventArgs
    {
        public bool SubCTIsEnable { get; private set; }

        public RefreshSubCTEnableStatusEventArgs(bool subCTIsEnable)
        {
            SubCTIsEnable = subCTIsEnable;
        }
    }

    /// <summary>
    /// 多段自动磨刀 单段对象
    /// </summary>
    public class AutoDressSectionItem : ParameterObservable, IRecipeParameter
    {
        private double _speed = 0;

        /// <summary>
        /// 速度
        /// </summary>
        [ParameterInfo("切割参数2", "多段磨刀", "速度")]
        public double Speed
        {
            get => _speed;
            set
            {
                this.SetParameterValue(ref _speed, value);
            }
        }

        private int _lines = 0;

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
            }
        }

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <returns>对象</returns>
        public IRecipeParameter Clone()
        {
            return this.MemberwiseClone() as IRecipeParameter;
        }
    }
}
