using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using MaxwellFramework.Core.Attributes;
using MwFramework.Device.Motion;
using MXSDC2023.AttributeCenter;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.PublishEvent;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.BLL.Process.Cutting
{
    /// <summary>
    /// 切割辅助类型
    /// </summary>
    [Singleton]
    public class CutHelper
    {
        #region fields

        /// <summary>
        /// 允许下发A1或者A2
        /// </summary>
        private bool _canSendA1OrA2 = true;

        /// <summary>
        /// 发送次数
        /// </summary>
        private int _sendCount = 0;

        /// <summary>
        /// PLC控制器
        /// </summary>
        private PLCControler _plcControler = null;

        /// <summary>
        /// 报警管理
        /// </summary>
        private AlarmManager _alarmManager = null;

        /// <summary>
        /// 预切割管理
        /// </summary>
        private PreCutManager _precutManager = null;

        /// <summary>
        /// 硬件库
        /// </summary>
        private DeviceManager _deviceManager = null;

        /// <summary>
        /// 参数
        /// </summary>
        private SDCParameter _parameter = null;

        /// <summary>
        /// 切割辅助
        /// </summary>
        private CutDataConverterHelper _cutCmdHelper = null;

        /// <summary>
        /// 刀片管理
        /// </summary>
        private BladeManager _bladeManager = null;

        /// <summary>
        /// 上一次继续切割序号
        /// </summary>
        private int _lastContinueIndex = 0;




        #endregion

        #region propertys

        /// <summary>
        /// 切割位置数据
        /// </summary>
        public CutProcessData CutPosData { get; private set; }

        /// <summary>
        /// 切割指令数据
        /// </summary>
        public List<CutLineCmdItem> CutCmdData { get; private set; } = new List<CutLineCmdItem>();

        /// <summary>
        /// 自动磨刀切割数指令
        /// </summary>
        public List<CutLineCmdItem> AutoSharpenCutCmdData { get; set; }
        /// <summary>
        /// 自动磨刀报警已磨数量
        /// </summary>
        public int Z1DressLines { get; set; }
        /// <summary>
        /// 自动磨刀报警已磨数量
        /// </summary>
        public int Z2DressLines { get; set; }
        /// <summary>
        /// 自动磨刀切割数指令 index
        /// </summary>
        public int AutoSharpenCutCmdDataIndex { get; set; }
        /// <summary>
        /// 自动磨刀暂停切换Z轴
        /// </summary>
        public MainAxis AutoSharpenMainAxisType { get; set; }


        /// <summary>
        /// 磨刀台是否更新过
        /// </summary>
        public bool IsUpdateSubCTStartPos { get; set; } = false;

        /// <summary>
        /// SubIndex下获取下一道切割刀,获取不到返回当前道
        /// </summary>
        /// <param name="index">当前刀</param>
        /// <param name="isZ1">是否是Z1</param>
        /// <returns>返回下一道</returns>
        public CutLineCmdItem GetNextLineSub(int index, bool isZ1)
        {
            CutLineCmdItem nextLine = CutCmdData[index];
            CutLineCmdItem curLine = CutCmdData[index];
            if(index + 1< CutCmdData.Count)
            {
                for (int i = index + 1; i < CutCmdData.Count; i++)
                {
                    CutLineCmdItem item = CutCmdData[i];
                    if (isZ1)
                    {
                        if (item.Z1Info.Id != curLine.Z1Info.Id)
                        {
                            nextLine = item;
                            break;
                        }
                    }
                    else
                    {
                        if (item.Z2Info.Id != curLine.Z2Info.Id)
                        {
                            nextLine = item;
                            break;
                        }
                    }
                }

            }
            return nextLine;
        }

        /// <summary>
        /// 切割指令序号(切割或磨刀)
        /// </summary>
        public int CmdIndex { get; private set; } = -1;

        /// <summary>
        /// Z1Z2需要切割数量和
        /// </summary>
        public int CutLineCount { get; private set; }

        /// <summary>
        /// Z1切割数量(切割中更新,不是切割完成后更新,注意)
        /// </summary>
        public int Z1CutLineCount { get; set; }

        /// <summary>
        ///  Z2切割数量(切割中更新,不是切割完成后更新,注意)
        /// </summary>
        public int Z2CutLineCount { get; set; }
        /// <summary>
        /// 短切数据
        /// </summary>
        public CutLineCmdItem ShortCutLineCmdItem { get; set; }
        #endregion

        #region initialize function

        /// <summary>
        /// 构造函数
        /// </summary>
        public CutHelper()
        {
            this._plcControler = DeviceManager.Instance.PLCControler;
            _alarmManager = AlarmManager.Instance;
            _precutManager = PreCutManager.Instance;
            _deviceManager = DeviceManager.Instance;
            CutPosData = IoC.Get<CutProcessData>();
            _parameter = ParameterManager.Instance.Parameter;
            _cutCmdHelper = new CutDataConverterHelper();
            _bladeManager = BladeManager.Instance;
        }
        #endregion

        #region public function

        /// <summary>
        /// 
        /// </summary>
        /// <param name="i"></param>
        public void SetSubCTStartPos()
        {
            if (!IsUpdateSubCTStartPos && AutoSharpenCutCmdData[AutoSharpenCutCmdDataIndex].IsFinished)
            {
                //记录位置
                if (AutoSharpenCutCmdData[AutoSharpenCutCmdDataIndex].Z1Info.Enable)
                {
                    if (SDCManager.Instance.ParamterManager.Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTStartPos >= 0)
                        SDCManager.Instance.ParamterManager.Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTStartPos = AutoSharpenCutCmdData[AutoSharpenCutCmdDataIndex].Z1Info.Y;
                }

                if (AutoSharpenCutCmdData[AutoSharpenCutCmdDataIndex].Z2Info.Enable)
                {
                    if (SDCManager.Instance.ParamterManager.Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTStartPos >= 0)
                        SDCManager.Instance.ParamterManager.Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTStartPos = AutoSharpenCutCmdData[AutoSharpenCutCmdDataIndex].Z2Info.Y;
                }

                //一刀切割完成后更新磨刀剩余量
                SDCManager.Instance.ParamterManager.CalcSharpenSurplus();
                SDCManager.Instance.ParamterManager.Parameter.EquipmentParameter.Write();
                IsUpdateSubCTStartPos = true;
            }

        }

        /// <summary>
        /// 设置下一刀人工强制Kerf
        /// </summary>
        /// <param name="channelType">通道</param>
        /// <param name="isZ1">true:Z1强制检测 false:Z2强制检测</param>
        public void SetLastKerfEnable(EChannelType channelType, bool isZ1)
        {
            //判断检测频率是否为0
            if (_parameter.KerfCheckItem.CheckPerPiece <= 0)
            {
                return;
            }

            var frequencyParam = _parameter.KerfCheckItem.GetCheckFrequency()[channelType];

            if (frequencyParam.Item1 <= 0 && frequencyParam.Item2 <= 0 && _parameter.KerfCheckItem.CheckPerLine <= 0)
            {
                return;
            }

            if (isZ1)
            {
                if (CutCmdData[CmdIndex + 1].Z1Info.Enable)
                {
                    CutCmdData[CmdIndex + 1].Z1Info.KerfCheckEnable = true;
                }
            }
            else
            {
                if (CutCmdData[CmdIndex + 1].Z2Info.Enable)
                {
                    CutCmdData[CmdIndex + 1].Z2Info.KerfCheckEnable = true;
                }
            }

            CutCmdData[CmdIndex + 1].ForceKerf = true;
        }

        /// <summary>
        /// 双刀模式，有假破刀时的数据处理
        /// </summary>
        /// <param name="cutLineCmd">当前切割指令</param>
        /// <param name="cmdList">指令集合</param>
        /// <param name="z1BrokenAlarm">z1破刀报警</param>
        /// <param name="z2BrokenAlarm">z2破刀报警</param>
        /// <param name="z1RealBroken">z1真破刀</param>
        /// <param name="z2RealBroken">z2真破刀</param>
        /// <param name="cutMethod">切割模式</param>
        /// <param name="bBDErrorAction">破刀决策</param>
        /// <param name="isBrokeInfant">切割前破刀</param>
        public void ProcessBrokenBladeData(
            CutLineCmdItem cutLineCmd,
            List<CutLineCmdItem> cmdList,
            bool z1BrokenAlarm,
            bool z2BrokenAlarm,
            bool z1RealBroken,
            bool z2RealBroken,
            CutMethod cutMethod,
            BBDErrorAction bBDErrorAction,
            bool isBrokeInfant)
        {
            /*配置为下一刀时，真破刀的从下一刀开始，假破刀的从当前刀开始*/
            if (bBDErrorAction == BBDErrorAction.NextCutLine && !isBrokeInfant)
            {
                if (z1RealBroken)
                {
                    //Z1真破刀当前刀要空切
                    cutLineCmd.Z1Info.Enable = false;
                    cutLineCmd.Z1Info.Z = CutDataConverterHelper.DefaultHight;
                    if (cutMethod == CutMethod.Step)
                    {
                        //Step模式下Z1破刀的破刀道,Z2也不进行切割
                        var data = cmdList.Find(i => i.Z2Info.Id == cutLineCmd.Z1Info.Id);
                        if (data != null)
                        {
                            data.Z2Info.Enable = false;
                            data.Z2Info.Z = CutDataConverterHelper.DefaultHight;
                        }
                    }
                }

                if (z2RealBroken)
                {
                    //Z2真破刀当前刀要空切
                    cutLineCmd.Z2Info.Enable = false;
                    cutLineCmd.Z2Info.Z = CutDataConverterHelper.DefaultHight;
                }
            }

            if (!z1BrokenAlarm)
            {
                //未发生破刀报警，当前刀需要空切 并且当前道Z1切割完成
                if (cutLineCmd.Z1Info.IsFinished)
                {
                    cutLineCmd.Z1Info.Z = CutDataConverterHelper.DefaultHight;
                }
            }

            if (!z2BrokenAlarm)
            {
                //未发生破刀报警，当前刀需要空切 并且当前道Z2切割完成
                if (cutLineCmd.Z2Info.IsFinished)
                {
                    cutLineCmd.Z2Info.Z = CutDataConverterHelper.DefaultHight;
                }
            }
        }

        /// <summary>
        /// 双刀数据转化为单刀数据
        /// </summary>
        /// <param name="turnToZ1">true:转Z1 false:转Z2</param>
        /// <param name="z1Height">z1刀高</param>
        /// <param name="z2Height">z2刀高</param>
        /// <param name="cutCmdList">切割指令集合</param>
        /// <param name="cutlineItems">切割位置集合</param>
        /// <param name="currentCmdItem">当前双刀切割命令数据</param>
        /// <param name="bBDErrorAction">破刀处理方式</param>
        public void ChangeCutLineCutMethod(
            bool turnToZ1,
            double z1Height,
            double z2Height,
            List<CutLineCmdItem> cutCmdList,
            List<CutLineItem> cutlineItems,
            CutLineCmdItem currentCmdItem,
            BBDErrorAction bBDErrorAction)
        {
            var cutdata = new List<CutLineCmdItem>();
            double z1CutHigh = _parameter.BladeSetupParameter.Z1SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z1SubCTHeightOffset - z1Height;
            double z2CutHigh = _parameter.BladeSetupParameter.Z2SetupInformation.High + _parameter.EquipmentParameter.SetupPosParameter.Z2SubCTHeightOffset - z2Height;
            var z1Id = currentCmdItem.Z1Info.Id;
            var z2Id = currentCmdItem.Z2Info.Id;

            //更改临时切割模式缓存
            if (!turnToZ1)
            {
                CutPosData.CutMethod = CutMethod.Z2;
            }
            else
            {
                CutPosData.CutMethod = CutMethod.Z1;
            }

            this.MoveSafePos(turnToZ1 ? MainAxis.Z2 : MainAxis.Z1);

            /*双刀切割转化成单刀切割数据*/
            for (int i = 0; i < cutCmdList.Count; i++)
            {
                if (turnToZ1)
                {
                    if (cutCmdList[i].Z1Info.Enable)
                    {
                        var item = cutCmdList[i].Clone() as CutLineCmdItem;
                        item.Z2Info = new CutLineBladeData() { Z = CutDataConverterHelper.DefaultHight };
                        cutdata.Add(item);
                    }

                    if (cutCmdList[i].Z2Info.Enable)
                    {
                        var item = cutCmdList[i].Clone() as CutLineCmdItem;

                        /*双刀数据转单刀数据前需要 操作IsSend,IsExecuting,Finished的信号*/
                        if (item.Z2Info.Id == z2Id)
                        {
                            if (bBDErrorAction == BBDErrorAction.CurrentCutLine)
                            {
                                item.IsSend = false;
                                item.Z2Info.IsExecuting = false;

                                /*增加判断,破刀道的Z2应该是没有Finish信号的*/
                                if (item.Z2Info.IsFinished)
                                {
                                    throw new Exception($"Z2ID:{z2Id},破刀道存在完成信号，异常抛出");
                                }
                            }
                            else
                            {
                                item.Z2Info.IsFinished = true;
                                CutPosData.UnloadCheck = true;
                                LogService.LogDebugInfo($"双刀数据转单刀数据,破刀决策下一道,Z2Id:{z2Id}判定为完成道。");
                            }
                        }

                        item.Z1Info = item.Z2Info.Clone() as CutLineBladeData;
                        var z2PosLine = cutlineItems[item.Z2Info.Id];
                        item.Z1Info.Z = (float)z1CutHigh;
                        item.Z1Info.Y = (float)(z2PosLine.GetVisionY(false) + _parameter.OffsetParameter.BladeToCameraOffsetY1);
                        item.Z2Info = new CutLineBladeData() { Z = CutDataConverterHelper.DefaultHight };
                        cutdata.Add(item);
                    }
                }
                else
                {
                    if (cutCmdList[i].Z2Info.Enable)
                    {
                        var item = cutCmdList[i].Clone() as CutLineCmdItem;
                        item.Z1Info = new CutLineBladeData() { Z = CutDataConverterHelper.DefaultHight };
                        cutdata.Add(item);
                    }

                    if (cutCmdList[i].Z1Info.Enable)
                    {
                        var item = cutCmdList[i].Clone() as CutLineCmdItem;

                        if (item.Z1Info.Id == z1Id)
                        {
                            if (bBDErrorAction == BBDErrorAction.CurrentCutLine)
                            {
                                item.IsSend = false;
                                item.Z1Info.IsExecuting = false;

                                /*增加判断,破刀道的Z1应该是没有Finish信号的*/
                                if (item.Z1Info.IsFinished)
                                {
                                    throw new Exception($"Z1ID:{z1Id},破刀道存在完成信号，异常抛出");
                                }
                            }
                            else
                            {
                                item.Z1Info.IsFinished = true;
                                CutPosData.UnloadCheck = true;
                                LogService.LogDebugInfo($"双刀数据转单刀数据,破刀决策下一道,Z1Id:{z1Id}判定为完成道。");
                            }
                        }

                        item.Z2Info = item.Z1Info.Clone() as CutLineBladeData;
                        var z1PosLine = cutlineItems[item.Z1Info.Id];
                        item.Z2Info.Z = (float)z2CutHigh; //z1 Z转z2 Z
                        item.Z2Info.Y = (float)(_parameter.EquipmentParameter.EquipmentInfoItem.DistanceZ1Z2 - z1PosLine.GetVisionY(true) + _parameter.OffsetParameter.BladeToCameraOffsetY2);
                        item.Z1Info = new CutLineBladeData() { Z = CutDataConverterHelper.DefaultHight };
                        cutdata.Add(item);
                    }
                }
            }

            //进行单双刀数据转换时需从切割数据中移除已切割完成的数据
            int count = cutdata.RemoveAll(w => w.IsFinished);
            
            cutdata = cutdata.OrderBy(r => turnToZ1 ? r.Z1Info.Id : r.Z2Info.Id).ToList();

            //重新转换切割指令后需重新判断计算NCS 磨刀 Index频率
            if (turnToZ1)
            {
                UpdateKerfFrequence(z1Id, CutMethod.Z1);
                _cutCmdHelper.GetCutLineNCS(ref cutdata);
                _cutCmdHelper.IndexCheck(CutPosData.CurrentProductId, ref cutdata, CutMethod.Z1, cutlineItems.Count, CutPosData.CutMode);
            }
            else
            {
                UpdateKerfFrequence(z2Id, CutMethod.Z2);
                _cutCmdHelper.GetCutLineNCS(ref cutdata);
                _cutCmdHelper.IndexCheck(CutPosData.CurrentProductId, ref cutdata, CutMethod.Z2, cutlineItems.Count, CutPosData.CutMode);
            }

            CutCmdData = cutdata;
        }

        /// <summary>
        /// 更新切割指令
        /// </summary>
        /// <param name="cutLineCmd">当前指令</param>
        /// <param name="channelType">通道</param>
        public void UpdateCutLine(CutLineCmdItem cutLineCmd, EChannelType channelType)
        {

            //只有切割更新刀片切割信息
            if (cutLineCmd.Z1Info.Enable)
            {
                _bladeManager.UpdateBaldeCutLine(MainAxis.Z1, cutLineCmd.Z1Info.CuttingStartX, cutLineCmd.Z1Info.CuttingStopX);
            }

            if (cutLineCmd.Z2Info.Enable)
            {
                _bladeManager.UpdateBaldeCutLine(MainAxis.Z2, cutLineCmd.Z2Info.CuttingStartX, cutLineCmd.Z2Info.CuttingStopX);
            }
        }

        /// <summary>
        /// 获取切割道数据
        /// </summary>
        /// <param name="channelType">通道类型</param>
        /// <param name="id">切割道index</param>
        /// <returns>切割位置数据</returns>
        public CutLineItem GetCutLineItem(EChannelType channelType, int id)
        {
            return this.CutPosData.GetCHCutlineData(channelType).Cutlines.Find(w => w.Id == id);
        }

        /// <summary>
        /// 获取切割道数据
        /// </summary>
        /// <param name="channelType">当前CH</param>
        /// <param name="yPos">Y坐标</param>
        /// <returns>距离传入Y坐标最近的切割道数据</returns>
        public CutLineItem GetCutLineItem(EChannelType channelType, double yPos, bool isZ1)
        {
            //获取当前CH切割道数据
            List<CutLineItem> cutLineItemList = CutPosData.GetCHCutlineData(channelType).Cutlines;

            return cutLineItemList.OrderBy(w => Math.Abs(w.GetVisionY(isZ1) - yPos)).First();
        }

        /// <summary>
        /// 获取当前片是否完成对准标志
        /// </summary>
        /// <returns>对准完成？</returns>
        public bool IsCurrentAlignOk()
        {
            return CutPosData.IsWaferAlignOk;
        }

        /// <summary>
        /// 设置当前片对位完成
        /// </summary>
        /// <param name="isAlignOk">对准完成？</param>
        public void SetCurrentIsAlignOk(bool isAlignOk)
        {
            CutPosData.IsWaferAlignOk = isAlignOk;
            CutPosData.Write();
        }

        /// <summary>
        /// 保存当前切割使用参数
        /// </summary>
        /// <param name="cutChList">切割通道顺序</param>
        /// <param name="cutMethod">切割方式</param>
        /// <param name="cutMode">切割模式</param>
        /// <param name="cutDirection">切割方向</param>
        /// <param name="processOpType">当前加工模式</param>
        public void SaveCuttingParam(List<EChannelType> cutChList, CutMethod cutMethod, CutMode cutMode, CutDirection cutDirection, ProcessOpType processOpType)
        {
            //缓存当前切割参数
            CutPosData.CutOrderChList = cutChList;
            CutPosData.CutMethod = cutMethod;
            CutPosData.CutMode = cutMode;
            CutPosData.CutDirection = cutDirection;
            CutPosData.ProcessOpType = processOpType;

            CutPosData.Write();
        }

        /// <summary>
        /// 保存当前切割使用Sub参数
        /// </summary>
        /// <param name="sub_IndexItem">Sub参数</param>
        public void SaveSubIndexItemParam(Sub_IndexItem sub_IndexItem)
        {
            //缓存当前切割参数
            CutPosData.Sub_IndexItem = sub_IndexItem;
        }

        /// <summary>
        /// 保存当前切割使用RecipeInfo参数
        /// </summary>
        /// <param name="recipeInfoItem">配方信息参数</param>
        public void SaveRecipeInfoParam(RecipeInfoItem recipeInfoItem)
        {
            //缓存当前切割参数
            CutPosData.LastRecipeInfoItem = recipeInfoItem;
        }

        /// <summary>
        /// 清空并初始化切割完成的Ch集合
        /// </summary>
        public void ClearCutFinishedCh()
        {
            CutPosData.LastChannel = null;
            CutPosData.Write();
        }

        /// <summary>
        /// 指示当前片的当前通道是否切割完成
        /// </summary>
        /// <param name="eChannel">通道</param>
        /// <returns>
        /// true : 切割完成
        /// <br/>
        /// false: 切割未完成
        /// </returns>
        public bool IsCurrentChCutFinished(EChannelType eChannel)
        {
            if (CutPosData.CutFinishChList.Contains(eChannel))
            {
                LogService.LogDebugInfo($"当前通道:{eChannel},切割完成跳过此通道切割!");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 是否继续切割
        /// </summary>
        /// <param name="eChannel">检测CH编号</param>
        /// <returns>true：继续上一次切割；false：新切割</returns>
        public bool ShouldContinueCutting(EChannelType? eChannel = null)
        {
            try
            {
                EChannelType? currentCH = null;

                if (eChannel == null)
                {
                    currentCH = CutPosData.LastChannel;
                }
                else
                {
                    currentCH = eChannel;
                }

                return currentCH != null && CutPosData.GetCHCutlineData(currentCH.Value).CutStart && (!CutPosData.GetCHCutlineData(currentCH.Value).CutFinished) && CutPosData.GetCHCutlineData(currentCH.Value).IsCutDataConvertered;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 是否可以重新生成切割道
        /// </summary>
        /// <param name="eChannel">指定CH</param>
        /// <returns>true:可以重新生成切割道</returns>
        public bool CanReGenerateCutline(EChannelType? eChannel = null)
        {
            try
            {
                EChannelType? currentCH = null;

                if (eChannel == null)
                {
                    currentCH = CutPosData.LastChannel;
                }
                else
                {
                    currentCH = eChannel;
                }

                //优化判断条件 仅对位OK 并且当前面不存在切割数据时才允许进行重新生成切割数据的动作
                ProcessTempData processState = IoC.Get<ProcessTempData>();


                var channelAlignData = processState.CHAlignDic.Find(w => w.ChannelType == currentCH);
                if (channelAlignData == null && processState.CutMode == CutMode.Sub_Index)
                {
                    //获取当前面的对应参数
                    Sub_IndexParameter subIndexPara = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem.GetSubIndexDic()[currentCH.Value];
                    channelAlignData = processState.CHAlignDic.Find(w => w.ChannelType.ToString() == subIndexPara.BindingCH);
                }

                if (channelAlignData != null)
                {
                    if (channelAlignData.IsAligned)
                    {
                        if (!CutPosData.ChannelDataDicLst.Exists(w => w.ChannelType == currentCH))
                        {
                            return true;
                        }
                        else
                        {
                            if (CutPosData.ChannelDataDicLst.Find(w => w.ChannelType == currentCH).Cutlines == null)
                            {
                                return true;
                            }
                            else
                            {
                                if (CutPosData.ChannelDataDicLst.Find(w => w.ChannelType == currentCH).Cutlines.Count == 0)
                                {
                                    return true;
                                }
                            }
                        }
                    }
                }

                if (!SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.AlignIsWork)
                {
                    if (!CutPosData.ChannelDataDicLst.Exists(w => w.ChannelType == currentCH))
                    {
                        return true;
                    }
                    else
                    {
                        if (CutPosData.ChannelDataDicLst.Find(w => w.ChannelType == currentCH).Cutlines == null)
                        {
                            return true;
                        }
                        else
                        {
                            if (CutPosData.ChannelDataDicLst.Find(w => w.ChannelType == currentCH).Cutlines.Count == 0)
                            {
                                return true;
                            }
                        }
                    }
                }

                return false;

                //判断是否可以继续切割 true:可以继续切割 false:不可以继续切割
                bool canContinue = currentCH != null && CutPosData.GetCHCutlineData(currentCH.Value).CutStart && !CutPosData.GetCHCutlineData(currentCH.Value).CutFinished && CutPosData.GetCHCutlineData(currentCH.Value).IsCutDataConvertered;

                //判读配方是否一致
                bool checkHistroyRecipeOK = CheckHistroyRecipeOK();

                return !(canContinue && checkHistroyRecipeOK);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 判断历史配方是否与当前配方一致
        /// </summary>
        /// <returns>true:一致 false:不一致</returns>
        private bool CheckHistroyRecipeOK()
        {
            RecipeInfoItem lastRecipeInfoItem = CutPosData.LastRecipeInfoItem;
            SDCParameter sdcParameter = SDCManager.Instance.ParamterManager.Parameter;

            if (lastRecipeInfoItem == null)
                return false;

            if (lastRecipeInfoItem.WaferShape != sdcParameter.RecipeInfoItem.WaferShape)
            {
                return false;
            }

            if (lastRecipeInfoItem.WaferShape == WaferShape.Rectangle)
            {
                if (lastRecipeInfoItem.SquareCH1 != sdcParameter.RecipeInfoItem.SquareCH1)
                {
                    return false;
                }
                if (lastRecipeInfoItem.SquareCH2 != sdcParameter.RecipeInfoItem.SquareCH2)
                {
                    return false;
                }
            }
            else
            {
                if (lastRecipeInfoItem.OWaferSize != sdcParameter.RecipeInfoItem.OWaferSize)
                {
                    return false;
                }

                if (lastRecipeInfoItem.ODiameter != sdcParameter.RecipeInfoItem.ODiameter)
                {
                    return false;
                }
            }

            if (sdcParameter.RecipeInfoItem.CutMode == CutMode.Sub_Index)
            {
                //SubIndex功能判定
                if (!IsSubindexParaChanged(CutPosData.Sub_IndexItem))
                {
                    return false;
                }
            }
            else
            {
                if (lastRecipeInfoItem.Ch1Index != sdcParameter.RecipeInfoItem.Ch1Index)
                {
                    return false;
                }

                if (lastRecipeInfoItem.Ch2Index != sdcParameter.RecipeInfoItem.Ch2Index)
                {
                    return false;
                }

                if (CutPosData.CutMethod != sdcParameter.RecipeInfoItem.CutMethod)
                {
                    return false;
                }

                if (CutPosData.CutDirection != sdcParameter.RecipeInfoItem.CutDirection)
                {
                    return false;
                }

                CHOrder lastCHOrder = CutPosData.CutOrderChList.First() == EChannelType.CH1 ? CHOrder.CH1isFirst : CHOrder.CH2isFirst;

                if (lastCHOrder != sdcParameter.RecipeInfoItem.CHOrder)
                {
                    var currentOrder = sdcParameter.RecipeInfoItem.CHOrder == CHOrder.CH1isFirst ? "CH1—>CH2" : "CH2—>CH1";
                    var lastOrder = lastCHOrder == CHOrder.CH1isFirst ? "CH1—>CH2" : "CH2—>CH1";
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 继续上次切割需要判断前后两次的Subindex设置是否更改
        /// </summary>
        /// <param name="LastItem">前次SubIndex参数</param>
        private bool IsSubindexParaChanged(Sub_IndexItem LastItem)
        {
            var currentItem = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem;

            if (!Contrast(LastItem, currentItem))
            {
                return false;
            }

            List<Sub_IndexParameter> lastList = LastItem.GetSubIndexDic().Values.ToList();
            List<Sub_IndexParameter> curList = currentItem.GetSubIndexDic().Values.ToList();

            for (int i = 0; i < lastList.Count; i++)
            {
                var lastItemData = lastList[i];
                var currentItemData = curList[i];

                if (!Contrast(lastItemData, currentItemData, $"通道:{lastItemData.ChannelType},"))
                {
                    return false;
                }
                if (lastItemData.CutLinesList.Count == currentItemData.CutLinesList.Count)
                {
                    for (int j = 0; j < lastItemData.CutLinesList.Count; j++)
                    {
                        if (!Contrast(lastItemData.CutLinesList[j], currentItemData.CutLinesList[j], $"通道:{lastItemData.ChannelType},No:{j + 1},"))
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 对比函数
        /// </summary>
        /// <param name="LastItem"></param>
        /// <param name="CurrentItem"></param>
        private bool Contrast(object LastItem, object CurrentItem, string tip = "")
        {
            var needCheckFields = CurrentItem.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public).ToList();
            for (int i = 0; i < needCheckFields.Count; i++)
            {
                var filed = needCheckFields[i];
                var needCheckfileds = filed.GetCustomAttributes(typeof(NeedCheckAttribute), false);
                if (needCheckfileds.Length > 0)
                {
                    if (filed.PropertyType.IsValueType || filed.PropertyType.Equals(typeof(string)))
                    {
                        var lastItemValue = filed.GetValue(LastItem).ToString();
                        var currentItemValue = filed.GetValue(CurrentItem).ToString();
                        if (lastItemValue != currentItemValue)
                        {
                            var name = ((NeedCheckAttribute)needCheckfileds[0]).FiledName;
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 生成切割指令
        /// </summary>
        /// <param name="channelType">通道类型</param>
        /// <param name="isContinueCut">true:继续上一次切割；false:新切割</param>
        /// <param name="cutOrSharpen">true:切割；false:磨刀</param>
        /// <param name="cutMethod">切割方式</param>
        /// <returns>生成切割指令结果</returns>
        public bool GenerateCutCmdData(EChannelType channelType, bool isContinueCut, bool cutOrSharpen, CutMethod cutMethod)
        {
            var cutLineData = cutOrSharpen ? this.CutPosData.GetCHCutlineData(channelType).Cutlines : this.CutPosData.GetCHCutlineData(channelType).SharpenData;

            int repeatCount = 1;
            var processData = IoC.Get<ProcessTempData>();

            var tempCutCmd = _cutCmdHelper.GetCutCmdFromPosLists(cutLineData, !cutOrSharpen, this.CutPosData.CurrentProductId, isContinueCut);

            if (tempCutCmd == null)
            {
                return false;
            }

            if (processData.CutMode == CutMode.Sub_Index && cutOrSharpen)
            {
                int repeatCounter = 0;

                foreach(var item in cutLineData[0].SubIndexSegParas)
                {
                    repeatCounter += item.Count;
                }

                repeatCount = Math.Max(repeatCounter, repeatCount);
            }

            CutLineCount = (cutOrSharpen ? (cutMethod == CutMethod.Step) ? (2 * cutLineData.Count) : cutLineData.Count : cutLineData.Count) * repeatCount;

            this.CutPosData.GetCHCutlineData(channelType).IsCutDataConvertered = true;

            if (isContinueCut)
            {
                //去除切割过的指令继续切割
                CutCmdData = tempCutCmd.Skip(this.CutPosData.GetCHCutlineData(channelType).CutLineIndex).ToList();
                _lastContinueIndex = this.CutPosData.GetCHCutlineData(channelType).CutLineIndex;

                //继续切割后第一道不能执行Index检测
                if (CutCmdData.Count > 0)
                    CutCmdData[0].IndexCheck = false;
            }
            else
            {
                _lastContinueIndex = 0;
                CutCmdData = tempCutCmd;
            }

            Z1CutLineCount = 0;
            Z2CutLineCount = 0;
            for (int i = 0; i < _lastContinueIndex; i++)
            {
                if (i < tempCutCmd.Count)
                {
                    if (tempCutCmd[i].Z1Info.Enable)
                    {
                        Z1CutLineCount++;
                    }

                    if (tempCutCmd[i].Z2Info.Enable)
                    {
                        Z2CutLineCount++;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 设定切割开始标志
        /// </summary>
        /// <param name="channelType">通道类型</param>
        public void SetStartCutCmd(EChannelType channelType)
        {
            this.CutPosData.GetCHCutlineData(channelType).CutStart = true;
            CutPosData.LastChannel = channelType;
            this.CutPosData.Write();
        }

        /// <summary>
        /// 设定切割完成标志
        /// </summary>
        /// <param name="channelType">通道类型</param>
        public void SetFinishedCutCmd(EChannelType channelType)
        {
            this.CutPosData.GetCHCutlineData(channelType).CutFinished = true;
            this.CutPosData.Write();
        }

        /// <summary>
        /// 设定当前切割道序号
        /// </summary>
        /// <param name="index">切割道序号</param>
        /// <param name="channelType">通道类型</param>
        /// <param name="cutOrSharpen">切割/磨刀 true:磨刀 false:切割</param>
        public void SetCutCmdIndex(int index, EChannelType channelType, bool cutOrSharpen)
        {
            if (!cutOrSharpen)
            {
                CmdIndex = index;

                this.CutPosData.GetCHCutlineData(channelType).CutLineIndex = _lastContinueIndex + index;

                this.CutPosData.Write();
            }
            else
            {
                CmdIndex = index;
            }
        }

        /// <summary>
        /// 实时更新当前面的切割速度与切割高度
        /// </summary>
        /// <param name="index">切割ID</param>
        /// <param name="cutLineCmdList">切割命令集合</param>
        /// <param name="processTempData">切割中流程数据</param>
        /// <param name="sDCParameter">参数类</param>
        public void UpdateCutCmdSpeedAndHeight(int index, List<CutLineCmdItem> cutLineCmdList, ProcessTempData processTempData, SDCParameter sDCParameter)
        {
            for (int i = index; i < cutLineCmdList.Count; i++)
            {
                if (processTempData.IsNeedUpdateCutSpeed)
                {
                    cutLineCmdList[i].Speed = (float)processTempData.CutSpeedValue;
                    cutLineCmdList[i].DefaultSpeed = (float)processTempData.CutSpeedValue;
                }

                if (processTempData.IsNeedUpdateZ1CutHight && cutLineCmdList[i].Z1Info.Enable && cutLineCmdList[i].Z1Info.Z != 2)
                {
                    if (processTempData.CutMode == CutMode.Sub_Index)
                    {
                        //获取刀高补偿值
                        double z1HeightOffset = processTempData.Z1SingleHeightOffset;
                        double z1Height = cutLineCmdList[i].Z1Info.Z_PV + z1HeightOffset;

                        cutLineCmdList[i].Z1Info.Z = (float)(sDCParameter.BladeSetupParameter.Z1SetupInformation.High + sDCParameter.EquipmentParameter.SetupPosParameter.Z1SubCTHeightOffset + IoC.Get<AutoHeightDrop>().GetDropHeightOffset(true) - z1Height);
                        cutLineCmdList[i].Z1Info.Z_PV = z1Height;
                    }
                    else
                    {
                        cutLineCmdList[i].Z1Info.Z = (float)(sDCParameter.BladeSetupParameter.Z1SetupInformation.High + sDCParameter.EquipmentParameter.SetupPosParameter.Z1SubCTHeightOffset + IoC.Get<AutoHeightDrop>().GetDropHeightOffset(true) - processTempData.Z1Height);
                        cutLineCmdList[i].Z1Info.Z_PV = processTempData.Z1Height;
                    }
                }

                if (processTempData.IsNeedUpdateZ2CutHight && cutLineCmdList[i].Z2Info.Enable && cutLineCmdList[i].Z2Info.Z != 2)
                {
                    if (processTempData.CutMode == CutMode.Sub_Index)
                    {
                        //获取刀高补偿值
                        double z2HeightOffset = processTempData.Z2SingleHeightOffset;
                        double z2Height = cutLineCmdList[i].Z2Info.Z_PV + z2HeightOffset;

                        cutLineCmdList[i].Z2Info.Z = (float)(sDCParameter.BladeSetupParameter.Z2SetupInformation.High + sDCParameter.EquipmentParameter.SetupPosParameter.Z2SubCTHeightOffset + IoC.Get<AutoHeightDrop>().GetDropHeightOffset(false) - z2Height);
                        cutLineCmdList[i].Z2Info.Z_PV = z2Height;
                    }
                    else
                    {
                        cutLineCmdList[i].Z2Info.Z = (float)(sDCParameter.BladeSetupParameter.Z2SetupInformation.High + sDCParameter.EquipmentParameter.SetupPosParameter.Z2SubCTHeightOffset + IoC.Get<AutoHeightDrop>().GetDropHeightOffset(false) - processTempData.Z2Height);
                        cutLineCmdList[i].Z2Info.Z_PV = processTempData.Z2Height;
                    }
                }
            }

            processTempData.IsNeedUpdateCutSpeed = false;
            processTempData.IsNeedUpdateZ1CutHight = false;
            processTempData.IsNeedUpdateZ2CutHight = false;

            if (index < cutLineCmdList.Count)
            {
                cutLineCmdList[index].IsNeedUpdateSpeed = false;
                cutLineCmdList[index].IsNeedUpdateZ1Height = false;
                cutLineCmdList[index].IsNeedUpdateZ2Height = false;
            }
        }

        /// <summary>
        /// 更新切割位置
        /// </summary>
        /// <param name="cutCmdIndex">指令序号</param>
        /// <param name="cutLineCmdList">切割命令集合</param>
        /// <param name="cutlineItems">切割指令集合</param>
        /// <param name="currentCutMethod">当前使用切割模式（临时加入）</param>
        /// <param name="isOnlyUpdateCmdPos">true:仅更新切割位置 false：全部数据更新（用于处理Step模式下Z2切割道补偿无法及时生效的问题）</param>
        public void UpdateCutCmdPos(int cutCmdIndex, List<CutLineCmdItem> cutLineCmdList, List<CutLineItem> cutlineItems, CutMethod currentCutMethod, bool isOnlyUpdateCmdPos = false)
        {
            int index = cutCmdIndex;

            double oldValue = 0d;
            double newValue = 0d;

            if (index >= 1)
            {
                index = cutCmdIndex - 1;
            }

            if (cutLineCmdList[index].Z1Info.TargetOffset != 0 || cutLineCmdList[index].Z2Info.TargetOffset != 0 ||
                cutLineCmdList[index].Z1Info.KerfOffset != 0 || cutLineCmdList[index].Z2Info.KerfOffset != 0)
            {
                HashSet<int> targetAdjustHashSet = new HashSet<int>();

                for (int i = index; i < cutLineCmdList.Count; i++)
                {
                    #region 更新Y位置
                    if (cutLineCmdList[index].Z1Info.TargetOffset != 0 && cutLineCmdList[index].Z1Info.Id != -1)
                    {
                        //只有实切的切割道进行生成位置补偿 考虑到切割方向的影响
                        if (cutLineCmdList[i].Z1Info.Enable)
                        {
                            CutLineItem cutLineItem = cutlineItems.Find(w => w.Id == cutLineCmdList[i].Z1Info.Id);

                            if (!targetAdjustHashSet.Contains(cutLineCmdList[i].Z1Info.Id))
                            {
                                targetAdjustHashSet.Add(cutLineCmdList[i].Z1Info.Id);

                                oldValue = cutLineItem.GetVisionY(true);

                                if (ParameterManager.Instance.Parameter.UserDefine.Item.IsTargetIndependent && CutPosData.CutMethod == CutMethod.Step)
                                {
                                    cutLineItem.Z1TargetOffset += cutLineCmdList[index].Z1Info.TargetOffset;
                                }
                                else
                                {
                                    cutLineItem.VisionY = oldValue + cutLineCmdList[index].Z1Info.TargetOffset;
                                }

                                newValue = cutLineItem.GetVisionY(true);

                                LogService.LogDebugInfo($"验证切割道Z1：TargetOffset【原值:{oldValue:f5}】,【新值:{newValue:f5}】,【补偿值:{cutLineCmdList[index].Z1Info.TargetOffset:f5}】,【Index:{i}】,【ID:{cutLineCmdList[i].Z1Info.Id}】");
                            }
                        }

                        oldValue = cutLineCmdList[i].Z1Info.Y;

                        cutLineCmdList[i].Z1Info.Y += (float)cutLineCmdList[index].Z1Info.TargetOffset;

                        newValue = cutLineCmdList[i].Z1Info.Y;

                        LogService.LogDebugInfo($"验证切割指令Z1：TargetOffset【原值:{oldValue:f5}】,【新值:{newValue:f5}】,【补偿值:{cutLineCmdList[index].Z1Info.TargetOffset:f5}】,【Index:{i}】,【ID:{cutLineCmdList[i].Z1Info.Id}】");
                    }

                    if (cutLineCmdList[index].Z1Info.KerfOffset != 0 && cutLineCmdList[index].Z1Info.Enable && !isOnlyUpdateCmdPos)
                    {
                        oldValue = cutLineCmdList[i].Z1Info.Y;

                        cutLineCmdList[i].Z1Info.Y += (float)cutLineCmdList[index].Z1Info.KerfOffset;

                        newValue = cutLineCmdList[i].Z1Info.Y;

                        LogService.LogDebugInfo($"验证切割指令Z1：KerfOffset【原值:{oldValue:f5}】,【新值:{newValue:f5}】,【补偿值:{cutLineCmdList[index].Z1Info.KerfOffset:f5}】,【Index:{i}】,【ID:{cutLineCmdList[i].Z1Info.Id}】");
                    }

                    if (cutLineCmdList[index].Z2Info.TargetOffset != 0 && cutLineCmdList[index].Z2Info.Id != -1)
                    {
                        //只有实切的切割道进行生成位置补偿
                        if (cutLineCmdList[i].Z2Info.Enable)
                        {
                            //处于Step模式下，此处进行过Z1的切割道补偿后，Z2应不再进行切割道位置补偿(主要防止重新生成切割指令时重复补偿)
                            if (ParameterManager.Instance.Parameter.UserDefine.Item.IsTargetIndependent || currentCutMethod != CutMethod.Step)
                            {
                                CutLineItem cutLineItem = cutlineItems.Find(w => w.Id == cutLineCmdList[i].Z2Info.Id);

                                if (ParameterManager.Instance.Parameter.UserDefine.Item.IsTargetIndependent || !targetAdjustHashSet.Contains(cutLineCmdList[i].Z2Info.Id))
                                {
                                    targetAdjustHashSet.Add(cutLineCmdList[i].Z2Info.Id);

                                    oldValue = cutLineItem.GetVisionY(false);

                                    if (ParameterManager.Instance.Parameter.UserDefine.Item.IsTargetIndependent && CutPosData.CutMethod == CutMethod.Step)
                                    {
                                        cutLineItem.Z2TargetOffset += cutLineCmdList[index].Z2Info.TargetOffset;
                                    }
                                    else
                                    {
                                        cutLineItem.VisionY = oldValue + cutLineCmdList[index].Z2Info.TargetOffset;
                                    }

                                    newValue = cutLineItem.GetVisionY(false);

                                    LogService.LogDebugInfo($"验证切割道Z2：TargetOffset【原值:{oldValue:f5}】,【新值:{newValue:f5}】,【补偿值:{cutLineCmdList[index].Z2Info.TargetOffset:f5}】,【Index:{i}】,【ID:{cutLineCmdList[i].Z2Info.Id}】");
                                }
                            }
                        }

                        oldValue = cutLineCmdList[i].Z2Info.Y;

                        cutLineCmdList[i].Z2Info.Y -= (float)cutLineCmdList[index].Z2Info.TargetOffset;

                        newValue = cutLineCmdList[i].Z2Info.Y;

                        LogService.LogDebugInfo($"验证切割指令Z2：TargetOffset【原值:{oldValue:f5}】,【新值:{newValue:f5}】,【补偿值:{cutLineCmdList[index].Z2Info.TargetOffset:f5}】,【Index:{i}】,【ID:{cutLineCmdList[i].Z2Info.Id}】");
                    }

                    if (currentCutMethod == CutMethod.Step)
                    {
                        //Step模式下Z2未上Die时，仍进行基准线补偿
                        if (cutLineCmdList[index].Z2Info.KerfOffset != 0 && !isOnlyUpdateCmdPos)
                        {
                            oldValue = cutLineCmdList[i].Z2Info.Y;

                            cutLineCmdList[i].Z2Info.Y += (float)cutLineCmdList[index].Z2Info.KerfOffset;

                            newValue = cutLineCmdList[i].Z2Info.Y;

                            LogService.LogDebugInfo($"验证切割指令Z2：KerfOffset【原值:{oldValue:f5}】,【新值:{newValue:f5}】,【补偿值:{cutLineCmdList[index].Z2Info.KerfOffset:f5}】,【Index:{i}】,【ID:{cutLineCmdList[i].Z2Info.Id}】");
                        }
                    }
                    else
                    {
                        if (cutLineCmdList[index].Z2Info.KerfOffset != 0 && cutLineCmdList[index].Z2Info.Enable && !isOnlyUpdateCmdPos)
                        {
                            oldValue = cutLineCmdList[i].Z2Info.Y;

                            cutLineCmdList[i].Z2Info.Y += (float)cutLineCmdList[index].Z2Info.KerfOffset;

                            newValue = cutLineCmdList[i].Z2Info.Y;

                            LogService.LogDebugInfo($"验证切割指令Z2：KerfOffset【原值:{oldValue:f5}】,【新值:{newValue:f5}】,【补偿值:{cutLineCmdList[index].Z2Info.KerfOffset:f5}】,【Index:{i}】,【ID:{cutLineCmdList[i].Z2Info.Id}】");
                        }
                    }

                    #endregion
                }

                cutLineCmdList[index].Z1Info.TargetOffset = 0;
                cutLineCmdList[index].Z2Info.TargetOffset = 0;

                //保存切割位置变更
                this.CutPosData.Write();

                if ((cutLineCmdList[index].Z1Info.KerfOffset != 0 || cutLineCmdList[index].Z2Info.KerfOffset != 0) && !isOnlyUpdateCmdPos)
                {
                    //保存基准先偏移
                    if (cutLineCmdList[index].Z1Info.KerfOffset != 0)
                    {
                        //实际进行基准线补偿时才进行基准线校准标志的复位动作
                        if (SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedBaseLine)
                        {
                            SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter.Item.Z1BladeInfoItem.NeedBaseLine = false;
                        }

                        double oldY1Offset = _parameter.OffsetParameter.BladeToCameraOffsetY1;
                        _parameter.OffsetParameter.BladeToCameraOffsetY1 += cutLineCmdList[index].Z1Info.KerfOffset;

                        LogService.LogInfoProcess($"HA{(!cutLineCmdList[index].Z1Info.IsKerfManualAdjust ? "1K" : "1")},{_parameter.OffsetParameter.BladeToCameraOffsetY1:f5},{oldY1Offset:f5}", $"HA{(!cutLineCmdList[index].Z1Info.IsKerfManualAdjust ? "1K" : "1")}");
                        cutLineCmdList[index].Z1Info.KerfOffset = 0;
                    }

                    if (cutLineCmdList[index].Z2Info.KerfOffset != 0)
                    {
                        //实际进行基准线补偿时才进行基准线校准标志的复位动作
                        if (SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedBaseLine)
                        {
                            SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter.Item.Z2BladeInfoItem.NeedBaseLine = false;
                        }

                        double oldY2Offset = _parameter.OffsetParameter.BladeToCameraOffsetY2;
                        _parameter.OffsetParameter.BladeToCameraOffsetY2 += cutLineCmdList[index].Z2Info.KerfOffset;

                        LogService.LogInfoProcess($"HA{(!cutLineCmdList[index].Z2Info.IsKerfManualAdjust ? "2K" : "2")},{_parameter.OffsetParameter.BladeToCameraOffsetY2:f5},{oldY2Offset:f5}", $"HA{(!cutLineCmdList[index].Z2Info.IsKerfManualAdjust ? "2K" : "2")}");
                        cutLineCmdList[index].Z2Info.KerfOffset = 0;
                    }

                    _parameter.OffsetParameter.Write();
                }
            }
        }

        /// <summary>
        /// 变更切割道Kerf检查频率
        /// </summary>
        /// <param name="index">第几刀</param>
        /// <param name="cutMethod">切割模式</param>
        public void UpdateKerfFrequence(int index, CutMethod cutMethod)
        {
            ProcessTempData processState = IoC.Get<ProcessTempData>();
            List<CutLineItem> cutLines = CutPosData.GetCHCutlineData(processState.CurrentChannel).Cutlines;

            //从下一刀开始更改切割检查频率
            for (int i = index + 1; i < CutCmdData.Count; i++)
            {
                if (CutCmdData[i].ForceKerf)
                {
                    continue;
                }

                if (processState.CutMode == CutMode.Sub_Index)
                {
                    var cutCmdLineData = CutCmdData[i];

                    //切割过程中修改频率 则需要根据切割道顺序来进行检测判断
                    if (CutCmdData[i].Z1Info.Enable)
                    {
                        bool targetCheckEnable = _cutCmdHelper.IsNeedCheck(cutCmdLineData.Z1Info.CutIndex + 1, true, this.CutPosData.CurrentProductId);
                        bool kerfCheckEnable = _cutCmdHelper.IsNeedCheck(cutCmdLineData.Z1Info.CutIndex + 1, false, this.CutPosData.CurrentProductId);
                        bool twiceCheckEnable = _cutCmdHelper.IsTwiceCheck(cutCmdLineData.Z1Info.CutIndex + 1, this.CutPosData.CurrentProductId, kerfCheckEnable);

                        if (cutCmdLineData.IsLastCmd)
                        {
                            CutCmdData[i].Z1Info.TargetCheckEnable = targetCheckEnable;
                            CutCmdData[i].Z1Info.KerfCheckEnable = kerfCheckEnable;
                            CutCmdData[i].Z1Info.IsTwiceKerfCheck = twiceCheckEnable;
                        }

                        CutLineItem cutline = cutLines.Find(w => w.Id == CutCmdData[i].Z1Info.Id);
                        if (cutline != null)
                        {
                            int cutlineIndex = cutLines.FindIndex(w => w.Id == CutCmdData[i].Z1Info.Id);
                            cutline.IsNeedTargetOrKerf = kerfCheckEnable || targetCheckEnable;
                            LogService.LogDebugInfo(string.Format("Z1中途修改频率后第{0}个切割道，IsNeedCheck = {1}", cutlineIndex, cutline.IsNeedTargetOrKerf));
                        }
                    }

                    if (CutCmdData[i].Z2Info.Enable)
                    {
                        bool targetCheckEnable = false;
                        bool kerfCheckEnable = false;

                        if (cutMethod == CutMethod.Z2)
                        {
                            targetCheckEnable = _cutCmdHelper.IsNeedCheck(cutCmdLineData.Z2Info.CutIndex + 1, true, this.CutPosData.CurrentProductId, isZ1: false);
                            kerfCheckEnable = _cutCmdHelper.IsNeedCheck(cutCmdLineData.Z2Info.CutIndex + 1, false, this.CutPosData.CurrentProductId, isZ1: false);
                        }
                        else if (cutMethod == CutMethod.Dual || cutMethod == CutMethod.Step)
                        {
                            targetCheckEnable =
                            _cutCmdHelper.IsZ2NeedCheck(_parameter.KerfCheckItem.KerfCheckModelZ2, _parameter.KerfCheckItem.KerfCheckModelZ2Start, _parameter.KerfCheckItem.KerfCheckMeode_Z2Fre, CutCmdData[i].Z1Info.KerfCheckEnable, cutCmdLineData.Z2Info.CutIndex + 1, this.CutPosData.CurrentProductId, true, cutMethod);

                            kerfCheckEnable =
                            _cutCmdHelper.IsZ2NeedCheck(_parameter.KerfCheckItem.KerfCheckModelZ2, _parameter.KerfCheckItem.KerfCheckModelZ2Start, _parameter.KerfCheckItem.KerfCheckMeode_Z2Fre, CutCmdData[i].Z1Info.KerfCheckEnable, cutCmdLineData.Z2Info.CutIndex + 1, this.CutPosData.CurrentProductId, false, cutMethod);
                        }

                        CutCmdData[i].Z2Info.TargetCheckEnable = targetCheckEnable;
                        CutCmdData[i].Z2Info.KerfCheckEnable = kerfCheckEnable;

                        if (processState.CutMethod != CutMethod.Step)
                        {
                            CutLineItem cutline1 = cutLines.Find(w => w.Id == CutCmdData[i].Z2Info.Id);
                            if (cutline1 != null)
                            {
                                int cutlineIndex = cutLines.FindIndex(w => w.Id == CutCmdData[i].Z2Info.Id);
                                cutline1.IsNeedTargetOrKerf = CutCmdData[i].Z2Info.KerfCheckEnable || CutCmdData[i].Z2Info.TargetCheckEnable;
                                LogService.LogDebugInfo(string.Format("Z2中途修改频率后第{0}个切割道，IsNeedCheck = {1}", cutlineIndex, cutline1.IsNeedTargetOrKerf));
                            }
                        }
                    }
                }
                else
                {
                    //当前切割道实切，则更新Kerf检查标签，不实切跳过
                    if (CutCmdData[i].Z1Info.Enable)
                    {
                        CutCmdData[i].Z1Info.TargetCheckEnable = _cutCmdHelper.IsNeedCheck(i + 1, true, this.CutPosData.CurrentProductId);
                        CutCmdData[i].Z1Info.KerfCheckEnable = _cutCmdHelper.IsNeedCheck(i + 1, false, this.CutPosData.CurrentProductId);
                        CutCmdData[i].Z1Info.IsTwiceKerfCheck = _cutCmdHelper.IsTwiceCheck(i + 1, this.CutPosData.CurrentProductId, CutCmdData[i].Z1Info.KerfCheckEnable);

                        CutLineItem cutline = cutLines.Find(w => w.Id == CutCmdData[i].Z1Info.Id);
                        if (cutline != null)
                        {
                            int cutlineIndex = cutLines.FindIndex(w => w.Id == CutCmdData[i].Z1Info.Id);
                            cutline.IsNeedTargetOrKerf = CutCmdData[i].Z1Info.KerfCheckEnable || CutCmdData[i].Z1Info.TargetCheckEnable;
                            LogService.LogDebugInfo(string.Format("Z1中途修改频率后第{0}个切割道，IsNeedCheck = {1}", cutlineIndex, cutline.IsNeedTargetOrKerf));
                        }
                    }

                    if (CutCmdData[i].Z2Info.Enable)
                    {
                        if (cutMethod == CutMethod.Z2)
                        {
                            CutCmdData[i].Z2Info.TargetCheckEnable = _cutCmdHelper.IsNeedCheck(i + 1, true, this.CutPosData.CurrentProductId, isZ1: false);
                            CutCmdData[i].Z2Info.KerfCheckEnable = _cutCmdHelper.IsNeedCheck(i + 1, false, this.CutPosData.CurrentProductId, isZ1: false);
                        }
                        else if (cutMethod == CutMethod.Dual || cutMethod == CutMethod.Step)
                        {
                            CutCmdData[i].Z2Info.TargetCheckEnable =
                            _cutCmdHelper.IsZ2NeedCheck(_parameter.KerfCheckItem.KerfCheckModelZ2, _parameter.KerfCheckItem.KerfCheckModelZ2Start, _parameter.KerfCheckItem.KerfCheckMeode_Z2Fre, CutCmdData[i].Z1Info.KerfCheckEnable, i + 1, this.CutPosData.CurrentProductId, true, cutMethod);

                            CutCmdData[i].Z2Info.KerfCheckEnable =
                            _cutCmdHelper.IsZ2NeedCheck(_parameter.KerfCheckItem.KerfCheckModelZ2, _parameter.KerfCheckItem.KerfCheckModelZ2Start, _parameter.KerfCheckItem.KerfCheckMeode_Z2Fre, CutCmdData[i].Z1Info.KerfCheckEnable, i + 1, this.CutPosData.CurrentProductId, false, cutMethod);
                        }

                        if (processState.CutMethod != CutMethod.Step)
                        {
                            CutLineItem cutline1 = cutLines.Find(w => w.Id == CutCmdData[i].Z2Info.Id);
                            if (cutline1 != null)
                            {
                                int cutlineIndex = cutLines.FindIndex(w => w.Id == CutCmdData[i].Z2Info.Id);
                                cutline1.IsNeedTargetOrKerf = CutCmdData[i].Z2Info.KerfCheckEnable || CutCmdData[i].Z2Info.TargetCheckEnable;
                                LogService.LogDebugInfo(string.Format("Z2中途修改频率后第{0}个切割道，IsNeedCheck = {1}", cutlineIndex, cutline1.IsNeedTargetOrKerf));
                            }
                        }
                    }
                }
            }

            //重新刷新切割道UI
            IoC.Get<IEventAggregator>().Publish(new WaferCutLineEventArgs(processState.CutMethod, cutLines, true));
        }

        /// <summary>
        /// 获取切割道数据(修正了X轴相机偏移)
        /// </summary>
        /// <param name="x">当前位置X</param>
        /// <param name="y">当前位置Y</param>
        /// <param name="centerPoint">中心点</param>
        /// <param name="radius">半径</param>
        /// <param name="startx">开始切割X位置</param>
        /// <param name="endx">结束切割X位置</param>
        /// <returns>执行成功</returns>
        public bool GetCutLine(double x, double y, Point centerPoint, double radius, double clearanceStartY, out double startx, out double endx)
        {
            startx = 0.0;
            endx = 0.0;

            //X开始间隙
            double clearanceStartX = _parameter.UserDefine.Item.ClearanceStartX;

            //X结束间隙
            double clearanceEndX = _parameter.UserDefine.Item.ClearanceEndX;

            ////Y轴内缩间隙
            //double clearanceStartY = _parameter.UserDefine.Item.ClearanceStartY;

            //参考点
            Point rulerPoint = new Point(x, y);
            Point realPoint = Algorithm.Instance.GetRealByRuler(DeviceManager.Instance.Camera_Hight.Camera.DeviceName, rulerPoint);

            double x1 = 0.0;
            double x2 = 0.0;

            if (realPoint.Y - centerPoint.Y <= radius + clearanceStartY)
            {
                // 以当前位置生成切割道,输入中心点和参考点Y坐标,计算出当前Y坐标在圆上的坐标
                var res = CalculateEllipseLineIntersection(centerPoint.X, centerPoint.Y, radius + clearanceStartX, radius + clearanceEndX, radius + clearanceStartY, realPoint.Y);
                x1 = res.Item1;
                x2 = res.Item2;
            }
            endx = x2;
            startx = x1;

            //加上刀对相机偏移
            startx += _parameter.OffsetParameter.BladeToCameraOffsetX1;
            endx += _parameter.OffsetParameter.BladeToCameraOffsetX1;
            Point realPoint1 = new Point(startx, realPoint.Y);
            Point realPoint2 = new Point(endx, realPoint.Y);
            Point rulerPoint1 = Algorithm.Instance.GetRulerByReal(DeviceManager.Instance.Camera_Hight.Camera.DeviceName, realPoint1);
            Point rulerPoint2 = Algorithm.Instance.GetRulerByReal(DeviceManager.Instance.Camera_Hight.Camera.DeviceName, realPoint2);
            startx = rulerPoint1.X;
            endx = rulerPoint2.X;
            return true;
        }

        /// <summary>
        /// 获取矩形加工物产品的切割道X轴数据
        /// </summary>
        /// <param name="x">当前位置X</param>
        /// <param name="y">当前位置Y</param>
        /// <param name="centerPoint">中心点</param>
        /// <param name="radius">半径</param>
        /// <param name="clearanceStartY">Y轴外扩间隙</param>
        /// <param name="startx">开始切割X位置</param>
        /// <param name="endx">结束切割X位置</param>
        /// <returns>执行成功</returns>
        public bool GetRectangleProductCutLine(double x, double y, Point centerPoint, double radius, double clearanceStartY, out double startx, out double endx)
        {
            startx = 0.0;
            endx = 0.0;

            //X开始间隙
            double clearanceStartX = _parameter.UserDefine.Item.ClearanceStartX;

            //X结束间隙
            double clearanceEndX = _parameter.UserDefine.Item.ClearanceEndX;

            ////Y轴内缩间隙
            //double clearanceStartY = _parameter.UserDefine.Item.ClearanceStartY;

            //参考点
            Point rulerPoint = new Point(x, y);
            Point realPoint = Algorithm.Instance.GetRealByRuler(DeviceManager.Instance.Camera_Hight.Camera.DeviceName, rulerPoint);


            double x1 = 0.0;
            double x2 = 0.0;

            // 方形加工物计算X轴
            // X轴开始位置：中心点X轴坐标-产品半径-X轴开始切割间隙
            // X轴结束位置：中心点X轴坐标+产品半径+X轴结束切割间隙
            x1 = centerPoint.X-radius-clearanceStartX;
            x2 = centerPoint.X +radius + clearanceEndX;
            endx = x2;
            startx = x1;

            //加上刀对相机偏移
            startx += _parameter.OffsetParameter.BladeToCameraOffsetX1;
            endx += _parameter.OffsetParameter.BladeToCameraOffsetX1;
            Point realPoint1 = new Point(startx, realPoint.Y);
            Point realPoint2 = new Point(endx, realPoint.Y);
            Point rulerPoint1 = Algorithm.Instance.GetRulerByReal(DeviceManager.Instance.Camera_Hight.Camera.DeviceName, realPoint1);
            Point rulerPoint2 = Algorithm.Instance.GetRulerByReal(DeviceManager.Instance.Camera_Hight.Camera.DeviceName, realPoint2);
            startx = rulerPoint1.X;
            endx = rulerPoint2.X;
            return true;
        }

        /// <summary>
        /// 计算直线和椭圆焦点
        /// </summary>
        /// <param name="centerX">圆心X</param>
        /// <param name="centerY">圆心Y</param>
        /// <param name="xLeftRadius">左椭圆半径</param>
        /// <param name="xRightRadius">右椭圆半径</param>
        /// <param name="yRadius">y半径</param>
        /// <param name="y">y值</param>
        /// <returns>椭圆与直线相交的X值</returns>
        /// <exception cref="Exception">直线未与椭圆相交</exception>
        private Tuple<double, double> CalculateEllipseLineIntersection(double centerX, double centerY, double xLeftRadius, double xRightRadius, double yRadius, double y)
        {
            if (y - centerY > yRadius)
            {
                // 无实数解
                throw new Exception("No real intersection points.");
            }
            else
            {
                /*左边侧椭圆的交点X坐标*/
                var resLeft = (1.0 - (y - centerY) * (y - centerY) / (yRadius * yRadius)) * xLeftRadius * xLeftRadius;
                var discriminantLeft = Math.Sqrt(resLeft);
                var xLocationLeft = Math.Round(centerX - discriminantLeft, 0, MidpointRounding.AwayFromZero);

                /*右侧椭圆的交点X坐标*/
                var resRight = (1.0 - (y - centerY) * (y - centerY) / (yRadius * yRadius)) * xRightRadius * xRightRadius;
                var discriminantRight = Math.Sqrt(resRight);
                var xLocationRight = Math.Round(centerX + discriminantRight, 0, MidpointRounding.AwayFromZero);

                return new Tuple<double, double>(xLocationLeft, xLocationRight);
            }
        }

        /// <summary>
        /// 计算加速到相应速度所需要的距离
        /// </summary>
        /// <param name="speed">切割速度</param>
        /// <param name="acc">加速度</param>
        /// <param name="accdistance">加速度距离</param>
        public void CalculateAccDecDistance(double speed, double acc, out double accdistance)
        {
            double t = speed / (acc <= 0 ? 10 : acc);
            accdistance = (acc * t * t / 2.0) + 2.0;
        }

        /// <summary>
        /// 清除PLC下发数据
        /// （必须切割暂停中或未开始切割才可以清除）
        /// </summary>
        /// <param name="index">第几道切割指令</param>
        /// <param name="cleanState">是否需要清除切割指令标志</param>
        /// <param name="cutLineCmd">切割数据</param>
        /// <param name="isReSendPreSpeed">是否需要重新下发预切割速度</param>
        public void ClearPLCCutData(int index, bool cleanState, CutLineCmdItem cutLineCmd, bool isReSendPreSpeed = false)
        {
            while (true)
            {
                if (!_plcControler.ClearCutData())
                {
                    LogService.LogInfoProcess($"ERRSET,O{(int)EAlarmType.ClearCutDataError:d4},清理切割数据异常");
                    var res = _alarmManager.ShowAlarm(EAlarmType.ClearCutDataError, out long spanTime);
                    if (res == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERR,{spanTime},O{(int)EAlarmType.ClearCutDataError:d4},清理切割数据异常");
                        LogService.LogInfoProcess($"ERRCLR,O{(int)EAlarmType.ClearCutDataError:d4}");
                        LogService.LogInfoProcess($"ERRRCV,清理切割数据异常,Retry");
                        continue;
                    }

                    if (res == HandleResult.Stop)
                    {
                        break;
                    }

                    LogService.LogInfoProcess($"ERR,{spanTime},O{(int)EAlarmType.ClearCutDataError:d4},清理切割数据异常");
                    LogService.LogInfoProcess($"ERRCLR,O{(int)EAlarmType.ClearCutDataError:d4}");
                    LogService.LogInfoProcess($"ERRRCV,清理切割数据异常,Cancel");
                }
                else
                {
                    break;
                }
            }

            if (cleanState)
            {
                if (cutLineCmd != null && cutLineCmd.IsSend)
                {
                    cutLineCmd.IsSend = false;
                    cutLineCmd.ReSend = true;

                    if (isReSendPreSpeed)
                    {
                        cutLineCmd.ReSendSpeed = true;
                    }

                    cutLineCmd.Z1Info.IsExecuting = false;
                    cutLineCmd.Z2Info.IsExecuting = false;
                    cutLineCmd.Z1Info.IsFinished = false;
                    cutLineCmd.Z2Info.IsFinished = false;
                }
            }

            //PLC清除数据需要2ms,固定给100，后面优化可同PLC讨论给完成信号
            Thread.Sleep(300);
            this._canSendA1OrA2 = true;
            LogService.LogDebugInfo($"切割动作：{index}切割中，PLCCutDateClear");
        }

        /// <summary>
        /// 下发切割指令数据
        /// </summary>
        /// <param name="index">切割指令序号</param>
        /// <param name="cutLineCmd">指令数据</param>
        /// <param name="totalNub">指令总数量</param>
        /// <param name="cutMethodNub">切割模式</param>
        /// <param name="cutOrSharpen">切割或者子磨刀台磨刀</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        public bool SendCutCmd(int index, CutLineCmdItem cutLineCmd, int totalNub, int cutMethodNub, bool cutOrSharpen)
        {
            //下发第i道数据，index对应plc index+1
            bool? status1 = true;
            status1 = this.UploadDataToPLC(index, cutLineCmd, totalNub, cutMethodNub, _canSendA1OrA2, cutOrSharpen);

            //PLC当前无法写入
            if (!status1.HasValue)
            {
                return false;
            }

            //写入失败
            if (status1 == false)
            {
                _sendCount++;
                LogService.LogInfoOperation(string.Format($"下发切割数据{index}：{(_canSendA1OrA2 ? "A1" : "A2")}写入失败"));
                if (_sendCount > 10)
                {
                    _sendCount = 0;
                    LogService.LogShowString($"下发切割数据：{(_canSendA1OrA2 ? "A1" : "A2")}写入失败");
                    return false;
                }
            }

            _sendCount = 0;
            if (!cutLineCmd.IsSend)
            {
                cutLineCmd.IsSend = true;
                _canSendA1OrA2 = !_canSendA1OrA2;
            }

            return true;
        }

        /// <summary>
        /// 清空测高磨刀计数-全自动开始前
        /// </summary>
        public void ClearSetUpSharpenIndex()
        {
            _cutCmdHelper.ResetFrequencyCheckBeforeAutoProcess();
        }

        /// <summary>
        /// 清空测高磨刀计数-切完一个CH后
        /// </summary>
        public void ResetSetUpSharpenIndexAfterCHCut()
        {
            _cutCmdHelper.ResetFrequencyCheckAfterCHCut();
        }

        /// <summary>
        /// 开启预切割（切割过程中的预切割全部由流程中动作开启预切割 非切割流程中的自动切割）
        /// </summary>
        public void StartPreCut(bool isPauseModify = false)
        {
            var processTempData = IoC.Get<ProcessTempData>();

            if (processTempData.OnCutHandle.WaitOne(10))
            {
                if (CmdIndex >= 0 && CmdIndex < CutCmdData.Count)
                {
                    if (CutCmdData[CmdIndex].IsExecuting)
                    {
                        LogService.LogDebugInfo("预切割下一刀触发预切割指令");

                        if (isPauseModify)
                        {
                            CutCmdData[CmdIndex].IsNeedClearData = true;
                            CutCmdData[CmdIndex + 1].ReSendSpeed = true;
                        }

                        SetCmdPreCutEnable(CmdIndex + 1, isPreCutOn: true);
                    }
                    else
                    {
                        LogService.LogDebugInfo("预切割当前道触发预切割指令");

                        PreCutManager.Instance.StartPreCut();
                    }
                }
                else
                {
                    PreCutManager.Instance.StartPreCut();
                }
            }
            else
            {
                PreCutManager.Instance.StartPreCut();
            }
        }

        /// <summary>
        /// 关闭预切割（切割过程中的预切割全部由流程中动作关闭预切割 非切割流程中的自动切割）
        /// </summary>
        public void StopPreCut(bool isPauseModify = false)
        {
            var processTempData = IoC.Get<ProcessTempData>();

            if (processTempData.OnCutHandle.WaitOne(10))
            {
                if (CmdIndex >= 0 && CmdIndex < CutCmdData.Count)
                {
                    if (CutCmdData[CmdIndex].IsExecuting)
                    {
                        if(isPauseModify)
                        {
                            CutCmdData[CmdIndex].IsNeedClearData = true;
                            CutCmdData[CmdIndex + 1].ReSendSpeed = true;
                        }

                        SetCmdPreCutEnable(CmdIndex + 1, isPreCutOn: false);
                    }
                    else
                    {
                        PreCutManager.Instance.StopPreCut();
                    }
                }
                else
                {
                    PreCutManager.Instance.StopPreCut();
                }
            }
            else
            {
                PreCutManager.Instance.StopPreCut();
            }
        }

        /// <summary>
        /// 更新切割速度
        /// </summary>
        /// <param name="cutSpeedAdjustValue">切割速度</param>
        /// <param name="preModify">提前修改数据</param>
        public void UpdateSPD(double cutSpeedAdjustValue, bool preModify = false)
        {
            var processTempData = IoC.Get<ProcessTempData>();

            if(processTempData.SetCutSpeedAdjustValue(cutSpeedAdjustValue, preModify))
            {
                if (processTempData.OnCutHandle.WaitOne(10))
                {
                    if (CmdIndex >= 0 && CmdIndex < CutCmdData.Count)
                    {
                        if (CutCmdData[CmdIndex].IsExecuting)
                        {
                            int nextCmdIndex = CmdIndex + 1;

                            if (nextCmdIndex < CutCmdData.Count)
                            {
                                LogService.LogDebugInfo("SPD下一刀触发速度变更");

                                CutCmdData[nextCmdIndex].IsNeedUpdateSpeed = true;
                            }
                        }
                        else
                        {
                            LogService.LogDebugInfo("预切割当前道触发速度变更");

                            CutCmdData[CmdIndex].IsNeedUpdateSpeed = true;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 更新Z1刀高
        /// </summary>
        /// <param name="z1HeightAdjustValue">Z1刀高调整值</param>
        /// <param name="preModify">提前修改数据</param>
        public void UpdateZ1CutHeight(double z1HeightAdjustValue, bool preModify = false)
        {
            var processTempData = IoC.Get<ProcessTempData>();

            if(processTempData.SetZ1HeightAdjustValue(z1HeightAdjustValue, preModify))
            {
                if (processTempData.OnCutHandle.WaitOne(10))
                {
                    if (CmdIndex >= 0 && CmdIndex < CutCmdData.Count)
                    {
                        if (CutCmdData[CmdIndex].IsExecuting)
                        {
                            int nextCmdIndex = CmdIndex + 1;

                            if (nextCmdIndex < CutCmdData.Count)
                            {
                                LogService.LogDebugInfo("HEI下一刀触发修改Z1刀高");

                                CutCmdData[nextCmdIndex].IsNeedUpdateZ1Height = true;
                            }
                        }
                        else
                        {
                            LogService.LogDebugInfo("HEI当前道触发修改Z1刀高");

                            CutCmdData[CmdIndex].IsNeedUpdateZ1Height = true;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 更新Z2刀高
        /// </summary>
        /// <param name="z2HeightAdjustValue">Z2刀高调整值</param>
        /// <param name="preModify">提前修改数据</param>
        public void UpdateZ2CutHeight(double z2HeightAdjustValue, bool preModify = false)
        {
            var processTempData = IoC.Get<ProcessTempData>();

            if(processTempData.SetZ2HeightAdjustValue(z2HeightAdjustValue, preModify))
            {
                if (processTempData.OnCutHandle.WaitOne(10))
                {
                    if (CmdIndex >= 0 && CmdIndex < CutCmdData.Count)
                    {
                        if (CutCmdData[CmdIndex].IsExecuting)
                        {
                            int nextCmdIndex = CmdIndex + 1;

                            if (nextCmdIndex < CutCmdData.Count)
                            {
                                LogService.LogDebugInfo("HEI下一刀触发修改Z2刀高");

                                CutCmdData[nextCmdIndex].IsNeedUpdateZ2Height = true;
                            }
                        }
                        else
                        {
                            LogService.LogDebugInfo("HEI当前道触发修改Z2刀高");

                            CutCmdData[CmdIndex].IsNeedUpdateZ2Height = true;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 设置当前道与下一刀强制开启预切割 isZ1主要用于处理
        /// </summary>
        /// <param name="cmdIndex">切割指令ID</param>
        /// <param name="isPreCutOn">true:预切割开 false:预切割关</param>
        /// <param name="isZ1">null:Z1/Z2均开启，true:Z1开启，false:Z2开启</param>
        public void SetCmdPreCutEnable(int cmdIndex, bool isPreCutOn, bool? isZ1 = null)
        {
            if (cmdIndex < CutCmdData.Count)
            {
                if (isZ1 == null)
                {
                    if (CutCmdData[cmdIndex].Z1Info.Enable)
                    {
                        if (isPreCutOn)
                        {
                            CutCmdData[cmdIndex].ReSendSpeed = true;

                            LogService.LogDebugInfo($"【预切割】Z1【{cmdIndex}】,开启");

                            CutCmdData[cmdIndex].Z1Info.IsNeedControlPreCut = new Tuple<bool, bool>(true, false);
                        }
                        else
                        {
                            CutCmdData[cmdIndex].ReSendSpeed = true;

                            LogService.LogDebugInfo($"【预切割】Z1【{cmdIndex}】,关闭");

                            CutCmdData[cmdIndex].Z1Info.IsNeedControlPreCut = new Tuple<bool, bool>(false, true);
                        }
                    }

                    if (CutCmdData[cmdIndex].Z2Info.Enable)
                    {
                        if (isPreCutOn)
                        {
                            CutCmdData[cmdIndex].ReSendSpeed = true;

                            LogService.LogDebugInfo($"【预切割】Z2【{cmdIndex}】,开启");

                            CutCmdData[cmdIndex].Z2Info.IsNeedControlPreCut = new Tuple<bool, bool>(true, false);
                        }
                        else
                        {
                            CutCmdData[cmdIndex].ReSendSpeed = true;

                            LogService.LogDebugInfo($"【预切割】Z2【{cmdIndex}】,关闭");

                            CutCmdData[cmdIndex].Z2Info.IsNeedControlPreCut = new Tuple<bool, bool>(false, true);
                        }
                    }
                }
                else
                {
                    if (isZ1.Value)
                    {
                        if (CutCmdData[cmdIndex].Z1Info.Enable)
                        {
                            if (isPreCutOn)
                            {
                                CutCmdData[cmdIndex].ReSendSpeed = true;

                                LogService.LogDebugInfo($"【预切割】Z1【{cmdIndex}】,开启");

                                CutCmdData[cmdIndex].Z1Info.IsNeedControlPreCut = new Tuple<bool, bool>(true, false);
                            }
                            else
                            {
                                CutCmdData[cmdIndex].ReSendSpeed = true;

                                LogService.LogDebugInfo($"【预切割】Z1【{cmdIndex}】,关闭");

                                CutCmdData[cmdIndex].Z1Info.IsNeedControlPreCut = new Tuple<bool, bool>(false, true);
                            }
                        }
                        else
                        {
                            //匹配第一条 处理换刀后还未开始切割时
                            var cutCmdDataList = CutCmdData.Skip(cmdIndex);

                            CutLineCmdItem cutCmdData = null;

                            if (cutCmdDataList != null)
                            {
                                if (cutCmdDataList.ToList().Count > 0)
                                {
                                    cutCmdData = cutCmdDataList.First(w => w.Z1Info.Enable);
                                }
                            }

                            if (cutCmdData != null)
                            {
                                if (isPreCutOn)
                                {
                                    cutCmdData.ReSendSpeed = true;

                                    LogService.LogDebugInfo($"【预切割】Z1【{cmdIndex}】,开启");

                                    cutCmdData.Z1Info.IsNeedControlPreCut = new Tuple<bool, bool>(true, false);
                                }
                                else
                                {
                                    cutCmdData.ReSendSpeed = true;

                                    LogService.LogDebugInfo($"【预切割】Z1【{cmdIndex}】,关闭");

                                    cutCmdData.Z1Info.IsNeedControlPreCut = new Tuple<bool, bool>(false, true);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (CutCmdData[cmdIndex].Z2Info.Enable)
                        {
                            if (isPreCutOn)
                            {
                                CutCmdData[cmdIndex].ReSendSpeed = true;

                                LogService.LogDebugInfo($"【预切割】Z2【{cmdIndex}】,开启");

                                CutCmdData[cmdIndex].Z2Info.IsNeedControlPreCut = new Tuple<bool, bool>(true, false);
                            }
                            else
                            {
                                CutCmdData[cmdIndex].ReSendSpeed = true;

                                LogService.LogDebugInfo($"【预切割】Z2【{cmdIndex}】,关闭");

                                CutCmdData[cmdIndex].Z2Info.IsNeedControlPreCut = new Tuple<bool, bool>(false, true);
                            }
                        }
                        else
                        {
                            //匹配第一条 处理换刀后还未开始切割时
                            CutLineCmdItem cutCmdData = null;

                            if (CutCmdData != null)
                            {
                                if (CutCmdData.ToList().Count > 0)
                                {
                                    cutCmdData = CutCmdData.First(w => w.Z2Info.Enable);
                                }
                            }

                            if (cutCmdData != null)
                            {
                                if (isPreCutOn)
                                {
                                    cutCmdData.ReSendSpeed = true;

                                    LogService.LogDebugInfo($"【预切割】Z2【{cutCmdData.Z2Info.Id}】,开启");

                                    cutCmdData.Z2Info.IsNeedControlPreCut = new Tuple<bool, bool>(true, false);
                                }
                                else
                                {
                                    LogService.LogDebugInfo($"【预切割】Z2【{cutCmdData.Z2Info.Id}】,关闭");

                                    cutCmdData.ReSendSpeed = true;

                                    cutCmdData.Z2Info.IsNeedControlPreCut = new Tuple<bool, bool>(false, true);
                                }
                            }
                        }
                    }
                }
            }
        }

        #endregion

        #region private function

        /// <summary>
        /// 移动主轴安全位置
        /// </summary>
        /// <param name="mainAxis">主轴类型</param>
        private void MoveSafePos(MainAxis mainAxis)
        {
            int count = 0;
            while (true)
            {
                try
                {
                    //避位
                    if (mainAxis == MainAxis.Z1)
                    {
                        var z1Axis = _deviceManager.GetAxisByName(AxisName.Axis_Z_1);
                        if (Math.Abs(_deviceManager.AxisMotion.GetAxisCurrentPos(z1Axis) - CutDataConverterHelper.DefaultHight) > 0.05)
                        {
                            _deviceManager.AxisMotion.SafeAbsoluteMove(z1Axis, CutDataConverterHelper.DefaultHight, true);
                        }

                        var y1Axis = _deviceManager.GetAxisByName(AxisName.Axis_Y_1);
                        var y1Home = _deviceManager.AxisMotion.GetAxisHomePos(AxisName.Axis_Y_1);
                        if (Math.Abs(_deviceManager.AxisMotion.GetAxisCurrentPos(y1Axis) - y1Home) > 0.05)
                        {
                            _deviceManager.AxisMotion.SafeAbsoluteMove(y1Axis, y1Home, true);
                        }
                    }
                    else
                    {
                        var z2Axis = _deviceManager.GetAxisByName(AxisName.Axis_Z_2);
                        if (Math.Abs(_deviceManager.AxisMotion.GetAxisCurrentPos(z2Axis) - CutDataConverterHelper.DefaultHight) > 0.05)
                        {
                            _deviceManager.AxisMotion.SafeAbsoluteMove(z2Axis, CutDataConverterHelper.DefaultHight, true);
                        }

                        var y2Axis = _deviceManager.GetAxisByName(AxisName.Axis_Y_2);
                        var y2Home = _deviceManager.AxisMotion.GetAxisHomePos(AxisName.Axis_Y_2);
                        if (Math.Abs(_deviceManager.AxisMotion.GetAxisCurrentPos(y2Axis) - y2Home) > 0.05)
                        {
                            _deviceManager.AxisMotion.SafeAbsoluteMove(y2Axis, y2Home, true);
                        }
                    }

                    break;
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                    Thread.Sleep(100);
                }

                count++;
                if (count > 10)
                {
                    string titleMsg = "主轴移动到安全位置失败";
                    LogService.LogInfoProcess($"ERRSET,X{(int)EAlarmType.MoveMainAxisSafePosAlarm:d4},{titleMsg}");
                    var res = _alarmManager.ShowAlarm(EAlarmType.MoveMainAxisSafePosAlarm, out long spanTime, titleMsg);
                    LogService.LogInfoProcess($"ERR,{spanTime},X{(int)EAlarmType.MoveMainAxisSafePosAlarm:d4},{titleMsg}");
                    LogService.LogInfoProcess($"ERRCLR,X{(int)EAlarmType.MoveMainAxisSafePosAlarm:d4}");
                    if (res == HandleResult.Retry)
                    {
                        count = 0;
                    }
                    else if (res == HandleResult.Stop)
                    {
                        throw new ProcessCanceledException((int)EAlarmType.MoveMainAxisSafePosAlarm);
                    }
                }
            }
        }

        /// <summary>
        /// 计算当前Y值是否在晶圆范围内
        /// </summary>
        /// <param name="center">圆心</param>
        /// <param name="radius">半径</param>
        /// <param name="y">y轴位置</param>
        /// <param name="x1">交点x1</param>
        /// <param name="x2">交点x2</param>
        /// <returns>
        /// true : 存在交点
        /// <br/>
        /// false: 不存在交点
        /// </returns>
        public bool GetTwoXFromCircle(Point center, double radius, double y, out double x1, out double x2)
        {
            x1 = 0.0;
            x2 = 0.0;

            x1 = -1 * Math.Sqrt(radius * radius - (y - center.Y) * (y - center.Y)) + center.X;
            if (x1.ToString() == "NaN")
            {
                return false;
            }

            x2 = Math.Sqrt(radius * radius - (y - center.Y) * (y - center.Y)) + center.X;
            if (x2.ToString() == "NaN")
            {
                return false;
            }

            return true;
        }

        private bool _isFirstWrite = true;

        /// <summary>
        /// 数据整理并下发
        /// </summary>
        /// <param name="index">切割指令序号</param>
        /// <param name="cutLineCmd">指令数据</param>
        /// <param name="totalNub">指令总数量</param>
        /// <param name="cutMethodNub">切割模式</param>
        /// <param name="a1OrA2">下发到A1或者A2</param>
        /// <param name="cutOrSharpen">切割或者子磨刀台磨刀</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        private bool? UploadDataToPLC(int index, CutLineCmdItem cutLineCmd, int totalNub, int cutMethodNub, bool a1OrA2, bool cutOrSharpen)
        {
            try
            {
                //下发切割数据到A
                if ((a1OrA2 && _plcControler.CanWriteA1()) || (!a1OrA2 && _plcControler.CanWriteA2()))
                {
                    bool taskRes = false;
                    int z1Index = 0, z2Index = 0;
                    int z1CutLineAll = 0, z2CutLineAll = 0;
                    if (cutLineCmd.Z1Info.IsNeedSend)
                    {
                        z1CutLineAll = totalNub;
                        z1Index = index + 1;
                    }

                    if (cutLineCmd.Z2Info.IsNeedSend)
                    {
                        z2CutLineAll = totalNub;
                        z2Index = index + 1;
                    }

                    taskRes = this.WriteDataToPlcA(z1Index, z2Index, z1CutLineAll, z2CutLineAll, cutMethodNub, cutLineCmd, a1OrA2, cutOrSharpen);

                    //等待写入完成
                    this._isFirstWrite = true;
                    return taskRes;
                }
                else
                {
                    if (this._isFirstWrite)
                    {
                        LogService.LogShowString($"当前写入{(a1OrA2 ? "A1" : "A2")},PLC不允许写入");
                        this._isFirstWrite = false;
                    }

                    return null;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 获取双刀模式下的发送数据
        /// </summary>
        /// <param name="cutLineCmdItem">切割命令</param>
        /// <param name="angle">切割角度</param>
        /// <returns>切割数据</returns>
        private CutLineBladeData GetDualBladeData(CutLineCmdItem cutLineCmdItem,out float angle)
        {
            CutLineBladeData cutLineBladeData = null;
            angle = 0;
            if (cutLineCmdItem.Z1Info.Enable && cutLineCmdItem.Z2Info.Enable)
            {
                cutLineBladeData = cutLineCmdItem.Z1Info;
                angle = (float)((cutLineCmdItem.Z1Info.Angle + cutLineCmdItem.Z2Info.Angle) / 2.0);
            }
            else if (cutLineCmdItem.Z1Info.Enable)
            {
                cutLineBladeData = cutLineCmdItem.Z1Info;
                angle = (float)cutLineCmdItem.Z1Info.Angle;
            }
            else if (cutLineCmdItem.Z2Info.Enable)
            {
                cutLineBladeData = cutLineCmdItem.Z2Info;
                angle = (float)cutLineCmdItem.Z2Info.Angle;
            }
            else
            {
                /*todo:异常处理?*/

                cutLineBladeData = cutLineCmdItem.Z1Info;
                angle = (float)((cutLineCmdItem.Z1Info.Angle + cutLineCmdItem.Z2Info.Angle) / 2.0);
            }

            return cutLineBladeData;
        }

        /// <summary>
        /// 写入位置命令到PLC
        /// </summary>
        /// <param name="z1Index">z1顺序</param>
        /// <param name="z2Index">z2顺序</param>
        /// <param name="z1TotalNub">z1总数量</param>
        /// <param name="z2TotalNub">z2总数量</param>
        /// <param name="cutMethodIndex">切割方法</param>
        /// <param name="cutLineTempData">切割指令</param>
        /// <param name="isA1">是否是A1</param>
        /// <param name="cutOrSharpen">切割或者子磨刀台磨刀</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        private bool WriteDataToPlcA(int z1Index, int z2Index, int z1TotalNub, int z2TotalNub, int cutMethodIndex, CutLineCmdItem cutLineTempData, bool isA1, bool cutOrSharpen)
        {
            bool res = false;
            var cutMethodType = (CutMethod)cutMethodIndex;
            float angle = 0;
            CutLineBladeData cutLineBlade = new CutLineBladeData();
            switch (cutMethodType)
            {
                case CutMethod.Z1:
                    angle = cutLineTempData.Z1Info.Angle;
                    cutLineBlade = cutLineTempData.Z1Info;
                    break;
                case CutMethod.Z2:
                    angle = cutLineTempData.Z2Info.Angle;
                    cutLineBlade = cutLineTempData.Z2Info;
                    break;
                case CutMethod.Dual:
                case CutMethod.Step:
                    cutLineBlade = GetDualBladeData(cutLineTempData, out angle);
                    break;
                default:
                    break;
            }

            bool preCutFinished = false;

            if ((cutOrSharpen && !cutLineTempData.ReSend) || (cutOrSharpen && cutLineTempData.ReSendSpeed))
            {
                if (!cutLineTempData.IsShortCutCmd && !cutLineTempData.IsBaseLineCalib)
                {
                    //[bugfix-B03636]短切时若开启预切割，则不需要更新速度，仍按照短切速度下发
                    // 基准线校准调用页面设定速度
                    cutLineTempData.Speed = (float)_precutManager.GetPreCutSpeed(cutMethodType, cutLineTempData.DefaultSpeed, Math.Abs(cutLineBlade.CuttingStopX - cutLineBlade.CuttingStartX), out preCutFinished);
                }
                else
                {
                    cutLineTempData.IsShortCutCmd = false;
                    cutLineTempData.IsBaseLineCalib = false;
                }
            }

            //切割中预切割完成开启NCS
            if (_parameter.FunctionSelectParameter.Item.NCSIsWork && cutOrSharpen && preCutFinished && _parameter.BladeSetupParameter.SetupParameter.NcsAfterPreCut)
            {
                if (cutLineTempData.Z1Info.Enable)
                {
                    cutLineTempData.Z1Info.NCSEnable = true;
                }

                if (cutLineTempData.Z2Info.Enable)
                {
                    cutLineTempData.Z2Info.NCSEnable = true;
                }
            }

            string tempTheta = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_Theta)).ToString("f5");
            var z1id = cutLineTempData.Z1Info.Id == -1 ? cutLineTempData.Z1Info.Id : cutLineTempData.Z1Info.Id + 1;
            var z2id = cutLineTempData.Z2Info.Id == -1 ? cutLineTempData.Z2Info.Id : cutLineTempData.Z2Info.Id + 1;
            LogService.LogDebugInfo($"下发数据： Z1数量 {z1TotalNub}，Z2数量 {z2TotalNub}，切割模式 {cutMethodIndex}，运动开始X {cutLineBlade.MoveStartX:f5}，运动结束X{cutLineBlade.MoveStopX:f5}，" +
                  $"Z1切割开始X {cutLineTempData.Z1Info.CuttingStartX:f5}，Z1切割结束X {cutLineTempData.Z1Info.CuttingStopX:f5}，Z2切割开始X {cutLineTempData.Z2Info.CuttingStartX}，Z2切割结束X {cutLineTempData.Z2Info.CuttingStopX:f5}，Y1 {cutLineTempData.Z1Info.Y:f5}，Z1 {cutLineTempData.Z1Info.Z:f5}，" +
                  $"Y2 {cutLineTempData.Z2Info.Y:f5}，Z2 {cutLineTempData.Z2Info.Z:f5}，Z1num {z1Index}，Z2num {z2Index}，Z1切割道 {z1id}，Z2切割道 {z2id}，速度 {cutLineTempData.Speed}，角度{angle}，当前角度{tempTheta}");

            IAxisCalib axisCalib = _deviceManager.GetAxisByName(AxisName.Axis_Y_1).Parent.CalibInstance;
            //获取刀在Y1轴上的补偿位置
            axisCalib.GetCmdPosition((int)Properties.Settings.Default.Y1BladeAxisId, cutLineTempData.Z1Info.Y, out double y1);
            LogService.LogDebugInfo($"【Y1轴位置补偿】 补偿配方：{Properties.Settings.Default.Y1BladeAxisId}。补偿前：{cutLineTempData.Z1Info.Y:f5}，补偿后：{y1:f5}");

            axisCalib.GetCmdPosition((int)AxisName.Axis_Y_2, cutLineTempData.Z2Info.Y, out double y2);
            LogService.LogDebugInfo($"【Y2轴位置补偿】 补偿配方：{AxisName.Axis_Y_2}。补偿前：{cutLineTempData.Z2Info.Y:f5}，补偿后：{y2:f5}");
            if (isA1)
            {
                res = _plcControler.SetCuttingDataToPlcA1(cutMethodIndex, z1TotalNub, z2TotalNub, z1Index, z2Index, cutLineBlade.MoveStartX, cutLineBlade.MoveStopX,
                    cutLineTempData.Z1Info.CuttingStartX, cutLineTempData.Z1Info.CuttingStopX, cutLineTempData.Z2Info.CuttingStartX, cutLineTempData.Z2Info.CuttingStopX, cutLineTempData.Z1Info.Z, cutLineTempData.Z2Info.Z, (float)y1, (float)y2
                    , cutLineTempData.Speed, angle,cutOrSharpen);
            }
            else
            {
                res = _plcControler.SetCuttingDataToPlcA2(cutMethodIndex, z1TotalNub, z2TotalNub, z1Index, z2Index, cutLineBlade.MoveStartX, cutLineBlade.MoveStopX,
                    cutLineTempData.Z1Info.CuttingStartX, cutLineTempData.Z1Info.CuttingStopX, cutLineTempData.Z2Info.CuttingStartX, cutLineTempData.Z2Info.CuttingStopX, cutLineTempData.Z1Info.Z, cutLineTempData.Z2Info.Z,(float)y1, (float)y2
                    , cutLineTempData.Speed, angle, cutOrSharpen);
            }

            return res;
        }

        #endregion

        #region destruct function

        #endregion

    }
}
