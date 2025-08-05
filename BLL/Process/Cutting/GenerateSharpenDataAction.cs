using Maxwell.SemiFramework.Data.Recipes;
using MaxwellFramework.Core.Common;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Extension;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.ProcessData;
using SemiconductorVisionAlgorithm.SemiParams;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Resources;

namespace MXSDC2023.BLL.Process.Cutting
{
    /// <summary>
    /// 生成子磨刀台磨刀数据
    /// </summary>
    public class GenerateSharpenDataAction : ActionBase<Tuple<bool, bool>, List<CutLineCmdItem>>
    {
        #region Fields

        /// <summary>
        /// 切割数据辅助
        /// </summary>
        private CutHelper _cutHelper;

        /// <summary>
        /// 刀片管理
        /// </summary>
        private BladeManager _bladeManager = null;

        /// <summary>
        /// 行业平台通道信息
        /// </summary>
        private ChannelInfoItem _channelInfoItem = null;

        /// <summary>
        /// Z1进行过的磨刀数
        /// </summary>
        private int _z1DressedLines = 0;

        /// <summary>
        /// Z2进行过的磨刀数
        /// </summary>
        private int _z2DressedLines = 0;
        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public override string Name => "生成Sub CT磨刀位置";

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public GenerateSharpenDataAction()
        {
            _cutHelper = IoC.Get<CutHelper>();
            _bladeManager = BladeManager.Instance;
        }
        #endregion

        #region Public Function

        #endregion

        #region Private Function

        /// <summary>
        /// 生成数据
        /// </summary>
        protected override void Run()
        {
            _channelInfoItem = Parameter.WaferInfoItem.ChannelInfoItemList.Find(r => r.WaferChannel == ProcessTempData.CurrentChannel);
            if (_channelInfoItem is null)
            {
                throw new NullReferenceException($"ChannelInfoItemList 不包含{ProcessTempData.CurrentChannel}参数，请检查配方CH数量！");
            }

            List<CutLineItem> z1CutLineDataList = new List<CutLineItem>(), z2CutLineDataList = new List<CutLineItem>();
            string errorMsg;
            SubCTTempParam subCTParamZ1 = null, subCTParamZ2 = null;
            double startPosZ1 = 0, startPosZ2 = 0;
            ResultData = new List<CutLineCmdItem>();
            while (true)
            {
                CheckCancel();
                errorMsg = string.Empty;
                if (InputData.Item1 && z1CutLineDataList.Count == 0)
                {
                    subCTParamZ1 = GetSharpenParameter(MainAxis.Z1);
                    startPosZ1 = Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTStartPos != -1 ? Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTStartPos + subCTParamZ1.Step : subCTParamZ1.Center.Y - subCTParamZ1.Length / 2.0;
                }

                if (InputData.Item2 && z2CutLineDataList.Count == 0)
                {
                    subCTParamZ2 = GetSharpenParameter(MainAxis.Z2);
                    startPosZ2 = Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTStartPos != -1 ? Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTStartPos - subCTParamZ2.Step : subCTParamZ2.Center.Y + subCTParamZ2.Length / 2.0;
                }

                if (InputData.Item1)
                {
                    z1CutLineDataList = GetCutLineDataList(true, startPosZ1, subCTParamZ1);
                }

                if (InputData.Item2)
                {
                    z2CutLineDataList = GetCutLineDataList(false, startPosZ2, subCTParamZ2);
                }

                //磨刀指令数量
                int maxCount = Math.Max(z1CutLineDataList.Count, z2CutLineDataList.Count);
                ResultData.Clear();
                for (int i = 0; i < maxCount; i++)
                {
                    var temCmd = new CutLineCmdItem();
                    if (z1CutLineDataList.Count > i && z2CutLineDataList.Count > i)
                    {
                        temCmd.Speed = (float)Math.Min(z1CutLineDataList[i].Speed, z2CutLineDataList[i].Speed);
                        temCmd.DefaultSpeed = (float)Math.Min(z1CutLineDataList[i].Speed, z2CutLineDataList[i].Speed);
                    }
                    else if (z1CutLineDataList.Count > i)
                    {
                        temCmd.Speed = (float)z1CutLineDataList[i].Speed;
                        temCmd.DefaultSpeed = (float)z1CutLineDataList[i].Speed;
                    }
                    else
                    {
                        temCmd.Speed = (float)z2CutLineDataList[i].Speed;
                        temCmd.DefaultSpeed = (float)z2CutLineDataList[i].Speed;
                    }

                    if (z1CutLineDataList.Count > i)
                    {
                        var Sub_CTBladeHigh_Z1 = Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(Parameter.RecipeInfoItem.Sub_CTBladeHigh_Z1));
                        temCmd.Z1Info = new CutLineBladeData()
                        {
                            Id = i,
                            Enable = true,
                            IsNeedSend = true,
                            Angle = (float)z1CutLineDataList[i].Angle,
                            MoveStartX = (float)z1CutLineDataList[i].MoveStartX,
                            MoveStopX = (float)z1CutLineDataList[i].MoveEndX,
                            CuttingStartX = (float)z1CutLineDataList[i].CutStartX,
                            CuttingStopX = (float)z1CutLineDataList[i].CutEndX,
                            Y = (float)z1CutLineDataList[i].GetVisionY(true),
                            Z = (float)z1CutLineDataList[i].Z,
                            Z_PV = Sub_CTBladeHigh_Z1,
                        };
                    }

                    if (z2CutLineDataList.Count > i)
                    {
                        var Sub_CTBladeHigh_Z2 = Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(Parameter.RecipeInfoItem.Sub_CTBladeHigh_Z2));

                        temCmd.Z2Info = new CutLineBladeData()
                        {
                            Id = i,
                            Enable = true,
                            IsNeedSend = true,
                            Angle = (float)z2CutLineDataList[i].Angle,
                            MoveStartX = (float)z2CutLineDataList[i].MoveStartX,
                            MoveStopX = (float)z2CutLineDataList[i].MoveEndX,
                            CuttingStartX = (float)z2CutLineDataList[i].CutStartX,
                            CuttingStopX = (float)z2CutLineDataList[i].CutEndX,
                            Y = (float)z2CutLineDataList[i].GetVisionY(false),
                            Z = (float)z2CutLineDataList[i].Z,
                            Z_PV = Sub_CTBladeHigh_Z2,
                        };
                    }

                    ResultData.Add(temCmd);
                }

