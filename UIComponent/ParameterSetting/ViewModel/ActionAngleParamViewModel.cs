using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device.Drivers;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using MXSDC2023.BLL.DeviceOperator;
using MwFramework.Controls.UIControl.Axis;
using MXSDC2023.Common;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using StyletIoC;
using MwFramework.Controls.PatternTemplate.View;
using MXSDC2023.BLL.Cim;

namespace MXSDC2023.UIComponent.ParameterSetting.ViewModel
{
    /// <summary>
    /// 动作角度参数VM
    /// </summary>
    public class ActionAngleParamViewModel : Screen, IPage
    {
        #region Fields

        private IParamList _paramList;
        private ParameterManager _parameterManager;
        private UserDefineParameterItem _userDefineParam;
        private DeviceManager _deviceManager;
        private TeachParameter _teachParameter;
        private bool _pageEnable = true;

        #endregion

        #region Porpertys

        /// <summary>
        /// 动作角度参数
        /// </summary>
        public string Name { get; set; } = "ActionAngleParam";

        /// <summary>
        /// 用户设定参数缓存
        /// </summary>
        public UserDefineParameterItem UserDefineParam
        {
            get => _userDefineParam;
            set
            {
                _userDefineParam = value;
                OnPropertyChanged(nameof(UserDefineParam));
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


        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public ActionAngleParamViewModel()
        {
            this._paramList = IoC.Get<IParameterManager>() as IParamList;
            this._deviceManager = SDCManager.Instance.DeviceManager;
            this._parameterManager = SDCManager.Instance.ParamterManager;
            this._teachParameter = this._paramList.GetParameter<TeachParameter>();
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 加载页面
        /// </summary>
        protected override void OnViewLoaded()
        {
            UserDefineParam = _parameterManager.Parameter.UserDefine.Item.Clone() as UserDefineParameterItem;
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public async void SaveData(object sender, RoutedEventArgs e)
        {
            try
            {
                PageEnable = false;
                LogService.LogShowString("参数保存中，请勿操作！");

                await TaskHelper.TaskRunWithoutToken("ActionAngleParam_SaveData", () =>
                {
                    _parameterManager.Parameter.UserDefine.Item.UpdatePartParameter(UserDefineParam);
                    _parameterManager.Parameter.UserDefine.Item = UserDefineParam.Clone() as UserDefineParameterItem;
                    _parameterManager.UpLoadToPLC(_parameterManager.Parameter.UserDefine.Item);

                    LogService.LogInfoProcess($"DMW,动作角度参数维护,OK");

                    _parameterManager.Parameter.UserDefine.WriteAndCimReport();
                    ChangePOSpeedSetting();
                });

                LogService.LogShowString("动作角度参数保存成功");
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                PageEnable = true;
            }
        }

        #region 页面跳转

        /// <summary>
        /// 跳转信号灯参数页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SignalLampParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.LampParam);
        }

        /// <summary>
        /// 跳转供水参数页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void WaterTechniqueParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.WaterParam);
        }

        /// <summary>
        /// 跳转选配功能页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void OptionalFunctionCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.OptionalFunction);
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
        /// 返回功能选择首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.FunctionSelect);
        }

        #endregion

        #endregion

        #region Private Function

        private void ChangePOSpeedSetting()
        {
            if (!Convert.ToBoolean(ConfigurationManager.AppSettings["Demo"]))
            {
                _deviceManager.GetAxisByName(AxisName.Axis_X).PO.GetCardSettingPO().HighJogPara.Velocity = UserDefineParam.XAxisSpeed;
                _deviceManager.GetAxisByName(AxisName.Axis_X).PO.GetCardSettingPO().MidJogPara.Velocity = UserDefineParam.XAxisSpeed / 2.0;
                _deviceManager.GetAxisByName(AxisName.Axis_X).PO.GetCardSettingPO().LowJogPara.Velocity = UserDefineParam.XAxisSpeed / 10.0;
                _deviceManager.GetAxisByName(AxisName.Axis_Y_1).PO.GetCardSettingPO().HighJogPara.Velocity = UserDefineParam.YAxisSpeed;
                _deviceManager.GetAxisByName(AxisName.Axis_Y_1).PO.GetCardSettingPO().MidJogPara.Velocity = UserDefineParam.YAxisSpeed / 2.0;
                _deviceManager.GetAxisByName(AxisName.Axis_Y_1).PO.GetCardSettingPO().LowJogPara.Velocity = UserDefineParam.YAxisSpeed / 10.0;
                _deviceManager.GetAxisByName(AxisName.Axis_Theta).PO.GetCardSettingPO().HighJogPara.Velocity = UserDefineParam.ThetaAxisSpeed;
                _deviceManager.GetAxisByName(AxisName.Axis_Theta).PO.GetCardSettingPO().MidJogPara.Velocity = UserDefineParam.ThetaAxisSpeed / 2.0;
                _deviceManager.GetAxisByName(AxisName.Axis_Theta).PO.GetCardSettingPO().LowJogPara.Velocity = UserDefineParam.ThetaAxisSpeed / 10.0;

                var list = new List<AxisName>(Enum.GetValues(typeof(AxisName)).Cast<AxisName>());
                var axisList = list.Select(r => _deviceManager.GetAxisByName(r).PO.GetCardSettingPO()).ToList<PersistenceObject>();

                var path = Path.Combine(PathHelper.G_MotionConfigurePath, "AxisMoveParaPO.xml");
                SerializeUnit<List<PersistenceObject>>.Save_Base(ModelTypeNames.Types.Union(ModelTypeNames.SettingTypes).ToArray(), axisList, path);
            }

            this._teachParameter.LowSpeedTime = UserDefineParam.LowSpeedTime;
            this._teachParameter.HightSpeedTime = UserDefineParam.HightSpeedTime;
            this._teachParameter.UpdateCopy(this._teachParameter);
            this._teachParameter.Write();
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
