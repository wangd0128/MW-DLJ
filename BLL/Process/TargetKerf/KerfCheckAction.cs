using MaxwellFramework.Core.Common;
using MwFramework.Device.Motion;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Align;
using MXSDC2023.BLL.Vision;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.Vision;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models;
using System.Windows.Markup.Localizer;
using MwFramework.Controls.ProductCalib.Tools;
using MXSDC2023.BLL.BladeOperator;
using MwFramework.Device.Model;
using System.Diagnostics;
using MwFramework.Device;
using Maxwell.SemiFramework.Models.Common;
using Maxwell.SemiFramework.Data.DirectView;
using Stylet;

namespace MXSDC2023.BLL.Process.TargetKerf
{
    /// <summary>
    /// Kerf检查
    /// </summary>
    public class KerfCheckAction : ActionBase<KerfInput, object>
    {

        #region Fields

        /// <summary>
        /// 视觉
        /// </summary>
        private VisionSetAction _visionSetAction = null;

        /// <summary>
        /// 移动到检测位置
        /// </summary>
        private MoveToTargetPointAction _moveToCheckPointAction = null;

        /// <summary>
        /// 刀片Kerf检查参数
        /// </summary>
        private BladeKerfCheckParameter _bladeKerfCheckParameter = null;

        /// <summary>
        /// 算法对象
        /// </summary>
        private VisionManager _visionManager = null;

        /// <summary>
        /// 全自动聚焦
        /// </summary>
        private AutoFocusAction _autoFocusAction = null;

        /// <summary>
        /// 刀片管理
        /// </summary>
        private BladeManager _bladeManager = null;

        /// <summary>
        /// 识别监控
        /// </summary>
        private Stopwatch _patternStopwatch = new Stopwatch();

        /// <summary>
        /// 预切割管理
        /// </summary>
        private PreCutManager _preCutManager = null;

        /// <summary>
        /// 全自动检查结果
        /// </summary>
        private bool? _isCheckOk = null;

        /// <summary>
        /// 相机抓取图片
        /// </summary>
        private CameraData _cameraData = null;

        /// <summary>
        /// Kerf检查参数字符串
        /// </summary>
        private string _kerfParameterStr = "";

        /// <summary>
        /// Kerf检查结果
        /// </summary>
        private KerfCheckResult _kerfCheckResult = null;

        /// <summary>
        /// Lg Kerf检查
        /// </summary>
        private LgKerfAction _lgKerfAction = null;

        private ProcessTempData _processTempData = null;
        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public override string Name { get; } = "Kerf检查";
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public KerfCheckAction()
        {
            _visionSetAction = new VisionSetAction(false);
            _moveToCheckPointAction = new MoveToTargetPointAction();
            _lgKerfAction = new LgKerfAction();
            _autoFocusAction = new AutoFocusAction();
            _autoFocusAction.SetInput(false);
            _visionManager = IoC.Get<VisionManager>();
            _bladeManager = BladeManager.Instance;
            _preCutManager = PreCutManager.Instance;
            _processTempData = IoC.Get<ProcessTempData>();
        }

        #endregion

        #region Public Function

        #endregion

        #region Private Function

        /// <summary>
        /// 执行前条件检查
        /// </summary>
        /// <returns>
        /// true : 通过
        /// <br/>
        /// false: 不通过
        /// </returns>
        protected override bool Check()
        {
            DeviceManager.StartGarbbing(false, false);
            _cameraData = null;
            _kerfCheckResult = null;
            ResultData = null;
           // CimService.KerfCheckStart(0, 0, 0, 0, 0, 0, 0);
            return true;
        }

