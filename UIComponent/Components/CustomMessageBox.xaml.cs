using System.Windows;
using System.Windows.Controls;

namespace MXSDC2023.UIComponent
{
    public partial class CustomMessageBox : UserControl
    {
        public CustomMessageBox()
        {
            InitializeComponent();
        }

        public static bool? Show(string message)
        {
            var messageBox = new CustomMessageBox();
            messageBox.MessageText.Text = message;

            var window = new Window
            {

                Content = messageBox,

                Width = 400,

                SizeToContent = SizeToContent.Height, // 新增

                // MaxHeight = 400, 注释或删除

                WindowStartupLocation = WindowStartupLocation.CenterScreen,

                WindowStyle = WindowStyle.None,

                AllowsTransparency = true,

                Background = System.Windows.Media.Brushes.Transparent
            };

            return window.ShowDialog();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).DialogResult = false;
        }
    }
}