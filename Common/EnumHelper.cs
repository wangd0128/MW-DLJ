using MXSDC2023.Models.EnumType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Common
{
    public static class EnumHelper
    {
        public static IEnumerable<T> GetFilteredValues<T>(params T[] excludeValues) where T : Enum
        {
            return Enum.GetValues(typeof(T)).Cast<T>().Except(excludeValues);
        }


        public static IEnumerable<ErrerCountermeasure2> GetErrerCountermeasureValues()
        {
            return GetFilteredValues<ErrerCountermeasure2>(ErrerCountermeasure2.Precut);
        }
    }
}
