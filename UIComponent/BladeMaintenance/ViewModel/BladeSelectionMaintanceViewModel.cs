using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 刀片选择
    /// </summary>
    public class BladeSelectionMaintanceViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "BladeSelectionMaintance";

        private SDCParameter _sdcParameter;
        private BladeManager _bladeManager;
        private BladeInfoItem _selectedBlade;
        private bool _isZ1Enabled = true;
        private bool _isZ2Enabled = false;
        private ObservableCollection<BladeInfoItem> _bladeInfos;
        private BladeInfoItem _currentZ1Info;
        private BladeInfoItem _currentZ2Info;

        private bool _isZ1BladeIdFocused = false;

        private bool _isZ2BladeIdFocused = false;

        /// <summary>
        /// 是否启用Z1
        /// </summary>
        public bool IsZ1Enabled
        {
            get => _isZ1Enabled;
            set
            {
                _isZ1Enabled = value;
                OnPropertyChanged(nameof(IsZ1Enabled));
            }
        }

        /// <summary>
        /// 是否启用Z2
        /// </summary>
        public bool IsZ2Enabled
        {
            get => _isZ2Enabled;
            set
            {
                _isZ2Enabled = value;
                OnPropertyChanged(nameof(IsZ2Enabled));
            }
        }

        /// <summary>
        /// 刀片组
        /// </summary>
        public ObservableCollection<BladeInfoItem> BladeInfos
        {
            get => _bladeInfos;
            set
            {
                _bladeInfos = value;
                OnPropertyChanged(nameof(BladeInfos));
            }
        }

        /// <summary>
        /// 被选中刀片
        /// </summary>
        public BladeInfoItem SelectedBlade
        {
            get => _selectedBlade;
            set
            {
                _selectedBlade = value;
                OnPropertyChanged(nameof(SelectedBlade));
            }
        }

        /// <summary>
        /// 当前Z1信息
        /// </summary>
        public BladeInfoItem CurrentZ1Info
        {
            get => _currentZ1Info;
            set
            {
                _currentZ1Info = value;
                OnPropertyChanged(nameof(CurrentZ1Info));
            }
        }

        /// <summary>
        /// 当前Z2信息
        /// </summary>
        public BladeInfoItem CurrentZ2Info
        {
            get => _currentZ2Info;
            set
            {
                _currentZ2Info = value;
                OnPropertyChanged(nameof(CurrentZ2Info));
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public BladeSelectionMaintanceViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _bladeManager = BladeManager.Instance;
        }

        /// <summary>
        /// 加载View
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                BladeInfos = _sdcParameter.BladeDataBaseParameter.Item.BladeDataItems;
                CurrentZ1Info = _bladeManager.Z1BladeInfoItem.Clone() as BladeInfoItem;
                CurrentZ2Info = _bladeManager.Z2BladeInfoItem.Clone() as BladeInfoItem;

                RouterHelper.FootVM.NoShowToolBox();

                SDCManager.Instance.RefreshBladeIdNotify -= RefreshBladeIdNotify;
                SDCManager.Instance.RefreshBladeIdNotify += RefreshBladeIdNotify;

                base.OnViewLoaded();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 界面卸载时触发方法
        /// </summary>
        public void UnloadedView()
        {
            SDCManager.Instance.RefreshBladeIdNotify -= RefreshBladeIdNotify;
        }

        /// <summary>
        /// 添加刀片
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void AddBlade(object sender, RoutedEventArgs e)
        {
            BladeInfoItem item = null;
            if (IsZ1Enabled)
            {
                item = new BladeInfoItem()
                {
                    Model = CurrentZ1Info.Model,
                    BladeHardSoft = CurrentZ1Info.BladeHardSoft,
                    BladeDiameter = CurrentZ1Info.BladeDiameter,
                    FlangeDiameter = CurrentZ1Info.FlangeDiameter,
                    BladeOutTotal = CurrentZ1Info.BladeOutTotal,
                    BladeThickness = CurrentZ1Info.BladeThickness,
                };
            }
            else
            {
                item = new BladeInfoItem()
                {
                    Model = CurrentZ2Info.Model,
                    BladeHardSoft = CurrentZ2Info.BladeHardSoft,
                    BladeDiameter = CurrentZ2Info.BladeDiameter,
                    FlangeDiameter = CurrentZ2Info.FlangeDiameter,
                    BladeOutTotal = CurrentZ2Info.BladeOutTotal,
                    BladeThickness = CurrentZ2Info.BladeThickness,
                };
            }

            if (string.IsNullOrEmpty(item.Model))
            {
                LogService.LogShowString("刀片型号不能为空！");
                return;
            }

            _bladeManager.AddBladeInfoItem(item);
        }

        /// <summary>
        /// 删除刀片
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void DeleteBlade(object sender, RoutedEventArgs e)
        {
            if (SelectedBlade == null)
            {
                LogService.LogShowString("请选择刀片类型！");
                return;
            }

            _bladeManager.DeleteBladeInfoItem(SelectedBlade);
        }

        /// <summary>
        /// 启用Z1
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void Z1BladeEnable(object sender, RoutedEventArgs e)
        {
            IsZ1Enabled = true;
            IsZ2Enabled = false;
        }

        /// <summary>
        /// 启用Z2
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void Z2BladeEnable(object sender, RoutedEventArgs e)
        {
            IsZ1Enabled = false;
            IsZ2Enabled = true;
        }

        /// <summary>
        /// 返回换刀页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
           // RouterHelper.GoBack();
            RouterHelper.Jump(RouterHelper.BladeReplace);
        }

        /// <summary>
        /// Z1刀片信息输入框丢失焦点事件
        /// </summary>
        public void Z1BladeId_LostFocus()
        {
            _isZ1BladeIdFocused = false;
        }

        /// <summary>
        /// Z1刀片信息输入框获取焦点事件
        /// </summary>
        public void Z1BladeId_GotFocus()
        {
            _isZ1BladeIdFocused = true;
        }

        /// <summary>
        /// Z2刀片信息输入框丢失焦点事件
        /// </summary>
        public void Z2BladeId_LostFocus()
        {
            _isZ2BladeIdFocused = false;
        }

        /// <summary>
        /// Z2刀片信息输入框获取焦点事件
        /// </summary>
        public void Z2BladeId_GotFocus()
        {
            _isZ2BladeIdFocused = true;
        }

        /// <summary>
        /// 更新刀片ID事件
        /// </summary>
        /// <param name="obj">刀片ID</param>
        private void RefreshBladeIdNotify(string obj)
        {
            if (IsZ1Enabled)
            {
                if (_isZ1BladeIdFocused)
                {
                    CurrentZ1Info.Model = obj;
                }
            }
            else
            {
                if (_isZ2BladeIdFocused)
                {
                    CurrentZ2Info.Model = obj;
                }
            }
        }
    }
}
