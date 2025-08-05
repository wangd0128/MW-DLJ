using MwFramework.ManagerService;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.ManufacturerMaintenance;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 制造商参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class ManufacturerParameter : ParameterBase
    {
        #region Propertys

        /// <summary>
        /// 扭力设定参数
        /// </summary>
        [NeedFindSubPropertys]
        public TorqueSettingParameter TorqueSettingItem { get; set; } = new TorqueSettingParameter();

        /// <summary>
        /// 选配功能
        /// </summary>
        public PermissionsParameter PermissionsItem { get; set; } = new PermissionsParameter();

        #endregion

        #region Public Function

        public ManufacturerParameter Clone()
        {
            var manufacturerParameter = new ManufacturerParameter();
            manufacturerParameter.TorqueSettingItem = (TorqueSettingParameter)this.TorqueSettingItem.Clone();
            manufacturerParameter.PermissionsItem = (PermissionsParameter)this.PermissionsItem.Clone();
            return manufacturerParameter;
        }

        public override void Copy(IParameter source)
        {
            ManufacturerParameter setting = source as ManufacturerParameter;
            if (setting != null)
            {
                TorqueSettingItem.ExValueTypeCopy(setting.TorqueSettingItem);
                PermissionsItem = setting.PermissionsItem.Clone() as PermissionsParameter;
            }
        }

        #endregion
    }

    /// <summary>
    /// 扭力设定参数
    /// </summary>
    public class TorqueSettingParameter : ParameterObservable, IParameterItem
    {
        #region Field
        private double cassette = 40;
        private double rail = 90;
        private double reclaiming = 0;
        private double load_Z = 40;
        private double transport_X = 45;
        private double transport_Z = 40;
        private double main_1 = 45;
        private double main_2 = 45;
        private double theta = 20;
        private double x = 80;
        private double y1 = 55;
        private double y2 = 55;
        private double z_1 = 40;
        private double z_2 = 40;
        private double cleaning_Turn = 60;
        private double cleaning_Cover = 30;
        private double yGapOffset = 0;
        private double yGapOffsetRange = 0;
        private double y2GapOffset = 0;
        private double y2GapOffsetRange = 0;

        #endregion

        #region Propertys

        /// <summary>
        /// 料盒升降伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "料盒升降伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_170")]
        public double Cassette
        {
            get => cassette;
            set
            {
                this.SetParameterValue(ref cassette, value);
            }
        }

        /// <summary>
        /// 导轨伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "导轨伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_171")]
        public double Rail
        {
            get => rail;
            set
            {
                this.SetParameterValue(ref rail, value);
            }
        }

        /// <summary>
        /// 取料手臂伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "取料手臂伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_242")]
        public double Reclaiming
        {
            get => reclaiming;
            set
            {
                this.SetParameterValue(ref reclaiming, value);
            }
        }

        /// <summary>
        /// 上料Z轴伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "上料Z轴伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_172")]
        public double Load_Z
        {
            get => load_Z;
            set
            {
                this.SetParameterValue(ref load_Z, value);
            }
        }

        /// <summary>
        /// 搬运X轴伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "搬运X轴伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_173")]
        public double Transport_X
        {
            get => transport_X;
            set
            {
                this.SetParameterValue(ref transport_X, value);
            }
        }

        /// <summary>
        /// 搬运Z轴伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "搬运Z轴伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_174")]
        public double Transport_Z
        {
            get => transport_Z;
            set
            {
                this.SetParameterValue(ref transport_Z, value);
            }
        }

        /// <summary>
        /// 主轴1电流限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "主轴1电流限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_175")]
        public double Main_1
        {
            get => main_1;
            set
            {
                this.SetParameterValue(ref main_1, value);
            }
        }

        /// <summary>
        /// 主轴2电流限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "主轴2电流限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_176")]
        public double Main_2
        {
            get => main_2;
            set
            {
                this.SetParameterValue(ref main_2, value);
            }
        }

        /// <summary>
        /// Theta轴伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "Theta轴伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_177")]
        public double Theta
        {
            get => theta;
            set
            {
                this.SetParameterValue(ref theta, value);
            }
        }

        /// <summary>
        /// X轴伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "X轴伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_178")]
        public double X
        {
            get => x;
            set
            {
                this.SetParameterValue(ref x, value);
            }
        }

        /// <summary>
        /// Y1轴伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "Y1轴伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_179")]
        public double Y1
        {
            get => y1;
            set
            {
                this.SetParameterValue(ref y1, value);
            }
        }

        /// <summary>
        /// Y2轴伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "Y2轴伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_180")]
        public double Y2
        {
            get => y2;
            set
            {
                this.SetParameterValue(ref y2, value);
            }
        }

        /// <summary>
        /// Z1轴伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "Z1轴伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_181")]
        public double Z_1
        {
            get => z_1;
            set
            {
                this.SetParameterValue(ref z_1, value);
            }
        }

        /// <summary>
        /// Z2轴伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "Z2轴伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_182")]
        public double Z_2
        {
            get => z_2;
            set
            {
                this.SetParameterValue(ref z_2, value);
            }
        }

        /// <summary>
        /// 清洗旋转伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "清洗旋转伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_183")]
        public double Cleaning_Turn
        {
            get => cleaning_Turn;
            set
            {
                this.SetParameterValue(ref cleaning_Turn, value);
            }
        }

        /// <summary>
        /// 清洗摆臂伺服力矩限制
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "清洗摆臂伺服力矩限制")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_184")]
        public double Cleaning_Cover
        {
            get => cleaning_Cover;
            set
            {
                this.SetParameterValue(ref cleaning_Cover, value);
            }
        }

        /// <summary>
        /// Y轴间隙补偿
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "Y轴间隙补偿")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_30")]
        public double YGapOffset
        {
            get => yGapOffset;
            set
            {
                this.SetParameterValue(ref yGapOffset, value);
            }
        }

        /// <summary>
        /// Y轴间隙补偿范围
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "Y轴间隙补偿范围")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_31")]
        public double YGapOffsetRange
        {
            get => yGapOffsetRange;
            set
            {
                this.SetParameterValue(ref yGapOffsetRange, value);
            }
        }

        /// <summary>
        /// Y2轴间隙补偿
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "Y2轴间隙补偿")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_32")]
        public double Y2GapOffset
        {
            get => y2GapOffset;
            set
            {
                this.SetParameterValue(ref y2GapOffset, value);
            }
        }

        /// <summary>
        /// Y2轴间隙补偿范围
        /// </summary>
        [ParameterInfo("制造商维护", "制造商参数", "Y2轴间隙补偿范围")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_33")]
        public double Y2GapOffsetRange
        {
            get => y2GapOffsetRange;
            set
            {
                this.SetParameterValue(ref y2GapOffsetRange, value);
            }
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>克隆的参数</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as TorqueSettingParameter;
        }

        #endregion
    }
}
