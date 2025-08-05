using Maxwell.SemiFramework.Data.Common;
using MaxwellControl.Language;
using MaxwellControl.Tools;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Common.Command;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Device;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.UIComponent.EquipmentMaintenance.View;
using Stylet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MXSDC2023.UIComponent.EquipmentMaintenance.ViewModel
{
    /// <summary>
    /// 轴位置VM
    /// </summary>
    public class AxisPositionViewModel : Screen, IPage
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private GroupService _groupService;
        private DeviceManager _deviceManager;
        private List<AxisPositionViewPanel> _positionItems = new List<AxisPositionViewPanel>();
        private ObservableCollectionExtension<AxisPositionViewPanel> _selectPositionItems = new ObservableCollectionExtension<AxisPositionViewPanel>();
        private ParameterHelper _parameterHelper = new ParameterHelper();
        private AxisPositionParameter _axisParam = new AxisPositionParameter();

        /// <summary>
        /// 保存执行中
        /// </summary>
        private bool _parameterSaving = false;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "AxisPosition";

        public AxisPositionParameter AxisParam
        {
            get => this._axisParam;
            set
            {
                this._axisParam = value;
                OnPropertyChanged(nameof(AxisParam));
            }
        }

        /// <summary>
        /// 保存命令
        /// </summary>
        public ICommand SaveToPLCCommand { get; set; }

        /// <summary>
        /// 参数Helper
        /// </summary>
        public ParameterHelper ParameterHelper
        {
            get => _parameterHelper;
            set
            {
                _parameterHelper = value;
                OnPropertyChanged(nameof(ParameterHelper));
            }
        }

        /// <summary>
        /// 选中项
        /// </summary>
        public ObservableCollectionExtension<AxisPositionViewPanel> SelectPositionItems
        {
            get => _selectPositionItems;
            set
            {
                _selectPositionItems = value;
                OnPropertyChanged(nameof(SelectPositionItems));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public AxisPositionViewModel()
        {
            this._sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            this._deviceManager = SDCManager.Instance.DeviceManager;
            this._groupService = this._deviceManager.GroupService;

            SaveToPLCCommand = new DelegateCommand(SaveToPLC);
        }

        #endregion

        #region Public Function
        #region 页面跳转

        /// <summary>
        /// 跳转到轴速度页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void AxisVelocityCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.AxisVel);
        }

        /// <summary>
        /// 返回设备维护首页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            if (_parameterSaving)
            {
                LogService.LogShowString("参数保存中，请勿操作界面");
                return;
            }

            RouterHelper.Jump(RouterHelper.EQPMaintHome);
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                _sdcParameter.UpdateParameter(_sdcParameter.AxisPositionParameter);
                AxisParam.Copy(_sdcParameter.AxisPositionParameter);
                _positionItems = new List<AxisPositionViewPanel>();
                if (AxisParam.InCh8WaferItem.AxisGroupItems.Count <= 0 || AxisParam.InCh12WaferItem.AxisGroupItems.Count <= 0)
                {
                    return;
                }

                if (AxisParam.SelectWaferSize == EWaferSize.Inch_8)
                {
                    foreach (AxisPositionGroup item in AxisParam.InCh8WaferItem.AxisGroupItems)
                    {
                        foreach (AxisPositionItem positionItem in item.Positions)
                        {
                            IAxis axis = null;
                            AxisPosItem axisPosItem = GetAxisPosItem(positionItem.AxisId, positionItem.Name, ref axis);
                            if (axisPosItem != null)
                            {
                                positionItem.MinPos = axisPosItem.MinPosition;
                                positionItem.MaxPos = axisPosItem.MaxPosition;
                                positionItem.MinSpeed = axisPosItem.MinVelocity;
                                positionItem.MaxSpeed = axisPosItem.MaxVelocity;
                            }

                            positionItem.AxisName = axis.Name;
                        }

                        AxisPositionViewPanel panel = new AxisPositionViewPanel();
                        panel.DataContext = item;
                        _positionItems.Add(panel);
                    }
                }
                else if (AxisParam.SelectWaferSize == EWaferSize.Inch_12)
                {
                    foreach (var item in AxisParam.InCh12WaferItem.AxisGroupItems)
                    {
                        foreach (AxisPositionItem positionItem in item.Positions)
                        {
                            IAxis axis = null;
                            AxisPosItem axisPosItem = GetAxisPosItem(positionItem.AxisId, positionItem.Name, ref axis);
                            if (axisPosItem != null)
                            {
                                positionItem.MinPos = axisPosItem.MinPosition;
                                positionItem.MaxPos = axisPosItem.MaxPosition;
                                positionItem.MinSpeed = axisPosItem.MinVelocity;
                                positionItem.MaxSpeed = axisPosItem.MaxVelocity;
                            }

                            positionItem.AxisName = axis.Name;
                        }

                        AxisPositionViewPanel panel = new AxisPositionViewPanel();
                        panel.DataContext = item;
                        _positionItems.Add(panel);
                    }
                }

                UpdateView();
                ParameterHelper.RaiseValueAccept();

                RouterHelper.FootVM.NoShowToolBox();
            }
            catch (Exception ex)
            {
                LogService.LogErrorAlarm("硬件加载失败");
                LogService.LogShowString(ex.Message);
            }

            base.OnViewLoaded();
        }

        /// <summary>
        /// 获得轴对应的点位
        /// </summary>
        /// <param name="axisId">轴Id</param>
        /// <param name="posName">点位名</param>
        /// <param name="axis">轴</param>
        /// <returns>点位参数</returns>
        private AxisPosItem GetAxisPosItem(int axisId, string posName, ref IAxis axis)
        {
            axis = this._groupService.GetAxisId(axisId);
            var items = PositionService.GetPosItem(axis, _sdcParameter.MotionPositionParameter);
            if (items == null)
            {
                return null;
            }

            for (int i = 0; i < items.Count; i++)
            {
                if (posName.Contains(items[i].Name))
                {
                    return items[i];
                }
            }

            return null;
        }

        private async void SaveToPLC(object obj)
