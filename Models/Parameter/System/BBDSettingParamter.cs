using MwFramework.ManagerService;
using Stylet;
using System;
using System.ComponentModel.Composition;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// BBD参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class BBDSettingParamter : ParameterBase
    {
        public BBDSettingItem Item { get; set; } = new BBDSettingItem();


        public override void Copy(IParameter source)
        {
            BBDSettingParamter data = source as BBDSettingParamter;

            if (data != null)
            {
                Item = data.Item.Clone() as BBDSettingItem;
            }
        }
    }

    /// <summary>
    /// BBD参数
    /// </summary>
    public class BBDSettingItem : PropertyChangedBase, IParameterItem
    {
        /// <summary>
        /// Z1传感器参数
        /// </summary>
        public BBDSensorParameter Z1Sensor { get; set; } =new BBDSensorParameter();

        /// <summary>
        /// Z2传感器参数
        /// </summary>
        public BBDSensorParameter Z2Sensor { get; set; } = new BBDSensorParameter();
        public IParameterItem Clone()
        {
            BBDSettingItem copy = new BBDSettingItem()
            { 
                Z1Sensor=Z1Sensor.Clone() as BBDSensorParameter,
                Z2Sensor=Z2Sensor.Clone() as BBDSensorParameter,
            };

            return copy;
        }
    }

    /// <summary>
    /// BBD传感器头参数
    /// </summary>
    public class BBDSensorParameter : PropertyChangedBase, ICloneable
    {

        /// <summary>
        /// 开切割水光亮值补偿
        /// </summary>
        public double LightOffset { get; set; } = 0;

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
