using System;
using System.Windows;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.Common;
using MXSDC2023.UIComponent.BladeMaintenance.UIControls;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 磨刀台测高VM
    /// </summary>
    public class BladeSharpeningAltimetryMaintanceViewModel:BladeInfoUCBaseViewModel,IPage
    {
        #region Fields

        private SetupMotion _setupMotion;
        #endregion

        #region Porpertys
        /// <summary>
        /// 磨刀台测高
        /// </summary>
        public string Name { get; set; } = "BladeSharpeningAltimetryMaintance";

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
        public BladeSharpeningAltimetryMaintanceViewModel()
            :base("Data_52", "Data_52")
        {
            _setupMotion = IoC.Get<SetupMotion>();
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
                LogService.LogShowString("Sub CT测高运行中请稍后！");
                return;
            }

            RouterHelper.Jump(RouterHelper.AltimetryHome);
        }
        #endregion

        /// <summary>
        /// sub ct测高Z1
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnZ1SubCtSetupClick(object sender, RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("Sub CT测高运行中请稍后！");
                return;
            }

            try
            {
                IsRunning = true;
                await TaskHelper.TaskRunWithoutToken("TouchSetupExecute", () =>
                {
                    _setupMotion.TouchSetupExecute(true, false, false);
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
        /// sub ct测高Z2
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnZ2SubCtSetupClick(object sender, RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("Sub CT测高运行中请稍后！");
                return;
            }

            try
            {
                IsRunning = true;
                await TaskHelper.TaskRunWithoutToken("TouchSetupExecute", () =>
                {
                    _setupMotion.TouchSetupExecute(false, true, false);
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
        /// sub ct测高Z1Z2
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnZ1Z2SubCtSetupClick(object sender, RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("Sub CT测高运行中请稍后！");
                return;
            }

            try
            {
                IsRunning = true;
                await TaskHelper.TaskRunWithoutToken("TouchSetupExecute", () =>
                {
                    _setupMotion.TouchSetupExecute(true, true, false);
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
