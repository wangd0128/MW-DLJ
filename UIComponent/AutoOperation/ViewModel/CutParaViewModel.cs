using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.Recipe;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.AutoOperation.ViewModel
{
    /// <summary>
    /// 切割参数VM
    /// </summary>
    public class CutParaViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "CutParaView";

        /// <summary>
        /// 切割参数
        /// </summary>
        public RecipeInfoItem RecipeInfoItem
        {
            get => _recipeInfoItem;
            set
            {
                if (_recipeInfoItem != value)
                {
                    _recipeInfoItem = value;
                    OnPropertyChanged(nameof(RecipeInfoItem));
                }
            }
        }

        private RecipeInfoItem _recipeInfoItem;

        public CutParaViewModel()
        {
        }

        /// <summary>
        /// 进入配方参数界面查看详情
        /// </summary>
        public void EnterRecipe()
        {

        }

        /// <summary>
        /// 退回上一层界面
        /// </summary>
        public void Goback()
        {
            RouterHelper.GoBack();
        }

        /// <summary>
        /// 页面加载完成
        /// </summary>
        protected override void OnViewLoaded()
        {
            RecipeInfoItem = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;

            base.OnViewLoaded();
        }
    }
}
