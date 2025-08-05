using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Recipe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.BLL.MotionHelper
{
    /// <summary>
    /// 流程运行基本环境检查
    /// </summary>
    public class MotionBaseCheck
    {
        /// <summary>
        /// 构造器
        /// </summary>
        public MotionBaseCheck()
        {
            _deviceManager = DeviceManager.Instance;
        }

        #region Private Fields

        private DeviceManager _deviceManager;

        #endregion

        /// <summary>
        /// 流程运行状态检查
        /// </summary>
        /// <returns>能否运行？</returns>
        public bool Check()
        {
            if (_deviceManager.PLCControler.IsAlarmOrWarning())
            {
                LogService.LogShowString("请先清除报警!");
                return false;
            }

            if (!_deviceManager.PLCControler.IsStageLockOn())
            {
                LogService.LogShowString("加工盘未吸真空");
                return false;
            }

            if (!_deviceManager.PLCControler.IsStageVacuumOn())
            {
                LogService.LogShowString("加工物未吸真空");
                return false;
            }

            if (!_deviceManager.PLCControler.IsCutSafeState(true))
            {
                LogService.LogShowString("切割安全门打开，请关闭后重试!");
                return false;
            }

            if (!_deviceManager.PLCControler.IsLoadDoorClosed())
            {
                LogService.LogShowString("上料门打开，请关闭后重试!");
                return false;
            }

            if (!_deviceManager.PLCControler.IsSystemInitialized())
            {
                LogService.LogShowString("系统未初始化");
                return false;
            }

            return true;
        }
    }
}
