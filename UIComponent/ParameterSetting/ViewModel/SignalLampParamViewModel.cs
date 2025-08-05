using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ParameterSetting.ViewModel
{
    public class SignalLampParamViewModel : Screen, IPage
    {
        private IParamList _paramList;
        private SDCParameter _sdcParameter;

        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "SignalLampParam";

        private StatusIndicatorItem _parameter;

        /// <summary>
        /// 暖机参数
        /// </summary>
        public StatusIndicatorItem Parameter
        {
            get => _parameter;
            set
            {
                _parameter = value;
                OnPropertyChanged(nameof(Parameter));
            }
        }

        public SignalLampParamViewModel()
        {
            _paramList = IoC.Get<IParameterManager>() as IParamList;
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        protected override void OnViewLoaded()
        {
            Parameter = _sdcParameter.StatusIndicatorParameter.Item.Clone() as StatusIndicatorItem;
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData()
        {
            _sdcParameter.StatusIndicatorParameter.Item.UpdatePartParameter(Parameter);

            _sdcParameter.StatusIndicatorParameter.Item = Parameter.Clone() as StatusIndicatorItem;
            _sdcParameter.StatusIndicatorParameter.Write();

            LogService.LogInfoProcess($"DMW,信号灯参数维护,OK");
        }


        /// <summary>
        /// 动作角度参数
        /// </summary>
        public void ActionAngleParamCmd()
        {
            RouterHelper.Jump(RouterHelper.ActionAngleParam);
        }

        /// <summary>
        /// 供水参数
        /// </summary>
        public void WaterTechniqueParamCmd()
        {
            RouterHelper.Jump(RouterHelper.WaterParam);
        }

        /// <summary>
        /// 选配功能
        /// </summary>
        public void OptionalFunctionCmd()
        {
            RouterHelper.Jump(RouterHelper.OptionalFunction);
        }

        /// <summary>
        /// 返回功能选择
        /// </summary>
        public void Goback()
        {
            RouterHelper.Jump(RouterHelper.FunctionSelect);
        }

        /// <summary>
        /// 清洗参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GeneralCleaningParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.GeneralCleanParam);
        }
    }
}
