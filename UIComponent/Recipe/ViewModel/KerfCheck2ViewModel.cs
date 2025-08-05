using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Events;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.Recipe;
using Stylet;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.IO;
using System.Windows;

namespace MXSDC2023.UIComponent.Recipe.ViewModel
{
    /// <summary>
    /// 刀痕检测参数2VM
    /// </summary>
    public class KerfCheck2ViewModel : RecipeTabModelBase<KerfCheckDataItem>, IPage
    {
        #region Fields

        private IParamList _parameter;
        private double _oDiameterUI;

        #endregion

        #region Porpertys

        public List<int> SensitivityList { get; set; } = new List<int> { 0, 1, 2, 3, 4 };

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "KerfCheck2";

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
        public KerfCheck2ViewModel()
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
            SDCManager.Instance.ParamterManager.Parameter.KerfCheckItem.UpdatePartRecipeParameter(Parameter);

            SDCManager.Instance.ParamterManager.UpdateApplyRecipeParameter(Parameter);

            _parameter.Write(Parameter);
            ParameterManager.Instance.UpdateRecipe();

            Parameter = _parameter.GetRecipeOpenParameter<KerfCheckDataItem>().Parameter.Clone() as KerfCheckDataItem;

            //记录数据写入成功日志
            LogService.LogInfoProcess($"DMW,刀痕检测参数2,OK");
        }

        /// <summary>
        /// 创建初始化参数
        /// </summary>
        /// <returns>默认参数</returns>
        public override KerfCheckDataItem GetInstance()
        {
            KerfCheckDataItem recipeProgramInfo = new KerfCheckDataItem();
            return recipeProgramInfo;
        }

        #region 页面跳转

        /// <summary>
        /// 跳转到参数1页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ChooseParam1(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.KerfCheck);
        }

        /// <summary>
        /// 跳转到镭痕检测页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void LGKerfCheckCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.LGKerfCheck);
        }

        /// <summary>
        /// 返回配方信息首页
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
            Parameter = _parameter.GetRecipeOpenParameter<KerfCheckDataItem>().Parameter.Clone() as KerfCheckDataItem;
            ODiameterUI = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.ODiameter;
            RouterHelper.FootVM.NoShowToolBox();
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
