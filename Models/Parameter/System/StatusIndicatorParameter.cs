using MwFramework.ManagerService;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 信号灯参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class StatusIndicatorParameter : ParameterBase
    {
        public StatusIndicatorItem Item { get; set; } = new StatusIndicatorItem();

        public override void Copy(IParameter source)
        {
            StatusIndicatorParameter statusIndicatorParameter = source as StatusIndicatorParameter;

            if (statusIndicatorParameter != null)
            {
                Item = statusIndicatorParameter.Item.Clone() as StatusIndicatorItem;
            }
        }
    }

    /// <summary>
    /// 信号灯参数Item
    /// </summary>
    public class StatusIndicatorItem : PropertyChangedBase, IParameterItem
    {
        /// <summary>
        /// 待机
        /// </summary>
        public IndicatorItem Idle
        {
            get => _idle;
            set
            {
                if (_idle != value)
                {
                    _idle = value;
                    OnPropertyChanged(nameof(Idle));
                }
            }
        }

        /// <summary>
        /// 手动切割
        /// </summary>
        public IndicatorItem ManualCut
        {
            get => _manualCut;
            set
            {
                if (_manualCut != value)
                {
                    _manualCut = value;
                    OnPropertyChanged(nameof(ManualCut));
                }
            }
        }

        /// <summary>
        /// 手动对位
        /// </summary>
        public IndicatorItem ManualAlignment
        {
            get => _manualAlignment;
            set
            {
                if (_manualAlignment != value)
                {
                    _manualAlignment = value;
                    OnPropertyChanged(nameof(ManualAlignment));
                }
            }
        }

        /// <summary>
        /// 全自动
        /// </summary>
        public IndicatorItem FullAuto
        {
            get => _fullAuto;
            set
            {
                if (_fullAuto != value)
                {
                    _fullAuto = value;
                    OnPropertyChanged(nameof(FullAuto));
                }
            }
        }

        /// <summary>
        /// 手动对位
        /// </summary>
        public IndicatorItem CuttingPause
        {
            get => _cuttingPause;
            set
            {
                if (_cuttingPause != value)
                {
                    _cuttingPause = value;
                    OnPropertyChanged(nameof(CuttingPause));
                }
            }
        }

        /// <summary>
        /// 加工完成
        /// </summary>
        public IndicatorItem CompleteOfProcess
        {
            get => _completeOfProcess;
            set
            {
                if (_completeOfProcess != value)
                {
                    _completeOfProcess = value;
                    OnPropertyChanged(nameof(CompleteOfProcess));
                }
            }
        }

        /// <summary>
        /// 呼叫操作员
        /// </summary>
        public IndicatorItem OperatorCall
        {
            get => _operatorCall;
            set
            {
                if (_operatorCall != value)
                {
                    _operatorCall = value;
                    OnPropertyChanged(nameof(OperatorCall));
                }
            }
        }

        /// <summary>
        /// 切割报警
        /// </summary>
        public IndicatorItem CuttingAlarm
        {
            get => _cuttingAlarm;
            set
            {
                if (_cuttingAlarm != value)
                {
                    _cuttingAlarm = value;
                    OnPropertyChanged(nameof(CuttingAlarm));
                }
            }
        }

        /// <summary>
        /// 是否初次创建
        /// </summary>
        public bool IsCreateFirstTime
        {
            get => _isCreateFirstTime;
            set
            {
                if (_isCreateFirstTime != value)
                {
                    _isCreateFirstTime = value;
                    OnPropertyChanged(nameof(IsCreateFirstTime));
                }
            }
        }

        private IndicatorItem _idle = new IndicatorItem();
        private IndicatorItem _manualCut = new IndicatorItem();
        private IndicatorItem _manualAlignment = new IndicatorItem();
        private IndicatorItem _fullAuto = new IndicatorItem();
        private IndicatorItem _cuttingPause = new IndicatorItem();
        private IndicatorItem _completeOfProcess = new IndicatorItem();
        private IndicatorItem _operatorCall = new IndicatorItem();
        private IndicatorItem _cuttingAlarm = new IndicatorItem();
        private bool _isCreateFirstTime = true;


        public IParameterItem Clone()
        {
            StatusIndicatorItem clone = new StatusIndicatorItem();
            
            clone.Idle = this.Idle.Clone() as IndicatorItem;
            clone.ManualCut = this.ManualCut.Clone() as IndicatorItem;
            clone.ManualAlignment = this.ManualAlignment.Clone() as IndicatorItem;
            clone.FullAuto = this.FullAuto.Clone() as IndicatorItem;
            clone.CuttingPause = this.CuttingPause.Clone() as IndicatorItem;
            clone.CompleteOfProcess = this.CompleteOfProcess.Clone() as IndicatorItem;
            clone.OperatorCall = this.OperatorCall.Clone() as IndicatorItem;
            clone.CuttingAlarm = this.CuttingAlarm.Clone() as IndicatorItem;
            clone.IsCreateFirstTime = this.IsCreateFirstTime;
            return clone;
        }
    }

    /// <summary>
    /// 切割水参数
    /// </summary>
    public class IndicatorItem : ParameterObservable, IParameterItem
    {
        private int _buzzer = 0;

       
        public int Buzzer
        {
            get
            {
                return _buzzer;
            }

            set
            {
                this.SetParameterValue(ref _buzzer, value);
            }
        }

        private int _red = 0;

        public int Red
        {
            get
            {
                return _red;
            }

            set
            {
                this.SetParameterValue(ref _red, value);
            }
        }

        private int _yellow = 0;

        public int Yellow
        {
            get
            {
                return _yellow;
            }

            set
            {
                this.SetParameterValue(ref _yellow, value);
            }
        }

        private int _green = 0;

        public int Green
        {
            get
            {
                return _green;
            }

            set
            {
                this.SetParameterValue(ref _green, value);
            }
        }

        public int GetSettingValue()
        {
            string settingStringHex =  string.Format("{0}{1}{2}{3}", Green , Yellow , Red, Buzzer);
            int settingValue = Convert.ToInt32(settingStringHex, 16);
            return settingValue;
        }

        public void Init(int buzzer,int red,int yellow,int green)
        {
            Buzzer = buzzer;
            Red = red;
            Yellow = yellow;
            Green = green;
        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IParameterItem;
        }
    }




}