#pragma warning restore CS1998 // 异步方法缺少 "await" 运算符，将以同步方式运行
        {
            if (this._parameterSaving)
            {
                return;
            }

            if (_sdcParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize == EWaferSize.Inch_8)
            {
                _sdcParameter.AxisPositionParameter.InCh8WaferItem.UpdatePartParameter(AxisParam.InCh8WaferItem);
            }
            else
            {
                _sdcParameter.AxisPositionParameter.InCh12WaferItem.UpdatePartParameter(AxisParam.InCh12WaferItem);
            }

            _sdcParameter.AxisPositionParameter.Copy(AxisParam);
            AxisParam?.Write();

            LogService.LogInfoProcess("DMW,轴参数设置,OK");

            this._parameterSaving = true;
            try
            {
                // TODO:写入PLC
                await Task.Run(() =>
                {
                    OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ReadPropertyByName("");
                    if (_sdcParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize == AxisParam.SelectWaferSize)
                    {
                        if (AxisParam.SelectWaferSize == EWaferSize.Inch_8)
                        {
                            foreach (var gp in AxisParam.InCh8WaferItem.AxisGroupItems)
                            {
                                if (gp.GroupName != "载台-Y轴与Z轴" && gp.GroupName != "清洗")
                                {
                                    foreach (var item in gp.Positions)
                                    {
                                        this._deviceManager.PLCControler.WritePlcPos(item, gp.GroupName);
                                    }
                                }
                            }
                        }
                        else
                        {
                            foreach (var gp in AxisParam.InCh12WaferItem.AxisGroupItems)
                            {
                                foreach (var item in gp.Positions)
                                {
                                    this._deviceManager.PLCControler.WritePlcPos(item, gp.GroupName);
                                }
                            }
                        }

                        OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.OnDataChanged();
                    }
                    else
                    {
                        return;
                    }

                    App.Current.Dispatcher.Invoke(() =>
                    {
                        ParameterHelper.RaiseValueAccept();
                    });

                    //TODO
                    //if (ParameterChangedHelper.Instance.OutputParameterChangedRecord())
                    //{
                    //    Thread.Sleep(500);
                    //    LogService.LogInfoProcess("DMW,轴参数设置,OK");
                    //}

                    _sdcParameter.AxisPositionParameter.Copy(AxisParam);
                    AxisParam?.Write();

                    // 保存后默认读取
                    if (AxisParam.SelectWaferSize == EWaferSize.Inch_8)
                    {
                        LogService.LogDebugInfo("轴参数设置界面，读取8英寸参数");
                        foreach (var gp in AxisParam.InCh8WaferItem.AxisGroupItems)
                        {
                            foreach (var item in gp.Positions)
                            {
                                this._deviceManager.PLCControler.ReadPlcPos(item);
                            }
                        }
                    }
                    else
                    {
                        LogService.LogDebugInfo("轴参数设置界面，读取12英寸参数");
                        foreach (var gp in AxisParam.InCh12WaferItem.AxisGroupItems)
                        {
                            foreach (var item in gp.Positions)
                            {
                                this._deviceManager.PLCControler.ReadPlcPos(item);
                            }
                        }
                    }

                    LogService.LogShowString("保存成功");

                    _parameterSaving = false;
                });
            }
            catch (Exception ex)
            {
                LogService.LogInfoProcess("DMW,轴参数设置,NG");
                LogService.LogShowString(ex.Message.ToString());
            }
            finally
            {
                this._parameterSaving = false;
            }
        }

        /// <summary>
        /// 更新视图
        /// </summary>
        private void UpdateView()
        {
            SelectPositionItems = new ObservableCollectionExtension<AxisPositionViewPanel>();
            for (int i = 0; i < _positionItems.Count; i++)
            {
                SelectPositionItems.Add(_positionItems[i]);
            }

            if (SelectPositionItems.Count > 4)
            {
                var ctYZPosItem = SelectPositionItems.Find(w => (w.DataContext as AxisPositionGroup).GroupName == "载台-Y轴与Z轴");

                if (ctYZPosItem != null)
                {
                    ctYZPosItem.PositionItems.Visibility = Visibility.Collapsed;
                }

                var spinnerPosItem = SelectPositionItems.Find(w => (w.DataContext as AxisPositionGroup).GroupName == "清洗");

                if (spinnerPosItem != null)
                {
                    spinnerPosItem.PositionItems.Visibility = Visibility.Collapsed;
                }
            }
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
