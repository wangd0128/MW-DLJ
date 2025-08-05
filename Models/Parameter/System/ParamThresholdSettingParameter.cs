using MwFramework.ManagerService;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 参数阈值设定
    /// </summary>
    [Export(typeof(IParameter))]
    public class ParamThresholdSettingParameter : ParameterBase
    {
        /// <summary>
        /// 参数
        /// </summary>
        public ParamThresholdSettingItem Item { get; set; } = new ParamThresholdSettingItem();

        /// <summary>
        /// 复制参数
        /// </summary>
        /// <param name="source">目标参数</param>
        public override void Copy(IParameter source)
        {
            if (source is ParamThresholdSettingParameter setting)
            {
                Item = setting.Item.Clone() as ParamThresholdSettingItem;
            }
        }
    }

    /// <summary>
    /// 阈值设定参数
    /// </summary>
    public class ParamThresholdSettingItem : ParameterObservable, IParameterItem
    {
        private double _tapeThicknessMax = 12;

        /// <summary>
        /// 膜厚上限值
        /// </summary>
        [ParameterInfo("工程维护", "参数阈值设定", "膜厚上限值")]
        public double TapeThicknessMax
        {
            get => _tapeThicknessMax;
            set
            {
                if (_tapeThicknessMax != value)
                {
                    this.SetParameterValue(ref _tapeThicknessMax, value);
                }
            }
        }

        private double _tapeThicknessMin = 0;

        /// <summary>
        /// 膜厚下限值
        /// </summary>
        [ParameterInfo("工程维护", "参数阈值设定", "膜厚下限值")]
        public double TapeThicknessMin
        {
            get => _tapeThicknessMin;
            set
            {
                if (_tapeThicknessMin != value)
                {
                    this.SetParameterValue(ref _tapeThicknessMin, value);
                }
            }
        }

        private double _bladeHeightMax = 12;

        /// <summary>
        /// 刀片高度上限值
        /// </summary>
        [ParameterInfo("工程维护", "参数阈值设定", "刀片高度上限值")]
        public double BladeHeightMax
        {
            get => _bladeHeightMax;
            set
            {
                if (_bladeHeightMax != value)
                {
                    this.SetParameterValue(ref _bladeHeightMax, value);
                }
            }
        }

        private double _bladeHeightMin = 0.01;

        /// <summary>
        /// 刀片高度下限值
        /// </summary>
        [ParameterInfo("工程维护", "参数阈值设定", "刀片高度下限值")]
        public double BladeHeightMin
        {
            get => _bladeHeightMin;
            set
            {
                if (_bladeHeightMin != value)
                {
                    this.SetParameterValue(ref _bladeHeightMin, value);
                }
            }
        }

        #region Z2短切参数

        private double _z2ShortCutSpeedMax = 100;

        /// <summary>
        /// 切割速度上限值
        /// </summary>
        [ParameterInfo("工程维护", "参数阈值设定", "Z2短切参数切割速度上限值")]
        public double Z2ShortCutSpeedMax
        {
            get => _z2ShortCutSpeedMax;
            set
            {
                if (_z2ShortCutSpeedMax != value)
                {
                    this.SetParameterValue(ref _z2ShortCutSpeedMax, value);
                }
            }
        }

        private double _z2ShortCutSpeedMin = 0.1;

        /// <summary>
        /// 切割速度下限值
        /// </summary>
        [ParameterInfo("工程维护", "参数阈值设定", "Z2短切参数切割速度下限值")]
        public double Z2ShortCutSpeedMin
        {
            get => _z2ShortCutSpeedMin;
            set
            {
                if (_z2ShortCutSpeedMin != value)
                {
                    this.SetParameterValue(ref _z2ShortCutSpeedMin, value);
                }
            }
        }

        private double _z2ShortCutDepthMax = 1;

        /// <summary>
        /// 切入深度上限值
        /// </summary>
        [ParameterInfo("工程维护", "参数阈值设定", "Z2短切参数切入深度上限值")]
        public double Z2ShortCutDepthMax
        {
            get => _z2ShortCutDepthMax;
            set
            {
                if (_z2ShortCutDepthMax != value)
                {
                    this.SetParameterValue(ref _z2ShortCutDepthMax, value);
                }
            }
        }

        private double _z2ShortCutDepthMin = 0.001;

        /// <summary>
        /// 切入深度下限值
        /// </summary>
        [ParameterInfo("工程维护", "参数阈值设定", "Z2短切参数切入深度下限值")]
        public double Z2ShortCutDepthMin
        {
            get => _z2ShortCutDepthMin;
            set
            {
                if (_z2ShortCutDepthMin != value)
                {
                    this.SetParameterValue(ref _z2ShortCutDepthMin, value);
                }
            }
        }

        private double _z2ShortCutLengthMax = 100;

        /// <summary>
        /// 切割长度上限值
        /// </summary>
        [ParameterInfo("工程维护", "参数阈值设定", "Z2短切参数切割长度上限值")]
        public double Z2ShortCutLengthMax
        {
            get => _z2ShortCutLengthMax;
            set
            {
                if (_z2ShortCutLengthMax != value)
                {
                    this.SetParameterValue(ref _z2ShortCutLengthMax, value);
                }
            }
        }

        private double _z2ShortCutLengthMin = 0.1;

        /// <summary>
        /// 切割长度下限值
        /// </summary>
        [ParameterInfo("工程维护", "参数阈值设定", "Z2短切参数切割长度下限值")]
        public double Z2ShortCutLengthMin
        {
            get => _z2ShortCutLengthMin;
            set
            {
                if (_z2ShortCutLengthMin != value)
                {
                    this.SetParameterValue(ref _z2ShortCutLengthMin, value);
                }
            }
        }

        #endregion

        /// <summary>
        /// 参数克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as ParamThresholdSettingItem;
        }
    }
}
