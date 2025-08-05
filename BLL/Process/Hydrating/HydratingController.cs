using Maxwell.CIM.JsonSocketData;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Process.TargetKerf;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Windows.Forms.AxHost;

namespace MXSDC2023.BLL.Process.Hydrating
{
    public class HydratingController
    {

        public static HydratingController Instance = new HydratingController();

        private CancellationTokenSource cts = new CancellationTokenSource();

        private ManualResetEvent mre = new ManualResetEvent(false);

        private bool isStart = false;
        // 加工件保湿 - 刀痕检测报警处理
        public void StartHydrating(EAlarmType currentAlarm)
        {
            //if (!Properties.Settings.Default.ProcessingHumidityEnabled)
            //    return;
            isStart = false;
            Task.Run(async () =>
            {
                if (CheckIsHydrating(currentAlarm))
                {
                    try
                    {
                        isStart = true;
                        cts = new CancellationTokenSource();
                        mre.Reset();

                        if (await HydratingDelayAsync())
                        {
                            LogService.LogShowString($"【保湿】 开始");
                            // 喷洒切削水
                            SprayCuttingFluid();

                            // 轴运动控制
                            MoveToEscapeHeight();

                            SimulatedCutting();
                            // 恢复原状态
                            RestoreOriginalState();
                        }
                    }
                    catch (Exception ex)
                    {
                        LogService.LogInfoException(ex);
                    }
                    finally
                    {
                        mre.Set();
                        isStart = false;
                    }
                }
            });
        }


        public void StopHydrating() {
            if (isStart)
            {
                LogService.LogShowString($"【保湿】 等待保湿结束...");
                cts.Cancel();
                mre.WaitOne();
                LogService.LogShowString($"【保湿】 保湿结束");
            }
        }

