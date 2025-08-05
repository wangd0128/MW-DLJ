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
    /// 搬运报警处理(无规整执行报警)
    /// </summary>
    public class Transport2AlarmHanderViewModel : Screen, IPage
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
        public string Name { get => "TransportAlarmHander"; }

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
        public Transport2AlarmHanderViewModel()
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
        public void RetryClick(object sender, RoutedEventArgs e)
        {
            try
            {
                _router.GoBack();
                _sdcManager.AlarmManager.ClearAlarm();
                //通知处理完成
                _content.HandleCallBack?.Invoke(HandleResult.Retry);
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
