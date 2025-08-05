using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.SecsGem;
using MaxwellFramework.Core.Attributes;
using MwFramework.Controls.Components;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace MXSDC2023.Models.ProcessData
{
    /// <summary>
    /// 临时生效数据
    /// (部分数据仅当前面生效数据)
    /// </summary>
    [Singleton]
    //[CimInclude]
    public class ProcessTempData : PropertyChangedBase
    {
        private Dictionary<EChannelType, ChCutApplyParameter> _chCutParamDic = new Dictionary<EChannelType, ChCutApplyParameter>();

        #region Fields

        /// <summary>
        /// 对位计时器
        /// </summary>
        private Stopwatch _alignStopwatch = new Stopwatch();

        /// <summary>
        /// 切割流程计时器
        /// </summary>
        private Stopwatch _cutStopwatch = new Stopwatch();

        /// <summary>
        /// 暂停计时器
        /// </summary>
        private Stopwatch _pauseStopwatch = new Stopwatch();

        /// <summary>
        /// 高度校正提前修改标识
        /// </summary>
        private bool _isHeightPreModify = false;

        /// <summary>
        /// 进刀速度提前修改标识
        /// </summary>
        private bool _isFeedSpeedPreModify = false;

        /// <summary>
        /// 对位开始时间
        /// </summary>
        private DateTime _alignStartTime;

        public bool IsCurrentPieceNormalFinished { get; set; } = false;

        public bool IsSkipUnloadStep { get; set; } = false;

        #endregion

        #region Properties

        #region 应用参数相关

        /// <summary>
        /// Kerf和短切参数
        /// </summary>
        public KerfCheckTempData KerfCheckTempData { get; private set; } = new KerfCheckTempData();

        private EChannelType _currentChannel = EChannelType.CH1;

        /// <summary>
        /// 设定当前执行CH
        /// </summary>
        //[CimInclude("CHANNEL")]
        public EChannelType CurrentChannel
        {
            get => _currentChannel;
            set
            {
                if (_currentChannel != value)
                {
                    _currentChannel = value;
                    OnPropertyChanged(nameof(CurrentChannel));
                    
                }
                CimReport.Instance.SVIDPropertyReport(this, nameof(CurrentChannel));
            }
        }

        public event Action UIShowChannelChanged;

        #region 磨刀专用参数

        /// <summary>
        /// 磨刀刀数
        /// </summary>
        public int SharpenCount { get; private set; }

        /// <summary>
        /// 磨刀板X宽度
        /// </summary>
        public double XLength { get; private set; }

        /// <summary>
        /// 磨刀板Y宽度
        /// </summary>
        public double YLength { get; private set; }

        /// <summary>
        /// 磨刀位置
        /// </summary>
        public Point SharpenPosition { get; private set; }

        /// <summary>
        /// 磨刀速度段参数
        /// </summary>
        public List<SharpenSectionParam> SharpenSections { get; private set; }

        /// <summary>
        /// 累计基准线Y向补偿Z1
        /// </summary>
        public double CumulativeYOffsetZ1 { get; private set; }

        /// <summary>
        /// 累计基准线Y向补偿Z2
        /// </summary>
        public double CumulativeYOffsetZ2 { get; private set; }

        #endregion

        #region 手动切割使用

        /// <summary>
        /// 手动切割刀数
        /// </summary>
        public int ManualCutCount { get; private set; } = 0;

        /// <summary>
        /// 切割开始时间
        /// </summary>
        public DateTime CutStartTime { get; set; }

        /// <summary>
        /// 切割结束时间
        /// </summary>
        public DateTime CutEndTime { get; set; }
        #endregion

        /// <summary>
        /// 首刀位置
        /// (对准生成数据前、手动切割时设定)
        /// </summary>
        public Point FirstCutLinePoint
        {
            get
            {
                //当运行内存中无相应首刀位置数据时，需从持久化数据中获取当前CH首刀位置
                if (!_chCutParamDic.ContainsKey(_currentChannel))
                {
                    var cutHelper = IoC.Get<CutHelper>();
                    var cutAlignData = cutHelper.CutPosData.ChannelAlignDataList.Find(w => w.ChannelType == _currentChannel);

                    if (cutAlignData != null)
                    {
                        _chCutParamDic.Add(_currentChannel, new ChCutApplyParameter()
                        {
                            FirstCutLinePoint = new Point(cutAlignData.FirstCutlineX, cutAlignData.FirstCutlineY),
                        });
                    }
                    else
                    {
                        _chCutParamDic.Add(_currentChannel, new ChCutApplyParameter());
                    }
                }

                //若首刀位置为0的非法值时也需要从持久化数据中获取当前CH首刀位置
                if (ValueCompareHelper.DoubleEqualityCompare(_chCutParamDic[_currentChannel].FirstCutLinePoint.X, 0)
                    || ValueCompareHelper.DoubleEqualityCompare(_chCutParamDic[_currentChannel].FirstCutLinePoint.Y, 0))
                {
                    var cutHelper = IoC.Get<CutHelper>();
                    var cutAlignData = cutHelper.CutPosData.ChannelAlignDataList.Find(w => w.ChannelType == _currentChannel);

                    if (cutAlignData != null)
                    {
                        return new Point(cutAlignData.FirstCutlineX, cutAlignData.FirstCutlineY);
                    }
                }

                return _chCutParamDic[_currentChannel].FirstCutLinePoint;
            }
        }

        /// <summary>
        /// 对准类型
        /// </summary>
        public EAlignMode AlignType { get; private set; }

        /// <summary>
        /// Z1最终应用高度
        /// </summary>
        public double Z1Height
        {
            get
            {
                if (!_chCutParamDic.ContainsKey(_currentChannel))
                {
                    _chCutParamDic.Add(_currentChannel, new ChCutApplyParameter());
                }

                if (CutMode != CutMode.Sub_Index)
                {
                    return _chCutParamDic[_currentChannel].Z1Height + Z1HeightOffset;
                }
                else
                {
                    //SubIndex模式下
                    var cutHelper = IoC.Get<CutHelper>();

                    if (cutHelper.CutCmdData != null && cutHelper.CutCmdData.Count > 0)
                    {
                        if (cutHelper.CmdIndex < cutHelper.CutCmdData.Count)
                        {
                            var cmdItem = cutHelper.CutCmdData[cutHelper.CmdIndex == -1 ? 0 : cutHelper.CmdIndex];

                            if (cmdItem != null)
                            {
                                int phaseIndex = cmdItem.PhaseIndex;

                                if (_chCutParamDic[_currentChannel].Z1HeightPhaseDir.ContainsKey(phaseIndex))
                                {
                                    return _chCutParamDic[_currentChannel].Z1HeightPhaseDir[phaseIndex] + Z1HeightOffset;
                                }
                            }
                        }
                    }

                    return _chCutParamDic[_currentChannel].Z1HeightPhaseDir[0] + Z1HeightOffset;
                }
            }
        }

        /// <summary>
        /// Z2最终应用高度
        /// </summary>
        public double Z2Height
        {
            get
            {
                if (!_chCutParamDic.ContainsKey(_currentChannel))
                {
                    _chCutParamDic.Add(_currentChannel, new ChCutApplyParameter());
                }

                if (CutMode != CutMode.Sub_Index)
                {
                    return _chCutParamDic[_currentChannel].Z2Height + Z2HeightOffset;
                }
                else
                {
                    //SubIndex模式下
                    var cutHelper = IoC.Get<CutHelper>();

                    if (cutHelper.CutCmdData != null && cutHelper.CutCmdData.Count > 0)
                    {
                        if (cutHelper.CmdIndex < cutHelper.CutCmdData.Count)
                        {
                            var cmdItem = cutHelper.CutCmdData[cutHelper.CmdIndex == -1 ? 0 : cutHelper.CmdIndex];

                            if (cmdItem != null)
                            {
                                int phaseIndex = cmdItem.PhaseIndex;

                                if (_chCutParamDic[_currentChannel].Z2HeightPhaseDir.ContainsKey(phaseIndex))
                                {
                                    return _chCutParamDic[_currentChannel].Z2HeightPhaseDir[phaseIndex] + Z2HeightOffset;
                                }
                            }
                        }
                    }

                    return _chCutParamDic[_currentChannel].Z2HeightPhaseDir[0] + Z2HeightOffset;
                }
            }
        }

        private double _z1HeightOffset = 0;

        /// <summary>
        /// Z1刀高偏移值
        /// </summary>
        public double Z1HeightOffset
        {
            get => this._z1HeightOffset;
            set
            {
                _z1HeightOffset = value;
                NotifyOfPropertyChange();
            }
        }

        private double _z2HeightOffset = 0;

        /// <summary>
        /// Z2刀高偏移值
        /// </summary>
        public double Z2HeightOffset
        {
            get => _z2HeightOffset;
            set
            {
                _z2HeightOffset = value;
                NotifyOfPropertyChange();
            }
        }

        /// <summary>
        /// Z1刀高单次调整值
        /// </summary>
        public double Z1SingleHeightOffset { get; private set; }

        /// <summary>
        /// Z2刀高单次调整值
        /// </summary>
        public double Z2SingleHeightOffset { get; private set; }

        /// <summary>
        /// 当前应用的切割速度
        /// </summary>
        public double CutSpeedValue
        {
            get
            {
                if (!_chCutParamDic.ContainsKey(_currentChannel))
                {
                    _chCutParamDic.Add(_currentChannel, new ChCutApplyParameter());
                }

                if (CutMode != CutMode.Sub_Index)
                {
                    return _chCutParamDic[_currentChannel].CutSpeedValue + CutSpeedOffset;
                }
                else
                {
                    //SubIndex模式下
                    var cutHelper = IoC.Get<CutHelper>();

                    if (cutHelper.CutCmdData != null && cutHelper.CutCmdData.Count > 0)
                    {
                        if (cutHelper.CmdIndex < cutHelper.CutCmdData.Count)
                        {
                            var cmdItem = cutHelper.CutCmdData[cutHelper.CmdIndex == -1 ? 0: cutHelper.CmdIndex];

                            if (cmdItem != null)
                            {
                                int phaseIndex = cmdItem.PhaseIndex;

                                if (_chCutParamDic[_currentChannel].CutSpeedPhaseDir.ContainsKey(phaseIndex))
                                {
                                    return _chCutParamDic[_currentChannel].CutSpeedPhaseDir[phaseIndex] + CutSpeedOffset;
                                }
                            }
                        }
                    }

                    return _chCutParamDic[_currentChannel].CutSpeedPhaseDir[0] + CutSpeedOffset;
                }
            }
        }

        private double _cutSpeedOffset = 0;

        /// <summary>
        /// 切割速度调整值
        /// </summary>
        public double CutSpeedOffset
        {
            get => _cutSpeedOffset;
            set
            {
                _cutSpeedOffset = value;
                NotifyOfPropertyChange(nameof(CutSpeedOffset));
            }
        }

        /// <summary>
        /// 使用切割模式(此模式无需区分CH)
        /// </summary>
        public CutMode CutMode { get; private set; }

        /// <summary>
        /// 使用切割方式
        /// </summary>
        public CutMethod CutMethod
        {
            get
            {
                if (!_chCutParamDic.ContainsKey(_currentChannel))
                {
                    _chCutParamDic.Add(_currentChannel, new ChCutApplyParameter());
                }

                return _chCutParamDic[_currentChannel].CutMethod;
            }
        }

        /// <summary>
        /// 使用切割方向
        /// </summary>
        public CutDirection CutDirection
        {
            get
            {
                if (!_chCutParamDic.ContainsKey(_currentChannel))
                {
                    _chCutParamDic.Add(_currentChannel, new ChCutApplyParameter());
                }

                return _chCutParamDic[_currentChannel].CutDirection;
            }
        }
        #endregion

        /// <summary>
        /// 是否全自动开始前已经ncs
        /// </summary>
        public bool IsCutFaiure { get; set; } = false;

        /// <summary>
        /// 是否全自动开始前已经ncs
        /// </summary>
        public bool IsSetupBeforeStarting { get; set; }
        /// <summary>
        /// 是否继续切割
        /// (人工界面输入的继续切割)
        /// </summary>
        public bool IsContinueCut { get; set; }

        /// <summary>
        /// 流程操作类型
        /// (辅助流程跳转)
        /// </summary>
        public ProcessOpType OperationType { get; set; } = ProcessOpType.StandBy;

        /// <summary>
        /// 手动切割偏移
        /// </summary>
        public double ManualCutOffset { get; set; }

        /// <summary>
        /// 自动切割偏移
        /// </summary>
        public double AutoCutOffset { get; set; }

        /// <summary>
        /// 通道步进参数
        /// </summary>
        public Dictionary<EChannelType, double> CHStepDic { get; private set; } = new Dictionary<EChannelType, double>();

        /// <summary>
        /// 对位流程执行状态
        /// </summary>
        public List<CHAngleItem> CHAlignDic { get; private set; } = new List<CHAngleItem>();

        /// <summary>
        /// 当前片切割过程中是否发生过异常导致跳刀行为
        /// </summary>
        public bool IsSkipCutline { get; private set; } = false;

        /// <summary>
        /// 当次加工中是否发生过定义异常片的行为
        /// </summary>
        public bool IsProcessError { get; private set; } = false;

        /// <summary>
        /// 当前片是否执行过自动对准
        /// </summary>
        public bool IsAlignDone { get; private set; } = false;

        /// <summary>
        /// 无法恢复全自动加工（部分报警发生时）
        /// </summary>
        public bool IsUnRecovery { get; private set; } = false;

        #region 状态

        #region UI扩展
        private EChannelType _uiShowChannel;

        /// <summary>
        /// UI显示通道
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public EChannelType UIShowChannel
        {
            get => _uiShowChannel;
            set
            {
                _uiShowChannel = value;
                UIShowChannelChanged?.Invoke();
                NotifyOfPropertyChange(nameof(UIShowChannel));
            }
        }

        private double _lowAngleAdjustScore;

        /// <summary>
        /// 低倍调整得分
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public double LowAngleAdjustScore
        {
            get => _lowAngleAdjustScore;
            set
            {
                if (_lowAngleAdjustScore != value)
                {
                    _lowAngleAdjustScore = value;
                    OnPropertyChanged(nameof(LowAngleAdjustScore));
                }
            }
        }

        private ObservableCollectionExtension<CHAdjustScoreData> _highAngleAdjustScoreList = new ObservableCollectionExtension<CHAdjustScoreData>()
        {
            new CHAdjustScoreData()
            {
                WaferChannel = EChannelType.CH1,
            },
            new CHAdjustScoreData()
            {
                WaferChannel = EChannelType.CH2,
            },
            new CHAdjustScoreData()
            {
                WaferChannel = EChannelType.CH3,
            },
            new CHAdjustScoreData()
            {
                WaferChannel = EChannelType.CH4,
            },
        };

        /// <summary>
        /// 高倍调整得分
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public ObservableCollectionExtension<CHAdjustScoreData> HighAngleAdjustScoreList
        {
            get => _highAngleAdjustScoreList;
            set
            {
                if (_highAngleAdjustScoreList != value)
                {
                    _highAngleAdjustScoreList = value;
                    OnPropertyChanged(nameof(HighAngleAdjustScoreList));
                }
            }
        }

        private double _alignTime;

        /// <summary>
        /// 对位流程时间(ms)
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public double AlignTime
        {
            get => _alignTime;
            set
            {
                if (_alignTime != value)
                {
                    _alignTime = value;
                    OnPropertyChanged(nameof(AlignTime));
                }
            }
        }

        /// <summary>
        /// 切割流程时间(ms)
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public double CutTime { get; private set; }

        /// <summary>
        /// 对位实时用时(s)
        /// </summary>
        public double AlignRealTime
        {
            get
            {
                return (DateTime.Now - _alignStartTime).TotalSeconds;
            }
        }

        private string _cleanPartStatus = "待机中";

        /// <summary>
        /// 清洗部状态
        /// </summary>
        public string CleanPartStatus
        {
            get { return _cleanPartStatus; }
            set
            {
                if (_cleanPartStatus != value)
                {
                    _cleanPartStatus = value;
                    OnPropertyChanged(nameof(CleanPartStatus));
                }
            }
        }

        private string _cuttingPartStatus = "待机中";

        /// <summary>
        /// 切割部状态
        /// </summary>
        public string CuttingPartStatus
        {
            get { return _cuttingPartStatus; }
            set
            {
                if (_cuttingPartStatus != value)
                {
                    _cuttingPartStatus = value;
                    OnPropertyChanged(nameof(CuttingPartStatus));
                }
            }
        }

        private string _transportPartStatus = "待机中";

        /// <summary>
        /// 搬运部状态
        /// </summary>
        public string TransportPartStatus
        {
            get { return _transportPartStatus; }
            set
            {
                if (_transportPartStatus != value)
                {
                    _transportPartStatus = value;
                    OnPropertyChanged(nameof(TransportPartStatus));
                }
            }
        }

        #endregion

        /// <summary>
        /// 指示实时更新切割速度标志
        /// </summary>
        public bool IsNeedUpdateCutSpeed { get; set; } = false;

        /// <summary>
        /// 指示实时更新Z1切割刀高标志
        /// </summary>
        public bool IsNeedUpdateZ1CutHight { get; set; } = false;

        /// <summary>
        /// 指示实时更新Z2切割刀高标志
        /// </summary>
        public bool IsNeedUpdateZ2CutHight { get; set; } = false;

        /// <summary>
        /// 是否在切割流程中
        /// （切割和磨刀过程需要赋值，短切后面再考虑）
        /// set:切割中；rese非切割中；
        /// </summary>
        public ManualResetEvent OnCutStepEvent { get; set; } = new ManualResetEvent(false);

        /// <summary>
        /// 短切切割流程中
        /// </summary>
        public ManualResetEvent OnShortCutStepEvent { get; set; } = new ManualResetEvent(false);

        /// <summary>
        /// 切割流程相关处理中信号标识（用于防止流程重入时的异常）
        /// </summary>
        public ManualResetEvent OnCutHandle { get; set; } = new ManualResetEvent(false);

        /// <summary>
        /// 自动磨刀过程中标识
        /// </summary>
        public ManualResetEvent OnDressEvent { get; set; } = new ManualResetEvent(false);

        /// <summary>
        /// 是否在对位流程中 传递参数为相机名
        /// set:对位中；reset:非对位中
        /// </summary>
        public ManualResetEventEx<string> OnAlignStepEvent { get; set; } = new ManualResetEventEx<string>(false);

        /// <summary>
        /// 刀痕检测的检测模式标识
        /// </summary>
        public ManualResetEventEx<EKerfCheckType> OnKerfCheckStepEvent { get; set; } = new ManualResetEventEx<EKerfCheckType>(false);

        /// <summary>
        /// 终止全自动信号
        /// </summary>
        public AutoResetEvent StopAutoEvent { get; private set; } = new AutoResetEvent(false);

        /// <summary>
        /// PC触发停止信号
        /// </summary>
        public AutoResetEvent CancelResetEvent { get; private set; } = new AutoResetEvent(false);

        /// <summary>
        /// 暂停信号
        /// </summary>
        //public ManualResetEventSlim PauseResetEvent { get; private set; } = new ManualResetEventSlim(true);

        public ManualResetEventEx<string> PauseResetEvent { get; private set; } = new ManualResetEventEx<string>(true);

        /// <summary>
        /// PLC初始化状态
        /// </summary>
        public bool IsSystemInitial { get; set; } = false;

        /// <summary>
        /// 低倍 标定偏移
        /// </summary>
        public Point LowCalibOffset { get; private set; } = new Point(0, 0);

        /// <summary>
        /// 切割过程中发生急停报警
        /// </summary>
        public bool EmergencyStopAlarm { get; set; } = false;

        /// <summary>
        /// 主轴1应用速度
        /// </summary>
        public float SpindleRevZ1 { get; private set; } = 0;

        /// <summary>
        /// 主轴2应用速度
        /// </summary>
        public float SpindleRevZ2 { get; private set; } = 0;

        /// <summary>
        /// 刀高更改需要执行NCS
        /// </summary>
        public bool IsNeedNCS { get; set; } = false;

        /// <summary>
        /// 指定的CH面切割顺序
        /// </summary>
        public List<EChannelType> CutCHList { get; private set; }

        /// <summary>
        /// Z1KerfCheck位置调整后的转换系数
        /// </summary>
        public double Z1KerfPosConvert { get; set; } = double.NaN;

        /// <summary>
        /// Z2KerfCheck位置调整后的转换系数
        /// </summary>
        public double Z2KerfPosConvert { get; set; } = double.NaN;

        /// <summary>
        /// Z2短切KerfCheck位置调整后的转换系数
        /// </summary>
        public double Z2ShortCutKerfPosConvert { get; set; } = double.NaN;

        /// <summary>
        /// 刷新对位结果
        /// </summary>
        public event Action<bool> RefreshAlignResultEvent;

        /// <summary>
        /// 扫码结果
        /// </summary>
        private string _barcodeString = "";

        /// <summary>
        /// 扫码结果 (仅存储当前最新扫码结果)
        /// </summary>
        public string BarcodeString
        {
            get => _barcodeString;
            set
            {
                _barcodeString = value;
                NotifyOfPropertyChange();
            }
        }

        /// <summary>
        /// 当设备因软急停/急停暂停时的标识
        /// </summary>
        public bool IsEMOPaused { get; private set; } = false;

        public string CH1AlignImagePath { get; private set; }

        public string CH2AlignImagePath { get; private set; }

        public string KC1ImagePath { get; private set; }

        public string KC2ImagePath { get; private set; }
        #endregion

        #endregion

        #region Methods

        /// <summary>
        /// 设定切割首刀位置
        /// </summary>
        /// <param name="channelType">通道类型</param>
        /// <param name="point">首刀切割位置</param>
        public void SetFirstCutLinePos(EChannelType channelType, Point point)
        {
            if (_chCutParamDic.ContainsKey(channelType))
            {
                _chCutParamDic[channelType].FirstCutLinePoint = point;
            }
            else
            {
                _chCutParamDic.Add(channelType,new ChCutApplyParameter()
                {
                    FirstCutLinePoint = point,
                });
            }
        }

        /// <summary>
        /// 设定流程中应用的主轴速度
        /// </summary>
        /// <param name="z1Speed">z1主轴速度</param>
        /// <param name="z2Speed">z2主轴速度</param>
        public void SetSpindleRev(float z1Speed, float z2Speed)
        {
            SpindleRevZ1 = z1Speed;
            SpindleRevZ2 = z2Speed;
        }

        /// <summary>
        /// 设定低倍拉直偏移值
        /// </summary>
        /// <param name="xOffset">x偏移</param>
        /// <param name="yOffset">y偏移</param>
        public void SetLowCalibOffset(double xOffset, double yOffset)
        {
            var cutHelper = IoC.Get<CutHelper>();
            cutHelper.CutPosData.LowAngleCalibOffset = new Point(xOffset, yOffset);

            LowCalibOffset = new Point(xOffset, yOffset);
        }

        /// <summary>
        /// 设定通道步进
        /// </summary>
        /// <param name="steps">通道步进值</param>
        /// <param name="cutCHList">切割顺序</param>
        public void SetCHStep(Dictionary<EChannelType, double> steps, List<EChannelType> cutCHList)
        {
            CHStepDic = steps;
            CutCHList = cutCHList;
        }

        /// <summary>
        /// 设定手动切割参数
        /// </summary>
        /// <param name="channelType">通道类型</param>
        /// <param name="z1Height">z1切割高度</param>
        /// <param name="z2Height">z2切割高度</param>
        /// <param name="cutSpeed">切割速度</param>
        /// <param name="method">切割方式</param>
        /// <param name="cutMode">切割模式</param>
        /// <param name="cutDirection">切割方向</param>
        /// <param name="alignType">执行对准类型</param>
        /// <param name="manualCutCount">手动切割刀数</param>
        public void SetManualCuttingParameter(EChannelType channelType, double z1Height, double z2Height, double cutSpeed, CutMethod method, CutMode cutMode, CutDirection cutDirection, EAlignMode alignType, int manualCutCount)
        {
            SetCuttingParameter(channelType, z1Height, z2Height, cutSpeed, method, cutMode, cutDirection, alignType);
            ManualCutCount = manualCutCount;
        }

        /// <summary>
        /// 设定切割参数
        /// </summary>
        /// <param name="channelType">通道类型</param>
        /// <param name="z1Height">z1切割高度</param>
        /// <param name="z2Height">z2切割高度</param>
        /// <param name="cutSpeed">切割速度</param>
        /// <param name="method">切割方式</param>
        /// <param name="cutMode">切割模式</param>
        /// <param name="cutDirection">切割方向</param>
        /// <param name="alignType">执行对准类型</param>
        public void SetCuttingParameter(EChannelType channelType, double z1Height, double z2Height, double cutSpeed, CutMethod method, CutMode cutMode, CutDirection cutDirection, EAlignMode alignType)
        {
            if (_chCutParamDic.ContainsKey(channelType))
            {
                _chCutParamDic[channelType].Z1Height = z1Height;
                _chCutParamDic[channelType].Z2Height = z2Height;
                _chCutParamDic[channelType].CutSpeedValue = cutSpeed;
                _chCutParamDic[channelType].CutMethod = method;
                _chCutParamDic[channelType].CutDirection = cutDirection;

                if (cutMode == CutMode.Sub_Index)
                {
                    var indexCHParameter = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic()[channelType];

                    if (indexCHParameter != null)
                    {
                        //筛选出进行实切的切割道
                        var subIndexCutLines = indexCHParameter.CutLinesList.Where(r =>
                        {
                            bool result = r.Speed > 0;
                            switch (method)
                            {
                                case CutMethod.Z1:
                                    result &= r.Z1CutHight > 0.01;
                                    break;
                                case CutMethod.Z2:
                                    result &= r.Z2CutHight > 0.01;
                                    break;
                                case CutMethod.Dual:
                                case CutMethod.Step:
                                    result &= r.Z1CutHight > 0.01 && r.Z2CutHight > 0.01;
                                    break;
                                default:
                                    break;
                            }
                            return result;
                        }).Select(r => r).ToList();

                        _chCutParamDic[channelType].CutSpeedPhaseDir.Clear();
                        _chCutParamDic[channelType].Z1HeightPhaseDir.Clear();
                        _chCutParamDic[channelType].Z2HeightPhaseDir.Clear();

                        for (int i = 0; i < subIndexCutLines.Count; i++)
                        {
                            _chCutParamDic[channelType].CutSpeedPhaseDir.Add(i, subIndexCutLines[i].Speed);
                            _chCutParamDic[channelType].Z1HeightPhaseDir.Add(i, subIndexCutLines[i].Z1CutHight);
                            _chCutParamDic[channelType].Z2HeightPhaseDir.Add(i, subIndexCutLines[i].Z2CutHight);
                        }
                    }
                }
            }
            else
            {
                ChCutApplyParameter chCutApplyParameter = new ChCutApplyParameter()
                {
                    Z1Height = z1Height,
                    Z2Height = z2Height,
                    CutSpeedValue = cutSpeed,
                    CutMethod = method,
                    CutDirection = cutDirection,
                };

                if (cutMode == CutMode.Sub_Index)
                {
                    var indexCHParameter = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic()[channelType];

                    if (indexCHParameter != null)
                    {
                        //筛选出进行实切的切割道
                        var subIndexCutLines = indexCHParameter.CutLinesList.Where(r =>
                        {
                            bool result = r.Speed > 0;
                            switch (method)
                            {
                                case CutMethod.Z1:
                                    result &= r.Z1CutHight > 0.01;
                                    break;
                                case CutMethod.Z2:
                                    result &= r.Z2CutHight > 0.01;
                                    break;
                                case CutMethod.Dual:
                                case CutMethod.Step:
                                    result &= r.Z1CutHight > 0.01 && r.Z2CutHight > 0.01;
                                    break;
                                default:
                                    break;
                            }
                            return result;
                        }).Select(r => r).ToList();

                        chCutApplyParameter.CutSpeedPhaseDir.Clear();
                        chCutApplyParameter.Z1HeightPhaseDir.Clear();
                        chCutApplyParameter.Z2HeightPhaseDir.Clear();

                        for (int i = 0; i < subIndexCutLines.Count; i++)
                        {
                            chCutApplyParameter.CutSpeedPhaseDir.Add(i, subIndexCutLines[i].Speed);
                            chCutApplyParameter.Z1HeightPhaseDir.Add(i, subIndexCutLines[i].Z1CutHight);
                            chCutApplyParameter.Z2HeightPhaseDir.Add(i, subIndexCutLines[i].Z2CutHight);
                        }
                    }
                }
                _chCutParamDic.Add(channelType, chCutApplyParameter);
            }

            CutMode = cutMode;

            AlignType = alignType;
        }

        /// <summary>
        /// 设定磨刀参数
        /// </summary>
        /// <param name="channelType">通道类型</param>
        /// <param name="xLength">x方向宽度</param>
        /// <param name="yLength">y方向宽度</param>
        /// <param name="sharpenSections">磨刀速度参数</param>
        /// <param name="sharpenPosition">磨刀位置</param>
        /// <param name="z1Height">z1切割高度</param>
        /// <param name="z2Height">z2切割高度</param>
        /// <param name="sharpenCount">磨刀刀数</param>
        /// <param name="method">切割方式</param>
        /// <param name="cutMode">切割模式</param>
        /// <param name="cutDirection">切割方向</param>
        public void SetSharpenParameter(EChannelType channelType, double xLength, double yLength, List<SharpenSectionParam> sharpenSections, Point sharpenPosition, double z1Height, double z2Height, int sharpenCount, CutMethod method, CutMode cutMode, CutDirection cutDirection)
        {
            SharpenPosition = sharpenPosition;
            SharpenCount = sharpenCount;
            XLength = xLength;
            YLength = yLength;
            SharpenSections = sharpenSections;
            SetCuttingParameter(channelType, z1Height, z2Height, 0, method, cutMode, cutDirection, EAlignMode.Normal);
        }

        /// <summary>
        /// 变更切割方法(影响未切割的所有CH的切割方式)
        /// </summary>
        /// <param name="channelType">通道类型</param>
        /// <param name="method">切割方法</param>
        /// <param name="isUseAnotherBlade">是否因为使用另外一把刀进行转换</param>
        public void ChangeCutMethod(EChannelType channelType, CutMethod method, bool isUseAnotherBlade = false)
        {
            if (_chCutParamDic.ContainsKey(channelType))
            {
                _chCutParamDic[channelType].CutMethod = method;
            }
            else
            {
                _chCutParamDic.Add(channelType, new ChCutApplyParameter()
                {
                    CutMethod = method,
                });
            }

            //若因为破刀切换切割方式进行转换则需将所有切割模式修改
            if (isUseAnotherBlade)
            {
                foreach (var item in _chCutParamDic)
                {
                    item.Value.CutMethod = method;
                }
            }
        }

        /// <summary>
        /// 设定切割高度
        /// </summary>
        /// <param name="channelType">通道类型</param>
        /// <param name="z1Height">z1切割高度</param>
        /// <param name="z2Height">z2切割高度</param>
        public void SetCuttingHeightValue(EChannelType channelType, double z1Height, double z2Height)
        {
            if (_chCutParamDic.ContainsKey(channelType))
            {
                _chCutParamDic[channelType].Z1Height = z1Height;
                _chCutParamDic[channelType].Z2Height = z2Height;
            }
            else
            {
                _chCutParamDic.Add(channelType, new ChCutApplyParameter()
                {
                    Z1Height = z1Height,
                    Z2Height = z2Height,
                });
            }
        }

        /// <summary>
        /// 清除切割速度与切割高度偏移值
        /// </summary>
        public void ClearSpeedAndHeightOffset(bool isFinishCut = false)
        {
            if(isFinishCut)
            {
                CutSpeedOffset = 0;
                Z1HeightOffset = 0;
                Z2HeightOffset = 0;

                Z1SingleHeightOffset = 0;
                Z2SingleHeightOffset = 0;
            }
            else
            {
                /*未实际更新的值不能清除*/
                if (!IsNeedUpdateCutSpeed)
                {
                    CutSpeedOffset = 0;
                }

                if (!IsNeedUpdateZ1CutHight)
                {
                    Z1HeightOffset = 0;
                    Z1SingleHeightOffset = 0;
                }

                if (!IsNeedUpdateZ2CutHight)
                {
                    Z2HeightOffset = 0;
                    Z2SingleHeightOffset = 0;
                }
            }
           
        }

        /// <summary>
        /// 设置Z1刀高调整值
        /// </summary>
        /// <param name="z1HeightAdjustValue">z1刀高调整值</param>
        /// <param name="preModify">是否为全自动开始前修改</param>
        /// <returns>true:需要更新Z1刀高 false:无需更新Z1刀高</returns>
        public bool SetZ1HeightAdjustValue(double z1HeightAdjustValue, bool preModify = false)
        {
            if (this.CutMode == CutMode.Sub_Index)
            {
                LogService.LogShowString($"当前暂不支持SubIndex模式下更改切割高度！");
                return false;
            }

            _isHeightPreModify = preModify;

            //不再进行修正值为0/修正前后数据不变的判断
            var z1hight = Z1Height;
            Z1HeightOffset += z1HeightAdjustValue;
            Z1SingleHeightOffset = z1HeightAdjustValue;
            IsNeedUpdateZ1CutHight = true;
            IsNeedNCS = true;
            LogService.LogDebugInfo($"通道:{CurrentChannel},切割中Z1刀高修正,{z1hight}->{Z1Height}.");

            return true;
        }

        /// <summary>
        /// 设置Z2刀高调整值
        /// </summary>
        /// <param name="z2HeightAdjustValue">z2刀高调整值</param>
        /// <param name="preModify">是否为全自动开始前修改</param>
        /// <returns>true:需要更新Z2刀高 false:无需更新Z2刀高</returns>
        public bool SetZ2HeightAdjustValue(double z2HeightAdjustValue, bool preModify = false)
        {
            if (this.CutMode == CutMode.Sub_Index)
            {
                LogService.LogShowString($"当前暂不支持SubIndex模式下更改切割高度！");
                return false;
            }

            _isHeightPreModify = preModify;

            //不再进行修正值为0/修正前后数据不变的判断
            var z2hight = Z2Height;
            Z2HeightOffset += z2HeightAdjustValue;
            Z2SingleHeightOffset = z2HeightAdjustValue;
            IsNeedUpdateZ2CutHight = true;
            IsNeedNCS = true;
            LogService.LogDebugInfo($"通道:{CurrentChannel},切割中Z2刀高修正,{z2hight}->{Z2Height}.");

            return true;
        }

        /// <summary>
        /// 设置切割速度更新值(绝对值)
        /// </summary>
        /// <param name="cutSpeedAdjustValue">切割速度</param>
        /// <param name="preModify">是否为全自动开始前修改</param>
        /// <returns>true:需要更新切割速度 false:无需更新切割速度</returns>
        public bool SetCutSpeedAdjustValue(double cutSpeedAdjustValue, bool preModify = false)
        {
            if (this.CutMode == CutMode.Sub_Index)
            {
                LogService.LogShowString($"当前暂不支持SubIndex模式下更改切割速度！");
                return false;
            }

            _isFeedSpeedPreModify = preModify;
            var cutSpeed = CutSpeedValue;
            var cutSpeedOffset = CutSpeedOffset;

            if (cutSpeed != cutSpeedAdjustValue)
            {
                CutSpeedOffset = cutSpeedAdjustValue - cutSpeed + cutSpeedOffset;
                IsNeedUpdateCutSpeed = true;

                LogService.LogDebugInfo($"通道:{CurrentChannel},切割中速度修正,{cutSpeed}->{CutSpeedValue}.");

                return true;
            }

            return false;
        }

        /// <summary>
        /// 设定流程正在使用的通道
        /// </summary>
        /// <param name="channelType">设定当前流程通道</param>
        public void SetProcessChannel(EChannelType channelType)
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                this.CurrentChannel = channelType;
            });
        }

        /// <summary>
        /// 设定短切和kerf参数
        /// </summary>
        /// <param name="kerfCheckData">设定短切参数</param>
        public void SetKerfAndShortCutParam(KerfCheckDataItem kerfCheckData)
        {
            KerfCheckTempData.Z2KerfDepth = kerfCheckData.CutDepthZ2;
            KerfCheckTempData.Z2KerfLength = kerfCheckData.CutLength_Z2;
            KerfCheckTempData.Z2KerfSpeed = kerfCheckData.CutSpeedZ2;
            KerfCheckTempData.Z2KerfPos = kerfCheckData.CutCheckPos_Z2;
            KerfCheckTempData.Z2KerfRetryTimes = kerfCheckData.RetryTimes_Z2;
            KerfCheckTempData.Z2KerfRetryStep = kerfCheckData.RetryMoveLength_Z2;
            KerfCheckTempData.Z2KerfDirLight = kerfCheckData.DirLight_Z2;
            KerfCheckTempData.Z2KerfOblLight = kerfCheckData.OblLight_Z2;
            KerfCheckTempData.Z2KerfOblLightY = kerfCheckData.OblLightY_Z2;
            KerfCheckTempData.Exposure = kerfCheckData.Exposure;
            KerfCheckTempData.Gain = kerfCheckData.Gain;
            KerfCheckTempData.DirLight = kerfCheckData.DirLight;
            KerfCheckTempData.OblLight = kerfCheckData.OblLight;
            KerfCheckTempData.OblLightY = kerfCheckData.OblLightY;
        }

        /// <summary>
        /// 设置当前片
        /// </summary>
        public void SetCurrentProcessUnRecovery()
        {
            this.IsUnRecovery = true;
        }

        /// <summary>
        /// 清空临时生效数据
        /// </summary>
        public void Reset()
        {
            //初始化数据时针对高度调整与进刀速度更新作额外判断
            if (!_isHeightPreModify)
            {
                Z1HeightOffset = 0;
                Z2HeightOffset = 0;
                Z1SingleHeightOffset = 0;
                Z2SingleHeightOffset = 0;
            }
            else
            {
                _isHeightPreModify = false;
            }

            if (!_isFeedSpeedPreModify)
            {
                CutSpeedOffset = 0;
            }
            else
            {
                _isFeedSpeedPreModify = false;
            }

            ManualCutOffset = 0;
            AutoCutOffset = 0;
            IsNeedNCS = false;
            IsContinueCut = false;
            OnShortCutStepEvent.Reset();
            OnCutStepEvent.Reset();
            OnShortCutStepEvent.Reset();
            OnCutHandle.Reset();
            StopAutoEvent.Reset();
            CancelResetEvent.Reset();
            OnDressEvent.Reset();
            PauseResetEvent.Set("default");
            Z1KerfPosConvert = double.NaN;
            Z2KerfPosConvert = double.NaN;
            Z2ShortCutKerfPosConvert = double.NaN;
            IsEMOPaused = false;
            IsSkipCutline = false;
            IsProcessError = false;
            CumulativeYOffsetZ1 = 0;
            CumulativeYOffsetZ2 = 0;
            IsSkipUnloadStep = false;
            IsCurrentPieceNormalFinished = false;
            IsUnRecovery = false;
        }

        public void ResetStatusData()
        {
            OnShortCutStepEvent.Reset();
            OnCutStepEvent.Reset();
            OnShortCutStepEvent.Reset();
            OnCutHandle.Reset();
            StopAutoEvent.Reset();
            CancelResetEvent.Reset();
            OnDressEvent.Reset();
            PauseResetEvent.Set("default");
        }

        /// <summary>
        /// 刷新对位结果
        /// </summary>
        /// <param name="result">对位结果</param>
        public void RefreshAlignResult(bool result)
        {
            SetAlignDoneFlag(true);

            RefreshAlignResultEvent?.Invoke(result);
        }

        /// <summary>
        /// 记录对位时间
        /// </summary>
        /// <param name="isLogAlignTime">true:开始记录对位时间 false:停止记录对位时间</param>
        /// <param name="isTerminated">true:强制终止无需更新时间 false:非强制终止更新时间</param>
        public void LogAlignTime(bool isLogAlignTime, bool isTerminated = false)
        {
            if (isLogAlignTime)
            {
                LogService.LogDebugInfo("开始记录对位时间");

                _alignStopwatch.Restart();

                _alignStartTime = DateTime.Now;
            }
            else
            {
                if (_alignStopwatch.IsRunning)
                {
                    LogService.LogDebugInfo("停止记录对位时间");

                    _alignStopwatch.Stop();

                    if (isTerminated)
                    {
                        AlignTime = _alignStopwatch.ElapsedMilliseconds;
                    }
                }
            }
        }

        /// <summary>
        /// 记录切割时间
        /// </summary>
        /// <param name="isLogCutTime">true:开始记录切割时间 false:停止记录切割时间</param>
        public void LogCuttingTime(bool isLogCutTime)
        {
            if (isLogCutTime)
            {
                _cutStopwatch.Restart();
            }
            else
            {
                if (_cutStopwatch.IsRunning)
                {
                    _cutStopwatch.Stop();

                    CutTime = _cutStopwatch.ElapsedMilliseconds;
                }
            }
        }

        /// <summary>
        /// 记录暂停时间
        /// </summary>
        /// <param name="isLogPauseTime">true:开始记录暂停时间 false:停止记录暂停时间</param>
        public void LogPauseTime(bool isLogPauseTime)
        {
            if (isLogPauseTime)
            {
                _pauseStopwatch.Restart();
            }
            else
            {
                if (_pauseStopwatch.IsRunning)
                {
                    _pauseStopwatch.Stop();

                    LogService.LogInfoProcess($"WAIT,{_pauseStopwatch.ElapsedMilliseconds:f0}");
                }
            }
        }

        /// <summary>
        /// 设置对应通道的拉直得分
        /// </summary>
        /// <param name="waferChannel">通道编号</param>
        /// <param name="score">得分</param>
        public void SetCHScore(EChannelType waferChannel, double score)
        {
            CHAdjustScoreData chAdjustScoreData = HighAngleAdjustScoreList.Find(w => w.WaferChannel == waferChannel);

            if (chAdjustScoreData != null)
            {
                chAdjustScoreData.Score = score;
            }
        }

        /// <summary>
        /// 获取对应CH通道得分
        /// </summary>
        /// <param name="tempData">运行时加工数据</param>
        /// <param name="waferChannel">对应通道</param>
        /// <returns>高倍识别得分</returns>
        public double GetChannelScore(EChannelType waferChannel)
        {
            var chScoreItem = HighAngleAdjustScoreList.Find(w => w.WaferChannel == waferChannel);

            if (chScoreItem != null)
            {
                return chScoreItem.Score;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// 设置继续切割的状态
        /// </summary>
        /// <param name="isContinueCut">是否继续切割</param>
        public void SetContinueCutState(bool isContinueCut)
        {
            this.IsContinueCut = isContinueCut;
        }

        /// <summary>
        /// 设置EMO暂停状态
        /// </summary>
        public void SetEMOPaused()
        {
            this.IsEMOPaused = true;
        }

        /// <summary>
        /// 设置当前片执行过跳刀动作标识
        /// </summary>
        /// <param name="isSkipCutline">true：执行过跳刀动作；false：未执行过跳刀动作</param>
        public void SetSkipCutlineStatus(bool isSkipCutline)
        {
            IsSkipCutline = isSkipCutline;
        }

        /// <summary>
        /// 设置全自动中发生过异常片标记标识
        /// </summary>
        /// <param name="isProcessError">true:存在异常片标识；false:不存在异常片标识</param>
        public void SetProcessError(bool isProcessError)
        {
            IsProcessError = isProcessError;
        }

        /// <summary>
        /// 设置对准完成标识
        /// </summary>
        /// <param name="isAlignDoneFlag">true:对准完成 false:需重新对准</param>
        public void SetAlignDoneFlag(bool isAlignDoneFlag)
        {
            IsAlignDone = isAlignDoneFlag;
        }

        /// <summary>
        /// 设置单次切割数据补偿
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <param name="kerfOffset">单次切割数据补偿</param>
        public void SetKerfOffset(bool isZ1, double kerfOffset)
        {
            if (isZ1)
            {
                CumulativeYOffsetZ1 += kerfOffset;
            }
            else
            {
                CumulativeYOffsetZ2 += kerfOffset;
            }
        }

        /// <summary>
        /// 重置KerfOffset
        /// </summary>
        public void ResetKerfOffset()
        {
            CumulativeYOffsetZ1 = 0;
            CumulativeYOffsetZ2 = 0;
        }

        /// <summary>
        /// 设置对准路径
        /// </summary>
        /// <param name="ch1AlignImagePath">CH1对准缩略图路径</param>
        /// <param name="ch2AlignImagePath">CH2对准缩略图路径</param>
        public void SetAlignPath(string ch1AlignImagePath, string ch2AlignImagePath)
        {
            CH1AlignImagePath = ch1AlignImagePath;
            CH2AlignImagePath = ch2AlignImagePath;
        }

        /// <summary>
        /// 设置切痕检测日志路径
        /// </summary>
        /// <param name="isZ1"></param>
        public void SetKerfPath(bool isZ1, string path)
        {
            if (isZ1)
            {
                KC1ImagePath = path;
            }
            else
            {
                KC2ImagePath = path;
            }
        }
        #endregion

    }

    /// <summary>
    /// 通道切割参数
    /// </summary>
    public class ChCutApplyParameter : PropertyChangedBase
    {
        /// <summary>
        /// 首刀位置
        /// (对准生成数据前、手动切割时设定)
        /// </summary>
        public Point FirstCutLinePoint { get; set; }

        /// <summary>
        /// Z1设定刀高
        /// </summary>
        private double _z1Height = 0;

        /// <summary>
        /// Z1最终应用高度
        /// </summary>
        public double Z1Height
        {
            get => _z1Height;
            set
            {
                _z1Height = value;
                NotifyOfPropertyChange();
            }
        }

        /// <summary>
        /// Z2设定刀高
        /// </summary>
        private double _z2Height = 0;

        /// <summary>
        /// Z2最终应用高度
        /// </summary>
        public double Z2Height
        {
            get => _z2Height;
            set
            {
                _z2Height = value;
                NotifyOfPropertyChange();
            }
        }

        private double _cutSpeedValue = 0;

        /// <summary>
        /// 当前应用的切割速度
        /// </summary>
        public double CutSpeedValue
        {
            get => _cutSpeedValue;
            set
            {
                _cutSpeedValue = value;
                NotifyOfPropertyChange();
            }
        }

        ///// <summary>
        ///// 使用切割模式
        ///// </summary>
        //public CutMode CutMode { get; set; }

        /// <summary>
        /// 使用切割方式
        /// </summary>
        public CutMethod CutMethod { get; set; }

        /// <summary>
        /// 使用切割方向
        /// </summary>
        public CutDirection CutDirection { get; set; }

        /// <summary>
        /// SubIndex模式扩展 多段速度
        /// </summary>
        public Dictionary<int, double> CutSpeedPhaseDir { get; set; } = new Dictionary<int, double>();

        /// <summary>
        /// SubIndex模式扩展 多段Z1刀高
        /// </summary>
        public Dictionary<int, double> Z1HeightPhaseDir { get; set; } = new Dictionary<int, double>();

        /// <summary>
        /// SubIndex模式扩展 多段Z2刀高
        /// </summary>
        public Dictionary<int, double> Z2HeightPhaseDir { get; set; } = new Dictionary<int, double>();
    }

    /// <summary>
    /// kerf检查临时数据
    /// </summary>
    public class KerfCheckTempData : PropertyChangedBase, ICloneable
    {
        private double _z2KerfHigh = 0;
        /// <summary>
        /// Z2短切深度
        /// </summary>
        public double Z2KerfDepth {
            get => _z2KerfHigh;
            set
            {
                this._z2KerfHigh = value;
                this.OnPropertyChanged(nameof(this.Z2KerfDepth));
            }
        }

        private double _z2KerfLength = 0;

        /// <summary>
        /// Z2短切长度
        /// </summary>
        public double Z2KerfLength { get { return this._z2KerfLength; } set { this._z2KerfLength = value; this.OnPropertyChanged(nameof(this.Z2KerfLength)); } }

        private double _z2KerfSpeed = 0;

        /// <summary>
        /// Z2短切速度
        /// </summary>
        public double Z2KerfSpeed { get { return this._z2KerfSpeed; } set { this._z2KerfSpeed = value; this.OnPropertyChanged(nameof(this.Z2KerfSpeed)); } }

        private double _z2KerfPos = 0;

        /// <summary>
        /// Z2短切检查位置
        /// </summary>
        public double Z2KerfPos { get { return this._z2KerfPos; } set { this._z2KerfPos = value; this.OnPropertyChanged(nameof(this.Z2KerfPos)); } }

        private int _z2KerfRetryTimes = 0;

        /// <summary>
        /// Z2短切重试次数
        /// </summary>
        public int Z2KerfRetryTimes { get { return this._z2KerfRetryTimes; } set { this._z2KerfRetryTimes = value; this.OnPropertyChanged(nameof(this.Z2KerfRetryTimes)); } }

        private double _z2KerfRetryStep = 0;
        /// <summary>
        /// Z2短切重试步进
        /// </summary>
        public double Z2KerfRetryStep { get { return this._z2KerfRetryStep; } set { this._z2KerfRetryStep = value; this.OnPropertyChanged(nameof(this.Z2KerfRetryStep)); } }

        private int _z2KerfDirLight = 0;
        /// <summary>
        /// Z2短切直光亮度
        /// </summary>
        public int Z2KerfDirLight { get { return this._z2KerfDirLight; } set { this._z2KerfDirLight = value; this.OnPropertyChanged(nameof(this.Z2KerfDirLight)); } }

        private int _z2KerfOblLight = 0;
        /// <summary>
        /// Z2短切斜光X
        /// </summary>
        public int Z2KerfOblLight { get { return this._z2KerfOblLight; } set { this._z2KerfOblLight = value; this.OnPropertyChanged(nameof(this.Z2KerfOblLight)); } }

        private int _z2KerfOblLightY = 0;
        /// <summary>
        /// Z2短切斜光Y
        /// </summary>
        public int Z2KerfOblLightY { get { return this._z2KerfOblLightY; } set { this._z2KerfOblLightY = value; this.OnPropertyChanged(nameof(this.Z2KerfOblLightY)); } }

        private double _exposure = 500;
        /// <summary>
        /// 曝光
        /// </summary>
        public double Exposure
        {
            get
            {
                return _exposure;
            }
            set
            {

                this._exposure = value;
                OnPropertyChanged(nameof(Exposure));
            }
        }

        private double _gain = 1;

        /// <summary>
        /// 增益
        /// </summary>
        public double Gain
        {
            get
            {
                return _gain;
            }
            set
            {

                this._gain = value;
                OnPropertyChanged(nameof(Gain));
            }
        }

        #region Kerf光源亮度

        private double _dirLight;
        /// <summary>
        /// 直光
        /// </summary>
        public double DirLight
        {
            get => _dirLight;
            set
            {
                _dirLight = value;
                OnPropertyChanged(nameof(DirLight));
            }
        }

        private double _oblLight;
        /// <summary>
        /// 斜光X
        /// </summary>
        public double OblLight
        {
            get => _oblLight;
            set
            {
                _oblLight = value;
                OnPropertyChanged(nameof(OblLight));
            }
        }

        private double _oblLightY;
        /// <summary>
        /// 斜光Y
        /// </summary>
        public double OblLightY
        {
            get => _oblLightY;
            set
            {
                _oblLightY = value;
                OnPropertyChanged(nameof(OblLightY));
            }
        }
        #endregion

        /// <summary>
        /// 克隆(新对象)
        /// </summary>
        /// <returns>新对象</returns>
        public object Clone()
        {
            return new KerfCheckTempData()
            {
                Z2KerfDepth = this.Z2KerfDepth,
                Z2KerfLength = this.Z2KerfLength,
                Z2KerfSpeed = this.Z2KerfSpeed,
                Z2KerfPos = this.Z2KerfPos,
                Z2KerfRetryTimes = this.Z2KerfRetryTimes,
                Z2KerfRetryStep = this.Z2KerfRetryStep,
                Z2KerfDirLight = this.Z2KerfDirLight,
                Z2KerfOblLight = this.Z2KerfOblLight,
                Z2KerfOblLightY = this.Z2KerfOblLightY,
                Exposure = this.Exposure,
                Gain = this.Gain,
            };
        }
    }

    /// <summary>
    /// 通道得分
    /// </summary>
    public class CHAdjustScoreData : PropertyChangedBase
    {
        private EChannelType _waferChannel = EChannelType.CH1;

        /// <summary>
        /// 通道编号
        /// </summary>
        public EChannelType WaferChannel
        {
            get => _waferChannel;
            set
            {
                if (_waferChannel != value)
                {
                    _waferChannel = value;
                    OnPropertyChanged(nameof(WaferChannel));
                }
            }
        }

        private double _score;

        /// <summary>
        /// 对应通道得分
        /// </summary>
        public double Score
        {
            get => _score;
            set
            {
                if (_score != value)
                {
                    _score = value;
                    OnPropertyChanged(nameof(Score));
                }
            }
        }
    }

    /// <summary>
    /// 通道对位状态
    /// </summary>
    public class CHAngleItem
    {
        /// <summary>
        /// 通道编号
        /// </summary>
        public EChannelType ChannelType { get; private set; }

        /// <summary>
        /// 当前面对位完成
        /// </summary>
        public bool IsAligned { get; private set; }

        /// <summary>
        /// intialize function
        /// </summary>
        /// <param name="channelType">通道编号</param>
        /// <param name="isAligned">对位状态</param>
        public CHAngleItem(EChannelType channelType, bool isAligned)
        {
            ChannelType = channelType;
            IsAligned = isAligned;
        }

        public void SetCurrentCHDone()
        {
            IsAligned = true;
        }
    }
}