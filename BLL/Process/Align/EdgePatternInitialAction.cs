using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MwFramework.Procedure;
using System.Collections;
using Maxwell.SemiFramework.Models.FullAutoMotion.Interfaces;
using Maxwell.SemiFramework.Data.Recipes;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.Data.ProcessData;
using MXSDC2023.Models.Parameter.Recipe;
using Maxwell.SemiFramework.Models.Helper;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.Parameter.System;
using System.Windows;
using MXSDC2023.BLL.Process.InputType;
using MXSDC2023.Models.EnumType;
using Maxwell.SemiFramework.Data.SemiTermDef;
using System.Data.Common;
using MXSDC2023.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.Models.Parameter;
using System.IO;

namespace MXSDC2023.BLL.Process.Align
{
    /// <summary>
    /// 边缘识别流程初始化 1：视觉参数配置 2：终止流程
    /// </summary>
    [Inject("EdgePatternInitial")]
    public class EdgePatternInitialAction : SimpEnumProcedure
    {
        [Inject]
        public IGetProcessPara GetProcessPara { get; set; }

        [Inject]
        public IGroupService GroupService { get; set; }

        /// <summary>
        /// 视觉配置参数
        /// </summary>
        private VisionPrepareItem _visionPrepareItem;

        /// <summary>
        /// 执行语句
        /// </summary>
        /// <returns>结果</returns>
        protected override IEnumerable ExecuteEnumerable()
        {
            LogService.LogDebugInfo("流程引擎-EdgePatternInitialState-Start");

            yield return null;

            //进入对准流程时 判断加工计数是否正常计数
            var cutHelper = IoC.Get<CutHelper>();

            if (cutHelper.CutPosData.CurrentProductId == 0)
            {
                cutHelper.CutPosData.CurrentProductId++;
            }

            //判断当前流程是否启用边缘识别
            RecipeInfoItem recipeInfoItem = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;

            var processTempData = IoC.Get<ProcessTempData>();

            processTempData.OnAlignStepEvent.Reset();

            AlignProcedureHelper.Instance.ResetStepData(EAlignProcessStep.EdgePattern);

            double stepCH1 = recipeInfoItem.Ch1Index;
            double stepCH2 = recipeInfoItem.Ch2Index;

            //匹配当前应用配方
            var paramList = IoC.Get<IParameterManager>() as IParamList;
            var recipes = paramList.GetParameter<Recipes>();
            RecipeItem recipeItem = recipes.Items.Find(x => x.PPID == recipes.CurrentRecipeName);

            string recipeParentPath = "Recipes";

            if (recipeItem != null)
            {
                recipeParentPath = recipeItem.ParentPath;
            }

            string recipePath = Path.Combine(recipeParentPath, Path.GetFileName(IoC.Get<IRecipeService>().CurApplyRecipePath));
            int layerIndex = SDCManager.Instance.DeviceManager.CassetteControl.CassetteFloorStatusCollection.FindIndex(w => w == Device.PLC.FloorStatus.切割中 || w == Device.PLC.FloorStatus.切割对位中);
            LogService.LogInfoProcess($"PRO,{recipePath},{recipeInfoItem.RecipeName},{(layerIndex == -1 ? 1 : layerIndex + 1)},{stepCH1:f5},{stepCH2:f5},{recipeInfoItem.WaferShape},{recipeInfoItem.ODiameter:f5}");

            //判断是否进行对准功能
            FunctionSelectParameterItem functionSelectItem = SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item;
            if (!functionSelectItem.AlignIsWork)
            {
                //判断切割功能是否启用
                if (!functionSelectItem.CutIsWork)
                {
                    LogService.LogDebugInfo("流程引擎-EdgePatternInitialState-UnloadEvent-End");

                    yield return null;

                    PublishEvent(6);
                    yield break;
                }
                else
                {
                    //对准不启用时需赋值默认值
                    RefreshAlignData();

                    CuttingEnterInput singleCutInput = new CuttingEnterInput(CutActionType.AutoCut, null);

                    LogService.LogDebugInfo("流程引擎-EdgePatternInitialState-CuttingEvent-End");

                    yield return null;

                    PublishEvent(4, singleCutInput);
                    yield break;
                }
            }
            else
            {
                SDCManager.Instance.DeviceManager.PLCControler.SetAlignStatus();

                //开始记录对位时间 对位启用时
                processTempData.LogAlignTime(true);

                if (!recipeInfoItem.IsEdgeEnable)
                {
                    AlignProcedureHelper.Instance.ResetData();

                    processTempData.OnAlignStepEvent.Set(SDCManager.Instance.DeviceManager.Camera_Low.Id);

                    yield return null;

                    LogService.LogDebugInfo("流程引擎-EdgePatternInitialState-SkipEvent-End");

                    yield return null;

                    PublishEvent(3);
                    yield break;
                }

                AlignInfoRecipe alignInfoRecipe = GetProcessPara.GetAlignInfoRecipe();

                if (alignInfoRecipe != null)
                {
                    EdgePatternInfoRecipe edgePatternInfoRecipe = alignInfoRecipe.EdgePatternInfoRecipe;

                    if (edgePatternInfoRecipe != null)
                    {
                        HardwareDevice device = DeviceManager.Instance.GetLowHighDeviceGroup(true);
                        double exposure = edgePatternInfoRecipe.Exposure;
                        double gain = edgePatternInfoRecipe.Gain;

                        ObservableCollectionExtension<LightConfigItem> lightConfig = edgePatternInfoRecipe.LightConfigItemCollection;
                        int nextProcedureStep = 3;

                        _visionPrepareItem = new VisionPrepareItem(device, exposure, gain, lightConfig, nextProcedureStep);

                        AlignProcedureHelper.Instance.ResetData();

                        processTempData.OnAlignStepEvent.Set(SDCManager.Instance.DeviceManager.Camera_Low.Id);

                        LogService.LogDebugInfo("流程引擎-EdgePatternInitialState-NextEvent-End");

                        yield return null;

                        PublishEvent(1, _visionPrepareItem);
                        yield break;
                    }
                }

                LogService.LogDebugInfo("流程引擎-EdgePatternInitialState-TerminateEvent-End");

                yield return null;

                PublishEvent(2);
                yield break;
            }
        }

