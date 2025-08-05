using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using MwFramework.DFTComponent.DataParse;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.PublishEvent;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace MXSDC2023.BLL.Process.Cutting
{
    /// <summary>
    /// 生成切割数据
    /// </summary>
    public class GenerateCutLine : ActionBase<GenerateInput, object>
    {
        #region Fields

        /// <summary>
        /// 切割辅助
        /// </summary>
        private CutHelper _cutHelper;

        private IEventAggregator _eventAggregator;

        #endregion

        #region Propertys

        /// <summary>
        /// 流程名称
        /// </summary>
        public override string Name => "生成切割数据";
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public GenerateCutLine()
        {
            _cutHelper = IoC.Get<CutHelper>();
            _eventAggregator = IoC.Get<IEventAggregator>();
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
            if (InputData.CutActionType == CutActionType.AutoCut || InputData.CutActionType == CutActionType.ManualCut)
            {
                 this.GenerateCuttingData();
            }
            else
            {
                 this.GenerateSharpenData();
            }

            _cutHelper.CutPosData.Write();

            _eventAggregator.Publish(new GetNewCutLineDataEventArgs(_cutHelper.CutPosData));
        }

        /// <summary>
        /// 生成晶圆切割数据
        /// </summary>
        private void GenerateCuttingData()
        {
            var alignParameter = Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(r => r.CurrentCH == InputData.ChannelType);
            var channelInfoItem = Parameter.WaferInfoItem.ChannelInfoItemList.Find(w => w.WaferChannel == InputData.ChannelType);
#if Inch_12
            double yRadial = Math.Min(InputData.ProductDiameter + Parameter.UserDefine.Item.ClearanceStartY * 2.0, 315) / 2.0;
#elif Inch_8
            double yRadial = Math.Min(InputData.ProductDiameter + Parameter.UserDefine.Item.ClearanceStartY * 2.0, 315) / 2.0;
#endif
            double step = ProcessTempData.CHStepDic[InputData.ChannelType];
            double firstCutLineY = InputData.FirstCutLinePoint.Y;
            LogService.LogDebugInfo($"【生成切割数据】原首刀Y:{InputData.FirstCutLinePoint.Y:f5}");
            if (InputData.CutOffset != 0)
            {
                double yOffset = InputData.CutOffset % step;
                LogService.LogDebugInfo($"【生成切割数据】用户设定偏移{InputData.CutOffset:f5},优化后偏移:{yOffset:f5},当前CH:{InputData.ChannelType},步进:{step:f5}");
                firstCutLineY += yOffset;
                LogService.LogDebugInfo($"【生成切割数据】原首刀Y:{InputData.FirstCutLinePoint.Y:f5},实际偏移:{yOffset:f5},偏移后首刀位置:{firstCutLineY:f5}");
            }

            var processData = SDCManager.Instance.ProcessData;

            if (processData.CutMode == CutMode.Sub_Index && processData.OperationType != ProcessOpType.Sharpen)
            {
                //获取当前面的对应参数
                Sub_IndexParameter subIndexPara = Parameter.Sub_IndexItem.GetSubIndexDic()[InputData.ChannelType];

                firstCutLineY += subIndexPara.AlignYOffset;

                LogService.LogDebugInfo($"【生成切割数据】偏移后首刀位置:{firstCutLineY:f5},当前面:{InputData.ChannelType},偏移量:{subIndexPara.AlignYOffset:f5}");
            }

            double minY = InputData.ProductCenter.Y - yRadial;
            double maxY = InputData.ProductCenter.Y + yRadial;

            bool isStartYOptimized = Math.Round((firstCutLineY - minY) / step, 0, MidpointRounding.AwayFromZero) > ((int)((firstCutLineY - minY) / step));

            double startY = firstCutLineY - Math.Round((firstCutLineY - minY) / step, 0, MidpointRounding.AwayFromZero) * step;
            double endY = firstCutLineY + Math.Round((maxY - firstCutLineY) / step, 0, MidpointRounding.AwayFromZero) * step;
            int halfCount = (int)Math.Round((firstCutLineY - startY) / step, 0, MidpointRounding.AwayFromZero) + 1;

            ////针对边缘切割数据是否进行过优化来判断半自动切割是否需要优化切割数据
            ////若边缘区域执行过切割数据优化则需要将半自动确认的切割位置的切割Index加一
            //if (!isStartYOptimized)
            //{
            //    halfCount = halfCount + 1;
            //}

            List<CutLineItem> cutLines = new List<CutLineItem>();
            double accXAxis = DeviceManager.GetAxisByName(AxisName.Axis_X).Param.Accelerate;
            _cutHelper.CalculateAccDecDistance(ProcessTempData.CutSpeedValue, accXAxis, out double accDistance);

            //根据向上取整范围扩大Y轴内缩间隙
            double clearanceStartY = Parameter.UserDefine.Item.ClearanceStartY;

            //实际Y轴内缩间隙应为最大/最小点相对半径的差值
            //double upperOffset = endY - InputData.ProductCenter.Y - InputData.ProductDiameter / 2;
            //double lowerOffset = InputData.ProductCenter.Y - startY - InputData.ProductDiameter / 2;

            //double actualClearanceY = Math.Max(upperOffset, lowerOffset);

            //若实际内缩超过允许范围
            //if ((InputData.ProductDiameter + actualClearanceY * 2) > 315)
            //{
            //    throw new Exception($"【生成切割数据】实际内缩间隙:{actualClearanceY:f5}过大超过设定范围");
            //}

            //LogService.LogDebugInfo($"【生成切割数据】用户设定Y轴内缩间隙{clearanceStartY:f5},实际内缩间隙:{actualClearanceY:f5}");

            bool isNeedOptimizedY = false;

            for (double y = startY; y <= endY; y += step)
            {
                // 矩形加工物和方形加工物的切割道X轴 计算方式不一样
                double startX = 0;
                double endX = 0;
                if (InputData.WaferShape == WaferShape.Round)
                {
                    _cutHelper.GetCutLine(InputData.ProductCenter.X, y, InputData.ProductCenter, InputData.ProductDiameter / 2.0,
                       /* actualClearanceY > clearanceStartY ? actualClearanceY : */clearanceStartY, out startX, out endX);

                }
                else if (InputData.WaferShape == WaferShape.Rectangle) { 
                    _cutHelper.GetRectangleProductCutLine(InputData.ProductCenter.X, y, InputData.ProductCenter, InputData.ProductDiameter / 2.0, /*actualClearanceY > clearanceStartY ? actualClearanceY :*/ clearanceStartY, out startX, out endX);
                }
             
                if (ValueCompareHelper.DoubleEqualityCompare(startX, endX))
                {
                    if (y == startY)
                    {
                        isNeedOptimizedY = true;
                    }

                    continue;
                }

                CutLineItem cutLine = new CutLineItem();
                cutLine.Id = cutLines.Count;
                cutLine.OldId = cutLines.Count;

                if (Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.A_UP)
                {
                    cutLine.CutStartX = endX;
                    cutLine.CutEndX = startX;
                }
                else if (Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.Sub_Index)
                {
                    if((InputData.ChannelType == EChannelType.CH1 && Parameter.Sub_IndexItem.CH1Parameter.CutMode == CutMode_Sub.A_UP)
                        || (InputData.ChannelType == EChannelType.CH2 && Parameter.Sub_IndexItem.CH2Parameter.CutMode == CutMode_Sub.A_UP)
                        || (InputData.ChannelType == EChannelType.CH3 && Parameter.Sub_IndexItem.CH3Parameter.CutMode == CutMode_Sub.A_UP)
                        || (InputData.ChannelType == EChannelType.CH4 && Parameter.Sub_IndexItem.CH4Parameter.CutMode == CutMode_Sub.A_UP))
                            {
                        cutLine.CutStartX = endX;
                        cutLine.CutEndX = startX;
                    }
                    else
                    {
                        cutLine.CutStartX = startX;
                        cutLine.CutEndX = endX;
                    }
                }
                else
                {
                    cutLine.CutStartX = startX;
                    cutLine.CutEndX = endX;
                }

                cutLine.VisionY = y;
                cutLine.Speed = ProcessTempData.CutSpeedValue;
                cutLine.Angle = channelInfoItem.Angle + channelInfoItem.AngleOffset;
                CalculateTriggerPosition(cutLine, accDistance);

                //R-CSP理论mark点计算
                if (ProcessTempData.AlignType == EAlignMode.R_CSP)
                {
                    double markY = y - alignParameter.YOffsetToStreetCenter;
                    if (startY + step <= y && y <= endY - step)
                    {
                        //是否包含两个以上mark点
                        var multiPoint = Math.Abs(endX - startX) > step * 4.0;
                        double startMarkX = multiPoint ? cutLine.CutStartX + 2 * step : cutLine.CutStartX;
                        double endMarkX = multiPoint ? cutLine.CutEndX - 2 * step : cutLine.CutEndX;
                        cutLine.MarkPoint.MarkPoints = GenerateMarkPointOfHighCamera(InputData.ProductCenter, startMarkX, endMarkX, step);
                    }
                    else
                    {
                        cutLine.MarkPoint.EdgeLine = true;
                    }
                }

                cutLines.Add(cutLine);
            }

            List<CutLineItem> fullRound = cutLines;

            // 生成SubIndex对应的全圆切割道
            if (ProcessTempData.CutMode == CutMode.Sub_Index)
            {
                fullRound = GenerateSubindexCutLine(cutLines);
            }

            //刷新UI切割道显示
            IoC.Get<IEventAggregator>().Publish(new WaferCutLineEventArgs(ProcessTempData.CutMethod, fullRound, false, false, true));

            double _upperOffset = cutLines.Max(p=>p.GetVisionY(true)) - InputData.ProductCenter.Y - InputData.ProductDiameter / 2;
            double _lowerOffset = InputData.ProductCenter.Y - cutLines.Min(p => p.GetVisionY(true)) - InputData.ProductDiameter / 2;

            double _actualClearanceY = Math.Max(_upperOffset, _lowerOffset);

            //若实际内缩超过允许范围
            if ((InputData.ProductDiameter + _actualClearanceY * 2) > 315)
            {
                throw new Exception($"【生成切割数据】实际内缩间隙:{_actualClearanceY:f5}过大超过设定范围");
            }

            LogService.LogDebugInfo($"【生成切割数据】用户设定Y轴内缩间隙{clearanceStartY:f5},实际内缩间隙:{_actualClearanceY:f5}");

            if (isNeedOptimizedY)
            {
                halfCount--;
            }

            //产品需求若手动切割数量设置为0 则默认进行全切
            if (InputData.CutActionType == CutActionType.ManualCut)
            {
                //手动切割需要截取数据
                if (ProcessTempData.ManualCutCount != 0)
                {
                    if (ProcessTempData.CutDirection == CutDirection.Rear)
                    {
                        int skipNub = halfCount - ProcessTempData.ManualCutCount;
                        //Rear递减；
                        if (skipNub >= 0)
                        {
                            cutLines = cutLines.Skip(skipNub).Take(ProcessTempData.ManualCutCount).ToList();
                        }
                        else
                        {
                            cutLines = cutLines.Take(halfCount).ToList();
                        }
                    }
                    else
                    {
                        //Front递增
                        cutLines = cutLines.Skip(halfCount - 1).Take(ProcessTempData.ManualCutCount).ToList();
                    }
                }
                else
                {
                    if (ProcessTempData.CutDirection == CutDirection.Rear)
                    {
                        //Rear递减；
                        cutLines = cutLines.Take(halfCount).ToList();
                    }
                    else
                    {
                        //Front递增
                        cutLines = cutLines.Skip(halfCount - 1).ToList();
                    }
                }

                /*手动切割后需要重置Id,防止通过切割命令找切割道数据异常
                 TODO:Id只是用来映射切割位置和切割指令，只需要唯一，其他无要求才正常，需要确认此处增加原因。*/
                for (int i = 0; i < cutLines.Count; i++)
                {
                    cutLines[i].Id = i;
                }
            }

            /*处理subIndex切割位置数据，根据subIndex设置*/
            if (Parameter.RecipeInfoItem.CutMode == CutMode.Sub_Index)
                //&& Parameter.AlignInfoItem.AlignModel == EAlignMode.Normal)
            {
                cutLines = GenerateSubindexCutLine(cutLines);
            }

            _cutHelper.CutPosData.UpdateCHCutlineData(true, new CHCutlineData()
            {
                ChannelType = InputData.ChannelType,
                FirstLineX = InputData.FirstCutLinePoint.X,
                FirstLineY = firstCutLineY,
                Cutlines = cutLines,
                FullData = fullRound
            });
        }

        /// <summary>
        /// 生成并插入SubIndex模式切割道
        /// </summary>
        /// <param name="cutLines">切割位置集合</param>
        private List<CutLineItem> GenerateSubindexCutLine(List<CutLineItem> cutLines)
        {
            List<CutLineItem> cutLineResult=new List<CutLineItem>();
            var indexCHParameter = Parameter.Sub_IndexItem.GetSubIndexDic()[ProcessTempData.CurrentChannel];
            /*筛选页面中设定了刀高的切割道参数，切割数量0代表切割1次*/
            var subIndexCutLines = indexCHParameter.CutLinesList.Where(r =>
            {
                bool result= r.Speed>0;
                switch (ProcessTempData.CutMethod)
                {
                    case CutMethod.Z1:
                        result &= r.Z1CutHight > 0.01;
                        break;
                    case CutMethod.Z2:
                        result &= r.Z2CutHight > 0.01;
                        break;
                    case CutMethod.Dual:
                    case CutMethod.Step:
                        result &= r.Z1CutHight > 0.01&& r.Z2CutHight > 0.01;
                        break;
                    default:
                        break;
                }
                return result;
            }).Select(r=>r).ToList();
            if (subIndexCutLines is null || subIndexCutLines.Count<1)
            {
                LogService.LogShowString("【切割数据生成】SubIndex模式下参数设定异常！");
                return cutLines;
            }
            var lastIndex = subIndexCutLines.FindLastIndex(r => r.Step != 0);
            for (int i = 0; i < cutLines.Count; i++)
            {
                var cutLineTemp= cutLines[i].Clone() as CutLineItem;
                cutLineTemp.Id = cutLineResult.Count;
                cutLineTemp.OldId = cutLines[i].OldId * (lastIndex + 1);

                cutLineResult.Add(cutLineTemp);
                for (int k = lastIndex; k < subIndexCutLines.Count; k++)
                {
                    GenerateCutLineFromSubIndexItem(cutLineResult, cutLineResult.Count, false, subIndexCutLines[k]);
                }

                for (int j = 0; j < lastIndex; j++)
                {
                    var oldId = cutLineTemp.OldId + j + 1;
                    GenerateCutLineFromSubIndexItem(cutLineResult, cutLineResult.Count, true, subIndexCutLines[j], oldId);
                }
            }
            return cutLineResult;
        }

        /// <summary>
        /// 根据subIndex模式每一刀参数生成部分切割指令
        /// </summary>
        /// <param name="lineItems">切割道集合</param>
        /// <param name="index">切割道id</param>
        /// <param name="isInnerCuLine">cell内部切割道/cell间切割道</param>
        /// <param name="cutLinePara">subIndex步骤参数</param>
        private void GenerateCutLineFromSubIndexItem(List<CutLineItem> lineItems, int index, bool isInnerCuLine, Sub_IndexCutLinePara cutLinePara, int oldId = 0)
        {
            //页面设定0刀和1刀定义相同
            int count = cutLinePara.CutCount == 0 ? 1 : cutLinePara.CutCount;
            if (!isInnerCuLine||cutLinePara.Step == 0)
            {
                var lastItem = lineItems.Last();
                lastItem.SubIndexSegParas.Add(new SubIndexExtendData()
                {
                    Z1Hight = cutLinePara.Z1CutHight,
                    Z2Hight = cutLinePara.Z2CutHight,
                    Speed = cutLinePara.Speed,
                    Count = count,
                });
            }
            else
            {
                CutLineItem subIndexCutLine = lineItems.Last().Clone() as CutLineItem;
                subIndexCutLine.Id = index;
                subIndexCutLine.OldId = oldId;
                subIndexCutLine.SubIndexSegParas = new List<SubIndexExtendData>()
                {
                    new SubIndexExtendData()
                    {
                        Z1Hight = cutLinePara.Z1CutHight,
                        Z2Hight = cutLinePara.Z2CutHight,
                        Speed = cutLinePara.Speed,
                        Count = count,
                    },
                };
                subIndexCutLine.VisionY = lineItems.Last().GetVisionY(true) + cutLinePara.Step;
                lineItems.Add(subIndexCutLine);
            }
            
        }

        /// <summary>
        /// 生成磨刀数据
        /// </summary>
        private void GenerateSharpenData()
        {
            //计算磨刀范围
            GetSharpenWorkRange(ProcessTempData.XLength, ProcessTempData.YLength, out double startX, out double endX, out double startY, out double endY);
            double step = ProcessTempData.CHStepDic[InputData.ChannelType];

            //计算有效磨刀数
            int count = Math.Min(ProcessTempData.SharpenCount, Math.Abs((int)Math.Floor(ProcessTempData.YLength / step)) + 1);
            if (ProcessTempData.CutDirection == CutDirection.Rear)
            {
                step = -step;
            }

            List<CutLineItem> sharpenCmdItems = new List<CutLineItem>();
            var selBladeSharpenParameter = Parameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == Parameter.BladeSharpenParameter.Item.SelectedID);
            for (int i = 0; i < count; i++)
            {
                double y = startY + step * i;
                CutLineItem cutLine = new CutLineItem();
                cutLine.Id = i;
                if (selBladeSharpenParameter.CutMode == Models.EnumType.CutMode.A_UP)
                {
                    cutLine.CutStartX = endX + Parameter.OffsetParameter.BladeToCameraOffsetX1;
                    cutLine.CutEndX = startX + Parameter.OffsetParameter.BladeToCameraOffsetX1;
                }
                else if (selBladeSharpenParameter.CutMode == Models.EnumType.CutMode.Sub_Index && Parameter.Sub_IndexItem.CH1Parameter.CutMode == CutMode_Sub.A_UP)
                {
                    cutLine.CutStartX = endX + Parameter.OffsetParameter.BladeToCameraOffsetX1;
                    cutLine.CutEndX = startX + Parameter.OffsetParameter.BladeToCameraOffsetX1;
                }
                else
                {
                    cutLine.CutStartX = startX + Parameter.OffsetParameter.BladeToCameraOffsetX1;
                    cutLine.CutEndX = endX + Parameter.OffsetParameter.BladeToCameraOffsetX1;
                }
                cutLine.VisionY = y;
                cutLine.Speed = GetSharpenSpeed(i + 1);

                /*todo:加速度/减速度,固定值 20？*/
                _cutHelper.CalculateAccDecDistance(cutLine.Speed, 20, out double accDistance);
                CalculateTriggerPosition(cutLine, accDistance);
                sharpenCmdItems.Add(cutLine);
            }

            //磨刀数据不能直接覆盖
            _cutHelper.CutPosData.UpdateCHCutlineData(false,new CHCutlineData() { ChannelType = InputData.ChannelType , SharpenData = sharpenCmdItems });
        }

        /// <summary>
        /// 获取磨刀速度
        /// </summary>
        /// <param name="index">磨刀序号</param>
        /// <returns>对应速度</returns>
        private double GetSharpenSpeed(int index)
        {
            for (int i = 0; i < ProcessTempData.SharpenSections.Count; i++)
            {
                var curSecMaxNub = ProcessTempData.SharpenSections.Take(i + 1).Sum(r => r.Lines);

                if (index <= curSecMaxNub)
                {
                    return ProcessTempData.SharpenSections[i].Speed;
                }
            }

            //若磨刀总数超过有效速度段参数 则选用最后一段有效速度进行磨刀
            return ProcessTempData.SharpenSections.Where(w => w.Speed > 0 && w.Lines > 0).Last().Speed;

            //throw new Exception($"磨刀数据生成,第{index}刀,未找到匹配的磨刀速度！");
        }

        /// <summary>
        /// 获取磨刀范围
        /// </summary>
        /// <param name="length">磨刀板长度（X方向）</param>
        /// <param name="width">磨刀板宽度（Y方向）</param>
        /// <param name="startX">x开始位置</param>
        /// <param name="endX">x结束位置</param>
        /// <param name="startY">y开始位置</param>
        /// <param name="endY">y结束位置</param>
        private void GetSharpenWorkRange(double length, double width, out double startX, out double endX, out double startY, out double endY)
        {            
            //X开始间隙
            double clearanceStartX = Parameter.UserDefine.Item.ClearanceStartX;

            //X结束间隙
            double clearanceEndX = Parameter.UserDefine.Item.ClearanceEndX;
            double clearanceStartY = Parameter.UserDefine.Item.ClearanceStartY;

            startX = ProcessTempData.SharpenPosition.X - clearanceStartX;
            startY = ProcessTempData.SharpenPosition.Y;
            endX = startX + length + clearanceStartX + clearanceEndX;
            endY = ProcessTempData.CutDirection == CutDirection.Front ? startY + width + clearanceStartY : startY - width - clearanceStartY;
        }

        /// <summary>
        /// 计算切割指令预留位置
        /// </summary>
        /// <param name="cutLine">切割道位置</param>
        /// <param name="accDistance">加速度预留距离</param>
        private void CalculateTriggerPosition(CutLineItem cutLine,double accDistance)
        {
            if (cutLine.CutStartX < cutLine.CutEndX)
            {
                cutLine.MoveStartX = cutLine.CutStartX - accDistance;
                cutLine.MoveEndX = cutLine.CutEndX + accDistance;
            }
            else
            {
                cutLine.MoveStartX = cutLine.CutStartX + accDistance;
                cutLine.MoveEndX = cutLine.CutEndX - accDistance;
            }
        }

        /// <summary>
        /// 生成切割道Mark点
        /// </summary>
        /// <param name="centerMark">中心点Mark坐标</param>
        /// <param name="startX">x开始位置</param>
        /// <param name="endX">x结束位置</param>
        /// <param name="step">步进位置</param>
        private List<Point> GenerateMarkPointOfHighCamera(Point centerMark, double startX, double endX, double step)
        {
            if (centerMark.X < startX)
            {
                step = -step;
            }

            startX = centerMark.X - (centerMark.X - startX) / step * step;
            endX = centerMark.X + (endX - centerMark.X) / step * step;
            var list = new List<Point>();
            for (double x = startX; x <= endX; x += step)
            {
                list.Add(new Point(x, centerMark.Y));
            }

            return list;
        }

        #endregion

        #region Destruct Function

        #endregion

    }

    /// <summary>
    /// 切割数据生成输入参数类型
    /// </summary>
    public class GenerateInput
    {
        /// <summary>
        /// 切割动作类型
        /// </summary>
        public CutActionType CutActionType { get; private set; }

        /// <summary>
        /// 通道类型
        /// </summary>
        public EChannelType ChannelType { get; private set; }

        /// <summary>
        /// 首刀切割点位置
        /// </summary>
        public Point FirstCutLinePoint { get; private set; }

        /// <summary>
        /// 产品中心位置
        /// </summary>
        public Point ProductCenter { get; private set; }

        /// <summary>
        /// 产品直径
        /// </summary>
        public double ProductDiameter { get; private set; }

        /// <summary>
        /// 切割偏移
        /// </summary>
        public double CutOffset { get; private set; }

        /// <summary>
        /// 加工物形状
        /// </summary>
        public WaferShape WaferShape { get; private set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="cutActionType">切割动作</param>
        /// <param name="channelType">通道类型</param>
        /// <param name="firstCutLinePoint">首刀检切割位置</param>
        /// <param name="productCenter">产品中心</param>
        /// <param name="diameter">产品直径</param>
        /// <param name="cutOffset">切割偏移</param>
        /// <param name="waferShape">加工物形状(默认圆形)</param>
        public GenerateInput(CutActionType cutActionType, EChannelType channelType, Point firstCutLinePoint, Point productCenter, double diameter,double cutOffset, WaferShape waferShape=WaferShape.Round)
        {
            CutActionType = cutActionType;
            ChannelType = channelType;
            FirstCutLinePoint = firstCutLinePoint;
            ProductCenter = productCenter;
            ProductDiameter = diameter;
            CutOffset = cutOffset;
            WaferShape = waferShape;
        }
    }
}
