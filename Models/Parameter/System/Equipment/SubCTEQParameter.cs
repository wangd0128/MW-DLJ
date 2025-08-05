using MwFramework.ManagerService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System.Equipment
{
    /// <summary>
    /// Sub CT 设备参数
    /// </summary>
    public class SubCTEQParameter : ParameterObservable, IParameterItem
    {
        private double _ctKnifePlateSetupPosZ1 = 0;

        /// <summary>
        /// 磨刀板测高起始位置Z1
        /// </summary>
        [ParameterInfo("设备参数", "Sub C/T测高参数", "起始位置Z1")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_110")]
        public double CTKnifePlateSetupPosZ1
        {
            get => _ctKnifePlateSetupPosZ1;
            set
            {
                this.SetParameterValue(ref _ctKnifePlateSetupPosZ1, value);
            }
        }

        private double _ctKnifePlateSetupEndPosZ1 = 0;

        /// <summary>
        /// 磨刀板测高结束位置Z1
        /// </summary>
        [ParameterInfo("设备参数", "Sub C/T测高参数", "结束位置Z1")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_103")]
        public double CTKnifePlateSetupEndPosZ1
        {
            get => _ctKnifePlateSetupEndPosZ1; set
            {
                this.SetParameterValue(ref _ctKnifePlateSetupEndPosZ1, value);
            }
        }

        private double _z1SubCTLength = 0;

        /// <summary>
        /// Z1子磨刀台长度
        /// </summary>
        [ParameterInfo("设备参数", "Sub C/T测高参数", "Z1 Sub C/T长")]
        public double Z1SubCTLength
        {
            get => _z1SubCTLength; set
            {
                this.SetParameterValue(ref _z1SubCTLength, value);
            }
        }

        private double _z1SubCTWidth = 0;

        /// <summary>
        /// Z1子磨刀台宽度
        /// </summary>
        [ParameterInfo("设备参数", "Sub C/T测高参数", "Z1 Sub C/T宽")]
        public double Z1SubCTWidth
        {
            get => _z1SubCTWidth;
            set
            {
                this.SetParameterValue(ref _z1SubCTWidth, value);
            }
        }

        private double _ctKnifePlateSetupPosZ2 = 0;

        /// <summary>
        /// 磨刀板测高起始位置Z2
        /// </summary>
        [ParameterInfo("设备参数", "Sub C/T测高参数", "起始位置Z2")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_111")]
        public double CTKnifePlateSetupPosZ2
        {
            get => _ctKnifePlateSetupPosZ2; set
            {
                this.SetParameterValue(ref _ctKnifePlateSetupPosZ2, value);
            }
        }

        private double _ctKnifePlateSetupEndPosZ2 = 0;

        /// <summary>
        /// 磨刀板测高结束位置Z2
        /// </summary>
        [ParameterInfo("设备参数", "Sub C/T测高参数", "结束位置Z2")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_104")]
        public double CTKnifePlateSetupEndPosZ2
        {
            get => _ctKnifePlateSetupEndPosZ2; set
            {
                this.SetParameterValue(ref _ctKnifePlateSetupEndPosZ2, value);
            }
        }

        private double _z2SubCTLength = 0;

        /// <summary>
        /// Z2子磨刀台长度
        /// </summary>
        [ParameterInfo("设备参数", "Sub C/T测高参数", "Z2 Sub C/T长")]
        public double Z2SubCTLength
        {
            get => _z2SubCTLength; set
            {
                this.SetParameterValue(ref _z2SubCTLength, value);
            }
        }

        private double _z2SubCTWidth = 0;

        /// <summary>
        /// Z2子磨刀台宽度
        /// </summary>
        [ParameterInfo("设备参数", "Sub C/T测高参数", "Z2 Sub C/T宽")]
        public double Z2SubCTWidth
        {
            get => _z2SubCTWidth; set
            {
                this.SetParameterValue(ref _z2SubCTWidth, value);
            }
        }

        private double z1SharpenSurplus;

        /// <summary>
        /// Z1磨刀板剩余量
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "Z1磨刀板剩余量")]
        public double Z1SharpenSurplus
        {
            get => z1SharpenSurplus;
            set { this.SetParameterValue(ref z1SharpenSurplus, value); }
        }

        private double z2SharpenSurplus;

        /// <summary>
        /// Z2磨刀板剩余量
        /// </summary>
        [ParameterInfo("刀片维护", "磨刀程式", "Z2磨刀板剩余量")]
        public double Z2SharpenSurplus
        {
            get => z2SharpenSurplus;
            set { this.SetParameterValue(ref z2SharpenSurplus, value); }
        }

        /// <summary>
        /// Z1子磨刀台开始磨刀Y位置
        /// </summary>
        public double Z1SubCTStartPos { get; set; } = -1;

        /// <summary>
        /// Z2子磨刀台开始磨刀Y位置
        /// </summary>
        public double Z2SubCTStartPos { get; set; } = -1;

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IParameterItem;
        }
    }
}
