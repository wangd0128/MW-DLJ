using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Common.Command;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.UIComponent.HomePage.Events;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// 左侧工具箱VM
    /// </summary>
    [Inject(Key = "LeftToolBox")]
    public class LeftToolBoxViewModel : PropertyChangedBase, IView, IHandle<LockViewEventArgs>
    {
        #region Fields

        private IRouter _router;
        private IEventAggregator _eventAggregator;

        private string _beforeBtn;

        private bool _isLocked = false;

        #endregion

        #region Porpertys

        public string Name { get; set; } = "LeftToolBox";

        public ICommand ToolBtnCmd { get; set; }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public LeftToolBoxViewModel(IEventAggregator eventAggregator)
        {
            _router = IoC.Get<IRouter>();
            _eventAggregator = eventAggregator;

            ToolBtnCmd = new RelayCommand(Show);

            _isLocked = false;
        }

        #endregion

        #region Public Function

        #endregion

        #region Private Function

        public void Loaded()
        {
            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);
        }

        /// <summary>
        /// 显示
        /// </summary>
        /// <param name="value">页面传值</param>
        private void Show(object value)
        {
            if(_isLocked)
            {
                return;
            }

            if (value.ToString() == _beforeBtn)
            {
                _router.CloseDialog();
                _beforeBtn = string.Empty;
            }
            else
            {
                _router.ShowDialog(value.ToString(), false);
                _beforeBtn = value.ToString();
            }
        }

        public void Handle(LockViewEventArgs message)
        {
            _isLocked = message.IsLocked;
        }

        #endregion

        #region Destruct Function

        ~LeftToolBoxViewModel()
        {
            _eventAggregator.Unsubscribe(this);
        }

        #endregion

    }
}
