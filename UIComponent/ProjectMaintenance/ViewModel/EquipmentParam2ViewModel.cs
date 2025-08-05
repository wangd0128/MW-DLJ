using Maxwell.SemiFramework.Models.Helper;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter.System.Equipment;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ProjectMaintenance.ViewModel
{
    /// <summary>
    /// 设备参数2
    /// </summary>
    public class EquipmentParam2ViewModel : Screen, IPage
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private DeviceManager _deviceManager;
        private AlignOtherParameter _alignSetUpItem;
        private CameraFocusItem _cameraFocusItem;
        private EquipmentInfoParameter _equipmentInfoItem;
        private IParamList _paramList;
        private VisionSetting _visionSetting;
        private EquipmentParameter _parameter = null;
        private bool _pageEnable = true;
        private Visibility _is1D = Visibility.Collapsed;

        #endregion

        #region Porpertys

        /// <summary>
        /// 界面名
        /// </summary>
        public string Name { get; set; } = "EquipmentParam2";

        /// <summary>
        /// 用户定义参数
        /// </summary>
        public AlignOtherParameter AlignSetUpItem
        {
            get => _alignSetUpItem;
            set
            {
                _alignSetUpItem = value;
                OnPropertyChanged(nameof(AlignSetUpItem));
            }
        }

        /// <summary>
        /// 高倍相机对焦参数
        /// </summary>
        public CameraFocusItem CameraFocusItem
        {
            get => _cameraFocusItem;
            set
            {
                _cameraFocusItem = value;
                OnPropertyChanged(nameof(CameraFocusItem));
            }
        }

        /// <summary>
        /// 设备信息参数
        /// </summary>
        public EquipmentInfoParameter EquipmentInfoItem
        {
            get => _equipmentInfoItem;
            set
            {
                _equipmentInfoItem = value;
                OnPropertyChanged(nameof(EquipmentInfoItem));
            }
        }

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

        /// <summary>
        /// 是否是1D设备
        /// </summary>
        public Visibility Is1D
        {
            get => _is1D;
            set
            {
                _is1D = value;
                OnPropertyChanged(nameof(Is1D));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="paraManager">参数服务</param>
        public EquipmentParam2ViewModel(IParameterManager paraManager)
        {
            _paramList = paraManager as IParamList;
            _deviceManager = DeviceManager.Instance;
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 保存参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public async void Enter(object sender, RoutedEventArgs e)
        {
            try
            {
                PageEnable = false;
                LogService.LogShowString("参数保存中，请勿操作！");

                _sdcParameter.EquipmentParameter.AlignOtherItem.UpdatePartParameter(AlignSetUpItem);
                _sdcParameter.EquipmentParameter.EquipmentInfoItem.UpdatePartParameter(EquipmentInfoItem);
                _sdcParameter.EquipmentParameter.SubCTEQParameter.UpdatePartParameter(Parameter.SubCTEQParameter);

                _sdcParameter.EquipmentParameter.AlignOtherItem = AlignSetUpItem.Clone() as AlignOtherParameter;
                _sdcParameter.EquipmentParameter.EquipmentInfoItem = EquipmentInfoItem.Clone() as EquipmentInfoParameter;
                _sdcParameter.EquipmentParameter.SubCTEQParameter = Parameter.SubCTEQParameter.Clone() as SubCTEQParameter;

                await TaskHelper.TaskRunWithoutToken("EquipmentParam2_UpLoadToPLC", () =>
                {
                    SDCManager.Instance.ParamterManager.UpLoadToPLCUseBuff(_sdcParameter.EquipmentParameter.AlignOtherItem);

                    if (_sdcParameter.SDCSizeChangeParameter.CurrentFrame.WaferSize == EWaferSize.Inch_8)
                    {
                        SDCManager.Instance.ParamterManager.UpLoadToPLCUseBuff(_sdcParameter.EquipmentParameter.EquipmentInfoItem,
                           nameof(Parameter.EquipmentInfoItem.AirCurtainPassagePos_Inch12),
                           nameof(Parameter.EquipmentInfoItem.AirCurtainStartPos_Inch12));

                    }
                    else
                    {
                        SDCManager.Instance.ParamterManager.UpLoadToPLCUseBuff(_sdcParameter.EquipmentParameter.EquipmentInfoItem,
                            nameof(Parameter.EquipmentInfoItem.AirCurtainPassagePos_Inch8),
                            nameof(Parameter.EquipmentInfoItem.AirCurtainStartPos_Inch8));
                    }

                    SDCManager.Instance.ParamterManager.UpLoadToPLCUseBuff(_sdcParameter.EquipmentParameter.SubCTEQParameter);
                    SDCManager.Instance.ParamterManager.UpLoadToPLCUseBuff(_visionSetting.HighItem);
                });

                ParameterManager.Instance.UpdateSystemParamter(_sdcParameter.EquipmentParameter);
                ParameterManager.Instance.UpdateSystemParamter(_visionSetting);

                _sdcParameter.EquipmentParameter.Write();
                _visionSetting.Write();

                LogService.LogInfoProcess($"DMW,设备参数2,OK");

                var rotateCenter = Algorithm.Instance.GetPlateRotateCenterRealPos();

                //根据旋转中心和系统参数更新刀和相机偏移X000
                _sdcParameter.OffsetParameter.BladeToCameraOffsetX1 = _sdcParameter.EquipmentParameter.EquipmentInfoItem.BladeToBaseTableCenterX - rotateCenter.X;
                _sdcParameter.OffsetParameter.Write();
                ParameterManager.Instance.UpdateSystemParamter(_sdcParameter.OffsetParameter);

                ParameterManager.Instance.CalcSharpenSurplus();
                LogService.LogShowString("设备参数2保存成功");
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

        #region 页面跳转

        /// <summary>
        /// 跳转至设备参数界面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void EquipmentParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.EQPParam);
        }

        /// <summary>
        /// 跳转至设备参数3界面
        /// </summary>
        /// <param name="sender">UI</param>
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
        /// 返回项目维护界面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Goback(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ProjectMaintHome);
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 界面加载事件
        /// </summary>
        protected override void OnViewLoaded()
        {
#if SDC_1D
            Is1D = Visibility.Visible;
#endif

            //进入页面重新加载参数
            Parameter = _sdcParameter.EquipmentParameter.Clone() as EquipmentParameter;
            AlignSetUpItem = Parameter.AlignOtherItem;
            EquipmentInfoItem = Parameter.EquipmentInfoItem;

            _visionSetting = _paramList.GetParameter<VisionSetting>();
            CameraFocusItem = _visionSetting.HighItem;
            RouterHelper.FootVM.NoShowToolBox();
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
