using MaxwellControl.Language;
using MaxwellControl.Tools;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System.BladeAbout;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 测高参数
    /// </summary>
    public class HeightMeasureParamViewModel : Screen, IPage
    {
        #region Fields

        /// <summary>
        /// 硬件对象
        /// </summary>
        private DeviceManager _deviceManager = null;

        private bool _pageEnable = true;
        private ParameterManager _parameterManager;
        private double _spinnerRevLimit;
        private double _nCSSetupVOltLimit;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "HeightMeasureParam";

        private SetupParameterItem _parameter = null;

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
        /// 参数
        /// </summary>
        public SetupParameterItem Parameter
        {
            get => _parameter;
            set
            {
                _parameter = value;
                NotifyOfPropertyChange(nameof(Parameter));
            }
        }

        /// <summary>
        /// 刀片管理
        /// </summary>
        public BladeManager BladeManager { get => SDCManager.Instance.BladeManager; }

        /// <summary>
        /// 参数辅助
        /// </summary>
        public ParameterHelper ParameterHelper { get; set; } = new ParameterHelper();

        /// <summary>
        /// 主轴转速下限值
        /// </summary>
        public double SpinnerRevLimit
        {
            get => _spinnerRevLimit;
            set
            {
                _spinnerRevLimit = value;
                NotifyOfPropertyChange(nameof(SpinnerRevLimit));
            }
        }

        /// <summary>
        /// 电压波动阈值
        /// </summary>
        public double NCSSetupVOltLimit
        {
            get => _nCSSetupVOltLimit;
            set
            {
                _nCSSetupVOltLimit = value;
                NotifyOfPropertyChange(nameof(NCSSetupVOltLimit));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public HeightMeasureParamViewModel()
        {
            _deviceManager = DeviceManager.Instance;
            _parameterManager = SDCManager.Instance.ParamterManager;
        }
        #endregion

        #region Public Function

        protected override void OnViewLoaded()
        {
            Parameter = _parameterManager.Parameter.BladeSetupParameter.SetupParameter.Clone() as SetupParameterItem;
            SpinnerRevLimit = _parameterManager.Parameter.EquipmentParameter.EquipmentInfoItem.SpinnerRevLimit;
            NCSSetupVOltLimit = _parameterManager.Parameter.EquipmentParameter.SetupPosParameter.NCSSetupVOltLimit;

            //界面加载时刷新测高部分数据
            Parameter.ContactThetaNow = SDCManager.Instance.DeviceManager.PLCControler.GetContactThetaNow();
            Parameter.ContactThetaCompletedTimes = SDCManager.Instance.DeviceManager.PLCControler.GetContactThetaCompletedTimes();

            SDCManager.Instance.DeviceManager.PLCControler.StatusChangeNotify -= PLCControler_StatusChangeNotify;
            SDCManager.Instance.DeviceManager.PLCControler.StatusChangeNotify += PLCControler_StatusChangeNotify;

            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 页面拆离
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void UnloadView(object sender, RoutedEventArgs e)
        {
            SDCManager.Instance.DeviceManager.PLCControler.StatusChangeNotify -= PLCControler_StatusChangeNotify;
        }

        /// <summary>
        /// Z1测高位置保存
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnZ1SetupParamSave(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MessageBox.Show("请确认是否进行了新刀片更换", button: MessageBoxButton.OKCancel) != MessageBoxResult.OK)
                {
                    return;
                }

                if (BladeManager.Z1BladeInfoItem.WearAmountTotal != 0 || BladeManager.Z1BladeInfoItem.CumulativeCutLength != 0)
                {
                    if (MessageBox.Show("检测到当前刀非新刀，请确认是否强制保存数据", button: MessageBoxButton.OKCancel) != MessageBoxResult.OK)
                    {
                        return;
                    }
                }

                _parameterManager.Parameter.BladeSetupParameter.Z1SetupInformation.FirstCTSetupPosApply = _parameterManager.Parameter.BladeSetupParameter.Z1SetupInformation.FirstCTSetupPosTemp;
                _parameterManager.Parameter.BladeSetupParameter.Z1SetupInformation.FirstNCSPosApply = _parameterManager.Parameter.BladeSetupParameter.Z1SetupInformation.FirstNCSPosTemp;
                _parameterManager.Parameter.BladeSetupParameter.WriteAndCimReport();
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// Z2测高位置保存
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BtnZ2SetupParamSave(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MessageBox.Show("请确认是否进行了新刀片更换", button: MessageBoxButton.OKCancel) != MessageBoxResult.OK)
                {
                    return;
                }

                if (BladeManager.Z2BladeInfoItem.WearAmountTotal != 0 || BladeManager.Z2BladeInfoItem.CumulativeCutLength > 0)
                {
                    if (MessageBox.Show("检测到当前刀非新刀，请确认是否强制保存数据", button: MessageBoxButton.OKCancel) != MessageBoxResult.OK)
                    {
                        return;
                    }
                }

                _parameterManager.Parameter.BladeSetupParameter.Z2SetupInformation.FirstCTSetupPosApply = _parameterManager.Parameter.BladeSetupParameter.Z2SetupInformation.FirstCTSetupPosTemp;
                _parameterManager.Parameter.BladeSetupParameter.Z2SetupInformation.FirstNCSPosApply = _parameterManager.Parameter.BladeSetupParameter.Z2SetupInformation.FirstNCSPosTemp;
                _parameterManager.Parameter.BladeSetupParameter.WriteAndCimReport();
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 测高参数保存
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public async void BtnSave(object sender, RoutedEventArgs e)
        {
            try
            {
                PageEnable = false;
                LogService.LogShowString("参数保存中，请勿操作！");
                ParameterHelper.RaiseValueAccept();

                await TaskHelper.TaskRunWithoutToken("HeightMeasureParam_SaveParam", () =>
                {
                    _parameterManager.UpLoadToPLCUseBuff(Parameter);
                    if (!_parameterManager.CheckParameterItem(Parameter))
                    {
                        LogService.LogShowString("参数保存到PLC失败，具体信息请查看日志！");
                        return;
                    }

                    _parameterManager.Parameter.BladeSetupParameter.SetupParameter.UpdatePartParameter(Parameter);
                    this.BladeManager.Z1BladeInfoItem.BladeLimit = _parameterManager.Parameter.RecipeInfoItem.WorkThickness + _parameterManager.Parameter.RecipeInfoItem.TapeThickness + Parameter.ClearanceBetweenFlangeAndSurface - _parameterManager.Parameter.RecipeInfoItem.DownLengthZ1;
                    this.BladeManager.Z2BladeInfoItem.BladeLimit = _parameterManager.Parameter.RecipeInfoItem.WorkThickness + _parameterManager.Parameter.RecipeInfoItem.TapeThickness + Parameter.ClearanceBetweenFlangeAndSurface - _parameterManager.Parameter.RecipeInfoItem.DownLengthZ2;
                    _parameterManager.Parameter.BladeSetupParameter.WriteAndCimReport();
                    this.BladeManager.SaveBladeInformation();
                    CimReport.Instance.SVIDPropertyReport(_parameterManager.Parameter.BladeSetupParameter.SetupParameter, null);
                    LogService.LogInfoProcess("DMW,测高设置,OK");

                    LogService.LogShowString("测高设置参数保存完成");
                });


            }
            catch (Exception ex)
            {
                LogService.LogInfoProcess("DMW,测高设置,NG");
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                PageEnable = true;
            }
        }


        /// <summary>
        /// 返回刀片维护主页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.BladeMaintHome);
        }
        #endregion

        #region Private Function

        /// <summary>
        /// PLC状态变化事件
        /// </summary>
        /// <param name="obj"></param>
        private void PLCControler_StatusChangeNotify(string obj)
        {
            if (obj == Device.PLC.PLCControler.ContactThetaNowName)
            {
                Parameter.ContactThetaNow = SDCManager.Instance.DeviceManager.PLCControler.GetContactThetaNow();
            }
            else if (obj == Device.PLC.PLCControler.ContactThetaCompletedTimesName)
            {
                Parameter.ContactThetaCompletedTimes = SDCManager.Instance.DeviceManager.PLCControler.GetContactThetaCompletedTimes();
            }
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
