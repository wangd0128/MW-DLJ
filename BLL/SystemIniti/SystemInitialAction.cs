using MaxWellData;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ManualOperation;
using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.SystemIniti
{
    /// <summary>
    /// 系统初始化
    /// </summary>
    public class SystemInitialAction
    {
        /// <summary>
        /// 轴状态Check重试次数
        /// </summary>
        private const int CHECKAXISTIMEOUT = 3;

        /// <summary>
        /// 初始化执行动作
        /// </summary>
        public void Do()
        {
            try
            {
                if (SDCManager.Instance.DeviceManager.PLCControler.IsSystemInitializing())
                {
                    LogService.LogShowString("设备正在回零中");
                    return;
                }

                //临时将切割运行状态修改为全自动运行状态
                if (SDCManager.Instance.DeviceManager.PLCControler.IsOnCutStart() && !SDCManager.Instance.DeviceManager.PLCControler.IsOnPaused()
                    || (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Running && !SDCManager.Instance.DeviceManager.PLCControler.IsOnCutPaused()))
                {
                    LogService.LogShowString("自动运行中请先点击暂停按钮！");
                    return;
                }

                if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Running)
                {
                    LogService.LogShowString("请先等待暂停完成！");
                    return;
                }

                //if (!this.SDCParameter.MachineStatusRecord.MachineStatusItem.SetupBtnEnable)
                //{
                //    LogService.LogShowString(true, "执行测高中请稍后");
                //    return;
                //}

                if (!bool.Parse(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("TL_46").ToString()))
                {
                    SDCManager.Instance.DeviceManager.PLCControler.LockSafeDoor();
                    Thread.Sleep(300);

                    if (!bool.Parse(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("TL_46").ToString()))
                    {
                        Thread.Sleep(400);
                    }

                    if (!bool.Parse(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.ReadPropertyByName("TL_46").ToString()))
                    {
                        LogService.LogShowString("切割安全门打开，请关闭后重试!");
                        return;
                    }
                }

                //临时屏蔽CIM操作
                //IoC.Get<CimSocketService>().FullautoInitializeStart();

                SDCManager.Instance.DeviceManager.PLCControler.ClearPLCAlarm();

                Thread.Sleep(200);

                //this.sDCParameter.MachineStatusRecord.MachineStatusItem.SetupBtnEnable = true;
                //this.sDCParameter.MachineStatusRecord.MachineStatusItem.BtnEnable = true;

                //this.sDCParameter.MachineStatusRecord.MachineStatusItem.BladeNCSEnable = true;
                //this.sDCParameter.MachineStatusRecord.MachineStatusItem.SystemInitialEnable = true;

                SDCManager.Instance.CimService.FullautoInitializeStart();
                SDCManager.Instance.DeviceManager.PLCControler.Initialize(); //先给初始化信号，再给继续信号
                LogService.LogInfoProcess("INI,START");

                if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Pause)
                {
                    //强制终止当前的报警处理行为 防止终止流程卡顿
                    AlarmManager.Instance.TerminateAlarmHandle();

                    SDCManager.Instance.ProcessEnter.Stop();
#if EIP
                    OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStop", true);
#else
                    OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStart", false);
#endif
                    // OrmonDataManager.SDC_CMD.SDC_CMD_Struct_Block.WritePropertyByName("CutStart", false);

                    Thread.Sleep(100);
                }

                ////若手动流程运行中进行初始化则认为当前处于手动流程的强制终止动作中
                //if (ManualOperationManager.Instance.IsRunning)
                //{
                //    //强制终止当前的报警处理行为 防止终止流程卡顿
                //    AlarmManager.Instance.TerminateAlarmHandle();

                //    RouterHelper.GoBack();
                //}

                SDCManager.Instance.DeviceManager.PLCControler.SetStageAskForWafer(false); //重置请求上料信号
                SDCManager.Instance.DeviceManager.PLCControler.SetPCToPLCStageAskForUnloadWafer(false); //重置请求下料信号

                //自动切换为手动
                if (SDCManager.Instance.ProcessEnter.State != Models.EnumType.ProcessState.Running)
                {
                    if (SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoMode())
                    {
                        SDCManager.Instance.DeviceManager.PLCControler.SetManual();
                    }

                    //判断当前切割流程是否处于运行状态
                    SDCManager.Instance.DeviceManager.PLCControler.ResetCut();
                }

                //TODO:可以优化
                //判断所有轴的运行中标识以及使能状态
                for (AxisName axisName = 0; axisName <= AxisName.Axis_Cleaning_Cover; axisName++)
                {
                    IAxis axis = SDCManager.Instance.DeviceManager.GetAxisByName(axisName);

                    //对轴状态进行3次判断
                    for (int i = 0; i < CHECKAXISTIMEOUT; i++)
                    {
                        if (axis.State.Moving)
                        {
                            axis.StopMove();
                            Thread.Sleep(500);
                        }

                        if (!axis.State.Servo)
                        {
                            axis.Servo(true);
                            Thread.Sleep(500);
                        }
                    }
                }

                //GetEventPool().CloseErrorWindow();//等回零结束消除全部报警

                SDCManager.Instance.DeviceManager.PLCControler.Initialize();

                if (SDCManager.Instance.DeviceManager.PLCControler.IsOnPaused())
                {
                    SDCManager.Instance.DeviceManager.PLCControler.ContinueAuto();
                }

                SDCManager.Instance.DeviceManager.PLCControler.BuzzerTurnOff();//关闭蜂鸣器

                //恢复待机状态
                DeviceManager.Instance.PLCControler.SignalLampControler.SetIdle();

                var projectManager = IoC.Get<IProjectManager>();
                projectManager.ResetEMOStatus();
                projectManager.SwitchState();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                SDCManager.Instance.CimService.FullautoInitializeEnd();
            }
        }
    }
}
