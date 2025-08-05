using Maxwell.SemiFramework.Data.DirectView;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.Vision;
using Maxwell.SemiFramework.Models.CommonAction;
using Maxwell.SemiFramework.Models.Helper;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Align;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.ProcessData;
using Stylet;
using System;
using System.IO;
using System.Windows;
using AutoFocusAction = MXSDC2023.BLL.Process.Align.AutoFocusAction;

namespace MXSDC2023.BLL.Process.TargetKerf
{
    /// <summary>
    /// Target检测
    /// </summary>
    public class TargetAction : ActionBase<TargetInput, TargetOutput>
    {
        private const double MASKWIDTH = 1.3;
        private const double MASKHEIGHT = 1.3;

        #region Fields

        /// <summary>
        /// 视觉参数设定
        /// </summary>
        private VisionSetAction _visionSetAction = null;

        /// <summary>
        /// 移动到Target检测位置
        /// </summary>
        private MoveToTargetPointAction _moveToTargetPointAction = null;

        /// <summary>
        /// 业务层管理
        /// </summary>
        private SDCManager _sdcManager = null;

        /// <summary>
        /// 相机抓取图片
        /// </summary>
        private CameraData _cameraData = null;

        /// <summary>
        /// 全自动聚焦
        /// </summary>
        private AutoFocusAction _autoFocusAction = null;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public override string Name { get; } = "Target检测";

        #endregion

        #region Initialize Function
        public TargetAction()
        {
            _visionSetAction = new VisionSetAction(false);
            _moveToTargetPointAction = new MoveToTargetPointAction();
            _autoFocusAction = new AutoFocusAction();
            _autoFocusAction.SetInput(false);

            _sdcManager = SDCManager.Instance;
        }

        #endregion

        #region Public Function

        #endregion

        #region Private Function

        /// <summary>
        /// 执行前检查
        /// </summary>
        /// <returns>
        /// true : 通过
        /// <br/>
        /// false: 不通过
        /// </returns>
        protected override bool Check()
        {
            DeviceManager.StartGarbbing(false, false);
            return true;
        }

        /// <summary>
        /// 运行
        /// </summary>
        protected override void Run()
        {
            ResultData = new TargetOutput();
            try
            {
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                EKerfCheckType kerfCheckType = EKerfCheckType.Z1Target;

                if (InputData.IsZ1 == MainAxis.Z1)
                {
                    kerfCheckType = EKerfCheckType.Z1Target;
                }
                else if (InputData.IsZ1 == MainAxis.Z2)
                {
                    kerfCheckType = EKerfCheckType.Z2Target;
                }

                ProcessTempData.OnKerfCheckStepEvent.Set(kerfCheckType);

                //设定光源亮度
                var alignParam = Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(r => r.CurrentCH == ProcessTempData.CurrentChannel);
                _visionSetAction.SetInput(new VisionSetActionInput()
                {
                    LowOrHighCam = false,
                    Exposure = (int)alignParam.Exposure,
                    Gain = (int)alignParam.Gain,
                    DirLight = alignParam.LightConfigItemCollection[0].Value,//直光
                    OblLightX = alignParam.LightConfigItemCollection[1].Value,//斜光X
                    OblLightY = alignParam.LightConfigItemCollection[2].Value,//斜光Y
                });
                _visionSetAction.DoAsync();
                _moveToTargetPointAction.SetInput(new MoveTargetData(InputData.CutLineData, true));
                _moveToTargetPointAction.Do();
                _visionSetAction.WaitAsyncFinish();

                DeviceManager.PLCControler.CameraBlow(Parameter.KerfCheckItem.AirBlowTime);

                if (Parameter.KerfCheckItem.IsAutoFocus)
                {
                    _autoFocusAction.Do();
                }

                PatternImg(alignParam);

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
                ProcessTempData.OnKerfCheckStepEvent.Reset();
            }
        }

