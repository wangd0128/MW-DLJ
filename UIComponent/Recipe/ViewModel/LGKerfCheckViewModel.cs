using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.Recipe;
using System.Data.Common;
using System.IO;
using System.Windows;

namespace MXSDC2023.UIComponent.Recipe.ViewModel
{
    /// <summary>
    /// 镭痕检测VM
    /// </summary>
    public class LGKerfCheckViewModel : RecipeTabModelBase<LGKerfCheckItem>, IPage
    {
        #region Fields

        private IParamList _parameter;
        private double _oDiameterUI;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "LGKerfCheck";

        /// <summary>
        /// 晶圆直径
        /// </summary>
        public double ODiameterUI
        {
            get => _oDiameterUI;
            set
            {
                _oDiameterUI = value;
                RaisePropertyChanged(nameof(ODiameterUI));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public LGKerfCheckViewModel()
        {
            _parameter = IoC.Get<IParameterManager>() as IParamList;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            SDCManager.Instance.ParamterManager.Parameter.LGKerfCheckItem.UpdatePartRecipeParameter(Parameter);

            _parameter.Write(Parameter);
            ParameterManager.Instance.UpdateRecipe();

            SDCManager.Instance.ParamterManager.UpdateApplyRecipeParameter(Parameter);

            Parameter = _parameter.GetRecipeOpenParameter<LGKerfCheckItem>().Parameter.Clone() as LGKerfCheckItem;

            //记录数据写入成功日志
            LogService.LogInfoProcess($"DMW,镭痕检测,OK");
        }

        /// <summary>
        /// 创建初始化参数
        /// </summary>
        /// <returns>默认参数</returns>
        public override LGKerfCheckItem GetInstance()
        {
            LGKerfCheckItem recipeProgramInfo = new LGKerfCheckItem();
            return recipeProgramInfo;
        }

        #region 页面跳转

        /// <summary>
        /// 刀痕参数1
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void CheckParam1Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.KerfCheck);
        }

        /// <summary>
        /// 刀痕参数2
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void CheckParam2Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.KerfCheck2);
        }

        /// <summary>
        /// 返回到配方信息页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Exit(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.RecipeInfo);
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            Parameter = _parameter.GetRecipeOpenParameter<LGKerfCheckItem>().Parameter.Clone() as LGKerfCheckItem;
            ODiameterUI = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.ODiameter;
            RouterHelper.FootVM.NoShowToolBox();
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
