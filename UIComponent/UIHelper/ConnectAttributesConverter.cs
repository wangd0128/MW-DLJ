using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace MXSDC2023.UIComponent.UIHelper
{
    public class ConnectAttributesConverter : DependencyObject, IMultiValueConverter
    {
        /// <summary>
        /// StringFormat
        /// </summary>
        public string StringFormat
        {
            get
            {
                return (string)GetValue(StringFormatProperty);
            }
            set
            {
                SetValue(StringFormatProperty, value);
            }
        }

        public static readonly DependencyProperty StringFormatProperty = DependencyProperty.Register("StringFromat", typeof(string), typeof(ConnectAttributesConverter), null);

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2)
            {
                if (double.TryParse(values[0].ToString(), out double value1))
                {
                    if(double.TryParse(values[1].ToString(), out double value2))
                    {
                        string value1Str = value1.ToString(StringFormat);
                        string value2Str = value2.ToString(StringFormat);

                        return $"{value1Str}/{value2Str}";
                    }
                }
            }

            return string.Empty;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
