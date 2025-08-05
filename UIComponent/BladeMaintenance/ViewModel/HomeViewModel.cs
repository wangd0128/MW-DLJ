using Maxwell.SemiFramework.Data.DirectView;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace MXSDC2023.UIComponent.BladeMaintenance.ViewModel
{
    /// <summary>
    /// Home VM
    /// </summary>
    public class HomeViewModel:Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "BladeMaintenanceHome";

        private bool _isEnable = true;
        /// <summary>
        /// 界面锁定
        /// </summary>
        public bool IsEnable
        {
            get => _isEnable;
            set
            {
                if (_isEnable != value)
                {
                    _isEnable = value;
                    OnPropertyChanged(nameof(IsEnable));
                }
            }
        }

        private IEventAggregator _eventAggregator;

        public HomeViewModel(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
        }

        protected override void OnViewLoaded()
        {
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        #region 页面跳转

        /// <summary>
        /// 返回Home
        /// </summary>
        public void Goback()
        {
            RouterHelper.Jump(RouterHelper.Home);
        }

        /// <summary>
        /// 刀片更换
        /// </summary>
        public void ShowBladeReplacementMaintance()
        {
            TaskHelper.TaskRunWithoutToken("ShowBladeReplacementMaintance", () =>
            {
                try
                {
                    IsEnable = false;
                    _eventAggregator?.Publish(new ForbidDirectViewEventArgs(true));

                    if (!DeviceManager.Instance.PLCControler.IsCutSafeState(true))
                    {
                        throw new Exception("切割安全门打开，请关闭后重试!");
                    }

                    if (!DeviceManager.Instance.PLCControler.IsLoadDoorClosed())
                    {
                        throw new Exception("上料门打开，请关闭后重试!");
                    }

                    IsEnable = true;
                    _eventAggregator?.Publish(new ForbidDirectViewEventArgs(false));

                    RouterHelper.Jump(RouterHelper.BladeReplace, RouterHelper.BladeMaintHome, true);
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);

                    IsEnable = true;
                    _eventAggregator?.Publish(new ForbidDirectViewEventArgs(false));
                }
            });
        }

        /// <summary>
        /// BBD调整
        /// </summary>
        public void ShowBladeBBDMaintance()
        {
            if (!DeviceManager.Instance.PLCControler.IsCutSafeState(true))
            {
                LogService.LogShowString("切割安全门打开，请关闭后重试!");
                return;
            }

            if (!DeviceManager.Instance.PLCControler.IsLoadDoorClosed())
            {
                LogService.LogShowString("上料门打开，请关闭后重试!");
                return;
            }
            RouterHelper.Jump(RouterHelper.BBDMaint, RouterHelper.BladeMaintHome);
        }

        /// <summary>
        /// 测高选择
        /// </summary>
        public void ShowBladeAltimetryMaintance()
        {
            RouterHelper.Jump(RouterHelper.AltimetryHome);
        }

        /// <summary>
        /// 磨刀执行
        /// </summary>
        public void ShowBladeSharpeningProgramListMaintance()
        {
            RouterHelper.Jump(RouterHelper.SharpenFormulaList, RouterHelper.BladeMaintHome);
        }

        /// <summary>
        /// 基准线校准
        /// </summary>
        public void BaselineCalibrationCmd()
        {
            RouterHelper.Jump(RouterHelper.BaselineCalib, RouterHelper.BladeMaintHome);
        }

        /// <summary>
        /// 刀片信息
        /// </summary>
        public void BladeInfoCmd()
        {
            RouterHelper.Jump(RouterHelper.BladeInfo, RouterHelper.BladeMaintHome);
        }

        /// <summary>
        /// 测高参数
        /// </summary>
        public void HeightMeasureParamCmd()
        {
            RouterHelper.Jump(RouterHelper.AltimetryParam, RouterHelper.BladeMaintHome);
        }

        /// <summary>
        /// NCS清洁
        /// </summary>
        public void NCSCleaningCmd()
        {
            TaskHelper.TaskRunWithoutToken("EnterNCSClean", () =>
            {
                try
                {
                    IsEnable = false;
                    _eventAggregator?.Publish(new ForbidDirectViewEventArgs(true));

                    if (!DeviceManager.Instance.PLCControler.IsCutSafeState(true))
                    {
                        throw new Exception("切割安全门打开，请关闭后重试!");
                    }

                    if (!DeviceManager.Instance.PLCControler.IsLoadDoorClosed())
                    {
                        throw new Exception("上料门打开，请关闭后重试!");
                    }

                    IsEnable = true;
                    _eventAggregator?.Publish(new ForbidDirectViewEventArgs(false));

                    RouterHelper.Jump(RouterHelper.NCSClean, RouterHelper.BladeMaintHome);
                }
                catch (Exception ex)
                {
                    LogService.LogShowString(ex.Message);

                    IsEnable = true;
                    _eventAggregator?.Publish(new ForbidDirectViewEventArgs(false));
                }
            });
        }

        #endregion
    }
}
