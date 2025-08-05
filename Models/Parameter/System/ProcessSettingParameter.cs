using MaxWellGeneralLog.Extension;
using MwFramework.ManagerService;
using MXSDC2023.Common;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 全自动加工运行参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class ProcessSettingParameter : ParameterBase
    {
        public ProcessSettingParameterItem Item { get; set; } = new ProcessSettingParameterItem();

        public override void Copy(IParameter source)
        {
            ProcessSettingParameter processSettingParameter = source as ProcessSettingParameter;

            if (processSettingParameter != null)
            {
                Item = processSettingParameter.Item.Clone() as ProcessSettingParameterItem;
            }
        }
    }

    public class ProcessSettingParameterItem : PropertyChangedBase, IParameterItem
    {
        #region 料盒加工起始/结束层

        /// <summary>
        /// 料盒加工起始层
        /// </summary>
        public int StartLayer
        {
            get { return _startLayer; }
            set
            {
                if (value > _endLayer)
                {
                    EndLayer = value;
                    _startLayer = value;
                }
                else
                {
                    _startLayer = value;
                }
                OnPropertyChanged(nameof(StartLayer));
            }
        }

        /// <summary>
        /// 料盒加工结束层
        /// </summary>
        public int EndLayer
        {
            get { return _endLayer; }
            set
            {
                if (value < _startLayer)
                {
                    StartLayer = value;
                    _endLayer = value;
                }
                else
                {
                    _endLayer = value;
                }
                OnPropertyChanged(nameof(EndLayer));
            }
        }

        #endregion

        #region 料片检测
        public int StartWaferCheck
        {
            get { return _startWaferCheck; }
            set
            {
                if (_startWaferCheck != value)
                {
                    LogService.LogDebugInfo($"料片检测首次 旧值：{_startWaferCheck}，新值：{value}");

                    _startWaferCheck = value;
                    OnPropertyChanged(nameof(StartWaferCheck));
                }
            }
        }

        public int IntervalWaferCheck
        {
            get { return _intervalWaferCheck; }
            set
            {
                if (_intervalWaferCheck != value)
                {
                    LogService.LogDebugInfo($"料片检测频率 旧值：{_intervalWaferCheck}，新值：{value}");

                    _intervalWaferCheck = value;
                    OnPropertyChanged(nameof(IntervalWaferCheck));
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<int> ProcessLayerList
        {
            get => _processLayerList;
            set
            {
                if (_processLayerList != value)
                {
                    _processLayerList = value;
                    OnPropertyChanged(nameof(ProcessLayerList));
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<int> InspectLayerList
        {
            get => _inspectLayerList;
            set
            {
                if (_inspectLayerList != value)
                {
                    _inspectLayerList = value;
                    OnPropertyChanged(nameof(InspectLayerList));
                }
            }
        }

        #endregion

        #region Fields

        private int _startLayer = 1;
        private int _endLayer = 13;
        private int _startWaferCheck = 0;
        private int _intervalWaferCheck = 0;
        private ObservableCollection<int> _processLayerList = new ObservableCollection<int>();
        private ObservableCollection<int> _inspectLayerList = new ObservableCollection<int>();

        #endregion

        /// <summary>
        /// 台盘破真空，需要进行台盘安全检查
        /// </summary>
        public bool NeedTableTypeCheck { get; set; } =false;

        /// <summary>
        /// 需要执行台盘焦距维护
        /// </summary>
        public bool IsNeedStageFocus { get; set; } = false;

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as ProcessSettingParameterItem;
        }
    }
}
