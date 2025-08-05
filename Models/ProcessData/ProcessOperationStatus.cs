using MwFramework.ManagerService;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.ProcessData
{
    /// <summary>
    /// 程序操作状态参数(需持久化的部分)
    /// </summary>
    [Export(typeof(IParameter))]
    public class ProcessOperationStatus : ParameterBase
    {
        public RuntimeSettingItem RuntimeSettingItem { get; set; } = new RuntimeSettingItem();

        public override void Copy(IParameter source)
        {
            ProcessOperationStatus setting = source as ProcessOperationStatus;
            if (setting != null)
            {
                RuntimeSettingItem = setting.RuntimeSettingItem.Clone() as RuntimeSettingItem;
            }
        }
    }

    /// <summary>
    /// 设备状态参数 由于部分操作处于不同位置复位检查状态
    /// </summary>
    public class RuntimeSettingItem : IParameterItem
    {
        /// <summary>
        /// 需要执行工作台尺寸检查
        /// </summary>
        public bool IsNeedTableSizeCheck { get; set; } = false;

        /// <summary>
        /// Z1传感器位置校准
        /// </summary>
        public bool IsNeedSensorSetupZ1 { get; set; } = false;

        /// <summary>
        /// Z2传感器位置校准
        /// </summary>
        public bool IsNeedSensorSetupZ2 { get; set; } = false;

        /// <summary>
        /// Z1磨刀台测高
        /// </summary>
        public bool IsNeedSubCTSetupZ1 { get; set; } = false;

        /// <summary>
        /// Z2磨刀台测高
        /// </summary>
        public bool IsNeedSubCTSetupZ2 { get; set; } = false;

        /// <summary>
        /// 是否需要执行预计切割
        /// </summary>
        public bool IsNeedPreCut { get; set; } = false;

        /// <summary>
        /// 当次加工加工产品
        /// </summary>
        public int ProcessedCount { get; set; } = 0;

        /// <summary>
        /// 硬急停触发标识（供切割恢复以后进行硬急停触发）
        /// </summary>
        public bool IsEmergencyTriggered { get; set; } = false;

        /// <summary>
        /// 急停处理中标识
        /// </summary>
        public bool IsEmergencyHandling { get; set; } = false;

        /// <summary>
        /// EMO软急停触发(供切割流程使用标识)
        /// </summary>
        public bool IsSoftEMOTriggered { get; set; } = false;

        /// <summary>
        /// EMO软急停触发(供切割外流程使用标识)
        /// </summary>
        public bool IsSoftEMOTriggeredNormal { get; set; } = false;

        /// <summary>
        /// Z1测高电压波动失败标识
        /// </summary>
        public bool IsZ1SetUpVoltageError { get; set; } = false;

        /// <summary>
        /// Z2测高电压波动失败标识
        /// </summary>
        public bool IsZ2SetUpVoltageError { get; set; } = false;

        /// <summary>
        /// Z1测高刀片直径超过误差允许范围
        /// </summary>
        public bool IsZ1SetUpBladeDiameterError { get; set; } = false;

        /// <summary>
        /// Z2测高刀片直径超过误差允许范围
        /// </summary>
        public bool IsZ2SetUpBladeDiameterError { get; set; } = false;

        /// <summary>
        /// 浅表拷贝
        /// </summary>
        /// <returns>浅表拷贝对象</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IParameterItem;
        }
    }
}
