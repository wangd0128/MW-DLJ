using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MXSDC2023.UIComponent.HomePage.UC
{
    /// <summary>
    /// Voltage.xaml 的交互逻辑
    /// </summary>
    public partial class Voltage : UserControl
    {
        public Voltage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 名称
        /// </summary>
        public string Header
        {
            get { return (string)GetValue(HeaderProperty); }
            set { SetValue(HeaderProperty, value); }
        }

        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register("Header", typeof(string), typeof(Voltage), new PropertyMetadata(null));

        /// <summary>
        /// 单位
        /// </summary>
        public string Unit
        {
            get { return (string)GetValue(UnitProperty); }
            set { SetValue(UnitProperty, value); }
        }

        public static readonly DependencyProperty UnitProperty =
            DependencyProperty.Register("Unit", typeof(string), typeof(Voltage), new PropertyMetadata(null));

        /// <summary>
        /// 当前值
        /// </summary>
        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register("Value", typeof(double), typeof(Voltage), new PropertyMetadata(0.0));

        /// <summary>
        /// 最小值
        /// </summary>
        public double Minimum
        {
            get { return (double)GetValue(MinimumProperty); }
            set { SetValue(MinimumProperty, value); }
        }

        public static readonly DependencyProperty MinimumProperty =
            DependencyProperty.Register("Minimum", typeof(double), typeof(Voltage), new PropertyMetadata(0.0));

        /// <summary>
        /// 最大值
        /// </summary>
        public double Maximum
        {
            get { return (double)GetValue(MaximumProperty); }
            set { SetValue(MaximumProperty, value); }
        }

        public static readonly DependencyProperty MaximumProperty =
            DependencyProperty.Register("Maximum", typeof(double), typeof(Voltage), new PropertyMetadata(0.0));


        /// <summary>
        /// 小数位
        /// </summary>
        public int DecimalPlace
        {
            get { return (int)GetValue(DecimalPlaceProperty); }
            set { SetValue(DecimalPlaceProperty, value); }
        }

        public static readonly DependencyProperty DecimalPlaceProperty =
            DependencyProperty.Register("DecimalPlace", typeof(int), typeof(Voltage), new PropertyMetadata(0));


        /// <summary>
        /// 是否是NCS相关（进度条显示相关）
        /// </summary>
        public bool IsNCS
        {
            get { return (bool)GetValue(IsNCSProperty); }
            set { SetValue(IsNCSProperty, value); }
        }

        public static readonly DependencyProperty IsNCSProperty =
            DependencyProperty.Register("IsNCS", typeof(bool), typeof(Voltage), new PropertyMetadata(false));


    }
}
