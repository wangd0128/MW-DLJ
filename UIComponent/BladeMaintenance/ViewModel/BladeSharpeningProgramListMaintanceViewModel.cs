using System.Windows.Controls;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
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
using MXSDC2023.Common;
using System.Windows.Media.Animation;
using MXSDC2023.UIComponent.ProjectMaintenance.ViewModel;
using MwFramework.ManagerService;
using StyletIoC;
using System.Text.RegularExpressions;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 磨刀执行视图模型
    /// </summary>
    public class BladeSharpeningProgramListMaintanceViewModel : Screen, IPage, IInjectionAware
    {
        #region Fields

        private IPage _currentContent;
        private SDCParameter _sdcParameter;
        private BladeSharpenParameterList _sharpenListParam;
        private BladeSharpenParameterItem _selectedParam;
        private string _copyID;
        private string _deleteID;

        [Inject]
        private BladeSharpeningProgramListUCViewModel BladeSharpeningProgramListUCVM { get; set; }

        [Inject]
        private BladeSharpeningProgramCopyUCViewModel BladeSharpeningProgramCopyUCVM { get; set; }

        [Inject]
        private BladeSharpeningProgramDeleteUCViewModel BladeSharpeningProgramDeleteUCVM { get; set; }

        #endregion

        #region Porpertys

        /// <summary>
        /// 磨刀程式列表
        /// </summary>
        public string Name { get; set; } = "BladeSharpeningProgramListMaintance";

        /// <summary>
        /// 当前页面
        /// </summary>
        public IPage CurrentContent
        {
            get => _currentContent;
            set
            {
                _currentContent = value;
                OnPropertyChanged(nameof(CurrentContent));
            }
        }

        /// <summary>
        /// 拷贝新程式的ID
        /// </summary>
        public string CopyID
        {
            get => _copyID;
            set
            {
                _copyID = value;
                OnPropertyChanged(nameof(CopyID));
            }
        }

        /// <summary>
        /// 磨刀参数缓存
        /// </summary>
        public BladeSharpenParameterList SharpenListParam
        {
            get => this._sharpenListParam;
            set
            {
                this._sharpenListParam = value;
                OnPropertyChanged(nameof(SharpenListParam));
            }
        }

        /// <summary>
        /// 选择的参数
        /// </summary>
        public BladeSharpenParameterItem SelectedParam
        {
            get => this._selectedParam;
            set
            {
                this._selectedParam = value;
                OnPropertyChanged(nameof(SelectedParam));
            }
        }

        /// <summary>
        /// 删除程式的ID
        /// </summary>
        public string DeleteID
        {
            get => _deleteID;
            set
            {
                _deleteID = value;
                OnPropertyChanged(nameof(DeleteID));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 磨刀参数列表构造函数
        /// </summary>
        public BladeSharpeningProgramListMaintanceViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        #endregion

        #region Public Function

        public void ParametersInjected()
        {
            CurrentContent = BladeSharpeningProgramListUCVM;
        }

        /// <summary>
        /// 页面装载
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                //UpdateSelectedParam();
                SharpenListParam = _sdcParameter.BladeSharpenParameter.Item.Clone() as BladeSharpenParameterList;
                SelectedParam = SharpenListParam.Items.FirstOrDefault(s => s.ID == SharpenListParam.SelectedID);

                RouterHelper.FootVM.NoShowToolBox();
                base.OnViewLoaded();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 复制磨刀程式
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnCopy(object sender, RoutedEventArgs e)
        {
            if (SelectedParam == null)
            {
                LogService.LogShowString("当前未选中拷贝对象，请选中后重试。");
                return;
            }

            CurrentContent = BladeSharpeningProgramCopyUCVM;
            CopyID = string.Empty;
        }

        /// <summary>
        /// 删除磨刀程式
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnDelete(object sender, RoutedEventArgs e)
        {
            if (SelectedParam == null)
            {
                LogService.LogShowString("当前未选中删除对象，请选中后重试。");
                return;
            }

            CurrentContent = BladeSharpeningProgramDeleteUCVM;
        }

        #region 页面跳转

        /// <summary>
        /// 跳转到磨刀
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Enter(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CurrentContent is BladeSharpeningProgramListUCViewModel)
                {
                    _sdcParameter.BladeSharpenParameter.Item.SelectedID = SelectedParam.ID;
                    _sdcParameter.BladeSharpenParameter.Write();
                    RouterHelper.Jump(RouterHelper.SharpenFormula, SelectedParam.ID);
                }
                else
                {
                    if (CurrentContent is BladeSharpeningProgramCopyUCViewModel)
                    {
                        if (CopyData())
                        {
                            LogService.LogShowString("拷贝成功！");
                            CurrentContent = BladeSharpeningProgramListUCVM;
                        }
                    }
                    else if (CurrentContent is BladeSharpeningProgramDeleteUCViewModel)
                    {
                        if (DeleteData())
                        {
                            LogService.LogShowString("删除成功！");
                            CurrentContent = BladeSharpeningProgramListUCVM;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 返回
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            if (CurrentContent is BladeSharpeningProgramCopyUCViewModel || CurrentContent is BladeSharpeningProgramDeleteUCViewModel)
            {
                CurrentContent = BladeSharpeningProgramListUCVM;
            }
            else
            {
                RouterHelper.Jump(RouterHelper.BladeMaintHome);
            }
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 拷贝数据
        /// </summary>
        /// <returns>是否拷贝成功</returns>
        private bool CopyData()
        {
            if (string.IsNullOrEmpty(CopyID.Trim()))
            {
                LogService.LogShowString("程式ID不可为空！");
                return false;
            }

            if (SharpenListParam.Items.FirstOrDefault(s => s.ID.ToString() == CopyID.Trim()) != null)
            {
                LogService.LogShowString("程式ID不可重复！");
                return false;
            }

            Regex regex = new Regex("^[0-9A-Za-z]$");
            if (!regex.IsMatch(CopyID.Trim()))
            {
                LogService.LogShowString("程式ID存在不合法字符！");
                return false;
            }

            var oldParam = SharpenListParam.Items.FirstOrDefault(s => s.ID == SelectedParam.ID);
            BladeSharpenParameterItem newParam = new BladeSharpenParameterItem();
            newParam = oldParam.Clone() as BladeSharpenParameterItem;
            newParam.ID = CopyID.Trim();
            SharpenListParam.Items.Add(newParam);
            var order = new BladeSharpenParameterList();
            order.SelectedID = SharpenListParam.SelectedID;
            foreach (var item in SharpenListParam.Items.OrderBy(s => s.ID))
            {
                order.Items.Add(item);
            }
            _sdcParameter.BladeSharpenParameter.Item = order.Clone() as BladeSharpenParameterList;
            _sdcParameter.BladeSharpenParameter.Write();
            SharpenListParam = _sdcParameter.BladeSharpenParameter.Item.Clone() as BladeSharpenParameterList;
            SelectedParam = SharpenListParam.Items.FirstOrDefault(s => s.ID == SharpenListParam.SelectedID);

            return true;
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <returns>是否删除成功</returns>
        private bool DeleteData()
        {
            if (SharpenListParam.Items.Count == 1)
            {
                LogService.LogShowString("最后的磨刀程式无法删除!");
                return false;
            }

            if (SelectedParam.ID == SharpenListParam.SelectedID)
            {
                LogService.LogShowString("当前应用的磨刀程式无法删除！");
                return false;
            }

            var param = SharpenListParam.Items.FirstOrDefault(s => s.ID == SelectedParam.ID);
            SharpenListParam.Items.Remove(param);
            _sdcParameter.BladeSharpenParameter.Item = SharpenListParam.Clone() as BladeSharpenParameterList;
            _sdcParameter.BladeSharpenParameter.Write();
            SelectedParam = SharpenListParam.Items.FirstOrDefault(s => s.ID == SharpenListParam.SelectedID);
            LogService.LogDebugInfo($"磨刀程式:{param.ID}已被移除!");
            return true;
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
