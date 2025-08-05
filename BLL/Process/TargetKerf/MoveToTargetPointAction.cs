using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.FullAutoMotion.Interfaces;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.ProcessData;
using System;
using System.Windows;

namespace MXSDC2023.BLL.Process.TargetKerf
{
    /// <summary>
    /// 移动到target检测点
    /// </summary>
    public class MoveToTargetPointAction : ActionBase<MoveTargetData, object>
    {

        #region Fields


        /// <summary>
        /// 行业平台扩展
        /// </summary>
        private SemiMotion _semiMotion = null;


        #endregion

        #region Porpertys
        /// <summary>
        /// Name
        /// </summary>
        public override string Name { get; } = "移动到TargetOrKerf检测位置";
        #endregion

        #region Initialize Function
        public MoveToTargetPointAction()
        {
            _semiMotion = IoC.Get<SemiMotion>();
        }
        #endregion

        #region Public Function

        #endregion

        #region Private Function
        /// <summary>
        /// 运行
        /// </summary>
        protected override void Run()
        {
            bool res = false;
            while (true)
            {
                string errorMsg = string.Empty;

                try
                {
                    var targetPoint = GetInspectPoint();
                    _semiMotion.MoveToCameraFocusPos(DeviceManager.Camera_Hight.Id, FocusType.Normal, false, false);
                    DeviceManager.AxisMotion.SafeAbsoluteMove(DeviceManager.GetAxisByName(AxisName.Axis_X), targetPoint.X + InputData.XOffset, false);
                    DeviceManager.AxisMotion.SafeAbsoluteMove(DeviceManager.GetAxisByName(AxisName.Axis_Y_1), targetPoint.Y, false);
                    DeviceManager.GetAxisByName(AxisName.Axis_X).WaitPosition(60 * 1000);
                    DeviceManager.GetAxisByName(AxisName.Axis_Y_1).WaitPosition(60 * 1000);
                    DeviceManager.GetAxisByName(AxisName.Axis_Z_1).WaitPosition(60 * 1000);
                    LogService.LogDebugInfo($"移动Target位置成功({targetPoint.X:f5},{targetPoint.Y:f5})");
                    res = true;
                }
                catch (Exception ex)
                {
                    res = false;

                    errorMsg = ex.Message;

                    LogService.LogInfoException(ex);
                }

                if (res)
                {
                    break;
                }
                else
                {
                    if (InputData.IsManual)
                    {
                        LogService.LogShowString(errorMsg);
                    }
                    else
                    {
                        EAlarmType alarmType = EAlarmType.MoveToKerfCheckPositionFail;

                        if (InputData.IsZ1OrZ2)
                        {
                            alarmType = EAlarmType.MoveToKerfCheckPositionFail;
                        }
                        else
                        {
                            alarmType = InputData.Z2StepKerf ? EAlarmType.Z2ShortCutMoveToKerfCheckPositionFail : EAlarmType.Z2MoveToKerfCheckPositionFail;
                        }

                        HandleResult ret = this.AlarmManager.ShowAlarm(alarmType, out long spanTime);
                        if (ret == HandleResult.Retry)
                        {
                            continue;
                        }
                        else if (ret == HandleResult.Stop)
                        {
                            throw new ProcessCanceledException((int)alarmType);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 获取Target检测坐标
        /// </summary>
        /// <returns>识别点位置</returns>
        private Point GetInspectPoint()
        {
            var alignParam = Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(r => r.CurrentCH == ProcessTempData.CurrentChannel);
            double angle = ParameterManager.GetCurrentCHAngle(ProcessTempData.CurrentChannel);

            Sub_IndexParameter subIndexParam = null;
            if (Parameter.Sub_IndexItem.GetSubIndexDic().ContainsKey(ProcessTempData.CurrentChannel))
            {
                subIndexParam = Parameter.Sub_IndexItem.GetSubIndexDic()[ProcessTempData.CurrentChannel];
            }
            //TODO:需要处理,低倍偏移值需要持久化，最好放在角度相同参数类型中
            var offsetTarget = Algorithm.Instance.CalPtPosAfterRotate(ProcessTempData.LowCalibOffset, 
                (ProcessTempData.CurrentChannel == EChannelType.CH1 || subIndexParam?.BindingCH == "CH1") ? 0 : 90, new Point(0, 0));
            Point pointInWafer;

            var getProcessData = IoC.Get<IGetProcessPara>();
            getProcessData.GetWaferCircleData(angle, out Point waferCenterPoint, out _);

            double distance = 0d;

            if (Parameter.KerfCheckItem.KerfCheckPos == Models.EnumType.KerfCheckPos.Teach && Parameter.FunctionSelectParameter.Item.AlignIsWork)
            {
                //按照比例换算
                Point refLinePointPos = ProcessTempData.FirstCutLinePoint;

                //寻找首刀切割位置附近的切割道
                CutLineItem cutLineItem = SDCManager.Instance.CutHelper.GetCutLineItem(ProcessTempData.CurrentChannel, refLinePointPos.Y, InputData.IsZ1OrZ2);

                if (cutLineItem != null)
                {
                    var minX = InputData.CutlineData.CutStartX < InputData.CutlineData.CutEndX ?
                        InputData.CutlineData.CutStartX : InputData.CutlineData.CutEndX;
                    var firstminx = cutLineItem.CutStartX < cutLineItem.CutEndX ?
                        cutLineItem.CutStartX : cutLineItem.CutEndX;
                    //示教模式下的比例转换
                    double tempV = Math.Abs(refLinePointPos.X + Parameter.OffsetParameter.BladeToCameraOffsetX1 - firstminx) / Math.Abs(cutLineItem.CutEndX - cutLineItem.CutStartX);

                    //当前切割道对应的比例位置视觉拍照位置
                    double pos = minX - Parameter.OffsetParameter.BladeToCameraOffsetX1 + Math.Abs(InputData.CutlineData.CutEndX - InputData.CutlineData.CutStartX) * tempV;

                    //当前点相对于模板识别点的偏差
                    double refDistance = pos - (alignParam.PointX + waferCenterPoint.X + offsetTarget.X);

                    double dieWitdh = ProcessTempData.CHStepDic[ProcessTempData.CurrentChannel];

                    if(Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.A || Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.A_UP)
                    {
                        if (ProcessTempData.CurrentChannel == EChannelType.CH1)
                        {
                            if (!ProcessTempData.CHStepDic.ContainsKey(EChannelType.CH2))
                            {
                                dieWitdh = Parameter.RecipeInfoItem.Ch2Index;
                            }
                            else
                            {
                                dieWitdh = ProcessTempData.CHStepDic[EChannelType.CH2];
                            }
                        }
                        else if (ProcessTempData.CurrentChannel == EChannelType.CH2)
                        {
                            if (!ProcessTempData.CHStepDic.ContainsKey(EChannelType.CH1))
                            {
                                dieWitdh = Parameter.RecipeInfoItem.Ch1Index;
                            }
                            else
                            {
                                dieWitdh = ProcessTempData.CHStepDic[EChannelType.CH1];
                            }
                        }
                    }
                    else
                    {
                        if (ProcessTempData.CurrentChannel == EChannelType.CH1)
                        {
                            dieWitdh = Parameter.Sub_IndexItem.CH2Parameter.StepTotal;
                        }
                        else if (ProcessTempData.CurrentChannel == EChannelType.CH2)
                        {
                            dieWitdh = Parameter.Sub_IndexItem.CH1Parameter.StepTotal;
                        }
                        else if (ProcessTempData.CurrentChannel == EChannelType.CH3)
                        {
                            if (Parameter.Sub_IndexItem.CH3Parameter.BindingCH == "CH1")
                            {
                                dieWitdh = Parameter.Sub_IndexItem.CH2Parameter.StepTotal;
                            }
                            else if (Parameter.Sub_IndexItem.CH3Parameter.BindingCH == "CH2")
                            {
                                dieWitdh = Parameter.Sub_IndexItem.CH1Parameter.StepTotal;
                            }
                        }
                        else if (ProcessTempData.CurrentChannel == EChannelType.CH4)
                        {
                            if (Parameter.Sub_IndexItem.CH4Parameter.BindingCH == "CH1")
                            {
                                dieWitdh = Parameter.Sub_IndexItem.CH2Parameter.StepTotal;
                            }
                            else if (Parameter.Sub_IndexItem.CH4Parameter.BindingCH == "CH2")
                            {
                                dieWitdh = Parameter.Sub_IndexItem.CH1Parameter.StepTotal;
                            }
                        }
                    }


                    distance = Math.Floor(refDistance / dieWitdh) * dieWitdh;
                }
            }
            else
            {
                double dieWitdh = ProcessTempData.CHStepDic[ProcessTempData.CurrentChannel];
                if (Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.A || Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.A_UP)
                {
                    if (ProcessTempData.CurrentChannel == EChannelType.CH1)
                    {
                        if (!ProcessTempData.CHStepDic.ContainsKey(EChannelType.CH2))
                        {
                            dieWitdh = Parameter.RecipeInfoItem.Ch2Index;
                        }
                        else
                        {
                            dieWitdh = ProcessTempData.CHStepDic[EChannelType.CH2];
                        }
                    }
                    else if (ProcessTempData.CurrentChannel == EChannelType.CH2)
                    {
                        if (!ProcessTempData.CHStepDic.ContainsKey(EChannelType.CH1))
                        {
                            dieWitdh = Parameter.RecipeInfoItem.Ch1Index;
                        }
                        else
                        {
                            dieWitdh = ProcessTempData.CHStepDic[EChannelType.CH1];
                        }
                    }
                }
                else
                {
                    if (ProcessTempData.CurrentChannel == EChannelType.CH1)
                    {
                        dieWitdh = Parameter.Sub_IndexItem.CH2Parameter.StepTotal;
                    }
                    else if (ProcessTempData.CurrentChannel == EChannelType.CH2)
                    {
                        dieWitdh = Parameter.Sub_IndexItem.CH1Parameter.StepTotal;
                    }
                    else if (ProcessTempData.CurrentChannel == EChannelType.CH3)
                    {
                        if (Parameter.Sub_IndexItem.CH3Parameter.BindingCH == "CH1")
                        {
                            dieWitdh = Parameter.Sub_IndexItem.CH2Parameter.StepTotal;
                        }
                        else if (Parameter.Sub_IndexItem.CH3Parameter.BindingCH == "CH2")
                        {
                            dieWitdh = Parameter.Sub_IndexItem.CH1Parameter.StepTotal;
                        }
                    }
                    else if (ProcessTempData.CurrentChannel == EChannelType.CH4)
                    {
                        if (Parameter.Sub_IndexItem.CH4Parameter.BindingCH == "CH1")
                        {
                            dieWitdh = Parameter.Sub_IndexItem.CH2Parameter.StepTotal;
                        }
                        else if (Parameter.Sub_IndexItem.CH4Parameter.BindingCH == "CH2")
                        {
                            dieWitdh = Parameter.Sub_IndexItem.CH1Parameter.StepTotal;
                        }
                    }
                }


                //Center模式下或对准未启用时
                distance = Math.Floor((alignParam.PointX + offsetTarget.X) / dieWitdh) * dieWitdh * (-1);
            }

            pointInWafer = new Point(alignParam.PointX + waferCenterPoint.X + offsetTarget.X + distance, alignParam.PointY + waferCenterPoint.Y + offsetTarget.Y);

            //特征点X对应的切割道位置
            Point pointReal = Algorithm.Instance.GetRealByRuler(DeviceManager.Camera_Hight.Id, pointInWafer);
            Point realPoint;
            if (InputData.TargetOrKerf)
            {
                //Target检测位置
                realPoint = new Point(pointReal.X, InputData.CutlineData.GetVisionY(InputData.IsZ1OrZ2) - alignParam.YOffsetToStreetCenter);
            }
            else
            {
                var minX = InputData.CutlineData.CutStartX < InputData.CutlineData.CutEndX ?
                    InputData.CutlineData.CutStartX : InputData.CutlineData.CutEndX;
                if (!InputData.Z2StepKerf)
                {
                    realPoint = new Point(pointReal.X, InputData.CutlineData.GetVisionY(InputData.IsZ1OrZ2));
                    if (InputData.IsZ1OrZ2)
                    {
                        if (ProcessTempData.Z1KerfPosConvert != double.NaN && ProcessTempData.Z1KerfPosConvert > 0.001)
                        {
                            var ratioX = InputData.CutlineData.CutStartX < InputData.CutlineData.CutEndX ? ProcessTempData.Z1KerfPosConvert : (1 - ProcessTempData.Z1KerfPosConvert);
                            realPoint.X = minX + Math.Abs(InputData.CutlineData.CutEndX - InputData.CutlineData.CutStartX) * ratioX - Parameter.OffsetParameter.BladeToCameraOffsetX1;
                        }
                    }
                    else
                    {
                        if (ProcessTempData.Z2KerfPosConvert != double.NaN && ProcessTempData.Z2KerfPosConvert > 0.001)
                        {
                            var ratioX = InputData.CutlineData.CutStartX < InputData.CutlineData.CutEndX ? ProcessTempData.Z1KerfPosConvert : (1 - ProcessTempData.Z1KerfPosConvert);
                            realPoint.X = minX + Math.Abs(InputData.CutlineData.CutEndX - InputData.CutlineData.CutStartX) * ratioX - Parameter.OffsetParameter.BladeToCameraOffsetX1;
                        }
                    }
                }
                else
                {
                    //短切检测位置
                    realPoint = new Point(InputData.MiddleXPos - Parameter.OffsetParameter.BladeToCameraOffsetX1, InputData.CutlineData.GetVisionY(InputData.IsZ1OrZ2));

                    if (ProcessTempData.Z2ShortCutKerfPosConvert != double.NaN && ProcessTempData.Z2ShortCutKerfPosConvert > 0.001)
                    {
                        var ratioX = InputData.CutlineData.CutStartX < InputData.CutlineData.CutEndX ? 1 : -1;
                        realPoint.X = InputData.CutlineData.CutStartX + ratioX * ProcessTempData.KerfCheckTempData.Z2KerfPos * ProcessTempData.Z2ShortCutKerfPosConvert - Parameter.OffsetParameter.BladeToCameraOffsetX1;
                    }
                }
            }

            return realPoint;
        }

        #endregion

        #region Destruct Function

        #endregion
    }

    /// <summary>
    /// 移动到Target位置参数
    /// </summary>
    public class MoveTargetData
    {
        /// <summary>
        /// 切割指令
        /// </summary>
        public CutLineItem CutlineData { get; private set; }

        /// <summary>
        /// Target或者Kerf True:Target False:Kerf
        /// </summary>
        public bool TargetOrKerf { get; private set; }

        /// <summary>
        /// 是否Z2StepKerf
        /// </summary>
        public bool Z2StepKerf { get; private set; } = false;

        /// <summary>
        /// 短切检测位置
        /// </summary>
        public double MiddleXPos { get; private set; } = 0;

        /// <summary>
        /// X方向偏移
        /// </summary>
        public double XOffset { get; private set; }

        /// <summary>
        /// 当前为Z1/Z2检测（刀痕检测时）
        /// </summary>
        public bool IsZ1OrZ2 { get; private set; }

        /// <summary>
        /// 是否为手动操作
        /// </summary>
        public bool IsManual { get; private set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="cutlineData">当前切割指令</param>
        /// <param name="targetOrKerf">true:target false:kerf</param>
        /// <param name="z2StepKerf">true:Z2短切 false:非短切</param>
        /// <param name="middleX">短切使用的检查位置X</param>
        /// <param name="xOffset">X偏移</param>
        /// <param name="isZ1OrZ2">true:Z1 false:Z2</param>
        /// <param name="isManual">true:手动操作中移动 false:自动流程中移动</param>
        public MoveTargetData(CutLineItem cutlineData, bool targetOrKerf, bool z2StepKerf = false, double middleX = 0, double xOffset = 0, bool isZ1OrZ2 = true, bool isManual = false)
        {
            CutlineData = cutlineData;
            TargetOrKerf = targetOrKerf;
            Z2StepKerf = z2StepKerf;
            MiddleXPos = middleX;
            XOffset = xOffset;
            IsZ1OrZ2 = isZ1OrZ2;
            IsManual = isManual;
        }
    }
}
