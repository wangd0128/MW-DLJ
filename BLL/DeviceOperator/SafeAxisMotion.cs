using LiveCharts.Wpf;
using Maxwell.SemiFramework.Models.CommonAction;
using MaxWellData;
using MaxwellFramework.Core.Attributes;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.Device.Drivers;
using MwFramework.Device.Motion;
using MwFramework.ManagerService;
using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.DeviceOperator
{
    [Singleton]
    public class SafeAxisMotion
    {
        private IGroupService _groupService;

        private IParamList _paramList;

        private AutoFocusAction _autoFocusAction;

        /// <summary>
        /// initialize function
        /// </summary>
        /// <param name="groupService">硬件集合</param>
        public SafeAxisMotion(IGroupService groupService, IParameterManager paraManager)
        {
            _groupService = groupService;
            _paramList = paraManager as IParamList;
            _autoFocusAction = TaskManager.Instance.GetIntance(typeof(AutoFocusAction)) as AutoFocusAction;
        }

        /// <summary>
        /// 设定轴速度
        /// </summary>
        /// <param name="axis">轴</param>
        /// <param name="vel">速度值</param>
        public void SetSpeed(IAxis axis, double vel)
        {
            AxisName axisName = (AxisName)axis.AxisIndex;
            if (axisName == AxisName.Axis_Z_1 || axisName == AxisName.Axis_Z_2)
            {
                axis.Param.Velocity = vel;
                axis.Param.Accelerate = vel * 5;
                axis.Param.Decelerate = vel * 5;
                axis.Param.Jerk = vel * 150;
                return;
            }
            axis.Param.Velocity = vel;
            axis.Param.Accelerate = vel * 10;
            axis.Param.Decelerate = vel * 10;
            axis.Param.Jerk = vel * 100;
        }

        public void SafeJog(IAxis rm, Dir dir, bool flag = true)
        {
            if (flag)
            {
                CheckDoor();
                CheckHome(rm);
                CanAxisUse(rm);
            }

            rm.JogStart(dir, flag);
        }

        /// <summary>
        /// 轴绝对运动
        /// </summary>
        /// <param name="axis">轴类型</param>
        /// <param name="position">位置值</param>
        /// <param name="block">是否阻塞</param>
        public void SafeAbsoluteMove(IAxis axis, double position, bool block, bool IsCheckAutoFocus = true, double? vel = null)
        {
            //设置速度时选择轴移动参数界面设置的速度 获取点位0所对应的速度进行设置
            MotionPositionParameter motionParameter = _paramList.GetParameter<MotionPositionParameter>();
            var items = PositionService.GetPosItem(axis, motionParameter);
            if (vel == null)
            {
                if (items != null && items.Count > 0)
                {
                    axis.Param.Velocity = items[0].Velocity;
                }
                else
                {
                    axis.Param.Velocity = axis.PO.GetCardSettingPO().MovePara.Velocity;
                }
            }
            else
            {
                axis.Param.Velocity = vel.Value;
            }
            CheckDoor();
            CanAxisUse(axis, IsCheckAutoFocus);
            CheckLimit(axis, position, true);

            axis.Param.AbsPos = position;
            axis.AbsoluteMove();

            LogService.LogDebugInfo($"{axis.Name} 开始绝对位置移动 命令位置{position}");
            if (block)
            {
                if (!axis.WaitPosition(60 * 1000))
                {
                    LogService.LogShowString($"{axis.Name}运动到位超时");
                }
            }
           
        }

        /// <summary>
        /// 轴相对运动
        /// </summary>
        /// <param name="axis">轴类型</param>
        /// <param name="position">位置值</param>
        /// <param name="block">是否阻塞</param>
        public void SafeRelativeMove(IAxis axis, double position, bool block)
        {
            //设置速度时选择轴移动参数界面设置的速度 获取点位0所对应的速度进行设置
            MotionPositionParameter motionParameter = _paramList.GetParameter<MotionPositionParameter>();
            var items = PositionService.GetPosItem(axis, motionParameter);

            if (items != null && items.Count > 0)
            {
                axis.Param.Velocity = items[0].Velocity;
            }
            else
            {
                axis.Param.Velocity = axis.PO.GetCardSettingPO().MovePara.Velocity;
            }
            CheckDoor();
            CanAxisUse(axis);
            CheckLimit(axis, position, false);

            axis.Param.IncPos = position;
            axis.RelativeMove();

            LogService.LogDebugInfo($"{axis.Name} 开始相对位置移动 命令位置{position}");
            if (block)
            {
                if (!axis.WaitPosition(60 * 1000))
                {
                    LogService.LogShowString($"{axis.Name}运动到位超时");
                }
            }
        }

        public void CheckDoor()
        {
            //if (!DeviceManager.Instance.PLCControler.IsCutSafeState(false))
            //{
            //    throw new Exception("切割安全门打开，请关闭后重试");
            //}

            //if (!DeviceManager.Instance.PLCControler.IsLoadDoorClosed(false))
            //{
            //    throw new Exception("上料门打开，请关闭后重试");
            //}
        }

        public void CheckHome(IAxis rm)
        {
            if (rm.PO.HomeMode == HomeMode.HOME_MODE_NO_HOME || rm.State.AlreadyHome)
            {
                return;
            }

            throw new Exception($"{rm.Name}未回零");
        }

        /// <summary>
        /// 轴是否可用
        /// </summary>
        /// <param name="axis">轴</param>
        public void CanAxisUse(IAxis axis, bool IsCheckAutoFocus = true)
        {
            AxisState astate = axis.State;
            if (!astate.Servo)
            {
                throw new Exception(string.Format("{0}未上使能", axis.Name));
            }

            if (!astate.AlreadyHome)
            {
                throw new Exception(string.Format("{0}未回零", axis.Name));
            }
            if (IsCheckAutoFocus)
            {
                if (!_autoFocusAction.IsFinish)
                {
                    throw new Exception("自动对焦执行中");
                }
            }
            //每次轴移动前均会下发轴速度 故不再校验轴速度
            axis.CheckVelocity();

            int count = 100;
            while (count > 0)
            {
                if (astate.Moving)
                {
                    Thread.Sleep(50);
                }
                else
                {
                    break;
                }

                count--;
            }

            if (astate.Moving)
            {
                throw new Exception(string.Format("{0}轴正在移动", axis.Name));
            }
        }

        /// <summary>
        /// 软限位检查
        /// </summary>
        /// <param name="rm">轴</param>
        /// <param name="pos">位置值</param>
        /// <param name="isAbsolute">true:绝对定位 false:相对定位</param>
        private void CheckLimit(IAxis rm, double pos, bool isAbsolute)
        {
            try
            {
                double mel = 0d;
                double plus = 0d;

                rm.GetSoftMel(ref mel);
                rm.GetSoftPel(ref plus);

                if (!isAbsolute)
                {
                    var cpos = GetAxisCurrentPos(rm);
                    pos = cpos + pos;
                }

                if (mel - pos > 0.001)
                {
                    throw new Exception(string.Format("目标位置：{0}，负极限位置：{1}", pos, mel));
                }

                if (plus - pos < -0.001)
                {
                    throw new Exception(string.Format("目标位置：{0}，正极限位置：{1}", pos, plus));
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        /// <summary>
        /// 获取轴的当前点位
        /// </summary>
        /// <param name="axis">轴</param>
        /// <param name="isVisit">true:主动访问 false:被动访问</param>
        /// <returns>当前位置</returns>
        public double GetAxisCurrentPos(IAxis axis, bool isVisit = true)
        {
            if (axis != null)
            {
                if (isVisit)
                {
                    return axis.GetPositionImmediate();
                }
                else
                {
                    return axis.State.ActualPos;
                }
            }

            throw new Exception($"获取轴当前点位异常,轴为Null;类{this.GetType().Name}");
        }

        /// <summary>
        /// 读取轴原点位置
        /// </summary>
        /// <param name="axisName">轴名称</param>
        /// <returns>位置</returns>
        public double GetAxisHomePos(AxisName axisName)
        {
            return double.Parse(OrmonDataManager.SDC_AXIS_MotionPAR.SDC_AXIS_MotionPAR_Struct_Block.ListOfAxisMotionPara[(int)axisName].ReadPropertyByName("Pos_0").ToString());
        }

    }
}
