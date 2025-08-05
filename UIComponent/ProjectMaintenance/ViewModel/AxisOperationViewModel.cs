using MaxwellControl.Language;
using MaxwellFramework.Common;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Controls.UIControl.Axis;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ProjectMaintenance.ViewModel
{
    /// <summary>
    /// 轴操作VM
    /// </summary>
    public class AxisOperationViewModel : Screen, IPage
    {
        #region Fields

        private AxisStateSDCViewModel _service;

        private string _sourceName;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "AxisOperation";

        /// <summary>
        /// 平台轴操作页面
        /// </summary>
        public AxisStateSDCViewModel Service
        {
            get => _service;
            set
            {
                if (_service != value)
                {
                    _service = value;
                    OnPropertyChanged(nameof(Service));
                }
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service">平台轴操作页面</param>
        /// <param name="manager">硬件服务</param>
        public AxisOperationViewModel(AxisStateSDCViewModel service, IDeviceManager manager)
        {
            service.CardList = (manager as IDeviceList).GetDevices<MwCard>();
            Service = service;
            Service.StartRefresh();
        }

        #endregion

        #region Public Function



        /// <summary>
        /// 界面弹出时触发
        /// </summary>
        /// <param name="args">弹出界面时传入信息</param>
        public void BeforePush(params object[] args)
        {
            if (args == null || args.Length > 0)
            {
                _sourceName = args[0].ToString();
            }
            else
            {
                _sourceName = string.Empty;
            }
        }

        protected override void OnViewLoaded()
        {
            Service.StartRefresh();
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        public void AxisOperationView_Unloaded(object sender, RoutedEventArgs e)
        {
            Service.StopRefresh();
        }

        #region 页面跳转

        /// <summary>
        /// 跳转IO维护页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ToIOCheckPage(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.IOMaint, RouterHelper.AxisOperation);
        }

        /// <summary>
        /// 返回工程维护主页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            if (_sourceName == RouterHelper.ZAxisRepeatPos)
            {
                RouterHelper.Jump(RouterHelper.ZAxisRepeatPos);
            }
            else
            {
                RouterHelper.Jump(RouterHelper.ProjectMaintHome);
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
