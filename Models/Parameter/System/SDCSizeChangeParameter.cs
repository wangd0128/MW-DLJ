using MaxWellData;
using MwFramework.ManagerService;
using MXSDC2023.Models.EnumType;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 尺寸更换参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class SDCSizeChangeParameter : ParameterBase, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private FrameSizeItem _currentFrame = new FrameSizeItem();

        /// <summary>
        /// 当前应用料盒
        /// </summary>
        [NeedFindSubPropertys]
        public FrameSizeItem CurrentFrame
        {
            get => _currentFrame;
            set
            {
                if (_currentFrame != value)
                {
                    _currentFrame = value;
                }
                this.PropertyChanged?.Invoke( this,new PropertyChangedEventArgs(nameof(CurrentFrame)));
            }
        }

        private ObservableCollection<FrameSizeItem> _frameSizeItems = new ObservableCollection<FrameSizeItem>();


        /// <summary>
        /// 料盒集合
        /// </summary>
        public ObservableCollection<FrameSizeItem> FrameSizeItems
        {
            get => _frameSizeItems;
            set
            {
                if (_frameSizeItems != value)
                {
                    _frameSizeItems = value;
                    this.PropertyChanged?.Invoke( this,new PropertyChangedEventArgs(nameof(FrameSizeItems)));
                }
            }
        }

        /// <summary>
        /// 参数复制
        /// </summary>
        /// <param name="source">目标对象</param>
        public override void Copy(IParameter source)
        {
            SDCSizeChangeParameter setting = source as SDCSizeChangeParameter;
            if (setting != null)
            {
                CurrentFrame = setting.CurrentFrame.Clone() as FrameSizeItem;
                List<FrameSizeItem> frames = new List<FrameSizeItem>();
                foreach (var item in setting.FrameSizeItems)
                {
                    frames.Add(item.Clone() as FrameSizeItem);
                }

                FrameSizeItems = new ObservableCollection<FrameSizeItem>(frames);
            }
        }
    }

    /// <summary>
    /// 料盒参数
    /// </summary>
    public class FrameSizeItem : ParameterObservable, IParameterItem
    {
        private string _frameName = "Maxwell";
        private double _prodectFirstFloorLoadLocation;
        private double _prodectFirstFloorUnLoadLocation;
#if Inch_12
        private double _prodectFloorDistance = 9.5;
        private double _floor = 13;
#endif
#if Inch_8
        private double _prodectFloorDistance = 6.35;
        private double _floor = 25;
#endif
        private double _prodectFirstFloorCheckLocation;
        private EWaferSize _waferSize = EWaferSize.Inch_12;
        private double maxThickness;
        private double minThickness;

        /// <summary>
        /// 料盒名称
        /// </summary>
        [ParameterInfo("料盒设置", "FrameName", "料盒名称")]
        public string FrameName
        {
            get
            {
                return _frameName;
            }
            set
            {
                this.SetParameterValue(ref _frameName, value);
            }
        }

        /// <summary>
        /// 料盘层数
        /// </summary>
        [ParameterInfo("料盒设置", "Floor", "料盘层数")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_5")]
        public double Floor
        {
            get
            {
                return _floor;
            }
            set
            {

                this.SetParameterValue(ref _floor, value);
            }
        }

        /// <summary>
        /// 料盘层距离
        /// </summary>
        [ParameterInfo("料盒设置", "ProdectFloorDistance", "料盘层距")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_4")]
        public double ProdectFloorDistance
        {
            get { return _prodectFloorDistance; }
            set
            {

                this.SetParameterValue(ref _prodectFloorDistance, value);
         
            }
        }

        /// <summary>
        /// 料片首层取料位置
        /// </summary>
        [ParameterInfo("料盒设置", "ProdectFirstFloorLoadLocation", "料片首层取料位置")]
        public double ProdectFirstFloorLoadLocation
        {
            get { return _prodectFirstFloorLoadLocation; }
            set
            {
                this.SetParameterValue(ref _prodectFirstFloorLoadLocation, value);
            }
        }

        /// <summary>
        /// 料片首层回料位置
        /// </summary>
        [ParameterInfo("料盒设置", "ProdectFirstFloorUnLoadLocation", "料片首层回料位置")]
        public double ProdectFirstFloorUnLoadLocation
        {
            get { return _prodectFirstFloorUnLoadLocation; }
            set
            {
                this.SetParameterValue(ref _prodectFirstFloorUnLoadLocation, value);
            }
        }

        /// <summary>
        /// 料片首层检料位
        /// </summary>
        [ParameterInfo("料盒设置", "ProdectFirstFloorCheckLocation", "料片首层检料位")]
        public double ProdectFirstFloorCheckLocation
        {
            get { return _prodectFirstFloorCheckLocation; }
            set
            {
                this.SetParameterValue(ref _prodectFirstFloorCheckLocation, value);
            }
        }

        /// <summary>
        /// 产品尺寸类型
        /// </summary>
        [ParameterInfo("料盒设置", "WaferSize", "晶圆尺寸")]
        public EWaferSize WaferSize
        {
            get => _waferSize;
            set
            {
                this.SetParameterValue(ref _waferSize, value);
            }
        }

        /// <summary>
        /// 最大工件厚度
        /// </summary>
        [ParameterInfo("料盒设置", "MaxThickness", "最大工件厚度")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_18")]
        public double MaxThickness
        {
            get => maxThickness;
            set
            {
                if (minThickness != 0 && value < minThickness)
                {
                    /*通知UI恢复旧值*/
                    MaxThickness = maxThickness;
                    return;
                }

                this.SetParameterValue(ref maxThickness, value);
            }
        }

        /// <summary>
        /// 最小工件厚度
        /// </summary>
        [ParameterInfo("料盒设置", "MaxThickness", "最小工件厚度")]
        [PLCRegisterAddress("SDC_PARA", "SDC_PARA_Struct_Block", "Recipe_19")]
        public double MinThickness
        {
            get => minThickness;
            set
            {
                if (maxThickness != 0 && value > maxThickness)
                {
                    /*通知UI恢复旧值*/
                    MinThickness = minThickness;
                    return;
                }

                this.SetParameterValue(ref minThickness, value);
            }
        }

        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IParameterItem;
        }
    }
}
