using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.ProcessData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.BLL.Process.TargetKerf
{
    /// <summary>
    /// 通道角度旋转
    /// </summary>
    public class TurnToChannelAction : ActionBase<TurnToChannelInput, object>
    {
        #region Fields

        #endregion

        #region Porpertys

        /// <summary>
        /// 动作名称
        /// </summary>
        public override string Name => "CH角度旋转";
        #endregion

        #region Initialize Function

        #endregion

        #region Public Function

        #endregion

        #region Private Function

        /// <summary>
        /// 执行旋转动作
        /// </summary>
        protected override void Run()
        {
            //对准不开，光片切割，不管控CH面角度
            if (Parameter.FunctionSelectParameter.Item.AlignIsWork)
            {
                if (!AngleCheck())
                {
                    LogService.LogShowString($"角度检查失败!{InputData.ChannelType}的角度：{InputData.Angle} 超过阈值，强制终止流程！");
                    throw new ProcessCanceledException();
                }
            }

            while (true)
            {
                CheckCancel();
                bool res = TurnToAngle(InputData.Angle);
                if (res)
                {
                    break;
                }
                else
                {
                    string titleStr = $"载台转到{InputData.ChannelType}对应角度:{InputData.Angle:f5}失败";
                    LogService.LogInfoProcess($"ERRSET,X{(int)EAlarmType.TurnToChannelFail:d4},{titleStr}", "ERRSET");

                    //移动角度失败
                    var errorResult = AlarmManager.ShowAlarm(EAlarmType.TurnToChannelFail, out long spanTime, titleStr);
                    LogService.LogInfoProcess($"ERR,{spanTime},X{(int)EAlarmType.TurnToChannelFail:d4},{titleStr}", "ERR");
                    LogService.LogInfoProcess($"ERRCLR,X{(int)EAlarmType.TurnToChannelFail:d4}", "ERRCLR");
                    if (errorResult == HandleResult.Manual)
                    {
                        //人工确认后，再重试。如果修改，请同产品确认
                        LogService.LogInfoProcess($"ERRRCV,{Name},Manual", "ERRRCV");
                        continue;
                    }
                    else if (errorResult == HandleResult.Retry)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Retry", "ERRRCV");
                        continue;
                    }
                    else if (errorResult == HandleResult.Skip)
                    {
                        LogService.LogInfoProcess($"ERRRCV,{Name},Skip", "ERRRCV");
                        continue;
                    }
                    else
                    {
                        //取消
                        LogService.LogInfoProcess($"ERRRCV,{Name},Stop", "ERRRCV");
                        throw new ProcessCanceledException((int)EAlarmType.TurnToChannelFail);
                    }
                }
            }
        }

        /// <summary>
        /// 移动Theta到指定角度
        /// </summary>
        /// <param name="angle">目标角度</param>
        /// <returns>
        /// true : 成功
        /// <br/>
        /// false: 失败
        /// </returns>
        private bool TurnToAngle(double angle)
        {
            try
            {
                var thetaAxis = DeviceManager.GetAxisByName(AxisName.Axis_Theta);
                double lastAngle = DeviceManager.AxisMotion.GetAxisCurrentPos(thetaAxis);
                if (Math.Abs(lastAngle - angle) > 0.0001)
                {
                    LogService.LogDebugInfo($"载台转动：移动前,Theta角度:{lastAngle:f5}");
                    DeviceManager.AxisMotion.SafeAbsoluteMove(thetaAxis, angle, false);
                    thetaAxis.WaitPosition(60 * 1000);
                    LogService.LogDebugInfo($"载台转动：移动{InputData.ChannelType}的角度：{angle:f5}");
                }

                double curAngle = DeviceManager.AxisMotion.GetAxisCurrentPos(thetaAxis);
                LogService.LogDebugInfo($"载台转动：移动后,Theta角度:{curAngle:f5}");
                return Math.Abs(angle - curAngle) <= 0.005;
            }
            catch (Exception ex)
            {
                LogService.LogDebugInfo($"转动到{InputData.ChannelType},角度:{InputData.Angle}失败。{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 角度检查
        /// </summary>
        /// <returns>
        /// true : 通过
        /// <br/>
        /// false: 不通过
        /// </returns>
        private bool AngleCheck()
        {
            //TODO:后续其他模式宽展，该部分需要修改
            var processTempData = SDCManager.Instance.ProcessData;

            if (processTempData.OperationType == Models.EnumType.ProcessOpType.Sharpen)
            {
                return true;
            }

            double angleThreshold = ((int)InputData.ChannelType) * 90.0;

            if (InputData.ChannelType ==EChannelType.CH3)
            {
                if (Parameter.Sub_IndexItem.CH3Parameter.BindingCH == "CH1")
                {
                    angleThreshold = ((int)EChannelType.CH1) * 90.0;
                }
                else if (Parameter.Sub_IndexItem.CH3Parameter.BindingCH == "CH2")
                {
                    angleThreshold = ((int)EChannelType.CH2) * 90.0;
                }
            }
            else if(InputData.ChannelType == EChannelType.CH4)
            {
                if (Parameter.Sub_IndexItem.CH4Parameter.BindingCH == "CH1")
                {
                    angleThreshold = ((int)EChannelType.CH1) * 90.0;
                }
                else if (Parameter.Sub_IndexItem.CH4Parameter.BindingCH == "CH2")
                {
                    angleThreshold = ((int)EChannelType.CH2) * 90.0;
                }
            }
            return Math.Abs(InputData.Angle - angleThreshold) < 5f;
        }
        #endregion

        #region Destruct Function

        #endregion
    }

    /// <summary>
    /// 转面输入参数
    /// </summary>
    public class TurnToChannelInput
    {
        /// <summary>
        /// 通道类型
        /// </summary>
        public EChannelType ChannelType { get; private set; }

        /// <summary>
        /// 角度值
        /// </summary>
        public double Angle { get; private set; }

        /// <summary>
        /// 转面参数类型构造函数
        /// </summary>
        /// <param name="channelType">参数类型</param>
        /// <param name="angle">角度值</param>
        public TurnToChannelInput(EChannelType channelType, double angle)
        {
            ChannelType = channelType;
            Angle = angle;
        }
    }
}
