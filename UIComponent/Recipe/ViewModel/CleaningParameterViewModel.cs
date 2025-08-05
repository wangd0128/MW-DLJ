using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using System.ComponentModel;
using System.Data.Common;
using System.IO;
using System.Windows;

namespace MXSDC2023.UIComponent.Recipe.ViewModel
{
    /// <summary>
    /// 清洗参数VM
    /// </summary>
    public class CleaningParameterViewModel : RecipeTabModelBase<CleaningParamItem>, IPage
    {
        #region Fields

        private IParamList _parameter;
        private ParameterManager _parameterManager;
        private PressureThresholdParameterItem _pressureThresholdParam = new PressureThresholdParameterItem();

        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "CleaningParameter";

        /// <summary>
        /// 传感器阈值参数下限
        /// </summary>
        public PressureThresholdParameterItem PressureThresholdParam
        {
            get => _pressureThresholdParam;
            set
            {
                _pressureThresholdParam = value;
                RaisePropertyChanged(nameof(PressureThresholdParam));
            }
        }
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public CleaningParameterViewModel()
        {
            _parameter = IoC.Get<IParameterManager>() as IParamList;
            _parameterManager = SDCManager.Instance.ParamterManager;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 保存修改
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void SaveData(object sender, RoutedEventArgs e)
        {
            _parameterManager.UpLoadToPLC(Parameter);

            if (!ParameterManager.Instance.Parameter.RecipeInfoItem.IsGeneralCutWash)
            {
                _parameterManager.UpLoadToPLC(Parameter.WashRecipeItem);

                float unloadAngle = (float)(SDCManager.Instance.ParamterManager.Parameter.EquipmentParameter.EquipmentInfoItem.CTLoadAngle + float.Parse(ParameterManager.Instance.Parameter.CleaningRecipeItem.WashRecipeItem.ExitAngle));

                SDCManager.Instance.DeviceManager.PLCControler.SetCleanUnloadAngle(unloadAngle);
            }

            if (!ParameterManager.Instance.Parameter.RecipeInfoItem.IsGeneralCutWater)
            {
                _parameterManager.UpLoadToPLC(Parameter.CutWaterRecipeItem);
            }

            bool compareResult = SDCManager.Instance.ParamterManager.Parameter.CleaningRecipeItem == Parameter;

            var paramList = IoC.Get<IParameterManager>() as IParamList;
            bool compareResult2 = paramList.GetRecipeParameter<CleaningParamItem>() == Parameter;

            SDCManager.Instance.ParamterManager.Parameter.CleaningRecipeItem.UpdatePartRecipeParameter(Parameter);

            //此方法会导致GetRecipeParamter获取的对象被替换为传入对象
            _parameter.Write(Parameter);

            ParameterManager.Instance.UpdateRecipe();

            SDCManager.Instance.ParamterManager.UpdateApplyRecipeParameter(Parameter);

            //参数覆写完成后重新加载界面参数防止参数浅拷贝导致后续修改直接生效的问题
            Parameter = _parameter.GetRecipeOpenParameter<CleaningParamItem>().Parameter.Clone() as CleaningParamItem;

            //记录数据写入成功日志
            LogService.LogInfoProcess($"DMW,清洗参数,OK");
        }

        /// <summary>
        /// 创建初始化参数
        /// </summary>
        /// <returns>默认参数</returns>
        public override CleaningParamItem GetInstance()
        {
            CleaningParamItem recipeProgramInfo = new CleaningParamItem();
            return recipeProgramInfo;
        }

        public void UnloadView(object sender, RoutedEventArgs e)
        {
            Disregister();
        }

        #region 页面跳转

        /// <summary>
        /// 返回切割参数页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.RecipeInfo);
        }

        #endregion
        #endregion

        #region Private Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            PressureThresholdParam = SDCManager.Instance.ParamterManager.Parameter.PressureThresholdParam.Item.Clone() as PressureThresholdParameterItem;
            Parameter = _parameter.GetRecipeOpenParameter<CleaningParamItem>().Parameter.Clone() as CleaningParamItem;

            Parameter.CutWaterRecipeItem.WaterFlowSprayZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_62;
            Parameter.CutWaterRecipeItem.WaterFlowSprayZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_66;
            Register();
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
                Parameter.CutWaterRecipeItem.WaterFlowSprayZ1 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_62;
            }

            if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_66))
            {
                Parameter.CutWaterRecipeItem.WaterFlowSprayZ2 = OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.Data_66;
            }
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
