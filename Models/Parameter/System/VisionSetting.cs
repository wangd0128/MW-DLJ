using Maxwell.SemiFramework.SecsGem;
using MwFramework.ManagerService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 相机视觉参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class VisionSetting : ParameterBase
    {
        /// <summary>
        /// 低倍相机对焦参数
        /// （只使用焦距）
        /// </summary>
        public CameraFocusItem LowItem { get; set; } = new CameraFocusItem();

        /// <summary>
        /// 高倍相机对焦参数
        /// </summary>
        [NeedFindSubPropertys]
        public CameraFocusItem HighItem { get; set; } = new CameraFocusItem();

        /// <summary>
        /// 自动聚焦是否保存图片
        /// </summary>
        public bool AutoFocusSaveImg { get; set; } = false;

        /// <summary>
        /// 拷贝
        /// </summary>
        /// <param name="source">源</param>
        public override void Copy(IParameter source)
        {
            VisionSetting setting = source as VisionSetting;
            if (setting != null)
            {
                LowItem = setting.LowItem.Clone() as CameraFocusItem;
                HighItem = setting.HighItem.Clone() as CameraFocusItem;
                AutoFocusSaveImg = setting.AutoFocusSaveImg;
            }
        }
    }

    /// <summary>
    /// 相机自动聚焦参数
    /// </summary>
    public class CameraFocusItem : ParameterObservable, IParameterItem
    {
        private double _cameraFocus = 0.0;

        /// <summary>
        /// 相机工作台焦距
        /// </summary>
        [ParameterInfo("工程维护", "设备参数2", "相机工作台焦距")]
        public double CameraFocus
        {
            get => Math.Round(_cameraFocus, 4);
            set
            {
                if (_cameraFocus != value)
                {
                    this.SetParameterValue(ref _cameraFocus, value);
                }
            }
        }

        private int _focusCount = 40;

        /// <summary>
        /// 采集图片数量
        /// </summary>
        [ParameterInfo("工程维护", "设备参数2", "采集图片数量")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_193")]
        public int FocusCount
        {
            get => _focusCount;
            set
            {
                if (_focusCount != value)
                {
                    this.SetParameterValue(ref _focusCount, value);
                }
            }
        }

        private double _autoFocusStep = 5;

        /// <summary>
        /// 步长(um)
        /// </summary>
        [ParameterInfo("工程维护", "设备参数2", "步长")]
        public double AutoFocusStep
        {
            get => _autoFocusStep;
            set
            {
                if (_autoFocusStep != value)
                {
                    this.SetParameterValue(ref _autoFocusStep, value);
                }
            }
        }

        //public double InitialPos
        //{
        //    get { return _initialPos; }
        //    set { if (_initialPos != value) { _initialPos = value; OnPropertyChanged(nameof(InitialPos)); } }
        //}

        private double _initialSpeed = 5;

        /// <summary>
        /// 初始化速度
        /// </summary>
        [ParameterInfo("工程维护", "设备参数2", "初始化速度")]
        public double InitialSpeed
        {
            get => _initialSpeed;
            set
            {
                if (_initialSpeed != value)
                {
                    this.SetParameterValue(ref _initialSpeed, value);
                }
            }
        }

        private double _samplingSpeed = 0.5;

        /// <summary>
        /// 采集速度
        /// </summary>
        [ParameterInfo("工程维护", "设备参数2", "采集速度")]
        public double SamplingSpeed
        {
            get => _samplingSpeed;
            set
            {
                if (_samplingSpeed != value)
                {
                    this.SetParameterValue(ref _samplingSpeed, value);
                }
            }
        }

        private double _retSpeed = 5;

        /// <summary>
        /// 回焦速度
        /// </summary>
        [ParameterInfo("工程维护", "设备参数2", "回焦速度")]
        public double RetSpeed
        {
            get => _retSpeed;
            set
            {
                if (_retSpeed != value)
                {
                    this.SetParameterValue(ref _retSpeed, value);
                }
            }
        }

        private double _sigma = 1;

        /// <summary>
        /// 平滑因子
        /// </summary>
        [ParameterInfo("工程维护", "设备参数2", "平滑因子")]
        public double Sigma
        {
            get => _sigma;
            set
            {
                if (_sigma != value)
                {
                    this.SetParameterValue(ref _sigma, value);
                }
            }
        }

        private bool _isByActualPos = false;

        /// <summary>
        /// 是否根据当前位置自动聚焦
        /// </summary>
        [XmlIgnore]
        [CimIgnore]
        public bool IsByActualPos
        {
            get => _isByActualPos;
            set
            {
                if (_isByActualPos != value)
                {
                    _isByActualPos = value;
                    OnPropertyChanged(nameof(IsByActualPos));
                }
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>克隆参数</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as CameraFocusItem;
        }
    }
}
