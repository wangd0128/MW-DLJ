using Maxwell.SemiFramework.Data;
using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Parameters;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.ProcessData;
using System;

namespace MXSDC2023.BLL.Process.Align
{
    /// <summary>
    /// 自动聚焦
    /// </summary>
    public class AutoFocusAction : ActionBase<object, object>
    {

        #region Fields
        /// <summary>
        /// 行业平台
        /// </summary>
        private SemiMotion _semiMotion;
        #endregion

        #region Porpertys
        public override string Name => "全自动聚焦";
        #endregion

        #region Initialize Function
        /// <summary>
        /// 自动对焦构造函数
        /// </summary>
        public AutoFocusAction()
        {
            _semiMotion = IoC.Get<SemiMotion>();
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
        /// 全自动执行
        /// </summary>
        protected override void Run()
        {
            while (true)
            {
                _semiMotion.MoveToCameraFocusPos(DeviceManager.Camera_Hight.Id, FocusType.Normal, false, false);

                if (!DeviceManager.GetAxisByName(AxisName.Axis_Z_1).WaitPosition(60 * 1000))
                {
                    //区分对位流程自动对焦与切痕检测流程自动对焦
                    EAlarmType alarmType = EAlarmType.KerfAutoFocusRunFail;

                    var processTempData = IoC.Get<ProcessTempData>();

                    if (processTempData.OnAlignStepEvent.WaitOne(10, out _))
                    {
                        //若处在对位校验过程中将当前流程报警直接认定为终止处理
                        if (processTempData.OperationType == Models.EnumType.ProcessOpType.AlignVertify)
                        {
                            LogService.LogShowString("对位自动对焦等待轴到位超时");

                            ResultData = EAutoFocusResult.Terminate;

                            break;
                        }
                        else
                        {
                            alarmType = EAlarmType.AlignAutoFocusRunFail;
                        }
                    }

                    //增加轴到位超时异常判断
                    HandleResult handleResult = AlarmManager.ShowAlarm(alarmType, out _);

                    if (handleResult == HandleResult.Manual)
                    {
                        CheckCancel();

                        ResultData = EAutoFocusResult.Manual;

                        LogService.LogInfoProcess($"ERRRCV,{Name},Manual");
                        break;
                    }
                    else if (handleResult == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Retry");
                        continue;
                    }
                    else if (handleResult == HandleResult.Skip || handleResult == HandleResult.Continue)
                    {
                        ResultData = EAutoFocusResult.Manual;

                        LogService.LogInfoProcess($"ERRRCV,{Name},Skip");
                        break;
                    }
                    else if (handleResult == HandleResult.Stop)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Cancel");
                        ResultData = EAutoFocusResult.Terminate;

                        throw new ProcessCanceledException((int)alarmType);
                    }
                }

                //若判定为已人工介入处理，则自动跳过后续判断
                if (!FocusRun())
                {
                    return;
                }

                double focus = DeviceManager.AxisMotion.GetAxisCurrentPos(DeviceManager.GetAxisByName(AxisName.Axis_Z_1));
                double thickness = Parameter.VisionSetting.HighItem.CameraFocus - focus;
                double offsetThickness = thickness - (Parameter.RecipeInfoItem.TapeThickness + Parameter.RecipeInfoItem.WorkThickness)
                    + Parameter.AlignInfoItem.AFInitialPosOffset;
                var thicknessLimit = Parameter.UserDefine.Item.ThicknessLimit;

                //区分对位流程自动对焦与切痕检测流程自动对焦
                EAlarmType checkAlarmType = EAlarmType.KerfAutoFocusCheckFail;

                var processData = IoC.Get<ProcessTempData>();

                if (processData.OnAlignStepEvent.WaitOne(10, out _))
                {
                    checkAlarmType = EAlarmType.AlignAutoFocusCheckFail;
                }

                // 对准参数-焦距开始位置补偿量向下 值非0不进行比对，并且开启对位自动对焦功能，刀痕检测不进行自动对焦判断
                if (thicknessLimit != 0 && Parameter.AlignInfoItem.AFInitialPosOffset == 0 && Parameter.FunctionSelectParameter.Item.AlignAutoFocus && checkAlarmType == EAlarmType.AlignAutoFocusCheckFail)
                {
                    if (Math.Abs(offsetThickness) > thicknessLimit)
                    {
                        var productthick = (Parameter.RecipeInfoItem.TapeThickness + Parameter.RecipeInfoItem.WorkThickness);
                        var msg = $"自动聚焦失败，测量厚度:{thickness} - 设定厚度:{productthick} 超过设定的厚度阈值:{thicknessLimit:f5}";
                        //若处在对位校验过程中将当前流程报警直接认定为终止处理
                        if (processData.OperationType == Models.EnumType.ProcessOpType.AlignVertify)
                        {
                            LogService.LogShowString(msg);
                            LogService.LogInfoProcess($"ERRSET,A{(int)checkAlarmType:d4},{msg}");
                            ResultData = EAutoFocusResult.Terminate;

                            break;
                        }
                        else
                        {
                            LogService.LogInfoProcess($"ERRSET,A{(int)checkAlarmType:d4},{msg}");
                            HandleResult ret = SDCManager.Instance.AlarmManager.ShowAlarm(checkAlarmType, out long spanTime, $"本次计算厚度偏移：{offsetThickness:f5}");
                            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)checkAlarmType:d4},自动聚焦失败");
                            LogService.LogInfoProcess($"ERRCLR,A{(int)checkAlarmType:d4}");

                            if (ret == HandleResult.Manual)
                            {
                                CheckCancel();

                                ResultData = EAutoFocusResult.Manual;

                                LogService.LogInfoProcess($"ERRRCV,{Name},Manual");
                                break;
                            }
                            if (ret == HandleResult.Retry)
                            {
                                LogService.LogInfoProcess($"ERRRCV,{Name},Retry");
                                continue;
                            }
                            else if (ret == HandleResult.Skip || ret == HandleResult.Continue)
                            {
                                ResultData = EAutoFocusResult.Manual;

                                LogService.LogInfoProcess($"ERRRCV,{Name},Skip");
                                break;
                            }
                            else if (ret == HandleResult.Stop)
                            {
                                LogService.LogInfoProcess($"ERRRCV,{Name},Cancel");
                                ResultData = EAutoFocusResult.Terminate;

                                throw new ProcessCanceledException((int)checkAlarmType);
                            }
                        }
                    }
                }

