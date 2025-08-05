using MaxwellControl.Language;
using MaxwellFramework;
using MaxwellFramework.Common;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MaxwellFramework.ViewModels;
using MaxwellFramework.Views;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using Stylet;
using StyletIoC;
using System.Linq;
using System.Windows;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// 底部菜单栏
    /// </summary>
    [Inject(Key = "Footer")]
    public class FootViewModel : Screen, IView, IInjectionAware, IHandle<InitialDirectViewEventArgs>
    {
        /// <summary>
        /// 是否显示
        /// </summary>
        private bool _isShow = false;

        /// <summary>
        /// 当前点击的类型
        /// </summary>
        private ToolBoxTypeEnum _curClickToolBoxType;

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator _eventAggregator;

        /// <summary>
        /// 导航
        /// </summary>
        private IRouter _router = null;

        private bool _numberKeyPadChecked;

        /// <summary>
        /// 数字按键选中
        /// </summary>
        public bool NumberKeyPadChecked
        {
            get => _numberKeyPadChecked;
            set
            {
                _numberKeyPadChecked = value;
                OnPropertyChanged("NumberKeyPadChecked");
            }
        }

        private bool _stringKeyPadChecked;

        /// <summary>
        /// 字母按键选中
        /// </summary>
        public bool StringKeyPadChecked
        {
            get => _stringKeyPadChecked;
            set
            {
                _stringKeyPadChecked = value;
                OnPropertyChanged("StringKeyPadChecked");
            }
        }

        private bool _axisChecked;

        /// <summary>
        /// 轴按键选中
        /// </summary>
        public bool AxisChecked
        {
            get => _axisChecked;
            set
            {
                _axisChecked = value;
                OnPropertyChanged("AxisChecked");
            }
        }

        private bool _directChecked = true;

        /// <summary>
        /// 直接按键选中
        /// </summary>
        public bool DirectChecked
        {
            get => _directChecked;
            set
            {
                _directChecked = value;
                OnPropertyChanged("DirectChecked");
            }
        }

        private bool _isDirectButtonEnbale = true;

        /// <summary>
        /// 导航栏功能是否可用
        /// </summary>
        public bool IsDirectButtonEnable
        {
            get => _isDirectButtonEnbale;
            set
            {
                _isDirectButtonEnbale = value;
                OnPropertyChanged("IsDirectButtonEnable");
            }
        }

        private bool _isAxisButtonEnable = true;

        /// <summary>
        /// 轴操作功能是否可用
        /// </summary>
        public bool IsAxisButtonEnable
        {
            get => _isAxisButtonEnable;
            set
            {
                _isAxisButtonEnable = value;
                OnPropertyChanged("IsAxisButtonEnable");
            }
        }

        private MainViewModel _mainViewModel;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="eventAggregator">事件聚合器</param>
        /// <param name="router">路由对象</param>
        public FootViewModel(IEventAggregator eventAggregator, IRouter router)
        {
            _eventAggregator = eventAggregator;
            _router = router;
            eventAggregator.Publish(new ToolBoxTypeEvent()
            {
                ToolBoxType = ToolBoxTypeEnum.Direct,
            });
            _curClickToolBoxType = ToolBoxTypeEnum.Direct;

            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);

        }

        /// <summary>
        ///  页面加载
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void LoadView(object sender, RoutedEventArgs e)
        {
            _isShow = _router.ToggleShowToolBox(!_isShow);

            _mainViewModel = (_router as Router).Main;

            _mainViewModel.PropertyChanged -= DirectViewModel_PropertyChanged;
            _mainViewModel.PropertyChanged += DirectViewModel_PropertyChanged;
        }

        /// <summary>
        ///  页面加载
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void UnloadView(object sender, RoutedEventArgs e)
        {
            _mainViewModel.PropertyChanged -= DirectViewModel_PropertyChanged;
        }

        /// <summary>
        /// 点击数字按键
        /// </summary>
        public void BtnNumberKeyPadClick()
        {
            if (_curClickToolBoxType == ToolBoxTypeEnum.NumberKeyPad)
            {
                _isShow = IoC.Get<IRouter>().ToggleShowToolBox(!_isShow);
            }
            else
            {
                ShowNumberKeyPad();
            }
        }

        /// <summary>
        /// 点击字母按键
        /// </summary>
        public void BtnStringKeyPadClick()
        {
            if (_curClickToolBoxType == ToolBoxTypeEnum.StringKeyPad)
            {
                _isShow = IoC.Get<IRouter>().ToggleShowToolBox(!_isShow);
            }
            else
            {
                ShowStringKeyPad();
            }
        }

        /// <summary>
        /// 点击轴按键
        /// </summary>
        public void BtnAxisClick()
        {
            if (_curClickToolBoxType == ToolBoxTypeEnum.AxisControl)
            {
                _isShow = IoC.Get<IRouter>().ToggleShowToolBox(!_isShow);
            }
            else
            {
                ShowAxis();
            }
        }

        /// <summary>
        /// 点击直接按键
        /// </summary>
        public void BtnDirectClick()
        {
            if (_curClickToolBoxType == ToolBoxTypeEnum.Direct)
            {
                _isShow = IoC.Get<IRouter>().ToggleShowToolBox(!_isShow);
            }
            else
            {
                ShowDirect();
            }
        }

        /// <summary>
        /// 取消选中状态
        /// </summary>
        /// <param name="toolBoxType">操作面板类型</param>
        public void CheckToFalse(ToolBoxTypeEnum toolBoxType)
        {
            if (toolBoxType != ToolBoxTypeEnum.NumberKeyPad)
                NumberKeyPadChecked = false;
            if (toolBoxType != ToolBoxTypeEnum.StringKeyPad)
                StringKeyPadChecked = false;
            if (toolBoxType != ToolBoxTypeEnum.AxisControl)
                AxisChecked = false;
            if (toolBoxType != ToolBoxTypeEnum.Direct)
                DirectChecked = false;
        }

        public void ParametersInjected()
        {
            RouterHelper.FootVM = this;
        }

        /// <summary>
        /// 显示数字键盘
        /// </summary>
        public void ShowNumberKeyPad()
        {
            _isShow = IoC.Get<IRouter>().ToggleShowToolBox(true);
            _eventAggregator.Publish(new ToolBoxTypeEvent()
            {
                ToolBoxType = ToolBoxTypeEnum.NumberKeyPad,
            });
            _curClickToolBoxType = ToolBoxTypeEnum.NumberKeyPad;

            NumberKeyPadChecked = true;
            CheckToFalse(ToolBoxTypeEnum.NumberKeyPad);
        }

        /// <summary>
        /// 显示字母键盘
        /// </summary>
        public void ShowStringKeyPad()
        {
            _isShow = IoC.Get<IRouter>().ToggleShowToolBox(true);
            _eventAggregator.Publish(new ToolBoxTypeEvent()
            {
                ToolBoxType = ToolBoxTypeEnum.StringKeyPad,
            });
            _curClickToolBoxType = ToolBoxTypeEnum.StringKeyPad;

            StringKeyPadChecked = true;
            CheckToFalse(ToolBoxTypeEnum.StringKeyPad);
        }

        /// <summary>
        /// 显示轴
        /// </summary>
        public void ShowAxis()
        {
            _isShow = IoC.Get<IRouter>().ToggleShowToolBox(true);
            _eventAggregator.Publish(new ToolBoxTypeEvent()
            {
                ToolBoxType = ToolBoxTypeEnum.AxisControl,
            });
            _curClickToolBoxType = ToolBoxTypeEnum.AxisControl;

            AxisChecked = true;
            CheckToFalse(ToolBoxTypeEnum.AxisControl);
        }

        /// <summary>
        /// 显示Direct
        /// </summary>
        public void ShowDirect()
        {
            _isShow = IoC.Get<IRouter>().ToggleShowToolBox(true);
            _eventAggregator.Publish(new ToolBoxTypeEvent()
            {
                ToolBoxType = ToolBoxTypeEnum.Direct,
            });
            _curClickToolBoxType = ToolBoxTypeEnum.Direct;

            DirectChecked = true;
            CheckToFalse(ToolBoxTypeEnum.Direct);
        }

        /// <summary>
        /// 不显示
        /// </summary>
        public void NoShowToolBox()
        {
            _isShow = IoC.Get<IRouter>().ToggleShowToolBox(false);
            NumberKeyPadChecked = false;
            StringKeyPadChecked = false;
            AxisChecked = false;
            DirectChecked = false;
        }

        public void Handle(InitialDirectViewEventArgs message)
        {
            if (message.DirectView == DirectViewType.LogInfo)
            {
                IsAxisButtonEnable = false;
                IsDirectButtonEnable = false;
            }
            else
            {
                IsAxisButtonEnable = true;
                IsDirectButtonEnable = true;
            }
        }

        private string _lastPageName = string.Empty;

        private void DirectViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_mainViewModel.PageName))
            {
                if (_lastPageName == LangGet.GetMessage(RouterHelper.Logger)
                    || _lastPageName == LangGet.GetMessage(RouterHelper.Alarm))
                {
                    RouterHelper.InitialCurrentDirectView();
                }

                _lastPageName = _mainViewModel.PageName;

                if (_mainViewModel.PageName != LangGet.GetMessage(RouterHelper.Logger)
                    && _mainViewModel.PageName != LangGet.GetMessage(RouterHelper.Alarm))
                {
                    IsAxisButtonEnable = true;
                    IsDirectButtonEnable = true;
                }
            }
        }

        ~FootViewModel()
        {
            _eventAggregator.Unsubscribe(this);

            //_mainViewModel.PropertyChanged -= DirectViewModel_PropertyChanged;
        }
    }
}