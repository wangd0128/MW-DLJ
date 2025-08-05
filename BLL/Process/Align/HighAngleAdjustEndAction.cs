using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.Data.ProcessData;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.FullAutoMotion.Interfaces;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MwFramework.Procedure;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.BLL.Process.InputType;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using Stylet;
using StyletIoC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.Align
{
    /// <summary>
    /// 高倍角度拉直流程初始化 1：视觉参数配置 2：终止流程
    /// </summary>
    [Inject("HighAngleAdjustEnd")]
    public class HighAngleAdjustEndAction : SimpEnumProcedure
    {
        [Inject]
        public IGetProcessPara GetProcessPara { get; set; }

        [Inject]
        public IGroupService GroupService { get; set; }

        /// <summary>
        /// 流程中使用数据
        /// </summary>
        private ProcessTempData _tempData;

        protected override IEnumerable ExecuteEnumerable()
        {
            LogService.LogDebugInfo("流程引擎-HighAngleAdjustEndState-Start");

            yield return null;

            _tempData = IoC.Get<ProcessTempData>();

            AlignInfoRecipe alignInfoRecipe = GetProcessPara.GetAlignInfoRecipe();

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

            double ch1QLevel = _tempData.GetChannelScore(EChannelType.CH1);
            double ch2QLevel = _tempData.GetChannelScore(EChannelType.CH2);
            double ch3QLevel = _tempData.GetChannelScore(EChannelType.CH3);
            double ch4QLevel = _tempData.GetChannelScore(EChannelType.CH4);

            if (alignInfoRecipe != null)
            {
                HighAngleAlignInfoRecipe highAngleAlignInfoRecipe = alignInfoRecipe.HighAngleAlignInfoItem;

                if (highAngleAlignInfoRecipe != null)
                {
                    CHAngleItem chAngleItem = _tempData.CHAlignDic.Find(w => !w.IsAligned);

                    if (chAngleItem == null)
                    {
                        _tempData.LogAlignTime(false, true);

                        _tempData.RefreshAlignResult(true);

                        if (_tempData.OperationType == ProcessOpType.Align || _tempData.OperationType == ProcessOpType.AlignVertify)
                        {
                            //手动对准动作完成后即认为需重新生成切割数据
                            var cutHelper = IoC.Get<CutHelper>();
                            if (cutHelper.CutCmdData != null)
                            {
                                LogService.LogDebugInfo("对准动作完成后清除历史切割数据");

                                cutHelper.CutPosData.ClearCHCutlineData();
                            }

                            //手动操作中自动对位对位完成后进入End
                            SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(false);

                            _tempData.OnAlignStepEvent.Reset();

                            _tempData.LogAlignTime(false, true);

                            LogService.LogInfoProcess($"ALI,{recipePath},{_tempData.AlignTime:f0},{_tempData.LowAngleAdjustScore:f0},{ch1QLevel:f0},{ch2QLevel:f0},{ch3QLevel:f0},{ch4QLevel:f0},OK");
                            SDCManager.Instance.CimService.AlignmentEnd((int)ch1QLevel, (int)ch2QLevel, (int)ch3QLevel, (int)ch4QLevel, 0, 0, 0, 0, 0, 0);

                            LogService.LogDebugInfo("流程引擎-HighAngleAdjustEndState-TerminateEvent-End");

                            yield return null;

                            PublishEvent(4);
                            yield break;
                        }
                        else if (_tempData.OperationType == ProcessOpType.AutoCut)
                        {
                            FunctionSelectParameterItem functionSelectItem = SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item;
                            SDCManager.Instance.CimService.AlignmentEnd((int)ch1QLevel, (int)ch2QLevel, (int)ch3QLevel, (int)ch4QLevel, 0, 0, 0, 0, 0, 0);

                            //判断切割功能是否启用
                            if (!functionSelectItem.CutIsWork)
                            {
                                SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(false);

                                LogService.LogDebugInfo("流程引擎-HighAngleAdjustEndState-UnloadEvent-End");

                                yield return null;

                                PublishEvent(6);
                                yield break;
                            }
                            else
                            {
                                //进入切割流程
                                SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(false);

                                CuttingEnterInput singleCutInput = new CuttingEnterInput(CutActionType.AutoCut, null);

                                _tempData.OnAlignStepEvent.Reset();

                                _tempData.LogAlignTime(false, true);

                                LogService.LogInfoProcess($"ALI,{recipePath},{_tempData.AlignTime:f0},{_tempData.LowAngleAdjustScore:f0},{ch1QLevel:f0},{ch2QLevel:f0},{ch3QLevel:f0},{ch4QLevel:f0},OK");
                                SDCManager.Instance.CimService.AlignmentEnd((int)ch1QLevel, (int)ch2QLevel, (int)ch3QLevel, (int)ch4QLevel, 0, 0, 0, 0, 0, 0);

                                LogService.LogDebugInfo("流程引擎-HighAngleAdjustEndState-CuttingEvent-End");

                                yield return null;

                                PublishEvent(3, singleCutInput);
                                yield break;
                            }
                        }
                    }
                    else
                    {
                        chAngleItem.SetCurrentCHDone();
                    }

                    if (_tempData.CHAlignDic.All(w => w.IsAligned))
                    {
                        _tempData.RefreshAlignResult(true);

                        if (_tempData.OperationType == Models.EnumType.ProcessOpType.Align)
                        {
                            //手动对准动作完成后即认为需重新生成切割数据
                            var cutHelper = IoC.Get<CutHelper>();
                            if (cutHelper.CutCmdData != null)
                            {
                                LogService.LogDebugInfo("对准动作完成后清除历史切割数据");

                                cutHelper.CutPosData.ClearCHCutlineData();
                            }

                            //手动操作中自动对位对位完成后进入End
                            SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(false);

                            _tempData.OnAlignStepEvent.Reset();

                            _tempData.LogAlignTime(false, true);

                            LogService.LogInfoProcess($"ALI,{recipePath},{_tempData.AlignTime:f0},{_tempData.LowAngleAdjustScore:f0},{ch1QLevel:f0},{ch2QLevel:f0},{ch3QLevel:f0},{ch4QLevel:f0},OK");
                            SDCManager.Instance.CimService.AlignmentEnd((int)ch1QLevel, (int)ch2QLevel, (int)ch3QLevel, (int)ch4QLevel, 0, 0, 0, 0, 0, 0);

                            LogService.LogDebugInfo("流程引擎-HighAngleAdjustEndState-TerminateEvent-End");

                            yield return null;

                            PublishEvent(4);
                            yield break;
                        }
                        else if (_tempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
                        {
                            FunctionSelectParameterItem functionSelectItem = SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item;

                            //判断切割功能是否启用
                            if (!functionSelectItem.CutIsWork)
                            {
                                SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(false);

                                _tempData.LogAlignTime(false, true);

                                LogService.LogInfoProcess($"ALI,{recipePath},{_tempData.AlignTime:f0},{_tempData.LowAngleAdjustScore:f0},{ch1QLevel:f0},{ch2QLevel:f0},{ch3QLevel:f0},{ch4QLevel:f0},OK");
                                SDCManager.Instance.CimService.AlignmentEnd((int)ch1QLevel, (int)ch2QLevel, (int)ch3QLevel, (int)ch4QLevel, 0, 0, 0, 0, 0, 0);

                                LogService.LogDebugInfo("流程引擎-HighAngleAdjustEndState-UnloadEvent-End");

                                yield return null;

                                PublishEvent(6);
                                yield break;
                            }
                            else
                            {
                                SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(false);

                                _tempData.OnAlignStepEvent.Reset();

                                _tempData.LogAlignTime(false, true);

                                LogService.LogInfoProcess($"ALI,{recipePath},{_tempData.AlignTime:f0},{_tempData.LowAngleAdjustScore:f0},{ch1QLevel:f0},{ch2QLevel:f0},{ch3QLevel:f0},{ch4QLevel:f0},OK");
                                SDCManager.Instance.CimService.AlignmentEnd((int)ch1QLevel, (int)ch2QLevel, (int)ch3QLevel, (int)ch4QLevel, 0, 0, 0, 0, 0, 0);

                                CuttingEnterInput singleCutInput = new CuttingEnterInput(CutActionType.AutoCut, null);

                                LogService.LogDebugInfo("流程引擎-HighAngleAdjustEndState-CuttingEvent-End");

                                yield return null;

                                PublishEvent(3, singleCutInput);
                                yield break;
                            }
                        }
                    }

                    LogService.LogDebugInfo("流程引擎-HighAngleAdjustEndState-NextEvent-End");

                    yield return null;

                    PublishEvent(1);
                    yield break;
                }
            }

            SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(false);

            LogService.LogDebugInfo("流程引擎-HighAngleAdjustEndState-TerminateEvent-End");

            yield return null;

            PublishEvent(2);
            yield break;
        }
    }
}
