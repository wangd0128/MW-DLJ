using MwFramework.ManagerService;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 暖机参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class WarmParameter : ParameterBase
    {
        public WarmItem Item { get; set; } = new WarmItem();

        public override void Copy(IParameter source)
        {
            WarmParameter warmParameter = source as WarmParameter;
            if (warmParameter != null)
            {
                ReflectionExtension.PropertyCopy<WarmItem>(this.Item, warmParameter.Item);
            }
        }
    }

    /// <summary>
    /// 暖机参数
    /// </summary>
    public class WarmItem : ParameterObservable, IParameterItem
    {
        private double _axisStopTime = 30;
        private double _axisStopSomeTime = 0;
        private double _waterStopTime = 10;
        private double _waterStopSomeTime = 0;
        private double _warmTime = 10;
        private DateTime _stopTimeWater = default; //切割水停止时间
        private DateTime _stopTimeAxis = default; ////主轴停止时间
        private double _warmProgressBar = 0;  //进度条
        private bool _cancel = false;
        private bool _isTurnWater;
        private bool _isWarming = false;
        private bool _isEnding = false;

        /// <summary>
        /// 主轴停止时间
        /// </summary>
        [ParameterInfo("用户设定参数2", "暖机参数", "主轴停止时间")]
        public double AxisStopTime
        {
            get => _axisStopTime;
            set
            {
                this.SetParameterValue(ref _axisStopTime, value);
            }
        }

        /// <summary>
        /// 主轴停止间隔时间
        /// </summary>
        [ParameterInfo("用户设定参数2", "暖机参数", "主轴停止间隔时间")]
        public double AxisStopSomeTime
        {
            get => _axisStopSomeTime;
            set
            {
                this.SetParameterValue(ref _axisStopSomeTime, value);
            }
        }

        /// <summary>
        /// 切割水停止时间
        /// </summary>
        [ParameterInfo("用户设定参数2", "暖机参数", "切割水停止时间")]
        public double WaterStopTime
        {
            get => _waterStopTime;
            set
            {
                this.SetParameterValue(ref _waterStopTime, value);
            }
        }

        /// <summary>
        /// 切割水停止间隔时间
        /// </summary>
        [ParameterInfo("用户设定参数2", "暖机参数", "切割水停止间隔时间")]
        public double WaterStopSomeTime
        {
            get => _waterStopSomeTime;
            set
            {
                this.SetParameterValue(ref _waterStopSomeTime, value);
            }
        }

        /// <summary>
        /// 暖机时间
        /// </summary>
        [ParameterInfo("用户设定参数2", "暖机参数", "暖机时间")]
        public double WarmTime
        {
            get => _warmTime;
            set
            {
                this.SetParameterValue(ref _warmTime, value);
            }
        }

        /// <summary>
        /// 切割水停止并且触发计时的时间点
        /// </summary>
        public DateTime StopTime_Water
        {
            get => _stopTimeWater;
            set
            {
                _stopTimeWater = value;
            }
        }

        /// <summary>
        /// 切割水停止并且触发计时的时间点
        /// </summary>
        public DateTime StopTime_Axis
        {
            get => _stopTimeAxis;
            set
            {
                _stopTimeAxis = value;
            }
        }

        /// <summary>
        /// 暖机进度条
        /// </summary>
        [ParameterInfo("用户设定参数2", "暖机参数", "暖机进度条")]
        public double WarmProgressBar
        {
            get => _warmProgressBar;
            set
            {
                this.SetParameterValue(ref _warmProgressBar, value);
            }
        }


        public bool Cancel
        {
            get => _cancel;
            set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("AxisStopTime", "扩展功能二", "暖机参数", "主轴停止时间", _axisStopTime, value, true);
                _cancel = value;
            }
        }

        public bool IsTurnWater
        {
            get => _isTurnWater;
            set
            {
                // ParameterChangedHelper.Instance.InputParameterChangedRecord("AxisStopTime", "扩展功能二", "暖机参数", "主轴停止时间", _axisStopTime, value, true);
                _isTurnWater = value;
            }
        }

        public bool IsWarming
        {
            get => _isWarming;
            set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("AxisStopTime", "扩展功能二", "暖机参数", "主轴停止时间", _axisStopTime, value, true);
                _isWarming = value;
            }
        }

        public bool IsEnding
        {
            get => _isEnding;
            set
            {
                //ParameterChangedHelper.Instance.InputParameterChangedRecord("AxisStopTime", "扩展功能二", "暖机参数", "主轴停止时间", _axisStopTime, value, true);
                _isEnding = value;
            }
        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IParameterItem;
        }
    }
}
