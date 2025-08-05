using MwFramework.Controls.UIControl;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.UIHelper
{
    [Export(typeof(UIManagerHelper))]
    public class UIManagerHelper
    {
        public void EnableRecipeView()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                UIControlManager.Instance.IsReadOnly = false;
            });
        }

        public void DisableRecipeView()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                UIControlManager.Instance.IsReadOnly = true;
            });
        }
    }
}
