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
    public class HydratingParameter : ParameterBase
    {
        public HydratingItem Item { get; set; } = new HydratingItem();

        public override void Copy(IParameter source)
        {
            HydratingParameter parameter = source as HydratingParameter;
            if (parameter != null)
            {
                ReflectionExtension.PropertyCopy<HydratingItem>(this.Item, parameter.Item);
            }
        }
    }

    /// <summary>
    /// 暖机参数
    /// </summary>
    public class HydratingItem : ParameterObservable, IParameterItem
    {
        private double _waitTime = 20;
        private double _step = 20;

        /// <summary>
        /// 主轴停止时间
        /// </summary>
        [ParameterInfo("用户设定参数2", "保湿参数", "保湿前等待时间")]
        public double WaitTime
        {
            get => _waitTime;
            set
            {
                this.SetParameterValue(ref _waitTime, value);
            }
        }

        /// <summary>
        /// 主轴停止间隔时间
        /// </summary>
        [ParameterInfo("用户设定参数2", "保湿参数", "步进")]
        public double Step
        {
            get => _step;
            set
            {
                this.SetParameterValue(ref _step, value);
            }
        }

       
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IParameterItem;
        }
    }
}
