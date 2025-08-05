using System.Windows;
using System.Windows.Controls;

namespace MXSDC2023.UIComponent.BladeMaintenance.UIControls
{
    /// <summary>
    /// BladeInfoUC.xaml 的交互逻辑
    /// </summary>
    public partial class BladeInfoUC : UserControl
    {
        /// <summary>
        /// 是否接触式测高
        /// </summary>
        public bool? IsContactedAltimetryMaintance
        {
            get { return (bool?)GetValue(IsContactedAltimetryMaintanceProperty); }
            set { SetValue(IsContactedAltimetryMaintanceProperty , value); }
        }

        // Using a DependencyProperty as the backing store for
        // IsContactedAltimetryMaintanceProperty. This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsContactedAltimetryMaintanceProperty =
            DependencyProperty.Register("IsContactedAltimetryMaintance" , typeof(bool?), typeof(BladeInfoUC), new PropertyMetadata(null));

        public bool HeaderDisplayAxisInfo
        {
            get { return (bool)GetValue(HeaderDisplayAxisInfoProperty); }
            set { SetValue(HeaderDisplayAxisInfoProperty , value); }
        }

        // Using a DependencyProperty as the backing store for HeaderIsAxisInfo. This enables
        // animation, styling, binding, etc...
        public static readonly DependencyProperty HeaderDisplayAxisInfoProperty =
            DependencyProperty.Register("HeaderDisplayAxisInfo" , typeof(bool), typeof(BladeInfoUC), new PropertyMetadata(false));

        public BladeInfoUC()
        {
            InitializeComponent();
        }
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            if (this.HeaderDisplayAxisInfo)
            {
                bladeInfoGroupZ1.Header = "Z1轴";
                bladeInfoGroupZ2.Header = "Z2轴";
            }

            if (this.IsContactedAltimetryMaintance.HasValue)
            {
                if (IsContactedAltimetryMaintance.Value)
                {
                    // 接触式测高UI
                    Style style = FindResource("ProgressBarStyle1") as Style;
                    progressBarVoltage1.Style = style;
                    progressBarVoltage2.Style = style;

                    textBlockVoltage1.Text = "接触式测高";
                    textBlockVoltage2.Text = "接触式测高";
                    ControlTemplate controlTemplate = FindResource("ContactedAltimetryMaintance") as ControlTemplate;
                    contentControl1.Template = controlTemplate;
                    contentControl2.Template = controlTemplate;
                    contentControlNCSPosition1.Visibility = Visibility.Collapsed;
                    contentControlNCSPosition2.Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                // 刀片信息UI
                textBlockVoltage1.Visibility = Visibility.Collapsed;
                progressBarVoltage1.Visibility = Visibility.Collapsed;
                numberBoxVoltage1.Visibility = Visibility.Collapsed;
                textBlockVoltageUnit1.Visibility = Visibility.Collapsed;
                textBlockVoltage2.Visibility = Visibility.Collapsed;
                progressBarVoltage2.Visibility = Visibility.Collapsed;
                numberBoxVoltage2.Visibility = Visibility.Collapsed;
                textBlockVoltageUnit2.Visibility = Visibility.Collapsed;
            }
        }
    }
}