using MaxwellFramework.Core.Common;
using Stylet;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static System.Net.Mime.MediaTypeNames;

namespace MXSDC2023.UIComponent.HomePage.ViewModel
{
    /// <summary>
    /// 字母按键VM
    /// </summary>
    public class StringKeyPadViewModel : Screen
    {
        public string Name { get; set; } = "StringKeyPad";

        /// <summary>
        /// 
        /// </summary>
        public void Insert2()
        {
            //// 在光标位置插入文本
            //KeyEventArgs tabKeyEvent = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(System.Windows.Application.Current.MainWindow), 0, Key.Back)
            //{
            //    RoutedEvent = Keyboard.KeyDownEvent
            //};

            //// 发送键盘事件
            //InputManager.Current.ProcessInput(tabKeyEvent);

            IoC.Get<IRouter>().ShowDialog("Statistics");
        }
    }
}
