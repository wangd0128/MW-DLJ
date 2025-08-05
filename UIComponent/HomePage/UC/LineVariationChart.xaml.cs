using LiveCharts;
using MwFramework.Controls.UIControl;
using MwFramework.ManagerService;
using MXSDC2023.Models.Parameter;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// LineVariationChart.xaml 的交互逻辑
    /// </summary>
    public partial class LineVariationChart : UserControl
    {
        public LineVariationChart()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 当前值
        /// </summary>
        public double Curvalue
        {
            get { return (double)GetValue(CurvalueProperty); }
            set { SetValue(CurvalueProperty, value); }
        }

        public static readonly DependencyProperty CurvalueProperty =
            DependencyProperty.Register("Curvalue", typeof(double), typeof(LineVariationChart), new PropertyMetadata(0.0));


        /// <summary>
        /// 缓存的测量数据
        /// </summary>
        public  ObservableCollection<LineSeries>  ChartValuesList
        {
            get { return (ObservableCollection<LineSeries>)GetValue(ChartValuesListProperty); }
            set { SetValue(ChartValuesListProperty, value); }
        }

        public static readonly DependencyProperty ChartValuesListProperty =
            DependencyProperty.Register("ChartValuesList", typeof(ObservableCollection<LineSeries>), typeof(LineVariationChart), new PropertyMetadata(null));

        /// <summary>
        /// 时间格式化器
        /// </summary>
        public Func<double, string> DateTimeFormatter
        {
            get { return (Func<double, string>)GetValue(DateTimeFormatterProperty); }
            set { SetValue(DateTimeFormatterProperty, value); }
        }

        public static readonly DependencyProperty DateTimeFormatterProperty =
            DependencyProperty.Register("DateTimeFormatter", typeof(Func<double, string>), typeof(LineVariationChart), new PropertyMetadata(null));

        /// <summary>
        /// X轴最大
        /// </summary>
        public double AxisXMax
        {
            get { return (double)GetValue(AxisXMaxProperty); }
            set { SetValue(AxisXMaxProperty, value); }
        }

        public static readonly DependencyProperty AxisXMaxProperty =
            DependencyProperty.Register("AxisXMax", typeof(double), typeof(LineVariationChart), new PropertyMetadata(0.0));


        /// <summary>
        /// X轴最小
        /// </summary>
        public double AxisXMin
        {
            get { return (double)GetValue(AxisXMinProperty); }
            set { SetValue(AxisXMinProperty, value); }
        }

        public static readonly DependencyProperty AxisXMinProperty =
            DependencyProperty.Register("AxisXMin", typeof(double), typeof(LineVariationChart), new PropertyMetadata(0.0));


        /// <summary>
        /// Y 轴上每个数据的等距跳变（时）长
        /// </summary>
        public double AxisStep
        {
            get { return (double)GetValue(AxisStepProperty); }
            set { SetValue(AxisStepProperty, value); }
        }

        public static readonly DependencyProperty AxisStepProperty =
            DependencyProperty.Register("AxisStep", typeof(double), typeof(LineVariationChart), new PropertyMetadata(10.0));

        /// <summary>
        /// Y轴最大
        /// </summary>
        public double AxisYMax
        {
            get { return (double)GetValue(AxisYMaxProperty); }
            set { SetValue(AxisYMaxProperty, value); }
        }

        public static readonly DependencyProperty AxisYMaxProperty =
            DependencyProperty.Register("AxisYMax", typeof(double), typeof(LineVariationChart), new PropertyMetadata(0.0));


        /// <summary>
        /// Y轴最小
        /// </summary>
        public double AxisYMin
        {
            get { return (double)GetValue(AxisYMinProperty); }
            set { SetValue(AxisYMinProperty, value); }
        }

        public static readonly DependencyProperty AxisYMinProperty =
            DependencyProperty.Register("AxisYMin", typeof(double), typeof(LineVariationChart), new PropertyMetadata(0.0));



        /// <summary>
        /// 单位
        /// </summary>
        public double AxisUnit
        {
            get { return (double)GetValue(AxisUnitProperty); }
            set { SetValue(AxisUnitProperty, value); }
        }

        public static readonly DependencyProperty AxisUnitProperty =
            DependencyProperty.Register("AxisUnit", typeof(double), typeof(LineVariationChart), new PropertyMetadata(0.0));


        /// <summary>
        /// 标题
        /// </summary>
        public string Header
        {
            get { return (string)GetValue(HeaderProperty); }
            set { SetValue(HeaderProperty, value); }
        }

        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register("Header", typeof(string), typeof(LineVariationChart), new PropertyMetadata(null));


        /// <summary>
        /// 子标题
        /// </summary>
        public string SubHeader
        {
            get { return (string)GetValue(SubHeaderProperty); }
            set { SetValue(SubHeaderProperty, value); }
        }

        public static readonly DependencyProperty SubHeaderProperty =
            DependencyProperty.Register("SubHeader", typeof(string), typeof(LineVariationChart), new PropertyMetadata(null));


        /// <summary>
        /// 单位
        /// </summary>
        public string MainUnit
        {
            get { return (string)GetValue(MainUnitProperty); }
            set { SetValue(MainUnitProperty, value); }
        }

        public static readonly DependencyProperty MainUnitProperty =
            DependencyProperty.Register("MainUnit", typeof(string), typeof(LineVariationChart), new PropertyMetadata(null));


        /// <summary>
        /// 小数位
        /// </summary>
        public int DecimalPlace
        {
            get { return (int)GetValue(DecimalPlaceProperty); }
            set { SetValue(DecimalPlaceProperty, value); }
        }

        public static readonly DependencyProperty DecimalPlaceProperty =
            DependencyProperty.Register("DecimalPlace", typeof(int), typeof(LineVariationChart), new PropertyMetadata(0));




    }

    /// <summary>
    /// 测量模型
    /// </summary>
    public class MeasureModel
    {
        /// <summary>
        /// X 轴数据
        /// </summary>
        public DateTime DateTime { get; set; }

        /// <summary>
        /// Y 轴数据
        /// </summary>
        public double Value { get; set; }
    }
}
