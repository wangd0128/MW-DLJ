using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ManualOperation.Controls
{
    public class CuttingLineOpenButtonViewModel : Screen
    {
        /// <summary>
        /// 打开切割动画界面
        /// </summary>
        public Action OpenCuttingLineViewAct;

        private double _buttonWidth = 40;

        private double _buttonHeight = 40;

        /// <summary>
        /// 按钮宽度
        /// </summary>
        public double ButtonWidth
        {
            get { return _buttonWidth; }
            set
            {
                _buttonWidth = value;
                OnPropertyChanged(nameof(ButtonWidth));
            }
        }

        /// <summary>
        /// 按钮高度
        /// </summary>
        public double ButtonHeight
        {
            get { return _buttonHeight; }
            set
            {
                _buttonHeight = value;
                OnPropertyChanged(nameof(ButtonHeight));
            }
        }

        public void BtnClick()
        {
            OpenCuttingLineViewAct?.Invoke();
        }
    }
}
