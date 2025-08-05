using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ParameterSetting.ViewModel
{
    public class PreCutListViewModel : Screen, IPage, IInjectionAware
    {
        #region Fields

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "PreCutList";

        private SDCManager _sdcManager;
        private SDCParameter _sdcParameter;
        private IParamList _paramList;
        private PreCutParameter _preCutParameter = new PreCutParameter();
        private PreCutParamItem _selectedParam;
        private IPage _currentContent;
        private string _copyID;
        private Visibility _isSubPage;

        #endregion

        #region Porpertys

        /// <summary>
        /// 预切割程序集合
        /// </summary>
        public PreCutParameter PreCutParameter
        {
            get => _preCutParameter;
            set
            {
                _preCutParameter = value;
                OnPropertyChanged(nameof(PreCutParameter));
            }
        }

        /// <summary>
        /// 预切割程序
        /// </summary>
        public PreCutParamItem SelectedParam
        {
            get => _selectedParam;
            set
            {
                _selectedParam = value;
                OnPropertyChanged(nameof(SelectedParam));
            }
        }

        [Inject]
        public PreCutListUCViewModel PreCutListUCVM { get; set; }

        [Inject]
        public PreCutCopyUCViewModel PreCutCopyUCVM { get; set; }

        [Inject]
        public PreCutDeleteUCViewModel PreCutDeleteUCVM { get; set; }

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
        /// Copy ID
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
        /// 页面显示绑定属性，拷贝页面时，隐藏拷贝和删除按钮
        /// </summary>
        public Visibility IsSubPage
        {
            get => _isSubPage;
            set
            {
                _isSubPage = value;
                OnPropertyChanged(nameof(IsSubPage));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public PreCutListViewModel()
        {
            _sdcManager = SDCManager.Instance;
            _paramList = IoC.Get<IParameterManager>() as IParamList;
            _sdcParameter = _sdcManager.ParamterManager.Parameter;
            _paramList = IoC.Get<IParameterManager>() as IParamList;
        }

        #endregion

        #region Public Function

        public void ParametersInjected()
        {
            CurrentContent = PreCutListUCVM;
            IsSubPage = Visibility.Collapsed;
        }

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                PreCutParameter = _sdcParameter.PreCutParameter;
                //SelectedParam = PreCutParameter.PreCutParamList.FirstOrDefault(s => s.Id == _paramList.GetRecipeParameter<RecipeInfoItem>().PreCutParam);
                IsSubPage = Visibility.Collapsed;
                RouterHelper.FootVM.NoShowToolBox();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }

            base.OnViewLoaded();
        }

        /// <summary>
        /// 拷贝按钮
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void CopyBtn(object sender, RoutedEventArgs e)
        {
            if (SelectedParam == null)
            {
                LogService.LogShowString("当前未选中拷贝对象，请选中后重试。");
                return;
            }

            CurrentContent = PreCutCopyUCVM;
            IsSubPage = Visibility.Visible;
        }

        /// <summary>
        /// 删除按钮
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void DeleteBtn(object sender, RoutedEventArgs e)
        {
            if (SelectedParam == null)
            {
                LogService.LogShowString("当前未选中删除对象，请选中后重试。");
                return;
            }

            CurrentContent = PreCutDeleteUCVM;
            IsSubPage = Visibility.Visible;
        }

        /// <summary>
        /// 进入预切割程式详情页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ConfirmCmd(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CurrentContent is PreCutCopyUCViewModel)
                {
                    if (string.IsNullOrEmpty(CopyID) || string.IsNullOrEmpty(CopyID.Trim()))
                    {
                        LogService.LogShowString("程式No.不可为空！");
                        return;
                    }

                    if (PreCutParameter.PreCutParamList.FirstOrDefault(s => s.Id == CopyID.Trim()) != null)
                    {
                        LogService.LogShowString("程式No.不可重复！");
                        return;
                    }

                    Regex regex = new Regex("^[0-9A-Za-z]$");
                    if (!regex.IsMatch(CopyID.Trim()))
                    {
                        LogService.LogShowString("程式No.存在不合法字符！");
                        return;
                    }

                    var oldParam = PreCutParameter.PreCutParamList.FirstOrDefault(s => s.Id == SelectedParam.Id);
                    _sdcManager.PreCutManager.CopyPreCutProgram(oldParam.Id, CopyID.Trim());
                    LogService.LogShowString("拷贝成功！");
                    CurrentContent = PreCutListUCVM;
                    IsSubPage = Visibility.Collapsed;
                }
                else if (CurrentContent is PreCutDeleteUCViewModel)
                {
                    var result = _sdcManager.PreCutManager.RemovePreCutProgram(SelectedParam.Id, SelectedParam.Name);
                    if (result)
                    {
                        SelectedParam = PreCutParameter.PreCutParamList.FirstOrDefault(s => s.Id == _paramList.GetRecipeParameter<RecipeInfoItem>().PreCutParam);
                        if (SelectedParam == null)
                        {
                            SelectedParam = PreCutParameter.PreCutParamList[0];
                        }
                        LogService.LogShowString("删除成功！");
                        CurrentContent = PreCutListUCVM;
                        IsSubPage = Visibility.Collapsed;
                    }
                }
                else
                {
                    if (SelectedParam == null)
                    {
                        LogService.LogShowString("请选择预切割程式！");
                        return;
                    }

                    RouterHelper.Jump(RouterHelper.PreCutParam, RouterHelper.PreCutList, SelectedParam.Id);
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 返回参数维护首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            if (CurrentContent is PreCutListUCViewModel)
            {
                RouterHelper.Jump(RouterHelper.ParamMaintHome);
            }
            else
            {
                CurrentContent = PreCutListUCVM;
                IsSubPage = Visibility.Collapsed;
            }
        }

        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion

    }
}