        /// <summary>
        /// 图像识别
        /// </summary>
        /// <param name="alignParam">视觉参数</param>
        private void PatternImg(HighAngleCHInfoItem alignParam)
        {
            while (true)
            {
                CheckCancel();
                ImageIdentificationResult result = null;
                bool flag = true;
                Point currentPoint = new Point(DeviceManager.AxisMotion.GetAxisCurrentPos(DeviceManager.GetAxisByName(AxisName.Axis_X)),
                    DeviceManager.AxisMotion.GetAxisCurrentPos(DeviceManager.GetAxisByName(AxisName.Axis_Y_1)));
                _cameraData = DeviceManager.GetCameraData(false);
                if (_cameraData is null)
                {
                    HandleResult ret = AlarmManager.ShowAlarm(EAlarmType.SnapImageError, out long spanTime);
                    if (ret == HandleResult.Continue)
                    {
                        continue;
                    }
                    else if (ret == HandleResult.Retry)
                    {
                        continue;
                    }
                    else if (ret == HandleResult.Stop)
                    {
                        throw new ProcessCanceledException((int)EAlarmType.SnapImageError);
                    }
                }

                //界面显示图片
                _sdcManager.PatterReultNotify(_cameraData, null, ImageCheckType.TargetCheck, InputData.IsZ1);

                IRecipeService recipeService = IoC.Get<IRecipeService>();

                string modelPath = recipeService.CurApplyRecipePath + alignParam.ModelFileName;

                if (Parameter.AlignInfoItem.AlignModel == Maxwell.SemiFramework.Data.SemiTermDef.EAlignMode.Micro_Align)
                {
                    HighAngleCHInfoItem highAngleCHInfoItem = Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == ProcessTempData.CurrentChannel);

                    double maskWidth = highAngleCHInfoItem.AdjustWindowWidth * MASKWIDTH;
                    double maskHeight = highAngleCHInfoItem.AdjustWindowHeight * MASKHEIGHT;

                    Algorithm.Instance.GetCameraScale(DeviceManager.Camera_Hight.Id, out double camXScale, out double camYScale);

                    Tuple<double, double> dieSize = GetDieSize(ProcessTempData.CurrentChannel);

                    if (maskWidth * camXScale < dieSize.Item1)
                    {
                        maskWidth = dieSize.Item1 / camXScale;
                    }

                    if (maskHeight * camYScale < dieSize.Item2)
                    {
                        maskHeight = dieSize.Item2 / camYScale;
                    }

                    maskWidth = Math.Abs(maskWidth);
                    maskHeight = Math.Abs(maskHeight);

                    if (Algorithm.Instance.PatternModelWithMask(_cameraData, DeviceManager.Camera_Hight.Id, modelPath, currentPoint, maskWidth, maskHeight, out result, out _, false, alignParam.Score))
                    {
                        if (result == null)
                        {
                            LogService.LogShowString("目标识别失败，结果为空");
                            flag = false;
                        }
                    }
                    else
                    {
                        LogService.LogShowString("目标识别失败");
                        flag = false;
                    }
                }
                else
                {
                    if (Algorithm.Instance.PatternModel(_cameraData, DeviceManager.Camera_Hight.Id, modelPath, currentPoint, out result, alignParam.Score))
                    {
                        if (result == null)
                        {
                            LogService.LogShowString("目标识别失败，结果为空");
                            flag = false;
                        }
                    }
                    else
                    {
                        LogService.LogShowString("目标识别失败");
                        flag = false;
                    }
                }

                if (!flag)
                {
                    //界面保存识别失败图片
                    if (Parameter.EquipmentParameter.AlignOtherItem.IsPatternErrorSaveImage)
                    {
                        string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                        string directory = "D:\\TargetCheckErrorImage\\" + dateTime;
                        _cameraData.SaveResultImage(result, directory, InputData.CutLineData.Id);
                    }

                    EAlarmType alarmType = InputData.IsZ1 == MainAxis.Z1 ? EAlarmType.TargetCheckFail : EAlarmType.Z2TargetCheckFail;

                    HandleResult ret = AlarmManager.ShowAlarm(alarmType, out long spanTime);

                    if (ret == HandleResult.Manual)
                    {
                        ResultData = new TargetOutput(0, 0, 0, true);
                        _sdcManager.RefreshCamera(false, false);
                        _moveToTargetPointAction.Do();
                        break;
                    }
                    else if (ret == HandleResult.Skip)
                    {
                        result = null;
                        ResultData = new TargetOutput(0, 0, 0, true);
                        LogService.LogDebugInfo("目标识别失败:跳过");
                        break;
                    }
                    else if (ret == HandleResult.Retry)
                    {
                        //打开相机吹气
                        DeviceManager.PLCControler.CameraBlow(Parameter.KerfCheckItem.AirBlowTime);
                        continue;
                    }
                    else if (ret == HandleResult.Stop)
                    {
                        throw new ProcessCanceledException((int)alarmType);
                    }
                }
                else
                {
                    _sdcManager.PatterReultNotify(_cameraData, result, ImageCheckType.TargetCheck, InputData.IsZ1);
                    ResultData.Score = result.Score;
                    //判断结果
                    Point realPoint = Algorithm.Instance.GetRealByRuler(DeviceManager.Camera_Hight.Id, result.RulerCenter);
                    double newCutlineCenter = realPoint.Y + alignParam.YOffsetToStreetCenter;
                    double offset = newCutlineCenter - InputData.CutLineData.GetVisionY(InputData.IsZ1 == MainAxis.Z1);
                    ResultData.XOffset = realPoint.X - currentPoint.X;

                    /*Y允许偏移 == 0 不进行Check和补偿*/
                    if (Parameter.KerfCheckItem.Yoffset == 0)
                    {
                        result = null;
                        LogService.LogDebugInfo("Y允许偏差为0,不进行Target补偿偏移判断和Target补偿!");
                        break;
                    }

                    if (Math.Abs(offset) > Parameter.KerfCheckItem.Yoffset)
                    {
                        string msg = $"{InputData.IsZ1} Target Offset {offset:f5} 超出设定值!";
                        LogService.LogShowString(msg);
                        HandleResult ret;
                        ret = AlarmManager.ShowAlarm(EAlarmType.TargetOffsetFail, out long spanTime, msg);
                        if (ret == HandleResult.Manual)
                        {
                            ResultData = new TargetOutput(0, 0, 0, false);
                            //回到主界面后重新开启相机连续采集
                            _sdcManager.RefreshCamera(false, false);
                            _moveToTargetPointAction.Do();
                            break;
                        }
                        else if (ret == HandleResult.Skip)
                        {
                            result = null;
                            LogService.LogDebugInfo("目标识别失败:跳过");
                            break;
                        }
                        else if (ret == HandleResult.Retry)
                        {
                            DeviceManager.PLCControler.CameraBlow(Parameter.KerfCheckItem.AirBlowTime);
                            continue;
                        }
                    }
                    else
                    {
                        ResultData.YOffset = offset;

                        var paramList = IoC.Get<IParameterManager>() as IParamList;
                        var recipes = paramList.GetParameter<Recipes>();
                        RecipeItem recipeItem = recipes.Items.Find(x => x.PPID == recipes.CurrentRecipeName);

                        string recipeParentPath = "Recipes";

                        if (recipeItem != null)
                        {
                            recipeParentPath = recipeItem.ParentPath;
                        }

                        string recipePath = Path.Combine(recipeParentPath, Path.GetFileName(IoC.Get<IRecipeService>().CurApplyRecipePath));

                        if (InputData.IsZ1 == MainAxis.Z1)
                        {
                            LogService.LogInfoProcess($"POSK,{recipePath},{offset:f5}");
                        }
                        else
                        {
                            LogService.LogInfoProcess($"POS2K,{recipePath},{offset:f5}");
                        }

                        //偏移记录道切割道指令中，在下一次循环开始时进行补偿
                        InputData.CutLineCmd.TargetOffset = offset;

                        //Step模式下在对Z1切割道进行切割位置校正时 当前道对应的Z2同步补偿
                        var processData = _sdcManager.ProcessData;

                        if (processData.CutMethod == CutMethod.Step && !ParameterManager.Parameter.UserDefine.Item.IsTargetIndependent)
                        {
                            var cutLineCmdItem = _sdcManager.CutHelper.CutCmdData.Find(w => w.Z2Info.Id == InputData.CutLineCmd.Id);

                            cutLineCmdItem.Z2Info.TargetOffset = offset;
                        }

                        LogService.LogDebugInfo($"【Target补偿】切割道：{InputData.CutLineData.Id}，Target Offset {offset:f5} ");
                        break;
                    }
                }


            }
        }

