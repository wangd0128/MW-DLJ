using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.ManufacturerMaintenance;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel
{
    /// <summary>
    /// 扭力设定VM
    /// </summary>
    public class TorqueSettingViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "TorqueSetting";

        private SDCParameter _sdcParameter;
        private TorqueSettingParameter torqueSettingItem;
        private bool _pageEnable = true;
        private Visibility _is1D = Visibility.Collapsed;

        /// <summary>
        /// 制造商参数
        /// </summary>
        public TorqueSettingParameter TorqueSettingItem
        {
            get => torqueSettingItem;
            set
            {
                torqueSettingItem = value;
                OnPropertyChanged(nameof(TorqueSettingItem));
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
        /// 是否是1D机型
        /// </summary>
        public Visibility Is1D
        {
            get => _is1D;
            set
            {
                _is1D = value;
                OnPropertyChanged(nameof(Is1D));
            }
        }

        public TorqueSettingViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            TorqueSettingItem = _sdcParameter.ManufacturerParameter.TorqueSettingItem.Clone() as TorqueSettingParameter;
#if SDC_1D
            Is1D = Visibility.Visible;
#endif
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

                if (!DeviceManager.Instance.PLCControler.IsPlcConnected)
                {
                    throw new Exception("PLC断开连接，无法保存！");
                }

                LogService.LogShowString("参数保存中，请勿操作！");

                _sdcParameter.ManufacturerParameter.TorqueSettingItem.UpdatePartParameter(TorqueSettingItem);

                _sdcParameter.ManufacturerParameter.TorqueSettingItem = TorqueSettingItem.Clone() as TorqueSettingParameter;
                _sdcParameter.ManufacturerParameter.Write();

                LogService.LogInfoProcess("DMW,扭力设定,OK");

                await TaskHelper.TaskRunWithoutToken("UpLoadToPLC", () =>
                {
                    SDCManager.Instance.ParamterManager.UpLoadToPLC(TorqueSettingItem);
                });

                LogService.LogShowString("扭力设定参数保存成功");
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

        /// <summary>
        /// 跳转BBD测试页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void BBDTestCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.BBDTest);
        }

        /// <summary>
        /// 跳转功能选配页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void OptionalFunctionCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.MFRMaintOptionalFunction);
        }

        /// <summary>
        /// 返回制造商维护首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.MFRMaintHome);
        }
    }
}
