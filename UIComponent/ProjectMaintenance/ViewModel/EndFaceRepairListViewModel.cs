using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ProjectMaintenance.ViewModel
{
    /// <summary>
    /// 端面修整列表VM
    /// </summary>
    public class EndFaceRepairListViewModel : Screen, IPage, IInjectionAware
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private EndFaceDressingParameterItemList _endFaceDressingParamList;
        private EndFaceDressingParameterItem _selectedParam;
        private IPage _currentContent;
        private string _copyID;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "EndFaceRepairList";

        [Inject]
        private EndFaceRepairListUCViewModel EndFaceRepairListUCVM { get; set; }

        [Inject]
        private EndFaceRepairCopyUCViewModel EndFaceRepairCopyUCVM { get; set; }

        [Inject]
        private EndFaceRepairDeleteUCViewModel EndFaceRepairDeleteUCVM { get; set; }

        /// <summary>
        /// 端面修整参数
        /// </summary>
        public EndFaceDressingParameterItemList EndFaceDressingParamList
        {
            get => _endFaceDressingParamList;
            set
            {
                _endFaceDressingParamList = value;
                OnPropertyChanged(nameof(EndFaceDressingParamList));
            }
        }

        /// <summary>
        /// 选择的参数
        /// </summary>
        public EndFaceDressingParameterItem SelectedParam
        {
            get => _selectedParam;
            set
            {
                _selectedParam = value;
                OnPropertyChanged(nameof(SelectedParam));
            }
        }

        /// <summary>
        /// 拷贝的ID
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

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public EndFaceRepairListViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 注入触发事件
        /// </summary>
        public void ParametersInjected()
        {
            CurrentContent = EndFaceRepairListUCVM;
        }

        /// <summary>
        /// 拷贝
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

            CurrentContent = EndFaceRepairCopyUCVM;
            CopyID = string.Empty;
        }

        /// <summary>
        /// 删除程式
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

            CurrentContent = EndFaceRepairDeleteUCVM;
        }

        /// <summary>
        /// 跳转端面修正详情页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ConfirmCmd(object sender, RoutedEventArgs e)
        {
            if (CurrentContent is EndFaceRepairCopyUCViewModel)
            {
                if (CopyData())
                {
                    LogService.LogShowString("拷贝成功！");
                    CurrentContent = EndFaceRepairListUCVM;
                }
            }
            else if (CurrentContent is EndFaceRepairDeleteUCViewModel)
            {
                if (DeleteData())
                {
                    LogService.LogShowString("删除成功！");
                    CurrentContent = EndFaceRepairListUCVM;
                }
            }
            else
            {
                _sdcParameter.EndFaceDressingParameter.Item.BladeModeSelectedID = SelectedParam.ID;
                _sdcParameter.EndFaceDressingParameter.Write();
                RouterHelper.Jump(RouterHelper.EndFace, SelectedParam.ID);
            }
        }

        #region 页面跳转

        /// <summary>
        /// 返回事件
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            if (CurrentContent is EndFaceRepairCopyUCViewModel || CurrentContent is EndFaceRepairDeleteUCViewModel)
            {
                CurrentContent = EndFaceRepairListUCVM;
            }
            else
            {
                RouterHelper.Jump(RouterHelper.ProjectMaintHome);
            }
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            EndFaceDressingParamList = _sdcParameter.EndFaceDressingParameter.Item.Clone() as EndFaceDressingParameterItemList;
            SelectedParam = EndFaceDressingParamList.Items.FirstOrDefault(s => s.ID == EndFaceDressingParamList.BladeModeSelectedID);
            RouterHelper.FootVM.NoShowToolBox();
        }

        /// <summary>
        /// 拷贝数据
        /// </summary>
        /// <returns>是否拷贝成功</returns>
        private bool CopyData()
        {
            try
            {
                if (string.IsNullOrEmpty(CopyID.Trim()))
                {
                    LogService.LogShowString("程式ID不可为空！");
                    return false;
                }

                if (_sdcParameter.EndFaceDressingParameter.Item.Items.FirstOrDefault(s => s.ID.ToString() == CopyID.Trim()) != null)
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

                var oldParam = EndFaceDressingParamList.Items.FirstOrDefault(s => s.ID == SelectedParam.ID);
                EndFaceDressingParameterItem newParam = new EndFaceDressingParameterItem();
                newParam = oldParam.Clone() as EndFaceDressingParameterItem;
                newParam.ID = CopyID.Trim();
                EndFaceDressingParamList.Items.Add(newParam);
                var order = new EndFaceDressingParameterItemList();
                order.BladeModeSelectedID = EndFaceDressingParamList.BladeModeSelectedID;
                foreach (var item in EndFaceDressingParamList.Items.OrderBy(s => s.ID))
                {
                    order.Items.Add(item);
                }
                _sdcParameter.EndFaceDressingParameter.Item = order.Clone() as EndFaceDressingParameterItemList;
                _sdcParameter.EndFaceDressingParameter.Write();
                EndFaceDressingParamList = _sdcParameter.EndFaceDressingParameter.Item.Clone() as EndFaceDressingParameterItemList;
                SelectedParam = EndFaceDressingParamList.Items.FirstOrDefault(s => s.ID == EndFaceDressingParamList.BladeModeSelectedID);

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <returns>是否删除成功</returns>
        private bool DeleteData()
        {
            try
            {
                if (SelectedParam.ID == EndFaceDressingParamList.BladeModeSelectedID)
                {
                    LogService.LogShowString("当前应用的端面修整程式无法删除！");
                    return false;
                }

                if (EndFaceDressingParamList.Items.Count() == 1)
                {
                    LogService.LogShowString("端面修整列表至少保留一个程式！");
                    return false;
                }

                var param = EndFaceDressingParamList.Items.FirstOrDefault(s => s.ID == SelectedParam.ID);
                EndFaceDressingParamList.Items.Remove(param);
                _sdcParameter.EndFaceDressingParameter.Item = EndFaceDressingParamList.Clone() as EndFaceDressingParameterItemList;
                _sdcParameter.EndFaceDressingParameter.Write();
                SelectedParam = EndFaceDressingParamList.Items.FirstOrDefault(s => s.ID == EndFaceDressingParamList.BladeModeSelectedID);

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
