using System;
using System.Windows;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.Common;
using MXSDC2023.UIComponent.BladeMaintenance.UIControls;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using Stylet;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// 非接触测高VM
    /// </summary>
    public class BladeNonContactAltimetryMaintanceViewModel : BladeInfoUCBaseViewModel, IPage
    {
        #region Fields
        private SDCManager _sdcManager = null;
        private string _enterPage;
        private SetupMotion _setupMotion = null;

        private string _enterPageName = string.Empty;
        #endregion

        #region Porpertys
        /// <summary>
        /// 非接触测高
        /// </summary>
        public string Name { get; set; } = "BladeNonContactAltimetryMaintance";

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
                _sdcManager.IsPreventAxisControl = _isRunning;
                NotifyOfPropertyChange(nameof(IsRunning));
            }
        }
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="router">路由</param>
        public BladeNonContactAltimetryMaintanceViewModel() 
            : base("Data_54","Data_55")
        {
            _setupMotion = IoC.Get<SetupMotion>();
            _sdcManager = SDCManager.Instance;
        }
        #endregion

        #region Public Function

        public void BeforePush(params object[] args)
        {

            _enterPage = null;
            if (args == null || args.Length == 0)
            {
                return;
            }
            else if (args.Length == 1 && args[0].ToString() != "")
            {
                _enterPage = args[0].ToString();
            }

            IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs(DirectViewType.NonContactAltimetry));
        }


        #region 页面跳转

        /// <summary>
        /// 返回
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender , RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("测高运行中请稍后！");
                return;
            }

            if (_enterPage == "GoTo")
            {
                RouterHelper.GoToPre();
            }
            else if (_enterPage != null && _enterPage != "")
            {
                RouterHelper.Jump(_enterPage);
            }
            else
            {
                RouterHelper.GoBack();
            }
            RouterHelper.InitialCurrentDirectView();
        }
        #endregion

        /// <summary>
        /// 非接触测高Z1
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnZ1NonTouchSetUpClick(object sender , RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("测高运行中请稍后！");
                return;
            }

            await TaskHelper.TaskRunWithoutToken("NCSSetupExecute" , () =>
            {
                try
                {
                    IsRunning = true;

                    _setupMotion.NCSSetupExecute(true , false);
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    IsRunning = false;
                }
            });
        }

        /// <summary>
        /// 接触测高Z2
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnZ2NonTouchSetUpClick(object sender , RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("测高运行中请稍后！");
                return;
            }
            await TaskHelper.TaskRunWithoutToken("NCSSetupExecute" , () =>
            {
                try
                {
                    IsRunning = true;
                    _setupMotion.NCSSetupExecute(false , true);
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    IsRunning = false;
                }
            });
        }

        /// <summary>
        /// 接触测高Z1Z2
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public async void BtnBothNonTouchSetUpClick(object sender , RoutedEventArgs e)
        {
            if (IsRunning)
            {
                LogService.LogShowString("测高运行中请稍后！");
                return;
            }
            await TaskHelper.TaskRunWithoutToken("NCSSetupExecute" , () =>
            {
                try
                {
                    IsRunning = true;
                    _setupMotion.NCSSetupExecute(true , true);

                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);
                }
                finally
                {
                    IsRunning = false;
                }
            });
        }
        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion
    }
}
