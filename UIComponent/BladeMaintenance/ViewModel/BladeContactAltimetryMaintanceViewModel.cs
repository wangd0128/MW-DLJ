using System;
using System.Windows;
using MaxWellData;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.Common;
using MXSDC2023.UIComponent.BladeMaintenance.UIControls;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 工作台测高VM
    /// </summary>
    public class BladeContactAltimetryMaintanceViewModel : BladeInfoUCBaseViewModel, IPage
    {
        #region Fields

        private SetupMotion _setupMotion;

        #endregion

        #region Porpertys

        /// <summary>
        /// 接触测高(工作台测高)
        /// </summary>
        public string Name { get; set; } = "BladeContactAltimetryMaintance";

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
        public BladeContactAltimetryMaintanceViewModel() 
            :base("Data_52", "Data_52")
        {
            _setupMotion = IoC.Get<SetupMotion>();
        }
        #endregion

        #region Public Function
        #region 页面跳转

        /// <summary>
        /// 页面跳转
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("测高运行中请稍后！");
                return;
            }

            RouterHelper.Jump(RouterHelper.AltimetryHome);
        }
        #endregion

        /// <summary>
        /// 接触测高Z1
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnZ1TouchSetUpClick(object sender, RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("测高运行中请稍后！");
                return;
            }

            try
            {
                IsRunning = true;
                await TaskHelper.TaskRunWithoutToken("TouchSetupExecute", () =>
                {
                    _setupMotion.TouchSetupExecute(true, false, true);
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
        /// 接触测高Z2
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnZ2TouchSetUpClick(object sender, RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("测高运行中请稍后！");
                return;
            }
            IsRunning = true;

            try
            {
                IsRunning = true;
                await TaskHelper.TaskRunWithoutToken("TouchSetupExecute", () =>
                {
                    _setupMotion.TouchSetupExecute(false, true, true);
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
        /// 接触测高Z1Z2
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnBothTouchSetUpClick(object sender, RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("测高运行中请稍后！");
                return;
            }

            try
            {
                IsRunning = true;
                await TaskHelper.TaskRunWithoutToken("TouchSetupExecute", () =>
                {
                    _setupMotion.TouchSetupExecute(true, true, true);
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

        #region Private Function
        #endregion

        #region Destruct Function

        #endregion
    }
}
