using System;
using System.Windows;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.Common;
using MXSDC2023.UIComponent.BladeMaintenance.UIControls;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 传感器位置调准测高VM
    /// </summary>
    public class BladeSensorAltimetryMaintanceViewModel : BladeInfoUCBaseViewModel, IPage
    {

        #region Fields

        private string _enterPage;

        /// <summary>
        /// 测高Motion
        /// </summary>
        private SetupMotion _setupMotion;
        #endregion

        #region Porpertys

        /// <summary>
        /// 传感器位置调准测高（传感器校准）
        /// </summary>
        public string Name { get; set; } = "BladeSensorAltimetryMaintance";

        private bool _isRunning = false;

        /// <summary>
        /// 运行状态
        /// </summary>
        public bool IsRunning
        {
            get => _isRunning;
            set
            {
                _isRunning = value;
                NotifyOfPropertyChange(nameof(IsRunning));
            }
        }
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public BladeSensorAltimetryMaintanceViewModel() 
            :base("Data_54", "Data_55")
        {
            _setupMotion = IoC.Get<SetupMotion>();
        }

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            _enterPage = args[0].ToString();
        }

        #endregion

        #region Public Function
        #region 页面跳转

        /// <summary>
        /// 返回
        /// </summary>
        public void GoBack()
        {
            if (IsRunning)
            {
                LogService.LogShowString("位置校准运行中请稍后！");
                return;
            }
            // 尺寸切换页
            if (_enterPage == "SizeSwitch") 
            {
                RouterHelper.Jump(RouterHelper.SizeSwitch);
            }
            // 测高选择页
            else
            {
                RouterHelper.Jump(RouterHelper.AltimetryHome);
            }
        }

        /// <summary>
        /// 位置校准Z1
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnZ1SensorCalibClick(object sender, RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("位置校准运行中请稍后！");
                return;
            }

            try
            {
                IsRunning = true;
                await TaskHelper.TaskRunWithoutToken("NCSSensorCalib", () =>
                {
                    _setupMotion.NCSSensorCalib(true, false);
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                IsRunning = false;
            }
        }

        /// <summary>
        /// 位置校准Z2
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnZ2SensorCalibClick(object sender, RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("测高运行中请稍后！");
                return;
            }

            try
            {
                IsRunning = true;
                await TaskHelper.TaskRunWithoutToken("NCSSensorCalib", () =>
                {
                    _setupMotion.NCSSensorCalib(false, true);
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                IsRunning = false;
            }
        }

        /// <summary>
        /// 位置校准Z1Z2
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnBothSensorCalibClick(object sender, RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("测高运行中请稍后！");
                return;
            }

            try
            {
                IsRunning = true;

                await TaskHelper.TaskRunWithoutToken("NCSSensorCalib", () =>
                {
                    _setupMotion.NCSSensorCalib(true, true);
                });
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                IsRunning = false;
            }
        }
        #endregion

        #endregion

        #region Private Function
        #endregion

        #region Destruct Function

        #endregion

    }
}
