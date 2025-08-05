using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MXSDC2023.Common;

namespace MXSDC2023.UIComponent.HomePage.Events
{
    /// <summary>
    /// 刷新历史曲线图事件
    /// </summary>
    public class RefreshGraphDataEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 曲线图曲线源集合
        /// </summary>
        public List<GraphDataItem> GraphDataList { get; private set; }

        /// <summary>
        /// initialize function
        /// </summary>
        /// <param name="graphDataList">曲线图曲线源集合</param>
        public RefreshGraphDataEventArgs(List<GraphDataItem> graphDataList)
        {
            GraphDataList = graphDataList;
        }
    }

    /// <summary>
    /// 曲线图单条曲线源
    /// </summary>
    public class GraphDataItem
    {
        /// <summary>
        /// 绘制曲线图对应颜色
        /// </summary>
        public string ColorStr { get; private set; }

        /// <summary>
        /// 曲线图数据集合
        /// </summary>
        public List<Tuple<DateTime?, double>> GraphDataList { get; private set; }

        /// <summary>
        /// initialize function
        /// </summary>
        /// <param name="colorStr">绘制曲线图对应颜色</param>
        /// <param name="graphDataList">曲线图数据集合</param>
        public GraphDataItem(string colorStr, List<Tuple<DateTime?, double>> graphDataList)
        {
            ColorStr = colorStr;
            GraphDataList = graphDataList;
        }
    }
}
