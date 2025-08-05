using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace MXSDC2023.UIComponent.UIHelper
{
    /// <summary>
    /// bool to brush的转换器
    /// </summary>
    public class BoolToBrushConverter : DependencyObject, IValueConverter
    {
        public static readonly BoolToBrushConverter Instance;

        public static readonly BoolToBrushConverter InverseInstance;

        /// <summary>
        /// True对应的Brush
        /// </summary>
        public Brush TrueBrush
        {
            get
            {
                return (Brush)GetValue(TrueBrushProperty);
            }
            set
            {
                SetValue(TrueBrushProperty, value);
            }
        }

        /// <summary>
        /// False对应的Brush
        /// </summary>
        public Brush FalseBrush
        {
            get
            {
                return (Brush)GetValue(FalseBrushProperty);
            }
            set
            {
                SetValue(FalseBrushProperty, value);
            }
        }

        public static readonly DependencyProperty TrueBrushProperty = DependencyProperty.Register("TrueBrush", typeof(Brush), typeof(BoolToBrushConverter), null);
        public static readonly DependencyProperty FalseBrushProperty = DependencyProperty.Register("FalseBrush", typeof(Brush), typeof(BoolToBrushConverter), null);

        static BoolToBrushConverter()
        {
            Instance = new BoolToBrushConverter();
            InverseInstance = new BoolToBrushConverter();
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool flag;

            if (value == null)
            {
                flag = false;
            }
            else if (value is bool)
            {
                flag = (bool)value;
            }
            else
            {
                flag = false;
            }

            return flag ? TrueBrush : FalseBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (targetType != typeof(bool))
            {
                throw new ArgumentException("Can't ConvertBack on BoolToBrushConverter when TargetType is not bool");
            }
            if (!(value is Brush))
            {
                return null;
            }
            Brush style = (Brush)value;
            if (style == TrueBrush)
            {
                return true;
            }
            if (style == FalseBrush)
            {
                return false;
            }
            return null;
        }
    }
}
