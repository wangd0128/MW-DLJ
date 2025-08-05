using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device.Communications;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter.System.BladeAbout;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ParameterSetting.ViewModel
{
    public class FunctionSelectionViewModel : Screen, IPage
    {

        private ParameterManager _parameterManager;

        private FunctionSelectParameterItem _parameter;

        private SDCManager _sdcManager;
        private bool _pageEnable = true;

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "FunctionSelection";

        /// <summary>
        /// 参数
        /// </summary>
        public FunctionSelectParameterItem Parameter
        {
            get => _parameter;
            set
            {
                _parameter = value;
                NotifyOfPropertyChange(nameof(Parameter));
            }
        }

        /// <summary>
        /// 页面显示
        /// </summary>
        public bool PageEnable
        {
            get => _pageEnable;
            set
            {
                _pageEnable = value;
                OnPropertyChanged(nameof(PageEnable));
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public FunctionSelectionViewModel()
        {
            _parameterManager = SDCManager.Instance.ParamterManager;
            _sdcManager = SDCManager.Instance;
        }

        /// <summary>
        /// 页面装载
        /// </summary>
        protected override void OnViewLoaded()
        {
            Parameter = _parameterManager.Parameter.FunctionSelectParameter.Item.Clone() as FunctionSelectParameterItem;

            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public async void SaveData(object sender, RoutedEventArgs e)
        {
            try
            {
                PageEnable = false;
                LogService.LogShowString("参数保存中，请勿操作！");

                //NCS无法关闭
                Parameter.NCSIsWork = true;

                _parameterManager.Parameter.FunctionSelectParameter.Item.UpdatePartParameter(Parameter);

                LogService.LogInfoProcess($"DMW,功能选择,OK");

                _parameterManager.Parameter.FunctionSelectParameter.Item = Parameter.Clone() as FunctionSelectParameterItem;
                _parameterManager.Parameter.FunctionSelectParameter.WriteAndCimReport();

                await TaskHelper.TaskRunWithoutToken("FunctionSelection_SaveData", () =>
                {
                    SDCManager.Instance.ParamterManager.UpLoadToPLC(_parameterManager.Parameter.FunctionSelectParameter.Item);
                });

                _sdcManager.DeviceManager.StartLightRead(_parameterManager.Parameter.FunctionSelectParameter.Item.Z1BBDIsWork,
      _parameterManager.Parameter.FunctionSelectParameter.Item.Z2BBDIsWork);

                if (!Parameter.AlignAutoFocus)
                {
                    IoC.Get<SemiMotion>().SetAutoFocusThicknessOffset(0);
                }

                LogService.LogShowString("参数保存成功");
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                PageEnable = true;
            }
        }

        #region 页面跳转

        /// <summary>
        /// 动作角度参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ActionAngleParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ActionAngleParam);
        }

        /// <summary>
        /// 信号灯参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SignalLampParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.LampParam);
        }

        /// <summary>
        /// 供水参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void WaterTechniqueParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.WaterParam);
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

        /// <summary>
        /// 选配功能
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void OptionalFunctionCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.OptionalFunction);
        }

        /// <summary>
        /// 返回参数维护页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ParamMaintHome);
        }

        #endregion

    }
}
