using MwFramework.ManagerService;
using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.ParameterOperator
{
    /// <summary>
    /// 系统参数扩展
    /// </summary>
    public static class SystemParameterExtension
    {
        /// <summary>
        /// 系统参数部分参数更新
        /// </summary>
        /// <param name="sender">原</param>
        /// <param name="other">目标</param>
        public static void UpdatePartParameter(this IParameterItem sender, IParameterItem other)
        {
            try
            {
                LogService.LogParameterChange(true);
                sender.CopyValue(other);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                LogService.LogParameterChange(false);
            }
        }
    }
}
