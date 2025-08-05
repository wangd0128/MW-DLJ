using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.WarmUp;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter.System.ExtendFunction;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ParameterSetting.ViewModel
{
    /// <summary>
    /// 用户设定2VM
    /// </summary>
    public class UserSetting2ViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "UserSetting2";

        private SDCParameter _sdcParameter;

        private AdhesiveFilmParameter _adhesiveFilmParameter;

        /// <summary>
        /// 胶膜校准参数
        /// </summary>
        public AdhesiveFilmParameter AdhesiveFilmParameter
        {
            get => _adhesiveFilmParameter;
            set
            {
                _adhesiveFilmParameter = value;
                OnPropertyChanged(nameof(AdhesiveFilmParameter));
            }
        }

        private WarmItem _warmParameter;

        private HydratingItem _hydratingItem;

        /// <summary>
        /// 暖机参数
        /// </summary>
        public WarmItem WarmParameter
        {
            get => _warmParameter;
            set
            {
                _warmParameter = value;
                OnPropertyChanged(nameof(WarmParameter));
            }
        }

        /// <summary>
        /// 保湿参数
        /// </summary>
        public HydratingItem HydratingParameter
        {
            get => _hydratingItem;
            set
            {
                _hydratingItem = value;
                OnPropertyChanged(nameof(HydratingParameter));
            }
        }

        private IndexCheckParameter _indexCheckParameter;

        /// <summary>
        /// index检查参数
        /// </summary>
        public IndexCheckParameter IndexCheckParameter
        {
            get => _indexCheckParameter;
            set
            {
                _indexCheckParameter = value;
                OnPropertyChanged(nameof(IndexCheckParameter));
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public UserSetting2ViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            AdhesiveFilmParameter = _sdcParameter.ExtendFunctionParameter.AdhesiveFilmItem.Clone() as AdhesiveFilmParameter;
            WarmParameter = _sdcParameter.WarmParameter.Item.Clone() as WarmItem;
            HydratingParameter = _sdcParameter.HydratingParameter.Item.Clone() as HydratingItem;
            IndexCheckParameter = _sdcParameter.ExtendFunctionParameter.IndexCheckItem.Clone() as IndexCheckParameter;
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            _sdcParameter.ExtendFunctionParameter.AdhesiveFilmItem.UpdatePartParameter(AdhesiveFilmParameter);
            _sdcParameter.WarmParameter.Item.UpdatePartParameter(WarmParameter);
            _sdcParameter.ExtendFunctionParameter.IndexCheckItem.UpdatePartParameter(IndexCheckParameter);

            _sdcParameter.ExtendFunctionParameter.AdhesiveFilmItem = AdhesiveFilmParameter.Clone() as AdhesiveFilmParameter;
            _sdcParameter.WarmParameter.Item = WarmParameter.Clone() as WarmItem;
            _sdcParameter.HydratingParameter.Item = HydratingParameter.Clone() as HydratingItem;
            _sdcParameter.ExtendFunctionParameter.IndexCheckItem = IndexCheckParameter.Clone() as IndexCheckParameter;
            _sdcParameter.ExtendFunctionParameter.WriteAndCimReport();
            _sdcParameter.WarmParameter.WriteAndCimReport();
            _sdcParameter.HydratingParameter.WriteAndCimReport();

            LogService.LogInfoProcess($"DMW,用户参数设定2,OK");
            LogService.LogShowString("参数保存成功!");
        }

        /// <summary>
        /// 跳转到参数1页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Param1Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.UserSetting);
        }

        /// <summary>
        /// 跳转到参数3页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Param3Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.UserSetting3);
        }

        /// <summary>
        /// 执行暖机
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void WarmUpCmd(object sender, RoutedEventArgs e)
        {
            WarmUpAction warmUpAction = IoC.Get<WarmUpAction>();
            warmUpAction.Do();
        }

        /// <summary>
        /// 返回参数设定主页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ParamMaintHome);
        }
    }
}
