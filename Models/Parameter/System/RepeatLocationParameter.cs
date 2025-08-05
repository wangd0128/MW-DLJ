using MwFramework.ManagerService;
using MXSDC2023.Models.EnumType;
using Stylet;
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
    /// 重复定位参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class RepeatLocationParameter : ParameterBase
    {
        #region Propertys

        public RepeatLocationParameterItem Item { get; set; } = new RepeatLocationParameterItem();

        #endregion

        #region Public Function

        public override void Copy(IParameter source)
        {
            RepeatLocationParameter setting = source as RepeatLocationParameter;
            if (setting != null)
            {
                Item = setting.Item.Clone() as RepeatLocationParameterItem;
            }
        }

        #endregion
    }

    /// <summary>
    /// 重复定位参数Item
    /// </summary>
    public class RepeatLocationParameterItem : ParameterObservable, IParameterItem
    {
        #region Fields

        private double _dropDistance = 10;
        private int _measureTime = 5;
        private int _waitTime = 5;
        private bool _isEnabled = true;
        private int _currentTime = 0;

        #endregion

        #region Propertys

        /// <summary>
        /// 当前轴
        /// </summary>
        public MainAxis MainAxis { get; set; } = MainAxis.Z1;

        /// <summary>
        /// 下降行程
        /// </summary>
        [ParameterInfo("制造商维护", "Z轴重复定位", "下降行程")]
        public double DropDistance
        {
            get => _dropDistance;
            set
            {
                this.SetParameterValue(ref _dropDistance, value);
            }
        }

        /// <summary>
        /// 执行次数
        /// </summary>
        [ParameterInfo("制造商维护", "Z轴重复定位", "执行次数")]
        public int MeasureTime
        {
            get => _measureTime;
            set
            {
                this.SetParameterValue(ref _measureTime, value);
            }
        }

        /// <summary>
        /// 当前执行次数
        /// </summary>
        [ParameterInfo("制造商维护", "Z轴重复定位", "当前执行次数")]
        public int CurrentTime
        {
            get => _currentTime;
            set
            {
                this.SetParameterValue(ref _currentTime, value);
            }
        }

        /// <summary>
        /// 等待时间
        /// </summary>
        [ParameterInfo("制造商维护", "Z轴重复定位", "等待时间")]
        public int WaitTime
        {
            get => _waitTime;
            set
            {
                this.SetParameterValue(ref _waitTime, value);
            }
        }

        /// <summary>
        /// 开始按钮是否可用
        /// </summary>
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                _isEnabled = value;
                OnPropertyChanged(nameof(IsEnabled));
            }
        }

        #endregion

        #region Public Function

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as RepeatLocationParameterItem;
        }

        #endregion
    }
}
