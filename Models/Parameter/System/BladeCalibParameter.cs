using Maxwell.SemiFramework.Data.Common;
using MwFramework.ManagerService;
using MXSDC2023.Models.EnumType;
using Stylet;
using System.ComponentModel;
using System.ComponentModel.Composition;

namespace MXSDC2023.Models.Parameter.System
{
    [Export(typeof(IParameter))]
    public class BladeCalibParameter : ParameterBase
    {
        public BladeCalibParameterItem Item { get; set; } = new BladeCalibParameterItem();

        public override void Copy(IParameter source)
        {
            BladeCalibParameter setting = source as BladeCalibParameter;
            if (setting != null)
            {
                //ReflectionExtension.Copy<BladeCalibParameterItem>(this.Item, setting.Item);
                ReflectionExtension.Copy<BladeCalibParameterItem>(this.Item, setting.Item);
            }
        }
    }

    public class BladeCalibParameterItem : PropertyChangedBase, IParameterItem
    {
        public ObservableCollectionExtension<BladeCalibItem> BladeCalibItemList { get; set; } = new ObservableCollectionExtension<BladeCalibItem>();

        public BladeCalibItem SelectedItem { get; set; } = new BladeCalibItem();

        public int SelectIndex { get; set; } = -1;

        public IParameterItem Clone()
        {
            BladeCalibParameterItem clone = new BladeCalibParameterItem();
            clone.SelectIndex = this.SelectIndex;
            foreach (BladeCalibItem item in this.BladeCalibItemList)
            {
                clone.BladeCalibItemList.Add((BladeCalibItem)item.Clone());
            }
            return clone;
        }
    }

    public class BladeCalibItem : PropertyChangedBase, IParameterItem
    {
        public ObservableCollectionExtension<PositionItem> PositionList { get; set; } = new ObservableCollectionExtension<PositionItem>();

        public MainAxis MainAxisType { get; set; } = MainAxis.Z1;

        private bool _bladeCalibNoRuning = true;

        /// <summary>
        /// 刀位置标定是否运行，用于控制按钮的IsEnable属性
        /// </summary>
        public bool BladeCalibNoRuning
        {
            get { return _bladeCalibNoRuning; }
            set { _bladeCalibNoRuning = value; OnPropertyChanged(nameof(BladeCalibNoRuning)); }
        }

       
        public IParameterItem Clone()
        {
            BladeCalibItem clone = new BladeCalibItem();
            clone.MainAxisType = this.MainAxisType;
            foreach (PositionItem item in this.PositionList)
            {
                clone.PositionList.Add((PositionItem)item.Clone());
            }
            return clone;
        }
    }

    public class PositionItem : PropertyChangedBase, IParameterItem
    {
        public int Index { get; set; } = 0;

        public double Position { get; set; } = 0;

        public double Offset { get; set; } = 0;

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            return this.MemberwiseClone() as IParameterItem;
        }

        /// <summary>
        /// 无参构造器
        /// </summary>
        public PositionItem()
        { 
        
        }

        public PositionItem(int index, double position, double offset)
        {
            Index = index;
            Position = position;
            Offset = offset;
        }
    }
}
