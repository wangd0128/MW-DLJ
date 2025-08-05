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

namespace MXSDC2023.UIComponent.ParameterSetting.View
{
    /// <summary>
    /// UserSetting2View.xaml 的交互逻辑
    /// </summary>
    public partial class UserSetting2View : UserControl
    {
        public UserSetting2View()
        {
            InitializeComponent();

#if Inch_8
            this.largeSizeGB.Header = "Inch8";
            this.smallerGB.Header = "Inch6";
#else
            this.largeSizeGB.Header = "Inch12";
            this.smallerGB.Header = "Inch8";
#endif
        }
    }
}
