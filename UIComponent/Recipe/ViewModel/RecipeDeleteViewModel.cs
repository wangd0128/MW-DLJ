using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.UIControl.ViewModel;
using MwFramework.ManagerService;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.UIComponent.Recipe.View;
using Stylet;
using System;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Windows;
using System.Xml.Linq;

namespace MXSDC2023.UIComponent.Recipe.ViewModel
{
    /// <summary>
    /// 配方删除VM
    /// </summary>
    public class RecipeDeleteViewModel : Screen, IPage
    {
        #region Fields

        private IParamList _parameter;

        /// <summary>
        /// 删除的配方
        /// </summary>
        private RecipeItem _deleteRecipe;

        private RecipeInfoItem _recipeInfo;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "RecipeDelete";

        /// <summary>
        /// 删除的配方信息
        /// </summary>
        public RecipeInfoItem RecipeInfo
        {
            get
            {
                return _recipeInfo;
            }

            set
            {
                _recipeInfo = value;
                OnPropertyChanged(nameof(RecipeInfo));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public RecipeDeleteViewModel()
        {
            _parameter = IoC.Get<IParameterManager>() as IParamList;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            _deleteRecipe = args[0] as RecipeItem;
        }

        protected override void OnViewLoaded()
        {
            var dir = Path.Combine(GlobalPathHelper.G_RecipeConfigurePath, _deleteRecipe.ParentPath);
            RecipeInfo = IoC.Get<IRecipeService>().GetRecipeParametersByPPID(_deleteRecipe.PPID).FirstOrDefault(s => s.GetType() == typeof(RecipeInfoItem)) as RecipeInfoItem;
            RecipeInfo.RecipePath = _deleteRecipe.ParentPath;
            RecipeInfo.RecipePPID = _deleteRecipe.PPID;

            base.OnViewLoaded();
        }

        /// <summary>
        /// 确认删除
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">参数</param>
        public void ConfirmDelete(object sender, RoutedEventArgs e)
        {
            if (_deleteRecipe.PPID == "Default")
            {
                LogService.LogShowString("默认配方无法删除！");
                RouterHelper.Jump(RouterHelper.RecipeList);
                return;
            }

            IoC.Get<IRecipeService>().DeleteRecipe(_deleteRecipe.PPID);
            RouterHelper.Jump(RouterHelper.RecipeList);
        }

        public void CutMethodSelectionChanged(object sender, EventArgs e)
        {
            //空方法，切勿删除，否则在删除程式时会导致程序崩溃
            return;
        }

        #region 页面跳转

        /// <summary>
        /// 返回配方列表页
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.RecipeList);
        }

        #endregion
        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion

    }
}
