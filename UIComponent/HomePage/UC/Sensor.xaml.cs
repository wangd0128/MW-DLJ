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
    /// Sensor.xaml 的交互逻辑
    /// </summary>
    public partial class Sensor : UserControl
    {
        public Sensor()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 名称
        /// </summary>
        public string SensorName
        {
            get { return (string)GetValue(SensorNameProperty); }
            set { SetValue(SensorNameProperty, value); }
        }

        public static readonly DependencyProperty SensorNameProperty =
            DependencyProperty.Register("SensorName", typeof(string), typeof(Sensor), new PropertyMetadata(null));

        /// <summary>
        /// 当前值
        /// </summary>
        public double CurrentValue
        {
            get { return (double)GetValue(CurrentValueProperty); }
            set { SetValue(CurrentValueProperty, value); }
        }

        public static readonly DependencyProperty CurrentValueProperty =
            DependencyProperty.Register("CurrentValue", typeof(double), typeof(Sensor), new FrameworkPropertyMetadata(0.0));


        /// <summary>
        /// 小数位
        /// </summary>
        public int DecimalPlace
        {
            get { return (int)GetValue(DecimalPlaceProperty); }
            set { SetValue(DecimalPlaceProperty, value); }
        }

        public static readonly DependencyProperty DecimalPlaceProperty =
            DependencyProperty.Register("DecimalPlace", typeof(int), typeof(Sensor), new PropertyMetadata(0));



        /// <summary>
        /// 单位
        /// </summary>
        public string ValueUnit
        {
            get { return (string)GetValue(ValueUnitProperty); }
            set { SetValue(ValueUnitProperty, value); }
        }

        public static readonly DependencyProperty ValueUnitProperty =
            DependencyProperty.Register("ValueUnit", typeof(string), typeof(Sensor), new PropertyMetadata(null));

        /// <summary>
        /// 最小值
        /// </summary>
        public double MinValue
        {
            get { return (double)GetValue(MinValueProperty); }
            set { SetValue(MinValueProperty, value); }
        }

        public static readonly DependencyProperty MinValueProperty =
            DependencyProperty.Register("MinValue", typeof(double), typeof(Sensor), new FrameworkPropertyMetadata(0.0));

        /// <summary>
        /// 最大值
        /// </summary>
        public double MaxValue
        {
            get { return (double)GetValue(MaxValueProperty); }
            set { SetValue(MaxValueProperty, value); }
        }

        public static readonly DependencyProperty MaxValueProperty =
            DependencyProperty.Register("MaxValue", typeof(double), typeof(Sensor), new PropertyMetadata(0.0));

        /// <summary>
        /// 最小限位
        /// </summary>
        public double MinLimit
        {
            get { return (double)GetValue(MinLimitProperty); }
            set { SetValue(MinLimitProperty, value); }
        }

        public static readonly DependencyProperty MinLimitProperty =
            DependencyProperty.Register("MinLimit", typeof(double), typeof(Sensor), new PropertyMetadata(0.0));

        /// <summary>
        /// 最大限位
        /// </summary>
        public double MaxLimit
        {
            get { return (double)GetValue(MaxLimitProperty); }
            set { SetValue(MaxLimitProperty, value); }
        }

        public static readonly DependencyProperty MaxLimitProperty =
            DependencyProperty.Register("MaxLimit", typeof(double), typeof(Sensor), new PropertyMetadata(0.0));
    }
}
