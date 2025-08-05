using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace MXSDC2023.UIComponent.UIHelper
{

    /// <summary>
    /// 与切割状态转换
    /// </summary>
    public class PreCutStateConverter : IValueConverter
    {

        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标类型</param>
        /// <param name="parameter">参数</param>
        /// <param name="culture">系统语言</param>
        /// <returns>转换后对象</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var tempValue = (bool)value;
            return tempValue ? "预切OFF" : "预切ON";
        }

        /// <summary>
        /// 逆转换
        /// </summary>
        /// <param name="value">值</param>
        /// <param name="targetType">目标类型</param>
        /// <param name="parameter">参数</param>
        /// <param name="culture">系统语言</param>
        /// <returns>转换后对象</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
