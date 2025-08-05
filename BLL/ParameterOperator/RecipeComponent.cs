using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL.Cim;
using MXSDC2023.Models.Parameter.Recipe;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.ParameterOperator
{
    /// <summary>
    /// 配方组件相关拓展操作（用于项目）
    /// </summary>
    [Export(typeof(IRecipeComponent))]
    public class RecipeComponent : IRecipeComponent
    {
        private IParamList _paramList;

        public RecipeComponent(IParameterManager paraManager)
        {
            _paramList = paraManager as IParamList;
        }

        public void AfterSaveRecipeXml(string recipeName)
        {
            
        }

        /// <summary>
        /// 应用配方
        /// </summary>
        /// <param name="recipeName">配方名</param>
        /// <returns>应用结果</returns>
        public bool Apply(string recipeName)
        {
            SDCManager.Instance.CimService.ProcessProgramChange(recipeName);

            //通用清洗参数变更时，同步更新PLC内清洗参数，此时配方参数尚未应用使用打开的配方参数
            RecipeInfoItem recipeInfoItem = _paramList.GetRecipeOpenParameter<RecipeInfoItem>()?.Parameter as RecipeInfoItem;
            CleaningParamItem cleaningRecipeItem = _paramList.GetRecipeOpenParameter<CleaningParamItem>()?.Parameter as CleaningParamItem;

            ParameterManager.Instance.UpLoadToPLC(cleaningRecipeItem);

            if (!recipeInfoItem.IsGeneralCutWash)
            {
                ParameterManager.Instance.UpLoadToPLC(cleaningRecipeItem.WashRecipeItem);

                float unloadAngle = (float)(SDCManager.Instance.ParamterManager.Parameter.EquipmentParameter.EquipmentInfoItem.CTLoadAngle + float.Parse(cleaningRecipeItem.WashRecipeItem.ExitAngle));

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
            if (recipeInfoItem.IsGeneralCutWater)
            {
                ParameterManager.Instance.UpLoadToPLC(ParameterManager.Instance.Parameter.WashSetting.Item.CutWaterSetUpItem);
            }
            else
            {
                CleaningParamItem cleaningParamItem = _paramList.GetRecipeOpenParameter<CleaningParamItem>().Parameter.Clone() as CleaningParamItem;
                ParameterManager.Instance.UpLoadToPLC(cleaningParamItem.CutWaterRecipeItem);
            }

            //参数应用成功时增加部分参数同步的功能
            WaferInfoRecipe waferInfoRecipe = _paramList.GetRecipeOpenParameter<WaferInfoRecipe>()?.Parameter as WaferInfoRecipe;

            if (recipeInfoItem.CutMode == Models.EnumType.CutMode.A || recipeInfoItem.CutMode == Models.EnumType.CutMode.A_UP)
            {
                //重新进行步进数据同步
                ChannelInfoItem ch1InfoItem = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == EChannelType.CH1);
                ChannelInfoItem ch2InfoItem = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == EChannelType.CH2);

                if (ch1InfoItem != null)
                {
                    ch1InfoItem.Step = recipeInfoItem.Ch1Index;
                }

                if (ch2InfoItem != null)
                {
                    ch2InfoItem.Step = recipeInfoItem.Ch2Index;
                }
            }
            else
            {
                Sub_IndexItem sub_IndexItem = _paramList.GetRecipeOpenParameter<Sub_IndexItem>()?.Parameter as Sub_IndexItem;

                //重新进行步进数据同步
                ChannelInfoItem ch1InfoItem = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == EChannelType.CH1);
                ChannelInfoItem ch2InfoItem = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == EChannelType.CH2);
                ChannelInfoItem ch3InfoItem = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == EChannelType.CH3);
                ChannelInfoItem ch4InfoItem = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == EChannelType.CH4);

                if (ch1InfoItem != null)
                {
                    ch1InfoItem.Step = sub_IndexItem.CH1Parameter.StepTotal;
                }

                if (ch2InfoItem != null)
                {
                    ch2InfoItem.Step = sub_IndexItem.CH2Parameter.StepTotal;
                }

                if (ch3InfoItem != null)
                {
                    ch3InfoItem.Step = sub_IndexItem.CH3Parameter.StepTotal;
                }

                if (ch4InfoItem != null)
                {
                    ch4InfoItem.Step = sub_IndexItem.CH4Parameter.StepTotal;
                }
            }

            //增加刀刃必须值的更新
            if (recipeInfoItem.CutMode == Models.EnumType.CutMode.A || recipeInfoItem.CutMode == Models.EnumType.CutMode.A_UP)
            {
                if (recipeInfoItem.CutMethod != Models.EnumType.CutMethod.Z2)
                {
                    SDCManager.Instance.BladeManager.UpdateBladeNecessaryLength(Models.EnumType.MainAxis.Z1, waferInfoRecipe.TotalThickness, recipeInfoItem.DownLengthZ1);
                }

                if (recipeInfoItem.CutMethod != Models.EnumType.CutMethod.Z1)
                {
                    SDCManager.Instance.BladeManager.UpdateBladeNecessaryLength(Models.EnumType.MainAxis.Z2, waferInfoRecipe.TotalThickness, recipeInfoItem.DownLengthZ2);
                }
            }
            else
            {
                Sub_IndexItem sub_IndexItem = _paramList.GetRecipeOpenParameter<Sub_IndexItem>()?.Parameter as Sub_IndexItem;

                double z1DownLength = sub_IndexItem.GetMinDownLength(Models.EnumType.MainAxis.Z1);
                double z2DownLength = sub_IndexItem.GetMinDownLength(Models.EnumType.MainAxis.Z2);

                if (!double.IsNaN(z1DownLength))
                {
                    SDCManager.Instance.BladeManager.UpdateBladeNecessaryLength(Models.EnumType.MainAxis.Z1, waferInfoRecipe.TotalThickness, z1DownLength);
                }

                if (!double.IsNaN(z2DownLength))
                {
                    SDCManager.Instance.BladeManager.UpdateBladeNecessaryLength(Models.EnumType.MainAxis.Z2, waferInfoRecipe.TotalThickness, z2DownLength);
                }
            }

            //更新预切割数据
            SDCManager.Instance.PreCutManager.ApplyPreCutPorcess(recipeInfoItem.PreCutParam);

            return true;
        }

        public void Copy(RecipeItem recipeItem, string newPath, string oldPath)
        {
            string newRecipeName = System.IO.Path.GetFileName(newPath);

            if (SDCManager.Instance.CimService.IsCimConnected)
            {
                SDCManager.Instance.CimService.RecipeReoprt(newRecipeName);
                SDCManager.Instance.CimService.ProcessProgramCreated(newRecipeName);
            }
        }

        public void Delete(string recipeName)
        {
            if (SDCManager.Instance.CimService.IsCimConnected)
            {
                SDCManager.Instance.CimService.RecipeDelete(recipeName);
            }
        }

        public void New(RecipeItem recipeItem)
        {
            
        }

        public void New(string recipeName, string comment)
        {
            
        }

        public void Open(string recipeName, bool isApply)
        {
            
        }

        public void Save(string recipeName)
        {
            
        }
    }
}