        /// <summary>
        /// 运行
        /// </summary>
        protected override void Run()
        {
            try
            {
              
                //额外增加标识当前处于刀痕检测过程中 数据结构合理性需重新考量
                EKerfCheckType kerfCheckType = EKerfCheckType.Z1;

                if (InputData.IsZ1 == MainAxis.Z1)
                {
                    kerfCheckType = EKerfCheckType.Z1;
                }
                else if (InputData.IsZ1 == MainAxis.Z2)
                {
                    if (InputData.IsStepZ2Kerf)
                    {
                        kerfCheckType = EKerfCheckType.Z2ShortCut;
                    }
                    else
                    {
                        kerfCheckType = EKerfCheckType.Z2;
                    }
                }

                _processTempData.OnKerfCheckStepEvent.Set(kerfCheckType);

                //Once Or TwiceOnce 使用Z1参数。报警报Z2
                _bladeKerfCheckParameter = Parameter.KerfCheckItem.GetKerfCheckParameter(InputData.IsOnce ? MainAxis.Z1 : InputData.IsZ1);
                var multiPointParameter = Parameter.KerfCheckItem.GetMultiPointParameter()[ProcessTempData.CurrentChannel];
                if (InputData.IsStepZ2Kerf)
                {
                    _visionSetAction.SetInput(new VisionSetActionInput()
                    {
                        LowOrHighCam = false,
                        Exposure = Parameter.KerfCheckItem.Exposure_Z2 == 0 ? Parameter.KerfCheckItem.Exposure : Parameter.KerfCheckItem.Exposure_Z2,
                        Gain = Parameter.KerfCheckItem.Gain_Z2 == 0 ? Parameter.KerfCheckItem.Gain : Parameter.KerfCheckItem.Gain_Z2,
                        DirLight = Parameter.KerfCheckItem.DirLight_Z2,
                        OblLightX = Parameter.KerfCheckItem.OblLight_Z2,
                        OblLightY = Parameter.KerfCheckItem.OblLightY_Z2,
                    });
                }
                else {
                    _visionSetAction.SetInput(new VisionSetActionInput()
                    {
                        LowOrHighCam = false,
                        Exposure = Parameter.KerfCheckItem.Exposure,
                        Gain = Parameter.KerfCheckItem.Gain,
                        DirLight = Parameter.KerfCheckItem.DirLight,
                        OblLightX = Parameter.KerfCheckItem.OblLight,
                        OblLightY = Parameter.KerfCheckItem.OblLightY,
                    });

                }

                SDCManager.Instance.CimService.KerfCheckStart(0, 0, 0, 0, 0, 0, 0);
                _moveToCheckPointAction.SetInput(new MoveTargetData(InputData.CutlineData, false, InputData.IsStepZ2Kerf, InputData.MiddleX));
                _visionSetAction.DoAsync();
                _moveToCheckPointAction.Do();
                _visionSetAction.WaitAsyncFinish();

                DeviceManager.PLCControler.CameraBlow(Parameter.KerfCheckItem.AirBlowTime);

                if (Parameter.KerfCheckItem.IsAutoFocus)
                {
                    _autoFocusAction.Do();
                }

                //镭痕检查
                double? lgScore = null, lgCenterOffset = null;

                string detectionName = kerfCheckType == EKerfCheckType.Z1 ? "Z1" : (kerfCheckType == EKerfCheckType.Z2ShortCut ? "Z2短切" : "Z2");

                //根据当前传入切割指令的数据状态判断是否需要进行镭痕检测/切痕检测
                bool isNeedSkipLGCheck = false;

                if (kerfCheckType == EKerfCheckType.Z2ShortCut)
                {
                    isNeedSkipLGCheck = InputData.NextCutlineCmd.IsTargetManualAdjust;
                }
                else
                {
                    isNeedSkipLGCheck = InputData.CutLineCmd.IsTargetManualAdjust;
                }

                if (Parameter.LGKerfCheckItem.EnableLGKerf && !InputData.IsOnce && !isNeedSkipLGCheck
                    && Parameter.KerfCheckItem.KerfCheckMode != KerfCheckMode.Target && Parameter.KerfCheckItem.KerfCheckMode != KerfCheckMode.Operator)
                {
                    LogService.LogShowString($"{detectionName} 镭痕检测进行中...");

                    //Once不检查镭痕
                    _lgKerfAction.SetInput(InputData);
                    _lgKerfAction.Do();

                    LogService.LogShowString($"{detectionName} 镭痕检测完成");

                    var res = _lgKerfAction.GetOutput();
                    if (res.Item1 != null)
                    {
                        lgCenterOffset = res.Item1.Center;
                    }

                    lgCenterOffset = res.Item2;
                    _visionSetAction.DoAsync();
                    _moveToCheckPointAction.Do();
                    _visionSetAction.WaitAsyncFinish();
                }              

                if (InputData.CutLineCmd.IsKerfManualAdjust)
                {
                    return;
                }
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                LogService.LogShowString($"{detectionName} Kerf检测进行中...");

                int count = Math.Max(multiPointParameter.Item1, 1);

                for (int i = 0; i < count; i++)
                {
                    count = Math.Max(multiPointParameter.Item1, 1);

                    if (i > 0)
                    {
                        _moveToCheckPointAction.SetInput(new MoveTargetData(InputData.CutlineData, false, InputData.IsStepZ2Kerf, InputData.MiddleX, multiPointParameter.Item2 * i));
                        _moveToCheckPointAction.Do();
                    }

                    if (Parameter.KerfCheckItem.KerfCheckMode == KerfCheckMode.Operator)
                    {
                        IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
                        _isCheckOk = null;
                        ManualPattern();
                    }
                    else
                    {
                        _isCheckOk = false;

                        _kerfCheckResult = Pattern(lgScore, lgCenterOffset, out bool isManualSkip);

                        if (isManualSkip)
                        {
                            break;
                        }
                    }
                }

                if (_kerfCheckResult != null)
                {
                    SDCManager.Instance.CimService.KerfCheckEnd(_kerfCheckResult.Center,
                        _kerfCheckResult.ChippMaxArea,
                        _kerfCheckResult.ChippSizeHeight,
                        _kerfCheckResult.CenterChippMaxDistance,
                        _kerfCheckResult.MaxWidthWithChipp,
                        1,
                        _kerfCheckResult.MinWidthWithoutChipp);
                }
                else
                {
                    SDCManager.Instance.CimService.KerfCheckEnd(0, 0, 0, 0, 0, 0, 0);
                }

                LogService.LogShowString($"{detectionName} Kerf检测完成");
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
                _processTempData.OnKerfCheckStepEvent.Reset();
            }
        }

