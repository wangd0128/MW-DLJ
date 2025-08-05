using MaxwellFramework.Core.Interfaces;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ProcessOperation.Pause.ViewModel
{
    /// <summary>
    /// 暂停Kerf参数4
    /// </summary>
    public class PauseKerfParameter4ViewModel : PauseKerfParameterViewModelBase, IPage, IInjectionAware
    {
        #region Fields

        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "PauseKerfParameter4View";

        public List<int> SensitivityList { get; set; } = new List<int> { 0, 1, 2, 3, 4 };
        #endregion

        #region Initialize Function

        /// <summary>
        /// initiliaze function
        /// </summary>
        public PauseKerfParameter4ViewModel()
            : base()
        {
        }

        #endregion

        #region Public Function

        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion
    }
}
