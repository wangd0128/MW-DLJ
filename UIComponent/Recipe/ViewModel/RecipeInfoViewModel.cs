using Maxwell.CIM.JsonSocketData;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using MaxwellControl.Language;
using MaxwellFramework.Core.Attributes;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device.Motion;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.Load;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.UIHelper;
using Stylet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace MXSDC2023.UIComponent.Recipe.ViewModel
{
    /// <summary>
    /// 切割参数VM
    /// </summary>
    [Singleton]
    public class RecipeInfoViewModel : RecipeTabModelBase<RecipeInfoItem>, IPage
    {
        #region Fields

        private IParamList _parameter;
        private string _enterPage;
        private RecipeItem _recipe;
        private IRecipeService _recipeService;
        private AlarmVMContent _alarmVMContent;
        private BladeManager _bladeManager;
        private ProcessTempData _processTempData;
        private SDCParameter _sdcParameter;
        private CimService _cimService;
        private bool isFromUserInteraction = false;
        private bool _isSaving = false;
        private bool isReadOnly = false;


        #endregion

        #region Porpertys
        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "RecipeInfo";

        /// <summary>
        /// 当前配方
        /// </summary>
        public RecipeItem Recipe
        {
            get => _recipe;
            set
            {
                _recipe = value;
                RaisePropertyChanged("Recipe");
            }
        }

        /// <summary>
        /// 配方信息页是否只读
        /// </summary>
        public bool IsReadOnly
        { 
            get => isReadOnly;
            set
            {
                isReadOnly = value;
                RaisePropertyChanged(nameof(IsReadOnly));
            }
        }
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public RecipeInfoViewModel()
        {
            _recipeService = IoC.Get<IRecipeService>();
            _parameter = IoC.Get<IParameterManager>() as IParamList;
            _bladeManager = SDCManager.Instance.BladeManager;
            _processTempData = SDCManager.Instance.ProcessData;
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _cimService = IoC.Get<CimService>();
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 页面导航触发事件
        /// </summary>
        /// <param name="args">参数</param>
        public void BeforePush(params object[] args)
        {
            try
            {
                isScanWaferReport = false;
                if (args != null && args.Count() > 0)
                {
                    if (args[0] is RecipeItem)
                    {
                        Recipe = args[0] as RecipeItem;
                        _enterPage = args[1].ToString();
                        _alarmVMContent = null;
                    }
                    else if (args[0] is AlarmVMContent)
                    {
                        _alarmVMContent = args[0] as AlarmVMContent;
                        _enterPage = args[1].ToString();
                    }
                    else
                    {
                        _enterPage = args[0].ToString();
                        _alarmVMContent = null;
                    }
                    IsReadOnly = args.Length > 2 && args[2] is bool boolValue ? boolValue : false;
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 保存参数
        /// </summary>
        public void SaveData()
        {
            if (_isSaving)
            {
                return;
            }
            _isSaving = true;
            Task.Run(() =>
            {
                Stopwatch sw = new Stopwatch();
                try
                {
                    sw.Start();
                    LogService.LogDebugInfo("save start");
                    if (Parameter.CutMode == CutMode.A || Parameter.CutMode == CutMode.A_UP)
                    {
                        if (Parameter.CutMethod == CutMethod.Dual)
                        {
                            if (Parameter.DownLengthZ1 != Parameter.DownLengthZ2)
                            {
                                LogService.LogShowString("参数应用失败，Daul 模式下，Z1刀片高度和Z2刀片高度必须一致！");
                                return;
                            }
                        }
                    }
                    if (Parameter.PreCutParam == string.Empty)
                    {
                        LogService.LogShowString("参数应用失败，请先选择预切割参数");
                        return;
                    }

                    if (Parameter.BladeMatchingEnabled && (string.IsNullOrEmpty(Parameter.BladeSelectedNameZ1) || string.IsNullOrEmpty(Parameter.BladeSelectedNameZ2)))
                    {
                        LogService.LogShowString("刀片匹配启用，刀片型号不能为空!");
                        return;
                    }

                    // 修改配方名称
                    if (Parameter.RecipeName != Recipe.RecipeName)
                    {
                        _recipeService.RenameRecipeName(Recipe, Parameter.RecipeName, true);
                    }

                    SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.UpdatePartRecipeParameter(Parameter);

                    //通用清洗参数变更时，同步更新PLC内清洗参数
                    if (!Parameter.IsGeneralCutWash)
                    {
                        ParameterManager.Instance.UpLoadToPLC(ParameterManager.Instance.Parameter.CleaningRecipeItem.WashRecipeItem);

                        float unloadAngle = (float)(SDCManager.Instance.ParamterManager.Parameter.EquipmentParameter.EquipmentInfoItem.CTLoadAngle + float.Parse(ParameterManager.Instance.Parameter.CleaningRecipeItem.WashRecipeItem.ExitAngle));

                        SDCManager.Instance.DeviceManager.PLCControler.SetCleanUnloadAngle(unloadAngle);
                    }
                    else
                    {
                        ParameterManager.Instance.UpLoadToPLC(ParameterManager.Instance.Parameter.WashSetting.Item.WashSetUpItem);

                        float unloadAngle = (float)(SDCManager.Instance.ParamterManager.Parameter.EquipmentParameter.EquipmentInfoItem.CTLoadAngle + float.Parse(ParameterManager.Instance.Parameter.WashSetting.Item.WashSetUpItem.ExitAngle));

                        SDCManager.Instance.DeviceManager.PLCControler.SetCleanUnloadAngle(unloadAngle);
                    }

                    //若未勾选“通用切割水参数”，则保存时自动下发“清洗参数3.1.4”内的切割水参数；
                    //若勾选，则保存时自动下发“通用清洗参数（5.1.5)”内的流量设定参数。
                    if (Parameter.IsGeneralCutWater)
                    {
                        ParameterManager.Instance.UpLoadToPLC(ParameterManager.Instance.Parameter.WashSetting.Item.CutWaterSetUpItem);
                    }
                    else
                    {
                        CleaningParamItem cleaningParamItem = _parameter.GetRecipeOpenParameter<CleaningParamItem>().Parameter.Clone() as CleaningParamItem;
                        ParameterManager.Instance.UpLoadToPLC(cleaningParamItem.CutWaterRecipeItem);
                    }


                    //if (_sdcParameter.RecipeInfoItem.Ch1IndexShow != _sdcParameter.RecipeInfoItem.Ch1Index &&
                    //   Math.Round(_sdcParameter.RecipeInfoItem.Ch1IndexShow, 4, MidpointRounding.AwayFromZero) 
                    //   != Math.Round(_sdcParameter.RecipeInfoItem.Ch1Index, 4, MidpointRounding.AwayFromZero))
                    //{
                    //    _sdcParameter.RecipeInfoItem.Ch1Index = Parameter.Ch1IndexShow;
                    //}

                    //if (_sdcParameter.RecipeInfoItem.Ch2IndexShow != _sdcParameter.RecipeInfoItem.Ch2Index &&
                    //    Math.Round(_sdcParameter.RecipeInfoItem.Ch2IndexShow, 4, MidpointRounding.AwayFromZero) 
                    //    != Math.Round(_sdcParameter.RecipeInfoItem.Ch2Index, 4, MidpointRounding.AwayFromZero))
                    //{
                    //    _sdcParameter.RecipeInfoItem.Ch2Index = Parameter.Ch2IndexShow;
                    //}
                    //_parameter.Write(_sdcParameter.RecipeInfoItem);
                    //TODO:此处同步修改晶圆信息内参数
                    WaferInfoRecipe waferInfoRecipe = _parameter.GetRecipeOpenParameter<WaferInfoRecipe>().Parameter as WaferInfoRecipe;

                    waferInfoRecipe.WaferThickness = Parameter.WorkThickness;
                    waferInfoRecipe.FilmThickness = Parameter.TapeThickness;
                    waferInfoRecipe.TotalThickness = Parameter.TapeThickness + Parameter.WorkThickness;
                    waferInfoRecipe.Diameter = Parameter.ODiameter;

                    if (waferInfoRecipe.ChannelInfoItemList.Count() == 0)
                    {
                        waferInfoRecipe.Initial(4);
                    }

                    waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH1).Step = Parameter.Ch1Index;
                    waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH2).Step = Parameter.Ch2Index;

                    if (Parameter.CutMode == CutMode.A || Parameter.CutMode == CutMode.A_UP)
                    {
                        var ch1Param = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH1);
                        var ch2Param = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH2);

                        var ch3Param = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH3);

                        if (ch3Param != null)
                        {
                            waferInfoRecipe.ChannelInfoItemList.Remove(ch3Param);
                            //ch3Param.IsCHUsed = false;
                        }

                        var ch4Param = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH4);

                        if (ch4Param != null)
                        {
                            waferInfoRecipe.ChannelInfoItemList.Remove(ch4Param);
                            //ch4Param.IsCHUsed = false;
                        }
                    }
                    else
                    {
                        // subindex下ch1ch2默认开启
                        Sub_IndexItem sub_IndexItem = _parameter.GetRecipeOpenParameter<Sub_IndexItem>()?.Parameter as Sub_IndexItem;
                        sub_IndexItem.CH1Parameter.EnableCH = true;
                        sub_IndexItem.CH2Parameter.EnableCH = true;


                        var ch3Param = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH3);

                        if (ch3Param != null)
                        {
                            ch3Param.IsCHUsed = true;
                        }

                        var ch4Param = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH4);

                        if (ch4Param != null)
                        {
                            ch4Param.IsCHUsed = true;
                        }
                        IoC.Get<IEventAggregator>().Publish(new RefreshCutModeEventArgs(CutMode.Sub_Index, true));
                    }

#if Inch_8
                    waferInfoRecipe.WaferSize = Parameter.OWaferSize == Models.EnumType.EWaferSize.Inch_12 ? Maxwell.SemiFramework.Data.SemiTermDef.EWaferSize.Inch_8 : Maxwell.SemiFramework.Data.SemiTermDef.EWaferSize.Inch_6;
#else
                waferInfoRecipe.WaferSize = Parameter.OWaferSize == Models.EnumType.EWaferSize.Inch_12 ? Maxwell.SemiFramework.Data.SemiTermDef.EWaferSize.Inch_12 : Maxwell.SemiFramework.Data.SemiTermDef.EWaferSize.Inch_8;
#endif
                    _parameter.Write(waferInfoRecipe);

                    // 更新刀片必需值
                    var thickness = Parameter.WorkThickness + Parameter.TapeThickness;

                    if (Parameter.CutMode == CutMode.A || Parameter.CutMode == CutMode.A_UP)
                    {
                        if (Parameter.CutMethod != CutMethod.Z2)
                        {
                            SDCManager.Instance.BladeManager.UpdateBladeNecessaryLength(MainAxis.Z1, thickness, Parameter.DownLengthZ1);
                        }

                        if (Parameter.CutMethod != CutMethod.Z1)
                        {
                            SDCManager.Instance.BladeManager.UpdateBladeNecessaryLength(MainAxis.Z2, thickness, Parameter.DownLengthZ2);
                        }
                    }
                    else
                    {
                        Sub_IndexItem sub_IndexItem = _parameter.GetRecipeOpenParameter<Sub_IndexItem>()?.Parameter as Sub_IndexItem;

                        double z1DownLength = sub_IndexItem.GetMinDownLength(MainAxis.Z1);
                        double z2DownLength = sub_IndexItem.GetMinDownLength(MainAxis.Z2);

                        if (!double.IsNaN(z1DownLength))
                        {
                            SDCManager.Instance.BladeManager.UpdateBladeNecessaryLength(MainAxis.Z1, thickness, z1DownLength);
                        }

                        if (!double.IsNaN(z2DownLength))
                        {
                            SDCManager.Instance.BladeManager.UpdateBladeNecessaryLength(MainAxis.Z2, thickness, z2DownLength);
                        }
                    }

                    // 设定流程使用状态参数中切割参数
                    _processTempData.SetCuttingParameter(EChannelType.CH1, _sdcParameter.RecipeInfoItem.DownLengthZ1, _sdcParameter.RecipeInfoItem.DownLengthZ2, _sdcParameter.RecipeInfoItem.CutSpeed, _sdcParameter.RecipeInfoItem.CutMethod, _sdcParameter.RecipeInfoItem.CutMode, _sdcParameter.RecipeInfoItem.CutDirection, _sdcParameter.AlignInfoItem.AlignModel);
                    _processTempData.SetCuttingParameter(EChannelType.CH2, _sdcParameter.RecipeInfoItem.DownLengthZ1, _sdcParameter.RecipeInfoItem.DownLengthZ2, _sdcParameter.RecipeInfoItem.CutSpeed, _sdcParameter.RecipeInfoItem.CutMethod, _sdcParameter.RecipeInfoItem.CutMode, _sdcParameter.RecipeInfoItem.CutDirection, _sdcParameter.AlignInfoItem.AlignModel);

                    if (Parameter.CutMode == CutMode.Sub_Index)
                    {
                        Dictionary<EChannelType, double> stepDic = new Dictionary<EChannelType, double>();
                        var indexStrArray = _sdcParameter.Sub_IndexItem.ChOrder.ToString().ToCharArray();
                        var subIndexCHParam = _sdcParameter.Sub_IndexItem.GetSubIndexDic();
                        foreach (var item in indexStrArray)
                        {
                            int subIndex = 0;
                            if (int.TryParse(item.ToString(), out subIndex))
                            {
                                var channelType = (EChannelType)(subIndex - 1);

                                //自己启用or有binding并且Binding启用
                                //if (subIndexCHParam[channelType].EnableCH || subIndexCHParam[channelType].BindingCH != "None" && subIndexCHParam[(EChannelType)System.Enum.Parse(typeof(EChannelType), subIndexCHParam[channelType].BindingCH)].EnableCH)

                                //sub下暂时不考虑None
                                if (subIndexCHParam[channelType].EnableCH)
                                {
                                    if ((channelType == EChannelType.CH3 || channelType == EChannelType.CH4) && subIndexCHParam[channelType].BindingCH == "None")
                                        break;
                                    stepDic.Add(channelType, subIndexCHParam[channelType].CutLinesList.Sum(r => r.Step));
                                    _processTempData.SetCuttingParameter(channelType, subIndexCHParam[channelType].CutLinesList[0].Z1CutHight, subIndexCHParam[channelType].CutLinesList[0].Z2CutHight, subIndexCHParam[channelType].CutLinesList[0].Speed, subIndexCHParam[channelType].CutMethod,
                                        Parameter.CutMode, (CutDirection)(int)subIndexCHParam[channelType].CutDirection, _sdcParameter.AlignInfoItem.AlignModel);
                                }
                            }
                            else
                            {
                                throw new Exception($"SubIndex 模式切割顺序转换Int无效，转换值：{item}");
                            }
                        }

                        _processTempData.SetSpindleRev(_sdcParameter.RecipeInfoItem.SpindleRevZ1, _sdcParameter.RecipeInfoItem.SpindleRevZ2);
                        _processTempData.SetCHStep(stepDic, stepDic.Keys.ToList());
                    }
                    else
                    {
                        //普通切割，后续待扩展
                        _processTempData.SetSpindleRev(_sdcParameter.RecipeInfoItem.SpindleRevZ1, _sdcParameter.RecipeInfoItem.SpindleRevZ2);
                        Dictionary<EChannelType, double> stepDic = new Dictionary<EChannelType, double>();
                        if (_sdcParameter.RecipeInfoItem.CHOrder == CHOrder.CH1isFirst)
                        {
                            stepDic.Add(EChannelType.CH1, _sdcParameter.RecipeInfoItem.Ch1Index);
                            stepDic.Add(EChannelType.CH2, _sdcParameter.RecipeInfoItem.Ch2Index);
                        }
                        else
                        {
                            stepDic.Add(EChannelType.CH2, _sdcParameter.RecipeInfoItem.Ch2Index);
                            stepDic.Add(EChannelType.CH1, _sdcParameter.RecipeInfoItem.Ch1Index);
                        }

                        _processTempData.SetCHStep(stepDic, stepDic.Keys.ToList());
                    }

                    //更新预切割数据
                    SDCManager.Instance.PreCutManager.ApplyPreCutPorcess(Parameter.PreCutParam);

                    SDCManager.Instance.ParamterManager.UpdateApplyRecipeParameter(Parameter);

                    _recipeService.SaveRecipe();
                    ParameterManager.Instance.UpdateRecipe();

                    //记录数据写入成功日志
                    LogService.LogInfoProcess($"DMW,切割参数1,OK");

                    //CimReport.Instance.SVIDRecipeReport();
                    LogService.LogShowString("切割参数保存成功！");
                    IoC.Get<AutoFocusTiming>().SetFirstWorkpiece();
                    //Parameter = _parameter.GetRecipeOpenParameter<RecipeInfoItem>()?.Parameter as RecipeInfoItem;

                    InitRecipe();
                    if (_cimService.IsCimConnected)
                    {
                        if (isScanWaferReport)
                        {
                            LogService.LogShowString("已给CIM发送过CarrierID，如需再次发送请重新进入此页面");
                            return;
                        }
                        isScanWaferReport = true;
                        // 单片上料完成给cim发送id和当前片在料盒中的层数
                        var prgInfo = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;
                        string CarrierID = prgInfo.RecipeName;
                        _cimService.ScanWaferReport(CarrierID);
                        //_cimService.WaitScanWaferReport();
                        //if (_cimService.GetScanWaferReportResult() == eReturnCode.NG)
                        //{                       
                        //    LogService.LogShowString($"10s内CarrierID-CIM验证结果失败");
                        //}
                        //else
                        //{
                        //    LogService.LogInfoProcess(string.Format("CarrierID上报结果-ScanWaferReportResult-OK"));
                        //}
                    }

                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    sw.Stop();
                    LogService.LogDebugInfo($"save end {sw.ElapsedMilliseconds}");
                    _isSaving = false;
                }

            });
        }

        private bool isScanWaferReport = false;

        /// <summary>
        /// 创建初始化参数
        /// </summary>
        /// <returns>默认参数</returns>
        public override RecipeInfoItem GetInstance()
        {
            RecipeInfoItem recipeProgramInfo = new RecipeInfoItem();
            return recipeProgramInfo;
        }


        /// <summary>
        /// CutMethod选中事件处理函数
        /// </summary>
        /// <param name="sender">combobox</param>
        /// <param name="e">e</param>
        public void CutMethodSelectionChanged(object sender, EventArgs e)
        {
            if (isFromUserInteraction)
            {
                //[bugfix]-[B3590] 修复切换到dual模式时，Z2没有随Z1变化的问题
                ComboBox cbx = sender as ComboBox;
                if (cbx.SelectedIndex < 0) return;
                if (cbx.SelectedValue == null) return;

                CutMethod selectedMtd = (CutMethod)cbx.SelectedValue;
                if (selectedMtd == CutMethod.Dual)
                {
                    if (Parameter.DownLengthZ2 != Parameter.DownLengthZ1)
                        Parameter.DownLengthZ2 = Parameter.DownLengthZ1;
                }
            }
        }

        #region 页面跳转

        /// <summary>
        /// 切割参数2
        /// </summary>
        public void RecipeInfo2Cmd()
        {
            RouterHelper.Jump(RouterHelper.RecipeInfo2);
        }

        /// <summary>
        /// 对准参数
        /// </summary>
        public void WaferAlignParameterCmd()
        {
            RouterHelper.Jump(RouterHelper.SemiAlignPara);
        }

        /// <summary>
        /// 清洗参数
        /// </summary>
        public void CleaningParameterCmd()
        {
            RouterHelper.Jump(RouterHelper.CleaningParam);
        }

        /// <summary>
        /// Sub_Index
        /// </summary>
        public void SubIndexCmd()
        {
            RouterHelper.Jump(RouterHelper.Sub_Index);
        }

        /// <summary>
        /// 预切割
        /// </summary>
        public void PreCutParamCmd()
        {
            var item = SDCManager.Instance.ParamterManager.Parameter.PreCutParameter.PreCutParamList.FirstOrDefault(s => s.Id == Parameter.PreCutParam);
            if (item == null)
            {
                LogService.LogShowString($"不存在预切割程式：{Parameter.PreCutParam},请确认预切割程序集是否包含。");
                return;
            }
            RouterHelper.Jump(RouterHelper.PreCutParam, RouterHelper.RecipeInfo, Parameter.PreCutParam);
        }

        /// <summary>
        /// 刀痕检测
        /// </summary>
        public void KerfCheckCmd()
        {
            RouterHelper.Jump(RouterHelper.KerfCheck);
        }

        /// <summary>
        /// 尺寸测量
        /// </summary>
        public void ManualMeasurementCmd()
        {
            RouterHelper.Jump(RouterHelper.SemiStepMeasure, RouterHelper.RecipeInfo);
        }

        /// <summary>
        /// 厚度测量
        /// </summary>
        public void ThicknessMeasureAction()
        {
            HardwareDevice device = DeviceManager.Instance.GetLowHighDeviceGroup(false);
            ViewStateTransferHelper.IsThicknessMeasureInBlade = false;
            RouterHelper.Jump(RouterHelper.SemiThicknessMeasure, device, Parameter.WorkThickness + Parameter.TapeThickness);
        }

        /// <summary>
        /// 界面拆离事件
        /// </summary>
        public void RecipeViewUnloaded()
        {
            SDCManager.Instance.RefreshBladeIdNotify -= RefreshBladeIdNotify;
        }

        /// <summary>
        /// 返回
        /// </summary>
        public void Goback()
        {
            //if (!string.IsNullOrEmpty(_enterPage))
            //{
            //    switch (_enterPage)
            //    {
            //        case "GoTo":
            //            RouterHelper.GoToPre();
            //            break;
            //        case "Push":
            //            RouterHelper.GoBack();
            //            break;
            //        default:
            //            if (_alarmVMContent!=null)
            //            {
            //                //RouterHelper.Jump(_enterPage, _alarmVMContent);
            //                RouterHelper.GoTo(_enterPage, _alarmVMContent);
            //            }
            //            else
            //            {
            //                RouterHelper.Jump(_enterPage, _jumpContext);
            //            }
            //            break;
            //    }
            //}
            //else
            //{
            //    RouterHelper.GoBack();
            //}
            bool isJumpRecipeList = RouterHelper.PageNameJumpInRecipe == RouterHelper.RecipeList;
            if (RouterHelper.PageNameJumpInRecipe != "")
            {
                RouterHelper.Jump(RouterHelper.PageNameJumpInRecipe);
                RouterHelper.PageNameJumpInRecipe = "";

            }
            else
            {
                RouterHelper.GoBack();
            }

            // 修复从配方列表进入该界面再退出导致Direct快捷引导"切割参数"功能键可用的问题
            if(!isJumpRecipeList)
            {
                RouterHelper.InitialCurrentDirectView();
            }
        }

        #endregion
        #endregion

        #region Private Function

        private void InitRecipe()
        {
            Parameter = _parameter.GetRecipeOpenParameter<RecipeInfoItem>().Parameter as RecipeInfoItem;
            Recipe = _recipeService.SelecedRecipe;
            bool isEnable = _sdcParameter.ManufacturerParameter.PermissionsItem.Item.Permissions.ToList().Find(w => w.ItemName == "边缘识别").Enabled;
            Parameter.IsEdgeEnableVisible = isEnable;
            if (Recipe != null)
            {
                Parameter.RecipePath = Recipe.ParentPath;
                Parameter.RecipePPID = Recipe.PPID;
            }
        }

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            isFromUserInteraction = false;
            InitRecipe();

            SDCManager.Instance.RefreshBladeIdNotify -= RefreshBladeIdNotify;
            SDCManager.Instance.RefreshBladeIdNotify += RefreshBladeIdNotify;
            isFromUserInteraction = true;
            RouterHelper.FootVM.NoShowToolBox();
        }

        private void RefreshBladeIdNotify(string obj)
        {
            Parameter.RecipeName = obj;
        }

        #endregion

        #region Destruct Function

        #endregion

    }
}