        protected override void Finish()
        {
            _patternStopwatch.Stop(); 
            //if(_kerfCheckResult is null)
            //{
            //    CimService.KerfCheckEnd(0, 0, 0, 0, 0, 0, 0);
            //}
            //else
            //{
            //    CimService.KerfCheckEnd(_kerfCheckResult.Center, _kerfCheckResult.ChippMaxArea, _kerfCheckResult.ChippSizeHeight,
            //        _kerfCheckResult.CenterChippMaxDistance, _kerfCheckResult.MaxWidthWithChipp, 1, _kerfCheckResult.MinWidthWithoutChipp);
            //}

            //尝试释放图片资源
            try
            {
                _cameraData?.Dispose();
            }
            catch (Exception)
            {

            }

            if (_isCheckOk.HasValue && _cameraData != null)
            {
                _visionManager.GetCamScale(DeviceManager.Camera_Hight.Id, out double xscale, out double yscale);
                if (!_isCheckOk.Value)
                {
                    if (_kerfCheckResult == null)
                    {
                        LogService.LogInfoProcess($"KC{(int)InputData.IsZ1 + 1},{_patternStopwatch.ElapsedMilliseconds},NG {ProcessTempData.CurrentChannel}:Line={InputData.CutlineData.Id},{(double.IsNaN(_cameraData.Width * xscale) ? 0 : Math.Abs(_cameraData.Width * xscale)):f5},0,0,0,0,0,{_bladeKerfCheckParameter.ScoreThreshold.Threshold},{_kerfCheckResult?.Score}");
                    }
                    else
                    {
                        var alignParameter = Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(r => r.CurrentCH == ProcessTempData.CurrentChannel);
                        double targetOffset = alignParameter.YOffsetToStreetCenter - InputData.TargetOffsetY;

                        LogService.LogInfoProcess($"KC{(int)InputData.IsZ1 + 1},{_patternStopwatch.ElapsedMilliseconds},NG {ProcessTempData.CurrentChannel}:Line={InputData.CutlineData.Id},{(double.IsNaN(_cameraData.Width * xscale) ? 0 : Math.Abs(_cameraData.Width * xscale)):f5}," +
                            $"{_kerfCheckResult?.MinWidthWithoutChipp:f5},{_kerfCheckResult?.Center:f5},{_kerfCheckResult?.ChippSizeHeight:f5},{_kerfCheckResult?.CenterChippMaxDistance:f5},{targetOffset:F5},{_bladeKerfCheckParameter.ScoreThreshold.Threshold},{_kerfCheckResult?.Score}");
                    }
                }
                else
                {
                    var alignParameter = Parameter.AlignInfoItem.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(r => r.CurrentCH == ProcessTempData.CurrentChannel);
                    double targetOffset = alignParameter.YOffsetToStreetCenter - InputData.TargetOffsetY;

                    LogService.LogInfoProcess($"KC{(int)InputData.IsZ1 + 1},{_patternStopwatch.ElapsedMilliseconds},OK {ProcessTempData.CurrentChannel}:Line={InputData.CutlineData.Id},{Math.Abs(_cameraData.Width * xscale):f5}," +
                           $"{_kerfCheckResult?.MinWidthWithoutChipp:f5},{_kerfCheckResult?.Center:f5},{_kerfCheckResult?.ChippSizeHeight:f5},{_kerfCheckResult?.CenterChippMaxDistance:f5},{targetOffset:F5},{_bladeKerfCheckParameter.ScoreThreshold.Threshold},{_kerfCheckResult?.Score}");
                }
            }

            _cameraData = null;
        }

        /// <summary>
        /// Kerf手动处理
        /// </summary>
        private void ManualPattern()
        {
            //跳转到暂停页面
            HandleResult ret = AlarmManager.ShowAlarm(EAlarmType.KerfManualOperation, out long spanTime, string.Empty, false);

            if (ret == HandleResult.Stop)
            {
                LogService.LogInfoProcess($"ERRRCV,{Name},Stop", "ERRRCV");
                throw new ProcessCanceledException((int)EAlarmType.KerfManualOperation);
            }

            CheckCancel();

            ////回到主界面后重新开启相机连续采集
            SDCManager.Instance.RefreshCamera(false, false);
            return;
        }

        /// <summary>
        /// Kerf视觉检查 firstAlarmRetry作为首次报警重试次数复位的判断标识
        /// </summary>
        /// <param name="lgScore">镭痕识别得分</param>
        /// <param name="lgCenter">镭痕中心偏移</param>
        /// <param name="isManaulSkip">当人为干预后，不再需要进行多点检测</param>
        /// <returns>检查结果</returns>
        private KerfCheckResult Pattern(double? lgScore, double? lgCenter, out bool isManaulSkip)
        {
            int retryTime = 0;
            int autoRetryCount = 0;
            double start = InputData.CutlineData.CutStartX - Parameter.OffsetParameter.BladeToCameraOffsetX1;
            double end = InputData.CutlineData.CutEndX - Parameter.OffsetParameter.BladeToCameraOffsetX1;
            double dir = 1, step = 0;
            bool isOk = false, cameraImgIsNull = false, firstCheck = true, firstAlarmRetry = true;
            KerfCheckResult result = null;
            isManaulSkip = false;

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

            double bladeThickness = 0;
            if (InputData.IsZ1 == MainAxis.Z1)
            {
                bladeThickness = _bladeManager.Z1BladeInfoItem.BladeThickness;
            }
            else
            {
                bladeThickness = _bladeManager.Z2BladeInfoItem.BladeThickness;
            }

            while (true)
            {
                _patternStopwatch.Restart();
                result = null;

                //切割暂停 切割取消刀痕检测过程中不再允许暂停退出
                //CheckPause();
                //CheckCancel();

                if (InputData.IsStepZ2Kerf)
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
                        step = ProcessTempData.KerfCheckTempData.Z2KerfRetryStep;
                        retryTime = Parameter.KerfCheckItem.RetryTimes_Z2;
                    }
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
                        cameraImgIsNull = true;
                        continue;
                    }
                    else if (ret == HandleResult.Stop)
                    {
                        throw new ProcessCanceledException((int)EAlarmType.SnapImageError);
                    }
                }

                SDCManager.Instance.PatterReultNotify(_cameraData, null, ImageCheckType.KerfCheck, InputData.IsZ1);

                //保存图片
                if (Parameter.EquipmentParameter.AlignOtherItem.IsKerfCheckSaveImage)
                {
                    string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                    string directory = "D:\\KefCheckImage\\" + dateTime;
                    _cameraData.SaveResultImage(null, directory, InputData.CutlineData.Id);
                }
                var sensitivity = InputData.IsZ1 == MainAxis.Z1 ? Parameter.KerfCheckItem.Z1Sensitivity : Parameter.KerfCheckItem.Z2Sensitivity;
                isOk = _visionManager.KerCheck_ReturnImg(_cameraData, DeviceManager.Camera_Hight.Id, InputData.IsZ1, currentPoint.X, currentPoint
                    .Y, _bladeKerfCheckParameter, Parameter.KerfCheckItem.Yoffset, sensitivity, bladeThickness, InputData.TargetOffsetY,
                    InputData.TargetOffsetX, InputData.TargetScore, lgScore, lgCenter, out result, out CameraData outImg);

