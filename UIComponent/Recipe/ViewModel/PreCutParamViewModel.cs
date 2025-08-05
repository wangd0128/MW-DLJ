using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Linq;
using System.Windows;

namespace MXSDC2023.UIComponent.Recipe.ViewModel
{
    /// <summary>
    /// 预切参数VM
    /// </summary>
    public class PreCutParamViewModel : Screen, IPage
    {
        #region Fields

        private string _enterPage;

        private ParameterManager _parameterManager;

        private bool _isLength;

        /// <summary>
        /// 选择的预切割程式ID
        /// </summary>
        private string _selectedPreCutID;

  

        private PreCutParamItem _preCutParamItem;

      

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "PreCutParam";

        /// <summary>
        /// 是否是长度单位
        /// </summary>
        public bool IsLength
        {
            get => _isLength;
            set
            {
                _isLength = value;
                OnPropertyChanged(nameof(IsLength));
            }
        }

        /// <summary>
        /// 长度/行数控制按钮内容
        /// </summary>
        public string SwitchUnitBtnContent { get; set; } = "长度控制";

        /// <summary>
        /// 预切参数
        /// </summary>
        public PreCutParamItem PreCutParamItem
        {
            get => _preCutParamItem;
            set
            {
                _preCutParamItem = value;
                OnPropertyChanged(nameof(PreCutParamItem));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public PreCutParamViewModel()
        {
            _parameterManager = SDCManager.Instance.ParamterManager;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面进入触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            _enterPage = args[0].ToString();
            _selectedPreCutID = args[1].ToString();
        }

        /// <summary>
        /// 单位切换
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void UnitSwitch(object sender, RoutedEventArgs e)
        {
            this.PreCutParamItem.Unit = this.PreCutParamItem.Unit == PreCutUnitType.Length ? PreCutUnitType.Line : PreCutUnitType.Length;
            IsLength = this.PreCutParamItem.Unit == PreCutUnitType.Length;
        }

        /// <summary>
        /// 清零
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ClearData(object sender, RoutedEventArgs e)
        {
            var properties = PreCutParamItem.GetType().GetProperties();
            foreach (var item in properties)
            {
                if (this.PreCutParamItem.Unit == PreCutUnitType.Length)
                {
                    if (item.Name.Contains("PreCutSpeed") || item.Name.Contains("PreCutLength"))
                    {
                        item.SetValue(PreCutParamItem, 0);
                    }
                }
                else
                {
                    if (item.Name.Contains("PreCutSpeed") || item.Name.Contains("PreCutLines"))
                    {
                        item.SetValue(PreCutParamItem, 0);
                    }
                }
            }
        }

        /// <summary>
        /// 保存参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            var param = _parameterManager.Parameter.PreCutParameter.PreCutParamList.FirstOrDefault(s => s.Id == _selectedPreCutID);
            param.Copy(PreCutParamItem);
            _parameterManager.Parameter.PreCutParameter.Write();
           
            //更新程式应用预切割数据
            SDCManager.Instance.PreCutManager.ApplyPreCutPorcess(ParameterManager.Instance.Parameter.RecipeInfoItem.PreCutParam);
            ParameterManager.Instance.UpdateRecipe();


            SDCManager.Instance.ParamterManager.UpdateSystemParamter(_parameterManager.Parameter.PreCutParameter);

            //记录数据写入成功日志
            LogService.LogInfoProcess($"DMW,预切割,OK");
        }

        #region 页面跳转

        /// <summary>
        /// 返回上级页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Exit(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_enterPage))
            {
                RouterHelper.Jump(_enterPage);
            }
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 页面装载
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                PreCutParamItem = _parameterManager.Parameter.PreCutParameter.PreCutParamList.FirstOrDefault(s => s.Id == _selectedPreCutID).Clone() as PreCutParamItem;
                IsLength = this.PreCutParamItem.Unit == PreCutUnitType.Length;

                RouterHelper.FootVM.NoShowToolBox();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
