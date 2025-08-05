using MwFramework.ManagerService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System.Equipment
{
    /// <summary>
    /// 设备参数-测高位置
    /// </summary>
    public class SetupPositionParameter : ParameterObservable, IParameterItem
    {
        #region CT测高
        #region 8寸
        private double _ctSetupPosX_8inch = 0;

        /// <summary>
        /// 8inch工作台测高位置X
        /// </summary>
#if Inch_8
        [ParameterInfo("设备参数", "工作台测高参数", "6inch工作台测高位置X")]
#else
        [ParameterInfo("设备参数", "工作台测高参数", "8inch工作台测高位置X")]
#endif
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_74", ERegisterType.Default, true)]
        public double CTSetupPosX_8inch
        {
            get => _ctSetupPosX_8inch;
            set
            {
                this.SetParameterValue(ref _ctSetupPosX_8inch, value);
            }
        }

        private double _ctSetupPosY1_8inch = 0;

        /// <summary>
        ///  8inch工作台测高位置Y1
        /// </summary>
#if Inch_8
        [ParameterInfo("设备参数", "工作台测高参数", "6inch工作台测高位置Y1")]
#else
        [ParameterInfo("设备参数", "工作台测高参数", "8inch工作台测高位置Y1")]
#endif
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_75", ERegisterType.Default, true)]
        public double CTSetupPosY1_8inch
        {
            get => _ctSetupPosY1_8inch;
            set
            {
                this.SetParameterValue(ref _ctSetupPosY1_8inch, value);
            }
        }

        private double _ctSetupPosY2_8inch = 0;

        /// <summary>
        ///  8inch工作台测高位置Y2
        /// </summary>
#if Inch_8
        [ParameterInfo("设备参数", "工作台测高参数", "6inch工作台测高位置Y2")]
#else
        [ParameterInfo("设备参数", "工作台测高参数", "8inch工作台测高位置Y2")]
#endif
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_76", ERegisterType.Default, true)]
        public double CTSetupPosY2_8inch
        {
            get => _ctSetupPosY2_8inch;
            set
            {
                this.SetParameterValue(ref _ctSetupPosY2_8inch, value);
            }
        }
#endregion

#region 12寸
        private double _ctSetupPosX_12inch = 0;

        /// <summary>
        /// 12inch工作台测高位置X
        /// </summary>
#if Inch_8
        [ParameterInfo("设备参数", "工作台测高参数", "8inch工作台测高位置X")]
#else
        [ParameterInfo("设备参数", "工作台测高参数", "12inch工作台测高位置X")]
#endif
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_74", ERegisterType.Default, true)]
        public double CTSetupPosX_12inch
        {
            get => _ctSetupPosX_12inch;
            set
            {
                this.SetParameterValue(ref _ctSetupPosX_12inch, value);
            }
        }

        private double _ctSetupPosY1_12inch = 0;

        /// <summary>
        /// 12inch工作台测高位置Y1
        /// </summary>
#if Inch_8
        [ParameterInfo("设备参数", "工作台测高参数", "8inch工作台测高位置Y1")]
#else
        [ParameterInfo("设备参数", "工作台测高参数", "12inch工作台测高位置Y1")]
#endif
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_75", ERegisterType.Default, true)]
        public double CTSetupPosY1_12inch
        {
            get => _ctSetupPosY1_12inch;
            set
            {
                this.SetParameterValue(ref _ctSetupPosY1_12inch, value);
            }
        }

        private double _ctSetupPosY2_12inch = 0;

        /// <summary>
        /// 12inch工作台测高位置Y2
        /// </summary>
#if Inch_8
        [ParameterInfo("设备参数", "工作台测高参数", "8inch工作台测高位置Y2")]
#else
        [ParameterInfo("设备参数", "工作台测高参数", "12inch工作台测高位置Y2")]
#endif
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_76", ERegisterType.Default, true)]
        public double CTSetupPosY2_12inch
        {
            get => _ctSetupPosY2_12inch;
            set
            {
                this.SetParameterValue(ref _ctSetupPosY2_12inch, value);
            }
        }
#endregion

        private double _ctSetupPosZ1 = 0;

        /// <summary>
        /// 工作台测高起始位置Z1
        /// </summary>
        [ParameterInfo("设备参数", "工作台测高参数", "工作台测高起始位置Z1")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_98")]
        public double Z1CTSetupStartPos
        {
            get => _ctSetupPosZ1;
            set
            {
                this.SetParameterValue(ref _ctSetupPosZ1, value);
            }
        }

        private double _ctSetupPosZ2 = 0;

        /// <summary>
        /// 工作台测高起始位置Z2
        /// </summary>
        [ParameterInfo("设备参数", "工作台测高参数", "工作台测高起始位置Z2")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_99")]
        public double Z2CTSetupStartPos
        {
            get => _ctSetupPosZ2;
            set
            {
                this.SetParameterValue(ref _ctSetupPosZ2, value);
            }
        }

        private double _ctSetupQVolt = 0;

        /// <summary>
        /// 接触式测高Q值
        /// </summary>
        [ParameterInfo("设备参数", "工作台测高参数", "接触式测高Q值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_78")]
        public double CTSetupQVolt
        {
            get => _ctSetupQVolt;
            set
            {
                this.SetParameterValue(ref _ctSetupQVolt, value);
            }
        }
#endregion

#region NCS测高
        private double _ncsSetupPosY1 = 0;

        /// <summary>
        /// NCS测高位置Y1
        /// </summary>
        [ParameterInfo("设备参数", "NCS测高参数", "NCS测高位置Y1")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_70")]
        public double NCSSetupPosY1
        {
            get => _ncsSetupPosY1;
            set
            {
                this.SetParameterValue(ref _ncsSetupPosY1, value);
            }
        }

        private double _ncsSetupPosY2 = 0;

        /// <summary>
        /// NCS测高位置Y2
        /// </summary>
        [ParameterInfo("设备参数", "NCS测高参数", "NCS测高位置Y2")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_71")]
        public double NCSSetupPosY2
        {
            get => _ncsSetupPosY2;
            set
            {
                this.SetParameterValue(ref _ncsSetupPosY2, value);
            }
        }

        private double _z1NCSSetupStartPos = 0;

        /// <summary>
        /// NCS测高起始位置Z1
        /// </summary>
        [ParameterInfo("设备参数", "NCS测高参数", "NCS测高起始位置Z1")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_96")]
        public double Z1NCSSetupStartPos
        {
            get => _z1NCSSetupStartPos;
            set
            {
                this.SetParameterValue(ref _z1NCSSetupStartPos, value);
            }
        }

        private double _z2NCSSetupStartPos = 0;

        /// <summary>
        /// NCS测高起始位置Z2
        /// </summary>
        [ParameterInfo("设备参数", "NCS测高参数", "NCS测高起始位置Z2")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_97")]
        public double Z2NCSSetupStartPos
        {
            get => _z2NCSSetupStartPos;
            set
            {
                this.SetParameterValue(ref _z2NCSSetupStartPos, value);
            }
        }

        private double _ncsAvoidPosX = 0;

        /// <summary>
        /// NCS测高X轴轴避位位置
        /// </summary>
        [ParameterInfo("设备参数", "NCS测高参数", "NCS测高X轴轴避位位置")]
        public double NCSAvoidPosX
        {
            get => _ncsAvoidPosX;
            set
            {
                this.SetParameterValue(ref _ncsAvoidPosX, value);
            }
        }

        private double _ncsBlowPosY1 = 0;

        /// <summary>
        /// NCS测高吹气位置Y1
        /// </summary>
        [ParameterInfo("设备参数", "NCS测高参数", "NCS测高吹气位置Y1")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_72")]
        public double NCSBlowPosY1
        {
            get => _ncsBlowPosY1;
            set
            {
                this.SetParameterValue(ref _ncsBlowPosY1, value);
            }
        }

        private double _ncsBlowPosY2 = 0;

        /// <summary>
        /// NCS测高吹气位置Y2
        /// </summary>
        [ParameterInfo("设备参数", "NCS测高参数", "NCS测高吹气位置Y2")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_73")]
        public double NCSBlowPosY2
        {
            get => _ncsBlowPosY2;
            set
            {
                this.SetParameterValue(ref _ncsBlowPosY2, value);
            }
        }

        private double _ncsCheckVolt = 4;

        /// <summary>
        /// NCS测高电压报警值
        /// </summary>
        [ParameterInfo("设备参数", "NCS测高参数", "NCS测高电压报警值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_77")]
        public double NCSCheckVolt
        {
            get => _ncsCheckVolt;
            set
            {
                this.SetParameterValue(ref _ncsCheckVolt, value);
            }
        }

        private double _ncsSetupVOltLimit = 50;

        /// <summary>
        /// NCS测高电压波动阈值
        /// </summary>
        [ParameterInfo("设备参数", "NCS测高参数", "NCS测高电压波动阈值")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_79")]
        public double NCSSetupVOltLimit
        {
            get => _ncsSetupVOltLimit;
            set
            {
                this.SetParameterValue(ref _ncsSetupVOltLimit, value);
            }
        }

        private double _ncsBlowOffTime = 1;

        /// <summary>
        /// NCS测高吹气停止后等待
        /// </summary>
        [ParameterInfo("设备参数", "NCS测高参数", "NCS测高吹气停止后等待")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_87")]
        public double NCSBlowOffTime
        {
            get => _ncsBlowOffTime;
            set
            {
                this.SetParameterValue(ref _ncsBlowOffTime, value);
            }
        }

        private double _z1SubCTHeightOffset;

        /// <summary>
        /// 计算切割Z1轴位置时的补偿值
        /// </summary>
        [ParameterInfo("设备参数", "工作台测高参数", "Z1测高补偿")]
        public double Z1SubCTHeightOffset
        {
            get => _z1SubCTHeightOffset;
            set
            {
                this.SetParameterValue(ref _z1SubCTHeightOffset, value);
            }
        }

        private double _z2SubCTHeightOffset;

        /// <summary>
        /// 计算切割Z2轴位置时的补偿值
        /// </summary>
        [ParameterInfo("设备参数", "工作台测高参数", "Z1测高补偿")]
        public double Z2SubCTHeightOffset
        {
            get => _z2SubCTHeightOffset;
            set
            {
                this.SetParameterValue(ref _z2SubCTHeightOffset, value);
            }
        }

        #endregion

        /// <summary>
        /// 克隆参数
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
           return MemberwiseClone() as SetupPositionParameter;
        }
    }
}