                //在移动位置前获取一张图片作为缩略图使用
                string thumbnailDateTime = DateTime.Now.ToString("yyyy-MM-dd");
                string thumbnailDirectory = "D:\\KerfLogImage\\" + thumbnailDateTime;

                string thumbnailPath = String.Empty;

                if (isOk)
                {
                    outImg.SaveThumbnail(thumbnailDirectory, 8, out thumbnailPath);
                }
                else
                {
                    _cameraData.SaveThumbnail(thumbnailDirectory, 8, out thumbnailPath);
                }

                _processTempData.SetKerfPath(InputData.IsZ1 == MainAxis.Z1, thumbnailPath);

                SDCManager.Instance.PatterReultNotify(outImg, null, ImageCheckType.KerfCheck, InputData.IsZ1);
                _patternStopwatch.Stop();

                //识别失败
                if (!isOk || result is null)
                {
                    if (Parameter.EquipmentParameter.AlignOtherItem.IsPatternErrorSaveImage)
                    {
                        string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                        string directory = "D:\\KefCheckErrorImage\\" + dateTime;
                        if (outImg != null)
                        {
                            outImg.SaveResultImage(null, directory, InputData.CutlineData.Id);
                        }
                        else
                        {
                            _cameraData.SaveResultImage(null, directory, InputData.CutlineData.Id);
                        }
                    }

                    if (autoRetryCount < retryTime)
                    {
                        continue;
                    }

                    EAlarmType alarmType = EAlarmType.KerfCheckFail;

                    if (InputData.IsZ1 == MainAxis.Z1)
                    {
                        alarmType = EAlarmType.KerfCheckFail;
                    }
                    else
                    {
                        alarmType = InputData.IsStepZ2Kerf ? EAlarmType.Z2ShortCutKerfCheckFail : EAlarmType.Z2KerfCheckFail;
                    }

                    string errorCode = $"K{(int)alarmType:d4}";
                    LogService.LogInfoProcess($"ERRSET,{errorCode},{InputData.IsZ1}切痕识别失败", "ERRSET");
                    HandleResult ret = AlarmManager.ShowAlarm(alarmType, out long spanTime, $"{InputData.IsZ1}切痕识别失败");
                    LogService.LogInfoProcess($"ERR,{spanTime},{errorCode},{InputData.IsZ1}切痕识别失败", "ERR");
                    LogService.LogInfoProcess($"ERRCLR,{errorCode}", "ERRCLR");
                    if (ret == HandleResult.Manual)
                    {
                        //手动处理完成后自动移动回检测位置
                        _moveToCheckPointAction.Do();
                        isManaulSkip = true;
                        LogService.LogInfoProcess($"ERRRCV,{Name},Manual", "ERRRCV");
                        break;
                    }
                    else if (ret == HandleResult.Skip)
                    {
                        isManaulSkip = true;
                        LogService.LogInfoProcess($"ERRRCV,{Name},Skip", "ERRRCV");
                        break;
                    }
                    else if (ret == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Retry", "ERRRCV");
                        autoRetryCount = 0;
                        DeviceManager.PLCControler.CameraBlow(Parameter.KerfCheckItem.AirBlowTime);
                        continue;
                    }
                    else if (ret == HandleResult.Stop)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Cancel", "ERRRCV");
                        throw new ProcessCanceledException((int)alarmType);
                    }
                }
                else
                {
                    // kerf参数字符串，用于存储到本地
                    _kerfParameterStr = $"{_bladeKerfCheckParameter.InsideArea},{_bladeKerfCheckParameter.OutsideArea},{Parameter.KerfCheckItem.GrayThreshold},{bladeThickness}";
                    LogService.LogDebugInfo($"_kerfParameterStr : {_kerfParameterStr}");
                    //TwiceOnce/Once模式下的once检测只进行检测不进行补偿
                    if (!InputData.IsOnce)
                    {
                        var centerCheckRes = CenterOffsetCheck(result.Center, autoRetryCount, autoRetryCount >= retryTime);
                        if (!centerCheckRes.HasValue)
                        {
                            if (autoRetryCount >= retryTime && firstAlarmRetry)
                            {
                                firstAlarmRetry = false;
                                autoRetryCount = 0;
                            }

                            continue;
                        }
                        else if (!centerCheckRes.Value)
                        {
                            isManaulSkip = true;

                            break;
                        }
                    }
                    LogService.LogDebugInfo($"ScoreCheck");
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
                        isManaulSkip = true;

                        break;
                    }
                    LogService.LogDebugInfo($"MaxWidthWithoutChippingCheck");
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
                        isManaulSkip = true;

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
                        isManaulSkip = true;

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
                        isManaulSkip = true;

                        break;
                    }

                    if (!InputData.IsOnce)
                    {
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
                            isManaulSkip = true;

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
                            isManaulSkip = true;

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
                            isManaulSkip = true;

                            break;
                        }

                        SetKerfOffset(result.Center);
                    }

                    _isCheckOk = true;
                    break;
                }
            }

            return result;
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
        private bool? CenterOffsetCheck(double centerOffset,int retryCount,bool canAlarm)
        {
            if (_bladeKerfCheckParameter.CenterErrorThreshold <= 0)
            {
                return true;
            }

            if (Math.Abs(centerOffset) > _bladeKerfCheckParameter.CenterErrorThreshold)
            {
                LogService.LogDebugInfo($"切割道: {InputData.CutlineData.Id}  中心偏差: {centerOffset:f5} mm 超过设定值：{_bladeKerfCheckParameter.CenterErrorThreshold:f5} mm 重试次数{retryCount}");
                
                if (!canAlarm)
                {
                    return null;
                }

                EAlarmType alarmType = EAlarmType.CenterOffsetLimit;

                if (InputData.IsZ1 == MainAxis.Z1)
                {
                    alarmType = EAlarmType.CenterOffsetLimit;
                }
                else
                {
                    alarmType = InputData.IsStepZ2Kerf ? EAlarmType.Z2ShortCutCenterOffsetLimit : EAlarmType.Z2CenterOffsetLimit;
                }

                string errorCode = $"K{(int)alarmType:d4}";
                string errorTitle = $"{InputData.IsZ1}切痕中心偏移:{centerOffset:f5}报警!";
                return ShowAlarm(alarmType, errorTitle, errorCode);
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
        private bool? ScoreCheck(double score,int retryCount, bool canAlarm)
        {
            if (_bladeKerfCheckParameter.ScoreThreshold.Threshold <= 0) return true;
            if (_bladeKerfCheckParameter.ScoreThreshold.Threshold > score)
            {
                LogService.LogDebugInfo($"Kerf检查失败：得分{score}低于阈值{_bladeKerfCheckParameter.ScoreThreshold.Threshold} 重试次数{retryCount}");

                if (!canAlarm)
                {
                    return null;
                }


                EAlarmType alarmType = EAlarmType.CheckKerfScoreFail;

                if (InputData.IsZ1 == MainAxis.Z1)
                {
                    alarmType = EAlarmType.CheckKerfScoreFail;
                }
                else
                {
                    alarmType = InputData.IsStepZ2Kerf ? EAlarmType.Z2ShortCutCheckKerfScoreFail : EAlarmType.Z2CheckKerfScoreFail;
                }

                if (_bladeKerfCheckParameter.ScoreThreshold.ErrorAction == ErrerCountermeasure1.Call)
                {
                    string errorCode = $"K{(int)alarmType:d4}";
                    string errorTitle = $"{InputData.IsZ1}Kerf检测得分:{score:f5}报警!低于阈值{_bladeKerfCheckParameter.ScoreThreshold.Threshold}";
                    return this.ShowAlarm(alarmType, errorTitle, errorCode);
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
            if (_bladeKerfCheckParameter.MaxWidthThreshold.Threshold <= 0)
            {
                return true;
            }

            if (_bladeKerfCheckParameter.MaxWidthThreshold.Threshold < widthWithoutChipping)
            {
                LogService.LogDebugInfo($"Kerf检查失败：无崩边最大宽度{widthWithoutChipping}高于阈值{_bladeKerfCheckParameter.MaxWidthThreshold.Threshold} 重试次数{retryCount}");

                if (!canAlarm)
                {
                    return null;
                }

                EAlarmType alarmType = EAlarmType.MaxKerfWidthWithoutChippingLimit;

                if (InputData.IsZ1 == MainAxis.Z1)
                {
                    alarmType = EAlarmType.MaxKerfWidthWithoutChippingLimit;
                }
                else
                {
                    alarmType = InputData.IsStepZ2Kerf ? EAlarmType.Z2ShortCutMaxKerfWidthWithoutChippingLimit : EAlarmType.Z2MaxKerfWidthWithoutChippingLimit;
                }

                if (_bladeKerfCheckParameter.MaxWidthThreshold.ErrorAction == ErrerCountermeasure2.Call)
                {
                    string errorCode = $"K{(int)alarmType:d4}";
                    string errorTitle = $"{InputData.IsZ1}Kerf无崩边最大宽度:{widthWithoutChipping:f5}报警!高于阈值{_bladeKerfCheckParameter.MaxWidthThreshold.Threshold}";
                    return this.ShowAlarm(alarmType, errorTitle, errorCode);
                }
                else if (_bladeKerfCheckParameter.MaxWidthThreshold.ErrorAction == ErrerCountermeasure2.Precut)
                {
                    //执行预切割
                    _preCutManager.StartPreCut();
                    return true;
                }
                //Retry
                else
                {
                    //重试超过重试次数
                    if (canAlarm)
                    {
                        string errorCode = $"K{(int)alarmType:d4}";
                        string errorTitle = $"{InputData.IsZ1}Kerf无崩边最大宽度:{widthWithoutChipping:f5}报警!高于阈值{_bladeKerfCheckParameter.MaxWidthThreshold.Threshold}";
                        return this.ShowAlarm(alarmType, errorTitle, errorCode);
                    }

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
            if (_bladeKerfCheckParameter.MinWidthThreshold.Threshold <= 0) return true;
            if (_bladeKerfCheckParameter.MinWidthThreshold.Threshold > widthWithoutChipping)
            {
                LogService.LogDebugInfo($"Kerf检查失败：无崩边最小宽度{widthWithoutChipping}低于阈值{_bladeKerfCheckParameter.MinWidthThreshold.Threshold} 重试次数{retryCount}");
                if (!canAlarm) return null;

                EAlarmType alarmType = EAlarmType.MinKerfWidthWithoutChippingLimit;

                if (InputData.IsZ1 == MainAxis.Z1)
                {
                    alarmType = EAlarmType.MinKerfWidthWithoutChippingLimit;
                }
                else
                {
                    alarmType = InputData.IsStepZ2Kerf ? EAlarmType.Z2ShortCutMinKerfWidthWithoutChippingLimit : EAlarmType.Z2MinKerfWidthWithoutChippingLimit;
                }

                if (_bladeKerfCheckParameter.MinWidthThreshold.ErrorAction == ErrerCountermeasure2.Call)
                {
                    string errorCode = $"K{(int)alarmType:d4}";
                    string errorTitle = $"{InputData.IsZ1}Kerf无崩边最小宽度:{widthWithoutChipping:f5}报警!低于阈值{_bladeKerfCheckParameter.MinWidthThreshold.Threshold}";
                    return this.ShowAlarm(alarmType, errorTitle, errorCode);
                }
                else if (_bladeKerfCheckParameter.MinWidthThreshold.ErrorAction == ErrerCountermeasure2.Precut)
                {
                    //执行预切割
                    _preCutManager.StartPreCut();
                    return true;
                }
                else
                {
                    //Retry
                    //重试超过重试次数
                    if (canAlarm)
                    {
                        string errorCode = $"K{(int)alarmType:d4}";
                        string errorTitle = $"{InputData.IsZ1}Kerf无崩边最小宽度:{widthWithoutChipping:f5}报警!低于阈值{_bladeKerfCheckParameter.MinWidthThreshold.Threshold}";
                        return this.ShowAlarm(alarmType, errorTitle, errorCode);
                    }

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
        /// <param name="widthWithChipping">含崩边最大宽度</param>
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
            if (_bladeKerfCheckParameter.WidthChippingThreshold.Threshold <= 0)
            {
                return true;
            }

            if (_bladeKerfCheckParameter.WidthChippingThreshold.Threshold < widthWithChipping)
            {
                LogService.LogDebugInfo($"Kerf检查失败：含崩边最大宽度{widthWithChipping}高于阈值{_bladeKerfCheckParameter.WidthChippingThreshold.Threshold} 重试次数{retryCount}");
                if (!canAlarm)
                {
                    return null;
                }

                EAlarmType alarmType = EAlarmType.MaxKerfWidthWithChippingLimit;

                if (InputData.IsZ1 == MainAxis.Z1)
                {
                    alarmType = EAlarmType.MaxKerfWidthWithChippingLimit;
                }
                else
                {
                    alarmType = InputData.IsStepZ2Kerf ? EAlarmType.Z2ShortCutMaxKerfWidthWithChippingLimit : EAlarmType.Z2MaxKerfWidthWithChippingLimit;
                }

                if (_bladeKerfCheckParameter.WidthChippingThreshold.ErrorAction == ErrerCountermeasure2.Call)
                {
                    string errorCode = $"K{(int)alarmType:d4}";
                    string errorTitle = $"{InputData.IsZ1}Kerf含崩边最大宽度:{widthWithChipping:f5}报警!高于阈值{_bladeKerfCheckParameter.WidthChippingThreshold.Threshold}";
                    return this.ShowAlarm(alarmType, errorTitle, errorCode);
                }
                else if (_bladeKerfCheckParameter.WidthChippingThreshold.ErrorAction == ErrerCountermeasure2.Precut)
                {
                    //执行预切割
                    _preCutManager.StartPreCut();
                    return true;
                }
                else
                {
                    //Retry
                    //重试超过重试次数
                    if (canAlarm)
                    {
                        string errorCode = $"K{(int)alarmType:d4}";
                        string errorTitle = $"{InputData.IsZ1}Kerf含崩边最大宽度:{widthWithChipping:f5}报警!高于阈值{_bladeKerfCheckParameter.WidthChippingThreshold.Threshold}";
                        return this.ShowAlarm(alarmType, errorTitle, errorCode);
                    }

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
            if (_bladeKerfCheckParameter.CenterChippingThreshold.Threshold <= 0)
            {
                return true;
            }

            if (_bladeKerfCheckParameter.CenterChippingThreshold.Threshold < centerChippingDistance)
            {
                LogService.LogDebugInfo($"Kerf检查失败： 切痕中心到chipp的宽度{centerChippingDistance}高于阈值{_bladeKerfCheckParameter.CenterChippingThreshold.Threshold} 重试次数{retryCount}");
                
                if (!canAlarm)
                {
                    return null;
                }

                EAlarmType alarmType = EAlarmType.MaxKerfCenterChippDistanceLimit;

                if (InputData.IsZ1 == MainAxis.Z1)
                {
                    alarmType = EAlarmType.MaxKerfCenterChippDistanceLimit;
                }
                else
                {
                    alarmType = InputData.IsStepZ2Kerf ? EAlarmType.Z2ShortCutMaxKerfCenterChippDistanceLimit : EAlarmType.Z2MaxKerfCenterChippDistanceLimit;
                }

                if (_bladeKerfCheckParameter.CenterChippingThreshold.ErrorAction == ErrerCountermeasure2.Call)
                {
                    string errorCode = $"K{(int)alarmType:d4}";
                    string errorTitle = $"{InputData.IsZ1}中心线Chipping的宽度:{centerChippingDistance:f5}报警!高于阈值{_bladeKerfCheckParameter.CenterChippingThreshold.Threshold}";
                    return this.ShowAlarm(alarmType, errorTitle, errorCode);
                }
                else if (_bladeKerfCheckParameter.CenterChippingThreshold.ErrorAction == ErrerCountermeasure2.Precut)
                {
                    //执行预切割
                    _preCutManager.StartPreCut();
                    return true;
                }
                else
                {
                    //Retry
                    //重试超过重试次数
                    if (canAlarm)
                    {
                        string errorCode = $"K{(int)alarmType:d4}";
                        string errorTitle = $"{InputData.IsZ1}中心线Chipping的宽度:{centerChippingDistance:f5}报警!高于阈值{_bladeKerfCheckParameter.CenterChippingThreshold.Threshold}";
                        return this.ShowAlarm(alarmType, errorTitle, errorCode);
                    }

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
            if (_bladeKerfCheckParameter.SizeChippingThreshold.Threshold <= 0)
            {
                return true;
            }

            if (_bladeKerfCheckParameter.SizeChippingThreshold.Threshold < chippingSizeHeight)
            {
                LogService.LogDebugInfo($"Kerf检查失败： Chipping尺寸{chippingSizeHeight}高于阈值{_bladeKerfCheckParameter.SizeChippingThreshold.Threshold} 重试次数{retryCount}");
                if (!canAlarm)
                {
                    return null;
                }

                EAlarmType alarmType = EAlarmType.MaxChippSizeLimit;

                if (InputData.IsZ1 == MainAxis.Z1)
                {
                    alarmType = EAlarmType.MaxChippSizeLimit;
                }
                else
                {
                    alarmType = InputData.IsStepZ2Kerf ? EAlarmType.Z2ShortCutMaxChippSizeLimit : EAlarmType.Z2MaxChippSizeLimit;
                }

                if (_bladeKerfCheckParameter.SizeChippingThreshold.ErrorAction == ErrerCountermeasure2.Call)
                {
                    string errorCode = $"K{(int)alarmType:d4}";
                    string errorTitle = $"{InputData.IsZ1}Chipping尺寸:{chippingSizeHeight:f5}报警!高于阈值{_bladeKerfCheckParameter.SizeChippingThreshold.Threshold}";
                    return this.ShowAlarm(alarmType, errorTitle, errorCode);
                }
                else if (_bladeKerfCheckParameter.SizeChippingThreshold.ErrorAction == ErrerCountermeasure2.Precut)
                {
                    //执行预切割
                    _preCutManager.StartPreCut();
                    return true;
                }
                else
                {
                    //Retry
                    //重试超过重试次数
                    if (canAlarm)
                    {
                        string errorCode = $"K{(int)alarmType:d4}";
                        string errorTitle = $"{InputData.IsZ1}Chipping尺寸:{chippingSizeHeight:f5}报警!高于阈值{_bladeKerfCheckParameter.SizeChippingThreshold.Threshold}";
                        return this.ShowAlarm(alarmType, errorTitle, errorCode);
                    }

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
            if (_bladeKerfCheckParameter.AreaChippingThreshold.Threshold <= 0)
            {
                return true;
            }

            if (_bladeKerfCheckParameter.AreaChippingThreshold.Threshold < chippingArea)
            {
                LogService.LogDebugInfo($"Kerf检查失败： Chipping面积{chippingArea}高于阈值{_bladeKerfCheckParameter.AreaChippingThreshold.Threshold} 重试次数{retryCount}");
                if (!canAlarm)
                {
                    return null;
                }

                EAlarmType alarmType = EAlarmType.CheckMaxChippAreaLimit;

                if (InputData.IsZ1 == MainAxis.Z1)
                {
                    alarmType = EAlarmType.CheckMaxChippAreaLimit;
                }
                else
                {
                    alarmType = InputData.IsStepZ2Kerf ? EAlarmType.Z2ShortCutCheckMaxChippAreaLimit : EAlarmType.CheckMaxChippAreaLimit;
                }

                if (_bladeKerfCheckParameter.AreaChippingThreshold.ErrorAction == ErrerCountermeasure2.Call)
                {
                    string errorCode = $"K{(int)alarmType:d4}";
                    string errorTitle = $"{InputData.IsZ1}Chipping面积:{chippingArea:f5}报警!高于阈值{_bladeKerfCheckParameter.AreaChippingThreshold.Threshold}";
                    return this.ShowAlarm(alarmType, errorTitle, errorCode);
                }
                else if (_bladeKerfCheckParameter.AreaChippingThreshold.ErrorAction == ErrerCountermeasure2.Precut)
                {
                    //执行预切割
                    _preCutManager.StartPreCut();
                    return true;
                }
                //Retry
                else
                {
                    //重试超过重试次数
                    if (canAlarm)
                    {
                        string errorCode = $"K{(int)alarmType:d4}";
                        string errorTitle = $"{InputData.IsZ1}Chipping面积:{chippingArea:f5}报警!高于阈值{_bladeKerfCheckParameter.AreaChippingThreshold.Threshold}";
                        return this.ShowAlarm(alarmType, errorTitle, errorCode);
                    }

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
        /// true : pass
        /// <br/>
        /// false: break
        /// <br/>
        /// null: continue
        /// </returns>
        private bool? ShowAlarm(EAlarmType alarmType,string errorTitle,string errorCode)
        {
            LogService.LogInfoProcess($"ERRSET,{errorCode},{errorTitle}", "ERRSET");
            SaveKerfAlarmData(alarmType, errorTitle);
            HandleResult ret = AlarmManager.ShowAlarm(alarmType, out long spanTime, errorTitle);
            LogService.LogInfoProcess($"ERR,{spanTime},{errorCode},{errorTitle}", "ERR");
            LogService.LogInfoProcess($"ERRCLR,{errorCode}", "ERRCLR");
            if (ret == HandleResult.Manual)
            {
                LogService.LogInfoProcess($"ERRRCV,{Name},Manual", "ERRRCV");
                _moveToCheckPointAction.Do();
                return false;
            }
            else if (ret == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{Name},Skip", "ERRRCV");
                return false;
            }
            else if (ret == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{Name},Retry", "ERRRCV");
                return null;
            }
            else if (ret == HandleResult.Stop)
            {
                LogService.LogInfoProcess($"ERRRCV,{Name},Stop", "ERRRCV");
                throw new ProcessCanceledException((int)alarmType);
            }

            return null;
        }

        /// <summary>
        /// 保存Kerf报警数据
        /// </summary>
        /// <param name="alarmType">报警类型</param>
        /// <param name="errorMes">报警消息</param>
        public void SaveKerfAlarmData(EAlarmType alarmType, string errorMes)
        {
            var des = AttributeHelper.GetAttributeFromObj<System.ComponentModel.DescriptionAttribute>(alarmType);
            if (des == null) return;
            try
            {
                if (_cameraData != null && _cameraData.BufferData != null)
                {
                    string dateTime = DateTime.Now.ToString("yyyy-MM-dd");
                    string directory = $"D:\\KefCheckErrorImage\\{des.Description}\\{dateTime}";
                    string fileName = $"{DateTime.Now:HHmmssfff}";
                    if (!System.IO.Directory.Exists(directory)) System.IO.Directory.CreateDirectory(directory);
                    _cameraData.SaveImage($"{directory}\\{fileName}.bmp");
                    System.IO.File.AppendAllText($"{directory}\\{fileName}.txt", $"{errorMes},[{_kerfParameterStr}]");
                }
                else
                {
                    LogService.LogDebugInfo($"保存Kerf报警数据 图像为空");
                }
            }
            catch (Exception ex)
            {
                LogService.LogDebugInfo($"保存Kerf报警数据异常:{ex.Message}");
            }
        }

        /// <summary>
        /// 设定Kerf偏移补偿量
        /// </summary>
        /// <param name="centerOffset">中心偏移量</param>
        private void SetKerfOffset(double centerOffset)
        {
            if (_bladeKerfCheckParameter.KerfAutoAdjustThreshold < 0 || _bladeKerfCheckParameter.CenterErrorThreshold < 0)
            {
                return;
            }

            var centerOffsetAbs = Math.Abs(centerOffset);

            //介于自动调整阈值与报警阈值之间的偏移才进行补偿
            if (centerOffsetAbs >= _bladeKerfCheckParameter.KerfAutoAdjustThreshold && centerOffsetAbs <= _bladeKerfCheckParameter.CenterErrorThreshold)
            {
                if (InputData.IsZ1 == MainAxis.Z1)
                {
                    InputData.CutLineCmd.KerfOffset = -centerOffset;
                    //LogService.LogInfoProcess($"HA1K,{Parameter.OffsetParameter.BladeToCameraOffsetY1:f5},{Parameter.OffsetParameter.BladeToCameraOffsetY1 + InputData.CutLineCmd.KerfOffset:f5}", "HA1K");
                }
                else if (InputData.IsZ1 == MainAxis.Z2)
                {
                    InputData.CutLineCmd.KerfOffset = centerOffset;
                    //LogService.LogInfoProcess($"HA2K,{Parameter.OffsetParameter.BladeToCameraOffsetY2:f5},{Parameter.OffsetParameter.BladeToCameraOffsetY2 + InputData.CutLineCmd.KerfOffset:f5}", "HA2K");
                }
            }
        }

        #endregion

        #region Destruct Function

        #endregion

    }

    /// <summary>
    /// Kerf检测输入参数
    /// </summary>
    public class KerfInput
    {
        /// <summary>
        /// Z1OrZ2 Kerf
        /// </summary>
        public MainAxis IsZ1 { get; set; } = MainAxis.Z1;
        /// <summary>
        /// 切割位置参数
        /// </summary>
        public CutLineItem CutlineData { get; private set; }

        /// <summary>
        /// Target检测偏移X
        /// </summary>
        public double TargetOffsetX { get; private set; }
        /// <summary>
        /// Target检测偏移Y
        /// </summary>
        public double TargetOffsetY { get; private set; }

        /// <summary>
        /// Target检测得分
        /// </summary>
        public double TargetScore { get; private set; }

        /// <summary>
        /// 是否是Step Z2短切kerf检测
        /// </summary>
        public bool IsStepZ2Kerf { get; private set; }

        /// <summary>
        /// Z2 Step Kerf检测位置
        /// </summary>
        public double MiddleX { get; private set; }

        /// <summary>
        /// 是否是Once模式
        /// </summary>
        public bool IsOnce { get; private set; } = false;

        /// <summary>
        /// 当前刀切割指令信息
        /// </summary>
        public CutLineBladeData CutLineCmd { get; private set; }

        /// <summary>
        /// 当前刀Z1刀指令信息（用于Step模式下的Z2短切镭痕检测）
        /// </summary>
        public CutLineBladeData Z1CutLineCmd { get; private set; }

        /// <summary>
        /// 下一刀切割指令信息
        /// </summary>
        public CutLineBladeData NextCutlineCmd { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isZ1">true:Z1 false:Z2</param>
        /// <param name="cutline"></param>
        /// <param name="cutLineBlade"></param>
        /// <param name="targetOffsetX"></param>
        /// <param name="targetOffsetY"></param>
        /// <param name="targetScore"></param>
        /// <param name="isStepZ2Kerf"></param>
        /// <param name="middleX"></param>
        /// <param name="isOnce"></param>
        /// <param name="nextCutlineCmd">下一刀切割指令信息</param>
        /// <param name="z1CutLineCmd">当前刀Z1刀指令信息</param>
        public KerfInput(
            MainAxis isZ1,
            CutLineItem cutline,
            CutLineBladeData cutLineBlade,
            double targetOffsetX,
            double targetOffsetY,
            double targetScore,
            bool isStepZ2Kerf = false,
            double middleX = 0,
            bool isOnce = false,
            CutLineBladeData nextCutlineCmd = null,
            CutLineBladeData z1CutLineCmd = null)
        {
            IsZ1 = isZ1;
            CutlineData = cutline;
            TargetOffsetX = targetOffsetX;
            TargetOffsetY = targetOffsetY;
            TargetScore = targetScore;
            IsStepZ2Kerf = isStepZ2Kerf;
            MiddleX = middleX;
            IsOnce = isOnce;
            CutLineCmd = cutLineBlade;
            NextCutlineCmd = nextCutlineCmd;
            Z1CutLineCmd = z1CutLineCmd;
        }
    }
}
