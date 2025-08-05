using Maxwell.SemiFramework.Data.Common;
using MaxwellFramework.Core.Events;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.ParameterOperator
{
    public static class RecipeParameterExtension
    {
        /// <summary>
        /// 系统参数部分参数更新
        /// </summary>
        /// <param name="sender">原</param>
        /// <param name="other">目标</param>
        public static void UpdatePartRecipeParameter(this IRecipeParameter sender, IRecipeParameter other)
        {
            try
            {
                LogService.LogParameterChange(true);

                sender.DeepCloneRecipeProperties(other);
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
