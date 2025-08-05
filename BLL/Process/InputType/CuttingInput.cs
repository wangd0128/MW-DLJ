using Maxwell.SemiFramework.Data.SemiTermDef;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.ProcessData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.InputType
{
    /// <summary>
    /// 切割入口流程参数
    /// </summary>
    public class CuttingEnterInput
    {
      
        /// <summary>
        /// 切割类型
        /// </summary>
        public CutActionType CutActionType { get; private set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="cutOrSharpen">切割Or磨刀</param>
        /// <param name="cutOrderList">待切割CH集合</param>
        public CuttingEnterInput(CutActionType cutOrSharpen, List<EChannelType> cutOrderList)
        {
            CutActionType = cutOrSharpen;
        }
    }

    /// <summary>
    /// 切割输入参数
    /// </summary>
    public class CuttingInput
    {
        /// <summary>
        /// true:切割；false:磨刀
        /// </summary>
        public CutActionType CutActionType { get; private set; }

        /// <summary>
        /// true:继续切割 false:正常切割
        /// </summary>
        public bool ContinueCut { get; private set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="cutActionType">切割Or磨刀</param>
        /// <param name="continueCut">继续切割/新切割</param>
        public CuttingInput(CutActionType cutActionType, bool continueCut)
        {
            CutActionType = cutActionType;
            ContinueCut = continueCut;
        }
    }
}
