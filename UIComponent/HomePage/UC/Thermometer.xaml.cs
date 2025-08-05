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
    /// Thermometer.xaml 的交互逻辑
    /// </summary>
    public partial class Thermometer : UserControl
    {
        public Thermometer()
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
            DependencyProperty.Register("Header", typeof(string), typeof(Thermometer), new PropertyMetadata(null));

        /// <summary>
        /// 单位
        /// </summary>
        public string Unit
        {
            get { return (string)GetValue(UnitProperty); }
            set { SetValue(UnitProperty, value); }
        }

        public static readonly DependencyProperty UnitProperty =
            DependencyProperty.Register("Unit", typeof(string), typeof(Thermometer), new PropertyMetadata(null));

        /// <summary>
        /// 当前值
        /// </summary>
        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register("Value", typeof(double), typeof(Thermometer), new PropertyMetadata(0.0));

        /// <summary>
        /// 最小值
        /// </summary>
        public double Minimum
        {
            get { return (double)GetValue(MinimumProperty); }
            set { SetValue(MinimumProperty, value); }
        }

        public static readonly DependencyProperty MinimumProperty =
            DependencyProperty.Register("Minimum", typeof(double), typeof(Thermometer), new PropertyMetadata(0.0));

        /// <summary>
        /// 最大值
        /// </summary>
        public double Maximum
        {
            get { return (double)GetValue(MaximumProperty); }
            set { SetValue(MaximumProperty, value); }
        }

        public static readonly DependencyProperty MaximumProperty =
            DependencyProperty.Register("Maximum", typeof(double), typeof(Thermometer), new PropertyMetadata(0.0));



        /// <summary>
        /// 阈值最小值高度
        /// </summary>
        public double RangeMinHeight
        {
            get { return (double)GetValue(RangeMinHeightProperty); }
            set { SetValue(RangeMinHeightProperty, value); }
        }

        public static readonly DependencyProperty RangeMinHeightProperty =
            DependencyProperty.Register("RangeMinHeight", typeof(double), typeof(Thermometer), new PropertyMetadata(0.0));


        /// <summary>
        /// 阈值最小值
        /// </summary>
        public double RangeMin
        {
            get { return (double)GetValue(RangeMinProperty); }
            set { SetValue(RangeMinProperty, value); }
        }

        public static readonly DependencyProperty RangeMinProperty =
            DependencyProperty.Register("RangeMin", typeof(double), typeof(Thermometer), new PropertyMetadata(double.MinValue, OnRangeMinChanged));

        private static void OnRangeMinChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Thermometer control = d as Thermometer;
            ProgressBar pb = control.FindVisualChild<ProgressBar>((DependencyObject)control.Content);
            if (e.NewValue != null)
            {
                control.RangeMinHeight = control.HeightConversion(pb.Height, control.Maximum, (double)e.NewValue);
            }
        }


        /// <summary>
        /// 阈值最大值高度
        /// </summary>
        public double RangeMaxHeight
        {
            get { return (double)GetValue(RangeMaxHeightProperty); }
            set { SetValue(RangeMaxHeightProperty, value); }
        }

        public static readonly DependencyProperty RangeMaxHeightProperty =
            DependencyProperty.Register("RangeMaxHeight", typeof(double), typeof(Thermometer), new PropertyMetadata(0.0));




        /// <summary>
        /// 阈值最大值
        /// </summary>
        public double RangeMax
        {
            get { return (double)GetValue(RangeMaxProperty); }
            set { SetValue(RangeMaxProperty, value); }
        }

        public static readonly DependencyProperty RangeMaxProperty =
            DependencyProperty.Register("RangeMax", typeof(double), typeof(Thermometer), new PropertyMetadata(double.MaxValue, OnRangeMaxChanged));

        private static void OnRangeMaxChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Thermometer control = d as Thermometer;
            ProgressBar pb = control.FindVisualChild<ProgressBar>((DependencyObject)control.Content);
            if (e.NewValue != null)
            {
                control.RangeMaxHeight = control.HeightConversion(pb.Height, control.Maximum, (double)e.NewValue);
            }
        }


        /// <summary>
        /// 查询子控件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="parent"></param>
        /// <returns></returns>
        private T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);

                if (child is T)
                {
                    return (T)child;
                }

                T result = FindVisualChild<T>(child);

                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }



        /// <summary>
        /// 将数值转化成实际高度
        /// </summary>
        /// <param name="totalHeight">总长</param>
        /// <param name="value">数值</param>
        /// <returns>实际高度</returns>
        private double HeightConversion(double totalHeight, double maxValue, double value)
        {
            return totalHeight * value / maxValue;
        }
    }
}
