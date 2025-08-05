using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stylet;
using System.Collections.ObjectModel;
using Maxwell.SemiFramework.Data.Common;
using System.Xml.Serialization;
using MXSDC2023.Models.Parameter.ManufacturerMaintenance;

namespace MXSDC2023.Models.Parameter.System
{
    /// <summary>
    /// 气缸参数
    /// </summary>
    [Export(typeof(MwFramework.ManagerService.IParameter))]
    public class CylinderParameter : MwFramework.ManagerService.ParameterBase
    {
        public CylinderParameterItemList Item { get; set; } = new CylinderParameterItemList();

        /// <summary>
        /// 复制
        /// </summary>
        /// <param name="source">复制源</param>
        public override void Copy(MwFramework.ManagerService.IParameter source)
        {
            CylinderParameter setting = source as CylinderParameter;
            if (setting != null)
            {
                Item = setting.Item.DeepClone() as CylinderParameterItemList;
                //ReflectionExtension.PropertyCopy<CylinderParameterItemList>(Item, setting.Item);
            }
        }
    }

    /// <summary>
    /// 气缸参数组
    /// </summary>
    public class CylinderParameterItemList : ParameterObservable, MwFramework.ManagerService.IParameterItem
    {
        public ObservableCollection<CylinderParameterItem> Items { get; set; } = new ObservableCollection<CylinderParameterItem>();

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public MwFramework.ManagerService.IParameterItem Clone()
        {
            CylinderParameterItemList clone = new CylinderParameterItemList();
            foreach (CylinderParameterItem item in Items)
            {
                clone.Items.Add(item.Clone() as CylinderParameterItem);
            }

            return clone;
        }
    }

    /// <summary>
    /// 气缸参数Item
    /// </summary>
    public class CylinderParameterItem : ParameterObservable, MwFramework.ManagerService.IParameterItem
    {
        private double _cylinderOnLowLimit = 0;
        private double _currentOnTime = 0;
        private double _cylinderOnHighLimit = 0;
        private double _cylinderOffLowLimit = 0;
        private double _currentOffTime = 0;
        private double _cylinderOffHighLimit = 0;
        private bool _cylinderIsOpen;
        private double _cylinderUIInputMax = 1000;

        public string Name { get; set; } = "";

        public string TPAddress { get; set; } = "";

        public string TLAddress { get; set; } = "";

        public string CloseTPAddress { get; set; } = "";

        public string CloseTLAddress { get; set; } = "";

        public string TimeAddress { get; set; } = "";

        public string CloseTimeAddress { get; set; } = "";

        /// <summary>
        /// 气缸打开下限时间
        /// </summary>
        public double CylinderOnLowLimit
        {
            get => _cylinderOnLowLimit;
            set
            {
                _cylinderOnLowLimit = value;
                OnPropertyChanged(nameof(CylinderOnLowLimit));
            }
        }

        /// <summary>
        /// 气缸打开耗时
        /// </summary>
        public double CurrentOnTime
        {
            get => _currentOnTime;
            set
            {
                _currentOnTime = value;
                OnPropertyChanged(nameof(CurrentOnTime));
            }
        }

        /// <summary>
        /// 气缸打开上限时间
        /// </summary>
        public double CylinderOnHighLimit
        {
            get => _cylinderOnHighLimit;
            set
            {
                _cylinderOnHighLimit = value;
                OnPropertyChanged(nameof(CylinderOnHighLimit));
            }
        }

        /// <summary>
        /// 气缸关闭下限时间
        /// </summary>
        public double CylinderOffLowLimit
        {
            get => _cylinderOffLowLimit;
            set
            {
                _cylinderOffLowLimit = value;
                OnPropertyChanged(nameof(CylinderOffLowLimit));
            }
        }

        /// <summary>
        /// 气缸关闭耗时
        /// </summary>
        public double CurrentOffTime
        {
            get => _currentOffTime;
            set
            {
                _currentOffTime = value;
                OnPropertyChanged(nameof(CurrentOffTime));
            }
        }

        /// <summary>
        /// 气缸关闭上限时间
        /// </summary>
        public double CylinderOffHighLimit
        {
            get => _cylinderOffHighLimit;
            set
            {
                _cylinderOffHighLimit = value;
                OnPropertyChanged(nameof(CylinderOffHighLimit));
            }
        }

        /// <summary>
        /// 气缸是否打开
        /// </summary>
        [XmlIgnore]
        public bool CylinderIsOpen
        {
            get => _cylinderIsOpen;
            set
            {
                _cylinderIsOpen = value;
                OnPropertyChanged(nameof(CylinderIsOpen));
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public MwFramework.ManagerService.IParameterItem Clone()
        {
            return this.MemberwiseClone() as CylinderParameterItem;
        }
    }
}
