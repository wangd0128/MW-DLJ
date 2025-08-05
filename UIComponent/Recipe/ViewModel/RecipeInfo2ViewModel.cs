using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.UIControl.ViewModel;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using Stylet;
using System.Windows;

namespace MXSDC2023.UIComponent.Recipe.ViewModel
{
    /// <summary>
    /// 切割参数2VM
    /// </summary>
    public class RecipeInfo2ViewModel : RecipeTabModelBase<RecipeInfoItem>, IPage
    {
        #region Fields

        private IParamList _parameter;
        private IRecipeService _recipeService;
        private RecipeInfoItem _recipeInfo;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "RecipeInfo2";

        /// <summary>
        /// 参数服务
        /// </summary>
        public SDCParameter SDCParameter { get => SDCManager.Instance.ParamterManager.Parameter; }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public RecipeInfo2ViewModel()
        {
            _recipeService = IoC.Get<IRecipeService>();
            _parameter = IoC.Get<IParameterManager>() as IParamList;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 保存参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            _parameter.Write(Parameter);

            SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.UpdatePartRecipeParameter(Parameter);

            SDCManager.Instance.ParamterManager.UpdateApplyRecipeParameter(Parameter);

            ParameterManager.Instance.UpdateRecipe();

            LogService.LogInfoProcess($"DMW,切割参数2,OK");
        }

        /// <summary>
        /// 创建初始化参数
        /// </summary>
        /// <returns>默认参数</returns>
        public override RecipeInfoItem GetInstance()
        {
            RecipeInfoItem recipeProgramInfo = new RecipeInfoItem();
            return recipeProgramInfo;
        }

        #region 页面跳转

        /// <summary>
        /// 返回切割信息页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.RecipeInfo);
        }

        /// <summary>
        /// 跳转至多段自动磨刀界面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void JumpMuliSegAutoDressView()
        {
            RouterHelper.Jump(RouterHelper.MuliSegAutoDressView);
        }

        #endregion

        #endregion

        #region Private Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            Parameter = _parameter.GetRecipeOpenParameter<RecipeInfoItem>().Parameter as RecipeInfoItem;
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
