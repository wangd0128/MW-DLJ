using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Common
{
    /// <summary>
    /// 参数比较辅助类
    /// </summary>
    public static class ValueCompareHelper
    {
        public static bool DoubleEqualityCompare(double x, double y, double allowableOffset = 0.000001)
        {
            double offset = Math.Abs(x - y);

            if (offset >= allowableOffset)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
