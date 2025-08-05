using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Parameters;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using MwFramework.Device;
using MwFramework.Device.Drivers;
using MwFramework.Device.Motion;
using MwFramework.DFTComponent.DataParse;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Permission;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.BLL.MwFrameworkExtension
{
    /// <summary>
    /// 行业平台移动接口实现
    /// </summary>
    public class MwSafeMotorMotion : IMwSafeMotorMotion
    {
        private SafeAxisMotion _safeAxisMotion;
        private IGroupService _gs;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="safeAxisMotion">项目轴安全移动</param>
        /// <param name="semiMotion">半自动移动</param>
        /// <param name="gs">硬件对象类</param>
        public MwSafeMotorMotion(SafeAxisMotion safeAxisMotion, IGroupService gs)
        {
            _safeAxisMotion = safeAxisMotion;
            _gs = gs;
        }

        /// <summary>
        /// 安全绝对移动
        /// </summary>
        /// <param name="axis">轴</param>
        /// <param name="position">绝对位置</param>
        /// <param name="block">是否需要等待轴到位</param>
        public void SafeAbsoluteMove(IAxis axis, double position, bool block = true)
        {
            _safeAxisMotion.SafeAbsoluteMove(axis, position, block);
        }


        /// <summary>
        /// 安全绝对移动
        /// </summary>
        /// <param name="axis">轴</param>
        /// <param name="position">相对距离</param>
        /// <param name="block">是否需要阻塞</param>
        public void SafeRelativeMove(IAxis axis, double position, bool block = true)
        {
            _safeAxisMotion.SafeRelativeMove(axis, position, block);
            IoC.Get<KerfAndTargetPermissionChecker>().Add(KerfAndTargetPermissionType.AxisOperate);
        }

 
        public void SafeJog(IAxis rm, Dir dir, bool flag = true)
        {
            _safeAxisMotion.SafeJog(rm, dir, flag);
        }

       
    }
}
