using MXSDC2023.UIComponent.HomePage.ViewModel;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace MXSDC2023.UIComponent.UIHelper
{
    /// <summary>
    /// 底面菜单栏按钮显示控制转换
    /// </summary>
    public class DirectViewTypeToBoolConverter : IMultiValueConverter
    {

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            var result = true;
            foreach (var value in values)
            {
                if(value is bool _boolvalue)
                {
                    result &= _boolvalue;
                }
                if (value is DirectViewType _dvalue)
                {
                    result &= (_dvalue == (DirectViewType)parameter);
                }
            }
            return result;
        }


        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            bool isChecked = (bool)value;
            if (!isChecked)
            {
                return null;
            }
            return new object[] {(DirectViewType)parameter, true };
        }
    }
}