        /// <summary>
        /// 不启用对准时以默认值更新数据
        /// </summary>
        private void RefreshAlignData()
        {
            //获取台盘中心作为晶圆中心 晶圆中心作为切割位置
            Point waferCenter = Algorithm.Instance.GetPlateRotateCenterRealPos();

            if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.CutMode == CutMode.A || SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.A_UP)
            {
                foreach (var item in SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList)
                {
                    if (item.WaferChannel == EChannelType.CH1)
                    {
                        item.AngleOffset = 0 - item.Angle;
                    }
                    else if (item.WaferChannel == EChannelType.CH2)
                    {
                        item.AngleOffset = 90 - item.Angle;
                    }

                    SDCManager.Instance.SetCHFirstPos(item.WaferChannel, new Point(waferCenter.X, waferCenter.Y), true);
                }
            }
            else
            {
                foreach (var item in SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem.ChannelInfoItemList)
                {
                    item.AngleOffset = 0;
                    var indexCHParameter = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic()[item.WaferChannel];

                    if (indexCHParameter != null)
                    {
                        item.AngleOffset = indexCHParameter.ThetaValue - item.Angle;
                    }

                    SDCManager.Instance.SetCHFirstPos(item.WaferChannel, new Point(waferCenter.X, waferCenter.Y), true);
                }
            }

            SDCManager.Instance.ProcessData.SetLowCalibOffset(0, 0);

            //更新配方内数据 修正完角度后需保存
            var paramList = IoC.Get<IParameterManager>() as IParamList;
            paramList.Write(SDCManager.Instance.ParamterManager.Parameter.WaferInfoItem);
        }
    }
}
