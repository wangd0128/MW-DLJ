using Maxwell.SemiFramework.Data.SemiTermDef;
using MwFramework.Device.DeviceInterface;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Extension;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.ProcessData;
using SemiconductorVisionAlgorithm.SemiParams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MXSDC2023.BLL.Process.Cutting
{
    /// <summary>
    /// 切割位置转换为切割指令
    /// </summary>
    public class CutDataConverterHelper
    {

        /// <summary>
        /// 系统参数
        /// </summary>
        private SDCParameter _parameter;

        /// <summary>
        /// 流程中使用数据
        /// </summary>
        private ProcessTempData _processTempData;

        /// <summary>
        /// 刀片信息
        /// </summary>
        private BladeManager _bladeManager = null;

        /// <summary>
        /// 默认高度
        /// </summary>
        public const float DefaultHight = 2;

        #region NCS 磨刀频率判断使用参数（防止单CH清零）      

        /// <summary>
        /// Z1上次测高开始累计行数（NCS判断频率使用）
        /// </summary>
        private int _z1NCSTotalLinesStart = 0;

        /// <summary>
        ///  Z1上次测高开始累计长度（NCS判断频率使用）
        /// </summary>
        private double _z1NCSTotalLengthStart = 0;

        /// <summary>
        /// Z2上次测高开始累计行数（NCS判断频率使用）
        /// </summary>
        private int _z2NCSTotalLinesStart = 0;

        /// <summary>
        ///  Z2上次测高开始累计长度（NCS判断频率使用）
        /// </summary>
        private double _z2NCSTotalLengthStart = 0;

        /// <summary>
        /// Z1磨刀上次磨刀后累计计数（磨刀判断频率使用）
        /// </summary>
        private int _z1SharpenCountStart = 0;

        /// <summary>
        /// Z2磨刀上次磨刀后累计计数（磨刀判断频率使用）
        /// </summary>
        private int _z2SharpenCountStart = 0;

        /// <summary>
        /// Z1磨刀上次磨刀后累计长度（磨刀判断频率使用）
        /// </summary>
        private double _z1SharpenLengthStart = 0;

        /// <summary>
        /// Z2磨刀上次磨刀后累计长度（磨刀判断频率使用）
        /// </summary>
        private double _z2SharpenLengthStart = 0;

        /// <summary>
        /// Z1上次测高开始累计行数（NCS判断频率使用）
        /// </summary>
        private int _z1NCSTotalLinesStop = 0;

        /// <summary>
        ///  Z1上次测高开始累计长度（NCS判断频率使用）
        /// </summary>
        private double _z1NCSTotalLengthStop = 0;

        /// <summary>
        /// Z2上次测高开始累计行数（NCS判断频率使用）
        /// </summary>
        private int _z2NCSTotalLinesStop = 0;

        /// <summary>
        ///  Z2上次测高开始累计长度（NCS判断频率使用）
        /// </summary>
        private double _z2NCSTotalLengthStop = 0;

        /// <summary>
        /// Z1磨刀上次磨刀后累计计数（磨刀判断频率使用）
        /// </summary>
        private int _z1SharpenCountStop = 0;

        /// <summary>
        /// Z2磨刀上次磨刀后累计计数（磨刀判断频率使用）
        /// </summary>
        private int _z2SharpenCountStop = 0;

        /// <summary>
        /// Z1磨刀上次磨刀后累计长度（磨刀判断频率使用）
        /// </summary>
        private double _z1SharpenLengthStop = 0;

        /// <summary>
        /// Z2磨刀上次磨刀后累计长度（磨刀判断频率使用）
        /// </summary>
        private double _z2SharpenLengthStop = 0;


        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public CutDataConverterHelper()
        {
            _parameter = ParameterManager.Instance.Parameter;
            this._processTempData = IoC.Get<ProcessTempData>();
            _bladeManager = BladeManager.Instance;
        }

        /// <summary>
        /// 切割位置转为指令
        /// </summary>
        /// <param name="cutlineItemList">待切割位置集合</param>
        /// <param name="sharpenOrCut">磨刀或切割</param>
        /// <param name="productId">第几片产品</param>
        /// <param name="isContinueCut">是否为继续切割</param>
        /// <returns>转换后指令集合</returns>
        public List<CutLineCmdItem> GetCutCmdFromPosLists(List<CutLineItem> cutlineItemList, bool sharpenOrCut, int productId,bool isContinueCut)
        {
            try
            {
                //获取两个Y轴 的最小间距
                double shaftSpacing = this.GetShaftSpacing(_processTempData.CurrentChannel);
                var indexCHParameter = _parameter.Sub_IndexItem.GetSubIndexDic()[_processTempData.CurrentChannel];
                int count = cutlineItemList.Count;
                int jumpum_index1 = -1, jumpum_index2 = 0, jumpum_Reverse = 0;
                List<CutLineCmdItem> cutLineList = new List<CutLineCmdItem>();
                int midCount = cutlineItemList.Count / 2;
                if (_processTempData.CutMethod == CutMethod.Dual || _processTempData.CutMethod == CutMethod.Step)
                {
                    //计算跳刀位置
                    for (int i = 0; i < count; i++)
                    {
                        if (_processTempData.CutMethod == CutMethod.Dual)
                        {
                            if (Math.Abs(cutlineItemList[i].GetVisionY(true) - cutlineItemList[count - 1 - i].GetVisionY(true)) < shaftSpacing * 2)
                            {
                                jumpum_index1 = i - 1;
                                jumpum_Reverse = midCount - jumpum_index1;
                                jumpum_index2 = count - i + 1;
                                break;
                            }
                        }
                        else
                        {
                            if (Math.Abs(cutlineItemList[0].GetVisionY(true) - cutlineItemList[i].GetVisionY(true)) >= shaftSpacing)
                            {
                                jumpum_index1 = i;
                                break;
                            }
                        }
                    }

                    if (_processTempData.CutMethod == CutMethod.Step && jumpum_index1 == -1)
                    {
                        jumpum_index1 = count;
                    }
                    //TODO: 是否要报这个警 by黄翔
                    if (_processTempData.CutMethod == CutMethod.Dual && jumpum_index1 == -1)
                    {
                        var handleResult = AlarmManager.Instance.ShowAlarm(Models.EAlarmType.CutDataConverterError, out _);
                        return null;
                    }
                }

                #region 内部变量
                double z1PV = _processTempData.Z1Height;
                double z2PV = _processTempData.Z2Height;
                double z1CutHigh = _parameter.BladeSetupParameter.Z1SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z1SubCTHeightOffset + IoC.Get<AutoHeightDrop>().GetDropHeightOffset(true) - z1PV;
                double z2CutHigh = _parameter.BladeSetupParameter.Z2SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z2SubCTHeightOffset + IoC.Get<AutoHeightDrop>().GetDropHeightOffset(false) - z2PV;
                var cutDirection = _processTempData.CutDirection;

                //Wafer SubIndex计算实际落刀高度
                if (_parameter.RecipeInfoItem.CutMode == CutMode.Sub_Index && (_parameter.AlignInfoItem.AlignModel == EAlignMode.Normal || _parameter.AlignInfoItem.AlignModel == EAlignMode.Micro_Align)
                    && !sharpenOrCut)
                {
                    if (_processTempData.OperationType != ProcessOpType.ManualCut)
                    {
                        cutDirection = indexCHParameter.CutDirection;
                    }
                    
                    var fistSubCHCutParam = indexCHParameter.CutLinesList.FirstOrDefault();
                    z1CutHigh = _parameter.BladeSetupParameter.Z1SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z1SubCTHeightOffset + IoC.Get<AutoHeightDrop>().GetDropHeightOffset(true) - fistSubCHCutParam.Z1CutHight;
                    z1PV = fistSubCHCutParam.Z1CutHight;
                    z2CutHigh = _parameter.BladeSetupParameter.Z2SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z2SubCTHeightOffset + IoC.Get<AutoHeightDrop>().GetDropHeightOffset(false) - fistSubCHCutParam.Z2CutHight;
                    z2PV = fistSubCHCutParam.Z2CutHight;
                }

                //是否执行反向,手动磨刀数据生成时已经反转，此处不进行反转
                if (((cutDirection == CutDirection.Rear && _processTempData.CutMethod != CutMethod.Dual) || _processTempData.CutMethod == CutMethod.Step) && !sharpenOrCut && !isContinueCut)
                {
                    cutlineItemList.Reverse();
                }

                //step模式切割指令要多
                int lineNub = _processTempData.CutMethod == CutMethod.Step ? count + jumpum_index1 : count;
                #endregion

                for (int i = 0; i < lineNub; i++)
                {
                    //判断并设置每个切割道使用的主轴模式
                    switch (_processTempData.CutMethod)
                    {
                        //Z1切割模式
                        case CutMethod.Z1:
                            this.TransformData(indexCHParameter, _processTempData.CutMethod, cutlineItemList, sharpenOrCut, productId, i, midCount, z1CutHigh, z2CutHigh, z1PV, z2PV, ref cutLineList);
                            break;

                        //Z2切割模式
                        case CutMethod.Z2:
                            #region Z2模式数据生成
                            this.TransformData(indexCHParameter, _processTempData.CutMethod, cutlineItemList, sharpenOrCut, productId, i, midCount, z1CutHigh, z2CutHigh, z1PV, z2PV, ref cutLineList);
                            #endregion
                            break;

                        //Dual切割模式
                        case CutMethod.Dual:
                            #region Dual模式数据生成
                            if (cutDirection == CutDirection.Front)
                            {
                                if (i < midCount || lineNub % 2 != 0 && i == midCount)
                                {
                                    this.TransformData(indexCHParameter, _processTempData.CutMethod, cutlineItemList, sharpenOrCut, productId, i, midCount, z1CutHigh, z2CutHigh, z1PV, z2PV, ref cutLineList, jumpum_index1);
                                }
                            }
                            else
                            {
                                if (i < midCount || lineNub % 2 != 0 && i == midCount)
                                {
                                    this.TransformData(indexCHParameter, _processTempData.CutMethod, cutlineItemList, sharpenOrCut, productId, i, midCount, z1CutHigh, z2CutHigh, z1PV, z2PV, ref cutLineList, jumpum_index1, jumpum_Reverse, CutDirection.Rear);
                                }
                            }
                            #endregion
                            break;
                        case CutMethod.Step://Step切割模式
                            #region Step数据生成
                            if (jumpum_index1 != count)
                            {
                                this.TransformData(indexCHParameter, _processTempData.CutMethod, cutlineItemList, sharpenOrCut, productId, i, midCount, z1CutHigh, z2CutHigh, z1PV, z2PV, ref cutLineList, jumpum_index1 , shaftSpacing: shaftSpacing);
                            }
                            else
                            {
                                this.TransformData(indexCHParameter, _processTempData.CutMethod, cutlineItemList, sharpenOrCut, productId, i, midCount, z1CutHigh, z2CutHigh, z1PV, z2PV, ref cutLineList, jumpum_index1, shaftSpacing: shaftSpacing);
                            }
                            #endregion
                            break;
                        default:
                            break;
                    }
                }

                if (!sharpenOrCut)
                {
                    this.GetCutLineNCS(ref cutLineList);
                    IndexCheck(productId, ref cutLineList, _processTempData.CutMethod, cutlineItemList.Count, _processTempData.CutMode);
                }
                else
                {
                    this.GetSharpenCutLineNCS(ref cutLineList);
                }

                return cutLineList;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region Private Methods

        /// <summary>
        /// 当前刀是否需要NCS或者磨刀
        /// </summary>
        /// <param name="setupIntervalLines">测高间隔刀数</param>
        /// <param name="setupIntervalLength">测高间隔长度</param>
        /// <param name="isZ1">是否是Z1刀</param>
        /// <param name="isNcs">ture:ncs,false:磨刀</param>
        /// <returns>
        /// true : 需要NCS
        /// <br/>
        /// false: 不需要NCS
        /// </returns>
        private bool CanBladeNCS(int setupIntervalLines, double setupIntervalLength, int totalCutLines, double totalCutLength, bool isZ1,bool isNcs)
        {
            bool res = false;
            if (setupIntervalLines == 0 && setupIntervalLength < 0.001 ||
                (isZ1 && _processTempData.CutMethod == CutMethod.Z2) || (!isZ1 && _processTempData.CutMethod == CutMethod.Z1) ||
                (!_parameter.FunctionSelectParameter.Item.NCSIsWork && isNcs))
            {
                return false;
            }
            else
            {
                if (setupIntervalLines != 0)
                {
                    if (totalCutLines >= setupIntervalLines)
                    {
                        res = true;
                    }
                }

                if (setupIntervalLength != 0)
                {
                    if (totalCutLength >= setupIntervalLength * 1000)
                    {
                        res = true;
                    }
                }

                return res;
            }
        }

        /// <summary>
        /// 重置频率判断（当转面切割时无需清空判断频率辅助数据）仅在当次加工开始前进行初始化计数
        /// </summary>
        public void ResetFrequencyCheckBeforeAutoProcess()
        {
            _z1NCSTotalLinesStop = 0;
            _z1NCSTotalLengthStop = 0;
            _z2NCSTotalLinesStop = 0;
            _z2NCSTotalLengthStop = 0;
            _z1SharpenCountStop = 0;
            _z2SharpenCountStop = 0;
            _z1SharpenLengthStop = 0;
            _z2SharpenLengthStop = 0;

            _z1NCSTotalLinesStart = 0;
            _z1NCSTotalLengthStart = 0;
            _z2NCSTotalLinesStart = 0;
            _z2NCSTotalLengthStart = 0;
            _z1SharpenCountStart = 0;
            _z2SharpenCountStart = 0;
            _z1SharpenLengthStart = 0;
            _z2SharpenLengthStart = 0;

            LogService.LogDebugInfo("开始一片切割前重置_z1NCSTotalLines = 0");
            LogService.LogDebugInfo("开始一片切割前重置_z1NCSTotalLength = 0");
            LogService.LogDebugInfo("开始一片切割前重置_z2NCSTotalLines = 0");
            LogService.LogDebugInfo("开始一片切割前重置_z2NCSTotalLength = 0");
        }

        /// <summary>
        /// 切完一个CH后重新设置开始计数
        /// </summary>
        public void ResetFrequencyCheckAfterCHCut()
        {         
            _z1NCSTotalLinesStart = _z1NCSTotalLinesStop;
            _z1NCSTotalLengthStart = _z1NCSTotalLengthStop;
            _z2NCSTotalLinesStart = _z2NCSTotalLinesStop;
            _z2NCSTotalLengthStart = _z2NCSTotalLengthStop;
            _z1SharpenCountStart = _z1SharpenCountStop;
            _z2SharpenCountStart = _z2SharpenCountStop;
            _z1SharpenLengthStart = _z1SharpenLengthStop;
            _z2SharpenLengthStart = _z2SharpenLengthStop;

            _z1NCSTotalLinesStop = 0;
            _z1NCSTotalLengthStop = 0;
            _z2NCSTotalLinesStop = 0;
            _z2NCSTotalLengthStop = 0;
            _z1SharpenCountStop = 0;
            _z2SharpenCountStop = 0;
            _z1SharpenLengthStop = 0;
            _z2SharpenLengthStop = 0;

            LogService.LogDebugInfo("开始一片切割前重置_z1NCSTotalLines");
            LogService.LogDebugInfo("开始一片切割前重置_z1NCSTotalLength");
            LogService.LogDebugInfo("开始一片切割前重置_z2NCSTotalLines");
            LogService.LogDebugInfo("开始一片切割前重置_z2NCSTotalLength");
        }


        /// <summary>
        /// 计算是否需要磨刀、NCS
        /// </summary>
        /// <param name="cutLineTemps">切割命令集合</param>
        public void GetCutLineNCS( ref List<CutLineCmdItem> cutLineTemps)
        {
            //TODO:刀片信息管理需要放在单独的业务逻辑处理，不应该放在参数中到处赋值
            //计算频率判定数据时应使用累计数据 需确认判定赋值为初始值逻辑为整片切割开始前/持续保持不变

            int z1NCSTotalLines = _z1NCSTotalLinesStart;
            double  z1NCSTotalLength = _z1NCSTotalLengthStart;
            int z2NCSTotalLines = _z2NCSTotalLinesStart;
            double  z2NCSTotalLength = _z2NCSTotalLengthStart;

            int _z1SharpenCount = _z1SharpenCountStart;
            double _z1SharpenLength = _z1SharpenLengthStart;
            int _z2SharpenCount = _z2SharpenCountStart;
            double _z2SharpenLength = _z2SharpenLengthStart;

            LogService.LogDebugInfo(string.Format("NCS循环开始前, z1NCSTotalLines: {0}", z1NCSTotalLines));
            LogService.LogDebugInfo(string.Format("NCS循环开始前, z1NCSTotalLength: {0}", z1NCSTotalLength));
            LogService.LogDebugInfo(string.Format("NCS循环开始前, z2NCSTotalLines: {0}", z2NCSTotalLines));
            LogService.LogDebugInfo(string.Format("NCS循环开始前, z2NCSTotalLength: {0}", z2NCSTotalLength));


            //判断切割道是否测高
            for (int i = 0; i < cutLineTemps.Count; i++)
            {
                if (cutLineTemps[i].Z1Info.Enable)
                {
                    #region 是否NCS
                    if (_parameter.RecipeInfoItem.AutoSetupSimultaneously != AutoSetupSimultaneously.SimultaneouslyWithZ2)
                    {
                        z1NCSTotalLines += 1;
                        z1NCSTotalLength += Math.Abs(cutLineTemps[i].Z1Info.CuttingStartX - cutLineTemps[i].Z1Info.CuttingStopX);
                        cutLineTemps[i].Z1Info.NCSEnable = CanBladeNCS(_parameter.RecipeInfoItem.AutoSetupInterval_LinesZ1, _parameter.RecipeInfoItem.AutoSetupInterval_LengthZ1, z1NCSTotalLines, z1NCSTotalLength, true,true);
                        if (cutLineTemps[i].Z1Info.NCSEnable)
                        {                         
                            z1NCSTotalLines = 0;
                            z1NCSTotalLength = 0.0;                          
                        }

                    }
                    #endregion

                    #region 是否磨刀

                    if (!_parameter.RecipeInfoItem.BladeConditioning)
                    {
                        cutLineTemps[i].Z1Info.SharpenEnable = false;
                    }
                    else
                    {
                        _z1SharpenCount++;
                        _z1SharpenLength += Math.Abs(cutLineTemps[i].Z1Info.CuttingStartX - cutLineTemps[i].Z1Info.CuttingStopX);
                        var Sub_CTLines_Z1 = _parameter.RecipeInfoItem.GetSubCTValue<int>(nameof(_parameter.RecipeInfoItem.Sub_CTLines_Z1));
                        var Sub_CTLength_Z1 = _parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(_parameter.RecipeInfoItem.Sub_CTLength_Z1));
                        cutLineTemps[i].Z1Info.SharpenEnable = CanBladeNCS(Sub_CTLines_Z1, Sub_CTLength_Z1, _z1SharpenCount, _z1SharpenLength, true, false);
                        if (cutLineTemps[i].Z1Info.SharpenEnable)
                        {
                            _z1SharpenCount = 0;
                            _z1SharpenLength = 0;
                        }

                    }
                    #endregion
                }

                if (cutLineTemps[i].Z2Info.Enable)
                {
                    //产品要求：开启同步后Z2与Z1 NCS动作频率相同
                    if (_parameter.RecipeInfoItem.AutoSetupSimultaneously != AutoSetupSimultaneously.SimultaneouslyWithZ1)
                    {
                        z2NCSTotalLines += 1;
                        z2NCSTotalLength += Math.Abs(cutLineTemps[i].Z2Info.CuttingStartX - cutLineTemps[i].Z2Info.CuttingStopX);

                        cutLineTemps[i].Z2Info.NCSEnable = CanBladeNCS(_parameter.RecipeInfoItem.AutoSetupInterval_LinesZ2, _parameter.RecipeInfoItem.AutoSetupInterval_LengthZ2, z2NCSTotalLines, z2NCSTotalLength, false, true);
                        if (cutLineTemps[i].Z2Info.NCSEnable)
                        {
                            z2NCSTotalLines = 0;
                            z2NCSTotalLength = 0.0;                          
                        }
                    }
                    #region Z2是否磨刀

                    //Z2是否磨刀仍按照自己的频率进行计算
                    if (!_parameter.RecipeInfoItem.BladeConditioning)
                    {
                        cutLineTemps[i].Z2Info.SharpenEnable = false;
                    }
                    else
                    {
                        _z2SharpenCount++;
                        _z2SharpenLength += Math.Abs(cutLineTemps[i].Z2Info.CuttingStartX - cutLineTemps[i].Z2Info.CuttingStopX);
                        var Sub_CTLines_Z2 = _parameter.RecipeInfoItem.GetSubCTValue<int>(nameof(_parameter.RecipeInfoItem.Sub_CTLines_Z2));
                        var Sub_CTLength_Z2 = _parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(_parameter.RecipeInfoItem.Sub_CTLength_Z2));
                        cutLineTemps[i].Z2Info.SharpenEnable = CanBladeNCS(Sub_CTLines_Z2, Sub_CTLength_Z2, _z2SharpenCount, _z2SharpenLength, false, false);
                        if (cutLineTemps[i].Z2Info.SharpenEnable)
                        {
                            _z2SharpenCount = 0;
                            _z2SharpenLength = 0;
                        }
                    }

                    ////与NCS不同，Z2跟随Z1只有Z2实切前提下跟随
                    //if (_parameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ1 && (_processTempData.CutMethod == CutMethod.Dual || _processTempData.CutMethod == CutMethod.Step))
                    //{
                    //    cutLineTemps[i].Z2Info.SharpenEnable = cutLineTemps[i].Z1Info.SharpenEnable;
                    //}
                    //else
                    //{
                    //    if (!_parameter.RecipeInfoItem.BladeConditioning)
                    //    {
                    //        cutLineTemps[i].Z2Info.SharpenEnable = false;
                    //    }
                    //    else
                    //    {
                    //        _z2SharpenCount++;
                    //        _z2SharpenLength += Math.Abs(cutLineTemps[i].Z2Info.CuttingStartX - cutLineTemps[i].Z2Info.CuttingStopX);
                    //        cutLineTemps[i].Z2Info.SharpenEnable = CanBladeNCS(_parameter.RecipeInfoItem.Sub_CTLines_Z2, _parameter.RecipeInfoItem.Sub_CTLength_Z2, _z2SharpenCount, _z2SharpenLength, false, false);
                    //        if (cutLineTemps[i].Z2Info.SharpenEnable)
                    //        {
                    //            _z2SharpenCount = 0;
                    //            _z2SharpenLength = 0;
                    //        }
                    //    }
                    //}
                    #endregion
                }
                if (_processTempData.CutMethod == CutMethod.Dual || _processTempData.CutMethod == CutMethod.Step)
                {
                    if (_parameter.RecipeInfoItem.AutoSetupSimultaneously == AutoSetupSimultaneously.SimultaneouslyWithZ2)
                    {
                        cutLineTemps[i].Z1Info.NCSEnable = cutLineTemps[i].Z2Info.NCSEnable;
                    }

                    if (_parameter.RecipeInfoItem.AutoSetupSimultaneously == AutoSetupSimultaneously.SimultaneouslyWithZ1)
                    {
                        cutLineTemps[i].Z2Info.NCSEnable = cutLineTemps[i].Z1Info.NCSEnable;
                    }
                }
                //LogService.LogDebugInfo(string.Format("切割索引:{0},Z1NCSEnable:{1},Z2NCSEnable:{2}", i, cutLineTemps[i].Z1Info.NCSEnable, cutLineTemps[i].Z2Info.NCSEnable));
            }

            _z1NCSTotalLinesStop = z1NCSTotalLines;
            _z1NCSTotalLengthStop = z1NCSTotalLength;
            _z2NCSTotalLinesStop = z2NCSTotalLines;
            _z2NCSTotalLengthStop = z2NCSTotalLength;

            _z1SharpenCountStop = _z1SharpenCount;
            _z1SharpenLengthStop = _z1SharpenLength;
            _z2SharpenCountStop = _z2SharpenCount;
            _z2SharpenLengthStop = _z2SharpenLength;


            LogService.LogDebugInfo(string.Format("NCS循环结束后, z1NCSTotalLines: {0}", z1NCSTotalLines));
            LogService.LogDebugInfo(string.Format("NCS循环结束后, z1NCSTotalLength: {0}", z1NCSTotalLength));
            LogService.LogDebugInfo(string.Format("NCS循环结束后, z2NCSTotalLines: {0}", z2NCSTotalLines));
            LogService.LogDebugInfo(string.Format("NCS循环结束后, z2NCSTotalLength: {0}", z2NCSTotalLength));
        }

        /// <summary>
        /// 计算手动磨刀是否需要NCS
        /// </summary>
        /// <param name="cutLineTemps">切割命令集合</param>
        public void GetSharpenCutLineNCS(ref List<CutLineCmdItem> cutLineTemps)
        {
            int z1NCSTotalLines = 0;
            double z1NCSTotalLength = 0;
            int z2NCSTotalLines = 0;
            double z2NCSTotalLength = 0;

            int autoSetupInterval_LinesZ1 = 0;
            double autoSetupInterval_LengthZ1 = 0;
            int autoSetupInterval_LinesZ2 = 0;
            double autoSetupInterval_LengthZ2 = 0;

            string selectedID = _parameter.BladeSharpenParameter.Item.SelectedID;
            var selectedSharpenItem = _parameter.BladeSharpenParameter.Item.Items.Find(w => w.ID == selectedID);

            if (selectedSharpenItem != null)
            {
                autoSetupInterval_LinesZ1 = selectedSharpenItem.AutoSetupInterval_LinesZ1;
                autoSetupInterval_LengthZ1 = selectedSharpenItem.AutoSetupInterval_LengthZ1;
                autoSetupInterval_LinesZ2 = selectedSharpenItem.AutoSetupInterval_LinesZ2;
                autoSetupInterval_LengthZ2 = selectedSharpenItem.AutoSetupInterval_LengthZ2;
            }

            //判断切割道是否测高
            for (int i = 0; i < cutLineTemps.Count; i++)
            {
                if (cutLineTemps[i].Z1Info.Enable)
                {
                    z1NCSTotalLines += 1;
                    z1NCSTotalLength += Math.Abs(cutLineTemps[i].Z1Info.CuttingStartX - cutLineTemps[i].Z1Info.CuttingStopX);
                    cutLineTemps[i].Z1Info.NCSEnable = CanBladeNCS(autoSetupInterval_LinesZ1, autoSetupInterval_LengthZ1, z1NCSTotalLines, z1NCSTotalLength, true, true);
                    if (cutLineTemps[i].Z1Info.NCSEnable)
                    {
                        z1NCSTotalLines = 0;
                        z1NCSTotalLength = 0.0;
                    }
                }

                if (cutLineTemps[i].Z2Info.Enable)
                {
                    //产品要求：开启同步后Z2与Z1 NCS动作频率相同
                    if (_parameter.RecipeInfoItem.AutoSetupSimultaneously != AutoSetupSimultaneously.SimultaneouslyWithZ1)
                    {
                        z2NCSTotalLines += 1;
                        z2NCSTotalLength += Math.Abs(cutLineTemps[i].Z2Info.CuttingStartX - cutLineTemps[i].Z2Info.CuttingStopX);

                        cutLineTemps[i].Z2Info.NCSEnable = CanBladeNCS(autoSetupInterval_LinesZ2, autoSetupInterval_LengthZ2, z2NCSTotalLines, z2NCSTotalLength, false, true);
                        if (cutLineTemps[i].Z2Info.NCSEnable)
                        {
                            z2NCSTotalLines = 0;
                            z2NCSTotalLength = 0.0;
                        }
                    }
                }

                if (_processTempData.CutMethod == CutMethod.Dual || _processTempData.CutMethod == CutMethod.Step)
                {
                    if (_parameter.RecipeInfoItem.AutoSetupSimultaneously == AutoSetupSimultaneously.SimultaneouslyWithZ2)
                    {
                        cutLineTemps[i].Z1Info.NCSEnable = cutLineTemps[i].Z2Info.NCSEnable;
                    }

                    if (_parameter.RecipeInfoItem.AutoSetupSimultaneously == AutoSetupSimultaneously.SimultaneouslyWithZ1)
                    {
                        cutLineTemps[i].Z2Info.NCSEnable = cutLineTemps[i].Z1Info.NCSEnable;
                    }
                }
            }
        }

       /// <summary>
       /// 通过首次与频率确认当前传入ID需要检测
       /// </summary>
       /// <param name="currentId">当前ID</param>
       /// <param name="fristCheckId">首刀检测ID</param>
       /// <param name="checkFrequency">检测频率</param>
       /// <returns>true:需要执行检查 false:不执行</returns>
        private bool IsNeedCheck(int currentId, int fristCheckId, int checkFrequency)
        {
            /*频率不为0并且传入ID在首检ID之后才进行频率的核算*/
            if (checkFrequency != 0 && currentId > fristCheckId)
            {
                if ((currentId - fristCheckId) % checkFrequency == 0)
                {
                    return true;
                }
            }
            else
            {
                /*首刀检*/
                return currentId == fristCheckId;
            }

            return false;
        }

        /// <summary>
        /// 是否需要执行Index检查
        /// </summary>
        /// <param name="productId">第几片产品</param>
        /// <param name="cutLineCmdList">第几条切割道</param>
        /// <param name="cutMethod">当前切割方式</param>
        /// <param name="cutlineItemCount">切割道数据集合</param>
        /// <param name="cutMode">切割模式</param>
        public void IndexCheck(int productId, ref List<CutLineCmdItem> cutLineCmdList, CutMethod cutMethod, int cutlineItemCount, CutMode cutMode)
        {
            if (_parameter.UserDefine.Item.FirstThreeCheck)
            {
                /*料盒的片数检测判定*/
                if (IsNeedCheck(productId, _parameter.ExtendFunctionParameter.IndexCheckItem.FirstCheckForPiece,
                    _parameter.ExtendFunctionParameter.IndexCheckItem.FrequenceCheckForPiece))
                {
                    var cutHelper = IoC.Get<CutHelper>();

                    for (int i = 0; i < cutLineCmdList.Count; i++)
                    {
                        if (cutMode != CutMode.Sub_Index)
                        {
                            /*当前片Wafer的当前CH的 切割道Index检测判定*/
                            if (IsNeedCheck(i + 1, _parameter.ExtendFunctionParameter.IndexCheckItem.FirstCheckForCutline,
                                _parameter.ExtendFunctionParameter.IndexCheckItem.FrequenceCheckForCutline))
                            {
                                /*当前切割道需要KerfTarget不进行Index检测*/
                                if (cutLineCmdList[i].Z1Info.KerfCheckEnable || cutLineCmdList[i].Z1Info.TargetCheckEnable || cutLineCmdList[i].Z2Info.KerfCheckEnable || cutLineCmdList[i].Z2Info.TargetCheckEnable)
                                {
                                    cutLineCmdList[i].IndexCheck = false;
                                }
                                else
                                {
                                    cutLineCmdList[i].IndexCheck = true;
                                }

                                //若当前为Step模式下 Z1最后一刀并非当前面最后一刀
                                if (_processTempData.CutMethod == CutMethod.Step)
                                {
                                    if (i == cutlineItemCount - 1)
                                    {
                                        cutLineCmdList[i].IndexCheck = false;
                                    }
                                }

                                //Step模式下若切割道Z1不进行实切，则Z2切割道无需进行Index检测
                                if (cutMethod == CutMethod.Step && !cutLineCmdList[i].Z1Info.Enable && cutLineCmdList[i].Z2Info.Enable)
                                {
                                    cutLineCmdList[i].IndexCheck = false;
                                }
                            }
                        }
                        else
                        {
                            //涉及到单步进重复切割时 需要按照切割道数进行计算
                            if (!cutLineCmdList[i].IsLastCmd)
                                continue;

                            int repeatCount = 1;

                            //摘取第0条切割指令
                            CutLineCmdItem cmd = cutLineCmdList[0];

                            if (cmd.Z1Info.Enable)
                            {
                                CutLineItem cutlineItem = cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines.Find(w => w.Id == cmd.Z1Info.Id);

                                if (cutlineItem != null)
                                {
                                    if (cutlineItem.SubIndexSegParas != null && cutlineItem.SubIndexSegParas.Count > 0)
                                    {
                                        repeatCount = cutlineItem.SubIndexSegParas.Count;
                                    }
                                }
                            }
                            else if (cmd.Z2Info.Enable)
                            {
                                CutLineItem cutlineItem = cutHelper.CutPosData.GetCHCutlineData(_processTempData.CurrentChannel).Cutlines.Find(w => w.Id == cmd.Z2Info.Id);

                                if (cutlineItem != null)
                                {
                                    if (cutlineItem.SubIndexSegParas != null && cutlineItem.SubIndexSegParas.Count > 0)
                                    {
                                        repeatCount = cutlineItem.SubIndexSegParas.Count;
                                    }
                                }
                            }

                            int checkIndex = i / repeatCount;

                            if (IsNeedCheck(checkIndex + 1, _parameter.ExtendFunctionParameter.IndexCheckItem.FirstCheckForCutline,
                                _parameter.ExtendFunctionParameter.IndexCheckItem.FrequenceCheckForCutline))
                            {
                                /*当前切割道需要KerfTarget不进行Index检测*/
                                if (cutLineCmdList[i].Z1Info.KerfCheckEnable || cutLineCmdList[i].Z1Info.TargetCheckEnable || cutLineCmdList[i].Z2Info.KerfCheckEnable || cutLineCmdList[i].Z2Info.TargetCheckEnable)
                                {
                                    cutLineCmdList[i].IndexCheck = false;
                                }
                                else
                                {
                                    cutLineCmdList[i].IndexCheck = true;
                                }

                                //若当前为Step模式下 Z1最后一刀并非当前面最后一刀
                                if (_processTempData.CutMethod == CutMethod.Step)
                                {
                                    if (i == cutlineItemCount - 1)
                                    {
                                        cutLineCmdList[i].IndexCheck = false;
                                    }
                                }

                                //Step模式下若切割道Z1不进行实切，则Z2切割道无需进行Index检测
                                if (cutMethod == CutMethod.Step && !cutLineCmdList[i].Z1Info.Enable && cutLineCmdList[i].Z2Info.Enable)
                                {
                                    cutLineCmdList[i].IndexCheck = false;
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        ///  从输入数据整合运动控制指令集合
        /// </summary>
        /// <param name="indexParameter">subIndex参数</param>
        /// <param name="cutMethod">切割模式</param>
        /// <param name="cutlineItemList">生成切割位置</param>
        /// <param name="sharpenOrCut">磨刀或者切割</param>
        /// <param name="productId">第几片产品</param>
        /// <param name="i">切割指令序号</param>
        /// <param name="midCount">切割指令中间数量</param>
        /// <param name="z1CutHigh">z1高度</param>
        /// <param name="z2CutHigh">z2高度</param>
        /// <param name="z1PV">z1设定值</param>
        /// <param name="z2PV">z2设定值</param>
        /// <param name="cutLineTemps">生成切割指令集合</param>
        /// <param name="jumpIndex1">运动中转换点1</param>
        /// <param name="jumpum_Reverse">跳转点</param>
        /// <param name="cutDirection">切割方向</param>
        /// <param name="shaftSpacing">间距</param>
        private void TransformData(
            Sub_IndexParameter indexParameter,
            CutMethod cutMethod,
            List<CutLineItem> cutlineItemList,
            bool sharpenOrCut,
            int productId, int i,
            int midCount,
            double z1CutHigh,
            double z2CutHigh,
            double z1PV,
            double z2PV,
            ref List<CutLineCmdItem> cutLineTemps,
            int jumpIndex1 = -1,
            int jumpum_Reverse = -1,
            CutDirection cutDirection = CutDirection.Front,
            double shaftSpacing = 0.0)
        {
            try
            {
                //TODO:这里的角度赋值应该挪到生成切割位置地方
                //var angele = 0f;
                //if (SDCManager.Instance.Parameter.RecipeProgramInfo.SIAlignType == SubIndexAlignType.R_CSP)
                //{
                //    float.TryParse(cutlineItemList[i].Angle.ToString(), out angele);//大Die是单个切割道的角度，否则是切割通道的角度
                //}
                //else
                //{
                //    float.TryParse(SDCManager.Instance.WaferData.SelectedChannelData.ChannelAngle.ToString(), out angele);
                //}
                CutLineCmdItem tempData = new CutLineCmdItem();
                int z2index = -1, z1index = -1;
                int z1Id = -1, z2Id = -1;
                float moveStart = 0, moveEnd = 0, z1High = DefaultHight, z2High = DefaultHight, z1Angle = 0, z2Angle = 0
                    , z1Y = 0, z2Y = 0, z1speed = 0, z2speed = 0;
                bool z1Enable = false, z2Enable = false;
                bool z1NeedSend = false, z2NeedSend = false;
                //z1speed = i >= 0 && i < cutlineItemList.Count ? (float)cutlineItemList[i].Speed : 0;
                //z2speed = i >= 0 && i < cutlineItemList.Count ? (float)cutlineItemList[i].Speed : 0;

                //
                Action<MainAxis, int> SetSubIndexSpeedAndHigh = (mainAxis, z_index) =>
                {
                    switch (mainAxis)
                    {
                        case MainAxis.Z1:
                            {
                                if (_processTempData.CutMode == CutMode.Sub_Index && !sharpenOrCut)
                                {
                                    if (cutlineItemList[z_index].SubIndexSegParas.Any())
                                    {
                                        z1CutHigh = z1CutHigh + z1PV - cutlineItemList[z_index].SubIndexSegParas[0].Z1Hight;
                                        z1PV = cutlineItemList[z_index].SubIndexSegParas[0].Z1Hight;
                                        z1speed = (float)cutlineItemList[z_index].SubIndexSegParas[0].Speed;
                                    }
                                }
                                else
                                {
                                    z1speed = (float)cutlineItemList[z_index].Speed;
                                }
                            }
                            break;
                        case MainAxis.Z2:
                            {
                                if (_processTempData.CutMode == CutMode.Sub_Index && !sharpenOrCut)
                                {
                                    if (cutlineItemList[z_index].SubIndexSegParas.Any())
                                    {
                                        z2CutHigh = z2CutHigh + z2PV - cutlineItemList[z_index].SubIndexSegParas[0].Z2Hight;
                                        z2PV = cutlineItemList[z_index].SubIndexSegParas[0].Z2Hight;
                                        z2speed = (float)cutlineItemList[z_index].SubIndexSegParas[0].Speed;
                                    }
                                }
                                else
                                {
                                    z2speed = (float)cutlineItemList[z_index].Speed;
                                }
                            }
                            break;
                        default: break;
                    }
                };

                switch (cutMethod)
                {
                    case CutMethod.Z1:
                        #region Z1 data
                        z1index = i;
                        SetSubIndexSpeedAndHigh(MainAxis.Z1, z1index);
                        z1Id = cutlineItemList[z1index].Id;
                        moveStart = (float)cutlineItemList[z1index].MoveStartX;
                        moveEnd = (float)cutlineItemList[z1index].MoveEndX;
                        z1Enable = true;
                        z1NeedSend = true;
                        z1High = (float)z1CutHigh;
                        z1Angle = (float)cutlineItemList[z1index].Angle;
                        tempData.Speed = z1speed;
                        tempData.DefaultSpeed = z1speed;
                        z1Y = (float)(cutlineItemList[z1index].GetVisionY(true) + _parameter.OffsetParameter.BladeToCameraOffsetY1);
                        #endregion
                        break;
                    case CutMethod.Z2:
                        #region Z2 data
                        z2index = i;
                        SetSubIndexSpeedAndHigh(MainAxis.Z2, z2index);
                        z2Id = cutlineItemList[i].Id;
                        tempData.Speed = z2speed;
                        tempData.DefaultSpeed = z2speed;
                        moveStart = (float)cutlineItemList[z2index].MoveStartX;
                        moveEnd = (float)cutlineItemList[z2index].MoveEndX;
                        z2Enable = true;
                        z2NeedSend = true;
                        z2High = (float)z2CutHigh;
                        z2Angle = (float)cutlineItemList[z2index].Angle;
                        z2Y = (float)(_parameter.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - cutlineItemList[z2index].GetVisionY(true) + _parameter.OffsetParameter.BladeToCameraOffsetY2);
                        #endregion
                        break;
                    case CutMethod.Dual:
                        #region Dual Data
                        if (cutDirection == CutDirection.Front)
                        {
                            z1index = i;
                            if (i < jumpIndex1)
                            {
                                z2index = cutlineItemList.Count - 1 - i;
                                z1Id = cutlineItemList[z1index].Id;
                                z2Id = cutlineItemList[z2index].Id;
                            }
                            else
                            {
                                z2index = midCount + (i - jumpIndex1);
                                z2Id = cutlineItemList[z2index].Id;
                                z1Id = cutlineItemList[z1index].Id;
                            }

                            if (i == midCount && cutlineItemList.Count % 2 != 0)
                            {
                                moveStart = (float)cutlineItemList[z2index].MoveStartX;
                                moveEnd = (float)cutlineItemList[z2index].MoveEndX;
                                z1index = z2index;
                            }
                            else
                            {
                                moveStart = (float)GetMinStartX(z1index, z2index, cutlineItemList).MoveStartX;
                                moveEnd = (float)GetMinStartX(z1index, z2index, cutlineItemList).MoveEndX;
                            }
                        }
                        else
                        {
                            if (i < jumpum_Reverse)
                            {
                                z1index = jumpIndex1 + i;
                                z2index = midCount + i;
                                z1Id = cutlineItemList[z1index].Id;
                                z2Id = cutlineItemList[z2index].Id;
                            }
                            else
                            {
                                z1index = i == midCount && cutlineItemList.Count % 2 != 0 ? 0 : jumpIndex1 - (i - jumpum_Reverse) - 1;
                                z2index = midCount + i;
                                z1Id = cutlineItemList[z1index].Id;
                                z2Id = cutlineItemList[z2index].Id;
                            }

                            if (i == midCount && cutlineItemList.Count % 2 != 0)
                            {
                                moveStart = (float)cutlineItemList[z2index].MoveStartX;
                                moveEnd = (float)cutlineItemList[z2index].MoveEndX;
                                z1index = z2index;
                            }
                            else
                            {
                                moveStart= (float)GetMinStartX(z1index, z2index, cutlineItemList).MoveStartX;
                                moveEnd = (float)GetMinStartX(z1index, z2index, cutlineItemList).MoveEndX;
                            }
                        }
                        SetSubIndexSpeedAndHigh(MainAxis.Z1, z1index);
                        SetSubIndexSpeedAndHigh(MainAxis.Z2, z2index);
                        tempData.Speed = z1speed;
                        tempData.DefaultSpeed = z1speed;
                        z1Enable = cutlineItemList.Count % 2 != 0 && i == midCount ? false : true; 
                        z2Enable = true;
                        z1NeedSend = true;
                        z2NeedSend = true;
                        z1High = cutlineItemList.Count % 2 != 0 && i == midCount ? DefaultHight : (float)z1CutHigh;
                        z2High = (float)z2CutHigh;
                        z1Angle = cutlineItemList.Count % 2 != 0 && i == midCount ? (float)cutlineItemList[z2index].Angle : (float)cutlineItemList[z1index].Angle;
                        z2Angle = (float)cutlineItemList[z2index].Angle;
                        z1Y = (float)(cutlineItemList[z1index].GetVisionY(true) + _parameter.OffsetParameter.BladeToCameraOffsetY1);
                        z2Y = (float)(_parameter.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - cutlineItemList[z2index].GetVisionY(false) + _parameter.OffsetParameter.BladeToCameraOffsetY2);
                        #endregion
                        break;
                    case CutMethod.Step:
                        #region step data

                        //TODO:明确x轴0位置后，两侧可以不移动不切割刀片。
                        z1index = i; z2index = i;
                        double z1_Y_Offset = 0, z2_Y_Offset = 0;
                        if (jumpIndex1 < cutlineItemList.Count)
                        {
                            if (i < jumpIndex1)
                            {
                                z2_Y_Offset = -shaftSpacing;
                                z1Id = cutlineItemList[i].Id;
                            }
                            else if (i < cutlineItemList.Count)
                            {
                                z2index = i - jumpIndex1;
                                z1Id = cutlineItemList[i].Id;
                                z2Id = cutlineItemList[i - jumpIndex1].Id;
                            }
                            else
                            {
                                z1index = i - jumpIndex1;
                                z2index = i - jumpIndex1;
                                z1_Y_Offset = -shaftSpacing;
                                z2Id = cutlineItemList[i - jumpIndex1].Id;
                            }

                            SetSubIndexSpeedAndHigh(MainAxis.Z1, z1index);
                            SetSubIndexSpeedAndHigh(MainAxis.Z2, z2index);

                            z1Enable = i >= cutlineItemList.Count ? false : true;
                            z2Enable = i < jumpIndex1 ? false : true;
                            z1High = i >= cutlineItemList.Count ? DefaultHight : (float)z1CutHigh;
                            z2High = i < jumpIndex1 ? DefaultHight : (float)z2CutHigh;
                            z1Angle = i >= cutlineItemList.Count ? (float)cutlineItemList[z2index].Angle : (float)cutlineItemList[z1index].Angle;
                            z2Angle = i < jumpIndex1 ? (float)cutlineItemList[z1index].Angle : (float)cutlineItemList[z2index].Angle;
                        }
                        else
                        {
                            if (i < cutlineItemList.Count)
                            {
                                z2_Y_Offset = -shaftSpacing;
                                z1Id = cutlineItemList[i].Id;
                            }
                            else
                            {
                                z1index = i - cutlineItemList.Count;
                                z2index = i - cutlineItemList.Count;
                                z1_Y_Offset = -shaftSpacing;
                                z2Id = cutlineItemList[i - cutlineItemList.Count].Id;
                            }

                            SetSubIndexSpeedAndHigh(MainAxis.Z1, z1index);
                            SetSubIndexSpeedAndHigh(MainAxis.Z2, z2index);

                            if (i >= cutlineItemList.Count)
                            {
                                z1Enable = false;
                                z2Enable = true;
                                z1High = DefaultHight;
                                z2High = (float)z2CutHigh;
                                z1Angle = (float)cutlineItemList[z2index].Angle;
                                z2Angle = (float)cutlineItemList[z2index].Angle;
                            }
                            else
                            {
                                z1Enable = true;
                                z2Enable = false;
                                z1High = (float)z1CutHigh;
                                z2High = DefaultHight;
                                z1Angle = (float)cutlineItemList[z1index].Angle;
                                z2Angle = (float)cutlineItemList[z1index].Angle;
                            }
                        }

                        tempData.Speed = z1speed;
                        tempData.DefaultSpeed = z1speed;
                        moveStart = (float)GetMinStartX(z1index, z2index, cutlineItemList).MoveStartX;
                        moveEnd = (float)GetMinStartX(z1index, z2index, cutlineItemList).MoveEndX;
                        z1NeedSend = true;
                        z2NeedSend = true;
                        z1Y = (float)(cutlineItemList[z1index].GetVisionY(true) + _parameter.OffsetParameter.BladeToCameraOffsetY1 + z1_Y_Offset);
                        z2Y = (float)(_parameter.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - cutlineItemList[z2index].GetVisionY(true) + _parameter.OffsetParameter.BladeToCameraOffsetY2 + z2_Y_Offset);

                        #endregion
                        break;
                    default:
                        break;
                }

                //临时变量用于处理SubIndex模式下的检测
                bool z1TargetCheckEnable = false;
                bool z1KerfCheckEnbale = false;
                bool z1TwiceCheckEnable = false;
                bool z2TargetCheckEnbale = false;
                bool z2KerfCheckEnable = false;

                if (z1Enable)
                {
                    tempData.Z1Info = new CutLineBladeData()
                    {
                        Id = z1Id,
                        CutIndex = i,
                        OldId = cutlineItemList[z1index].OldId,
                        Enable = z1Enable,
                        IsNeedSend = z1NeedSend,
                        Angle = z1Angle,
                        MoveStartX = moveStart,
                        MoveStopX = moveEnd,
                        CuttingStartX = (float)cutlineItemList[z1index].CutStartX,
                        CuttingStopX = (float)cutlineItemList[z1index].CutEndX,
                        Y = z1Y,
                        Z = z1High,
                    };
                    if (!sharpenOrCut)
                    {
                        if (cutMethod == CutMethod.Z1)
                        {
                            if (_processTempData.CutMode != CutMode.Sub_Index)
                            {
                                tempData.Z1Info.TargetCheckEnable = i == cutlineItemList.Count - 1 ? false : IsNeedCheck(i + 1, true, productId);
                                tempData.Z1Info.KerfCheckEnable = i == cutlineItemList.Count - 1 ? false : IsNeedCheck(i + 1, false, productId);
                            }
                            else
                            {
                                z1TargetCheckEnable = i == cutlineItemList.Count - 1 ? false : IsNeedCheck(i + 1, true, productId);
                                z1KerfCheckEnbale = i == cutlineItemList.Count - 1 ? false : IsNeedCheck(i + 1, false, productId);
                            }
                        }
                        else if (cutMethod == CutMethod.Dual)
                        {
                            if (_processTempData.CutMode != CutMode.Sub_Index)
                            {
                                tempData.Z1Info.TargetCheckEnable = i < midCount - 1 ? IsNeedCheck(i + 1, true, productId) : false;
                                tempData.Z1Info.KerfCheckEnable = i < midCount - 1 ? IsNeedCheck(i + 1, false, productId) : false;
                            }
                            else
                            {
                                z1TargetCheckEnable = i < midCount - 1 ? IsNeedCheck(i + 1, true, productId) : false;
                                z1KerfCheckEnbale = i < midCount - 1 ? IsNeedCheck(i + 1, false, productId) : false;
                            }
                        }
                        else if (cutMethod == CutMethod.Step)
                        {
                            if (_processTempData.CutMode != CutMode.Sub_Index)
                            {
                                tempData.Z1Info.TargetCheckEnable = i < cutlineItemList.Count - 1 ? IsNeedCheck(i + 1, true, productId) : false;
                                tempData.Z1Info.KerfCheckEnable = i < cutlineItemList.Count - 1 ? IsNeedCheck(i + 1, false, productId) : false;
                                tempData.Z1Info.IsTwiceKerfCheck = i < cutlineItemList.Count - 1 ? IsTwiceCheck(i + 1, productId, tempData.Z1Info.KerfCheckEnable) : false;
                            }
                            else
                            {
                                z1TargetCheckEnable = i < cutlineItemList.Count - 1 ? IsNeedCheck(i + 1, true, productId) : false;
                                z1KerfCheckEnbale = i < cutlineItemList.Count - 1 ? IsNeedCheck(i + 1, false, productId) : false;
                                z1TwiceCheckEnable = i < cutlineItemList.Count - 1 ? IsTwiceCheck(i + 1, productId, z1KerfCheckEnbale) : false;
                            }
                        }

                        if (_processTempData.CutMode != CutMode.Sub_Index)
                        {
                            cutlineItemList[z1index].IsNeedTargetOrKerf = tempData.Z1Info.KerfCheckEnable || tempData.Z1Info.TargetCheckEnable;
                        }
                        else
                        {
                            cutlineItemList[z1index].IsNeedTargetOrKerf = z1TargetCheckEnable || z1KerfCheckEnbale;
                        }
                    }
                }

                if (z2Enable)
                {
                    tempData.Z2Info = new CutLineBladeData()
                    {
                        Id = z2Id,
                        CutIndex = i,
                        OldId = cutlineItemList[z2index].OldId,
                        Enable = z2Enable,
                        IsNeedSend = z2NeedSend,
                        Angle = z2Angle,
                        MoveStartX = moveStart,
                        MoveStopX = moveEnd,
                        CuttingStartX = (float)cutlineItemList[z2index].CutStartX,
                        CuttingStopX = (float)cutlineItemList[z2index].CutEndX,
                        Y = z2Y,
                        Z = z2High,
                    };

                    if (!sharpenOrCut)
                    {
                        if (cutMethod == CutMethod.Z2)
                        {
                            if (_processTempData.CutMode != CutMode.Sub_Index)
                            {
                                tempData.Z2Info.TargetCheckEnable = i == cutlineItemList.Count - 1 ? false : IsNeedCheck(i + 1, true, productId, isZ1: false);
                                tempData.Z2Info.KerfCheckEnable = i == cutlineItemList.Count - 1 ? false : IsNeedCheck(i + 1, false, productId, isZ1: false);
                            }
                            else
                            {
                                z2TargetCheckEnbale = i == cutlineItemList.Count - 1 ? false : IsNeedCheck(i + 1, true, productId, isZ1: false);
                                z2KerfCheckEnable = i == cutlineItemList.Count - 1 ? false : IsNeedCheck(i + 1, false, productId, isZ1: false);
                            }
                        }
                        else if (cutMethod == CutMethod.Dual)
                        {
                            if (_processTempData.CutMode != CutMode.Sub_Index)
                            {
                                double thresholdCount = 0;
                                if (cutlineItemList.Count % 2 != 0)
                                {
                                    thresholdCount = midCount;
                                }
                                else
                                {
                                    thresholdCount = midCount - 1;
                                }

                                tempData.Z2Info.TargetCheckEnable = i < thresholdCount ? IsZ2NeedCheck(_parameter.KerfCheckItem.KerfCheckModelZ2, _parameter.KerfCheckItem.KerfCheckModelZ2Start, _parameter.KerfCheckItem.KerfCheckMeode_Z2Fre, tempData.Z1Info.TargetCheckEnable, i + 1, productId, true, cutMethod) : false;
                                tempData.Z2Info.KerfCheckEnable = i < thresholdCount ? IsZ2NeedCheck(_parameter.KerfCheckItem.KerfCheckModelZ2, _parameter.KerfCheckItem.KerfCheckModelZ2Start, _parameter.KerfCheckItem.KerfCheckMeode_Z2Fre, tempData.Z1Info.KerfCheckEnable, i + 1, productId, false, cutMethod) : false;
                            }
                            else
                            {
                                double thresholdCount = 0;
                                if (cutlineItemList.Count % 2 != 0)
                                {
                                    thresholdCount = midCount;
                                }
                                else
                                {
                                    thresholdCount = midCount - 1;
                                }

                                z2TargetCheckEnbale = i < thresholdCount ? IsZ2NeedCheck(_parameter.KerfCheckItem.KerfCheckModelZ2, _parameter.KerfCheckItem.KerfCheckModelZ2Start, _parameter.KerfCheckItem.KerfCheckMeode_Z2Fre, z1TargetCheckEnable, i + 1, productId, true, cutMethod) : false;
                                z2KerfCheckEnable = i < thresholdCount ? IsZ2NeedCheck(_parameter.KerfCheckItem.KerfCheckModelZ2, _parameter.KerfCheckItem.KerfCheckModelZ2Start, _parameter.KerfCheckItem.KerfCheckMeode_Z2Fre, z1KerfCheckEnbale, i + 1, productId, false, cutMethod) : false;
                            }
                        }
                        else if (cutMethod == CutMethod.Step)
                        {
                            if (_processTempData.CutMode != CutMode.Sub_Index)
                            {
                                tempData.Z2Info.TargetCheckEnable = false;
                                tempData.Z2Info.KerfCheckEnable = (i >= cutlineItemList.Count - 1) ? false : IsZ2NeedCheck(_parameter.KerfCheckItem.KerfCheckModelZ2, _parameter.KerfCheckItem.KerfCheckModelZ2Start, _parameter.KerfCheckItem.KerfCheckMeode_Z2Fre, tempData.Z1Info.KerfCheckEnable, i + 1, productId, false, cutMethod);
                            }
                            else
                            {
                                z2TargetCheckEnbale = false;
                                z2KerfCheckEnable = (i >= cutlineItemList.Count - 1) ? false : IsZ2NeedCheck(_parameter.KerfCheckItem.KerfCheckModelZ2, _parameter.KerfCheckItem.KerfCheckModelZ2Start, _parameter.KerfCheckItem.KerfCheckMeode_Z2Fre, z1KerfCheckEnbale, i + 1, productId, false, cutMethod);
                            }
                        }

                        if (cutMethod != CutMethod.Step)
                        {
                            if (_processTempData.CutMode != CutMode.Sub_Index)
                            {
                                cutlineItemList[z2index].IsNeedTargetOrKerf = tempData.Z2Info.KerfCheckEnable || tempData.Z2Info.TargetCheckEnable;
                            }
                            else
                            {
                                cutlineItemList[z2index].IsNeedTargetOrKerf = z2TargetCheckEnbale || z2KerfCheckEnable;
                            }
                        }
                    }
                }

                tempData.Z1Info.Z_PV = z1PV;
                tempData.Z2Info.Z_PV = z2PV;
                cutLineTemps.Add(tempData);

                ////subIndex normal 模式同一条切割道切割多次
                if (!sharpenOrCut && _parameter.RecipeInfoItem.CutMode == CutMode.Sub_Index && (_parameter.AlignInfoItem.AlignModel == EAlignMode.Normal || _parameter.AlignInfoItem.AlignModel == EAlignMode.Micro_Align))
                {
                    GenerateSubIndexCutCmd(tempData, cutlineItemList, ref cutLineTemps);
                }

                //针对SubIndex模式下的单切割道重复切割
                if (!sharpenOrCut && _processTempData.CutMode == CutMode.Sub_Index)
                {
                    cutLineTemps.Last().Z1Info.TargetCheckEnable = z1TargetCheckEnable;
                    cutLineTemps.Last().Z1Info.KerfCheckEnable = z1KerfCheckEnbale;
                    cutLineTemps.Last().Z1Info.IsTwiceKerfCheck = z1TwiceCheckEnable;
                    cutLineTemps.Last().Z2Info.TargetCheckEnable = z2TargetCheckEnbale;
                    cutLineTemps.Last().Z2Info.KerfCheckEnable = z2KerfCheckEnable;
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                throw ex;
            }
        }

        /// <summary>
        /// SubIndex生成当前切割位置对应的子切割命令
        /// </summary>
        /// <param name="tempData">当前主切割命令</param>
        /// <param name="cutlineItemList">切割位置集合</param>
        /// <param name="cutLineTemps">生成切割指令集合</param>
        private void GenerateSubIndexCutCmd(CutLineCmdItem tempData, List<CutLineItem> cutlineItemList, ref List<CutLineCmdItem> cutLineTemps)
        {

            int count = 0;
            List<float> cutSpeedList = null;
            if (tempData.Z1Info.Enable && !tempData.Z2Info.Enable)
            {
                count = cutlineItemList[tempData.Z1Info.Id].SubIndexSegParas.Count;
                cutSpeedList = cutlineItemList[tempData.Z1Info.Id].SubIndexSegParas.Select(r => (float)r.Speed).ToList();
            }
            else if (!tempData.Z1Info.Enable && tempData.Z2Info.Enable)
            {
                count = cutlineItemList[tempData.Z2Info.Id].SubIndexSegParas.Count;
                cutSpeedList = cutlineItemList[tempData.Z2Info.Id].SubIndexSegParas.Select(r => (float)r.Speed).ToList();
            }
            else
            {
                count = Math.Max(cutlineItemList[tempData.Z1Info.Id].SubIndexSegParas.Count, cutlineItemList[tempData.Z2Info.Id].SubIndexSegParas.Count);
                cutSpeedList = new List<float>();
                for (int i = 0; i < count; i++)
                {
                    float z1Speed = float.MaxValue, z2Speed = float.MaxValue;
                    if (cutlineItemList[tempData.Z1Info.Id].SubIndexSegParas.Count > i)
                    {
                        z1Speed = (float)cutlineItemList[tempData.Z1Info.Id].SubIndexSegParas[i].Speed;
                    }

                    if (cutlineItemList[tempData.Z2Info.Id].SubIndexSegParas.Count > i)
                    {
                        z2Speed = (float)cutlineItemList[tempData.Z2Info.Id].SubIndexSegParas[i].Speed;
                    }

                    cutSpeedList.Add(Math.Min(z1Speed, z2Speed));
                }
            }

            List<CutLineCmdItem> lineTemps = new List<CutLineCmdItem>();

            //当前切割指令后追加指令
            for (int i = 0; i < count; i++)
            {
                int repeatCount = 0;
                if (tempData.Z1Info.Enable && i < cutlineItemList[tempData.Z1Info.Id].SubIndexSegParas.Count)
                {
                    repeatCount = Math.Max(cutlineItemList[tempData.Z1Info.Id].SubIndexSegParas[i].Count, repeatCount);
                }
                if (tempData.Z2Info.Enable && i < cutlineItemList[tempData.Z2Info.Id].SubIndexSegParas.Count)
                {
                    repeatCount = Math.Max(cutlineItemList[tempData.Z2Info.Id].SubIndexSegParas[i].Count, repeatCount);
                }
                if (i == 0)
                {
                    repeatCount--;
                }

                for (int j = 0; j < repeatCount; j++)
                {
                    var newItemData = tempData.Clone() as CutLineCmdItem;
                    newItemData.Speed = cutSpeedList[i];
                    newItemData.DefaultSpeed = cutSpeedList[i];
                    if (tempData.Z1Info.Enable)
                    {
                        if (i < cutlineItemList[tempData.Z1Info.Id].SubIndexSegParas.Count && j < cutlineItemList[tempData.Z1Info.Id].SubIndexSegParas[i].Count)
                        {
                            newItemData.Z1Info.Z = (float)(_parameter.BladeSetupParameter.Z1SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z1SubCTHeightOffset + IoC.Get<AutoHeightDrop>().GetDropHeightOffset(true) - cutlineItemList[tempData.Z1Info.Id].SubIndexSegParas[i].Z1Hight);
                            newItemData.Z1Info.Z_PV = cutlineItemList[tempData.Z1Info.Id].SubIndexSegParas[i].Z1Hight;
                        }
                        else
                        {
                            newItemData.Z1Info.Z = DefaultHight;
                            newItemData.Z1Info.Z_PV = _parameter.BladeSetupParameter.Z1SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z1SubCTHeightOffset + IoC.Get<AutoHeightDrop>().GetDropHeightOffset(true) - DefaultHight;
                        }
                    }

                    if (tempData.Z2Info.Enable)
                    {
                        if (i < cutlineItemList[tempData.Z2Info.Id].SubIndexSegParas.Count && j < cutlineItemList[tempData.Z2Info.Id].SubIndexSegParas[i].Count)
                        {
                            newItemData.Z2Info.Z = (float)(_parameter.BladeSetupParameter.Z2SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z2SubCTHeightOffset + IoC.Get<AutoHeightDrop>().GetDropHeightOffset(false) - cutlineItemList[tempData.Z2Info.Id].SubIndexSegParas[i].Z2Hight);
                            newItemData.Z2Info.Z_PV = cutlineItemList[tempData.Z2Info.Id].SubIndexSegParas[i].Z2Hight;
                        }
                        else
                        {
                            newItemData.Z2Info.Z = DefaultHight;
                            newItemData.Z2Info.Z_PV = _parameter.BladeSetupParameter.Z2SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z2SubCTHeightOffset + IoC.Get<AutoHeightDrop>().GetDropHeightOffset(false) - DefaultHight;
                        }
                    }

                    //重复切割不进行Kerf或者Target
                    newItemData.Z1Info.TargetCheckEnable = false;
                    newItemData.Z1Info.KerfCheckEnable = false;
                    newItemData.Z2Info.TargetCheckEnable = false;
                    newItemData.Z2Info.KerfCheckEnable = false;
                    newItemData.PhaseIndex = i;
                    lineTemps.Add(newItemData);
                    // cutLineTemps.Add(newItemData);
                }

            }
            // subindex kerfcheck重复切割时需要最后一刀检测
            if (lineTemps != null && lineTemps.Count > 0 && cutLineTemps.Count > 0)
            {
                if (cutLineTemps[cutLineTemps.Count - 1].Z1Info.KerfCheckEnable)
                {
                    cutLineTemps[cutLineTemps.Count - 1].Z1Info.KerfCheckEnable = false;
                    lineTemps[lineTemps.Count - 1].Z1Info.KerfCheckEnable = true;
                }
                if (cutLineTemps[cutLineTemps.Count - 1].Z2Info.KerfCheckEnable)
                {
                    cutLineTemps[cutLineTemps.Count - 1].Z2Info.KerfCheckEnable = false;
                    lineTemps[lineTemps.Count - 1].Z2Info.KerfCheckEnable = true;
                }
                if (cutLineTemps[cutLineTemps.Count - 1].Z1Info.TargetCheckEnable)
                {
                    cutLineTemps[cutLineTemps.Count - 1].Z1Info.TargetCheckEnable = false;
                    lineTemps[lineTemps.Count - 1].Z1Info.TargetCheckEnable = true;
                }
                if (cutLineTemps[cutLineTemps.Count - 1].Z2Info.TargetCheckEnable)
                {
                    cutLineTemps[cutLineTemps.Count - 1].Z2Info.TargetCheckEnable = false;
                    lineTemps[lineTemps.Count - 1].Z2Info.TargetCheckEnable = true;
                }
            }

            if (lineTemps != null && lineTemps.Count > 0)
            {
                lineTemps.Last().IsLastCmd = true;
            }
            else if (lineTemps.Count == 0)
            {
                cutLineTemps.Last().IsLastCmd = true;
            }

            cutLineTemps.AddRange(lineTemps);
        }

        /// <summary>
        /// 是否需要执行短切动作
        /// </summary>
        /// <param name="index">序号</param>
        /// <param name="productId">产品序号</param>
        /// <param name="isZ1Check">true:Z1需要执行检测 false:Z2需要执行检测</param>
        /// <returns>true：检测 false：NG</returns>
        public bool IsTwiceCheck(int index, int productId, bool isZ1Check)
        {
            KerfCheckMode_Z2 kerfCheckModelZ2 = _parameter.KerfCheckItem.KerfCheckModelZ2;
            KerfCheckMode_Z2 z2Start = _parameter.KerfCheckItem.KerfCheckModelZ2Start;
            KerfCheckMode_Z2 z2Fre = _parameter.KerfCheckItem.KerfCheckMeode_Z2Fre;

            var frequencyParam = _parameter.KerfCheckItem.GetCheckFrequency()[_processTempData.CurrentChannel];

            //只要单面检测频率进行了数值设置 则将检测模式设置为No
            if (frequencyParam.Item1 != 0 || frequencyParam.Item2 != 0)
            {
                kerfCheckModelZ2 = KerfCheckMode_Z2.No;
            }

            if (frequencyParam.Item1 == 0)
            {
                z2Start = KerfCheckMode_Z2.No;
            }

            if (frequencyParam.Item2 == 0)
            {
                z2Fre = KerfCheckMode_Z2.No;
            }

            if (z2Start == KerfCheckMode_Z2.No && z2Fre == KerfCheckMode_Z2.No)
            {
                if (kerfCheckModelZ2 == KerfCheckMode_Z2.No)
                {
                    return false;
                }
                else
                {
                    return isZ1Check;
                }
            }
            else
            {
                //首刀不进行检测
                if (z2Start == KerfCheckMode_Z2.No && z2Fre != KerfCheckMode_Z2.No)
                {
                    if (index == frequencyParam.Item1)
                    {
                        return false;
                    }
                    else
                    {
                        return isZ1Check;
                    }
                }
                else if (z2Start != KerfCheckMode_Z2.No && z2Fre == KerfCheckMode_Z2.No)
                {
                    if (index == frequencyParam.Item1)
                    {
                        return isZ1Check;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return isZ1Check;
                }
            }
        }

        /// <summary>
        /// 是否执行实时目标位置修正
        /// </summary>
        /// <param name="index">第几道</param>
        /// <param name="targetOrKerf">True:target;False:kerf</param>
        /// <param name="productId">第几片产品</param>
        /// <param name="isZ1">true:Z1检测 false:Z2检测 单刀模式下</param>
        /// <returns>
        /// true : 检查
        /// <br/>
        /// false: 不检查
        /// </returns>
        public bool IsNeedCheck(int index, bool targetOrKerf, int productId, bool isZ1 = true)
        {
            //Z2检测模式下 当选择为Timing或者No时不进行检测
            if (!isZ1)
            {
                KerfCheckMode_Z2 kerfCheckModelZ2 = _parameter.KerfCheckItem.KerfCheckModelZ2;
                KerfCheckMode_Z2 z2Start = _parameter.KerfCheckItem.KerfCheckModelZ2Start;
                KerfCheckMode_Z2 z2Fre = _parameter.KerfCheckItem.KerfCheckMeode_Z2Fre;

                if (_parameter.KerfCheckItem.CheckPerLine == 0)
                {
                    kerfCheckModelZ2 = KerfCheckMode_Z2.No;
                }

                var frequencyParamItem = _parameter.KerfCheckItem.GetCheckFrequency()[_processTempData.CurrentChannel];

                //只要单面检测频率进行了数值设置 则将检测模式设置为No
                if (frequencyParamItem.Item1 != 0 || frequencyParamItem.Item2 != 0)
                {
                    kerfCheckModelZ2 = KerfCheckMode_Z2.No;
                }

                if(frequencyParamItem.Item1 == 0)
                {
                    z2Start = KerfCheckMode_Z2.No;
                }

                if (frequencyParamItem.Item2 == 0)
                {
                    z2Fre = KerfCheckMode_Z2.No;
                }

                if ((kerfCheckModelZ2 == KerfCheckMode_Z2.No || kerfCheckModelZ2 == KerfCheckMode_Z2.Timing)
                    && (z2Start == KerfCheckMode_Z2.No || z2Start == KerfCheckMode_Z2.Timing)
                    && (z2Fre == KerfCheckMode_Z2.No || z2Fre == KerfCheckMode_Z2.Timing))
                {
                    return false;
                }

                if (kerfCheckModelZ2 == KerfCheckMode_Z2.No || kerfCheckModelZ2 == KerfCheckMode_Z2.Timing)
                {
                    if (z2Start == KerfCheckMode_Z2.No || z2Start == KerfCheckMode_Z2.Timing)
                    {
                        if (index == frequencyParamItem.Item1)
                        {
                            return false;
                        }
                    }

                    if (z2Fre == KerfCheckMode_Z2.No || z2Fre == KerfCheckMode_Z2.Timing)
                    {
                        if (index != frequencyParamItem.Item1)
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    if (z2Start == KerfCheckMode_Z2.No || z2Start == KerfCheckMode_Z2.Timing
                        && (z2Fre == KerfCheckMode_Z2.No || z2Fre == KerfCheckMode_Z2.Timing))
                    {
                        if(_parameter.KerfCheckItem.CheckPerLine == 0)
                        {
                            return false;
                        }
                    }
                }
            }

            if (_parameter.KerfCheckItem.CheckPerPiece != 0)
            {
                if (_parameter.KerfCheckItem.CheckPerPiece < 0 || productId % _parameter.KerfCheckItem.CheckPerPiece != 0)
                {
                    return false;
                }
            }

            var frequencyParam = _parameter.KerfCheckItem.GetCheckFrequency()[_processTempData.CurrentChannel];
            if (targetOrKerf)
            {
                if (_parameter.KerfCheckItem.KerfCheckMode == KerfCheckMode.Kerf || _parameter.KerfCheckItem.KerfCheckMode == KerfCheckMode.Operator)
                {
                    return false;
                }
            }
            else
            {
                if (_parameter.KerfCheckItem.KerfCheckMode == KerfCheckMode.Target)
                {
                    return false;
                }
            }

            if (frequencyParam.Item1 == 0 && frequencyParam.Item2 == 0)
            {
                if (_parameter.KerfCheckItem.CheckPerLine <= 0)
                {
                    return false;
                }
                else
                {
                    return index % _parameter.KerfCheckItem.CheckPerLine == 0;
                }
            }
            else
            {
                if (index <= frequencyParam.Item1)
                {
                    if (frequencyParam.Item1 > 0)
                    {
                        if (frequencyParam.Item1 == index)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    if (frequencyParam.Item2 <= 0)
                    {
                        return false;
                    }
                    else
                    {
                        if ((index - frequencyParam.Item1) % frequencyParam.Item2 == 0)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 双刀切割时Z2是否检查
        /// </summary>
        /// <param name="kerfCheckModelZ2">频率检测模式</param>
        /// <param name="z2Start">首刀检测模式</param>
        /// <param name="z2Fre">后续检测模式</param>
        /// <param name="isZ1Check">当前刀Z1是否检测</param>
        /// <param name="index">第几道</param>
        /// <param name="productId">第几片产品</param>
        /// <param name="targetOrKerf">true:Target;false:Kerf</param>
        /// <param name="cutMethod">切割模式</param>
        /// <returns>
        /// true : 检查
        /// <br/>
        /// false: 不检查
        /// </returns>
        public bool IsZ2NeedCheck(
            KerfCheckMode_Z2 kerfCheckModelZ2 ,
            KerfCheckMode_Z2 z2Start,
            KerfCheckMode_Z2 z2Fre,
            bool isZ1Check,
            int index,
            int productId,
            bool targetOrKerf,
            CutMethod cutMethod = CutMethod.Dual)
        {
            if (_parameter.KerfCheckItem.CheckPerPiece != 0)
            {
                if (_parameter.KerfCheckItem.CheckPerPiece < 0 || productId % _parameter.KerfCheckItem.CheckPerPiece != 0)
                {
                    return false;
                }
            }

            var frequencyParam = _parameter.KerfCheckItem.GetCheckFrequency()[_processTempData.CurrentChannel];

            //只要单面检测频率进行了数值设置 则将检测模式设置为No
            if (frequencyParam.Item1 != 0 || frequencyParam.Item2 != 0)
            {
                kerfCheckModelZ2 = KerfCheckMode_Z2.No;
            }

            if (frequencyParam.Item1 == 0)
            {
                z2Start = KerfCheckMode_Z2.No;
            }

            if (frequencyParam.Item2 == 0)
            {
                z2Fre = KerfCheckMode_Z2.No;
            }

            if (kerfCheckModelZ2 == KerfCheckMode_Z2.No && z2Start == KerfCheckMode_Z2.No && z2Fre == KerfCheckMode_Z2.No)
            {
                return false;
            }

            if (targetOrKerf)
            {
                if (_parameter.KerfCheckItem.KerfCheckMode == KerfCheckMode.Kerf || _parameter.KerfCheckItem.KerfCheckMode == KerfCheckMode.Operator)
                {
                    return false;
                }
            }
            else
            {
                if (_parameter.KerfCheckItem.KerfCheckMode == KerfCheckMode.Target)
                {
                    return false;
                }
            }

            //优先级为频率检测模式时
            if (frequencyParam.Item1 <= 0 && frequencyParam.Item2 <= 0 || z2Start == KerfCheckMode_Z2.No && z2Fre == KerfCheckMode_Z2.No)
            {
                if (kerfCheckModelZ2 == KerfCheckMode_Z2.Timing)
                {
                    return isZ1Check;
                }

                if (_parameter.KerfCheckItem.CheckPerLine <= 0 || kerfCheckModelZ2 == KerfCheckMode_Z2.No)
                {
                    return false;
                }
                else
                {
                    return index % _parameter.KerfCheckItem.CheckPerLine == 0;
                }
            }
            else
            {
                if (cutMethod == CutMethod.Dual)
                {
                    if (index <= frequencyParam.Item1)
                    {
                        if (z2Start == KerfCheckMode_Z2.Line)
                        {
                            if (frequencyParam.Item1 > 0)
                            {
                                if (frequencyParam.Item1 == index)
                                {
                                    return true;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else if (z2Start == KerfCheckMode_Z2.Timing)
                        {
                            return isZ1Check;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        if (z2Fre == KerfCheckMode_Z2.Line)
                        {
                            if (frequencyParam.Item2 <= 0)
                            {
                                return false;
                            }
                            else
                            {
                                if ((index - frequencyParam.Item1) % frequencyParam.Item2 == 0)
                                {
                                    return true;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                        }
                        else if (z2Fre == KerfCheckMode_Z2.Timing)
                        {
                            return isZ1Check;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    //Step模式下均FollowZ1 无论是Line或者Timing
                    if (z2Start == KerfCheckMode_Z2.No)
                    {
                        //首刀不进行检测 后续跟随检测
                        if (index == frequencyParam.Item1)
                        {
                            return false;
                        }
                        else
                        {
                            return isZ1Check;
                        }
                    }
                    else if (z2Fre == KerfCheckMode_Z2.No)
                    {
                        if(index == frequencyParam.Item1)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return isZ1Check;
                    }
                }
            }

            //if (frequencyParam.Item1 <= 0 && frequencyParam.Item2 <= 0 || z2Start == KerfCheckMode_Z2.No && z2Fre == KerfCheckMode_Z2.No)
            //{
            //    if (kerfCheckModelZ2 == KerfCheckMode_Z2.Timing)
            //    {
            //        return isZ1Check;
            //    }

            //    if (_parameter.KerfCheckItem.CheckPerLine <= 0 || kerfCheckModelZ2 == KerfCheckMode_Z2.No)
            //    {
            //        return false;
            //    }
            //    else
            //    {
            //        return index % _parameter.KerfCheckItem.CheckPerLine == 0;
            //    }
            //}
            //else
            //{
            //    if (index <= frequencyParam.Item1)
            //    {
            //        if (z2Start == KerfCheckMode_Z2.Line)
            //        {
            //            if (frequencyParam.Item1 > 0)
            //            {
            //                if (frequencyParam.Item1 == index)
            //                {
            //                    return true;
            //                }
            //                else
            //                {
            //                    return false;
            //                }
            //            }
            //            else
            //            {
            //                return false;
            //            }
            //        }
            //        else if (z2Start == KerfCheckMode_Z2.Timing)
            //        {
            //            return isZ1Check;
            //        }
            //        else
            //        {
            //            return false;
            //        }
            //    }
            //    else
            //    {
            //        if (z2Fre == KerfCheckMode_Z2.Line)
            //        {
            //            if (frequencyParam.Item2 <= 0)
            //            {
            //                return false;
            //            }
            //            else
            //            {
            //                if ((index - frequencyParam.Item1) % frequencyParam.Item2 == 0)
            //                {
            //                    return true;
            //                }
            //                else
            //                {
            //                    return false;
            //                }
            //            }
            //        }
            //        else if (z2Fre == KerfCheckMode_Z2.Timing)
            //        {
            //            return isZ1Check;
            //        }
            //        else
            //        {
            //            return false;
            //        }
            //    }
            //}
        }

        /// <summary>
        /// Z2跳刀轴间距
        /// </summary>
        /// <param name="channelType">当前应用channel</param>
        /// <returns>间距</returns>
        private double GetShaftSpacing(EChannelType channelType)
        {
            //TODO:对准完成后需要使用对准参数
            double step = _processTempData.CHStepDic[_processTempData.CurrentChannel];

            //double step = waferChannelItem.DieBlockHeight;
            double minimumShaftSpacing = _parameter.EquipmentParameter.EquipmentInfoItem.DistanceBetweenY1Y2
                + Math.Max(0, _parameter.OffsetParameter.BladeToCameraOffsetY1 + _parameter.OffsetParameter.BladeToCameraOffsetY2);
            if (minimumShaftSpacing / step != 0 && !double.IsNaN(minimumShaftSpacing / step))
            {
                return ((minimumShaftSpacing / step) + 1) * step;
            }
            else
            {
                return minimumShaftSpacing;
            }
        }

        /// <summary>
        /// 比较Z1和Z2，获取更长距离的切割指令
        /// </summary>
        /// <param name="z1num">z1切割位置Id</param>
        /// <param name="z2num">Z2切割位置Id</param>
        /// <param name="cutlineItemList">切割指令集合</param>
        /// <returns>切割位置</returns>
        private CutLineItem GetMinStartX(int z1num, int z2num, List<CutLineItem> cutlineItemList)
        {
            CutLineItem result = null;
            if (cutlineItemList[z1num].MoveStartX < cutlineItemList[z1num].MoveEndX)
            {
                if (cutlineItemList[z1num].MoveStartX < cutlineItemList[z2num].MoveStartX)
                {
                    result = cutlineItemList[z1num];
                }
                else
                {
                    result = cutlineItemList[z2num];
                }
            }
            else
            {
                if (cutlineItemList[z1num].MoveStartX > cutlineItemList[z2num].MoveStartX)
                {
                    result = cutlineItemList[z1num];
                }
                else
                {
                    result = cutlineItemList[z2num];
                }
            }

            return result;
        }

        #endregion
    }
}
