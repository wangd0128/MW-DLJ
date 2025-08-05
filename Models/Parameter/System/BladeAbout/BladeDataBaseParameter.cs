using MwFramework.ManagerService;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.System.BladeAbout
{
    /// <summary>
    /// 刀片库管理
    /// </summary>
    [Export(typeof(IParameter))]
    public class BladeDataBaseParameter : ParameterBase
    {
        /// <summary>
        /// 刀片库参数
        /// </summary>
        public BladeDataBaseParameterItem Item { get; set; } = new BladeDataBaseParameterItem();

        public override void Copy(IParameter source)
        {
            BladeDataBaseParameter setting = source as BladeDataBaseParameter;
            if (setting != null)
            {
                Item = setting.Item.Clone() as BladeDataBaseParameterItem;
            }
        }
    }

    /// <summary>
    /// 刀片信息库
    /// </summary>
    public class BladeDataBaseParameterItem : PropertyChangedBase, IParameterItem
    {
        private ObservableCollection<BladeInfoItem> _bladeDataItems = new ObservableCollection<BladeInfoItem>();

        /// <summary>
        /// 刀片类型集合
        /// </summary>
        public ObservableCollection<BladeInfoItem> BladeDataItems
        {
            get => _bladeDataItems;
            set
            {
                _bladeDataItems = value;
                NotifyOfPropertyChange(nameof(BladeDataItems));
            }
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            BladeDataBaseParameterItem clone = new BladeDataBaseParameterItem();
            foreach (var item in BladeDataItems)
            {
                clone.BladeDataItems.Add(item.Clone() as BladeInfoItem);
            }
            return clone;
        }
    }
}
