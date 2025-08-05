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
    /// UserRightDirectoryView.xaml 的交互逻辑
    /// </summary>
    public partial class UserRightDirectoryView : UserControl
    {
        public UserRightDirectoryView()
        {
            InitializeComponent();

            dataGrid.MouseLeave += DataGrid_MouseLeave;
        }

        private void DataGrid_MouseLeave(object sender, MouseEventArgs e)
        {
            try
            {
                dataGrid.CommitEdit(DataGridEditingUnit.Row, true);

            }
            catch (Exception ex)
            {

            }
        }
    }
}
