using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.ManualOperation;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.EquipmentMaintenance.ViewModel
{
    /// <summary>
    /// 尺寸切换VM
    /// </summary>
    public class SizeSwitchViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "SizeSwitch";

        public SDCParameter SDCParameter { get => SDCManager.Instance.ParamterManager.Parameter; }

        private FrameSizeItem _curFrame;

        /// <summary>
        /// 参数保存中
        /// </summary>
        private bool _isDataSaving = false;

        /// <summary>
        /// 选择的料盒
        /// </summary>
        public FrameSizeItem CurFrame
        {
            get => _curFrame;
            set
            {
                _curFrame = value;
                OnPropertyChanged(nameof(CurFrame));
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public SizeSwitchViewModel()
        {
        }

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            CurFrame = null;// SDCParameter.SDCSizeChangeParameter.CurrentFrame.Clone() as FrameSizeItem;
            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
        }

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            string oldSize = AttributeHelper.GetAttributeFromObj<DescriptionAttribute>(SDCParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize).Description;

            if (CurFrame == null)
            {
                LogService.LogShowString("请先选择待更换的新框架!");
                return;
            }

            if (SDCParameter.RecipeInfoItem == null)
            {
                LogService.LogShowString("当前没有应用的配方参数文件！");
                return;
            }

            //对当前应用配方与尺寸进行对比
            if (SDCParameter.RecipeInfoItem.OWaferSize != CurFrame.WaferSize)
            {
                LogService.LogShowString("当前使用配方参数晶圆尺寸与所更换料盒尺寸不一致");
                return;
            }

            if (_isDataSaving)
            {
                LogService.LogShowString("参数保存中，请勿操作界面");
                return;
            }

            //此部分内容异步操作
            TaskHelper.TaskRunWithoutToken("SizeChangeSaveData",
            () =>
            {
                _isDataSaving = true;

                // 更换了尺寸，需要重新做台盘焦距维护和传感器位置校准
                SDCParameter.BladeSetupParameter.Z1SetupInformation.IsNeedSensorSetup = true;
                SDCParameter.BladeSetupParameter.Z2SetupInformation.IsNeedSensorSetup = true;
                SDCParameter.BladeSetupParameter.Z1SetupInformation.IsNeedSubCTSetup = true;
                SDCParameter.BladeSetupParameter.Z2SetupInformation.IsNeedSubCTSetup = true;

                SDCParameter.ProcessSettingParameter.Item.IsNeedStageFocus = true;
                SDCParameter.ProcessSettingParameter.Item.NeedTableTypeCheck = true;

                // TODO:写入PLC
                SDCManager.Instance.DeviceManager.PLCControler.SetSubTableSize(CurFrame.WaferSize);

                var temp = SDCParameter.SDCSizeChangeParameter.FrameSizeItems.FirstOrDefault(s => s.FrameName == CurFrame.FrameName);
                SDCParameter.SDCSizeChangeParameter.CurrentFrame = temp.Clone() as FrameSizeItem;
                SDCParameter.SDCSizeChangeParameter.Write();

                //下发当前料盒信息
                SDCManager.Instance.ParamterManager.UpLoadToPLC(SDCParameter.SDCSizeChangeParameter.CurrentFrame);

                //此部分数据用于界面更新故需委托给主线程操作
                Application.Current.Dispatcher.Invoke(() =>
                {
                    //更新加工数据内的料盒起始结束层列表
                    SDCParameter.ProcessSettingParameter.Item.ProcessLayerList.Clear();
                    SDCParameter.ProcessSettingParameter.Item.InspectLayerList.Clear();

                    if (SDCParameter.SDCSizeChangeParameter != null)
                    {
                        if (SDCParameter.SDCSizeChangeParameter.CurrentFrame != null)
                        {
                            for (int i = 0; i < SDCParameter.SDCSizeChangeParameter.CurrentFrame.Floor; i++)
                            {
                                SDCParameter.ProcessSettingParameter.Item.ProcessLayerList.Add(i + 1);
                                SDCParameter.ProcessSettingParameter.Item.InspectLayerList.Add(i);
                            }

                            SDCParameter.ProcessSettingParameter.Item.InspectLayerList.Add((int)SDCParameter.SDCSizeChangeParameter.CurrentFrame.Floor);
                        }
                    }
                });

                //更新当前选择料盒参数
                SDCManager.Instance.DeviceManager.PLCControler.WriteBoxParmeterSettingToPLC(CurFrame);

                //更换框架后保存点位参数
                SDCParameter.AxisPositionParameter.SelectWaferSize = SDCParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize;
                SDCParameter.AxisPositionParameter.Write();

                //点击Enter以后获取当前选择框架尺寸 根据当前尺寸修改胶膜基准线测量位置与工作台测高位置
                if (SDCParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize == Models.EnumType.EWaferSize.Inch_8)
                {
                    foreach (var gp in SDCParameter.AxisPositionParameter.InCh8WaferItem.AxisGroupItems)
                    {
                        if (gp.GroupName != "载台-Y轴与Z轴" && gp.GroupName != "清洗")
                        {
                            foreach (var item in gp.Positions)
                            {
                                SDCManager.Instance.DeviceManager.PLCControler.WritePlcPos(item, gp.GroupName);
                            }
                        }
                    }

                    SDCManager.Instance.ParamterManager.UpLoadToPLC(SDCParameter.EquipmentParameter.SetupPosParameter,
   nameof(SDCParameter.EquipmentParameter.SetupPosParameter.CTSetupPosX_12inch),
   nameof(SDCParameter.EquipmentParameter.SetupPosParameter.CTSetupPosY1_12inch),
   nameof(SDCParameter.EquipmentParameter.SetupPosParameter.CTSetupPosY2_12inch));

                    SDCManager.Instance.ParamterManager.UpLoadToPLCUseBuff(SDCParameter.EquipmentParameter.EquipmentInfoItem,
   nameof(SDCParameter.EquipmentParameter.EquipmentInfoItem.AirCurtainPassagePos_Inch12),
   nameof(SDCParameter.EquipmentParameter.EquipmentInfoItem.AirCurtainStartPos_Inch12));
                }
                else if (SDCParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize == Models.EnumType.EWaferSize.Inch_12)
                {
                    foreach (var gp in SDCParameter.AxisPositionParameter.InCh12WaferItem.AxisGroupItems)
                    {
                        foreach (var item in gp.Positions)
                        {
                            SDCManager.Instance.DeviceManager.PLCControler.WritePlcPos(item, gp.GroupName);
                        }
                    }

                    SDCManager.Instance.ParamterManager.UpLoadToPLC(SDCParameter.EquipmentParameter.SetupPosParameter,
nameof(SDCParameter.EquipmentParameter.SetupPosParameter.CTSetupPosX_8inch),
nameof(SDCParameter.EquipmentParameter.SetupPosParameter.CTSetupPosY1_8inch),
nameof(SDCParameter.EquipmentParameter.SetupPosParameter.CTSetupPosY2_8inch));

                    SDCManager.Instance.ParamterManager.UpLoadToPLCUseBuff(SDCParameter.EquipmentParameter.EquipmentInfoItem,
   nameof(SDCParameter.EquipmentParameter.EquipmentInfoItem.AirCurtainPassagePos_Inch8),
   nameof(SDCParameter.EquipmentParameter.EquipmentInfoItem.AirCurtainStartPos_Inch8));
                }

                OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.OnDataChanged();

                _isDataSaving = false;

                string currentSize = AttributeHelper.GetAttributeFromObj<DescriptionAttribute>(SDCParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize).Description;

                LogService.LogShowString($"当前已由{oldSize}平台切换为{currentSize}平台");

                LogService.LogShowString("参数保存完成");
            },
            () =>
            {
                _isDataSaving = false;
            });
        }

        /// <summary>
        /// 上臂移动
        /// </summary>
        public void UpperArmMoveAction()
        {
            if (_isDataSaving)
            {
                LogService.LogShowString("参数保存中，请勿操作界面");
                return;
            }

            TaskHelper.TaskRunWithoutToken("UpperArmMove",() =>
            {
                ManualOperationManager.Instance.UpperArmMove();
            });
        }

        /// <summary>
        /// 下臂移动
        /// </summary>
        public void LowerArmMoveAction()
        {
            if (_isDataSaving)
            {
                LogService.LogShowString("参数保存中，请勿操作界面");
                return;
            }

            TaskHelper.TaskRunWithoutToken("LowerArmMove",() =>
            {
                ManualOperationManager.Instance.LowerArmMove();
            });
        }

        /// <summary>
        /// 工作盘锁定打开/关闭
        /// </summary>
        public void ReleaseProcessTableAction()
        {
            if (_isDataSaving)
            {
                LogService.LogShowString("参数保存中，请勿操作界面");
                return;
            }

            if (SDCManager.Instance.DeviceManager.PLCControler.IsStageLockOn())
            {
                SDCManager.Instance.DeviceManager.PLCControler.UnlockBaseTable();

                SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.Z1SetupInformation.IsNeedSensorSetup = true;
                SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.Z2SetupInformation.IsNeedSensorSetup = true;

                SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.IsNeedStageFocus = true;
                SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.NeedTableTypeCheck = true;

                SDCManager.Instance.ParamterManager.Parameter.BladeSetupParameter.Write();
                SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Write();

                LogService.LogShowString("工作盘已解锁");
            }
            else if (SDCManager.Instance.DeviceManager.PLCControler.IsBaseTableUnlock())
            {
                SDCManager.Instance.DeviceManager.PLCControler.LockBaseTable();

                LogService.LogShowString("工作盘已锁定");
            }
        }

        /// <summary>
        /// 跳转到焦距维护页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ToFocusMaintenance(object sender, RoutedEventArgs e)
        {
            if (_isDataSaving)
            {
                LogService.LogShowString("参数保存中，请勿操作界面");
                return;
            }

            TaskHelper.TaskRunWithoutToken("CheckStage", () =>
            {
                //在进入焦距维护之前先判断载台有没有真空
                if (SDCManager.Instance.DeviceManager.PLCControler.IsStageVacuumOn() || SDCManager.Instance.DeviceManager.PLCControler.IsStageSideVacumnOn())
                {
                    LogService.LogShowString("平台上有料,不能进行焦距维护");
                    return;
                }
                else
                {
                    SDCManager.Instance.DeviceManager.PLCControler.VacuumCheck();
                    int WaitTime = (int)SDCParameter.UserDefine.Item.VacuumCheckTime;
                    Thread.Sleep(WaitTime * 1000);
                    if (SDCManager.Instance.DeviceManager.PLCControler.IsStageVacuumOn() || SDCManager.Instance.DeviceManager.PLCControler.IsStageSideVacumnOn())
                    {
                        LogService.LogShowString("平台上有料,不能进行焦距维护");
                        return;
                    }

                }
                RouterHelper.Jump(RouterHelper.FocusMaint, true);
            });
           
        }

        /// <summary>
        /// 跳转传感器测高页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ToBladeSensorAltimetryMaintance(object sender, RoutedEventArgs e)
        {
            if (_isDataSaving)
            {
                LogService.LogShowString("参数保存中，请勿操作界面");
                return;
            }

            RouterHelper.Jump(RouterHelper.SensorAltimetry, RouterHelper.SizeSwitch);
        }

        /// <summary>
        /// 返回设备维护主页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            if (_isDataSaving)
            {
                LogService.LogShowString("参数保存中，请勿操作界面");
                return;
            }

            RouterHelper.Jump(RouterHelper.EQPMaintHome);
        }
    }
}
