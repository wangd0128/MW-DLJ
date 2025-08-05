using Maxwell.SemiFramework.Models.Helper;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process;
using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.ManualOperation
{
    /// <summary>
    /// 手动操作管理
    /// </summary>
    public class ManualOperationManager
    {
        /// <summary>
        /// 单步操作超时时长
        /// </summary>
        private const int TIMEOUTMINUTES = 10;
        #region properties

        /// <summary>
        /// 手动操作是否正在运行中
        /// </summary>
        public bool IsRunning
        {
            get
            {
                return !IsExistOtherStepStatus(out _);
            }
        }

        /// <summary>
        /// 单例对象
        /// </summary>
        public static ManualOperationManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    CreateInstance();
                }
                return _instance;
            }
        }

        #endregion

        #region field

        private static ManualOperationManager _instance;

        private List<ManualStepItem> _manualOpMonitorList;

        #endregion

        #region initialize function

        /// <summary>
        /// initialize function
        /// </summary>
        public ManualOperationManager()
        {
            //初始化步骤集合
            _manualOpMonitorList = new List<ManualStepItem>()
            {
                new ManualStepItem() { ManualOpStep = EManualOpStep.LoadWafer },
                new ManualStepItem() { ManualOpStep = EManualOpStep.MoveToClean },
                new ManualStepItem() { ManualOpStep = EManualOpStep.Clean },
                new ManualStepItem() { ManualOpStep = EManualOpStep.UnloadWafer },
                new ManualStepItem() { ManualOpStep = EManualOpStep.UnloadAllWafer },
                new ManualStepItem() { ManualOpStep = EManualOpStep.ManualUV },
                new ManualStepItem() { ManualOpStep = EManualOpStep.ManualClean },
                new ManualStepItem() { ManualOpStep = EManualOpStep.WarmUp },
                new ManualStepItem() { ManualOpStep = EManualOpStep.UpperArmMove },
                new ManualStepItem() { ManualOpStep = EManualOpStep.LowerArmMove },
            };
        }

        #endregion

        #region public function

        /// <summary>
        /// 初始化状态
        /// </summary>
        public void InitialStatus()
        {
            foreach (var item in _manualOpMonitorList)
            {
                item.ManualOpStatus = EManualOpStatus.Standby;
            }
        }

        /// <summary>
        /// 添加事件监控
        /// </summary>
        public void AttachStatusMonitor()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged += SDC_DATA_Struct_Block_PropertyChanged;
        }

        /// <summary>
        /// 解除事件监控
        /// </summary>
        public void DetachStatusMonitor()
        {
            OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.PropertyChanged -= SDC_DATA_Struct_Block_PropertyChanged;
        }

        /// <summary>
        /// 上料装片
        /// </summary>
        public bool LoadWafer()
        {
            if (!Check())
            {
                return false;
            }

            if (SDCManager.Instance.DeviceManager.PLCControler.IsStageVacuumOn() || SDCManager.Instance.DeviceManager.PLCControler.IsStageSideVacumnOn())
            {
                LogService.LogShowString("平台上有料,请取出重新开始");
                return false;
            }

            if (SDCManager.Instance.DeviceManager.PLCControler.IsOpenLoadAir() && !SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
            {
                LogService.LogShowString("上料真空被开启，请先关闭上料真空确认吸盘上无料！");
                return false;
            }

            if (SDCManager.Instance.DeviceManager.PLCControler.IsUnLoadDrawOn() && !SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
            {
                LogService.LogShowString("下料真空被开启，请先关闭下料真空确认吸盘上无料！");
                return false;
            }

            if (SDCManager.Instance.DeviceManager.PLCControler.IsCleanBlowOn() && !SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
            {
                LogService.LogShowString("清洗盘真空被开启，请先关闭清洗盘真空确认吸盘上无料！");
                return false;
            }

            if (!SDCManager.Instance.DeviceManager.PLCControler.IsCassetteUpdated())
            {
                LogService.LogShowString("料盒未更新");
                return false;
            }

            SDCManager.Instance.DeviceManager.PLCControler.SetLoadLayerIndex(SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.StartLayer,
                                                                             SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.EndLayer);

            SDCManager.Instance.DeviceManager.PLCControler.SetInspectLayer(0, 0);

            //切换当前步骤为运行状态
            SetStepStatus(EManualOpStep.LoadWafer, EManualOpStatus.Excuting);

            SDCManager.Instance.DeviceManager.PLCControler.SetStageLoadOn();

            Thread.Sleep(50);

          //  SDCManager.Instance.DeviceManager.PLCControler.SetStart();

            SDCManager.Instance.DeviceManager.PLCControler.SetWaferLoadOn();

            SDCManager.Instance.DeviceManager.PLCControler.SetStageAskForWafer(true);
            return true;
        }

        /// <summary>
        /// 晶片移动（工作台->清洗台）
        /// </summary>
        public bool MoveToClean()
        {
            if (!Check())
            {
                return false;
            }

            if (!SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.CleanIsWork)
            {
                LogService.LogShowString("清洗功能未开启");
                return false;
            }

            SetStepStatus(EManualOpStep.MoveToClean, EManualOpStatus.Excuting);

            if (SDCManager.Instance.DeviceManager.PLCControler.SetPCToPLCStageAskForUnloadWafer(true))
            {
                Thread.Sleep(50);
                SDCManager.Instance.DeviceManager.PLCControler.SetPCToPLCStageAskForUnloadWafer(false);
            }

            //如果X轴或者Theata轴不在原点位，则PLC会先将其移至原点位，TP166需要延迟一会再给
            if (!OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[8].InPosFlag_4 ||
            !OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[7].InPosFlag_4)
            {
                Thread.Sleep(2000);
            }

            SDCManager.Instance.DeviceManager.PLCControler.SetToCleanStage();
            return true;
        }

        /// <summary>
        /// 洗净
        /// </summary>
        public bool Clean()
        {
            if (!Check())
            {
                return false;
            }

            if (!SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.CleanIsWork)
            {
                LogService.LogShowString("清洗功能未开启");
                return false;
            }

            SetStepStatus(EManualOpStep.Clean, EManualOpStatus.Excuting);

            SDCManager.Instance.DeviceManager.PLCControler.SetCleanOn();
            return true;
        }

        /// <summary>
        /// 手动UV
        /// </summary>
        public bool ManualUV()
        {
            if (!Check())
            {
                return false;
            }

            if (!SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.UVIsWork)
            {
                LogService.LogShowString("UV功能未开启");
                return false;
            }

            SetStepStatus(EManualOpStep.ManualUV, EManualOpStatus.Excuting);

            if (SDCManager.Instance.DeviceManager.PLCControler.SetPCToPLCStageAskForUnloadWafer(true))
            {
                Thread.Sleep(50);
                SDCManager.Instance.DeviceManager.PLCControler.SetPCToPLCStageAskForUnloadWafer(false);
            }

            SDCManager.Instance.DeviceManager.PLCControler.SetUV();
            return true;
        }

        /// <summary>
        /// 卸片
        /// </summary>
        public bool UnloadWafer()
        {
            if (!Check())
            {
                return false;
            }

            SetStepStatus(EManualOpStep.UnloadWafer, EManualOpStatus.Excuting);

            if (SDCManager.Instance.DeviceManager.PLCControler.SetPCToPLCStageAskForUnloadWafer(true))
            {
                Thread.Sleep(50);
                SDCManager.Instance.DeviceManager.PLCControler.SetPCToPLCStageAskForUnloadWafer(false);
            }

            //如果X轴或者Theta轴不在原点位，则PLC会先将其移至原点位，TP166需要延迟一会再给
            if (!OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[8].InPosFlag_4 ||
            !OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[7].InPosFlag_4)
            {
                Thread.Sleep(2000);
            }

            SDCManager.Instance.DeviceManager.PLCControler.SetStageUnLoad();
            return true;
        }

        /// <summary>
        /// 全部加工物卸片
        /// </summary>
        public bool UnloadAllWafer()
        {
            if (!Check())
            {
                return false;
            }

            SetStepStatus(EManualOpStep.UnloadAllWafer, EManualOpStatus.Excuting);

            if (SDCManager.Instance.DeviceManager.PLCControler.SetPCToPLCStageAskForUnloadWafer(true))
            {
                Thread.Sleep(50);
                SDCManager.Instance.DeviceManager.PLCControler.SetPCToPLCStageAskForUnloadWafer(false);
            }

            //如果X轴或者Theata轴不在原点位，则PLC会先将其移至原点位，TP166需要延迟一会再给
            if (!OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[8].InPosFlag_4 ||
            !OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[7].InPosFlag_4)
            {
                Thread.Sleep(2000);
            }

            SDCManager.Instance.DeviceManager.PLCControler.SetStageUnLoad();
            return true;
        }

        /// <summary>
        /// 上手臂移动
        /// </summary>
        public bool UpperArmMove()
        {
            //判断当前是否处于搬运/清洗/上料/拉料报警的处理过程中
            bool isNeedCheckInitial = true;

            if (!AlarmManager.Instance.WaitForAlarmHandle.Wait(10))
            {
                if (AlarmManager.Instance.AlarmType == Models.EAlarmType.TransportAlarmCommon
                    || AlarmManager.Instance.AlarmType == Models.EAlarmType.CleanAlarm
                    || AlarmManager.Instance.AlarmType == Models.EAlarmType.LoadBeforeAlarm
                    || AlarmManager.Instance.AlarmType == Models.EAlarmType.PushAlarmCommon)
                {
                    isNeedCheckInitial = false;
                }
            }

            if (!Check(true, isNeedCheckInitial))
            {
                return false;
            }

            bool isMove = true;
            if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_28)
            {
                SetStepStatus(EManualOpStep.UpperArmMove, EManualOpStatus.Excuting);
            }
            else
            {
                isMove = false;
                SetStepStatus(EManualOpStep.UpperArmMoveBack, EManualOpStatus.Excuting);
            }

            SDCManager.Instance.DeviceManager.PLCControler.UpperArmMove();

            int timeout = 500;
            if (isMove)
            {
                while (timeout > 0)
                {
                    Thread.Sleep(10);
                    if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_28)
                        break;
                    timeout--;
                }

                if (timeout <= 0)
                {
                    SetStepStatus(EManualOpStep.UpperArmMove, EManualOpStatus.Done);
                    LogService.LogShowString("等待上臂移动完成超时");
                }
            }
            else
            {
                while (timeout > 0)
                {
                    Thread.Sleep(10);
                    if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_28)
                        break;
                    timeout--;
                }
                if (timeout <= 0)
                {
                    SetStepStatus(EManualOpStep.UpperArmMoveBack, EManualOpStatus.Done);
                    LogService.LogShowString("等待上臂移动完成超时");
                }
            }

            SetStepStatus(EManualOpStep.UpperArmMove, EManualOpStatus.Done);
            return true;
        }

        /// <summary>
        /// 下手臂移动
        /// </summary>
        public bool LowerArmMove()
        {
            //判断当前是否处于搬运/清洗/上料/拉料报警的处理过程中
            bool isNeedCheckInitial = true;

            if (!AlarmManager.Instance.WaitForAlarmHandle.Wait(10))
            {
                if (AlarmManager.Instance.AlarmType == Models.EAlarmType.TransportAlarmCommon
                    || AlarmManager.Instance.AlarmType == Models.EAlarmType.CleanAlarm
                    || AlarmManager.Instance.AlarmType == Models.EAlarmType.LoadBeforeAlarm
                    || AlarmManager.Instance.AlarmType == Models.EAlarmType.PushAlarmCommon)
                {
                    isNeedCheckInitial = false;
                }
            }

            if (!Check(true, isNeedCheckInitial))
            {
                return false;
            }

            SetStepStatus(EManualOpStep.LowerArmMove, EManualOpStatus.Excuting);

            bool isMove = true;
            if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_29)
            {
                SetStepStatus(EManualOpStep.LowerArmMove, EManualOpStatus.Excuting);
            }
            else
            {
                isMove = false;
                SetStepStatus(EManualOpStep.LowerArmMoveBack, EManualOpStatus.Excuting);
            }

            SDCManager.Instance.DeviceManager.PLCControler.LowerArmMove();

            int timeout = 500;
            if (isMove)
            {
                while (timeout > 0)
                {
                    Thread.Sleep(10);
                    if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_29)
                        break;
                    timeout--;
                }

                if (timeout <= 0)
                {
                    SetStepStatus(EManualOpStep.LowerArmMove, EManualOpStatus.Done);
                    LogService.LogShowString("等待下臂移动完成超时");                  
                }
            }
            else
            {
                while (timeout > 0)
                {
                    Thread.Sleep(10);
                    if (!OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_29)
                        break;
                    timeout--;
                }
                if (timeout <= 0)
                {
                    SetStepStatus(EManualOpStep.LowerArmMoveBack, EManualOpStatus.Done);
                    LogService.LogShowString("等待下臂移动完成超时");
                }
            }

            SetStepStatus(EManualOpStep.LowerArmMove, EManualOpStatus.Done);
            return true;

        }

        /// <summary>
        ///CTS Standby
        /// </summary>
        public void CTSStandbyMove()
        {
            if (!Check(true))
            {
                return;
            }

            SetStepStatus(EManualOpStep.CTSStandby, EManualOpStatus.Excuting);

           IAxis axisCassette = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_Cassette);
            double vel = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[axisCassette.AxisIndex].Vel_0;
            double pos = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[axisCassette.AxisIndex].Pos_0;
            if (vel == 0)
            {
                LogService.LogShowString("未设置轴速度");
                SetStepStatus(EManualOpStep.CTSStandby, EManualOpStatus.Done);
                return;
            }
            axisCassette.Param.Velocity = vel;
            axisCassette.Param.Accelerate = vel * 10.0;
            axisCassette.Param.Decelerate = vel * 10.0;
            axisCassette.Param.Jerk = vel * 10.0;
            axisCassette.Param.AbsPos = pos;
            axisCassette.AbsoluteMove();
            bool ret = axisCassette.WaitPosition(60 * 1000);
            if(!ret)
            {
                LogService.LogShowString("CTS Standby 失败");
            }

            SetStepStatus(EManualOpStep.CTSStandby, EManualOpStatus.Done);

        }

        /// <summary>
        ///X轴移到上料位
        /// </summary>
        public void AxisXLoadMove()
        {
            if (!Check(true))
            {
                return;
            }

            SetStepStatus(EManualOpStep.AxisXLoadMove, EManualOpStatus.Excuting);

            IAxis axisX = SDCManager.Instance.DeviceManager.GetAxisByName(AxisName.Axis_X);
            double vel = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[axisX.AxisIndex].Vel_0;  //所有点位用的速度0
            double pos = OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[axisX.AxisIndex].Pos_1;
            if (vel == 0)
            {
                LogService.LogShowString("未设置轴速度");
                SetStepStatus(EManualOpStep.AxisXLoadMove, EManualOpStatus.Done);
                return;
            }
            axisX.Param.Velocity = vel;
            axisX.Param.Accelerate = vel * 10.0;
            axisX.Param.Decelerate = vel * 10.0;
            axisX.Param.Jerk = vel * 10.0;
            axisX.Param.AbsPos = pos;
            axisX.AbsoluteMove();
            bool ret = axisX.WaitPosition(60 * 1000);
            if (!ret)
            {
                LogService.LogShowString("X轴移动到上料位 失败");
            }

            SetStepStatus(EManualOpStep.AxisXLoadMove, EManualOpStatus.Done);

        }


        /// <summary>
        /// 手动清洗
        /// </summary>
        public bool ManualClean()
        {
            if (!Check())
            {
                return false;
            }

            if (!SDCManager.Instance.DeviceManager.PLCControler.IsCleanBlowOn())
            {
                LogService.LogShowString("清洗台无料，无法进行手动清洗");
                return false;
            }

            if (!SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.CleanIsWork)
            {
                LogService.LogShowString("清洗功能未开启");
                return false;
            }

            SetStepStatus(EManualOpStep.ManualClean, EManualOpStatus.Excuting);

            SDCManager.Instance.DeviceManager.PLCControler.SetManualClean();
            return true;
        }

        #endregion

        #region private function

        /// <summary>
        /// 创建单例对象
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)]
        private static void CreateInstance()
        {
            if (_instance is null)
            {
                _instance = new ManualOperationManager();
            }
        }

        /// <summary>
        /// 手动操作通用Check
        /// </summary>
        /// <returns>Check结果</returns>
        public bool Check(bool isArmMove = false, bool isNeedCheckInitial = true)
        {
            //if (!IsExistOtherStepStatus(out EManualOpStep step, skipstep))
            //{
            //    LogService.LogShowString($"请等待{step}单步操作结束后操作!");
            //    return false;
            //}

            if (isNeedCheckInitial)
            {
                if (!SDCManager.Instance.DeviceManager.PLCControler.IsSystemInitialized())
                {
                    LogService.LogShowString("系统未初始化");
                    return false;
                }
            }

            if (isArmMove)
            {
                if (SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Running)
                {
                    LogService.LogShowString("机台处于全自动运行中");
                    return false;
                }
            }
            else
            {
                if (SDCManager.Instance.ProcessEnter.State != Models.EnumType.ProcessState.Stop)
                {
                    LogService.LogShowString("机台处于全自动运行中");
                    return false;
                }
            }


            if (!SDCManager.Instance.DeviceManager.PLCControler.IsStageLockOn())
            {
                LogService.LogShowString("BASE盘未吸真空");
                return false;
            }

            if (SDCManager.Instance.ParamterManager.ApplyRecipeName == string.Empty)
            {
                LogService.LogShowString("当前Recipe为空");
                return false;
            }

            //if (!SDCManager.Instance.DeviceManager.PLCControler.IsTransformDoorClose())
            //{
            //    LogService.LogShowString("上料门未关好");
            //    return false;
            //}

            //if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.size.ToString() != SDCManager.Instance.ParamterManager.Parameter.SDCSizeChangeParameter.CurrentFrame.WaferSize.ToString())
            //{
            //    LogService.LogShowString("当前程式晶圆尺寸与设备不符");
            //    return false;
            //}

            ProcessCheckHelper processCheckHelper = new ProcessCheckHelper();

            if (!processCheckHelper.CheckIfCanWork())
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 确认是否存在单步操作执行中
        /// </summary>
        /// <returns>允许执行</returns>
        private bool IsExistOtherStepStatus(out EManualOpStep step, EManualOpStep skipstep = EManualOpStep.Default)
        {
            step = EManualOpStep.Default;

            var item = _manualOpMonitorList.Find(w => w.ManualOpStatus == EManualOpStatus.Excuting && 
                w.ManualOpStep != skipstep);

            if (item != null)
            {
                step = item.ManualOpStep;
                return false;
            }

            return true;
        }

        /// <summary>
        /// 设置单步操作步骤状态，若不存在则设置失败
        /// </summary>
        /// <param name="step">选择步骤</param>
        /// <param name="status">设置状态</param>
        private void SetStepStatus(EManualOpStep step, EManualOpStatus status)
        {
            var item = _manualOpMonitorList.Find(w => w.ManualOpStep == step);

            if (item != null)
            {
                item.ManualOpStatus = status;
            }
        }

        /// <summary>
        /// PLC事件监控
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        private void SDC_DATA_Struct_Block_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_162) && OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_162)
            {
                //上料动作执行结束后清空上料请求信号
                SDCManager.Instance.DeviceManager.PLCControler.SetStageAskForWafer(false);

                SetStepStatus(EManualOpStep.LoadWafer, EManualOpStatus.Done);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_163) && OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_163)
            {
                SetStepStatus(EManualOpStep.MoveToClean, EManualOpStatus.Done);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_164) && OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_164)
            {
                SetStepStatus(EManualOpStep.Clean, EManualOpStatus.Done);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_165) && OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_165)
            {
                SetStepStatus(EManualOpStep.ManualUV, EManualOpStatus.Done);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_166) && OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_166)
            {
                SetStepStatus(EManualOpStep.UnloadWafer, EManualOpStatus.Done);
                SetStepStatus(EManualOpStep.UnloadAllWafer, EManualOpStatus.Done);
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_28))
            {
                if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_28)
                {
                    SetStepStatus(EManualOpStep.UpperArmMove, EManualOpStatus.Done);
                }
                else
                {
                    SetStepStatus(EManualOpStep.UpperArmMoveBack, EManualOpStatus.Done);
                }
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_29))
            {
                if (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_29)
                {
                    SetStepStatus(EManualOpStep.LowerArmMove, EManualOpStatus.Done);
                }
                else
                {
                    SetStepStatus(EManualOpStep.LowerArmMoveBack, EManualOpStatus.Done);
                }
            }
            else if (e.PropertyName == nameof(OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_160) && OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_160)
            {
                SetStepStatus(EManualOpStep.ManualClean, EManualOpStatus.Done);
            }
        }

        #endregion

        /// <summary>
        /// 单步操作步骤
        /// </summary>
        public enum EManualOpStep
        {
            /// <summary>
            /// 装片
            /// </summary>
            LoadWafer,

            /// <summary>
            /// 晶片移动（工作台->清洗台）
            /// </summary>
            MoveToClean,

            /// <summary>
            /// 洗净
            /// </summary>
            Clean,

            /// <summary>
            /// 卸片
            /// </summary>
            UnloadWafer,

            /// <summary>
            /// 全部加工物卸片
            /// </summary>
            UnloadAllWafer,

            /// <summary>
            /// 手动UV
            /// </summary>
            ManualUV,

            /// <summary>
            /// 手动清洗
            /// </summary>
            ManualClean,

            /// <summary>
            /// 暖机
            /// </summary>
            WarmUp,

            /// <summary>
            /// 上臂移动（右—>左）
            /// </summary>
            UpperArmMove,

            /// <summary>
            /// 上臂移动（回位）
            /// </summary>
            UpperArmMoveBack,

            /// <summary>
            /// 下臂移动（左->右）
            /// </summary>
            LowerArmMove,

            /// <summary>
            /// 下臂移动（回位）
            /// </summary>
            LowerArmMoveBack,

            /// <summary>
            /// CTS Standby
            /// </summary>
            CTSStandby,

            /// <summary>
            /// X轴移动到上料位
            /// </summary>
            AxisXLoadMove,

            /// <summary>
            /// 缺省值
            /// </summary>
            Default,
        }

        /// <summary>
        /// 单步操作执行状态
        /// </summary>
        private enum EManualOpStatus
        {
            /// <summary>
            /// 待机
            /// </summary>
            Standby,

            /// <summary>
            /// 执行中
            /// </summary>
            Excuting,

            /// <summary>
            /// 已完成
            /// </summary>
            Done,
        }

        /// <summary>
        /// 手动操作步骤
        /// </summary>
        private class ManualStepItem
        {
            public EManualOpStep ManualOpStep { get; set; }

            public EManualOpStatus ManualOpStatus { get; set; } = EManualOpStatus.Standby;
        }
    }
}
