using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.Recipe;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Collections.ObjectModel;

namespace MXSDC2023.UIComponent.Recipe.ViewModel
{
    /// <summary>
    /// 多段磨刀参数界面
    /// </summary>
    public class MultiAutoDressViewModel : RecipeTabModelBase<RecipeInfoItem>, IPage
    {
        #region Properties

        /// <summary>
        /// 界面名
        /// </summary>
        public string Name { get; set; } = "MuliSegAutoDressView";

        private ObservableCollection<AutoDressSectionItem> _sub_CTSectionsCutting = new ObservableCollection<AutoDressSectionItem>();

        /// <summary>
        /// 切割中磨刀多段切割参数
        /// </summary>
        public ObservableCollection<AutoDressSectionItem> Sub_CTSectionsCutting
        {
            get { return this._sub_CTSectionsCutting; }
            set
            {
                _sub_CTSectionsCutting = value;
                RaisePropertyChanged(nameof(Sub_CTSectionsCutting));
            }
        }

        private ObservableCollection<AutoDressSectionItem> _sub_CTSectionsReplace = new ObservableCollection<AutoDressSectionItem>();

        /// <summary>
        ///  换刀后磨刀多段切割参数
        /// </summary>
        public ObservableCollection<AutoDressSectionItem> Sub_CTSectionsReplace
        {
            get { return this._sub_CTSectionsReplace; }
            set
            {
                _sub_CTSectionsReplace = value;
                RaisePropertyChanged(nameof(Sub_CTSectionsReplace));
            }
        }


        private bool _isZ1 = true;

        /// <summary>
        /// 是否为Z1
        /// </summary>
        public bool IsZ1
        {
            get { return this._isZ1; }
            set
            {
                _isZ1 = value;
                RaisePropertyChanged(nameof(IsZ1));
            }
        }

        #endregion

        #region Fields

        private IParamList _parameter;

        #endregion

        #region Initialize function

        public MultiAutoDressViewModel(IParameterManager paraManager)
        {
            _parameter = paraManager as IParamList;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 返回切割参数2界面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.RecipeInfo2);
        }

        /// <summary>
        /// 显示Z1参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void CheckParamZ1Cmd()
        {
            Sub_CTSectionsCutting = Parameter.Sub_CTSectionsCutting_Z1;
            Sub_CTSectionsReplace = Parameter.Sub_CTSectionsReplace_Z1;

            IsZ1 = true;
        }

        /// <summary>
        /// 显示Z2参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void CheckParamZ2Cmd()
        {
            Sub_CTSectionsCutting = Parameter.Sub_CTSectionsCutting_Z2;
            Sub_CTSectionsReplace = Parameter.Sub_CTSectionsReplace_Z2;

            IsZ1 = false;
        }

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

        #endregion

        #region Private Function

        protected override void OnViewLoaded()
        {
            base.OnViewLoaded();
        }

        public void BeforePush(params object[] args)
        {
            Parameter = _parameter.GetRecipeOpenParameter<RecipeInfoItem>().Parameter as RecipeInfoItem;

            Sub_CTSectionsCutting = Parameter.Sub_CTSectionsCutting_Z1;
            Sub_CTSectionsReplace = Parameter.Sub_CTSectionsReplace_Z1;

            IsZ1 = true;
        }

        #endregion
    }
}