        protected override void Finish()
        {
            try
            {
                _cameraData?.Dispose();
            }
            catch (Exception)
            {

            }

            base.Finish();
        }

        private Tuple<double, double> GetDieSize(Maxwell.SemiFramework.Data.SemiTermDef.EChannelType channel)
        {
            if (_sdcManager.ParamterManager.Parameter.RecipeInfoItem.CutMode == CutMode.A || _sdcManager.ParamterManager.Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.A_UP || ProcessTempData.OperationType == ProcessOpType.Sharpen)
            {
                double step = ProcessTempData.CHStepDic[channel];

                if (channel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH1)
                {
                    return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index, step);
                }
                else
                {
                    return new Tuple<double, double>(_sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index, step);
                }
            }
            else
            {
                Models.Parameter.Recipe.Sub_IndexItem sub_IndexItem = _sdcManager.ParamterManager.Parameter.Sub_IndexItem;

                if (channel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH1)
                {
                    return new Tuple<double, double>(sub_IndexItem.CH2Parameter.StepTotal, sub_IndexItem.CH1Parameter.StepTotal);
                }
                else if (channel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH2)
                {
                    return new Tuple<double, double>(sub_IndexItem.CH1Parameter.StepTotal, sub_IndexItem.CH2Parameter.StepTotal);
                }
                else if (channel == Maxwell.SemiFramework.Data.SemiTermDef.EChannelType.CH3)
                {
                    if (sub_IndexItem.CH3Parameter.BindingCH == "CH1")
                    {
                        return new Tuple<double, double>(sub_IndexItem.CH2Parameter.StepTotal, sub_IndexItem.CH3Parameter.StepTotal);
                    }
                    else
                    {
                        return new Tuple<double, double>(sub_IndexItem.CH1Parameter.StepTotal, sub_IndexItem.CH3Parameter.StepTotal);
                    }
                }
                else
                {
                    if (sub_IndexItem.CH4Parameter.BindingCH == "CH1")
                    {
                        return new Tuple<double, double>(sub_IndexItem.CH2Parameter.StepTotal, sub_IndexItem.CH4Parameter.StepTotal);
                    }
                    else
                    {
                        return new Tuple<double, double>(sub_IndexItem.CH1Parameter.StepTotal, sub_IndexItem.CH4Parameter.StepTotal);
                    }
                }
            }
        }
        #endregion

        #region Destruct Function

        #endregion
    }

    /// <summary>
    /// Target输入参数
    /// </summary>
    public class TargetInput
    {
        /// <summary>
        /// 是否Z1执行Target
        /// </summary>
        public MainAxis IsZ1 { get; private set; } = MainAxis.Z1;

        /// <summary>
        /// 当前切割位置信息
        /// </summary>
        public CutLineItem CutLineData { get; private set; }

        /// <summary>
        /// 当前刀切割指令信息
        /// </summary>
        public CutLineBladeData CutLineCmd { get; private set; }

        /// <summary>
        /// 下一刀切割指令信息
        /// </summary>
        public CutLineBladeData NextCutlineCmd { get; private set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="isZ1">主轴类型</param>
        /// <param name="cutlineItem">切割位置信息</param>
        /// <param name="cutLineBlade">切割轴指令</param>
        /// <param name="nextCutlineCmd">下一刀切割轴指令</param>
        public TargetInput(MainAxis isZ1, CutLineItem cutlineItem, CutLineBladeData cutLineBlade, CutLineBladeData nextCutlineCmd)
        {
            IsZ1 = isZ1;
            CutLineData = cutlineItem;
            CutLineCmd = cutLineBlade;
            NextCutlineCmd = nextCutlineCmd;
        }
    }

    /// <summary>
    /// Target输出参数
    /// </summary>
    public class TargetOutput
    {
        /// <summary>
        /// 目标点识别Y补偿偏移
        /// </summary>
        public double YOffset { get; set; } = 0;
        /// <summary>
        /// 目标点识别X补偿偏移
        /// </summary>
        public double XOffset { get; set; } = 0;

        /// <summary>
        /// 目标点匹配得分
        /// </summary>
        public double Score { get; set; } = 0;

        /// <summary>
        /// Target是否自动检测成功结束
        /// </summary>
        public bool TargetAutoFinished { get; set; } = true;

        public TargetOutput()
        {

        }

        public TargetOutput(double xOffset, double yOffset, double score, bool autoFinished)
        {
            XOffset = xOffset;
            YOffset = yOffset;
            Score = score;
            TargetAutoFinished = autoFinished;
        }
    }
}
