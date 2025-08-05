using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.SecsGem;
using MwFramework.ManagerService;
using MXSDC2023.Models.EnumType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.Recipe
{
    /// <summary>
    /// 镭痕检测
    /// </summary>
    public class LGKerfCheckItem : ParameterObservable, IRecipeParameter, ICimRecipeItem
    {
        #region Properties


        private bool _enableLGKerf = false;
        /// <summary>
        /// 启用镭射痕中心校准
        /// </summary>
        [ParameterInfo("镭痕检测", "校准策略", "启用镭射痕中心校准")]
        public bool EnableLGKerf
        {
            get
            {
                return _enableLGKerf;
            }
            set
            {
                this.SetParameterValue(ref _enableLGKerf, value);
            }
        }

        private double _permissionByTargget = 0.01;
        /// <summary>
        /// 基于Target报警阈值
        /// </summary>
        [ParameterInfo("镭痕检测", "校准策略", "基于Target报警阈值")]
        public double PermissionByTargget

        {
            get
            {
                return _permissionByTargget;
            }
            set
            {
                this.SetParameterValue(ref _permissionByTargget, value);
            }
        }

        private double permissionByTarggetLimit = 0.05;
        /// <summary>
        /// 基于Target报警阈值最大值
        /// </summary>
        [ParameterInfo("镭痕检测", "校准策略", "基于Target报警阈值最大值")]
        public double PermissionByTarggetLimit
        {
            get { return permissionByTarggetLimit; }
            set
            {
                permissionByTarggetLimit = value;
                OnPropertyChanged(nameof(PermissionByTarggetLimit));
            }
        }

        private double _permissionByKerf = 0.01;
        /// <summary>
        /// 基于Kerf报警阈值
        /// </summary>
        [ParameterInfo("镭痕检测", "校准策略", "基于Kerf报警阈值")]
        public double PermissionByKerf
        {
            get
            {
                return _permissionByKerf;
            }
            set
            {
                this.SetParameterValue(ref _permissionByKerf, value);
            }
        }

        private double permissionByKerfLimit = 0.05;
        /// <summary>
        /// 基于Kerf报警阈值最大值
        /// </summary>
        [ParameterInfo("镭痕检测", "校准策略", "基于Kerf报警阈值最大值")]
        public double PermissionByKerfLimit
        {
            get { return permissionByKerfLimit; }
            set
            {
                permissionByKerfLimit = value;
                OnPropertyChanged(nameof(PermissionByKerfLimit));
            }
        }

        #region 刀痕检测算法

       
        private AlgorithmMode _z1AlgrithmMode = AlgorithmMode.Standard;
        /// <summary>
        /// Z1识别模式
        /// </summary>
        [ParameterInfo("镭痕检测", "刀痕检测算法", "Z1识别模式")]
        public AlgorithmMode Z1AlgrithmMode
        {
            get
            {
                return _z1AlgrithmMode;
            }
            set
            {
                this.SetParameterValue(ref _z1AlgrithmMode, value);
            }
        }

        
        private AlgorithmMode _z2AlgrithmMode = AlgorithmMode.Standard;
        /// <summary>
        /// Z2识别模式
        /// </summary>
        [ParameterInfo("镭痕检测", "刀痕检测算法", "Z2识别模式")]
        public AlgorithmMode Z2AlgrithmMode
        {
            get
            {
                return _z2AlgrithmMode;
            }
            set
            {
                this.SetParameterValue(ref _z2AlgrithmMode, value);
            }
        }

        #endregion


        #region 镭痕检测屏蔽范围

        private double _lgKerfCheckCenterZ1 = 0;
        /// <summary>
        /// z1中心屏蔽
        /// </summary>
        [ParameterInfo("镭痕检测", "镭痕检测屏蔽范围", "Z1中心屏蔽")]
        public double LGKerfCheckCenterZ1
        {
            get => _lgKerfCheckCenterZ1;
            set
            {
                this.SetParameterValue(ref _lgKerfCheckCenterZ1, value);
            }
        }

        private double _lgKerfCheckOutsideZ1;
        /// <summary>
        /// Z1外侧屏蔽
        /// </summary>
        [ParameterInfo("镭痕检测", "镭痕检测屏蔽范围", "Z1外侧屏蔽")]
        public double LGKerfCheckOutsideZ1
        {
            get => _lgKerfCheckOutsideZ1;
            set
            {
                this.SetParameterValue(ref _lgKerfCheckOutsideZ1, value);
            }
        }

        private double _lgKerfCheckCenterZ2;
        /// <summary>
        /// Z2中心屏蔽
        /// </summary>
        [ParameterInfo("镭痕检测", "镭痕检测屏蔽范围", "Z2中心屏蔽")]
        public double LGKerfCheckCenterZ2
        {
            get => _lgKerfCheckCenterZ2;
            set
            {
                this.SetParameterValue(ref _lgKerfCheckCenterZ2, value);
            }
        }

        private double _lgKerfCheckOutsideZ2;
        /// <summary>
        /// Z2外侧屏蔽
        /// </summary>
        [ParameterInfo("镭痕检测", "镭痕检测屏蔽范围", "Z2外侧屏蔽")]
        public double LGKerfCheckOutsideZ2
        {
            get => _lgKerfCheckOutsideZ2;
            set
            {
                this.SetParameterValue(ref _lgKerfCheckOutsideZ2, value);
            }
        }

        #endregion



        #region 光量


        private int _dirLiIght_LG = 100;
        /// <summary>
        /// 直光
        /// </summary>
        [ParameterInfo("镭痕检测", "光量", "直光")]
        public int DirLight_LG

        {
            get
            {
                return _dirLiIght_LG;
            }
            set
            {
                this.SetParameterValue(ref _dirLiIght_LG, value);
            }
        }

        private int _oblLightX_LG;
        /// <summary>
        /// 斜光X
        /// </summary>
        [ParameterInfo("镭痕检测", "光量", "斜光X")]
        public int OblLightX_LG
        {
            get
            {
                return _oblLightX_LG;
            }
            set
            {
                this.SetParameterValue(ref _oblLightX_LG, value);
            }
        }

      
        private int _oblLightY_LG;
        /// <summary>
        /// 斜光Y
        /// </summary>
        [ParameterInfo("镭痕检测", "光量", "斜光Y")]
        public int OblLightY_LG
        {
            get
            {
                return _oblLightY_LG;
            }
            set
            {
                this.SetParameterValue(ref _oblLightY_LG, value);
            }
        }

        
        private int _gain_LG = 1;
        /// <summary>
        /// 增益
        /// </summary>
        [ParameterInfo("镭痕检测", "光量", "增益")]
        public int Gain_LG
        {
            get
            {
                return _gain_LG;
            }
            set
            {
                this.SetParameterValue(ref _gain_LG, value);
            }
        }

        
        private int _exposure_LG = 500;
        /// <summary>
        /// 曝光
        /// </summary>
        [ParameterInfo("镭痕检测", "光量", "曝光")]
        public int Exposure_LG
        {
            get
            {
                return _exposure_LG;
            }
            set
            {
                this.SetParameterValue(ref _exposure_LG, value);
            }
        }

        
        private int _grayThreshold_LG = 20;
        /// <summary>
        /// 灰度阈值
        /// </summary>
        [ParameterInfo("镭痕检测", "光量", "灰度阈值")]
        public int GrayThreshold_LG
        {
            get
            {
                return _grayThreshold_LG;
            }
            set
            {
                this.SetParameterValue(ref _grayThreshold_LG, value);
            }
        }

        #endregion

        #region 允许值

        private int _kerfScore_Z1 = 60;
        /// <summary>
        /// Z1匹配得分
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z1匹配得分")]
        public int LGKerfScore_Z1
        {
            get
            {
                return _kerfScore_Z1;
            }
            set
            {
                this.SetParameterValue(ref _kerfScore_Z1, value);
            }
        }

        private int _kerfScore_Z2 = 60;
        /// <summary>
        /// Z2匹配得分
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z2匹配得分")]
        public int LGKerfScore_Z2
        {
            get
            {
                return _kerfScore_Z2;
            }
            set
            {
                this.SetParameterValue(ref _kerfScore_Z2, value);
            }
        }
        private ErrerCountermeasure1 _kerfScoreError = ErrerCountermeasure1.Call;
        /// <summary>
        /// 匹配得分处理对策
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "匹配得分处理对策")]
        public ErrerCountermeasure1 LGKerfScoreError
        {
            get
            {
                return _kerfScoreError;
            }
            set
            {
                this.SetParameterValue(ref _kerfScoreError, value);
            }
        }
        
        
        private double _kerfMaxWidth_Z1 = 0.025;
        /// <summary>
        /// Z1最大宽度(不含崩边)
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z1最大宽度(不含崩边)")]
        public double LGKerfMaxWidth_Z1

        {
            get
            {
                return _kerfMaxWidth_Z1;
            }
            set
            {
                this.SetParameterValue(ref _kerfMaxWidth_Z1, value);
            }
        }
        private double _kerfMaxWidth_Z2 = 0.025;
        /// <summary>
        /// Z2最大宽度(不含崩边)
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z2最大宽度(不含崩边)")]
        public double LGKerfMaxWidth_Z2

        {
            get
            {
                return _kerfMaxWidth_Z2;
            }
            set
            {
                this.SetParameterValue(ref _kerfMaxWidth_Z2, value);
            }
        }
        private ErrerCountermeasure2 _kerfMaxWidthError = ErrerCountermeasure2.Retry;
        /// <summary>
        /// 最大宽度处理对策
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "最大宽度处理对策")]
        public ErrerCountermeasure2 LGKerfMaxWidthError

        {
            get
            {
                return _kerfMaxWidthError;
            }
            set
            {
                this.SetParameterValue(ref _kerfMaxWidthError, value);
            }
        }

        private double _kerfMinWidth_Z1 = 0.02;
        /// <summary>
        /// Z1最小宽度(不含崩边)
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z1最小宽度(不含崩边)")]
        public double LGKerfMinWidth_Z1
        {
            get
            {
                return _kerfMinWidth_Z1;
            }
            set
            {
                this.SetParameterValue(ref _kerfMinWidth_Z1, value);
                if (_kerfMinWidth_Z1 >= LGKerfMaxWidth_Z1)
                {
                    LGKerfMaxWidth_Z1 = _kerfMinWidth_Z1;
                }
                if (_kerfMinWidth_Z1 >= LGKerfWidthChipping_Z1)
                {
                    LGKerfWidthChipping_Z1 = _kerfMinWidth_Z1;
                }
                if (_kerfMinWidth_Z1 / 2 >= LGKerfCenterChipping_Z1)
                {
                    LGKerfWidthChipping_Z1 = _kerfMinWidth_Z1 / 2;
                }
            }
        }
        private double _kerfMinWidth_Z2 = 0.02;
        /// <summary>
        /// Z2最小宽度(不含崩边)
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z2最小宽度(不含崩边)")]
        public double LGKerfMinWidth_Z2
        {
            get
            {
                return _kerfMinWidth_Z2;
            }
            set
            {
                if (_kerfMinWidth_Z2 >= LGKerfMaxWidth_Z2)
                {
                    LGKerfMaxWidth_Z2 = _kerfMinWidth_Z2;
                }
                if (_kerfMinWidth_Z2 >= LGKerfWidthChipping_Z2)
                {
                    LGKerfWidthChipping_Z2 = _kerfMinWidth_Z2;
                }
                if (_kerfMinWidth_Z2 >= LGKerfCenterChipping_Z2)
                {
                    LGKerfCenterChipping_Z2 = _kerfMinWidth_Z2;
                }
                this.SetParameterValue(ref _kerfMinWidth_Z2, value);

            }
        }
        private ErrerCountermeasure2 _kerfMinWidthError = ErrerCountermeasure2.Retry;
        /// <summary>
        /// 最小宽度处理对策
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "最小宽度处理对策")]
        public ErrerCountermeasure2 LGKerfMinWidthError
        {
            get
            {
                return _kerfMinWidthError;
            }
            set
            {
                this.SetParameterValue(ref _kerfMinWidthError, value);
            }
        }

        private double _kerfWidthChipping_Z1 = 0.05;
        /// <summary>
        /// Z1镭射痕宽度(不含崩边)
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z1镭射痕宽度(不含崩边)")]
        public double LGKerfWidthChipping_Z1
        {
            get
            {
                return _kerfWidthChipping_Z1;
            }
            set
            {
                this.SetParameterValue(ref _kerfWidthChipping_Z1, value);
            }
        }
        private double _kerfWidthChipping_Z2 = 0.05;
        /// <summary>
        /// Z2镭射痕宽度(不含崩边)
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z2镭射痕宽度(不含崩边)")]
        public double LGKerfWidthChipping_Z2
        {
            get
            {
                return _kerfWidthChipping_Z2;
            }
            set
            {
                this.SetParameterValue(ref _kerfWidthChipping_Z2, value);
            }
        }
        private ErrerCountermeasure2 _kerfWidthChippingError = ErrerCountermeasure2.Retry;
        /// <summary>
        /// 镭射痕宽度(不含崩边)处理对策
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "镭射痕宽度(不含崩边)处理对策")]
        public ErrerCountermeasure2 LGKerfWidthChippingError
        {
            get
            {
                return _kerfWidthChippingError;
            }
            set
            {
                this.SetParameterValue(ref _kerfWidthChippingError, value);
            }
        }
        
        private double _kerfCenterChipping_Z1 = 0.025;
        /// <summary>
        /// Z1中心线(含崩边)
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z1中心线(含崩边)")]
        public double LGKerfCenterChipping_Z1
        {
            get
            {
                return _kerfCenterChipping_Z1;
            }
            set
            {
                this.SetParameterValue(ref _kerfCenterChipping_Z1, value);
            }
        }
        private double _kerfCenterChipping_Z2 = 0.025;
        /// <summary>
        /// Z2中心线(含崩边)
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z2中心线(含崩边)")]
        public double LGKerfCenterChipping_Z2
        {
            get
            {
                return _kerfCenterChipping_Z2;
            }
            set
            {
                this.SetParameterValue(ref _kerfCenterChipping_Z2, value);
            }
        }
        private ErrerCountermeasure2 _kerfCenterChippingError = ErrerCountermeasure2.Retry;
        /// <summary>
        /// 中心线处理对策
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "中心线处理对策")]
        public ErrerCountermeasure2 LGKerfCenterChippingError
        {
            get
            {
                return _kerfCenterChippingError;
            }
            set
            {
                this.SetParameterValue(ref _kerfCenterChippingError, value);
            }
        }

        private double _kerfSizeChipping_Z1 = 0.05;
        /// <summary>
        /// Z1Chipping尺寸
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z1Chipping尺寸")]
        public double LGKerfSizeChipping_Z1
        {
            get
            {
                return _kerfSizeChipping_Z1;
            }
            set
            {
                this.SetParameterValue(ref _kerfSizeChipping_Z1, value);
            }
        }
        private double _kerfSizeChipping_Z2 = 0.05;
        /// <summary>
        /// Z2Chipping尺寸
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z2Chipping尺寸")]
        public double LGKerfSizeChipping_Z2
        {
            get
            {
                return _kerfSizeChipping_Z2;
            }
            set
            {
                this.SetParameterValue(ref _kerfSizeChipping_Z2, value);
            }
        }
        private ErrerCountermeasure2 _kerfSizeChippingError = ErrerCountermeasure2.Retry;
        /// <summary>
        /// Chipping尺寸处理对策
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Chipping尺寸处理对策")]
        public ErrerCountermeasure2 LGKerfSizeChippingError
        {
            get
            {
                return _kerfSizeChippingError;
            }
            set
            {
                this.SetParameterValue(ref _kerfSizeChippingError, value);
            }
        }

        private int _kerfAreaChipping_Z1 = 5000;
        /// <summary>
        /// Z1Chipping面积
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z1Chipping面积")]
        public int LGKerfAreaChipping_Z1
        {
            get
            {
                return _kerfAreaChipping_Z1;
            }
            set
            {
                this.SetParameterValue(ref _kerfAreaChipping_Z1, value);
            }
        }
        private int _kerfAreaChipping_Z2 = 5000;
        /// <summary>
        /// Z2Chipping面积
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Z2Chipping面积")]
        public int LGKerfAreaChipping_Z2
        {
            get
            {
                return _kerfAreaChipping_Z2;
            }
            set
            {
                this.SetParameterValue(ref _kerfAreaChipping_Z2, value);
            }
        }
        private ErrerCountermeasure2 _kerfAreaChippingError = ErrerCountermeasure2.Retry;
        /// <summary>
        /// Chipping面积处理对策
        /// </summary>
        [ParameterInfo("镭痕检测", "允许值", "Chipping面积处理对策")]
        public ErrerCountermeasure2 LGKerfAreaChippingError
        {
            get
            {
                return _kerfAreaChippingError;
            }
            set
            {
                this.SetParameterValue(ref _kerfAreaChippingError, value);
            }
        }

        #endregion


        #endregion

        /// <summary>
        /// 获取刀片LG Kerf检查参数
        /// </summary>
        /// <param name="mainAxis">轴</param>
        /// <returns>LG Kerf检查参数</returns>
        public BladeKerfCheckParameter GetKerfCheckParameter(MainAxis mainAxis)
        {
            BladeKerfCheckParameter bladeKerfCheck = null;
            if (mainAxis == MainAxis.Z1)
            {
                bladeKerfCheck = new BladeKerfCheckParameter()
                {
                    ScoreThreshold = new KerfCheckCondition<int, ErrerCountermeasure1>(this.LGKerfScore_Z1, this.LGKerfScoreError),
                    MaxWidthThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.LGKerfMaxWidth_Z1, this.LGKerfMaxWidthError),
                    MinWidthThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.LGKerfMinWidth_Z1, this.LGKerfMinWidthError),
                    WidthChippingThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.LGKerfWidthChipping_Z1, this.LGKerfWidthChippingError),
                    CenterChippingThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.LGKerfCenterChipping_Z1, this.LGKerfCenterChippingError),
                    SizeChippingThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.LGKerfSizeChipping_Z1, this.LGKerfSizeChippingError),
                    AreaChippingThreshold = new KerfCheckCondition<int, ErrerCountermeasure2>(this.LGKerfAreaChipping_Z1, this.LGKerfAreaChippingError),
                    InsideArea = LGKerfCheckCenterZ1 / 2,
                    OutsideArea = LGKerfCheckOutsideZ1 / 2,
                };
            }
            else
            {
                bladeKerfCheck = new BladeKerfCheckParameter()
                {
                    ScoreThreshold = new KerfCheckCondition<int, ErrerCountermeasure1>(this.LGKerfScore_Z2, this.LGKerfScoreError),
                    MaxWidthThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.LGKerfMaxWidth_Z2, this.LGKerfMaxWidthError),
                    MinWidthThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.LGKerfMinWidth_Z2, this.LGKerfMinWidthError),
                    WidthChippingThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.LGKerfWidthChipping_Z2, this.LGKerfWidthChippingError),
                    CenterChippingThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.LGKerfCenterChipping_Z2, this.LGKerfCenterChippingError),
                    SizeChippingThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.LGKerfSizeChipping_Z2, this.LGKerfSizeChippingError),
                    AreaChippingThreshold = new KerfCheckCondition<int, ErrerCountermeasure2>(this.LGKerfAreaChipping_Z2, this.LGKerfAreaChippingError),
                    InsideArea = LGKerfCheckCenterZ2 / 2,
                    OutsideArea = LGKerfCheckOutsideZ2 / 2,
                };
            }

            return bladeKerfCheck;
        }

        public CimPorperty GetPorperties()
        {
            CimHelper cimHelper = new CimHelper();
            return new CimPorperty() { Dic = cimHelper.PorpertiesValue(this), Obj = this };
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IRecipeParameter Clone()
        {
            LGKerfCheckItem lgKerfCheckItem = CommonReflectionExtension.DeepCloneRecipe(this) as LGKerfCheckItem;

            return lgKerfCheckItem;
        }
    }
}
