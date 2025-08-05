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
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MXSDC2023.UIComponent.EquipmentMaintenance.ViewModel
{
    /// <summary>
    /// 轴速度VM
    /// </summary>
    public class AxisVelocityViewModel : Screen, IPage
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private DeviceManager _deviceManager;
        private ParameterHelper _parameterHelper = new ParameterHelper();
        private ObservableCollection<AxisPositionItem> _axisPositions;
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
        public string Name { get; set; } = "AxisVelocity";

        public ICommand SaveToPLCCommand { get; set; }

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
        /// 位置参数
        /// </summary>
        public ObservableCollection<AxisPositionItem> AxisPositions
        {
            get => _axisPositions;
            set
            {
                _axisPositions = value;
                OnPropertyChanged(nameof(AxisPositions));
            }
        }

        public AxisPositionParameter AxisParam
        {
            get => _axisParam;
            set
            {
                _axisParam = value;
                OnPropertyChanged(nameof(AxisParam));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public AxisVelocityViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _deviceManager = SDCManager.Instance.DeviceManager;
            SaveToPLCCommand = new DelegateCommand(SaveToPLC);
        }

        #endregion

        #region Public Function
        #region 页面跳转

        public void AxisPositionCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.AxisPos);
        }

        public void Goback(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPMaintHome);
        }

        #endregion
        #endregion

        #region Private Function

        protected override void OnViewLoaded()
        {
            try
            {
                _sdcParameter.UpdateParameter(_sdcParameter.AxisPositionParameter);
                AxisParam.Copy(_sdcParameter.AxisPositionParameter);

                if (AxisParam.InCh8WaferItem.AxisGroupItems.Count <= 0 || AxisParam.InCh12WaferItem.AxisGroupItems.Count <= 0)
                {
                    return;
                }

                var axisPositions = new List<AxisPositionItem>();
                if (AxisParam.SelectWaferSize == EWaferSize.Inch_8)
                {
                    foreach (AxisPositionGroup item in AxisParam.InCh8WaferItem.AxisGroupItems)
                    {
                        foreach (AxisPositionItem positionItem in item.Positions)
                        {
                            if (!axisPositions.Exists(r => r.AxisId == positionItem.AxisId))
                            {
                                axisPositions.Add(positionItem);
                            }
                        }
                    }
                }
                else if (AxisParam.SelectWaferSize == EWaferSize.Inch_12)
                {
                    foreach (var item in AxisParam.InCh12WaferItem.AxisGroupItems)
                    {
                        foreach (AxisPositionItem positionItem in item.Positions)
                        {
                            if (!axisPositions.Exists(r => r.AxisId == positionItem.AxisId))
                            {
                                axisPositions.Add(positionItem);
                            }
                        }
                    }
                }

                this.AxisPositions = new ObservableCollection<AxisPositionItem>(axisPositions.OrderBy(r => r.AxisId));
                SetAxisSpeedLimition(this.AxisPositions);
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

        private async void SaveToPLC(object obj)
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

            LogService.LogInfoProcess("DMW,轴速度设置,OK");

            this._parameterSaving = true;
            try
            {
                await Task.Run(() =>
                {
                    OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ReadPropertyByName("");
                    if (_sdcParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize == AxisParam.SelectWaferSize)
                    {
                        if (AxisParam.SelectWaferSize == EWaferSize.Inch_8)
                        {
                            foreach (var item in this.AxisPositions)
                            {
                                this._deviceManager.PLCControler.WritePlcVel(item);
                            }
                        }
                        else
                        {
                            foreach (var item in this.AxisPositions)
                            {
                                this._deviceManager.PLCControler.WritePlcVel(item);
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
                                this._deviceManager.PLCControler.ReadPlcVel(item);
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
                                this._deviceManager.PLCControler.ReadPlcVel(item);
                            }
                        }
                    }

                    LogService.LogShowString("保存成功");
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
        /// 根据轴名称获取固定阈值
        /// </summary>
        /// <param name="axisName">轴名称</param>
        /// <param name="minSpeed">最小速度</param>
        /// <param name="maxSpeed">最大速度</param>
        /// <param name="defaultSpeed">默认速度</param>
        private void GetFixValueByAxisName(string axisName, out double minSpeed, out double maxSpeed, out double defaultSpeed)
        {
            switch (axisName)
            {
                case "料盒升降轴":
                    minSpeed = 0;
                    maxSpeed = 200;
                    defaultSpeed = 50;
                    break;
                case "规整轴":
                    minSpeed = 0;
                    maxSpeed = 200;
                    defaultSpeed = 25;
                    break;
                case "上手臂Z":
                    minSpeed = 0;
                    maxSpeed = 300;
                    defaultSpeed = 200;
                    break;
                case "下手臂X":
                    minSpeed = 0;
                    maxSpeed = 400;
                    defaultSpeed = 300;
                    break;
                case "下手臂Z":
                    minSpeed = 0;
                    maxSpeed = 300;
                    defaultSpeed = 200;
                    break;
                case "Theta":
                    minSpeed = 0;
                    maxSpeed = 200;
                    defaultSpeed = 60;
                    break;
                case "X":
                    minSpeed = 0;
                    maxSpeed = 1000;
                    defaultSpeed = 800;
                    break;
                case "Y1":
                    minSpeed = 0;
                    maxSpeed = 500;
                    defaultSpeed = 250;
                    break;
                case "Y2":
                    minSpeed = 0;
                    maxSpeed = 500;
                    defaultSpeed = 250;
                    break;
                case "Z1":
                    minSpeed = 0;
                    maxSpeed = 50;
                    defaultSpeed = 20;
                    break;
                case "Z2":
                    minSpeed = 0;
                    maxSpeed = 50;
                    defaultSpeed = 20;
                    break;
                case "清洗Theta":
                    minSpeed = 0;
                    maxSpeed = 200;
                    defaultSpeed = 80;
                    break;
                case "清洗摆臂轴":
                    minSpeed = 0;
                    maxSpeed = 200;
                    defaultSpeed = 20;
                    break;
                case "主轴1":
                    minSpeed = 6000;
                    maxSpeed = 60000;
                    defaultSpeed = 20000;
                    break;
                case "主轴2":
                    minSpeed = 6000;
                    maxSpeed = 60000;
                    defaultSpeed = 20000;
                    break;
                default:
                    minSpeed = 0;
                    maxSpeed = 1000;
                    defaultSpeed = 20;
                    break;
            }
        }

        /// <summary>
        /// 根据产品给出文档设置轴点位与速度的阈值(写死),通过程序来默认更新，因为各机台点位不一致,所以不能通过更新xml文件的方式
        /// </summary>
        private void SetAxisSpeedLimition(ObservableCollection<AxisPositionItem> axisPositionItems)
        {
            if (axisPositionItems != null)
            {
                double minSpeed, maxSpeed, defaultSpeed;
                foreach (var item in axisPositionItems)
                {
                    GetFixValueByAxisName(item.AxisName, out minSpeed, out maxSpeed, out defaultSpeed);
                    item.MinSpeed = minSpeed;
                    item.MaxSpeed = maxSpeed;
                    if (item.Speed == -1)
                    {
                        item.Speed = defaultSpeed;
                    }
                }
            }
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
