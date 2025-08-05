using MwFramework.ManagerService;
using MwFramework.Procedure;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.InputType;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.PublishEvent;
using Stylet;
using StyletIoC;
using System;
using System.Collections;
using System.Linq;

namespace MXSDC2023.BLL.Process.Cutting
{
    /// <summary>
    /// 切割总流程
    /// </summary>
    [Inject("CuttingMotion")]
    public class CuttingMotion : SimpEnumProcedure
    {
        #region Fields

        /// <summary>
        /// 测高流程
        /// </summary>
        private SetUpAction _setupAction = null;

        /// <summary>
        /// 输入参数
        /// </summary>
        private CuttingEnterInput _inputData = null;

        /// <summary>
        /// 切割辅助
        /// </summary>
        private CutHelper _cutCmdHelper = null;

        /// <summary>
        /// 事件通知
        /// </summary>
        private IEventAggregator _eventAggregator = null;

        /// <summary>
        /// 加工中数据记录
        /// </summary>
        private ProcessTempData _processTempData = null;

        private SDCParameter _sdcParameter;

        private DeviceManager _deviceManager;

        #endregion

        #region Propertys

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public CuttingMotion()
        {
            _setupAction = new SetUpAction();
            _cutCmdHelper = IoC.Get<CutHelper>();
            _eventAggregator = IoC.Get<IEventAggregator>();
            _processTempData = IoC.Get<ProcessTempData>();
            _sdcParameter = SDCManager.Instance.ParamterManager.Parameter;
            _deviceManager = SDCManager.Instance.DeviceManager;
        }
        #endregion

        #region Public Function

        #endregion

        #region Private Function

        /// <summary>
        /// 获取节点的入口时机
        /// </summary>
        protected override void ExecuteMethod()
        {
            //取输入参数
            this._inputData = this.Context.TriggerEvent.EventContext as CuttingEnterInput;
            base.ExecuteMethod();
        }
        
        /// <summary>
        /// 执行切割前动作
        /// </summary>
        /// <returns>中断位置</returns>
        protected override IEnumerable ExecuteEnumerable()
        {
            LogService.LogDebugInfo("流程引擎-CuttingMotionState-Start");

            yield return null;

            InitializeCutState();

            bool isContinueCut = _processTempData.IsContinueCut;

            SDCManager.Instance.CimService.CutStart();

            /*非磨刀流程的重新切割需要清除上次切割数据*/
            if (!isContinueCut && _inputData.CutActionType != CutActionType.Sharpen)
            {
                _cutCmdHelper.CutPosData.ClearCHCutlineData();
            }

            ////非继续切割时需清空磨刀/测高频率计数以保证在当次加工中频率计算的连续性
            //if(!isContinueCut)
            //{
            //    _cutCmdHelper.ClearSetUpSharpenIndex();
            //}

            yield return null;

            if (_inputData.CutActionType == CutActionType.AutoCut)
            {
                //isContinueCut = _cutCmdHelper.ShouldContinueCutting();
                if (!this.NCSBeforCutStart(isContinueCut))
                {
                    yield return null;

                    //TODO:结束流程
                    TurnToFinish();
                    yield break;
                }

                _eventAggregator.Publish(new WaferCutStateEventArgs(true));

                yield return null;
            }

            //非自动流程依旧需要保存此部分参数
            _cutCmdHelper.SaveCuttingParam(_processTempData.CutCHList, _processTempData.CutMethod, _processTempData.CutMode, _processTempData.CutDirection, _processTempData.OperationType);
            _cutCmdHelper.SaveRecipeInfoParam(_sdcParameter.RecipeInfoItem.Clone() as RecipeInfoItem);
            if (_sdcParameter.RecipeInfoItem.CutMode == CutMode.Sub_Index)
                _cutCmdHelper.SaveSubIndexItemParam(_sdcParameter.Sub_IndexItem.Clone() as Sub_IndexItem);

            /*切割通道排序*/
            EventAggregator.Publish(new CutOrderRefresh() { CutOrder = string.Join("", _cutCmdHelper.CutPosData.CutOrderChList.Select(s => (int)s + 1)) });

            LogService.LogDebugInfo("流程引擎-CuttingMotionState-NextEvent-End");

            yield return null;

            PublishEvent(1, new CuttingInput(_inputData.CutActionType, isContinueCut));

            _eventAggregator.Publish(new WaferCutStateEventArgs(false));

            yield break;
        }

        /// <summary>
        /// 更新切割状态
        /// </summary>
        public void InitializeCutState()
        {
            //下发主轴转速
            _deviceManager.PLCControler.SetCutSpeed(_processTempData.SpindleRevZ1, _processTempData.SpindleRevZ2);

            //启用PLC切割ID检测
            _deviceManager.PLCControler.SetCutLineCheck(true);
        }

        /// <summary>
        /// 切割前NCS测高
        /// </summary>
        /// <param name="isContinueCut">是否继续上一次切割</param>
        /// <returns>true:执行完成;false:</returns>
        private bool NCSBeforCutStart(bool isContinueCut)
        {
            if (_sdcParameter.BladeSetupParameter.SetupParameter.SetupBeforeStarting && _inputData.CutActionType == CutActionType.AutoCut &&
                _sdcParameter.FunctionSelectParameter.Item.NCSIsWork && !isContinueCut && !_processTempData.IsSetupBeforeStarting)
            {
                bool z1Execute = false, z2Execute = false;
                switch (_processTempData.CutMethod)
                {
                    case CutMethod.Z1:
                        z1Execute = true;
                        break;
                    case CutMethod.Z2:
                        z2Execute = true;
                        break;
                    case CutMethod.Dual:
                    case CutMethod.Step:
                    default:
                        z1Execute = true;
                        z2Execute = true;
                        break;
                }
                _processTempData.IsSetupBeforeStarting = true;
                return NCSSetup(z1Execute, z2Execute);
            }

            return true;
        }

        /// <summary>
        /// ncs 测高
        /// </summary>
        /// <param name="z1Execute">z1是否NCS</param>
        /// <param name="z2Execute">z2是否NCS</param>
        /// <returns>成功/失败</returns>
        private bool NCSSetup(bool z1Execute, bool z2Execute)
        {
            if (!z1Execute && !z2Execute)
            {
                return true;
            }

            try
            {
                LogService.LogDebugInfo($"切割前：NCS测高开始!");
                _setupAction.SetInput(new Tuple<bool, bool>(z1Execute, z2Execute));
                _setupAction.Do();
                LogService.LogDebugInfo($"切割前：NCS测高结束!");
                return true;
            }
            catch (ProcessCanceledException)
            {
                //TODO:直接结束
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 跳转到结束流程
        /// </summary>
        private void TurnToFinish()
        {
            // 重置预估时间初始化标志
            var uphStatisticHelper = IoC.Get<UPHStatisticHelper>();
            uphStatisticHelper.IsInitialStatistics = true;

            //跳转到结束流程
            LogService.LogDebugInfo("流程引擎-CuttingMotionState-ExitEvent-End");

            _eventAggregator.Publish(new WaferCutStateEventArgs(false));

            PublishEvent(2);
        }
        #endregion

        #region Destruct Function

        #endregion
    }
}
