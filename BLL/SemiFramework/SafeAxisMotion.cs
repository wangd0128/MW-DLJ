using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Parameters;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Permission;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.BLL.SemiFramework
{
    /// <summary>
    /// 行业平台移动接口实现
    /// </summary>
    [Export(typeof(ISafeMotorMotion))]
    public class SafeMotorMotion : ISafeMotorMotion
    {
        private SemiMotion _semiMotion;
        private SafeAxisMotion _safeAxisMotion;
        private IGroupService _gs;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="safeAxisMotion">项目轴安全移动</param>
        /// <param name="semiMotion">半自动移动</param>
        /// <param name="gs">硬件对象类</param>
        public SafeMotorMotion(SafeAxisMotion safeAxisMotion, SemiMotion semiMotion, IGroupService gs)
        {
            _semiMotion = semiMotion;
            _safeAxisMotion = safeAxisMotion;
            _gs = gs;
        }

        /// <summary>
        /// 安全绝对移动
        /// </summary>
        /// <param name="axis">轴</param>
        /// <param name="position">绝对位置</param>
        /// <param name="block">是否需要等待轴到位</param>
        public void SafeAbsoluteMove(IAxis axis, double position, bool block = true, bool IsCheckAutoFocus = true)
        {
            CheckEMO();

            _safeAxisMotion.SafeAbsoluteMove(axis, position, block, IsCheckAutoFocus);
            IoC.Get<KerfAndTargetPermissionChecker>().Add(KerfAndTargetPermissionType.AxisOperate);
        }

        /// <summary>
        /// 安全移动至轴焦点位置
        /// </summary>
        /// <param name="cameraId">相机ID</param>
        /// <param name="isSharpen">是否为磨刀</param>
        /// <param name="inRecipe">是否在配方内</param>
        /// <param name="block">是否需要等待轴到位</param>
        public void SafeMoveToCameraFocus(string cameraId, FocusType focusType = FocusType.Normal, bool inRecipe = false, bool block = true)
        {
            CheckEMO();

            _semiMotion.MoveToCameraFocusPos(cameraId, focusType, inRecipe, block, true);
        }


        public double GetCameraFocusPos(string cameraId)
        {
            try
            {
                return _semiMotion.GetCameraFocusPos(cameraId, FocusType.Normal, false);
            }
            catch(Exception ex)
            {
                LoggerProxyService.Instance.LoggerException(ex);
            }
            return 0;
        }

        /// <summary>
        /// 安全绝对移动
        /// </summary>
        /// <param name="axis">轴</param>
        /// <param name="position">相对距离</param>
        /// <param name="block">是否需要阻塞</param>
        public void SafeRelativeMove(IAxis axis, double position, bool block = true)
        {
            CheckEMO();

            _safeAxisMotion.SafeRelativeMove(axis, position, block);
        }

        /// <summary>
        /// 设置轴速度参数
        /// </summary>
        /// <param name="axis">轴</param>
        /// <param name="speedConfig">速度参数配置</param>
        public void SetMotionParam(IAxis axis, SpeedConfigItem speedConfig)
        {
            _safeAxisMotion.SetSpeed(axis, speedConfig.Speed);
        }

        /// <summary>
        /// 同步切换相机
        /// </summary>
        /// <param name="sourceCamID">原相机</param>
        /// <param name="targetCamID">目标相机</param>
        /// <param name="isInRecipe">是否在配方界面</param>
        /// /// <param name="isSharpen">是否为磨刀</param>
        /// <param name="block">是否需要等待轴到位</param>
        /// <param name="isNeedChangeFocus">是否需要改变焦点</param>
        public void SyncSafeChangeCamera(string sourceCamID, string targetCamID, bool isInRecipe = false, FocusType focusType = FocusType.Normal, bool block = true, bool isNeedChangeFocus = true)
        {
            CheckEMO();

            HardwareDevice sourceDevice = _gs.Devices.Find(w => w.Camera.Id == sourceCamID);

            IAxis axisX = sourceDevice.AxisX;
            IAxis axisY = sourceDevice.AxisY;
            IAxis axisZ = sourceDevice.AxisZ;

            bool axisEnable = DeviceManager.Instance.AxisCheck((AxisName)int.Parse(axisX.AxisPO.ID), (AxisName)int.Parse(axisY.AxisPO.ID), (AxisName)int.Parse(axisZ.AxisPO.ID));

            if (!axisEnable)
            {
                throw new Exception($"{axisX.Name}、{axisY.Name}、{axisZ.Name}轴状态异常，请确认后重试。");
            }

            bool isLowToHigh = true;

            if (sourceCamID == DeviceManager.Instance.Camera_Low.Id)
            {
                isLowToHigh = true;
            }
            else
            {
                isLowToHigh = false;
            }

            Point currentPoint = new Point(axisX.State.ActualPos, axisY.State.ActualPos);

            Point newRulerPoint = Algorithm.Instance.ConvertCamPoint(sourceCamID, targetCamID, currentPoint, isLowToHigh);

            if (Math.Abs(axisX.State.ActualPos - newRulerPoint.X) > 0.005)
            {
                SafeAbsoluteMove(axisX, newRulerPoint.X, false);
            }

            if (Math.Abs(axisY.State.ActualPos - newRulerPoint.Y) > 0.005)
            {
                SafeAbsoluteMove(axisY, newRulerPoint.Y, false);
            }

            if (isNeedChangeFocus)
            {
                 SafeMoveToCameraFocus(targetCamID, focusType, isInRecipe, false);
            }

            if (block)
            {
                if (Math.Abs(axisX.State.ActualPos - newRulerPoint.X) > 0.005)
                {
                    axisX.WaitPosition(2 * 1000);
                }

                if (Math.Abs(axisY.State.ActualPos - newRulerPoint.Y) > 0.005)
                {
                    axisY.WaitPosition(2 * 1000);
                }

                if (isNeedChangeFocus)
                {
                    axisZ.WaitPosition(2 * 1000);
                }
            }
        }

        /// <summary>
        /// 检测软急停状态
        /// </summary>
        private void CheckEMO()
        {
            if (AlarmManager.Instance.IsInEMO)
            {
                throw new Exception("设备软急停中");
            }
        }
    }
}