                break;
            }
        }

        /// <summary>
        /// 获取磨刀参数
        /// </summary>
        /// <param name="mainAxis">主轴类型</param>
        /// <returns>磨刀参数</returns>
        public SubCTTempParam GetSharpenParameter(MainAxis mainAxis)
        {
            SubCTTempParam res = new SubCTTempParam();
            if (mainAxis == MainAxis.Z1)
            {
                int sub_CTLinesCutting_Z1 = Parameter.RecipeInfoItem.Sub_CTLinesCutting_Z1;
                int sub_CTLinesBladeChange_Z1 = Parameter.RecipeInfoItem.Sub_CTLinesBladeChange_Z1;

                if (Parameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ2)
                {
                    sub_CTLinesCutting_Z1 = Parameter.RecipeInfoItem.Sub_CTLinesCutting_Z2;
                    sub_CTLinesBladeChange_Z1 = Parameter.RecipeInfoItem.Sub_CTLinesBladeChange_Z2;
                }
                res.Speed = Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(Parameter.RecipeInfoItem.Z1SubTCSharpenSpeed)); //Parameter.RecipeInfoItem.Z1SubTCSharpenSpeed;
                res.Step = Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(Parameter.RecipeInfoItem.Sub_CTPitch_Z1)); //Parameter.RecipeInfoItem.Sub_CTPitch_Z1;

                res.Center = new System.Windows.Point(Parameter.ExtendFunctionParameter.SubCTSetupItem.Z1SubCTX, Parameter.ExtendFunctionParameter.SubCTSetupItem.Z1SubCTY);
                _cutHelper.CalculateAccDecDistance(res.Speed, DeviceManager.GetAxisByName(DeviceOperator.AxisName.Axis_X).Param.Accelerate, out double accDistance);
                res.AccDecDistance = accDistance;
                var Sub_CTBladeHigh_Z1 = Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(Parameter.RecipeInfoItem.Sub_CTBladeHigh_Z1));
                res.Z = Parameter.BladeSetupParameter.Z1SetupInformation.High + Parameter.EquipmentParameter.SetupPosParameter.Z1SubCTHeightOffset + Parameter.BladeSetupParameter.Z1SetupInformation.CTToSubZDistance - Sub_CTBladeHigh_Z1;

                if (_bladeManager.Z1BladeInfoItem.FirstSharpen)
                {
                    if (sub_CTLinesBladeChange_Z1 == 0)
                    {
                        res.Count = sub_CTLinesCutting_Z1;
                    }
                    else
                    {
                        res.Count = sub_CTLinesBladeChange_Z1;
                    }
                }
                else
                {
                    res.Count = sub_CTLinesCutting_Z1;
                }

                res.Count -= _z1DressedLines;

                //res.Count = _bladeManager.Z1BladeInfoItem.FirstSharpen ? Parameter.RecipeInfoItem.Sub_CTLinesBladeChange_Z1 : Parameter.RecipeInfoItem.Sub_CTLinesCutting_Z1;
                res.Length = Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTLength - Parameter.ExtendFunctionParameter.SubCTExItem.SubCTClearanceY * 2;
                res.Width = Parameter.EquipmentParameter.SubCTEQParameter.Z1SubCTWidth;

                res.SubCTClearanceStartX = Parameter.ExtendFunctionParameter.SubCTExItem.SubCTClearanceStartX;
                res.SubCTClearanceEndX = Parameter.ExtendFunctionParameter.SubCTExItem.SubCTClearanceEndX;
            }
            else
            {
                int sub_CTLinesCutting_Z2 = Parameter.RecipeInfoItem.Sub_CTLinesCutting_Z2;
                int sub_CTLinesBladeChange_Z2 = Parameter.RecipeInfoItem.Sub_CTLinesBladeChange_Z2;

                if (Parameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ1)
                {
                    sub_CTLinesCutting_Z2 = Parameter.RecipeInfoItem.Sub_CTLinesCutting_Z1;
                    sub_CTLinesBladeChange_Z2 = Parameter.RecipeInfoItem.Sub_CTLinesBladeChange_Z1;
                }
                res.Speed = Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(Parameter.RecipeInfoItem.Z2SubTCSharpenSpeed)); //Parameter.RecipeInfoItem.Z1SubTCSharpenSpeed;
                res.Step = Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(Parameter.RecipeInfoItem.Sub_CTPitch_Z2)); //Parameter.RecipeInfoItem.Sub_CTPitch_Z1;

                res.Center = new System.Windows.Point(Parameter.ExtendFunctionParameter.SubCTSetupItem.Z2SubCTX, Parameter.ExtendFunctionParameter.SubCTSetupItem.Z2SubCTY);
                _cutHelper.CalculateAccDecDistance(res.Speed, DeviceManager.GetAxisByName(DeviceOperator.AxisName.Axis_X).Param.Accelerate, out double accDistance);
                res.AccDecDistance = accDistance;
                var Sub_CTBladeHigh_Z2 = Parameter.RecipeInfoItem.GetSubCTValue<double>(nameof(Parameter.RecipeInfoItem.Sub_CTBladeHigh_Z2));

                res.Z = Parameter.BladeSetupParameter.Z2SetupInformation.High + Parameter.EquipmentParameter.SetupPosParameter.Z2SubCTHeightOffset + Parameter.BladeSetupParameter.Z2SetupInformation.CTToSubZDistance - Sub_CTBladeHigh_Z2;

                if (_bladeManager.Z2BladeInfoItem.FirstSharpen)
                {
                    if (sub_CTLinesBladeChange_Z2 == 0)
                    {
                        res.Count = sub_CTLinesCutting_Z2;
                    }
                    else
                    {
                        res.Count = sub_CTLinesBladeChange_Z2;
                    }
                }
                else
                {
                    res.Count = sub_CTLinesCutting_Z2;
                }

                res.Count -= _z2DressedLines;

                //res.Count = _bladeManager.Z2BladeInfoItem.FirstSharpen ? Parameter.RecipeInfoItem.Sub_CTLinesBladeChange_Z2 : Parameter.RecipeInfoItem.Sub_CTLinesCutting_Z2;
                res.Length = Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTLength - Parameter.ExtendFunctionParameter.SubCTExItem.SubCTClearanceY * 2;
                res.Width = Parameter.EquipmentParameter.SubCTEQParameter.Z2SubCTWidth;

                res.SubCTClearanceStartX = Parameter.ExtendFunctionParameter.SubCTExItem.SubCTClearanceStartX;
                res.SubCTClearanceEndX = Parameter.ExtendFunctionParameter.SubCTExItem.SubCTClearanceEndX;
            }

            return res;
        }

        /// <summary>
        /// 设置已经进行过的磨刀数
        /// </summary>
        /// <param name="z1DressedLines"></param>
        /// <param name="z2DressedLines"></param>
        public void SetDressedLines(int z1DressedLines, int z2DressedLines)
        {
            _z1DressedLines = z1DressedLines;
            _z2DressedLines = z2DressedLines;
        }

        public new Tuple<int, int> GetDressedLines()
        {
            return new Tuple<int, int>(_z1DressedLines, _z2DressedLines);
        }

        /// <summary>
        /// 获取磨刀位置集合
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <param name="startY">开始磨刀位置</param>
        /// <param name="subCTParam">磨刀参数</param>
        /// <returns>切割位置集合</returns>
        private List<CutLineItem> GetCutLineDataList(bool isZ1, double startY, SubCTTempParam subCTParam)
        {
            List<CutLineItem> res = new List<CutLineItem>();

            bool isAup = false;

            bool isDirFollowCutMode = Parameter.RecipeInfoItem.IsDirFollowCutMode;

            if (ProcessTempData.CutMode == CutMode.Sub_Index)
            {
                Sub_IndexParameter subIndexItem = Parameter.Sub_IndexItem.GetSubIndexDic()[ProcessTempData.CurrentChannel];

                if (subIndexItem != null)
                {
                    if(isDirFollowCutMode)
                    {
                        isAup = subIndexItem.CutMode == CutMode_Sub.A_UP;
                    }
                    else
                    {
                        isAup = false;
                    }
                }
            }
            else
            {
                if (isDirFollowCutMode)
                {
                    isAup = ProcessTempData.CutMode == CutMode.A_UP;
                }
                else
                {
                    isAup = false;
                }
            }

            double startX = !isAup ? (subCTParam.Center.X - subCTParam.Width / 2.0) : (subCTParam.Center.X + subCTParam.Width / 2.0);
            double endX = !isAup ? (subCTParam.Center.X + subCTParam.Width / 2.0) : (subCTParam.Center.X - subCTParam.Width / 2.0);

            bool isMultiAutoDress = Parameter.RecipeInfoItem.IsMultiSegAutoDress;

            if(!isMultiAutoDress)
            {
                for (int i = 0; i < subCTParam.Count; i++)
                {
                    res.Add(new CutLineItem()
                    {
                        MoveStartX = !isAup ? (startX - subCTParam.AccDecDistance - subCTParam.SubCTClearanceStartX) : (startX + subCTParam.AccDecDistance + subCTParam.SubCTClearanceStartX),
                        CutStartX = !isAup ? (startX - subCTParam.SubCTClearanceStartX) : (startX + subCTParam.SubCTClearanceStartX),
                        CutEndX = !isAup ? (endX + subCTParam.SubCTClearanceEndX) : (endX - subCTParam.SubCTClearanceEndX),
                        MoveEndX = !isAup ? (endX + subCTParam.AccDecDistance + subCTParam.SubCTClearanceEndX) : (endX - subCTParam.AccDecDistance - subCTParam.SubCTClearanceEndX),
#if SDC_1B
                        VisionY = isZ1 ? startY + i * subCTParam.Step : startY - i * subCTParam.Step,
#endif
#if SDC_1A
                    VisionY = startY + i *  subCTParam.Step,
#endif
                        Z = subCTParam.Z,
                        Speed = subCTParam.Speed,
                        Angle = _channelInfoItem.Angle + _channelInfoItem.AngleOffset,
                    });
                }
            }
            else
            {
                List<AutoDressSectionItem> autoDressSections = GetAutoDressSections(isZ1);

                List<double> dressSpeedList = new List<double>();

                foreach (var item in autoDressSections)
                {
                    for (int i = 0; i < item.Lines; i++)
                    {
                        dressSpeedList.Add(item.Speed);
                    }
                }

                if (isZ1)
                {
                    dressSpeedList = dressSpeedList.Skip(_z1DressedLines).ToList();
                }
                else
                {
                    dressSpeedList = dressSpeedList.Skip(_z2DressedLines).ToList();
                }

                for (int i = 0; i < dressSpeedList.Count; i++)
                {
                    res.Add(new CutLineItem()
                    {
                        MoveStartX = !isAup ? (startX - subCTParam.AccDecDistance - subCTParam.SubCTClearanceStartX) : (startX + subCTParam.AccDecDistance + subCTParam.SubCTClearanceStartX),
                        CutStartX = !isAup ? (startX - subCTParam.SubCTClearanceStartX) : (startX + subCTParam.SubCTClearanceStartX),
                        CutEndX = !isAup ? (endX + subCTParam.SubCTClearanceEndX) : (endX - subCTParam.SubCTClearanceEndX),
                        MoveEndX = !isAup ? (endX + subCTParam.AccDecDistance + subCTParam.SubCTClearanceEndX) : (endX - subCTParam.AccDecDistance - subCTParam.SubCTClearanceEndX),
#if SDC_1B
                        VisionY = isZ1 ? startY + i * subCTParam.Step : startY - i * subCTParam.Step,
#endif
#if SDC_1A
                    VisionY = startY + i *  subCTParam.Step,
#endif
                        Z = subCTParam.Z,
                        Speed = dressSpeedList[i],
                        Angle = _channelInfoItem.Angle + _channelInfoItem.AngleOffset,
                    });
                }
            }


            return res;
        }

        private List<AutoDressSectionItem> GetAutoDressSections(bool isZ1)
        {
            if(isZ1)
            {
                if (Parameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ2)
                {
                    if (_bladeManager.Z1BladeInfoItem.FirstSharpen)
                    {
                        return Parameter.RecipeInfoItem.Sub_CTSectionsReplace_Z2.FindAll(w => w.Speed != 0 && w.Lines != 0);
                    }
                    else
                    {
                        return Parameter.RecipeInfoItem.Sub_CTSectionsCutting_Z2.FindAll(w => w.Speed != 0 && w.Lines != 0);
                    }
                }
                else
                {
                    if (_bladeManager.Z1BladeInfoItem.FirstSharpen)
                    {
                        return Parameter.RecipeInfoItem.Sub_CTSectionsReplace_Z1.FindAll(w => w.Speed != 0 && w.Lines != 0);
                    }
                    else
                    {
                        return Parameter.RecipeInfoItem.Sub_CTSectionsCutting_Z1.FindAll(w => w.Speed != 0 && w.Lines != 0);
                    }
                }
            }
            else
            {
                if (Parameter.RecipeInfoItem.SetModel == ParameterSetModel.FollowZ1)
                {
                    if (_bladeManager.Z1BladeInfoItem.FirstSharpen)
                    {
                        return Parameter.RecipeInfoItem.Sub_CTSectionsReplace_Z1.FindAll(w => w.Speed != 0 && w.Lines != 0);
                    }
                    else
                    {
                        return Parameter.RecipeInfoItem.Sub_CTSectionsCutting_Z1.FindAll(w => w.Speed != 0 && w.Lines != 0);
                    }
                }
                else
                {
                    if (_bladeManager.Z1BladeInfoItem.FirstSharpen)
                    {
                        return Parameter.RecipeInfoItem.Sub_CTSectionsReplace_Z2.FindAll(w => w.Speed != 0 && w.Lines != 0);
                    }
                    else
                    {
                        return Parameter.RecipeInfoItem.Sub_CTSectionsCutting_Z2.FindAll(w => w.Speed != 0 && w.Lines != 0);
                    }
                }
            }
        }
        
        #endregion

        #region Destruct Function
        #endregion

    }

    /// <summary>
    /// 子磨刀台磨刀临时参数类型
    /// </summary>
    public class SubCTTempParam
    {
        /// <summary>
        /// 中心点位置
        /// </summary>
        public System.Windows.Point Center { get; set; }

        /// <summary>
        /// 磨刀步进
        /// </summary>
        public double Step { get; set; }

        /// <summary>
        /// 子磨刀台Y方向长度
        /// </summary>
        public double Length { get; set; }

        /// <summary>
        /// 子磨刀台X方向长度
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// 磨刀刀高
        /// </summary>
        public double Z { get; set; }

        /// <summary>
        /// 磨刀速度
        /// </summary>
        public double Speed { get; set; }

        /// <summary>
        /// 磨刀刀数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 加减速预留距离
        /// </summary>
        public double AccDecDistance { get; set; }

        /// <summary>
        /// 磨刀台X起始位置空切余量
        /// </summary>
        public double SubCTClearanceStartX { get; set; }

        /// <summary>
        /// 磨刀台X结束位置空切余量
        /// </summary>
        public double SubCTClearanceEndX { get; set; }
    }
}