                _semiMotion.SetAutoFocusThicknessOffset(offsetThickness);
                ResultData = EAutoFocusResult.Normal;
                break;
            }
        }

        /// <summary>
        /// 执行结束
        /// </summary>
        protected override void Finish()
        {
            base.Finish();
        }

        /// <summary>
        /// 运行全自动对焦
        /// </summary>
        /// <returns>true:全自动对焦正常执行；false:已人工处理跳过此步骤</returns>
        private bool FocusRun()
        {
            try
            {
                DeviceManager.PLCControler.CameraBlow(true);

                AutoFocusConfigItem afConfigItem = SemiFrameParaManager.Instance.ParamConfig.GetAutoFocusConfig(DeviceManager.Camera_Hight.Id, Parameter.AlignInfoItem.AutoFocusMode);

                while (true)
                {
                    CheckCancel();

                    if (AutoFocusHelper.Instance.AutoFocus(DeviceManager.Camera_Hight, DeviceManager.GetAxisByName(AxisName.Axis_Z_1), afConfigItem, out double zFocus))
                    {
                        break;
                    }

                    //区分对位流程自动对焦与切痕检测流程自动对焦
                    EAlarmType alarmType = EAlarmType.KerfAutoFocusRunFail;

                    var processTempData = IoC.Get<ProcessTempData>();

                    if (processTempData.OnAlignStepEvent.WaitOne(10, out _))
                    {
                        //若处在对位校验过程中将当前流程报警直接认定为终止处理
                        if (processTempData.OperationType == Models.EnumType.ProcessOpType.AlignVertify)
                        {
                            LogService.LogShowString("对位自动对焦执行异常");
                            ResultData = EAutoFocusResult.Terminate;
                            return false;
                            //throw new ProcessCanceledException((int)alarmType);
                        }
                        else
                        {
                            alarmType = EAlarmType.AlignAutoFocusRunFail;
                        }
                    }

                    LogService.LogInfoProcess($"ERRSET,A{(int)alarmType:d4},自动对焦失败");
                    HandleResult ret = AlarmManager.ShowAlarm(alarmType, out long spanTime);
                    LogService.LogInfoProcess($"ERR,{spanTime},A{(int)alarmType:d4},自动对焦失败");
                    LogService.LogInfoProcess($"ERRCLR,A{(int)alarmType:d4}");
                    if (ret == HandleResult.Manual)
                    {
                        CheckCancel();
                        ResultData = EAutoFocusResult.Manual;

                        LogService.LogInfoProcess($"ERRRCV,{Name},Manual");
                        return false;
                    }
                    else if (ret == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Retry");
                        if (processTempData.OnAlignStepEvent.WaitOne(10, out _))
                        {
                            processTempData.OnAlignStepEvent.Set(SDCManager.Instance.DeviceManager.Camera_Hight.Id);
                        }
                        continue;
                    }
                    else if (ret == HandleResult.RetryAlign)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},AlignRetry");
                        ResultData = EAutoFocusResult.AlignRetry;
                        return false;
                    }
                    else if (ret == HandleResult.Skip || ret == HandleResult.Continue)
                    {
                        ResultData = EAutoFocusResult.Manual;

                        LogService.LogInfoProcess($"ERRRCV,{Name},Skip");
                        return false;
                    }
                    else if (ret == HandleResult.Stop)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Cancel");
                        throw new ProcessCanceledException((int)alarmType);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                DeviceManager.PLCControler.CameraBlow(false);
            }
        }
        #endregion

        #region Destruct Function

        #endregion

    }

    /// <summary>
    /// 自动对焦结果
    /// </summary>
    public enum EAutoFocusResult
    {
        /// <summary>
        /// 手动处理
        /// </summary>
        Manual,

        /// <summary>
        /// 正常
        /// </summary>
        Normal,

        /// <summary>
        /// 终止
        /// </summary>
        Terminate,
        /// <summary>
        /// 重试对准
        /// </summary>
        AlignRetry
    }
}
