using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.ProcessData;
using System;
using System.ComponentModel;

namespace MXSDC2023.BLL.Process
{
    /// <summary>
    /// 此流程用作全自动运行过程中的手动对位的自动对位以及重新制作完模板后的流程校验
    /// </summary>
    public class ProcessAlignMotion : ProcessMotion
    {
        /// <summary>
        /// 开始对位校验
        /// </summary>
        /// <param name="processOpType">父流程状态</param>
        /// <returns>true:正常执行 false:异常执行</returns>
        public bool StartAlignVertify(ProcessOpType processOpType = ProcessOpType.StandBy, bool isNeedResetData = true)
        {
            if (State != ProcessState.Stop)
            {
                string opStr = AttributeHelper.GetAttributeFromObj<DescriptionAttribute>(ProcessOpType.AlignVertify).Description;

                //运行中
                LogService.LogShowString($"{opStr}正在执行中，请先执行终止动作！");
                return true;
            }

            try
            {
                if (isNeedResetData)
                {
                    var procesTempData = IoC.Get<ProcessTempData>();
                    procesTempData.Reset();
                }

                return Start(ProcessOpType.AlignVertify, processOpType);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
        }

        /// <summary>
        /// 目标识别验证暂停
        /// </summary>
        public void AlignVertifyPause()
        {
            if (State != ProcessState.Running)
            {
                return;
            }

            LogicalPause();
        }

        /// <summary>
        /// 目标识别验证继续
        /// </summary>
        /// <param name="isPLCAlarmHandle">是否为ErrorRecovery处理PLC报警</param>
        /// <returns>
        /// true : 继续
        /// <br/>
        /// false: 不继续
        /// </returns>
        public bool AlignVertifyContinue(bool isPLCAlarmHandle = false)
        {
            if (State == ProcessState.Pause || isPLCAlarmHandle)
            {
                //继续流程时需判断上料门是否位于锁定状态
                if (!_deviceManager.PLCControler.IsLoadDoorClosed())
                {
                    LogService.LogShowString("上料门未关闭，请关闭上料门后继续");
                    return false;
                }

                if (_deviceManager.PLCControler.IsAlarmOrWarning())
                {
                    LogService.LogShowString("设备存在报警，无法继续对准！");
                    return false;
                }

                State = ProcessState.Running;

                _deviceManager.PLCControler.SignalLampControler.ResetStatus();

                //FullProcessStateChanged?.Invoke(ProcessState.Running);
                _stepSolver.Continue();
                _processTempData.PauseResetEvent.Set("default");

                _isLogicalPauseFlag = false;

                return true;
            }

            return true;
        }
    }
}
