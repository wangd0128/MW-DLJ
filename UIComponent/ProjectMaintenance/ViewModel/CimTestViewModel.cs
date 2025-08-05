using Maxwell.CIM.JsonSocketData;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.System;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.ProjectMaintenance.ViewModel
{
    /// <summary>
    /// Cim测试VM
    /// </summary>
    public class CimTestViewModel : Screen, IPage
    {
        #region Fields

        private SDCParameter _sdcParameter;
        private UserDefineParameterItem _userDefineParameter;
        private CimService _cimSocketService;
        #endregion

        #region Porpertys

        /// <summary>
        /// 页面名
        /// </summary>
        public string Name { get; set; } = "CimTest";

        /// <summary>
        /// IP
        /// </summary>
        public string CimIp { get; set; } = "127.0.0.1";

        /// <summary>
        /// 端口
        /// </summary>
        public string CimPort { get; set; } = "9001";

        /// <summary>
        /// 用户设定参数
        /// </summary>
        public UserDefineParameterItem UserDefineParameter
        {
            get => _userDefineParameter;
            set
            {
                _userDefineParameter = value;
                OnPropertyChanged(nameof(UserDefineParameter));
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public CimTestViewModel()
        {
            this._sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            this._cimSocketService = SDCManager.Instance.CimService;
            UserDefineParameter = this._sdcParameter.UserDefine.Item.Clone() as UserDefineParameterItem;
        }

        #endregion

        #region Public Function
        #region 页面跳转

        /// <summary>
        /// 返回工程维护主页
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void Goback(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.ProjectMaintHome);
        }

        /// <summary>
        /// 连接
        /// </summary>
        public void BtnCimConnect() => _cimSocketService?.CimConnect(CimIp, CimPort);

        /// <summary>
        /// 断开连接
        /// </summary>
        public void BtnCimDisConnect() => _cimSocketService?.CimDisConnect();

        /// <summary>
        /// 全部上传
        /// </summary>
        public void BtnAllUpLoad() => _cimSocketService?.AllUpLoad();

        /// <summary>
        /// 删除所有
        /// </summary>
        public void BtnAllDelete() { }

        /// <summary>
        /// 配方选择
        /// </summary>
        public void BtnRecipeSelected() { }

        /// <summary>
        /// 切割开始
        /// </summary>
        public void CutStart() => _cimSocketService?.CutStart();

        /// <summary>
        /// 切割开始
        /// </summary>
        public void CutEnd() => _cimSocketService?.CutEnd();

        /// <summary>
        /// 清洗开始
        /// </summary>
        public void CleanStart() => _cimSocketService?.CleanStart();

        /// <summary>
        /// 清洗结束
        /// </summary>
        public void CleanEnd() => _cimSocketService?.CleanEnd();

        /// <summary>
        /// 料盒更新
        /// </summary>
        public void NewCassette() => _cimSocketService?.NewCassette(Maxwell.CIM.JsonSocketData.eEqStatus.IDLE);

        /// <summary>
        /// 全自动开始
        /// </summary>
        public void FullAutoStart() => _cimSocketService?.FullAutoStart();

        /// <summary>
        /// 全自动结束
        /// </summary>
        public void FullAutoEnd() => _cimSocketService?.FullAutoEnd();

        /// <summary>
        /// 全自动结束
        /// </summary>
        public void FullAutoEndPauseStop() => _cimSocketService?.FullAutoPauseOrStop();

        /// <summary>
        /// 恢复全自动
        /// </summary>
        public void FullAutoRestart() => _cimSocketService?.FullAutoRestart();

        /// <summary>
        /// 自动流程状态变更
        /// </summary>
        public void ProcessStateChange() => _cimSocketService.ProcessStateChange(Maxwell.CIM.JsonSocketData.eEqStatus.SETUP);

        /// <summary>
        /// 切痕检测开始
        /// </summary>
        public void KerfCheckStart() => _cimSocketService.KerfCheckStart(0,0,0,0,0,0,0);

        /// <summary>
        /// 切痕检测结束
        /// </summary>
        public void KerfCheckEnd() => _cimSocketService.KerfCheckEnd(0, 0, 0, 0, 0, 0, 0);

        /// <summary>
        /// 状态变更
        /// </summary>
        public void StatusChange()
        {
            IParamList paramList = IoC.Get<IParameterManager>() as IParamList;
            this._cimSocketService.StatusReport(eOperationMode.NEUTRAL, eEqStatus.READY, "", paramList.GetParameter<Recipes>().CurrentRecipeName);
        }

        /// <summary>
        /// 对准开始
        /// </summary>
        public void AlignStart() => _cimSocketService.AlignmentStart(0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

        /// <summary>
        /// 对准结束
        /// </summary>
        public void AlignEnd() => _cimSocketService.AlignmentEnd(0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

        /// <summary>
        /// 初始化开始
        /// </summary>
        public void InitializeStart() => _cimSocketService.FullautoInitializeStart();

        /// <summary>
        /// 初始化结束
        /// </summary>
        public void InitializeEnd() => _cimSocketService.FullautoInitializeEnd();

        /// <summary>
        /// 清除报警
        /// </summary>
        public void ClearAlarm() => _cimSocketService.ClearAlarm();

        public void CasstteStateUpLoadArrived() =>_cimSocketService.CasstteStateUpLoad(true);

        public void CasstteStateUpLoadRemoved() => _cimSocketService.CasstteStateUpLoad(false);

        public void SlotStatusReportStart() => _cimSocketService.SlotStatusReport(eStatus.Start,"maxwell","1");

        public void SlotStatusReportEnd() => _cimSocketService.SlotStatusReport(eStatus.End, "maxwell", "1");
        #endregion
        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion
    }
}
