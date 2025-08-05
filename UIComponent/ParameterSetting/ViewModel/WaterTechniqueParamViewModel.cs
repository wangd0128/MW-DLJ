using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ParameterSetting.ViewModel
{
    /// <summary>
    /// 水工艺参数
    /// </summary>
    public class WaterTechniqueParamViewModel : Screen, IPage
    {
        #region Fields

        private ParameterManager _parameterManager;
        private WaterProcessParameters _waterProcessParameters;
        private CutWaterSetUpItem _generalCuttingWaterParameters;
        private PressureThresholdParameterItem _pressureThresholdParam;
        private bool _pageEnable = true;

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "WaterTechniqueParam";

        /// <summary>
        /// 动作设定参数
        /// </summary>
        public WaterProcessParameters WaterProcessParameters
        {
            get
            {
                return _waterProcessParameters;
            }

            set
            {
                _waterProcessParameters = value;
                OnPropertyChanged(nameof(WaterProcessParameters));
            }
        }

        /// <summary>
        /// 通用切割水参数
        /// </summary>
        public CutWaterSetUpItem GeneralCuttingWaterParameters
        {
            get
            {
                return _generalCuttingWaterParameters;
            }

            set
            {
                _generalCuttingWaterParameters = value;
                OnPropertyChanged(nameof(GeneralCuttingWaterParameters));
            }
        }

        /// <summary>
        /// 传感器阈值参数下限
        /// </summary>
        public PressureThresholdParameterItem PressureThresholdParam
        {
            get => _pressureThresholdParam;
            set
            {
                _pressureThresholdParam = value;
                OnPropertyChanged(nameof(PressureThresholdParam));
            }
        }

        /// <summary>
        /// 页面显示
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
        public WaterTechniqueParamViewModel()
        {
            _parameterManager = SDCManager.Instance.ParamterManager;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public async void SaveData(object sender, RoutedEventArgs e)
        {
            try
            {
                PageEnable = false;
                LogService.LogShowString("参数保存中，请勿操作！");

                _parameterManager.Parameter.WashSetting.Item.WaterProcessParameters.UpdatePartParameter(WaterProcessParameters);
                _parameterManager.Parameter.WashSetting.Item.CutWaterSetUpItem.UpdatePartParameter(GeneralCuttingWaterParameters);

                _parameterManager.Parameter.WashSetting.Item.WaterProcessParameters = WaterProcessParameters.Clone() as WaterProcessParameters;
                _parameterManager.Parameter.WashSetting.Item.CutWaterSetUpItem = GeneralCuttingWaterParameters.Clone() as CutWaterSetUpItem;
                _parameterManager.Parameter.WashSetting.WriteAndCimReport();

                LogService.LogInfoProcess($"DMW,水工艺参数,OK");

                await TaskHelper.TaskRunWithoutToken("WaterTechniqueParam_SaveData", () =>
                {
                    //判定当前配方中选择是否为通用清洗参数
                    if (_parameterManager.Parameter.RecipeInfoItem.IsGeneralCutWater)
                    {
                        _parameterManager.UpLoadToPLC(_parameterManager.Parameter.WashSetting.Item.CutWaterSetUpItem);
                    }

                    //水参数动作设定单独下发
                    var item = _parameterManager.Parameter.WashSetting.Item.WaterProcessParameters;
                    string code = Convert.ToInt32(item.Iding_CutWater).ToString() + Convert.ToInt32(item.AutoStart_CutWater) + Convert.ToInt32(item.Align_CutWater)
                                + Convert.ToInt32(item.Cut_CutWater) + Convert.ToInt32(item.CutPause_CutWater) + Convert.ToInt32(item.KerfCheck_CutWater) + Convert.ToInt32(item.ToClean_CutWater)
                                + Convert.ToInt32(item.Iding_AirCurtain) + Convert.ToInt32(item.AutoStart_AirCurtain) + Convert.ToInt32(item.Align_AirCurtain) + Convert.ToInt32(item.Cut_AirCurtain)
                                + Convert.ToInt32(item.CutPause_AirCurtain) + Convert.ToInt32(item.KerfCheck_AirCurtain) + Convert.ToInt32(item.ToClean_AirCurtain) + Convert.ToInt32(item.Iding_WaterCurtain)
                                + Convert.ToInt32(item.AutoStart_WaterCurtain) + Convert.ToInt32(item.Align_WaterCurtain) + Convert.ToInt32(item.Cut_WaterCurtain) + Convert.ToInt32(item.CutPause_WaterCurtain)
                                + Convert.ToInt32(item.KerfCheck_WaterCurtain) + Convert.ToInt32(item.ToClean_WaterCurtain);
                    int value = Convert.ToInt32(code, 2);
                    OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("Recipe_63", (float)value);
                });

                LogService.LogShowString("水工艺参数保存成功");
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
            finally
            {
                PageEnable = true;
            }
        }

        public void UnloadView(object sender, RoutedEventArgs e)
        {
            Disregister();
        }

        #region 页面跳转

        /// <summary>
        /// 跳转到动作角度参数页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ActionAngleParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ActionAngleParam);
        }

        /// <summary>
        /// 跳转到信号灯参数页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SignalLampParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.LampParam);
        }

        /// <summary>
        /// 跳转到选配功能页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void OptionalFunctionCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.OptionalFunction);
        }

        /// <summary>
        /// 返回功能选择页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.FunctionSelect);
        }

        /// <summary>
        /// 清洗参数
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GeneralCleaningParamCmd(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.GeneralCleanParam);
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 页面装载
        /// </summary>
        protected override void OnViewLoaded()
        {
            WaterProcessParameters = _parameterManager.Parameter.WashSetting.Item.WaterProcessParameters.Clone() as WaterProcessParameters;
            GeneralCuttingWaterParameters = _parameterManager.Parameter.WashSetting.Item.CutWaterSetUpItem.Clone() as CutWaterSetUpItem;
            PressureThresholdParam = _parameterManager.Parameter.PressureThresholdParam.Item.Clone() as PressureThresholdParameterItem;

            GeneralCuttingWaterParameters.WaterFlowSprayZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_62;
            GeneralCuttingWaterParameters.WaterFlowSprayZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_66;
            Register();

            RouterHelper.FootVM.NoShowToolBox();
        }

        /// <summary>
        /// 事件注册
        /// </summary>
        private void Register()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;
        }

        /// <summary>
        /// 事件注销
        /// </summary>
        private void Disregister()
        {
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
        }

        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_62))
            {
                GeneralCuttingWaterParameters.WaterFlowSprayZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_62;
            }

            if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_66))
            {
                GeneralCuttingWaterParameters.WaterFlowSprayZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_66;
            }
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
