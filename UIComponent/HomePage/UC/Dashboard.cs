using Microsoft.Expression.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Media;

namespace MXSDC2023.UIComponent.HomePage.UC
{
    /// <summary>
    /// 刻度盘控件
    /// </summary>
    [TemplatePart(Name = "PART_IncreaseCircle", Type = typeof(Arc))]
    public class Dashboard : Control
    {
        private Arc PART_IncreaseCircle;

        /// <summary>
        /// 保存角度变化前的角度值(用于动画)
        /// </summary>
        private double OldAngle;

        #region Constructors
        static Dashboard()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(Dashboard), new FrameworkPropertyMetadata(typeof(Dashboard)));
        }
        #endregion

        #region 依赖属性

        #region Angle 刻度盘起始角度

        /// <summary>
        /// 刻度盘起始角度依赖属性
        /// </summary>
        public static readonly DependencyProperty StartAngleProperty =
            DependencyProperty.Register(
                "StartAngle",
                typeof(double),
                typeof(Dashboard),
                new PropertyMetadata(0d));

        /// <summary>
        /// 刻度盘起始角度
        /// </summary>
        public double StartAngle
        {
            get { return (double)GetValue(StartAngleProperty); }
            set { SetValue(StartAngleProperty, value); }
        }
        #endregion

        #region Angle 刻度盘结束角度依赖属性

        /// <summary>
        /// 刻度盘结束角度依赖属性
        /// </summary>
        public static readonly DependencyProperty EndAngleProperty =
            DependencyProperty.Register(
                "EndAngle",
                typeof(double),
                typeof(Dashboard),
                new PropertyMetadata(0d));

        /// <summary>
        /// 刻度盘结束角度依赖属性
        /// </summary>
        public double EndAngle
        {
            get { return (double)GetValue(EndAngleProperty); }
            set { SetValue(EndAngleProperty, value); }
        }
        #endregion

        #region Minimum 最小值

        /// <summary>
        /// 最小值依赖属性,用于Binding
        /// </summary>
        public static readonly DependencyProperty MinimumProperty =
            DependencyProperty.Register(
                "Minimum",
                typeof(double),
                typeof(Dashboard),
                new PropertyMetadata(0.0));

        /// <summary>
        /// 获取或设置最小值.
        /// </summary>
        /// <value>最小值.</value>
        public double Minimum
        {
            get { return (double)GetValue(MinimumProperty); }
            set { SetValue(MinimumProperty, value); }
        }
        #endregion

        #region Maximum 最大值

        /// <summary>
        /// 最大值依赖属性,用于Binding
        /// </summary>
        public static readonly DependencyProperty MaximumProperty =
            DependencyProperty.Register(
                "Maximum",
                typeof(double),
                typeof(Dashboard),
                new PropertyMetadata(100.0));

        /// <summary>
        /// 获取或设置最大值.
        /// </summary>
        /// <value>最大值.</value>
        public double Maximum
        {
            get { return (double)GetValue(MaximumProperty); }
            set { SetValue(MaximumProperty, value); }
        }
        #endregion

        #region Value 当前值

        /// <summary>
        /// 最大值依赖属性,用于Binding
        /// </summary>
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                "Value",
                typeof(double),
                typeof(Dashboard),
                new PropertyMetadata(0.0, new PropertyChangedCallback(OnValuePropertyChanged)));

        /// <summary>
        /// 获取或设置当前值
        /// </summary>
        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        private static void OnValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Dashboard dashboard = d as Dashboard;
            dashboard.OldAngle = dashboard.Angle;
            dashboard.SetAngle();
            dashboard.TransformAngle();
        }
        #endregion

        #region 小数位

        /// <summary>
        /// 小数位依赖属性,用于Binding
        /// </summary>
        public static readonly DependencyProperty DecimalPlaceProperty =
            DependencyProperty.Register(
                "DecimalPlace",
                typeof(int),
                typeof(Dashboard),
                new PropertyMetadata(0));

        /// <summary>
        /// 获取或设置小数位
        /// </summary>
        public int DecimalPlace
        {
            get { return (int)GetValue(DecimalPlaceProperty); }
            set { SetValue(DecimalPlaceProperty, value); }
        }

        #endregion

        #region LongTickCount 长刻度个数

        /// <summary>
        /// 长刻度个数属性
        /// </summary>
        public static readonly DependencyProperty LongTickCountProperty =
            DependencyProperty.Register(
                "LongTickCount",
                typeof(int),
                typeof(Dashboard),
                new PropertyMetadata(5));

        /// <summary>
        /// 获取或设置长刻度个数，用于设置刻度盘显示几个长刻度
        /// </summary>
        public int LongTickCount
        {
            get { return (int)GetValue(LongTickCountProperty); }
            set { SetValue(LongTickCountProperty, value); }
        }
        #endregion

        #region ShortTickCount 短刻度个数

        /// <summary>
        /// 短刻度个数属性
        /// </summary>
        public static readonly DependencyProperty ShortTickCountProperty =
            DependencyProperty.Register(
                "ShortTickCount",
                typeof(int),
                typeof(Dashboard),
                new PropertyMetadata(3));

        /// <summary>
        /// 获取或设置两个长刻度之间的短刻度的个数
        /// </summary>
        public int ShortTickCount
        {
            get { return (int)GetValue(ShortTickCountProperty); }
            set { SetValue(ShortTickCountProperty, value); }
        }
        #endregion

        #region TickDurtion 刻度改变时的动画显示时长

        /// <summary>
        /// 刻度改变时的动画显示时长属性
        /// </summary>
        public static readonly DependencyProperty TickDurtionProperty = DependencyProperty.Register("TickDurtion",
            typeof(Duration),
            typeof(Dashboard),
            new PropertyMetadata(new Duration(TimeSpan.FromMilliseconds(400))));

        /// <summary>
        /// 刻度改变时的动画显示时长
        /// </summary>
        public Duration TickDurtion
        {
            get { return (Duration)GetValue(TickDurtionProperty); }
            set { SetValue(TickDurtionProperty, value); }
        }
        #endregion

        #region Skin 刻度盘样式

        /// <summary>
        /// 刻度盘样式属性
        /// </summary>
        public static readonly DependencyProperty SkinProperty = DependencyProperty.Register("Skin",
            typeof(DashboardSkinEnum),
            typeof(Dashboard),
            new PropertyMetadata(DashboardSkinEnum.Speed));

        /// <summary>
        /// 刻度盘样式
        /// </summary>
        public DashboardSkinEnum Skin
        {
            get { return (DashboardSkinEnum)GetValue(SkinProperty); }
            set { SetValue(SkinProperty, value); }
        }
        #endregion

        #region ShortTicksBrush 短刻度颜色

        /// <summary>
        /// 短刻度颜色属性
        /// </summary>
        public static readonly DependencyProperty ShortTicksBrushProperty = DependencyProperty.Register("ShortTicksBrush", typeof(Brush), typeof(Dashboard));

        /// <summary>
        /// 短刻度颜色
        /// </summary>
        public Brush ShortTicksBrush
        {
            get { return (Brush)GetValue(ShortTicksBrushProperty); }
            set { SetValue(ShortTicksBrushProperty, value); }
        }
        #endregion

        #region LongTicksBrush 长刻度颜色

        /// <summary>
        /// 长刻度颜色属性
        /// </summary>
        public static readonly DependencyProperty LongTicksBrushProperty = DependencyProperty.Register("LongTicksBrush", typeof(Brush), typeof(Dashboard));

        /// <summary>
        /// 长刻度颜色
        /// </summary>
        public Brush LongTicksBrush
        {
            get { return (Brush)GetValue(LongTicksBrushProperty); }
            set { SetValue(LongTicksBrushProperty, value); }
        }
        #endregion

        #region ValueBrush 字体颜色

        /// <summary>
        /// 字体颜色属性
        /// </summary>
        public static readonly DependencyProperty ValueBrushProperty = DependencyProperty.Register("ValueBrush", typeof(Brush), typeof(Dashboard));

        /// <summary>
        /// 字体颜色颜色
        /// </summary>
        public Brush ValueBrush
        {
            get { return (Brush)GetValue(ValueBrushProperty); }
            set { SetValue(ValueBrushProperty, value); }
        }
        #endregion


        #region 限位

        #region LimitStartAngle 限位开始角度

        /// <summary>
        /// 限位开始角度依赖属性,用于Binding
        /// </summary>
        public static readonly DependencyProperty LimitStartAngleProperty =
            DependencyProperty.Register(
                "LimitStartAngle",
                typeof(double),
                typeof(Dashboard),
                new PropertyMetadata(0.0));

        /// <summary>
        /// 获取或设置限位开始角度.
        /// </summary>
        /// <value>限位开始角度.</value>
        public double LimitStartAngle
        {
            get { return (double)GetValue(LimitStartAngleProperty); }
            set { SetValue(LimitStartAngleProperty, value); }
        }

        #endregion

        #region LimitEndAngle 限位结束角度

        /// <summary>
        /// 限位结束角度依赖属性,用于Binding
        /// </summary>
        public static readonly DependencyProperty LimitEndAngleProperty =
            DependencyProperty.Register(
                "LimitEndAngle",
                typeof(double),
                typeof(Dashboard),
                new PropertyMetadata(0.0));

        /// <summary>
        /// 获取或设置限位结束角度.
        /// </summary>
        /// <value>限位结束角度.</value>
        public double LimitEndAngle
        {
            get { return (double)GetValue(LimitEndAngleProperty); }
            set { SetValue(LimitEndAngleProperty, value); }
        }

        #endregion

        #region MinLimit 最小限位

        /// <summary>
        /// 最小限位依赖属性,用于Binding
        /// </summary>
        public static readonly DependencyProperty MinLimitProperty =
            DependencyProperty.Register(
                "MinLimit",
                typeof(double),
                typeof(Dashboard),
                new PropertyMetadata(0.0, new PropertyChangedCallback(OnMinLimitChanged)));

        /// <summary>
        /// 获取或设置最小限位.
        /// </summary>
        /// <value>最小限位.</value>
        public double MinLimit
        {
            get { return (double)GetValue(MinLimitProperty); }
            set { SetValue(MinLimitProperty, value); }
        }

        private static void OnMinLimitChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Dashboard dashboard = d as Dashboard;
            var minValue = dashboard.Minimum;
            var maxValue = dashboard.Maximum;
            var value = dashboard.MinLimit;

            var valueDiff = value - minValue;

            if (minValue > maxValue)
            {
                minValue = dashboard.Maximum;
                maxValue = dashboard.Minimum;
                valueDiff = maxValue - value;
            }

            if (dashboard.MinLimit < minValue)
            {
                dashboard.LimitStartAngle = dashboard.StartAngle;
                return;
            }

            var diff = maxValue - minValue;
            dashboard.LimitStartAngle = dashboard.StartAngle + (dashboard.EndAngle - dashboard.StartAngle) / diff * valueDiff;
        }

        #endregion

        #region MaxLimit 最大限位

        /// <summary>
        /// 最大限位依赖属性,用于Binding
        /// </summary>
        public static readonly DependencyProperty MaxLimitProperty =
            DependencyProperty.Register(
                "MaxLimit",
                typeof(double),
                typeof(Dashboard),
                new PropertyMetadata(100.0, new PropertyChangedCallback(OnMaxLimitChanged)));

        /// <summary>
        /// 获取或设置最大限位.
        /// </summary>
        /// <value>最大限位.</value>
        public double MaxLimit
        {
            get { return (double)GetValue(MaxLimitProperty); }
            set { SetValue(MaxLimitProperty, value); }
        }

        /// <summary>
        /// 最大限位回调函数
        /// </summary>
        /// <param name="d">控件</param>
        /// <param name="e">参数</param>
        private static void OnMaxLimitChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Dashboard dashboard = d as Dashboard;
            var minValue = dashboard.Minimum;
            var maxValue = dashboard.Maximum;
            var value = dashboard.MaxLimit;

            var valueDiff = value - minValue;

            if (minValue > maxValue)
            {
                minValue = dashboard.Maximum;
                maxValue = dashboard.Minimum;
                valueDiff = maxValue - value;
            }

            if (dashboard.MaxLimit > maxValue)
            {
                dashboard.LimitEndAngle = dashboard.EndAngle;
                return;
            }

            var diff = maxValue - minValue;
            dashboard.LimitEndAngle = dashboard.StartAngle + (dashboard.EndAngle - dashboard.StartAngle) / diff * valueDiff;
        }

        #endregion

        #endregion

        #region Content

        /// <summary>
        /// 内容
        /// </summary>
        public object Content
        {
            get { return (object)GetValue(ContentProperty); }
            set { SetValue(ContentProperty, value); }
        }

        /// <summary>
        /// 内容属性
        /// </summary>
        public static readonly DependencyProperty ContentProperty =
            DependencyProperty.Register("Content", typeof(object), typeof(Dashboard));
        #endregion

        #region ContentTemplate

        /// <summary>
        /// 内容模板
        /// </summary>
        public DataTemplate ContentTemplate
        {
            get { return (DataTemplate)GetValue(ContentTemplateProperty); }
            set { SetValue(ContentTemplateProperty, value); }
        }

        /// <summary>
        /// 模板属性
        /// </summary>
        public static readonly DependencyProperty ContentTemplateProperty =
            DependencyProperty.Register("ContentTemplate", typeof(DataTemplate), typeof(Dashboard));

        #endregion

        #endregion

        #region Private依赖属性

        #region Angle 刻度盘当前值所对应的角度

        /// <summary>
        /// 刻度盘当前值所对应的角度依赖属性
        /// </summary>
        public static readonly DependencyProperty AngleProperty =
            DependencyProperty.Register(
                "Angle",
                typeof(double),
                typeof(Dashboard),
                new PropertyMetadata(0d));

        /// <summary>
        /// 刻度盘当前值所对应的角度
        /// </summary>
        public double Angle
        {
            get { return (double)GetValue(AngleProperty); }
            private set { SetValue(AngleProperty, value); }
        }
        #endregion

        #region ShortTicks 短刻度线集合

        /// <summary>
        /// 短刻度线依赖属性,用于Binding
        /// </summary>
        public static readonly DependencyProperty ShortTicksProperty =
            DependencyProperty.Register(
                "ShortTicks",
                typeof(IList<object>),
                typeof(Dashboard),
                new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置短刻度线，用于绑定PathListBox的ItemsSource
        /// </summary>
        /// <value>短刻度线.</value>
        public IList<object> ShortTicks
        {
            get { return (IList<object>)GetValue(ShortTicksProperty); }
            private set { SetValue(ShortTicksProperty, value); }
        }
        #endregion

        #region LongTicks 长刻度线集合

        /// <summary>
        /// 长刻度线依赖属性,用于Binding
        /// </summary>
        public static readonly DependencyProperty LongTicksProperty =
            DependencyProperty.Register(
                "LongTicks",
                typeof(IList<object>),
                typeof(Dashboard),
                new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置长刻度线，用于绑定PathListBox的ItemsSource
        /// </summary>
        /// <value>长刻度线.</value>
        public IList<object> LongTicks
        {
            get { return (IList<object>)GetValue(LongTicksProperty); }
            private set { SetValue(LongTicksProperty, value); }
        }
        #endregion

        #region LongTicks 长刻度线上显示的数字

        /// <summary>
        /// 长刻度线依赖属性,用于Binding
        /// </summary>
        public static readonly DependencyProperty NumberListProperty =
            DependencyProperty.Register(
                "NumberList",
                typeof(IList<object>),
                typeof(Dashboard),
                new PropertyMetadata(null));

        /// <summary>
        /// 获取或设置长刻度线，用于绑定PathListBox的ItemsSource
        /// </summary>
        /// <value>长刻度线.</value>
        public IList<object> NumberList
        {
            get { return (IList<object>)GetValue(NumberListProperty); }
            private set { SetValue(NumberListProperty, value); }
        }
        #endregion

        #endregion

        #region 重载

        /// <summary>
        /// 重载
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            this.PART_IncreaseCircle = GetTemplateChild("PART_IncreaseCircle") as Arc;

            this.SetTicks();
            this.SetAngle();
            this.TransformAngle();
        }

        #endregion

        #region Private方法

        /// <summary>
        /// 设置刻度线
        /// </summary>
        private void SetTicks()
        {
            List<object> numbers = new List<object>();
            List<object> shortticks = new List<object>();
            List<object> longticks = new List<object>();

            for (int i = 0; i < this.LongTickCount; i++)
            {
                numbers.Add(this.Minimum + (this.Maximum - this.Minimum) / (this.LongTickCount - 1) * i);
                longticks.Add(new object());
            }

            for (int i = 0; i < (this.LongTickCount - 1) * (this.ShortTickCount + 1) + 1; i++)
            {
                shortticks.Add(new object());
            }

            this.ShortTicks = shortticks;
            this.LongTicks = longticks;
            this.NumberList = numbers;
        }

        /// <summary>
        /// 根据当前值设置圆弧的EndAngle
        /// </summary>
        private void SetAngle()
        {
            if(PART_IncreaseCircle != null)
            {
                PART_IncreaseCircle.Fill = new SolidColorBrush(Color.FromRgb(188, 4, 6));//默认红色  
            }
            ValueBrush = new SolidColorBrush(Colors.Red);//默认红色
            var minValue = this.Minimum;
            var maxValue = this.Maximum;
            var minLimit = this.MinLimit;
            var maxLimit = this.MaxLimit;
            var value = this.Value;
            var valueDiff = value - minValue;

            if (minValue > maxValue)
            {
                minValue = this.Maximum;
                maxValue = this.Minimum;
                minLimit = this.MaxLimit;
                maxLimit = this.MinLimit;
                valueDiff = maxValue - value;

                if (this.Value < minValue)
                {
                    this.Angle = this.EndAngle;
                    return;
                }

                if (this.Value > maxValue)
                {
                    this.Angle = this.StartAngle;
                    return;
                }

                if (this.Value <= maxLimit && this.Value >= minLimit)
                {
                    if(PART_IncreaseCircle != null)
                    {
                        PART_IncreaseCircle.Fill = new SolidColorBrush(Color.FromRgb(26, 176, 74));//在范围内绿色
                    }                   
                    ValueBrush = new SolidColorBrush(Colors.Green);//在范围内绿色
                }

            }
            else
            {
                if (this.Value < minValue)
                {
                    this.Angle = this.StartAngle;
                    return;
                }

                if (this.Value > maxValue)
                {
                    this.Angle = this.EndAngle;
                    return;
                }

                if (this.Value <= maxLimit && this.Value >= minLimit)
                {
                    if (PART_IncreaseCircle != null)
                    {
                        PART_IncreaseCircle.Fill = new SolidColorBrush(Color.FromRgb(26, 176, 74));//在范围内绿色
                    }
                    ValueBrush = new SolidColorBrush(Colors.Green);//在范围内绿色
                }
            }

            var diff = maxValue - minValue;
            this.Angle = this.StartAngle + (this.EndAngle - this.StartAngle) / diff * valueDiff;

           
        }

        /// <summary>
        /// 角度值变化动画
        /// </summary>
        private void TransformAngle()
        {
            if (this.PART_IncreaseCircle != null)
            {
                DoubleAnimation doubleAnimation = new DoubleAnimation(this.OldAngle, this.Angle, this.TickDurtion);
                this.PART_IncreaseCircle.BeginAnimation(Arc.EndAngleProperty, doubleAnimation);
            }
        }
        #endregion
    }

    /// <summary>
    /// 仪表盘类型
    /// </summary>
    public enum DashboardSkinEnum
    {
        /// <summary>
        /// 速度
        /// </summary>
        Speed,

        /// <summary>
        /// 流量
        /// </summary>
        Flow,
    }
}