        public async Task<bool> HydratingDelayAsync()
        {
            try
            {
                var waitTime = SDCManager.Instance.ParamterManager.Parameter.HydratingParameter.Item.WaitTime;
                LogService.LogShowString($"【保湿】 保湿开始，等待{waitTime}s....");
                await Task.Delay((int)(waitTime * 1000), cts.Token);
                return true; // 正常完成
            }
            catch (TaskCanceledException)
            {
                return false; // 被取消
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
        }


        private void SprayCuttingFluid()
        {
            // 实现切割水的逻辑
            SDCManager.Instance.DeviceManager.PLCControler.CutWaterControlZ1(true);
            LogService.LogDebugInfo($"【保湿】 打开切割水");
        }

        private bool CheckIsHydrating(EAlarmType currentAlarm)
        {
            
            var _permission = SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.HydratingIsWork;
           var HydratingAlarms = new EAlarmType[]
            {
                EAlarmType.CenterOffsetLimit,
                EAlarmType.CheckKerfScoreFail,
                EAlarmType.CheckMaxChippAreaLimit,
                EAlarmType.KerfCheckFail,
                EAlarmType.MaxChippSizeLimit,
                EAlarmType.MaxKerfCenterChippDistanceLimit,
                EAlarmType.MaxKerfWidthWithChippingLimit,
                EAlarmType.MaxKerfWidthWithoutChippingLimit,
                EAlarmType.MinKerfWidthWithoutChippingLimit,
                EAlarmType.KerfManualOperation,

                EAlarmType.Z2ShortCutCenterOffsetLimit,
                EAlarmType.Z2CenterOffsetLimit,
                EAlarmType.Z2ShortCutCheckKerfScoreFail,
                EAlarmType.Z2CheckKerfScoreFail,
                EAlarmType.Z2ShortCutCheckMaxChippAreaLimit,
                EAlarmType.CheckMaxChippAreaLimit,
                EAlarmType.Z2ShortCutKerfCheckFail,
                EAlarmType.Z2KerfCheckFail,
                EAlarmType.Z2ShortCutMaxChippSizeLimit,
                EAlarmType.Z2MaxChippSizeLimit,
                EAlarmType.Z2ShortCutMaxKerfCenterChippDistanceLimit,
                EAlarmType.Z2MaxKerfCenterChippDistanceLimit,
                EAlarmType.Z2ShortCutMaxKerfWidthWithChippingLimit,
                EAlarmType.Z2MaxKerfWidthWithChippingLimit,
                EAlarmType.Z2ShortCutMaxKerfWidthWithoutChippingLimit ,
                EAlarmType.Z2MaxKerfWidthWithoutChippingLimit,
                EAlarmType.Z2ShortCutMinKerfWidthWithoutChippingLimit ,
                EAlarmType.Z2MinKerfWidthWithoutChippingLimit,


                EAlarmType.TargetCheckFail,
                EAlarmType.Z2TargetCheckFail,
                EAlarmType.TargetOffsetFail,
                EAlarmType.Z2TargetOffsetFail,
                EAlarmType.FirstThreeCheck,
                EAlarmType.FirstCutLineCheck,
                EAlarmType.KerfCheckFail,
                EAlarmType.Z2KerfCheckFail,
                EAlarmType.Z2ShortCutCenterOffsetLimit,
                EAlarmType.Z2ShortCutCheckKerfScoreFail,

                EAlarmType.LGCenterOffsetLimit,
                EAlarmType.LGMaxKerfWidthWithoutChippingLimit,
                EAlarmType.LGMinKerfWidthWithoutChippingLimit,
                EAlarmType.LGMaxKerfWidthWithChippingLimit,
                EAlarmType.LGMaxKerfCenterChippDistanceLimit,
                EAlarmType.LGMaxChippSizeLimit,
                EAlarmType.LGCheckMaxChippAreaLimit,
                EAlarmType.LGCheckKerfScoreFail,
                EAlarmType.LGKerfCheckFail,

                EAlarmType.FirstCutLineCheckAfterSharpen

            };
            var _result = _permission && HydratingAlarms.Contains(currentAlarm);
            LogService.LogDebugInfo($"【保湿】 当前报警:{currentAlarm} 权限:{_permission} 是否保湿:{_result}");
            return _result;
        }

        private void MoveToEscapeHeight()
        {
            // Z轴运动至切割逃逸高度
            var escapeHeight = SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item.AbsolutelyEscapeRateZ1;
            var z1Asxis = DeviceManager.Instance.GetAxisByName(AxisName.Axis_Z_1);
            DeviceManager.Instance.AxisMotion.SafeAbsoluteMove(z1Asxis, escapeHeight, true);
            LogService.LogDebugInfo($"【保湿】 Z1轴逃逸高度:{escapeHeight}");
        }


        private void SimulatedCutting()
        {
            var center = Algorithm.Instance.GetPlateRotateCenterRealPos();
            var bladeToCameraOffsetX1 = SDCManager.Instance.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1;
            var xAsxis = DeviceManager.Instance.GetAxisByName(AxisName.Axis_X);
            var y1Asxis = DeviceManager.Instance.GetAxisByName(AxisName.Axis_Y_1);
            double ProductDiameter = 300;
            if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.WaferShape == WaferShape.Round)
            {
                // 圆形模式直接将圆形直径赋值
                ProductDiameter = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.ODiameter;
            }
            //else if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.WaferShape == WaferShape.Rectangle)
            //{
            //    // 方形加工物 要区分是CH1还是CH2 赋值不同的直径
            //    if (ch == EChannelType.CH1)
            //    {
            //        ProductDiameter = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.SquareCH1;
            //    }
            //    else if (ch == EChannelType.CH2)
            //    {
            //        ProductDiameter = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.SquareCH2;
            //    }
            //}

            var radius = ProductDiameter / 2;
            double startY = center.Y - ProductDiameter / 2;
            double endY = center.Y + ProductDiameter / 2;
            var step = SDCManager.Instance.ParamterManager.Parameter.HydratingParameter.Item.Step;
            double startX = 0;
            double endX = 0;

            double moveY = startY + step;
            var isAdd = true;
            while (!cts.IsCancellationRequested) 
            {
                try
                {
                    if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.WaferShape == WaferShape.Round)
                    {
                        /*左边侧椭圆的交点X坐标*/
                        var resLeft = (1.0 - (moveY - center.Y) * (moveY - center.Y) / (radius * radius)) * radius * radius;
                        var discriminantLeft = Math.Sqrt(resLeft);
                        startX = Math.Round(center.X - discriminantLeft, 2, MidpointRounding.AwayFromZero);

                        /*右侧椭圆的交点X坐标*/
                        var resRight = (1.0 - (moveY - center.Y) * (moveY - center.Y) / (radius * radius)) * radius * radius;
                        var discriminantRight = Math.Sqrt(resRight);
                        endX = Math.Round(center.X + discriminantRight, 2, MidpointRounding.AwayFromZero);
                    }
                    else if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.WaferShape == WaferShape.Rectangle)
                    {
                        startX = center.X - radius;
                        endX = center.X + radius;
                    }

                    startX += bladeToCameraOffsetX1;
                    endX += bladeToCameraOffsetX1;
                    DeviceManager.Instance.AxisMotion.SafeAbsoluteMove(xAsxis, startX, false, true, 50);
                    DeviceManager.Instance.AxisMotion.SafeAbsoluteMove(y1Asxis, moveY, false, true, 50);
                    DeviceManager.Instance.GetAxisByName(AxisName.Axis_X).WaitPosition(10 * 1000, cts.Token);
                    DeviceManager.Instance.GetAxisByName(AxisName.Axis_Y_1).WaitPosition(10 * 1000, cts.Token);

                    DeviceManager.Instance.AxisMotion.SafeAbsoluteMove(xAsxis, endX, false, true, 50);
                    DeviceManager.Instance.GetAxisByName(AxisName.Axis_X).WaitPosition(60 * 1000, cts.Token);
                }
                catch (TaskCanceledException)
                {
                    LogService.LogDebugInfo($"【保湿】 轴动作取消");
                }
                catch (Exception ex) { 
                    LogService.LogInfoException(ex);
                    cts.Cancel();
                }
                finally
                {
                    LogService.LogDebugInfo($"【保湿】 Y:{moveY} X开始:{startX}  X结束:{endX}  速度:{xAsxis.Param.Velocity}");
                    if (isAdd)
                    {
                        if (moveY + step < endY)
                        {
                            moveY = moveY + step;
                        }
                        else
                        {
                            moveY = moveY - step;
                            isAdd = !isAdd;
                        }
                    }
                    else
                    {
                        if (moveY - step > startY)
                        {
                            moveY = moveY - step;
                        }
                        else
                        {
                            moveY = moveY + step;
                            isAdd = !isAdd;
                        }
                    }
                }
            }
        }

        private void RestoreOriginalState()
        {
            SDCManager.Instance.DeviceManager.PLCControler.CutWaterControlZ1(false);
            LogService.LogDebugInfo($"【保湿】 关闭切割水");
     
        }
    }
}
