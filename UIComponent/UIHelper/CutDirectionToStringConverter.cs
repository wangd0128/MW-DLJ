using MXSDC2023.Models.EnumType;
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
    /// 切割方向enum转string
    /// </summary>
    public class CutDirectionToStringConverter : IValueConverter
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
            var tempValue = (CutDirection?)value;
            if (!tempValue.HasValue)
            {
               return "";
            }
            return tempValue.Value == CutDirection.Front ? "向前切" : "向后切";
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
