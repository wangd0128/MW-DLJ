using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.ProcessData;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MXSDC2023.Models.Parameter;
using System.Windows;
using MXSDC2023.BLL.Process.Cutting;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// 刀片寿命报警
    /// </summary>
    public class BladeExpiredAlarmHandlerViewModel : Screen, IPage
    {
        #region Properties

        public string Name { get; set; } = "BladeExpiredHandle";

        private bool _pageEnable = true;

        /// <summary>
        /// 页面使能
        /// </summary>
        public bool PageEnable
        {
            get => _pageEnable;
            set
            {
                _pageEnable = value;
                NotifyOfPropertyChange(nameof(PageEnable));
            }
        }

        #endregion

        #region Fields

        /// <summary>
        /// 报警信息
        /// </summary>
        private AlarmVMContent _alarmVMContent;

        /// <summary>
        /// 加工数据
        /// </summary>
        private ProcessTempData _processState;

        /// <summary>
        /// 刀片管理
        /// </summary>
        private BladeManager _bladeManager;

        /// <summary>
        /// 参数管理
        /// </summary>
        private SDCParameter _sdcParameter;

        #endregion

        #region Initialize Function

        /// <summary>
        /// initialize function
        /// </summary>
        public BladeExpiredAlarmHandlerViewModel()
        {
            _processState = IoC.Get<ProcessTempData>();
            _bladeManager = SDCManager.Instance.BladeManager;
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 刀片更换
        /// </summary>
        public void BtnBladeChange()
        {
            //RouterHelper.BladeExpiredHandle
            RouterHelper.Jump(RouterHelper.BladeReplace, _alarmVMContent, RouterHelper.BladeExpiredHandle, true);
        }

        /// <summary>
        /// 基准线
        /// </summary>
        public void BtnBaseline()
        {
            RouterHelper.Jump(RouterHelper.BaselineCalib, RouterHelper.BladeExpiredHandle, _alarmVMContent);
        }

        /// <summary>
        /// 继续切割
        /// </summary>
        public async void BtnContinue()
        {
            await Task.Run(() =>
            {
                try
                {
                    PageEnable = false;

                    if (_alarmVMContent != null)
                    {
                        if (Check())
                        {
                            if (!SDCManager.Instance.ProcessEnter.TurnToCHAngle())
                            {
                                return;
                            }

                            _alarmVMContent.HandleCallBack?.Invoke(GetHandleResult());

                            _alarmVMContent.ManualResetEvent.Set();

                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                GoBack(false);
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    PageEnable = true;
                }
            });
        }

        /// <summary>
        /// 界面弹出时触发
        /// </summary>
        /// <param name="args">弹出界面时传入信息</param>
        public void BeforePush(params object[] args)
        {
            if (args == null || args.Length == 0)
            {
                throw new Exception("报警信息未传入");
            }

            _alarmVMContent = args[0] as AlarmVMContent;
        }

        #endregion

        #region Private Function

        /// <summary>
        /// 换刀状态Check
        /// </summary>
        /// <returns>能否继续切割?</returns>
        private bool Check()
        {
            if (_processState.CutMethod != CutMethod.Z2)
            {
                if (_bladeManager.Z1BladeInfoItem.NeedNCS)
                {
                    LogService.LogShowString("Z1换刀后未测高,请先进行测高!");
                    return false;
                }
            }

            if (_processState.CutMethod != CutMethod.Z1)
            {
                if (_bladeManager.Z2BladeInfoItem.NeedNCS)
                {
                    LogService.LogShowString("Z2换刀后未测高,请先进行测高!");
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 获取当前的人工操作的返回值
        /// </summary>
        /// <returns>人工操作的返回值</returns>
        private HandleResult GetHandleResult()
        {
            HandleResult handleResult = HandleResult.Continue;
            if (_processState.CutMethod == CutMethod.Z1)
            {
                if (_bladeManager.Z1BladeInfoItem.IsChanged)
                {
                    handleResult = HandleResult.ChangeBlade;
                }
            }
            else if (_processState.CutMethod == CutMethod.Z2)
            {
                if (_bladeManager.Z2BladeInfoItem.IsChanged)
                {
                    handleResult = HandleResult.ChangeBlade;
                }
            }
            else
            {
                int currentCmdIndex = IoC.Get<CutHelper>().CmdIndex;
                var z1Enable = true;
                var z2Enable = true;
                if (currentCmdIndex >= 0 && currentCmdIndex < IoC.Get<CutHelper>().CutCmdData.Count) {
                    var cutCmdItem = IoC.Get<CutHelper>().CutCmdData[currentCmdIndex];
                    z1Enable = cutCmdItem?.Z1Info?.Enable ?? false;
                    z2Enable = cutCmdItem?.Z2Info?.Enable ?? false;
                }

                if ((z1Enable && _bladeManager.Z1BladeInfoItem.IsChanged) || 
                    (z2Enable && _bladeManager.Z2BladeInfoItem.IsChanged))
                {
                    handleResult = HandleResult.ChangeBlade;
                }
            }

            return handleResult;
        }

        private void GoBack(bool isAbortProcess)
        {
            if (isAbortProcess)
            {
                if (_processState.OperationType == ProcessOpType.SingleCut)
                {
                    RouterHelper.Jump(RouterHelper.AutoCut);
                }
                else if (_processState.OperationType == ProcessOpType.ManualCut)
                {
                    RouterHelper.Jump(RouterHelper.SemiAutoCut);
                }
                else if (_processState.OperationType == ProcessOpType.Sharpen)
                {
                    RouterHelper.Jump(RouterHelper.SharpenFormula);
                }
                else
                {
                    RouterHelper.Jump(RouterHelper.FullAutoCut);
                }
            }
            else
            {
                if (_processState.OperationType == ProcessOpType.SingleCut || _processState.OperationType == ProcessOpType.ManualCut)
                {
                    RouterHelper.Jump(RouterHelper.CutStatus);
                }
                else if (_processState.OperationType == ProcessOpType.Sharpen)
                {
                    RouterHelper.Jump(RouterHelper.SharpenStart);
                }
                else
                {
                    RouterHelper.Jump(RouterHelper.AutoCutStart);
                }
            }
        }


        #endregion
    }
}
