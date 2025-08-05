using Maxwell.SemiFramework.Data.DirectView;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device.Model;
using MwFramework.DFTComponent.DataParse;
using MwFramework.ManagerService;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Align;
using MXSDC2023.BLL.Vision;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.Vision;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.BLL.Process.TargetKerf
{
    /// <summary>
    /// LG Kerf检查
    /// </summary>
    public class LgKerfAction : ActionBase<KerfInput, Tuple<KerfCheckResult, double>>
    {
        #region Fields

        /// <summary>
        /// 视觉
        /// </summary>
        private VisionSetAction _visionSetAction = null;

        ///// <summary>
        ///// 刀片Kerf检查参数
        ///// </summary>
        //private BladeKerfCheckParameter _bladeKerfCheckParameter = null;

        /// <summary>
        /// 刀片雷痕检测参数
        /// </summary>
        private BladeKerfCheckParameter _bladeLGKerfCheckParameter = null;

        /// <summary>
        /// 算法对象
        /// </summary>
        private VisionManager _visionManager = null;

        /// <summary>
        /// 移动到检测位置
        /// </summary>
        private MoveToTargetPointAction _moveToCheckPointAction = null;

        /// <summary>
        /// 预切割管理
        /// </summary>
        private PreCutManager _preCutManager = null;
        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public override string Name => "LG Kerf检查";
        #endregion

        #region Initialize Function

        /// <summary>
        /// 镭痕构造函数
        /// </summary>
        public LgKerfAction()
        {
            _visionSetAction = new VisionSetAction(false);
            _visionManager = IoC.Get<VisionManager>();
            _moveToCheckPointAction = new MoveToTargetPointAction();
            _preCutManager = PreCutManager.Instance;
        }
        #endregion

        #region Public Function

        #endregion

        #region Private Function

        /// <summary>
        /// 执行检查
        /// </summary>
        protected override void Run()
        {
            try
            {
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                _moveToCheckPointAction.SetInput(new MoveTargetData(InputData.CutlineData, false, InputData.IsStepZ2Kerf, InputData.MiddleX));

                //_bladeKerfCheckParameter = Parameter.KerfCheckItem.GetKerfCheckParameter(InputData.IsZ1);
                _bladeLGKerfCheckParameter = Parameter.LGKerfCheckItem.GetKerfCheckParameter(InputData.IsZ1);

                //打光设定
                _visionSetAction.SetInput(new VisionSetActionInput()
                {
                    LowOrHighCam = false,
                    Exposure = Parameter.LGKerfCheckItem.Exposure_LG,
                    Gain = Parameter.LGKerfCheckItem.Gain_LG,
                    DirLight = Parameter.LGKerfCheckItem.DirLight_LG,
                    OblLightX = Parameter.LGKerfCheckItem.OblLightX_LG,
                    OblLightY = Parameter.LGKerfCheckItem.OblLightY_LG,
                });
                _visionSetAction.Do();
                if (Parameter.KerfCheckItem.KerfCheckMode == KerfCheckMode.Operator)
                {
                    IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
                    ManualPattern();
                }
                else
                {
                    Pattern();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
            }
        }

        /// <summary>
        /// 雷痕检测识别
        /// </summary>
        private void Pattern()
        {
            int retryTime = 0;
            int autoRetryCount = 0;
            double start = InputData.CutlineData.CutStartX;
            double end = InputData.CutlineData.CutEndX;
            double dir = 1, step = 0;
            double score = 0;
            bool isOk = false, cameraImgIsNull = false, firstCheck = true, firstAlarmRetry = true;
            KerfCheckResult result = null;

            if (InputData.IsStepZ2Kerf)
            {
                step = ProcessTempData.KerfCheckTempData.Z2KerfRetryStep;
                if (start < end)
                {
                    end = start + Parameter.UserDefine.Item.ClearanceStartX + ProcessTempData.KerfCheckTempData.Z2KerfLength + Parameter.UserDefine.Item.ClearanceEndX;
                }
                else
                {
                    end = start - Parameter.UserDefine.Item.ClearanceStartX - ProcessTempData.KerfCheckTempData.Z2KerfLength - Parameter.UserDefine.Item.ClearanceEndX;

                }
                retryTime = Parameter.KerfCheckItem.RetryTimes_Z2;
            }
            else
            {
                var multiPointParameter = Parameter.KerfCheckItem.GetMultiPointParameter()[ProcessTempData.CurrentChannel];

                //当启用多点检测时 设置的重试次数与重试步进不生效
                if (multiPointParameter.Item1 > 0)
                {
                    step = multiPointParameter.Item2;
                    retryTime = 0; //multiPointParameter.Item1;
                }
                else
                {
                    step = Parameter.KerfCheckItem.RetryIndex;
                    retryTime = Parameter.KerfCheckItem.RetryTimes;
                }
            }

            while (true)
            {
                // 重试则执行x轴步进
                if (!firstCheck && !cameraImgIsNull)
                {
                    cameraImgIsNull = false;
                    double cuttentPosition = DeviceManager.AxisMotion.GetAxisCurrentPos(DeviceManager.GetAxisByName(AxisName.Axis_X));

                    // 当前切割为正方向，暂不考虑反向
                    if (end > start)
                    {
                        if (cuttentPosition >= end)
                        {
                            dir = -1;
                        }
                        else if (cuttentPosition <= start)
                        {
                            dir = 1;
                        }
                    }
                    else
                    {
                        if (cuttentPosition >= start)
                        {
                            dir = -1;
                        }
                        else if (cuttentPosition <= end)
                        {
                            dir = 1;
                        }
                        dir = (InputData.IsStepZ2Kerf ? -1 : 1) * dir;
                    }

                    DeviceManager.AxisMotion.SafeRelativeMove(DeviceManager.GetAxisByName(AxisName.Axis_X), step * dir, false);
                    DeviceManager.GetAxisByName(AxisName.Axis_X).WaitPosition(60 * 1000);
                    Thread.Sleep(200);
                    autoRetryCount++;

                    //步进重试时进行相机吹气
                    DeviceManager.PLCControler.CameraBlow(Parameter.KerfCheckItem.AirBlowTime);
                }

                firstCheck = false;
                Point currentPoint = new Point(DeviceManager.AxisMotion.GetAxisCurrentPos(DeviceManager.GetAxisByName(AxisName.Axis_X)),
                   DeviceManager.AxisMotion.GetAxisCurrentPos(DeviceManager.GetAxisByName(AxisName.Axis_Y_1)));
                var cameraData = DeviceManager.GetCameraData(false);
                if (cameraData is null)
                {
                    HandleResult ret = AlarmManager.ShowAlarm(EAlarmType.SnapImageError, out long spanTime);
                    if (ret == HandleResult.Continue)
                    {
                        continue;
                    }
                    else if (ret == HandleResult.Retry)
                    {
                        cameraImgIsNull = true;
                        continue;
                    }
                    else if (ret == HandleResult.Stop)
                    {
                        throw new ProcessCanceledException((int)EAlarmType.SnapImageError);
                    }
                }

                //保存图片
                if (Parameter.EquipmentParameter.AlignOtherItem.IsKerfCheckSaveImage)
                {
                    string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                    string directory = "D:\\LGKefCheckImage\\" + dateTime;
                    cameraData.SaveResultImage(null, directory, InputData.CutlineData.Id);
                }

                SDCManager.Instance.PatterReultNotify(cameraData, null, ImageCheckType.KerfCheck, InputData.IsZ1);
                var sensitivity = InputData.IsZ1 == MainAxis.Z1 ? Parameter.KerfCheckItem.Z1Sensitivity : Parameter.KerfCheckItem.Z2Sensitivity;

                isOk = this._visionManager.LGKerCheckReturnImg(cameraData, DeviceManager.Camera_Hight.Id, currentPoint.X, currentPoint.Y, InputData.IsZ1, sensitivity, GetCenterOffsetThreshold(), Parameter.KerfCheckItem.Yoffset, _bladeLGKerfCheckParameter, InputData.TargetOffsetY,
                    InputData.TargetOffsetX, InputData.TargetScore, out result, out score, out CameraData resultImg);

                ResultData = new Tuple<KerfCheckResult, double>(result, score);

                //识别失败
                if (!isOk || result is null)
                {
                    if (Parameter.EquipmentParameter.AlignOtherItem.IsPatternErrorSaveImage)
                    {
                        string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                        string directory = "D:\\LGKerfCheckErrorImage\\" + dateTime;
                        if (resultImg != null)
                        {
                            resultImg.SaveResultImage(null, directory, InputData.CutlineData.Id);
                        }
                        else
                        {
                            cameraData.SaveResultImage(null, directory, InputData.CutlineData.Id);
                        }
                    }

                    if (autoRetryCount < retryTime)
                    {
                        continue;
                    }

                    string errorCode = $"K{(int)EAlarmType.LGKerfCheckFail:d4}";
                    LogService.LogInfoProcess($"ERRSET,{errorCode},{InputData.IsZ1}镭痕识别失败");
                    HandleResult ret = AlarmManager.ShowAlarm(EAlarmType.LGKerfCheckFail, out long spanTime, $"{InputData.IsZ1}镭痕识别失败");
                    LogService.LogInfoProcess($"ERR,{spanTime},{errorCode},{InputData.IsZ1}切痕识别失败");
                    LogService.LogInfoProcess($"ERRCLR,{errorCode}");
                    if (ret == HandleResult.Manual)
                    {
                        //手动处理完成后自动移动回检测位置
                        _moveToCheckPointAction.Do();
                        LogService.LogInfoProcess($"ERRRCV,{Name},Manual");
                        break;
                    }
                    else if (ret == HandleResult.Skip)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Skip");
                        break;
                    }
                    else if (ret == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Retry");
                        autoRetryCount = 0;
                        DeviceManager.PLCControler.CameraBlow(Parameter.KerfCheckItem.AirBlowTime);
                        continue;
                    }
                    else if (ret == HandleResult.Stop)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Cancel");
                        throw new ProcessCanceledException((int)EAlarmType.LGKerfCheckFail);
                    }
                }
                else
                {
                    var centerOffsetRes = CenterOffsetCheck(result.Center, autoRetryCount, autoRetryCount >= retryTime);
                    if (!centerOffsetRes.HasValue)
                    {
                        if (autoRetryCount >= retryTime && firstAlarmRetry)
                        {
                            firstAlarmRetry = false;
                            autoRetryCount = 0;
                        }

                        continue;
                    }
                    else if (!centerOffsetRes.Value)
                    {
                        break;
                    }

                    var scoreCheckRes = ScoreCheck(result.Score, autoRetryCount, autoRetryCount >= retryTime);
                    if (!scoreCheckRes.HasValue)
                    {
                        if (autoRetryCount >= retryTime && firstAlarmRetry)
                        {
                            //重试次数到达上限后则无法进行自动重试
                            firstAlarmRetry = false;
                            autoRetryCount = 0;
                        }

                        continue;
                    }
                    else if (!scoreCheckRes.Value)
                    {
                        break;
                    }

                    var maxWidthWithoutChippingRes = MaxWidthWithoutChippingCheck(result.MinWidthWithoutChipp, autoRetryCount, autoRetryCount >= retryTime);
                    if (!maxWidthWithoutChippingRes.HasValue)
                    {
                        if (autoRetryCount >= retryTime && firstAlarmRetry)
                        {
                            //重试次数到达上限后则无法进行自动重试
                            firstAlarmRetry = false;
                            autoRetryCount = 0;
                        }

                        continue;
                    }
                    else if (!maxWidthWithoutChippingRes.Value)
                    {
                        break;
                    }

                    var minWidthWithoutChippingRes = MinWidthWithoutChippingCheck(result.MinWidthWithoutChipp, autoRetryCount, autoRetryCount >= retryTime);
                    if (!minWidthWithoutChippingRes.HasValue)
                    {
                        if (autoRetryCount >= retryTime && firstAlarmRetry)
                        {
                            //重试次数到达上限后则无法进行自动重试
                            firstAlarmRetry = false;
                            autoRetryCount = 0;
                        }

                        continue;
                    }
                    else if (!minWidthWithoutChippingRes.Value)
                    {
                        break;
                    }

                    var maxWidthWithChippingRes = MaxWidthWithChippingCheck(result.MaxWidthWithChipp, autoRetryCount, autoRetryCount >= retryTime);
                    if (!maxWidthWithChippingRes.HasValue)
                    {
                        if (autoRetryCount >= retryTime && firstAlarmRetry)
                        {
                            //重试次数到达上限后则无法进行自动重试
                            firstAlarmRetry = false;
                            autoRetryCount = 0;
                        }

                        continue;
                    }
                    else if (!maxWidthWithChippingRes.Value)
                    {
                        break;
                    }

                    var centerChippingDistanceRes = MaxCenterChippDistanceCheck(result.CenterChippMaxDistance, autoRetryCount, autoRetryCount >= retryTime);
                    if (!centerChippingDistanceRes.HasValue)
                    {
                        if (autoRetryCount >= retryTime && firstAlarmRetry)
                        {
                            //重试次数到达上限后则无法进行自动重试
                            firstAlarmRetry = false;
                            autoRetryCount = 0;
                        }

                        continue;
                    }
                    else if (!centerChippingDistanceRes.Value)
                    {
                        break;
                    }

                    var chippingHeightRes = MaxChippSizeCheck(result.ChippSizeHeight, autoRetryCount, autoRetryCount >= retryTime);
                    if (!chippingHeightRes.HasValue)
                    {
                        if (autoRetryCount >= retryTime && firstAlarmRetry)
                        {
                            //重试次数到达上限后则无法进行自动重试
                            firstAlarmRetry = false;
                            autoRetryCount = 0;
                        }

                        continue;
                    }
                    else if (!chippingHeightRes.Value)
                    {
                        break;
                    }

                    var chippingAreaRes = MaxChippAreaCheck(result.ChippMaxArea, autoRetryCount, autoRetryCount >= retryTime);
                    if (!chippingAreaRes.HasValue)
                    {
                        if (autoRetryCount >= retryTime && firstAlarmRetry)
                        {
                            //重试次数到达上限后则无法进行自动重试
                            firstAlarmRetry = false;
                            autoRetryCount = 0;
                        }

                        continue;
                    }
                    else if (!chippingAreaRes.Value)
                    {
                        break;
                    }

                    LGKerfOffsetCheck(result.Center);

                    break;
                }
            }
        }

        /// <summary>
        /// 获取中心偏移阈值
        /// </summary>
        /// <returns>偏移值</returns>
        private double GetCenterOffsetThreshold()
        {
            if (Parameter.KerfCheckItem.KerfCheckMode == KerfCheckMode.Kerf_Target || Parameter.KerfCheckItem.KerfCheckMode == KerfCheckMode.Target)
            {
                return Parameter.LGKerfCheckItem.PermissionByTargget;
            }
            else
            {
                return Parameter.LGKerfCheckItem.PermissionByKerf;
            }
        }

        /// <summary>
        /// Kerf手动处理
        /// </summary>
        private void ManualPattern()
        {
            //跳转到暂停页面
            AlarmManager.ShowAlarm(Models.EAlarmType.KerfManualOperation, out long spanTime);
            CheckCancel();

            //回到主界面后重新开启相机连续采集
            SDCManager.Instance.RefreshCamera(false, false);
            return;
        }

        /// <summary>
        /// 位置中心偏移检查
        /// </summary>
        /// <param name="centerOffset">识别中心偏移</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="canAlarm">是否可以报警</param>
        /// <returns>
        /// true : pass
        /// <br/>
        /// false: break
        /// <br/>
        /// null: continue
        /// </returns>
        private bool? CenterOffsetCheck(double centerOffset, int retryCount, bool canAlarm)
        {
            var tempCenterThreshold = GetCenterOffsetThreshold();
            var minThreshold = Math.Min(Parameter.UserDefine.Item.CutPosAdjustLimit, tempCenterThreshold);
            var centerThreshold = minThreshold == 0 ? Math.Max(Parameter.UserDefine.Item.CutPosAdjustLimit, tempCenterThreshold) : minThreshold;

            //不管控
            if (centerThreshold <= 0)
            {
                return true;
            }

            if (Math.Abs(centerOffset) > centerThreshold)
            {
                LogService.LogDebugInfo($"切割道: {InputData.CutlineData.Id}  中心偏差: {centerOffset:f5} mm 超过设定值：{centerThreshold:f5} mm 重试次数{retryCount}");
                if (!canAlarm)
                {
                    return null;
                }

                string errorCode = $"K{(int)EAlarmType.CenterOffsetLimit:d4}";
                string errorTitle = $"{InputData.IsZ1}LG Kerf中心偏移:{centerOffset:f5}报警!";
                return ShowAlarm(EAlarmType.LGCenterOffsetLimit, errorTitle, errorCode);
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// 匹配得分是否超过阈值
        /// </summary>
        /// <param name="score">得分</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="canAlarm">是否可以报警</param>
        /// <returns>
        /// true : pass
        /// <br/>
        /// false: break
        /// <br/>
        /// null: continue
        /// </returns>
        private bool? ScoreCheck(double score, int retryCount, bool canAlarm)
        {
            if (_bladeLGKerfCheckParameter.ScoreThreshold.Threshold <= 0)
            {
                return true;
            }

            if (_bladeLGKerfCheckParameter.ScoreThreshold.Threshold > score)
            {
                LogService.LogDebugInfo($"LG Kerf检查失败：得分{score}低于阈值{_bladeLGKerfCheckParameter.ScoreThreshold.Threshold} 重试次数{retryCount}");
                if (!canAlarm)
                {
                    return null;
                }

                if (_bladeLGKerfCheckParameter.ScoreThreshold.ErrorAction == ErrerCountermeasure1.Call)
                {
                    string errorCode = $"K{(int)EAlarmType.CheckKerfScoreFail:d4}";
                    string errorTitle = $"{InputData.IsZ1}LG Kerf检测得:{score:f5}报警!";
                    return this.ShowAlarm(EAlarmType.LGCheckKerfScoreFail, errorTitle, errorCode);
                }
                else
                {
                    //Skip直接跳过
                    return false;
                }
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// 无崩边边最大宽度检查
        /// </summary>
        /// <param name="widthWithoutChipping">无崩边最大宽度</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="canAlarm">是否报警</param>
        /// <returns>
        /// true : pass
        /// <br/>
        /// false: break
        /// <br/>
        /// null: continue
        /// </returns>
        private bool? MaxWidthWithoutChippingCheck(double widthWithoutChipping, int retryCount, bool canAlarm)
        {
            if (_bladeLGKerfCheckParameter.MaxWidthThreshold.Threshold <= 0)
            {
                return true;
            }

            if (_bladeLGKerfCheckParameter.MaxWidthThreshold.Threshold < widthWithoutChipping)
            {
                LogService.LogDebugInfo($"LG Kerf检查失败：无崩边最大宽度{widthWithoutChipping}高于阈值{_bladeLGKerfCheckParameter.MaxWidthThreshold.Threshold} 重试次数{retryCount}");
                if (!canAlarm)
                {
                    return null;
                }

                if (_bladeLGKerfCheckParameter.MaxWidthThreshold.ErrorAction == ErrerCountermeasure2.Call)
                {
                    string errorCode = $"K{(int)EAlarmType.MaxKerfWidthWithoutChippingLimit:d4}";
                    string errorTitle = $"{InputData.IsZ1}LG Kerf无崩边最大宽度:{widthWithoutChipping:f5}报警!";
                    return this.ShowAlarm(EAlarmType.LGMaxKerfWidthWithoutChippingLimit, errorTitle, errorCode);
                }
                else if (_bladeLGKerfCheckParameter.MaxWidthThreshold.ErrorAction == ErrerCountermeasure2.Precut)
                {
                    //执行预切割
                    _preCutManager.StartPreCut();
                    return true;
                }
                else
                {
                    //Retry
                    return null;
                }
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// 无崩边边最小宽度检查
        /// </summary>
        /// <param name="widthWithoutChipping">无崩边最小宽度</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="canAlarm">是否报警</param>
        /// <returns>
        /// true : pass
        /// <br/>
        /// false: break
        /// <br/>
        /// null: continue
        /// </returns>
        private bool? MinWidthWithoutChippingCheck(double widthWithoutChipping, int retryCount, bool canAlarm)
        {
            if (_bladeLGKerfCheckParameter.MinWidthThreshold.Threshold <= 0)
            {
                return true;
            }

            if (_bladeLGKerfCheckParameter.MinWidthThreshold.Threshold > widthWithoutChipping)
            {
                LogService.LogDebugInfo($"LG Kerf检查失败：无崩边最小宽度{widthWithoutChipping}低于阈值{_bladeLGKerfCheckParameter.MinWidthThreshold.Threshold} 重试次数{retryCount}");
                if (!canAlarm)
                {
                    return null;
                }

                if (_bladeLGKerfCheckParameter.MinWidthThreshold.ErrorAction == ErrerCountermeasure2.Call)
                {
                    string errorCode = $"K{(int)EAlarmType.MinKerfWidthWithoutChippingLimit:d4}";
                    string errorTitle = $"{InputData.IsZ1}LG Kerf无崩边最小宽度:{widthWithoutChipping:f5}报警!";
                    return this.ShowAlarm(EAlarmType.LGMinKerfWidthWithoutChippingLimit, errorTitle, errorCode);
                }
                else if (_bladeLGKerfCheckParameter.MinWidthThreshold.ErrorAction == ErrerCountermeasure2.Precut)
                {
                    //执行预切割
                    _preCutManager.StartPreCut();
                    return true;
                }
                else
                {
                    //Retry
                    return null;
                }
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// 带崩边最大宽度检查
        /// </summary>
        /// <param name="widthWithChipping">输入宽度</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="canAlarm">是否报警</param>
        /// <returns>
        /// true : pass
        /// <br/>
        /// false: break
        /// <br/>
        /// null: continue
        /// </returns>
        private bool? MaxWidthWithChippingCheck(double widthWithChipping, int retryCount, bool canAlarm)
        {
            if (_bladeLGKerfCheckParameter.WidthChippingThreshold.Threshold <= 0)
            {
                return true;
            }

            if (_bladeLGKerfCheckParameter.WidthChippingThreshold.Threshold < widthWithChipping)
            {
                LogService.LogDebugInfo($"LG Kerf检查失败：含崩边最大宽度{widthWithChipping}高于阈值{_bladeLGKerfCheckParameter.WidthChippingThreshold.Threshold} 重试次数{retryCount}");
                if (!canAlarm)
                {
                    return null;
                }

                if (_bladeLGKerfCheckParameter.WidthChippingThreshold.ErrorAction == ErrerCountermeasure2.Call)
                {
                    string errorCode = $"K{(int)EAlarmType.MaxKerfWidthWithChippingLimit:d4}";
                    string errorTitle = $"{InputData.IsZ1}LG Kerf含崩边最大宽度:{widthWithChipping:f5}报警!";
                    return this.ShowAlarm(EAlarmType.LGMaxKerfWidthWithChippingLimit, errorTitle, errorCode);
                }
                else if (_bladeLGKerfCheckParameter.WidthChippingThreshold.ErrorAction == ErrerCountermeasure2.Precut)
                {
                    //执行预切割
                    _preCutManager.StartPreCut();
                    return true;
                }
                //Retry
                else
                {
                    return null;
                }
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// 中心线道Chpping宽度检查
        /// </summary>
        /// <param name="centerChippingDistance">中心线道Chpping宽度</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="canAlarm">是否报警</param>
        /// <returns>
        /// true : pass
        /// <br/>
        /// false: break
        /// <br/>
        /// null: continue
        /// </returns>
        private bool? MaxCenterChippDistanceCheck(double centerChippingDistance, int retryCount, bool canAlarm)
        {
            if (_bladeLGKerfCheckParameter.CenterChippingThreshold.Threshold <= 0)
            {
                return true;
            }

            if (_bladeLGKerfCheckParameter.CenterChippingThreshold.Threshold < centerChippingDistance)
            {
                LogService.LogDebugInfo($"LG Kerf检查失败： 切痕中心到chipp的宽度{centerChippingDistance}高于阈值{_bladeLGKerfCheckParameter.CenterChippingThreshold.Threshold} 重试次数{retryCount}");
                if (!canAlarm)
                {
                    return null;
                }

                if (_bladeLGKerfCheckParameter.CenterChippingThreshold.ErrorAction == ErrerCountermeasure2.Call)
                {
                    string errorCode = $"K{(int)EAlarmType.MaxKerfCenterChippDistanceLimit:d4}";
                    string errorTitle = $"{InputData.IsZ1}LG Kerf中心线Chipping的宽度:{centerChippingDistance:f5}报警!";
                    return this.ShowAlarm(EAlarmType.LGMaxKerfCenterChippDistanceLimit, errorTitle, errorCode);
                }
                else if (_bladeLGKerfCheckParameter.CenterChippingThreshold.ErrorAction == ErrerCountermeasure2.Precut)
                {
                    //执行预切割
                    _preCutManager.StartPreCut();
                    return true;
                }
                else
                {
                    //Retry
                    return null;
                }
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// chipping 尺寸检查
        /// </summary>
        /// <param name="chippingSizeHeight">chipping最大尺寸</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="canAlarm">是否报警</param>
        /// <returns>
        /// true : pass
        /// <br/>
        /// false: break
        /// <br/>
        /// null: continue
        /// </returns>
        private bool? MaxChippSizeCheck(double chippingSizeHeight, int retryCount, bool canAlarm)
        {
            if (_bladeLGKerfCheckParameter.SizeChippingThreshold.Threshold <= 0)
            {
                return true;
            }

            if (_bladeLGKerfCheckParameter.SizeChippingThreshold.Threshold < chippingSizeHeight)
            {
                LogService.LogDebugInfo($"LG Kerf检查失败： Chipping尺寸{chippingSizeHeight}高于阈值{_bladeLGKerfCheckParameter.SizeChippingThreshold.Threshold} 重试次数{retryCount}");
                if (!canAlarm)
                {
                    return null;
                }

                if (_bladeLGKerfCheckParameter.SizeChippingThreshold.ErrorAction == ErrerCountermeasure2.Call)
                {
                    string errorCode = $"K{(int)EAlarmType.MaxChippSizeLimit:d4}";
                    string errorTitle = $"{InputData.IsZ1}LG Kerf Chipping尺寸:{chippingSizeHeight:f5}报警!";
                    return this.ShowAlarm(EAlarmType.LGMaxChippSizeLimit, errorTitle, errorCode);
                }
                else if (_bladeLGKerfCheckParameter.SizeChippingThreshold.ErrorAction == ErrerCountermeasure2.Precut)
                {
                    //执行预切割
                    _preCutManager.StartPreCut();
                    return true;
                }
                //Retry
                else
                {
                    return null;
                }
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// Chipping 面积检测
        /// </summary>
        /// <param name="chippingArea">崩边面积</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="canAlarm">是否报警</param>
        /// <returns>
        /// true : pass
        /// <br/>
        /// false: break
        /// <br/>
        /// null: continue
        /// </returns>
        private bool? MaxChippAreaCheck(double chippingArea, int retryCount, bool canAlarm)
        {
            if (_bladeLGKerfCheckParameter.AreaChippingThreshold.Threshold <= 0)
            {
                return true;
            }

            if (_bladeLGKerfCheckParameter.AreaChippingThreshold.Threshold < chippingArea)
            {
                LogService.LogDebugInfo($"LG Kerf检查失败： Chipping面积{chippingArea}高于阈值{_bladeLGKerfCheckParameter.AreaChippingThreshold.Threshold} 重试次数{retryCount}");
                if (!canAlarm)
                {
                    return null;
                }

                if (_bladeLGKerfCheckParameter.AreaChippingThreshold.ErrorAction == ErrerCountermeasure2.Call)
                {
                    string errorCode = $"K{(int)EAlarmType.CheckMaxChippAreaLimit:d4}";
                    string errorTitle = $"{InputData.IsZ1}LG Kerf Chipping面积:{chippingArea:f5}报警!";
                    return this.ShowAlarm(EAlarmType.LGCheckMaxChippAreaLimit, errorTitle, errorCode);
                }
                else if (_bladeLGKerfCheckParameter.AreaChippingThreshold.ErrorAction == ErrerCountermeasure2.Precut)
                {
                    //执行预切割
                    _preCutManager.StartPreCut();
                    return true;
                }
                //Retry
                else
                {
                    return null;
                }
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// 显示报警
        /// </summary>
        /// <param name="alarmType">报警类型</param>
        /// <param name="errorTitle">标题</param>
        /// <param name="errorCode">故障码</param>
        /// <returns>
        /// null : 重试
        /// <br/>
        /// false: 跳过
        /// </returns>
        private bool? ShowAlarm(EAlarmType alarmType, string errorTitle, string errorCode)
        {
            LogService.LogInfoProcess($"ERRSET,{errorCode},{errorTitle}");
            HandleResult ret = AlarmManager.ShowAlarm(alarmType, out long spanTime, errorTitle);
            LogService.LogInfoProcess($"ERR,{spanTime},{errorCode},{errorTitle}");
            LogService.LogInfoProcess($"ERRCLR,{errorCode}");
            if (ret == HandleResult.Manual)
            {
                LogService.LogInfoProcess($"ERRRCV,{Name},Manual");
                _moveToCheckPointAction.Do();
                return false;
            }
            else if (ret == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{Name},Skip");
                return false;
            }
            else if (ret == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{Name},Retry");
                return null;
            }
            else if (ret == HandleResult.Stop)
            {
                throw new ProcessCanceledException((int)alarmType);
            }

            return null;
        }

        /// <summary>
        ///  lg kerf检查
        /// </summary>
        /// <param name="centerOffset">中心补偿值</param>
        private void LGKerfOffsetCheck(double centerOffset)
        {
            if (InputData.IsOnce)
            {
                return;
            }

            var threshold = GetCenterOffsetThreshold();

            if (threshold <= 0)
            {
                return;
            }

            if (InputData.IsStepZ2Kerf)
            {
                if (ParameterManager.Parameter.UserDefine.Item.IsTargetIndependent)
                {
                    InputData.CutLineCmd.TargetOffset = centerOffset;
                }
                else
                {
                    //Z2短切补偿至Z1
                    InputData.Z1CutLineCmd.TargetOffset = centerOffset;
                    //Step模式下在对Z1切割道进行切割位置校正时 当前道对应的Z2同步补偿
                    var processData = SDCManager.Instance.ProcessData;

                    if (processData.CutMethod == CutMethod.Step)
                    {
                        var cutLineCmdItem = SDCManager.Instance.CutHelper.CutCmdData.Find(w => w.Z2Info.Id == InputData.Z1CutLineCmd.Id);

                        cutLineCmdItem.Z2Info.TargetOffset = centerOffset;
                    }
                }
            }
            else
            {
                InputData.CutLineCmd.TargetOffset = centerOffset;
            }

            var paramList = IoC.Get<IParameterManager>() as IParamList;
            var recipes = paramList.GetParameter<Recipes>();
            RecipeItem recipeItem = recipes.Items.Find(x => x.PPID == recipes.CurrentRecipeName);

            string recipeParentPath = "Recipes";

            if (recipeItem != null)
            {
                recipeParentPath = recipeItem.ParentPath;
            }

            string recipePath = System.IO.Path.Combine(recipeParentPath, System.IO.Path.GetFileName(IoC.Get<IRecipeService>().CurApplyRecipePath));

            if (InputData.IsZ1 == MainAxis.Z1)
            {
                LogService.LogInfoProcess($"POSK,{recipePath},{centerOffset:f5}");
            }
            else
            {
                if(InputData.IsStepZ2Kerf)
                {
                    LogService.LogInfoProcess($"POSK,{recipePath},{centerOffset:f5}");
                }
                else
                {
                    LogService.LogInfoProcess($"POS2K,{recipePath},{centerOffset:f5}");
                }
            }
        }
        #endregion

        #region Destruct Function

        #endregion

    }
}
