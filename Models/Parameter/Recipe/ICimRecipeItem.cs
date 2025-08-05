using Maxwell.SemiFramework.SecsGem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter.Recipe
{
    /// <summary>
    /// Cim配方参数扩展
    /// </summary>
    public interface ICimRecipeItem
    {
        /// <summary>
        /// 获取属性集合
        /// </summary>
        /// <returns>属性集合</returns>
        CimPorperty GetPorperties();
    }
}
