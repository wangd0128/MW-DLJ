using MaxwellControl.Controls;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.UIComponent.Recipe.ViewModel;
using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace MXSDC2023.UIComponent.Recipe.View
{
    /// <summary>
    /// RecipeInfoUC.xaml 的交互逻辑
    /// </summary>
    public partial class RecipeInfoUC : UserControl
    {
        public RecipeInfoUC()
        {
            InitializeComponent();
        }

        private void Ch1IndexShow_LostFocus(object sender, RoutedEventArgs e)
        {
            var paramList = IoC.Get<IParameterManager>() as IParamList;

            RecipeInfoItem recipeInfoItem = paramList.GetRecipeOpenParameter<RecipeInfoItem>()?.Parameter as RecipeInfoItem;

            if (sender is NumberBox numberBox && Math.Abs(recipeInfoItem.Ch1Index - numberBox.Value) > 0.0001)
            {
                recipeInfoItem.Ch1Index = numberBox.Value;
            }
        }

        private void Ch2IndexShow_LostFocus(object sender, RoutedEventArgs e)
        {
            var paramList = IoC.Get<IParameterManager>() as IParamList;

            RecipeInfoItem recipeInfoItem = paramList.GetRecipeOpenParameter<RecipeInfoItem>()?.Parameter as RecipeInfoItem;

            if (sender is NumberBox numberBox && Math.Abs(recipeInfoItem.Ch2Index - numberBox.Value) > 0.0001)
            {
                recipeInfoItem.Ch2Index = numberBox.Value;
            }
        }
    }


    public class DecimalToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double decimalValue)
            {
                // 保留两位小数
                return decimalValue.ToString("F2");
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value;
        }
    }
}
