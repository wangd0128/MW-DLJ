using System.Collections.ObjectModel;
using System.Linq;
using Maxwell.SemiFramework.UIComponent.AlignRecipe.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.UIControl;
using MwFramework.Controls.UIControl.ViewModel;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using Stylet;

namespace MXSDC2023.UIComponent.Recipe.ViewModel
{
    /// <summary>
    /// 配方列表VM
    /// </summary>
    public class RecipeViewModel : Screen, IPage
    {
        #region Fields

        private string _sourcePageName;
        private RecipeFileService _recipeService;
        private IParamList _paramList;
        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "Recipe";

        /// <summary>
        /// 配方服务
        /// </summary>
        public RecipeFileService RecipeService
        {
            get => _recipeService;
            set
            {
                _recipeService = value;
                OnPropertyChanged("RecipeService");
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>s
        public RecipeViewModel()
        {
            RecipeService = IoC.Get<IRecipeService>() as RecipeFileService;

            RecipeService.ExitRecipeViewHandler += ExitRecipePage;
            RecipeService.EnterRecipeInfoViewHandler += EnterRecipeInfoPage;
            RecipeService.ToRecipeDeleteViewHandler += RecipeDeletePage;
            RecipeService.IsApplyFunc = true;
            RecipeService.ApplyRecipeFinishedHandler += RecipeApplyEnd;
            _paramList = IoC.Get<IParameterManager>() as IParamList;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            if (args != null && args.Length > 0)
            {
                if (args.Count() > 0 && args[0] != null)
                {
                    _sourcePageName = args[0].ToString();
                    // direct进入
                    RecipeService.IsDirectEnter = args.Length > 1 && args[1] is bool boolValue ? boolValue : false;
                }
            }
        }

        #endregion

        #region Private Function

        protected override void OnViewLoaded()
        {
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        #region 页面跳转

        /// <summary>
        /// 退出配方页面
        /// </summary>
        private void ExitRecipePage()
        {
            if (!string.IsNullOrEmpty(_sourcePageName))
            {
                // 打开配方改为应用配方
                RecipeService.OpenRecipe(_paramList.GetParameter<Recipes>().CurrentRecipeName);
                RouterHelper.Jump(_sourcePageName);
                IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.None));
            }
        }

        /// <summary>
        /// 进入配方详情页
        /// </summary>
        private void EnterRecipeInfoPage()
        {
            RouterHelper.PageNameJumpInRecipe = RouterHelper.GetSelectedPageName();
            RouterHelper.Jump(RouterHelper.RecipeInfo, RecipeService.SelecedRecipe, RouterHelper.RecipeList, RecipeService.IsDirectEnter);
            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.RecipeInfo));
        }

        /// <summary>
        /// 进入配方删除页面
        /// </summary>
        private void RecipeDeletePage()
        {
            RouterHelper.Jump(RouterHelper.RecipeDelete, RecipeService.SelecedRecipe);
        }

        /// <summary>
        /// 配方应用成功后跳转到首页
        /// </summary>
        /// <param name="flag">判断条件</param>
        private void RecipeApplyEnd()
        {
            CimReport.Instance.SVIDRecipeReport();
            RouterHelper.Jump(RouterHelper.Home);
            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.None));
        }

        #endregion

        #endregion

        #region Destruct Function

        #endregion

    }

    /// <summary>
    /// 配方组件
    /// </summary>
    public class RecipeComponet : IRecipeComponent
    {
        public void AfterSaveRecipeXml(string recipeName) { }

        public bool Apply(string recipeName)
        {
            SDCManager.Instance.CimService.ProcessProgramChange(recipeName);
            return true;
        }

        public void Copy(RecipeItem recipeItem, string newPath, string oldPath)
        {
            string newRecipeName = System.IO.Path.GetFileName(newPath);
            SDCManager.Instance.CimService.RecipeReoprt(newRecipeName);
            SDCManager.Instance.CimService.ProcessProgramCreated(newRecipeName);
        }

        public void Delete(string recipeName)
        {
            SDCManager.Instance.CimService.RecipeDelete(recipeName);
        }

        public void New(RecipeItem recipeItem) { }

        public void New(string recipeName, string comment) { }

        public void Open(string recipeName, bool isApply) { }

        public void Save(string recipeName) { }
    }
}
