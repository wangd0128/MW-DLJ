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

namespace MXSDC2023.Models.Parameter.ManufacturerMaintenance
{
    /// <summary>
    /// 权限参数
    /// </summary>
    [Export(typeof(IParameter))]
    public class PermissionsParameter : ParameterBase
    {
        #region Propertys

        public PermissionsParameterItem Item { get; set; } = new PermissionsParameterItem();

        #endregion

        #region Public Function

        /// <summary>
        /// 复制
        /// </summary>
        /// <param name="source">复制源</param>
        public override void Copy(IParameter source)
        {
            PermissionsParameter setting = source as PermissionsParameter;
            if (setting != null)
            {
                ReflectionExtension.PropertyCopy(Item, setting.Item);
            }
        }

        #endregion
    }

    /// <summary>
    /// 权限Item组
    /// </summary>
    public class PermissionsParameterItem : PropertyChangedBase, IParameterItem
    {
        #region Propertys

        public ObservableCollection<PermissionsItem> Permissions { get; set; } = new ObservableCollection<PermissionsItem>();

        #endregion

        #region Public Function

        /// <summary>
        /// 获取集合
        /// </summary>
        /// <returns>权限集</returns>
        public List<PermissionsItem> GetList()
        {
            List<PermissionsItem> values = null;
            if (Permissions != null)
            {
                values = new List<PermissionsItem>();
                for (int i = 0; i < Permissions.Count; i++)
                {
                    var _permissionsItem = new PermissionsItem();
                    _permissionsItem.ItemName = Permissions[i].ItemName;
                    _permissionsItem.Enabled = Permissions[i].Enabled;
                    values.Add(_permissionsItem);
                }
            }

            return values;
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns>副本</returns>
        public IParameterItem Clone()
        {
            var clone = this.MemberwiseClone() as PermissionsParameterItem;
            clone.Permissions = new ObservableCollection<PermissionsItem>();
            for (int i = 0; i < Permissions.Count; i++)
            {
                clone.Permissions.Add(Permissions[i].Clone() as PermissionsItem);
            }
            return clone;
        }
        #endregion
    }

    /// <summary>
    /// 权限Item
    /// </summary>
    public class PermissionsItem : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 项名称
        /// </summary>
        public string ItemName { get; set; }

        private bool enabled;

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enabled
        {
            get => enabled;
            set
            {
                enabled = value;
                this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Enabled)));
            }
        }

    }
}
