using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace MXSDC2023.UIComponent.UIHelper
{
    public class RangeCheckMultiConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 3 &&
                values[0] is double value &&
                values[1] is double rangeMin &&
                values[2] is double rangeMax)
            {
                if ((double)values[1] == double.MinValue)
                {
                    return value <= rangeMax;
                }
                else if ((double)values[2] == double.MaxValue)
                {
                    return value >= rangeMin;
                }
                else
                {
                    return value >= rangeMin && value <= rangeMax;
                }
            }
            return false;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
