using Maxwell.SemiFramework.Data.ProcessData;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Data.Vision;
using Maxwell.SemiFramework.Models.FullAutoMotion.Interfaces;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.ProcessData;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.BLL.SemiFramework
{
    /// <summary>
    /// 全自动对位流程异常处理
    /// </summary>
    [Export(typeof(IProcedureAlarmHandle))]
    public class ProcedureAlarmHandle : IProcedureAlarmHandle
    {
        /// <summary>
        /// 对位时间超限异常处理
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType AlignTimeOverErrorHandle()
        {
            string titleStr = $"对位时间超过限制值";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.AlignTimeOverAlarm:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.AlignTimeOverAlarm, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.AlignTimeOverAlarm:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.AlignTimeOverAlarm:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 相机重连异常处理
        /// </summary>
        /// <param name="cameraName">当前相机名</param>
        /// <returns>处理方式</returns>
        public EAlarmHandleType CameraConnectErrorHandle(string cameraName)
        {
            string titleStr = $"{cameraName}相机重连采集图片失败";
            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.AlignSnapImageError:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.AlignSnapImageError, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.AlignSnapImageError:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.AlignSnapImageError:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,相机重连异常处理,Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,相机重连异常处理,Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,相机重连异常处理,Retry");

                return EAlarmHandleType.Retry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,相机重连异常处理,Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 相机连接异常处理
        /// </summary>
        /// <param name="isLowCamera">true:低倍相机 false:高倍相机</param>
        /// <returns>处理方式</returns>
        public EAlarmHandleType CameraErrorHandle(bool isLowCamera)
        {
            EAlarmType alarmType = EAlarmType.LowCameraErrorAutoHandle;

            if (isLowCamera)
            {
                alarmType = EAlarmType.LowCameraErrorAutoHandle;
            }
            else
            {
                alarmType = EAlarmType.HighCameraErrorAutoHandle;
            }

            LogService.LogInfoProcess($"ERRSET,A{(int)alarmType:d4},相机连接异常");

            HandleResult handleResult = AlarmManager.Instance.ShowAlarm(alarmType, out long spanTime, "相机连接异常");

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)alarmType:d4},相机连接异常");
            LogService.LogInfoProcess($"ERRCLR,A{(int)alarmType:d4}");

            if (handleResult == HandleResult.Stop)
            {
                LogService.LogInfoProcess($"ERRRCV,相机连接异常,Stop");

                return EAlarmHandleType.Terminate;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,相机连接异常,Retry");

                return EAlarmHandleType.Retry;
            }
        }

        /// <summary>
        /// 转面角度异常处理（CH2-CH1角度差过大）
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType CHActualAngleOffsetErrorHandle()
        {
            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.AngleConfimAlarm:d4},转面角度超出阈值");

            var errorResult = AlignAlarmHanlde(EAlarmType.AngleConfimAlarm, out long spanTime, "转面角度超出阈值");

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.AngleConfimAlarm:d4},转面角度超出阈值");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.AngleConfimAlarm:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,转面角度超出阈值,Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,转面角度超出阈值,Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,转面角度超出阈值,Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,转面角度超出阈值,Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        public bool CheckEMOStatus()
        {
            return SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggeredNormal;
        }

        /// <summary>
        /// 边缘识别移动到位异常处理
        /// </summary>
        /// <param name="errorInfo">错误信息</param>
        /// <returns>处理方式</returns>
        public EAlarmHandleType EdgePatternMovePosErrorHandle(string errorInfo)
        {
            string titleStr = $"移动到边缘识别拍照点异常:{errorInfo}";

            LogService.LogInfoProcess($"ERRSET,X{(int)EAlarmType.MoveToEdgePosition:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.MoveToEdgePosition, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},X{(int)EAlarmType.MoveToEdgePosition:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,X{(int)EAlarmType.MoveToEdgePosition:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 边缘识别重试次数过多异常处理
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType EdgePatternTimeoutErrorHandle()
        {
            string titleStr = $"边缘识别重试次数过多";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.EdgePatternTimeout:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.EdgePatternTimeout, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.EdgePatternTimeout:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.EdgePatternTimeout:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 边缘识别晶圆中心拟合数据异常问题处理
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType EdgePatternWaferCenterDataErrorHandle()
        {
            string titleStr = $"边缘识别晶圆中心拟合数据异常";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.CenterOffsetLimit:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.CenterOffsetLimit, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.CenterOffsetLimit:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.CenterOffsetLimit:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 对位过程中软急停处理
        /// </summary>
        /// <returns>处理决策</returns>
        public EAlarmHandleType EMOErrorHandle()
        {
            string titleStr = $"对位过程中发生软急停";

            LogService.LogInfoProcess($"ERRSET,E{(int)EAlarmType.AlignEMO:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.AlignEMO, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},E{(int)EAlarmType.AlignEMO:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,E{(int)EAlarmType.AlignEMO:d4}");

            SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.IsSoftEMOTriggeredNormal = false;

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                if(SDCManager.Instance.ProcessAlignMotion.State == Models.EnumType.ProcessState.Pause)
                {
                    SDCManager.Instance.ProcessAlignMotion.Continue();
                }
                else if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                {
                    SDCManager.Instance.ProcessEnter.Continue();
                }

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                if (SDCManager.Instance.ProcessAlignMotion.State == Models.EnumType.ProcessState.Pause)
                {
                    SDCManager.Instance.ProcessAlignMotion.Continue();
                }
                else if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                {
                    SDCManager.Instance.ProcessEnter.Continue();
                }

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},RetryAlign");

                if (SDCManager.Instance.ProcessAlignMotion.State == Models.EnumType.ProcessState.Pause)
                {
                    SDCManager.Instance.ProcessAlignMotion.Continue();
                }
                else if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                {
                    SDCManager.Instance.ProcessEnter.Continue();
                }

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 高倍调整模板未制作异常处理
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType HighAngleModelNotFoundHandle()
        {
            string titleStr = $"高倍调整模板未制作";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.HighAngleModelNotFind:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.HighAngleModelNotFind, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.HighAngleModelNotFind:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.HighAngleModelNotFind:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 高倍调整移动至拍照位置异常处理
        /// </summary>
        /// <param name="errorInfo">详细错误信息</param>
        /// <returns>处理方式</returns>
        public EAlarmHandleType HighAngleMovePosErrorHandle(string errorInfo)
        {
            string titleStr = $"精相机移动至拍照位置异常:{errorInfo}";

            LogService.LogInfoProcess($"ERRSET,X{(int)EAlarmType.MoveToHighPointPosition:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.MoveToHighPointPosition, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},X{(int)EAlarmType.MoveToHighPointPosition:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,X{(int)EAlarmType.MoveToHighPointPosition:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");
                if (!SDCManager.Instance.DeviceManager.PLCControler.IsAlarm())
                {
                    if (SDCManager.Instance.ProcessAlignMotion.State == Models.EnumType.ProcessState.Pause)
                    {
                        SDCManager.Instance.ProcessAlignMotion.Continue();
                    }
                    else if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                    {
                        SDCManager.Instance.ProcessEnter.Continue();
                    }
                }

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                if (!SDCManager.Instance.DeviceManager.PLCControler.IsAlarm())
                {
                    if (SDCManager.Instance.ProcessAlignMotion.State == Models.EnumType.ProcessState.Pause)
                    {
                        SDCManager.Instance.ProcessAlignMotion.Continue();
                    }
                    else if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                    {
                        SDCManager.Instance.ProcessEnter.Continue();
                    }
                }

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 高倍调整模板匹配异常
        /// </summary>
        /// <param name="result">匹配结果</param>
        /// <returns>处理方式</returns>
        public EAlarmHandleType HighAnglePatternErrorHandle(out ImageIdentificationResult result)
        {
            result = null;

            string titleStr = $"精相机识别失败";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.AngleHighPatternFail:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.AngleHighPatternFail, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.AngleHighPatternFail:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.AngleHighPatternFail:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 高倍单点拉直重试次数过多异常处理
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType HighAngleSinglePtTimeoutErrorHandle()
        {
            string titleStr = $"高倍单点拉直重试次数过多";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.AngleHighSinglePtAdjustCountTimeout:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.AngleHighSinglePtAdjustCountTimeout, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.AngleHighSinglePtAdjustCountTimeout:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.AngleHighSinglePtAdjustCountTimeout:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 高倍调整重试次数过多异常处理
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType HighAngleTimeoutErrorHandle()
        {
            string titleStr = $"高倍角度调整超时";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.AngleHighAdjustCountTimeout:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.AngleHighAdjustCountTimeout, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.AngleHighAdjustCountTimeout:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.AngleHighAdjustCountTimeout:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 高倍调整旋转至CH角度异常
        /// </summary>
        /// <param name="waferChannel">晶圆CH</param>
        /// <param name="angle">角度</param>
        /// <returns>处理方式</returns>
        public EAlarmHandleType HighAngleTurnCHErrorHandle(EChannelType waferChannel, double angle)
        {
            string titleStr = $"载台转到{waferChannel}对应角度:{angle:f5}失败";
            LogService.LogInfoProcess($"ERRSET,X{(int)EAlarmType.AlignTurnToChannelFail:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.AlignTurnToChannelFail, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},X{(int)EAlarmType.AlignTurnToChannelFail:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,X{(int)EAlarmType.AlignTurnToChannelFail:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 低倍角度模板未制作
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType LowAngleModelNotFoundHandle()
        {
            string titleStr = $"低倍角度模板未制作";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.LowAngleModelNotFind:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.LowAngleModelNotFind, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.LowAngleModelNotFind:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.LowAngleModelNotFind:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 低倍角度移动至拍照位置异常处理
        /// </summary>
        /// <param name="errorInfo">错误信息</param>
        /// <returns>处理方式</returns>
        public EAlarmHandleType LowAngleMovePosErrorHandle(string errorInfo)
        {
            string titleStr = $"粗相机移动到拍照点失败:{errorInfo}";

            LogService.LogInfoProcess($"ERRSET,X{(int)EAlarmType.MoveToLowPointPosition:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.MoveToLowPointPosition, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},X{(int)EAlarmType.MoveToLowPointPosition:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,X{(int)EAlarmType.MoveToLowPointPosition:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                if (!SDCManager.Instance.DeviceManager.PLCControler.IsAlarm())
                {
                    if (SDCManager.Instance.ProcessAlignMotion.State == Models.EnumType.ProcessState.Pause)
                    {
                        SDCManager.Instance.ProcessAlignMotion.Continue();
                    }
                    else if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                    {
                        SDCManager.Instance.ProcessEnter.Continue();
                    }
                }

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                if (!SDCManager.Instance.DeviceManager.PLCControler.IsAlarm())
                {
                    if (SDCManager.Instance.ProcessAlignMotion.State == Models.EnumType.ProcessState.Pause)
                    {
                        SDCManager.Instance.ProcessAlignMotion.Continue();
                    }
                    else if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                    {
                        SDCManager.Instance.ProcessEnter.Continue();
                    }
                }

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 低倍角度模板匹配异常
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType LowAnglePatternErrorHandle()
        {
            string titleStr = $"粗相机Mark识别失败";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.AngleLowPatternFail:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.AngleLowPatternFail, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.AngleLowPatternFail:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.AngleLowPatternFail:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 低倍角度重试次数过多异常
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType LowAngleTimeoutErrorHandle()
        {
            string titleStr = $"低倍角度调整超时";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.AngleLowAdjustCountTimeout:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.AngleLowAdjustCountTimeout, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.AngleLowAdjustCountTimeout:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.AngleLowAdjustCountTimeout:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 曝光设置异常处理
        /// </summary>
        /// <param name="visionPrepareItem">修改后的视觉参数</param>
        /// <returns>处理方式</returns>
        public EAlarmHandleType SetExposureErrorHandle(ref VisionPrepareItem visionPrepareItem)
        {
            string titleStr = $"曝光设置异常";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.AlignSetExposureFail:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.AlignSetExposureFail, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.AlignSetExposureFail:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.AlignSetExposureFail:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                if (visionPrepareItem != null)
                {
                    if (visionPrepareItem.Device != null)
                    {
                        if (visionPrepareItem.Device.Camera != null)
                        {
                            if (visionPrepareItem.Device.Camera.Id == SDCManager.Instance.DeviceManager.GetLowHighDeviceGroup(true).Camera.Id)
                            {
                                SDCManager.Instance.DeviceManager.LowCameraReConnect();
                            }
                            else if(visionPrepareItem.Device.Camera.Id == SDCManager.Instance.DeviceManager.GetLowHighDeviceGroup(false).Camera.Id)
                            {
                                SDCManager.Instance.DeviceManager.HighCameraReConnect();
                            }
                        }
                    }
                }

                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 增益设置异常处理
        /// </summary>
        /// <param name="visionPrepareItem">修改后的视觉参数</param>
        /// <returns>处理方式</returns>
        public EAlarmHandleType SetGainErrorHandle(ref VisionPrepareItem visionPrepareItem)
        {
            string titleStr = $"增益设置异常";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.AlignSetGainFail:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.AlignSetGainFail, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.AlignSetGainFail:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.AlignSetGainFail:d4}");

            if (errorResult == HandleResult.Skip)
            {
                if (visionPrepareItem != null)
                {
                    if (visionPrepareItem.Device != null)
                    {
                        if (visionPrepareItem.Device.Camera != null)
                        {
                            if (visionPrepareItem.Device.Camera.Id == SDCManager.Instance.DeviceManager.GetLowHighDeviceGroup(true).Camera.Id)
                            {
                                SDCManager.Instance.DeviceManager.LowCameraReConnect();
                            }
                            else if (visionPrepareItem.Device.Camera.Id == SDCManager.Instance.DeviceManager.GetLowHighDeviceGroup(false).Camera.Id)
                            {
                                SDCManager.Instance.DeviceManager.HighCameraReConnect();
                            }
                        }
                    }
                }

                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 光强设置异常处理
        /// </summary>
        /// <param name="visionPrepareItem">视觉参数</param>
        /// <returns>返回处理结果</returns>
        public EAlarmHandleType SetIndensityErrorHandle(ref VisionPrepareItem visionPrepareItem)
        {
            string titleStr = $"光强设置异常处理";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.AlignSetLightFail:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.AlignSetLightFail, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.AlignSetLightFail:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.AlignSetLightFail:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 步进确认逼近异常处理
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType StepConfirmApproachErrorHandle()
        {
            string titleStr = $"步进确认逼近到位失败";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.ApproachPointFail:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.ApproachPointFail, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.ApproachPointFail:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.ApproachPointFail:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 步进确认逼近重复次数过多异常处理
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType StepConfirmApproachTimeoutHandle()
        {
            string titleStr = $"步进确认逼近重复次数过多";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.ApproachPointCountTimeout:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.ApproachPointCountTimeout, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.ApproachPointCountTimeout:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.ApproachPointCountTimeout:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 步进确认重复次数过多异常
        /// </summary>
        /// <returns>处理方式</returns>
        public EAlarmHandleType StepConfirmTimeoutHandle()
        {
            string titleStr = $"步进确认重复次数过多";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.StepConfirmError:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.StepConfirmError, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.StepConfirmError:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.StepConfirmError:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip");

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        /// <summary>
        /// 厚度测量超出阈值
        /// </summary>
        /// <returns>处理方式</returns>
        public void ThicknessOverRangeHandle()
        {
            string titleStr = $"厚度测量差值超过工件厚度阈值";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.ThicknessOverRange:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.ThicknessOverRange, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.ThicknessOverRange:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.ThicknessOverRange:d4}");
        }


        /// <summary>
        /// 非预期的异常处理
        /// </summary>
        /// <param name="actionName">流程名</param>
        /// <param name="errorInfo">错误信息</param>
        /// <returns>处理方式</returns>
        public EAlarmHandleType UnexpectedErrorHandle(string actionName, string errorInfo)
        {
            string titleStr = $"非预期异常步骤名:{actionName},异常信息:{errorInfo}";

            LogService.LogInfoProcess($"ERRSET,A{(int)EAlarmType.UnexpectedError:d4},{titleStr}");

            var errorResult = AlignAlarmHanlde(EAlarmType.UnexpectedError, out long spanTime, titleStr);

            LogService.LogInfoProcess($"ERR,{spanTime},A{(int)EAlarmType.UnexpectedError:d4},{titleStr}");
            LogService.LogInfoProcess($"ERRCLR,A{(int)EAlarmType.UnexpectedError:d4}");

            if (errorResult == HandleResult.Skip)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Skip"); 

                return EAlarmHandleType.Skip;
            }
            else if (errorResult == HandleResult.Retry)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.Retry;
            }
            else if (errorResult == HandleResult.RetryAlign)
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Retry");

                return EAlarmHandleType.AlignRetry;
            }
            else
            {
                LogService.LogInfoProcess($"ERRRCV,{titleStr},Stop");

                return EAlarmHandleType.Terminate;
            }
        }

        private HandleResult AlignAlarmHanlde(EAlarmType alarmType, out long spanTime, string titleStr)
        {
            //获取当前设备操作状态
            var processTempData = IoC.Get<ProcessTempData>();

            spanTime = 0;

            //若处在对位校验过程中将当前流程报警直接认定为终止处理
            if (processTempData.OperationType == Models.EnumType.ProcessOpType.AlignVertify)
            {
                LogService.LogShowString(titleStr);

                if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Stop)
                {
                    AlarmManager.Instance.ShowAlarm(EAlarmType.AlignVertifyError, out _);
                }

                SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(false);

                return HandleResult.Stop;
            }
            else
            {
                SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(false);

                HandleResult handleResult = AlarmManager.Instance.ShowAlarm(alarmType, out spanTime, titleStr);

                if (handleResult == HandleResult.Stop)
                {
                    SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(false);
                }
                else
                {
                    SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(true);
                }

                return handleResult;
            }
        }
    }
}
