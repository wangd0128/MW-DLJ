using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Events;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System.IO;
using System.Windows;

namespace MXSDC2023.UIComponent.Recipe.ViewModel
{
    /// <summary>
    /// 刀痕检测VM
    /// </summary>
    public class KerfCheckViewModel : RecipeTabModelBase<KerfCheckDataItem>, IPage
    {
        #region Fields

        private IParamList _parameter;
        private ParamThresholdSettingItem _paramThresholdSettingItem = new ParamThresholdSettingItem();
        private double _oDiameterUI;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "KerfCheck";

        /// <summary>
        /// 传感器阈值参数下限
        /// </summary>
        public ParamThresholdSettingItem ParamThresholdSettingItem
        {
            get => this._paramThresholdSettingItem;
            set
            {
                this._paramThresholdSettingItem = value;
                RaisePropertyChanged(nameof(ParamThresholdSettingItem));
            }
        }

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
        public KerfCheckViewModel()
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

            _parameter.Write(Parameter);
            ParameterManager.Instance.UpdateRecipe();

            SDCManager.Instance.ParamterManager.UpdateApplyRecipeParameter(Parameter);

            Parameter = _parameter.GetRecipeOpenParameter<KerfCheckDataItem>().Parameter.Clone() as KerfCheckDataItem;

            //记录数据写入成功日志
            LogService.LogInfoProcess($"DMW,刀痕检测参数1,OK");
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
        /// 跳转到参数2页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ChooseParam2(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.KerfCheck2);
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
            ParamThresholdSettingItem = SDCManager.Instance.ParamterManager.Parameter.ParamThresholdSettingParam.Item.Clone() as ParamThresholdSettingItem;
            Parameter = _parameter.GetRecipeOpenParameter<KerfCheckDataItem>().Parameter.Clone() as KerfCheckDataItem;
            ODiameterUI = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.ODiameter;

            Parameter.MultiCheckIntervalCh1Max = ODiameterUI - Parameter.MultiCheckIntervalCh2 - Parameter.MultiCheckIntervalCh3 - Parameter.MultiCheckIntervalCh4;
            Parameter.MultiCheckIntervalCh2Max = ODiameterUI - Parameter.MultiCheckIntervalCh1 - Parameter.MultiCheckIntervalCh3 - Parameter.MultiCheckIntervalCh4;
            Parameter.MultiCheckIntervalCh3Max = ODiameterUI - Parameter.MultiCheckIntervalCh1 - Parameter.MultiCheckIntervalCh2 - Parameter.MultiCheckIntervalCh4;
            Parameter.MultiCheckIntervalCh4Max = ODiameterUI - Parameter.MultiCheckIntervalCh1 - Parameter.MultiCheckIntervalCh2 - Parameter.MultiCheckIntervalCh3;
            
            RouterHelper.FootVM.NoShowToolBox();
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
