using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.SecsGem;
using MwFramework.ManagerService;
using MXSDC2023.Models.EnumType;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 预切割程序集合
    /// </summary>
    [Export(typeof(IParameter))]
    public class PreCutParameter : ParameterBase
    {
        #region 预切割状态信息

        /// <summary>
        /// 预切割执行状态信息
        /// </summary>
        public PreCutState PreCutState { get; set; } = new PreCutState();
        #endregion

        private ObservableCollection<PreCutParamItem> _preCutParamList = new ObservableCollection<PreCutParamItem>();

        /// <summary>
        /// 预切割程序集合
        /// </summary>
        public ObservableCollection<PreCutParamItem> PreCutParamList
        {
            get => this._preCutParamList;
            set
            {
                if (this._preCutParamList != value)
                {
                    this._preCutParamList = value;
                }
            }
        }

        /// <summary>
        /// 复制
        /// </summary>
        /// <param name="source">目标对象</param>
        public override void Copy(IParameter source)
        {
            PreCutParameter setting = source as PreCutParameter;
            if (setting != null)
            {
                PreCutParamList = new ObservableCollection<PreCutParamItem>(setting.PreCutParamList.Select(r => r.Clone() as PreCutParamItem));
                PreCutState = setting.PreCutState.Clone() as PreCutState;
            }
        }
    }

    /// <summary>
    /// 预切割状态
    /// </summary>
    public class PreCutState : ParameterObservable, IParameterItem
    {
        /// <summary>
        /// 是否执行中
        /// </summary>
        private bool _isRunning = false;

        /// <summary>
        /// 预切割运行中
        /// </summary>
        public bool IsRunning
        {
            get => _isRunning;
            set
            {
                _isRunning = value;
                this.OnPropertyChanged();
            }
        }

        /// <summary>
        /// 应用预切割程序使用单位类型
        /// </summary>
        public PreCutUnitType Unit { get; set; } = PreCutUnitType.Line;

        /// <summary>
        /// 新刀开始序号
        /// </summary>
        public int StartIndexOfNew { get; set; } = 1;

        /// <summary>
        /// 旧刀开始序号
        /// </summary>
        public int StartIndexOfOld { get; set; } = 1;

        /// <summary>
        /// 当前执行预切割进度
        /// </summary>
        public int CurrentIndex { get; set; } = -1;

        /// <summary>
        /// 新刀结束预切割的位置，默认为最后一个元素
        /// </summary>
        public int NewStopPreCutIndex { get; set; } = 29;

        /// <summary>
        /// 旧刀结束预切割的位置，默认为最后一个元素
        /// </summary>
        public int OldStopPreCutIndex { get; set; } = 29;

        /// <summary>
        /// 新刀时，值为NewStopPreCutIndex
        /// 旧刀时，值为OldStopPreCutIndex
        /// </summary>
        public int UsingStopPreCutIndex { get; set; } = 29;

        /// <summary>
        /// 待执行预切割程序
        /// </summary>
        public List<PreCutCondition> ExecuteContent { get; set; } = new List<PreCutCondition>();

        /// <summary>
        /// 参数克隆
        /// </summary>
        /// <returns>参数副本</returns>
        public IParameterItem Clone()
        {
            var clone = this.MemberwiseClone() as PreCutState;
            clone.ExecuteContent = this.ExecuteContent.Select(r => r).ToList();
            return clone;
        }

        public void SetStopIndex(bool isNewBlade)
        {
            UsingStopPreCutIndex = isNewBlade ? NewStopPreCutIndex : OldStopPreCutIndex;
        }
    }

    /// <summary>
    /// 预切割程序
    /// </summary>
    public class PreCutParamItem : ParameterObservable, IParameterItem
    {
        private PreCutUnitType _unit = PreCutUnitType.Line;

        /// <summary>
        /// 单位
        /// </summary>
        [ParameterInfo("预切割", "程式信息", "单位")]
        public PreCutUnitType Unit
        {
            get => _unit;
            set
            {
                this.SetParameterValue(ref _unit, value);
            }
        }

        /// <summary>
        /// 预切割程式序号
        /// </summary>
        [ParameterInfo("预切割", "程式信息", "预切割程式序号")]
        public string Id
        {
            get => _ppid;
            set
            {
                this.SetParameterValue(ref _ppid, value);
            }
        }

        /// <summary>
        /// 预切割程式名称
        /// </summary>
        [ParameterInfo("预切割", "程式信息", "预切割程式名称")]
        public string Name
        {
            get => _name;
            set
            {
                this.SetParameterValue(ref _name, value);
            }
        }

        /// <summary>
        /// 新刀开始序号
        /// </summary>
        [ParameterInfo("预切割", "开始序号", "新刀开始序号")]
        public int NewNum
        {
            get
            {
                return _newNum;
            }

            set
            {
                this.SetParameterValue(ref _newNum, value);
            }
        }

        /// <summary>
        /// 旧刀开始序号
        /// </summary>
        [ParameterInfo("预切割", "开始序号", "旧刀开始序号")]
        public int UsedNum
        {
            get
            {
                return _usedNum;
            }

            set
            {
                this.SetParameterValue(ref _usedNum, value);
            }
        }

        #region 进刀速度

        /// <summary>
        /// 进刀速度1
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度1")]
        public double PreCutSpeed1
        {
            get
            {
                return _preCutSpeed1;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed1, value);
            }
        }

        /// <summary>
        /// 进刀速度2
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度2")]
        public double PreCutSpeed2
        {
            get
            {
                return _preCutSpeed2;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed2, value);
            }
        }

        /// <summary>
        /// 进刀速度3
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度3")]
        public double PreCutSpeed3
        {
            get
            {
                return _preCutSpeed3;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed3, value);
            }
        }

        /// <summary>
        /// 进刀速度4
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度4")]
        public double PreCutSpeed4
        {
            get
            {
                return _preCutSpeed4;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed4, value);
            }
        }

        /// <summary>
        /// 进刀速度5
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度5")]
        public double PreCutSpeed5
        {
            get
            {
                return _preCutSpeed5;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed5, value);
            }
        }

        /// <summary>
        /// 进刀速度6
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度6")]
        public double PreCutSpeed6
        {
            get
            {
                return _preCutSpeed6;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed6, value);
            }
        }

        /// <summary>
        /// 进刀速度7
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度7")]
        public double PreCutSpeed7
        {
            get
            {
                return _preCutSpeed7;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed7, value);
            }
        }

        /// <summary>
        /// 进刀速度8
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度8")]
        public double PreCutSpeed8
        {
            get
            {
                return _preCutSpeed8;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed8, value);
            }
        }

        /// <summary>
        /// 进刀速度9
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度9")]
        public double PreCutSpeed9
        {
            get
            {
                return _preCutSpeed9;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed9, value);
            }
        }

        /// <summary>
        /// 进刀速度10
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度10")]
        public double PreCutSpeed10
        {
            get
            {
                return _preCutSpeed10;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed10, value);
            }
        }

        /// <summary>
        /// 进刀速度11
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度11")]
        public double PreCutSpeed11
        {
            get
            {
                return _preCutSpeed11;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed11, value);
            }
        }

        /// <summary>
        /// 进刀速度12
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度12")]
        public double PreCutSpeed12
        {
            get
            {
                return _preCutSpeed12;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed12, value);
            }
        }

        /// <summary>
        /// 进刀速度13
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度13")]
        public double PreCutSpeed13
        {
            get
            {
                return _preCutSpeed13;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed13, value);
            }
        }

        /// <summary>
        /// 进刀速度14
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度14")]
        public double PreCutSpeed14
        {
            get
            {
                return _preCutSpeed14;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed14, value);
            }
        }

        /// <summary>
        /// 进刀速度15
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度15")]
        public double PreCutSpeed15
        {
            get
            {
                return _preCutSpeed15;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed15, value);
            }
        }

        /// <summary>
        /// 进刀速度16
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度16")]
        public double PreCutSpeed16
        {
            get
            {
                return _preCutSpeed16;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed16, value);
            }
        }

        /// <summary>
        /// 进刀速度17
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度17")]
        public double PreCutSpeed17
        {
            get
            {
                return _preCutSpeed17;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed17, value);
            }
        }

        /// <summary>
        /// 进刀速度18
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度18")]
        public double PreCutSpeed18
        {
            get
            {
                return _preCutSpeed18;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed18, value);
            }
        }

        /// <summary>
        /// 进刀速度19
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度19")]
        public double PreCutSpeed19
        {
            get
            {
                return _preCutSpeed19;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed19, value);
            }
        }

        /// <summary>
        /// 进刀速度20
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度20")]
        public double PreCutSpeed20
        {
            get
            {
                return _preCutSpeed20;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed20, value);
            }
        }

        /// <summary>
        /// 进刀速度21
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度21")]
        public double PreCutSpeed21
        {
            get
            {
                return _preCutSpeed21;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed21, value);
            }
        }

        /// <summary>
        /// 进刀速度22
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度22")]
        public double PreCutSpeed22
        {
            get
            {
                return _preCutSpeed22;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed22, value);
            }
        }

        /// <summary>
        /// 进刀速度23
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度23")]
        public double PreCutSpeed23
        {
            get
            {
                return _preCutSpeed23;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed23, value);
            }
        }

        /// <summary>
        /// 进刀速度24
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度24")]
        public double PreCutSpeed24
        {
            get
            {
                return _preCutSpeed24;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed24, value);
            }
        }

        /// <summary>
        /// 进刀速度25
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度25")]
        public double PreCutSpeed25
        {
            get
            {
                return _preCutSpeed25;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed25, value);
            }
        }

        /// <summary>
        /// 进刀速度26
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度26")]
        public double PreCutSpeed26
        {
            get
            {
                return _preCutSpeed26;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed26, value);
            }
        }

        /// <summary>
        /// 进刀速度27
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度27")]
        public double PreCutSpeed27
        {
            get
            {
                return _preCutSpeed27;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed27, value);
            }
        }

        /// <summary>
        /// 进刀速度28
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度28")]
        public double PreCutSpeed28
        {
            get
            {
                return _preCutSpeed28;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed28, value);
            }
        }

        /// <summary>
        /// 进刀速度29
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度29")]
        public double PreCutSpeed29
        {
            get
            {
                return _preCutSpeed29;
            }

            set
            {
                this.SetParameterValue(ref _preCutSpeed29, value);
            }
        }

        /// <summary>
        /// 进刀速度30
        /// </summary>
        [ParameterInfo("预切割", "进刀速度", "进刀速度30")]
        public double PreCutSpeed30
        {
            get => _preCutSpeed30;
            set
            {
                this.SetParameterValue(ref _preCutSpeed30, value);
            }
        }

        #endregion

        #region 条数

        /// <summary>
        /// 切割条数1
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数1")]
        public double PreCutLines1
        {
            get
            {
                return _preCutLines1;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines1, value);
            }
        }

        /// <summary>
        /// 切割条数2
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数2")]
        public double PreCutLines2
        {
            get
            {
                return _preCutLines2;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines2, value);
            }
        }

        /// <summary>
        /// 切割条数3
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数3")]
        public double PreCutLines3
        {
            get
            {
                return _preCutLines3;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines3, value);
            }
        }

        /// <summary>
        /// 切割条数4
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数4")]
        public double PreCutLines4
        {
            get
            {
                return _preCutLines4;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines4, value);
            }
        }

        /// <summary>
        /// 切割条数5
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数5")]
        public double PreCutLines5
        {
            get
            {
                return _preCutLines5;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines5, value);
            }
        }

        /// <summary>
        /// 切割条数6
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数6")]
        public double PreCutLines6
        {
            get
            {
                return _preCutLines6;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines6, value);
            }
        }

        /// <summary>
        /// 切割条数7
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数7")]
        public double PreCutLines7
        {
            get
            {
                return _preCutLines7;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines7, value);
            }
        }

        /// <summary>
        /// 切割条数8
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数8")]
        public double PreCutLines8
        {
            get
            {
                return _preCutLines8;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines8, value);
            }
        }

        /// <summary>
        /// 切割条数9
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数9")]
        public double PreCutLines9
        {
            get
            {
                return _preCutLines9;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines9, value);
            }
        }

        /// <summary>
        /// 切割条数10
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数10")]
        public double PreCutLines10
        {
            get
            {
                return _preCutLines10;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines10, value);
            }
        }

        /// <summary>
        /// 切割条数11
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数11")]
        public double PreCutLines11
        {
            get
            {
                return _preCutLines11;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines11, value);
            }
        }

        /// <summary>
        /// 切割条数12
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数12")]
        public double PreCutLines12
        {
            get
            {
                return _preCutLines12;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines12, value);
            }
        }

        /// <summary>
        /// 切割条数13
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数13")]
        public double PreCutLines13
        {
            get
            {
                return _preCutLines13;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines13, value);
            }
        }

        /// <summary>
        /// 切割条数14
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数14")]
        public double PreCutLines14
        {
            get
            {
                return _preCutLines14;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines14, value);
            }
        }

        /// <summary>
        /// 切割条数15
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数15")]
        public double PreCutLines15
        {
            get
            {
                return _preCutLines15;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines15, value);
            }
        }

        /// <summary>
        /// 切割条数16
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数16")]
        public double PreCutLines16
        {
            get
            {
                return _preCutLines16;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines16, value);
            }
        }

        /// <summary>
        /// 切割条数17
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数17")]
        public double PreCutLines17
        {
            get
            {
                return _preCutLines17;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines17, value);
            }
        }

        /// <summary>
        /// 切割条数18
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数18")]
        public double PreCutLines18
        {
            get
            {
                return _preCutLines18;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines18, value);
            }
        }

        /// <summary>
        /// 切割条数19
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数19")]
        public double PreCutLines19
        {
            get
            {
                return _preCutLines19;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines19, value);
            }
        }

        /// <summary>
        /// 切割条数20
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数20")]
        public double PreCutLines20
        {
            get
            {
                return _preCutLines20;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines20, value);
            }
        }

        /// <summary>
        /// 切割条数21
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数21")]
        public double PreCutLines21
        {
            get
            {
                return _preCutLines21;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines21, value);
            }
        }

        /// <summary>
        /// 切割条数22
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数22")]
        public double PreCutLines22
        {
            get
            {
                return _preCutLines22;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines22, value);
            }
        }

        /// <summary>
        /// 切割条数23
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数23")]
        public double PreCutLines23
        {
            get
            {
                return _preCutLines23;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines23, value);
            }
        }

        /// <summary>
        /// 切割条数24
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数24")]
        public double PreCutLines24
        {
            get
            {
                return _preCutLines24;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines24, value);
            }
        }

        /// <summary>
        /// 切割条数25
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数25")]
        public double PreCutLines25
        {
            get
            {
                return _preCutLines25;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines25, value);
            }
        }

        /// <summary>
        /// 切割条数26
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数26")]
        public double PreCutLines26
        {
            get
            {
                return _preCutLines26;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines26, value);
            }
        }

        /// <summary>
        /// 切割条数27
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数27")]
        public double PreCutLines27
        {
            get
            {
                return _preCutLines27;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines27, value);
            }
        }

        /// <summary>
        /// 切割条数28
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数28")]
        public double PreCutLines28
        {
            get
            {
                return _preCutLines28;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines28, value);
            }
        }

        /// <summary>
        /// 切割条数29
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数29")]
        public double PreCutLines29
        {
            get
            {
                return _preCutLines29;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines29, value);
            }
        }

        /// <summary>
        /// 切割条数30
        /// </summary>
        [ParameterInfo("预切割", "条数", "切割条数30")]
        public double PreCutLines30
        {
            get
            {
                return _preCutLines30;
            }

            set
            {
                this.SetParameterValue(ref _preCutLines30, value);
            }
        }

        #endregion

        #region 长度

        /// <summary>
        /// 切割长度1
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度1")]
        public double PreCutLength1
        {
            get => _preCutLength1;
            set
            {
                this.SetParameterValue(ref _preCutLength1, value);
            }
        }

        /// <summary>
        /// 切割长度2
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度2")]
        public double PreCutLength2
        {
            get => _preCutLength2;
            set
            {
                this.SetParameterValue(ref _preCutLength2, value);
            }
        }

        /// <summary>
        /// 切割长度3
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度3")]
        public double PreCutLength3
        {
            get => _preCutLength3;
            set
            {
                this.SetParameterValue(ref _preCutLength3, value);
            }
        }

        /// <summary>
        /// 切割长度4
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度4")]
        public double PreCutLength4
        {
            get => _preCutLength4;
            set
            {
                this.SetParameterValue(ref _preCutLength4, value);
            }
        }

        /// <summary>
        /// 切割长度5
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度5")]
        public double PreCutLength5
        {
            get => _preCutLength5;
            set
            {
                this.SetParameterValue(ref _preCutLength5, value);
            }
        }

        /// <summary>
        /// 切割长度6
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度6")]
        public double PreCutLength6
        {
            get => _preCutLength6;
            set
            {
                this.SetParameterValue(ref _preCutLength6, value);
            }
        }

        /// <summary>
        /// 切割长度7
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度7")]
        public double PreCutLength7
        {
            get => _preCutLength7;
            set
            {
                this.SetParameterValue(ref _preCutLength7, value);
            }
        }

        /// <summary>
        /// 切割长度8
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度8")]
        public double PreCutLength8
        {
            get => _preCutLength8;
            set
            {
                this.SetParameterValue(ref _preCutLength8, value);
            }
        }

        /// <summary>
        /// 切割长度9
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度9")]
        public double PreCutLength9
        {
            get => _preCutLength9;
            set
            {
                this.SetParameterValue(ref _preCutLength9, value);
            }
        }

        /// <summary>
        /// 切割长度10
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度10")]
        public double PreCutLength10
        {
            get => _preCutLength10;
            set
            {
                this.SetParameterValue(ref _preCutLength10, value);
            }
        }

        /// <summary>
        /// 切割长度11
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度11")]
        public double PreCutLength11
        {
            get => _preCutLength11;
            set
            {
                this.SetParameterValue(ref _preCutLength11, value);
            }
        }

        /// <summary>
        /// 切割长度12
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度12")]
        public double PreCutLength12
        {
            get => _preCutLength12;
            set
            {
                this.SetParameterValue(ref _preCutLength12, value);
            }
        }

        /// <summary>
        /// 切割长度13
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度13")]
        public double PreCutLength13
        {
            get => _preCutLength13;
            set
            {
                this.SetParameterValue(ref _preCutLength13, value);
            }
        }

        /// <summary>
        /// 切割长度14
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度14")]
        public double PreCutLength14
        {
            get => _preCutLength14;
            set
            {
                this.SetParameterValue(ref _preCutLength14, value);
            }
        }

        /// <summary>
        /// 切割长度15
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度15")]
        public double PreCutLength15
        {
            get => _preCutLength15;
            set
            {
                this.SetParameterValue(ref _preCutLength15, value);
            }
        }

        /// <summary>
        /// 切割长度16
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度16")]
        public double PreCutLength16
        {
            get => _preCutLength16;
            set
            {
                this.SetParameterValue(ref _preCutLength16, value);
            }
        }

        /// <summary>
        /// 切割长度17
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度17")]
        public double PreCutLength17
        {
            get => _preCutLength17;
            set
            {
                this.SetParameterValue(ref _preCutLength17, value);
            }
        }

        /// <summary>
        /// 切割长度18
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度18")]
        public double PreCutLength18
        {
            get => _preCutLength18;
            set
            {
                this.SetParameterValue(ref _preCutLength18, value);
            }
        }

        /// <summary>
        /// 切割长度19
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度19")]
        public double PreCutLength19
        {
            get => _preCutLength19;
            set
            {
                this.SetParameterValue(ref _preCutLength19, value);
            }
        }

        /// <summary>
        /// 切割长度20
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度20")]
        public double PreCutLength20
        {
            get => _preCutLength20;
            set
            {
                this.SetParameterValue(ref _preCutLength20, value);
            }
        }

        /// <summary>
        /// 切割长度21
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度21")]
        public double PreCutLength21
        {
            get => _preCutLength21;
            set
            {
                this.SetParameterValue(ref _preCutLength21, value);
            }
        }

        /// <summary>
        /// 切割长度22
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度22")]
        public double PreCutLength22
        {
            get => _preCutLength22;
            set
            {
                this.SetParameterValue(ref _preCutLength22, value);
            }
        }

        /// <summary>
        /// 切割长度23
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度23")]
        public double PreCutLength23
        {
            get => _preCutLength23;
            set
            {
                this.SetParameterValue(ref _preCutLength23, value);
            }
        }

        /// <summary>
        /// 切割长度24
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度24")]
        public double PreCutLength24
        {
            get => _preCutLength24;
            set
            {
                this.SetParameterValue(ref _preCutLength24, value);
            }
        }

        /// <summary>
        /// 切割长度25
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度25")]
        public double PreCutLength25
        {
            get => _preCutLength25;
            set
            {
                this.SetParameterValue(ref _preCutLength25, value);
            }
        }

        /// <summary>
        /// 切割长度26
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度26")]
        public double PreCutLength26
        {
            get => _preCutLength26;
            set
            {
                this.SetParameterValue(ref _preCutLength26, value);
            }
        }

        /// <summary>
        /// 切割长度27
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度27")]
        public double PreCutLength27
        {
            get => _preCutLength27;
            set
            {
                this.SetParameterValue(ref _preCutLength27, value);
            }
        }

        /// <summary>
        /// 切割长度28
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度28")]
        public double PreCutLength28
        {
            get => _preCutLength28;
            set
            {
                this.SetParameterValue(ref _preCutLength28, value);
            }
        }

        /// <summary>
        /// 切割长度29
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度29")]
        public double PreCutLength29
        {
            get => _preCutLength29;
            set
            {
                this.SetParameterValue(ref _preCutLength29, value);
            }
        }

        /// <summary>
        /// 切割长度30
        /// </summary>
        [ParameterInfo("预切割", "长度", "切割长度30")]
        public double PreCutLength30
        {
            get => _preCutLength30;
            set
            {
                this.SetParameterValue(ref _preCutLength30, value);
            }
        }

        #endregion

        #region Fields

        private string _ppid = string.Empty;
        private string _name = "Maxwell";
        private int _newNum = 1;
        private int _usedNum = 1;
        private double _preCutSpeed1 = 5;
        private double _preCutSpeed2 = 10;
        private double _preCutSpeed3 = 15;
        private double _preCutSpeed4 = 20;
        private double _preCutSpeed5 = 30;
        private double _preCutSpeed6 = 40;
        private double _preCutSpeed7 = 50;
        private double _preCutSpeed8 = 60;
        private double _preCutSpeed9 = 70;
        private double _preCutSpeed10 = 80;
        private double _preCutSpeed11 = 90;
        private double _preCutSpeed12 = 100;
        private double _preCutSpeed13 = 110;
        private double _preCutSpeed14 = 120;
        private double _preCutSpeed15 = 130;
        private double _preCutSpeed16 = 140;
        private double _preCutSpeed17 = 150;
        private double _preCutSpeed18 = 160;
        private double _preCutSpeed19 = 170;
        private double _preCutSpeed20 = 180;
        private double _preCutSpeed21 = 190;
        private double _preCutSpeed22 = 200;
        private double _preCutSpeed23 = 210;
        private double _preCutSpeed24 = 220;
        private double _preCutSpeed25 = 230;
        private double _preCutSpeed26 = 240;
        private double _preCutSpeed27 = 250;
        private double _preCutSpeed28 = 260;
        private double _preCutSpeed29 = 270;
        private double _preCutSpeed30 = 280;
        private double _preCutLines1 = 10;
        private double _preCutLines2 = 10;
        private double _preCutLines3 = 10;
        private double _preCutLines4 = 20;
        private double _preCutLines5 = 20;
        private double _preCutLines6 = 20;
        private double _preCutLines7 = 30;
        private double _preCutLines8 = 30;
        private double _preCutLines9 = 40;
        private double _preCutLines10 = 50;
        private double _preCutLines11 = 50;
        private double _preCutLines12 = 50;
        private double _preCutLines13 = 50;
        private double _preCutLines14 = 50;
        private double _preCutLines15 = 50;
        private double _preCutLines16 = 50;
        private double _preCutLines17 = 50;
        private double _preCutLines18 = 50;
        private double _preCutLines19 = 50;
        private double _preCutLines20 = 50;
        private double _preCutLines21 = 50;
        private double _preCutLines22 = 50;
        private double _preCutLines23 = 50;
        private double _preCutLines24 = 50;
        private double _preCutLines25 = 50;
        private double _preCutLines26 = 50;
        private double _preCutLines27 = 50;
        private double _preCutLines28 = 50;
        private double _preCutLines29 = 50;
        private double _preCutLines30 = 50;
        private double _preCutLength1 = 5;
        private double _preCutLength2 = 5;
        private double _preCutLength3 = 5;
        private double _preCutLength4 = 5;
        private double _preCutLength5 = 5;
        private double _preCutLength6 = 5;
        private double _preCutLength7 = 5;
        private double _preCutLength8 = 5;
        private double _preCutLength9 = 5;
        private double _preCutLength10 = 5;
        private double _preCutLength11 = 5;
        private double _preCutLength12 = 5;
        private double _preCutLength13 = 5;
        private double _preCutLength14 = 5;
        private double _preCutLength15 = 5;
        private double _preCutLength16 = 5;
        private double _preCutLength17 = 5;
        private double _preCutLength18 = 5;
        private double _preCutLength19 = 5;
        private double _preCutLength20 = 5;
        private double _preCutLength21 = 5;
        private double _preCutLength22 = 5;
        private double _preCutLength23 = 5;
        private double _preCutLength24 = 5;
        private double _preCutLength25 = 5;
        private double _preCutLength26 = 5;
        private double _preCutLength27 = 5;
        private double _preCutLength28 = 5;
        private double _preCutLength29 = 5;
        private double _preCutLength30 = 5;

        #endregion

        /// <summary>
        /// 获取执行条件
        /// </summary>
        /// <returns>切割条件集合</returns>
        public List<PreCutCondition> GetPreCutCondition()
        {
            return new List<PreCutCondition>()
            {
                new PreCutCondition(PreCutSpeed1, PreCutLines1),
                new PreCutCondition(PreCutSpeed2, PreCutLines2),
                new PreCutCondition(PreCutSpeed3, PreCutLines3),
                new PreCutCondition(PreCutSpeed4, PreCutLines4),
                new PreCutCondition(PreCutSpeed5, PreCutLines5),
                new PreCutCondition(PreCutSpeed6, PreCutLines6),
                new PreCutCondition(PreCutSpeed7, PreCutLines7),
                new PreCutCondition(PreCutSpeed8, PreCutLines8),
                new PreCutCondition(PreCutSpeed9, PreCutLines9),
                new PreCutCondition(PreCutSpeed10, PreCutLines10),
                new PreCutCondition(PreCutSpeed11, PreCutLines11),
                new PreCutCondition(PreCutSpeed12, PreCutLines12),
                new PreCutCondition(PreCutSpeed13, PreCutLines13),
                new PreCutCondition(PreCutSpeed14, PreCutLines14),
                new PreCutCondition(PreCutSpeed15, PreCutLines15),
                new PreCutCondition(PreCutSpeed16, PreCutLines16),
                new PreCutCondition(PreCutSpeed17, PreCutLines17),
                new PreCutCondition(PreCutSpeed18, PreCutLines18),
                new PreCutCondition(PreCutSpeed19, PreCutLines19),
                new PreCutCondition(PreCutSpeed20, PreCutLines20),
                new PreCutCondition(PreCutSpeed21, PreCutLines21),
                new PreCutCondition(PreCutSpeed22, PreCutLines22),
                new PreCutCondition(PreCutSpeed23, PreCutLines23),
                new PreCutCondition(PreCutSpeed24, PreCutLines24),
                new PreCutCondition(PreCutSpeed25, PreCutLines25),
                new PreCutCondition(PreCutSpeed26, PreCutLines26),
                new PreCutCondition(PreCutSpeed27, PreCutLines27),
                new PreCutCondition(PreCutSpeed28, PreCutLines28),
                new PreCutCondition(PreCutSpeed29, PreCutLines29),
                new PreCutCondition(PreCutSpeed30, PreCutLines30),
            };
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>克隆参数</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IParameterItem;
        }
    }

    /// <summary>
    /// 预切割条件
    /// </summary>
    public class PreCutCondition : ICloneable
    {
        /// <summary>
        /// 速度
        /// </summary>
        public double Speed { get; set; }

        /// <summary>
        /// 条件
        /// </summary>
        public double Condition { get; set; }

        /// <summary>
        /// 进度
        /// </summary>
        public double Index { get; set; }

        /// <summary>
        /// 无参构造函数
        /// </summary>
        public PreCutCondition()
        {
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="speed">速度</param>
        /// <param name="condition">执行条件</param>
        public PreCutCondition(double speed, double condition)
        {
            Speed = speed;
            Condition = condition;
            Index = 0;
        }

        /// <summary>
        /// 对象克隆
        /// </summary>
        /// <returns>副本</returns>
        public object Clone()
        {
           return MemberwiseClone();
        }
    }
}
