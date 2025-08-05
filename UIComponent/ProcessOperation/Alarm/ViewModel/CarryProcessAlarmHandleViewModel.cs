using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.Models.Alarm;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// 搬运流程异常处理（允许处理继续实行操作 简单报警）
    /// </summary>
    public class CarryProcessAlarmHandleViewModel : Screen, IPage
    {
        #region Fields

        /// <summary>
        /// 导航
        /// </summary>
        private IRouter _router;
        private SDCManager _sdcManager = null;

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get => "CarryProcessAlarmHandler"; }

        private AlarmVMContent _content;

        /// <summary>
        /// 报警上下文
        /// </summary>
        public AlarmVMContent Content
        {
            get => _content;
            set
            {
                _content = value;
                NotifyOfPropertyChange(nameof(Content));
            }
        }
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public CarryProcessAlarmHandleViewModel()
        {
            _router = IoC.Get<IRouter>();
            _sdcManager = SDCManager.Instance;
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 页面转入
        /// </summary>
        /// <param name="args">传入参数</param>
        public void BeforePush(params object[] args)
        {
            if (args.Length > 0)
            {
                Content = args[0] as AlarmVMContent;
            }
        }

        /// <summary>
        /// 重试
        /// </summary>
        /// <param name="sender">ui</param>
        /// <param name="e">参数</param>
        public void ContinueAction(object sender, RoutedEventArgs e)
        {
            try
            {
                _router.GoBack();
                _sdcManager.AlarmManager.ClearAlarm();

                //通知处理完成
                _content.HandleCallBack?.Invoke(HandleResult.Continue);
                _content.ManualResetEvent.Set();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion
    }
}
