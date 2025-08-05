using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MaxwellFramework.Core.Tools;
using MaxwellFramework.Layout;
using Microsoft.Expression.Controls;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter.System.Equipment;
using MXSDC2023.ProgramEntry;
using Stylet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ProjectMaintenance.ViewModel
{
    /// <summary>
    /// 设备参数页面
    /// </summary>
    public class EquipmentParamViewModel : Screen, IPage
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private DeviceManager _deviceManager;
        private EquipmentParameter _parameter = null;
        private bool _pageEnable = true;
        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "EquipmentParam";


        /// <summary>
        /// 参数
        /// </summary>
        public EquipmentParameter Parameter
        {
            get => _parameter;
            set
            {
                _parameter = value;
                NotifyOfPropertyChange(nameof(Parameter));
            }
        }

        /// <summary>
        /// 界面参数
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

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="router">路由对象</param>
        public EquipmentParamViewModel()
        {
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _deviceManager = DeviceManager.Instance;
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                //进入页面重新加载参数
                Parameter = SDCManager.Instance.ParamterManager.Parameter.EquipmentParameter.Clone() as EquipmentParameter;

                //读取plc版本号
                var data = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_99;
                var dataStr = ((int)(data * 10000)).ToString("D8");
                Parameter.EquipmentInfoItem.PLCNo = $"{dataStr.Substring(0, 2)}.{dataStr.Substring(2, 2)}.{dataStr.Substring(4, 2)}.{dataStr.Substring(6, 2)}";

                var _userParam = SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item;

                if (File.Exists(SoftwareVersionCheck.LayoutPath))
                {
                    // 反序列化配置文件
                    Layout layout = SerializerHelper.XmlDeserialize<Layout>(SoftwareVersionCheck.LayoutPath);
                    Parameter.EquipmentInfoItem.ManufacturedNo = layout?.MachineId;
                    NotifyOfPropertyChange(nameof(Parameter.EquipmentInfoItem.ManufacturedNo));
                }

                RouterHelper.FootVM.NoShowToolBox();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }

            base.OnViewLoaded();
        }

        /// <summary>
        /// 数据保存
        /// </summary>
        /// <param name="sender">UI页面</param>
        /// <param name="e">参数</param>
        public async void SaveData(object sender, RoutedEventArgs e)
        {
            try
            {
                PageEnable = false;
                LogService.LogShowString("参数保存中，请勿操作！");

                _sdcParameter.EquipmentParameter.EquipmentInfoItem.UpdatePartParameter(Parameter.EquipmentInfoItem);
                _sdcParameter.EquipmentParameter.SetupPosParameter.UpdatePartParameter(Parameter.SetupPosParameter);

                _sdcParameter.EquipmentParameter.EquipmentInfoItem = Parameter.EquipmentInfoItem.Clone() as EquipmentInfoParameter;
                _sdcParameter.EquipmentParameter.SetupPosParameter = Parameter.SetupPosParameter.Clone() as SetupPositionParameter;

                await TaskHelper.TaskRunWithoutToken("EquipmentParam1UpdateToPLC", () =>
                {
                    UpdateToPLC();
                });

                _sdcParameter.EquipmentParameter.Write();

                LogService.LogInfoProcess($"DMW,设备参数1,OK");

                LogService.LogShowString("设备参数保存成功");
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
        /// 设备参数2
        /// </summary>
        /// <param name="sender">UI页面</param>
        /// <param name="e">参数</param>
        public void EquipmentParam2Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPParam2);
        }

        /// <summary>
        /// 设备参数3
        /// </summary>
        /// <param name="sender">UI页面</param>
        /// <param name="e">参数</param>
        public void EquipmentParam3Cmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPParam3);
        }

        /// <summary>
        /// 跳转参数阈值设定页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ParamRangeSetting(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ParamThresholdSet);
        }

        /// <summary>
        /// 返回工程维护界面
        /// </summary>
        /// <param name="sender">UI页面</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ProjectMaintHome);
        }
        #endregion

        #region Private Function

        /// <summary>
        /// 更新到PLC
        /// </summary>
        private void UpdateToPLC()
        {
            // 工作台测高
            if (_sdcParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize == EWaferSize.Inch_8)
            {
                SDCManager.Instance.ParamterManager.UpLoadToPLCUseBuff(_sdcParameter.EquipmentParameter.SetupPosParameter,
                   nameof(Parameter.SetupPosParameter.CTSetupPosX_12inch),
                   nameof(Parameter.SetupPosParameter.CTSetupPosY1_12inch),
                   nameof(Parameter.SetupPosParameter.CTSetupPosY2_12inch));

                SDCManager.Instance.ParamterManager.UpLoadToPLCUseBuff(_sdcParameter.EquipmentParameter.EquipmentInfoItem,
                   nameof(Parameter.EquipmentInfoItem.AirCurtainPassagePos_Inch12),
                   nameof(Parameter.EquipmentInfoItem.AirCurtainStartPos_Inch12));

            }
            else
            {
                SDCManager.Instance.ParamterManager.UpLoadToPLCUseBuff(_sdcParameter.EquipmentParameter.SetupPosParameter,
                   nameof(Parameter.SetupPosParameter.CTSetupPosX_8inch),
                   nameof(Parameter.SetupPosParameter.CTSetupPosY1_8inch),
                   nameof(Parameter.SetupPosParameter.CTSetupPosY2_8inch));

                SDCManager.Instance.ParamterManager.UpLoadToPLCUseBuff(_sdcParameter.EquipmentParameter.EquipmentInfoItem,
                    nameof(Parameter.EquipmentInfoItem.AirCurtainPassagePos_Inch8),
                    nameof(Parameter.EquipmentInfoItem.AirCurtainStartPos_Inch8));
            }

            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[7].Pos_1 = (float)_sdcParameter.EquipmentParameter.EquipmentInfoItem.CTLoadAngle;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[8].Pos_2 = (float)_sdcParameter.EquipmentParameter.SetupPosParameter.NCSAvoidPosX;
            OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.OnDataChanged();
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
