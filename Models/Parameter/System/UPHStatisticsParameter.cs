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
    /// 加工效率统计参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class UPHStatisticsParameter : ParameterBase
    {
        /// <summary>
        /// 用户参数设定
        /// </summary>
        public UPHStatisticsParameterItem Item { get; set; } = new UPHStatisticsParameterItem();

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <param name="source">源</param>
        public override void Copy(IParameter source)
        {
            UPHStatisticsParameter setting = source as UPHStatisticsParameter;
            if (setting != null)
            {
                ReflectionExtension.Copy(this.Item, setting.Item);
            }
        }
    }

    /// <summary>
    /// UPH统计参数
    /// </summary>
    public class UPHStatisticsParameterItem : ParameterObservable, IParameterItem
    {
        private DateTime _processStartTime = DateTime.Now;

        /// <summary>
        /// 全自动加工开始时间
        /// </summary>
        public DateTime ProcessStartTime
        {
            get => this._processStartTime;
            set
            {
                this.SetParameterValue(ref _processStartTime, value);
            }
        }

        private DateTime _processEndTime = DateTime.Now;

        /// <summary>
        /// 全自动加工预计结束时间
        /// </summary>
        public DateTime ProcessEndTime
        {
            get => this._processEndTime;
            set
            {
                this.SetParameterValue(ref _processEndTime, value);
            }
        }

        private DateTime _cuttingStartTime = DateTime.Now;

        /// <summary>
        /// 切割开始时间
        /// </summary>
        public DateTime CuttingStartTime
        {
            get => this._cuttingStartTime;
            set
            {
                this.SetParameterValue(ref _cuttingStartTime, value);
            }
        }

        private DateTime _cuttingEndTime = DateTime.Now;

        /// <summary>
        /// 切割预估结束时间
        /// </summary>
        public DateTime CuttingEndTime
        {
            get => this._cuttingEndTime;
            set
            {
                this.SetParameterValue(ref _cuttingEndTime, value);
            }
        }

        private double _processRatePercent;

        /// <summary>
        /// 全自动加工百分比
        /// </summary>
        public double ProcessRatePercent
        {
            get => this._processRatePercent;
            set
            {
                this.SetParameterValue(ref _processRatePercent, value);
            }
        }

        private double _cuttingProgressRate;

        /// <summary>
        /// 单片切割百分比
        /// </summary>
        public double CuttingProgressRate
        {
            get => this._cuttingProgressRate;
            set
            {
                this.SetParameterValue(ref _cuttingProgressRate, value);
            }
        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IParameterItem;
        }
    }
}
