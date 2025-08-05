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

namespace MXSDC2023.UIComponent.ProjectMaintenance.View
{
    /// <summary>
    /// EquipmentParamView.xaml 的交互逻辑
    /// </summary>
    public partial class EquipmentParamView : UserControl
    {
        public EquipmentParamView()
        {
            InitializeComponent();

#if Inch_8
            this.largeSizeGB.Header = "8inch位置";
            this.smallerGB.Header = "6inch位置";
            this.smallerAirCurtainPosTxt.Text = "6inch位置";
            this.largerAirCurtainPosTxt.Text = "8inch位置";
#else
            this.largeSizeGB.Header = "12inch位置";
            this.smallerGB.Header = "8inch位置";
            this.largerAirCurtainPosTxt.Text = "12inch位置";
            this.smallerAirCurtainPosTxt.Text = "8inch位置";
#endif
        }
    }
}
