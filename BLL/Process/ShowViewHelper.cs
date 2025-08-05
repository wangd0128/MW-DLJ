using MaxwellFramework.Core.Attributes;
using MaxwellFramework.Core.Common;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process
{
    /// <summary>
    /// 流程显示页面辅助类型
    /// </summary>
    [Singleton]
    public class ShowViewHelper
    {
        #region Fields

        #endregion

        #region Porpertys

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public ShowViewHelper()
        {
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 显示页面
        /// </summary>
        /// <param name="pathName">页面名称</param>
        /// <param name="status">状态切换，null不切换</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public void ShowViewDialog(string pathName, SignalStatus? status)
        {
            try
            {
                if (status.HasValue)
                {
                    //DeviceManager.Instance.PLCControler.SignalLampControler.SetStatus(status.Value, false);
                }

                ManualResetEventSlim manualReset = new ManualResetEventSlim(false);

                //需要等待报警页面处理结束以及等待报警页面返回结果
                RouterHelper.Push(pathName, manualReset);
                manualReset.Wait();
                return;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (status.HasValue)
                {
                    DeviceManager.Instance.PLCControler.SignalLampControler.ResetStatus();
                }
            }
        }

        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion
    }
}
