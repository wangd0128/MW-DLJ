using MaxwellFramework.Core.Interfaces;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// BBD离线报警处理界面
    /// </summary>
    public class BBDOfflineHandlerViewModel : Screen, IPage
    {
        #region Properties

        public string Name { get; set; } = "BBDOfflineHandlerView";

        #endregion

        #region Fields

        private AlarmVMContent _content;

        #endregion

        #region Initialize Function

        #endregion

        #region Public Function

        /// <summary>
        /// 全自动操作终止
        /// </summary>
        public void AbortFullAutoAction()
        {
            RouterHelper.Jump(RouterHelper.AbortFullAuto, RouterHelper.BBDOfflineHandleView);
        }

        public void ContinueFullAutoAction()
        {
            _content?.HandleCallBack?.Invoke(HandleResult.Continue);
            _content?.ManualResetEvent.Set();

            RouterHelper.GoBack();
        }

        public void Skip()
        {
            _content?.HandleCallBack?.Invoke(HandleResult.Skip);
            _content?.ManualResetEvent.Set();

            RouterHelper.GoBack();
        }

        /// <summary>
        /// 页面转入
        /// </summary>
        /// <param name="args">传入参数</param>
        public void BeforePush(params object[] args)
        {
            if (args.Length > 0)
            {
                _content = args[0] as AlarmVMContent;
            }
        }

        #endregion
    }
}
