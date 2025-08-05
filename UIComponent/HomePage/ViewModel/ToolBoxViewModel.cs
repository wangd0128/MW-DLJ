using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Models.EnumType;
using Stylet;
using StyletIoC;
using System;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// ToolBox VM
    /// </summary>
    [Inject(Key = "ToolBox")]
    public class ToolBoxViewModel : PropertyChangedBase, IView, IHandle<ToolBoxTypeEvent>
    {
        /// <summary>
        /// GUID
        /// </summary>
        public string GUID { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "ToolBox";
        
        private NumberKeyPadViewModel numberKeyPadVM;
        /// <summary>
        /// 数字按键 VM
        /// </summary>
        [Inject]
        public NumberKeyPadViewModel NumberKeyPadVM
        {
            get => numberKeyPadVM;
            set
            {
                numberKeyPadVM = value;
                OnPropertyChanged(nameof(NumberKeyPadVM));
            }
        }

        private StringKeyPadViewModel stringKeyPadVM;
        /// <summary>
        /// 字母按键 VM
        /// </summary>
        [Inject]
        public StringKeyPadViewModel StringKeyPadVM
        {
            get => stringKeyPadVM;
            set
            {
                stringKeyPadVM = value;
                OnPropertyChanged(nameof(StringKeyPadVM));
            }
        }

        private AxisControlViewModel axisControlVM;
        /// <summary>
        /// 轴控按键 VM
        /// </summary>
        [Inject]
        public AxisControlViewModel AxisControlVM
        {
            get => axisControlVM;
            set
            {
                axisControlVM = value;
                OnPropertyChanged(nameof(AxisControlVM));
            }
        }

        private DirectViewModel directVM;
        /// <summary>
        /// 直接按键 VM
        /// </summary>
        [Inject]
        public DirectViewModel DirectVM
        {
            get => directVM;
            set
            {
                directVM = value;
                OnPropertyChanged(nameof(DirectVM));
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="eventAggregator">事件聚合器</param>
        public ToolBoxViewModel(IEventAggregator eventAggregator)
        {
            eventAggregator.Subscribe(this);
        }

        private string title = "122222";
        /// <summary>
        /// 标题
        /// </summary>
        public string Title
        {
            get => title;
            set
            {
                title = value;
                OnPropertyChanged(nameof(Title));
            }
        }
        private Screen contentView;
        /// <summary>
        /// 内容Content
        /// </summary>
        public Screen ContentView
        {
            get => contentView;
            set
            {
                contentView = value;
                OnPropertyChanged(nameof(ContentView));
            }
        }

        /// <summary>
        /// 处理Content内容
        /// </summary>
        /// <param name="message">操作面板事件消息</param>
        public void Handle(ToolBoxTypeEvent message)
        {
            if (message.ToolBoxType == ToolBoxTypeEnum.NumberKeyPad)
            {
                ContentView = NumberKeyPadVM;
            }
            else if (message.ToolBoxType == ToolBoxTypeEnum.StringKeyPad)
            {
                ContentView = StringKeyPadVM;
            }
            else if (message.ToolBoxType == ToolBoxTypeEnum.AxisControl)
            {
                ContentView = AxisControlVM;
            }
            else if (message.ToolBoxType == ToolBoxTypeEnum.Direct)
            {
                ContentView = DirectVM;
            }
        }
    }
}
