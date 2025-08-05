using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.SecsGem;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.Models.EnumType;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.Models.Parameter.Recipe
{
    /// <summary>
    /// 刀痕检测
    /// </summary>
    public class KerfCheckDataItem : ParameterObservable, IRecipeParameter, ICimRecipeItem
    {
        #region Properties

        /// <summary>
        /// 晶圆直径
        /// </summary>
        [XmlIgnore]
        private double ODiameter
        {
            get
            {
                if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem != null)
                {
                    return SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.ODiameter;
                }
                else
                {
                    return 0;
                }
            }
        }

        #region 检测频度

        private int _checkPerPiece = 0;

        /// <summary>
        /// 频度片数
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测频度", "频度片数")]
        public int CheckPerPiece
        {
            get => _checkPerPiece;
            set
            {
                if (_checkPerPiece == value)
                {
                    return;
                }

                this.SetParameterValue(ref _checkPerPiece, value);
            }
        }

        private int _checkPerLine = 0;

        /// <summary>
        /// 频度条数
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测频度", "频度条数")]
        public int CheckPerLine
        {
            get => _checkPerLine;
            set
            {
                if (_checkPerLine == value)
                {
                    return;
                }

                this.SetParameterValue(ref _checkPerLine, value);
            }
        }

        #region 每片加工物的检测频度

        private int _checkFrequencyCh1 = 0;

        /// <summary>
        /// CH1频率
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH1频率")]
        public int CheckFrequencyCh1
        {
            get => _checkFrequencyCh1;
            set
            {
                if (_checkFrequencyCh1 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _checkFrequencyCh1, value);
            }
        }

        private int _checkFirstLineCh1 = 0;

        /// <summary>
        /// CH1首次
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH1首次")]
        public int CheckFirstLineCh1
        {
            get => _checkFirstLineCh1;
            set
            {
                if (_checkFirstLineCh1 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _checkFirstLineCh1, value);
            }
        }

        private int _checkFrequencyCh2 = 0;

        /// <summary>
        /// CH2频率
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH2频率")]
        public int CheckFrequencyCh2
        {
            get => _checkFrequencyCh2;
            set
            {
                if (_checkFrequencyCh2 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _checkFrequencyCh2, value);
            }
        }

        private int _checkFirstLineCh2 = 0;

        /// <summary>
        /// CH2首次
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH2首次")]
        public int CheckFirstLineCh2
        {
            get => _checkFirstLineCh2;
            set
            {
                if (_checkFirstLineCh2 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _checkFirstLineCh2, value);
            }
        }

        private int _checkFrequencyCh3 = 0;

        /// <summary>
        /// CH3频率
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH3频率")]
        public int CheckFrequencyCh3
        {
            get => _checkFrequencyCh3;
            set
            {
                if (_checkFrequencyCh3 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _checkFrequencyCh3, value);
            }
        }

        private int _checkFirstLineCh3 = 0;

        /// <summary>
        /// CH3首次
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH3首次")]
        public int CheckFirstLineCh3
        {
            get => _checkFirstLineCh3;
            set
            {
                if (_checkFirstLineCh3 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _checkFirstLineCh3, value);
            }
        }

        private int _checkFrequencyCh4 = 0;

        /// <summary>
        /// CH4频率
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH4频率")]
        public int CheckFrequencyCh4
        {
            get => _checkFrequencyCh4;
            set
            {
                if (_checkFrequencyCh4 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _checkFrequencyCh4, value);
            }
        }

        private int _checkFirstLineCh4 = 0;

        /// <summary>
        /// CH4首次
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH4首次")]
        public int CheckFirstLineCh4
        {
            get => _checkFirstLineCh4;
            set
            {
                if (_checkFirstLineCh4 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _checkFirstLineCh4, value);
            }
        }

        #endregion

        #region 多点刀痕检测

        private int _multiCheckTimesCh1 = 0;

        /// <summary>
        /// CH1次数
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH1次数")]
        public int MultiCheckTimesCh1
        {
            get => _multiCheckTimesCh1;
            set
            {
                if (_multiCheckTimesCh1 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _multiCheckTimesCh1, value);
            }
        }

        private double _multiCheckIntervalCh1 = 0;

        /// <summary>
        /// CH1间隔
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH1间隔")]
        public double MultiCheckIntervalCh1
        {
            get => _multiCheckIntervalCh1;
            set
            {
                if (_multiCheckIntervalCh1 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _multiCheckIntervalCh1, value);

                var limit = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh2 - _multiCheckIntervalCh3 - _multiCheckIntervalCh4;
                if (limit >= 0)
                {
                    MultiCheckIntervalCh1Max = ODiameter - _multiCheckIntervalCh2 - _multiCheckIntervalCh3 - _multiCheckIntervalCh4;
                    MultiCheckIntervalCh2Max = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh3 - _multiCheckIntervalCh4;
                    MultiCheckIntervalCh3Max = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh2 - _multiCheckIntervalCh4;
                    MultiCheckIntervalCh4Max = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh2 - _multiCheckIntervalCh3;
                }
            }
        }

        private double _multiCheckIntervalCh1Max = 0;

        /// <summary>
        /// CH1间隔最大值
        /// </summary>
        [XmlIgnore]
        public double MultiCheckIntervalCh1Max
        {
            get => _multiCheckIntervalCh1Max;
            set
            {
                _multiCheckIntervalCh1Max = value;
                OnPropertyChanged(nameof(MultiCheckIntervalCh1Max));
            }
        }

        private int _multiCheckTimesCh2 = 0;

        /// <summary>
        /// CH2次数
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH2次数")]
        public int MultiCheckTimesCh2
        {
            get => _multiCheckTimesCh2;
            set
            {
                if (_multiCheckTimesCh2 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _multiCheckTimesCh2, value);
            }
        }

        private double _multiCheckIntervalCh2 = 0;

        /// <summary>
        /// CH2间隔
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH2间隔")]
        public double MultiCheckIntervalCh2
        {
            get => _multiCheckIntervalCh2;
            set
            {
                if (_multiCheckIntervalCh2 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _multiCheckIntervalCh2, value);

                var limit = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh2 - _multiCheckIntervalCh3 - _multiCheckIntervalCh4;
                if (limit >= 0)
                {
                    MultiCheckIntervalCh1Max = ODiameter - _multiCheckIntervalCh2 - _multiCheckIntervalCh3 - _multiCheckIntervalCh4;
                    MultiCheckIntervalCh2Max = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh3 - _multiCheckIntervalCh4;
                    MultiCheckIntervalCh3Max = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh2 - _multiCheckIntervalCh4;
                    MultiCheckIntervalCh4Max = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh2 - _multiCheckIntervalCh3;
                }
            }
        }

        private double _multiCheckIntervalCh2Max = 0;

        /// <summary>
        /// CH2间隔最大值
        /// </summary>
        [XmlIgnore]
        public double MultiCheckIntervalCh2Max
        {
            get => _multiCheckIntervalCh2Max;
            set
            {
                _multiCheckIntervalCh2Max = value;
                OnPropertyChanged(nameof(MultiCheckIntervalCh2Max));
            }
        }

        private int _multiCheckTimesCh3 = 0;

        /// <summary>
        /// CH3次数
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH3次数")]
        public int MultiCheckTimesCh3
        {
            get => _multiCheckTimesCh3;
            set
            {
                if (_multiCheckTimesCh3 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _multiCheckTimesCh3, value);
            }
        }

        private double _multiCheckIntervalCh3 = 0;

        /// <summary>
        /// CH3间隔
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH3间隔")]
        public double MultiCheckIntervalCh3
        {
            get => _multiCheckIntervalCh3;
            set
            {
                if (_multiCheckIntervalCh3 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _multiCheckIntervalCh3, value);

                var limit = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh2 - _multiCheckIntervalCh3 - _multiCheckIntervalCh4;
                if (limit >= 0)
                {
                    MultiCheckIntervalCh1Max = ODiameter - _multiCheckIntervalCh2 - _multiCheckIntervalCh3 - _multiCheckIntervalCh4;
                    MultiCheckIntervalCh2Max = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh3 - _multiCheckIntervalCh4;
                    MultiCheckIntervalCh3Max = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh2 - _multiCheckIntervalCh4;
                    MultiCheckIntervalCh4Max = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh2 - _multiCheckIntervalCh3;
                }
            }
        }

        private double _multiCheckIntervalCh3Max = 0;

        /// <summary>
        /// CH3间隔最大值
        /// </summary>
        [XmlIgnore]
        public double MultiCheckIntervalCh3Max
        {
            get => _multiCheckIntervalCh3Max;
            set
            {
                _multiCheckIntervalCh3Max = value;
                OnPropertyChanged(nameof(MultiCheckIntervalCh3Max));
            }
        }

        private int _multiCheckTimesCh4 = 0;

        /// <summary>
        /// CH4次数
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH4次数")]
        public int MultiCheckTimesCh4
        {
            get => _multiCheckTimesCh4;
            set
            {
                if (_multiCheckTimesCh4 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _multiCheckTimesCh4, value);
            }
        }

        private double _multiCheckIntervalCh4 = 0;

        /// <summary>
        /// CH4间隔
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "每片加工物的检测频度", "CH4间隔")]
        public double MultiCheckIntervalCh4
        {
            get => _multiCheckIntervalCh4;
            set
            {
                if (_multiCheckIntervalCh4 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _multiCheckIntervalCh4, value);

                var limit = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh2 - _multiCheckIntervalCh3 - _multiCheckIntervalCh4;
                if (limit >= 0)
                {
                    MultiCheckIntervalCh1Max = ODiameter - _multiCheckIntervalCh2 - _multiCheckIntervalCh3 - _multiCheckIntervalCh4;
                    MultiCheckIntervalCh2Max = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh3 - _multiCheckIntervalCh4;
                    MultiCheckIntervalCh3Max = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh2 - _multiCheckIntervalCh4;
                    MultiCheckIntervalCh4Max = ODiameter - _multiCheckIntervalCh1 - _multiCheckIntervalCh2 - _multiCheckIntervalCh3;
                }
            }
        }

        private double _multiCheckIntervalCh4Max = 0;

        /// <summary>
        /// CH1间隔最大值
        /// </summary>
        [XmlIgnore]
        public double MultiCheckIntervalCh4Max
        {
            get => _multiCheckIntervalCh4Max;
            set
            {
                _multiCheckIntervalCh4Max = value;
                OnPropertyChanged(nameof(MultiCheckIntervalCh4Max));
            }
        }

        #endregion

        #region Z2检测模式

        private KerfCheckMode_Z2 _kerfCheckModelZ2 = KerfCheckMode_Z2.No;

        /// <summary>
        /// Z2检测模式
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2检测模式", "Z2检测模式")]
        public KerfCheckMode_Z2 KerfCheckModelZ2
        {
            get => _kerfCheckModelZ2;
            set
            {
                if (_kerfCheckModelZ2 == value)
                {
                    return;
                }

                this.SetParameterValue(ref _kerfCheckModelZ2, value);
            }
        }

        private KerfCheckMode_Z2 _kerfCheckModelZ2Start = KerfCheckMode_Z2.No;

        /// <summary>
        /// Z2检测模式_首次
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2检测模式", "Z2检测模式_首次")]
        public KerfCheckMode_Z2 KerfCheckModelZ2Start
        {
            get => _kerfCheckModelZ2Start;
            set
            {
                if (_kerfCheckModelZ2Start == value)
                {
                    return;
                }

                this.SetParameterValue(ref _kerfCheckModelZ2Start, value);
            }
        }

        private KerfCheckMode_Z2 _kerfCheckMeode_Z2Fre = KerfCheckMode_Z2.No;

        /// <summary>
        /// Z2检测模式_频率
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2检测模式", "Z2检测模式_频率")]
        public KerfCheckMode_Z2 KerfCheckMeode_Z2Fre
        {
            get => _kerfCheckMeode_Z2Fre;
            set
            {
                if (_kerfCheckMeode_Z2Fre == value)
                {
                    return;
                }

                this.SetParameterValue(ref _kerfCheckMeode_Z2Fre, value);
            }
        }

        #endregion

        #endregion

        #region Z2参数(Step切割时)

        /// <summary>
        /// Z2参数是否可用
        /// </summary>
        public bool Z2ParaIsEnable { get; set; }

        private KerfCheckMethodZ2 _kerfCheckMethodZ2 = KerfCheckMethodZ2.Twice;

        /// <summary>
        /// 检测方法
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2参数(Step切割时)", "检测方法")]
        public KerfCheckMethodZ2 KerfCheckMethodZ2
        {
            get => _kerfCheckMethodZ2;
            set
            {
                this.SetParameterValue(ref _kerfCheckMethodZ2, value);
            }
        }

        #region 检测方法TWICE时有效

        private double _cutDepthZ2 = 0.01;

        /// <summary>
        /// 短切切入量
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2参数(Step切割时)", "切入量")]
        public double CutDepthZ2
        {
            get => this._cutDepthZ2;
            set
            {
                this.SetParameterValue(ref _cutDepthZ2, value);
            }
        }

        private double _cutSpeedZ2 = 30;

        /// <summary>
        /// 短切进刀速度
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2参数(Step切割时)", "进刀速度")]
        public double CutSpeedZ2
        {
            get => this._cutSpeedZ2;
            set
            {
                this.SetParameterValue(ref _cutSpeedZ2, value);
            }
        }

        private double _cutLength_Z2 = 30;

        /// <summary>
        /// 短切切割长度
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2参数(Step切割时)", "切割长度")]
        public double CutLength_Z2
        {
            get => _cutLength_Z2;
            set
            {
                this.SetParameterValue(ref _cutLength_Z2, value);
            }
        }

        private double _cutCheckPos_Z2 = 25;

        /// <summary>
        /// 短切检查位置
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2参数(Step切割时)", "检测位置")]
        public double CutCheckPos_Z2
        {
            get => this._cutCheckPos_Z2;
            set
            {
                this.SetParameterValue(ref _cutCheckPos_Z2, value);
            }
        }

        private int _retryTimes_Z2 = 3;

        /// <summary>
        /// 短切检查重试次数
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2参数(Step切割时)", "重试次数")]
        public int RetryTimes_Z2
        {
            get => this._retryTimes_Z2;
            set
            {
                this.SetParameterValue(ref _retryTimes_Z2, value);
            }
        }

        private double _retryMoveLength_Z2 = 0.5;

        /// <summary>
        /// 短切检查重试步进
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2参数(Step切割时)", "步进")]
        public double RetryMoveLength_Z2
        {
            get => this._retryMoveLength_Z2;
            set
            {
                this.SetParameterValue(ref _retryMoveLength_Z2, value);
            }
        }

        #endregion

        private int _dirLight_Z2 = 100;

        /// <summary>
        /// Z2直光
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2参数(Step切割时)", "Z2直光")]
        public int DirLight_Z2
        {
            get => this._dirLight_Z2;
            set
            {
                this.SetParameterValue(ref _dirLight_Z2, value);
            }
        }

        private int _oblLight_Z2 = 0;

        /// <summary>
        /// Z2斜光X
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2参数(Step切割时)", "Z2斜光X")]
        public int OblLight_Z2
        {
            get => this._oblLight_Z2;
            set
            {
                this.SetParameterValue(ref _oblLight_Z2, value);
            }
        }

        private int _oblLightY_Z2 = 0;

        /// <summary>
        /// Z2斜光Y
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "Z2参数(Step切割时)", "Z2斜光Y")]
        public int OblLightY_Z2
        {
            get => this._oblLightY_Z2;
            set
            {
                this.SetParameterValue(ref _oblLightY_Z2, value);
            }
        }


        private int _exposure_Z2 = 0;

        /// <summary>
        /// Z2斜光Y
        /// </summary>
        [ParameterInfo("刀痕检测参数3", "Z2参数(Step切割时)", "Z2短切曝光")]
        public int Exposure_Z2
        {
            get => this._exposure_Z2;
            set
            {
                this.SetParameterValue(ref _exposure_Z2, value);
            }
        }

        private int _gain_Z2 = 0;

        /// <summary>
        /// Z2斜光Y
        /// </summary>
        [ParameterInfo("刀痕检测参数3", "Z2参数(Step切割时)", "Z2短切增益")]
        public int Gain_Z2
        {
            get => this._gain_Z2;
            set
            {
                this.SetParameterValue(ref _gain_Z2, value);
            }
        }

        #endregion

        #region 检测模式



        private KerfCheckMode _kerfCheckMode = KerfCheckMode.Operator;

        /// <summary>
        /// 检测类型
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测类型", "检测类型")]
        public KerfCheckMode KerfCheckMode
        {
            get => _kerfCheckMode;
            set
            {
                if (_kerfCheckMode == value)
                {
                    return;
                }

                this.SetParameterValue(ref _kerfCheckMode, value);
            }
        }


        private int _kerfScore_Z1 = 60;

        /// <summary>
        /// Z1匹配得分
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z1匹配得分")]
        public int KerfScore_Z1
        {
            get => _kerfScore_Z1;
            set
            {
                this.SetParameterValue(ref _kerfScore_Z1, value);
            }
        }

        private int _kerfScore_Z2 = 60;

        /// <summary>
        /// Z2匹配得分
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z2匹配得分")]
        public int KerfScore_Z2
        {
            get => _kerfScore_Z2;
            set
            {
                this.SetParameterValue(ref _kerfScore_Z2, value);
            }
        }

        private ErrerCountermeasure1 _kerfScoreError = ErrerCountermeasure1.Call;

        /// <summary>
        /// 匹配得分处理对策
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "匹配得分处理对策")]
        public ErrerCountermeasure1 KerfScoreError
        {
            get => _kerfScoreError;
            set
            {
                this.SetParameterValue(ref _kerfScoreError, value);
            }
        }

        #region 中心偏移

        private double _kerfCenterOffset_Z1 = 0.003;

        /// <summary>
        /// Z1中心偏移呼叫
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z1中心偏移呼叫")]
        public double KerfCenterOffset_Z1
        {
            get => _kerfCenterOffset_Z1;
            set
            {
                this.SetParameterValue(ref _kerfCenterOffset_Z1, value);
            }
        }

        private double _kerfCenterOffset_Z2 = 0.003;

        /// <summary>
        /// Z2中心偏移呼叫
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z2中心偏移呼叫")]
        public double KerfCenterOffset_Z2
        {
            get => _kerfCenterOffset_Z2;
            set
            {
                this.SetParameterValue(ref _kerfCenterOffset_Z2, value);
            }
        }

        private double _kerfAutoAdjust_Z1 = 0.001;

        /// <summary>
        /// Z1中心偏移自动调整阈值
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z1中心偏移自动调整阈值")]
        public double KerfAutoAdjust_Z1
        {
            get => _kerfAutoAdjust_Z1;
            set
            {
                this.SetParameterValue(ref _kerfAutoAdjust_Z1, value);
            }
        }

        private double _kerfAutoAdjust_Z2 = 0.001;

        /// <summary>
        /// Z2中心偏移自动调整阈值
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z2中心偏移自动调整阈值")]
        public double KerfAutoAdjust_Z2
        {
            get => _kerfAutoAdjust_Z2;
            set
            {
                this.SetParameterValue(ref _kerfAutoAdjust_Z2, value);
            }
        }

        #endregion

        #region 刀痕宽度(不含崩边)

        private double _kerfMaxWidth_Z1 = 0.025;

        /// <summary>
        /// Z1最大宽度
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z1最大宽度")]
        public double KerfMaxWidth_Z1
        {
            get => _kerfMaxWidth_Z1;
            set
            {
                this.SetParameterValue(ref _kerfMaxWidth_Z1, value);
            }
        }

        private double _kerfMaxWidth_Z2 = 0.025;

        /// <summary>
        /// Z2最大宽度
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z2最大宽度")]
        public double KerfMaxWidth_Z2
        {
            get => _kerfMaxWidth_Z2;
            set
            {
                this.SetParameterValue(ref _kerfMaxWidth_Z2, value);
            }
        }

        private ErrerCountermeasure2 _kerfMaxWidthError = ErrerCountermeasure2.Retry;

        /// <summary>
        /// 最大宽度处理对策
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "最大宽度处理对策")]
        public ErrerCountermeasure2 KerfMaxWidthError
        {
            get => _kerfMaxWidthError;
            set
            {
                this.SetParameterValue(ref _kerfMaxWidthError, value);
            }
        }

        private double _kerfMinWidth_Z1 = 0.02;

        /// <summary>
        /// Z1最小宽度
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z1最小宽度")]
        public double KerfMinWidth_Z1
        {
            get => _kerfMinWidth_Z1;
            set
            {
                this.SetParameterValue(ref _kerfMinWidth_Z1, value);
                if (_kerfMinWidth_Z1 >= KerfMaxWidth_Z1)
                {
                    KerfMaxWidth_Z1 = _kerfMinWidth_Z1;
                }

                if (_kerfMinWidth_Z1 >= KerfWidthChipping_Z1)
                {
                    KerfWidthChipping_Z1 = _kerfMinWidth_Z1;
                }

                if (_kerfMinWidth_Z1 / 2 >= KerfCenterChipping_Z1)
                {
                    KerfWidthChipping_Z1 = _kerfMinWidth_Z1 / 2;
                }
            }
        }

        private double _kerfMinWidth_Z2 = 0.02;

        /// <summary>
        /// Z2最小宽度
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z2最小宽度")]
        public double KerfMinWidth_Z2
        {
            get => _kerfMinWidth_Z2;
            set
            {
                this.SetParameterValue(ref _kerfMinWidth_Z2, value);
                if (_kerfMinWidth_Z2 >= KerfMaxWidth_Z2)
                {
                    KerfMaxWidth_Z2 = _kerfMinWidth_Z2;
                }

                if (_kerfMinWidth_Z2 >= KerfWidthChipping_Z2)
                {
                    KerfWidthChipping_Z2 = _kerfMinWidth_Z2;
                }

                if (_kerfMinWidth_Z2 >= KerfCenterChipping_Z2)
                {
                    KerfCenterChipping_Z2 = _kerfMinWidth_Z2;
                }
            }
        }

        private ErrerCountermeasure2 _kerfMinWidthError = ErrerCountermeasure2.Retry;

        /// <summary>
        /// 最小宽度处理对策
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "最小宽度处理对策")]
        public ErrerCountermeasure2 KerfMinWidthError
        {
            get => _kerfMinWidthError;
            set
            {
                this.SetParameterValue(ref _kerfMinWidthError, value);
            }
        }

        private double _kerfWidthChipping_Z1 = 0.05;

        /// <summary>
        /// Z1刀痕宽度(含崩边)
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z1刀痕宽度(含崩边)")]
        public double KerfWidthChipping_Z1
        {
            get => _kerfWidthChipping_Z1;
            set
            {
                this.SetParameterValue(ref _kerfWidthChipping_Z1, value);
            }
        }

        private double _kerfWidthChipping_Z2 = 0.05;

        /// <summary>
        /// Z2刀痕宽度(含崩边)
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z2刀痕宽度(含崩边)")]
        public double KerfWidthChipping_Z2
        {
            get => _kerfWidthChipping_Z2;
            set
            {
                this.SetParameterValue(ref _kerfWidthChipping_Z2, value);
            }
        }

        private ErrerCountermeasure2 _kerfWidthChippingError = ErrerCountermeasure2.Retry;

        /// <summary>
        /// 刀痕宽度(含崩边)处理对策
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "刀痕宽度(含崩边)处理对策")]
        public ErrerCountermeasure2 KerfWidthChippingError
        {
            get => _kerfWidthChippingError;
            set
            {
                this.SetParameterValue(ref _kerfWidthChippingError, value);
            }
        }

        private double _kerfCenterChipping_Z1 = 0.025;

        /// <summary>
        /// Z1中心线(含崩边)
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z1中心线(含崩边)")]
        public double KerfCenterChipping_Z1
        {
            get => _kerfCenterChipping_Z1;
            set
            {
                this.SetParameterValue(ref _kerfCenterChipping_Z1, value);
            }
        }

        private double _kerfCenterChipping_Z2 = 0.025;

        /// <summary>
        /// Z2中心线(含崩边)
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z2中心线(含崩边)")]
        public double KerfCenterChipping_Z2
        {
            get => _kerfCenterChipping_Z2;
            set
            {
                this.SetParameterValue(ref _kerfCenterChipping_Z2, value);
            }
        }

        private ErrerCountermeasure2 _kerfCenterChippingError = ErrerCountermeasure2.Retry;

        /// <summary>
        /// 中心线(含崩边)处理对策
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "中心线(含崩边)处理对策")]
        public ErrerCountermeasure2 KerfCenterChippingError
        {
            get => _kerfCenterChippingError;
            set
            {
                this.SetParameterValue(ref _kerfCenterChippingError, value);
            }
        }

        private double _kerfSizeChipping_Z1 = 0.05;

        /// <summary>
        /// 崩边尺寸
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z1崩边尺寸")]
        public double KerfSizeChipping_Z1
        {
            get => _kerfSizeChipping_Z1;
            set
            {
                this.SetParameterValue(ref _kerfSizeChipping_Z1, value);
            }
        }

        private double _kerfSizeChipping_Z2 = 0.05;

        /// <summary>
        /// Z2崩边尺寸
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z2崩边尺寸")]
        public double KerfSizeChipping_Z2
        {
            get => _kerfSizeChipping_Z2;
            set
            {
                this.SetParameterValue(ref _kerfSizeChipping_Z2, value);
            }
        }

        private ErrerCountermeasure2 _kerfSizeChippingError = ErrerCountermeasure2.Retry;

        /// <summary>
        /// 崩边尺寸处理对策
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "崩边尺寸处理对策")]
        public ErrerCountermeasure2 KerfSizeChippingError
        {
            get => _kerfSizeChippingError;
            set
            {
                this.SetParameterValue(ref _kerfSizeChippingError, value);
            }
        }

        private int _kerfAreaChipping_Z1 = 5000;

        /// <summary>
        /// Z1崩边面积
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z1崩边面积")]
        public int KerfAreaChipping_Z1
        {
            get => _kerfAreaChipping_Z1;
            set
            {
                this.SetParameterValue(ref _kerfAreaChipping_Z1, value);
            }
        }

        private int _kerfAreaChipping_Z2 = 5000;

        /// <summary>
        /// Z2崩边面积
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Z2崩边面积")]
        public int KerfAreaChipping_Z2
        {
            get => _kerfAreaChipping_Z2;
            set
            {
                this.SetParameterValue(ref _kerfAreaChipping_Z2, value);
            }
        }

        private ErrerCountermeasure2 _kerfAreaChippingError = ErrerCountermeasure2.Retry;

        /// <summary>
        /// 崩边面积处理对策
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "崩边面积处理对策")]
        public ErrerCountermeasure2 KerfAreaChippingError
        {
            get => _kerfAreaChippingError;
            set
            {
                this.SetParameterValue(ref _kerfAreaChippingError, value);
            }
        }

        private double _yoffest = 0.006;

        /// <summary>
        /// Y允许偏移(BY Target)
        /// </summary>
        [ParameterInfo("刀痕检测参数1", "检测模式", "Y允许偏移(BY Target)")]
        public double Yoffset
        {
            get => _yoffest;
            set
            {
                this.SetParameterValue(ref _yoffest, value);
            }
        }

        #endregion

        #endregion

        private KerfCheckPos _kerfCheckPos = KerfCheckPos.Teach;

        /// <summary>
        /// 检测设置
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "参数设置", "检测设置")]
        public KerfCheckPos KerfCheckPos
        {
            get => _kerfCheckPos;
            set
            {
                if (_kerfCheckPos == value)
                {
                    return;
                }

                this.SetParameterValue(ref _kerfCheckPos, value);
            }
        }


        private int _z1Sensitivity = 2;

        /// <summary>
        /// 检测设置
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "参数设置", "Z1灵敏度")]
        public int Z1Sensitivity
        {
            get => _z1Sensitivity;
            set
            {
                if (_z1Sensitivity == value)
                {
                    return;
                }

                this.SetParameterValue(ref _z1Sensitivity, value);
            }
        }



        private int _z2Sensitivity = 2;

        /// <summary>
        /// 检测设置
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "参数设置", "Z2灵敏度")]
        public int Z2Sensitivity
        {
            get => _z2Sensitivity;
            set
            {
                if (_z2Sensitivity == value)
                {
                    return;
                }

                this.SetParameterValue(ref _z2Sensitivity, value);
            }
        }


        private int _retryTimes = 3;

        /// <summary>
        /// 重试次数
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "参数设置", "重试次数")]
        public int RetryTimes
        {
            get => _retryTimes;
            set
            {
                if (_retryTimes == value)
                {
                    return;
                }

                this.SetParameterValue(ref _retryTimes, value);
            }
        }

        private double _retryIndex = 1;

        /// <summary>
        /// 重试步进
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "参数设置", "重试步进")]
        public double RetryIndex
        {
            get => _retryIndex;
            set
            {
                if (Math.Abs(_retryIndex - value) < 0.00005)
                {
                    return;
                }

                this.SetParameterValue(ref _retryIndex, value);
            }
        }

        private int _airBlowTime = 2;

        /// <summary>
        /// Kerf检查吹气时间
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "参数设置", "吹气时间")]
        public int AirBlowTime
        {
            get => _airBlowTime;
            set
            {
                if (_airBlowTime == value)
                {
                    return;
                }

                this.SetParameterValue(ref _airBlowTime, value);
            }
        }

        #region 刀痕检测屏蔽范围

        private double _kerfCheckCenterZ1 = 0;

        /// <summary>
        /// z1中心屏蔽
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "刀痕检测屏蔽范围", "Z1中心屏蔽")]
        public double KerfCheckCenterZ1
        {
            get => _kerfCheckCenterZ1;
            set
            {
                this.SetParameterValue(ref _kerfCheckCenterZ1, value);
            }
        }

        private double _kerfCheckOutsideZ1;

        /// <summary>
        /// Z1外侧屏蔽
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "刀痕检测屏蔽范围", "Z1外侧屏蔽")]
        public double KerfCheckOutsideZ1
        {
            get => _kerfCheckOutsideZ1;
            set
            {
                this.SetParameterValue(ref _kerfCheckOutsideZ1, value);
            }
        }

        private double _kerfCheckCenterZ2;

        /// <summary>
        /// Z2中心屏蔽
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "刀痕检测屏蔽范围", "Z2中心屏蔽")]
        public double KerfCheckCenterZ2
        {
            get => _kerfCheckCenterZ2;
            set
            {
                this.SetParameterValue(ref _kerfCheckCenterZ2, value);
            }
        }

        private double _kerfCheckOutsideZ2;

        /// <summary>
        /// Z2外侧屏蔽
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "刀痕检测屏蔽范围", "Z2外侧屏蔽")]
        public double KerfCheckOutsideZ2
        {
            get => _kerfCheckOutsideZ2;
            set
            {
                this.SetParameterValue(ref _kerfCheckOutsideZ2, value);
            }
        }

        #endregion

        private bool _isAutoFocus;

        /// <summary>
        /// 自动聚焦
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "参数设置", "自动聚焦")]
        public bool IsAutoFocus
        {
            get => _isAutoFocus;
            set
            {
                this.SetParameterValue(ref _isAutoFocus, value);
            }
        }

        #region 光量

        private int _dirLight = 100;

        /// <summary>
        /// 直光
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "光量", "直光")]
        public int DirLight
        {
            get => _dirLight;
            set
            {
                this.SetParameterValue(ref _dirLight, value);
            }
        }

        private int _oblLight;

        /// <summary>
        /// 斜光X
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "光量", "斜光X")]
        public int OblLight
        {
            get => _oblLight;
            set
            {
                this.SetParameterValue(ref _oblLight, value);
            }
        }

        private int _oblLightY;

        /// <summary>
        /// 斜光Y
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "光量", "斜光Y")]
        public int OblLightY
        {
            get => _oblLightY;
            set
            {
                this.SetParameterValue(ref _oblLightY, value);
            }
        }

        private int _exposure = 500;

        /// <summary>
        /// 曝光
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "光量", "曝光")]
        public int Exposure
        {
            get => _exposure;
            set
            {
                this.SetParameterValue(ref _exposure, value);
            }
        }

        private int _gain = 1;

        /// <summary>
        /// 增益
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "光量", "增益")]
        public int Gain
        {
            get => _gain;
            set
            {
                this.SetParameterValue(ref _gain, value);
            }
        }

        private int _grayThreshold = 20;

        /// <summary>
        /// 灰度阈值
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "光量", "灰度阈值")]
        public int GrayThreshold
        {
            get => _grayThreshold;
            set
            {
                this.SetParameterValue(ref _grayThreshold, value);
            }
        }

        #endregion

        #region 刀痕检测算法

        private AlgorithmMode _algorithmMode_Z1 = AlgorithmMode.Standard;

        /// <summary>
        /// Z1中心屏蔽
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "刀痕检测算法", "Z1中心屏蔽")]
        public AlgorithmMode AlgorithmMode_Z1
        {
            get => _algorithmMode_Z1;
            set
            {
                this.SetParameterValue(ref _algorithmMode_Z1, value);
            }
        }

        private AlgorithmMode _algorithmMode_Z2;

        /// <summary>
        /// Z2中心屏蔽
        /// </summary>
        [ParameterInfo("刀痕检测参数2", "刀痕检测算法", "Z2中心屏蔽")]
        public AlgorithmMode AlgorithmMode_Z2
        {
            get => _algorithmMode_Z2;
            set
            {
                this.SetParameterValue(ref _algorithmMode_Z2, value);
            }
        }

        #endregion

        #endregion

        /// <summary>
        /// 获取kerf检查频率，每次均需Clone新的数据避免切割中途修改数据不生效
        /// </summary>
        /// <returns>检查频率</returns>
        [CimIgnore]
        public Dictionary<EChannelType, Tuple<int, int>> GetCheckFrequency()
        {
            Dictionary<EChannelType, Tuple<int, int>> _checkFrequencyDic = null;

            _checkFrequencyDic = new Dictionary<EChannelType, Tuple<int, int>>()
                {
                    { EChannelType.CH1,new Tuple<int, int>(_checkFirstLineCh1,_checkFrequencyCh1) },
                    { EChannelType.CH2,new Tuple<int, int>(_checkFirstLineCh2,_checkFrequencyCh2) },
                    { EChannelType.CH3,new Tuple<int, int>(_checkFirstLineCh3,_checkFrequencyCh3) },
                    { EChannelType.CH4,new Tuple<int, int>(_checkFirstLineCh4,_checkFrequencyCh4) },
                };

            return _checkFrequencyDic;
        }

        private Dictionary<EChannelType, Tuple<int, double>> _multiPointDic = null;

        /// <summary>
        /// 获取多点检测参数
        /// </summary>
        /// <returns>检测参数</returns>
        [CimIgnore]
        public Dictionary<EChannelType, Tuple<int, double>> GetMultiPointParameter()
        {
            _multiPointDic = new Dictionary<EChannelType, Tuple<int, double>>()
                {
                    { EChannelType.CH1, new Tuple<int, double>(MultiCheckTimesCh1, MultiCheckIntervalCh1) },
                    { EChannelType.CH2, new Tuple<int, double>(MultiCheckTimesCh2, MultiCheckIntervalCh2) },
                    { EChannelType.CH3, new Tuple<int, double>(MultiCheckTimesCh3, MultiCheckIntervalCh3) },
                    { EChannelType.CH4, new Tuple<int, double>(MultiCheckTimesCh4, MultiCheckIntervalCh4) },
                };

            return _multiPointDic;
        }

        /// <summary>
        /// 获取刀片Kerf检查参数
        /// </summary>
        /// <param name="mainAxis">轴</param>
        /// <returns>刀片Kerf检查参数</returns>
        public BladeKerfCheckParameter GetKerfCheckParameter(MainAxis mainAxis)
        {
            BladeKerfCheckParameter bladeKerfCheck = null;
            if (mainAxis == MainAxis.Z1)
            {
                bladeKerfCheck = new BladeKerfCheckParameter()
                {
                    ScoreThreshold = new KerfCheckCondition<int, ErrerCountermeasure1>(this.KerfScore_Z1, this.KerfScoreError),
                    CenterErrorThreshold = this.KerfCenterOffset_Z1,
                    KerfAutoAdjustThreshold = this.KerfAutoAdjust_Z1,
                    MaxWidthThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.KerfMaxWidth_Z1, this.KerfMaxWidthError),
                    MinWidthThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.KerfMinWidth_Z1, this.KerfMinWidthError),
                    WidthChippingThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.KerfWidthChipping_Z1, this.KerfWidthChippingError),
                    CenterChippingThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.KerfCenterChipping_Z1, this.KerfCenterChippingError),
                    SizeChippingThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.KerfSizeChipping_Z1, this.KerfSizeChippingError),
                    AreaChippingThreshold = new KerfCheckCondition<int, ErrerCountermeasure2>(this.KerfAreaChipping_Z1, this.KerfAreaChippingError),
                    InsideArea = this.KerfCheckCenterZ1 / 2,
                    OutsideArea = this.KerfCheckOutsideZ1 / 2,
                };
            }
            else
            {
                bladeKerfCheck = new BladeKerfCheckParameter()
                {
                    ScoreThreshold = new KerfCheckCondition<int, ErrerCountermeasure1>(this.KerfScore_Z2, this.KerfScoreError),
                    CenterErrorThreshold = this.KerfCenterOffset_Z2,
                    KerfAutoAdjustThreshold = this.KerfAutoAdjust_Z2,
                    MaxWidthThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.KerfMaxWidth_Z2, this.KerfMaxWidthError),
                    MinWidthThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.KerfMinWidth_Z2, this.KerfMinWidthError),
                    WidthChippingThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.KerfWidthChipping_Z2, this.KerfWidthChippingError),
                    CenterChippingThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.KerfCenterChipping_Z2, this.KerfCenterChippingError),
                    SizeChippingThreshold = new KerfCheckCondition<double, ErrerCountermeasure2>(this.KerfSizeChipping_Z2, this.KerfSizeChippingError),
                    AreaChippingThreshold = new KerfCheckCondition<int, ErrerCountermeasure2>(this.KerfAreaChipping_Z2, this.KerfAreaChippingError),
                    InsideArea = this.KerfCheckCenterZ2 / 2,
                    OutsideArea = this.KerfCheckOutsideZ2 / 2,
                };
            }

            return bladeKerfCheck;
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>克隆值</returns>
        IRecipeParameter IRecipeParameter.Clone()
        {
            KerfCheckDataItem kerfCheckDataItem = CommonReflectionExtension.DeepCloneRecipe(this) as KerfCheckDataItem;

            return kerfCheckDataItem;
        }

        /// <summary>
        /// 获取属性
        /// </summary>
        /// <returns>cim属性</returns>
        public CimPorperty GetPorperties()
        {
            CimHelper cimHelper = new CimHelper();
            return new CimPorperty() { Dic = cimHelper.PorpertiesValue(this), Obj = this };
        }
    }

    /// <summary>
    /// 刀片kerf检查参数
    /// </summary>
    public class BladeKerfCheckParameter
    {
        /// <summary>
        /// 重试步进
        /// </summary>
        public double RetryStep { get; set; } = 0;

        /// <summary>
        /// 匹配得分判断
        /// </summary>
        public KerfCheckCondition<int, ErrerCountermeasure1> ScoreThreshold { get; set; } = new KerfCheckCondition<int, ErrerCountermeasure1>(60, ErrerCountermeasure1.Call);

        /// <summary>
        /// 中心偏移呼叫阈值
        /// 大于该阈值报警呼叫
        /// </summary>
        public double CenterErrorThreshold { get; set; } = 0.003;

        /// <summary>
        /// 中心偏移自动调整阈值
        /// </summary>
        public double KerfAutoAdjustThreshold { get; set; } = 0.001;

        /// <summary>
        /// 最大宽度判断
        /// </summary>
        public KerfCheckCondition<double, ErrerCountermeasure2> MaxWidthThreshold { get; set; } =
            new KerfCheckCondition<double, ErrerCountermeasure2>(0.025, ErrerCountermeasure2.Retry);

        /// <summary>
        /// 最小宽度判断
        /// </summary>
        public KerfCheckCondition<double, ErrerCountermeasure2> MinWidthThreshold { get; set; } =
            new KerfCheckCondition<double, ErrerCountermeasure2>(0.02, ErrerCountermeasure2.Retry);

        /// <summary>
        /// 刀痕宽度(含崩边)
        /// </summary>
        public KerfCheckCondition<double, ErrerCountermeasure2> WidthChippingThreshold { get; set; } =
            new KerfCheckCondition<double, ErrerCountermeasure2>(0.05, ErrerCountermeasure2.Retry);

        /// <summary>
        /// 中心线(含崩边)
        /// </summary>
        public KerfCheckCondition<double, ErrerCountermeasure2> CenterChippingThreshold { get; set; } =
            new KerfCheckCondition<double, ErrerCountermeasure2>(0.025, ErrerCountermeasure2.Retry);

        /// <summary>
        /// 崩边尺寸
        /// </summary>
        public KerfCheckCondition<double, ErrerCountermeasure2> SizeChippingThreshold { get; set; } =
            new KerfCheckCondition<double, ErrerCountermeasure2>(0.05, ErrerCountermeasure2.Retry);

        /// <summary>
        /// 崩边面积
        /// </summary>
        public KerfCheckCondition<int, ErrerCountermeasure2> AreaChippingThreshold { get; set; } =
            new KerfCheckCondition<int, ErrerCountermeasure2>(5000, ErrerCountermeasure2.Retry);

        /// <summary>
        /// 外侧屏蔽区域
        /// </summary>
        public double OutsideArea { get; set; } = 0;

        /// <summary>
        /// 内侧屏蔽区域
        /// </summary>
        public double InsideArea { get; set; } = 0;
    }

    /// <summary>
    /// Kerf检查判断条件
    /// </summary>
    public struct KerfCheckCondition<T, T1>
        where T : struct
        where T1 : Enum
    {
        /// <summary>
        /// 阈值
        /// </summary>
        public T Threshold { get; set; }

        /// <summary>
        /// 处理类型
        /// </summary>
        public T1 ErrorAction { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="threshold">阈值</param>
        /// <param name="condition">处理类型</param>
        public KerfCheckCondition(T threshold, T1 condition)
        {
            Threshold = threshold;
            ErrorAction = condition;
        }
    }
}
