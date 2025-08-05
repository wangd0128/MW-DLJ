using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.ProcessData;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.UIComponent.Components.ViewModel;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Common.Command;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.UIComponent.Recipe.View;
using MXSDC2023.UIComponent.UIHelper;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MXSDC2023.UIComponent.ProcessOperation.Alarm.ViewModel
{
    /// <summary>
    /// 对准故障排除界面
    /// </summary>
    public class AlignTroubleShootingViewModel : Screen, IPage
    {
        /// <summary>
        /// 界面名
        /// </summary>
        public string Name { get; set; } = "AlignAlarmHandler";

        private AlarmVMContent _alarmVMContent;
        private SDCManager _sdcManager;
        private ProcessTempData _processTempData;
        private ManualResetEventSlim _needReAlignEvent;

        /// <summary>
        /// 界面锁定管控
        /// </summary>
        private UIManagerHelper _uiManagerHelper;

        /// <summary>
        /// 当前对准步骤对应相机ID
        /// </summary>
        private string _cameraId = string.Empty;

        /// <summary>
        /// Initialize Function
        /// </summary>
        /// <param name="uiManagerHelper">界面锁定管控类</param>
        public AlignTroubleShootingViewModel(UIManagerHelper uiManagerHelper)
        {
            _needReAlignEvent = new ManualResetEventSlim(false);
            _sdcManager = SDCManager.Instance;
            _processTempData = _sdcManager.ProcessData;
            _uiManagerHelper = uiManagerHelper;
        }

        /// <summary>
        /// 重试对准、切割
        /// </summary>
        public void RetryAlignAction()
        {
            if (_alarmVMContent != null)
            {
                //只要用户进行人工干预均认为重置对位计时
                _processTempData.LogAlignTime(true);

                if (_needReAlignEvent.Wait(10))
                {
                    _alarmVMContent.HandleCallBack?.Invoke(HandleResult.RetryAlign);
                }
                else
                {
                    _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Retry);
                }

                _needReAlignEvent.Reset();

                RefreshDataManager.Instance.UpdateRecipeEvent -= RefreshDataManager_UpdateRecipeEvent;

                _alarmVMContent.ManualResetEvent.Set();
                AlarmManager.Instance.IsAlignTrouble = false;
                if (_processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
                {
                    _uiManagerHelper.DisableRecipeView();

                    RouterHelper.Jump(RouterHelper.AutoCutStart);
                }
                else
                {
                    RouterHelper.Jump(RouterHelper.AutoAlignVision, RouterHelper.ManualAlignment, false);
                }
            }
        }

        /// <summary>
        /// 手动对准
        /// </summary>
        public void ManualAlignAction()
        {
            //判断当前是否在全自动运行过程中 非自动切割模式下无法进行手动对准
            if (SDCManager.Instance.ProcessData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
            {
                _uiManagerHelper.DisableRecipeView();

                RefreshDataManager.Instance.UpdateRecipeEvent -= RefreshDataManager_UpdateRecipeEvent;

                RouterHelper.Jump(RouterHelper.ManualAlignment, RouterHelper.AlignHandler, _alarmVMContent);

                //var ch = IoC.Get<ProcessTempData>().CurrentChannel;
                //var chParameter = IoC.Get<SDCParameter>().WaferInfoItem.ChannelInfoItemList.Find(r => r.WaferChannel == ch);
                //double angle = chParameter.Angle + chParameter.AngleOffset;
                //IoC.Get<SafeAxisMotion>().SafeAbsoluteMove(DeviceManager.Instance.GetAxisByName(AxisName.Axis_Theta), angle, true);
            }
            else
            {
                LogService.LogShowString("非自动加工模式下无法于报警界面进行手动对准");
            }
        }

        /// <summary>
        /// 卸片
        /// </summary>
        public void ExitWaferAction()
        {
        }

        /// <summary>
        /// 目标识别验证
        /// </summary>
        public void RetrySpecialAlignAction()
        {
            if (SDCManager.Instance.ProcessAlignMotion.StartAlignVertify(_processTempData.OperationType, false))
            {
                //只要进入过目标识别验证动作 为排除目标识别验证对流程的影响
                _needReAlignEvent.Set();

                _uiManagerHelper.DisableRecipeView();

                //切入自动对准界面
                RouterHelper.Jump(RouterHelper.AlignVertifyVision, RouterHelper.AlignHandler, true);
            }
        }

        /// <summary>
        /// 切割参数变更
        /// </summary>
        public void ChangeRecipeAction()
        {
            _needReAlignEvent.Set();

            _uiManagerHelper.EnableRecipeView();

            RouterHelper.PageNameJumpInRecipe = RouterHelper.GetSelectedPageName();

            //额外封送上下文参数
            RouterHelper.Jump(RouterHelper.RecipeInfo, _alarmVMContent, RouterHelper.AlignHandler);
        }

        private void RefreshDataManager_UpdateRecipeEvent()
        {
            _needReAlignEvent.Set();
        }

        /// <summary>
        /// 全自动操作终止
        /// </summary>
        public void AbortFullAutoAction()
        {
            RefreshDataManager.Instance.UpdateRecipeEvent -= RefreshDataManager_UpdateRecipeEvent;

            RouterHelper.Jump(RouterHelper.AbortFullAuto, RouterHelper.AlignHandler);

            //if (_alarmVMContent != null)
            //{
            //    _alarmVMContent.HandleCallBack?.Invoke(HandleResult.Stop);
            //    _alarmVMContent.ManualResetEvent.Set();
            //}
            AlarmManager.Instance.IsAlignTrouble = false;
            if (_processTempData.OperationType == Models.EnumType.ProcessOpType.AutoCut)
            {
                _uiManagerHelper.DisableRecipeView();
            }
        }

        /// <summary>
        /// 目标识别操作
        /// </summary>
        public void TargetAlignAction()
        {
            _uiManagerHelper.DisableRecipeView();

            List<EChannelType> channelList = new List<EChannelType>() { EChannelType.CH1, EChannelType.CH2 };

            //当前BindingCH无法为空则暂不考虑SubIndex通道启用不启用时对于模板制作的影响
            if (SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.CutMode == Models.EnumType.CutMode.Sub_Index)
            {

            }

            if (!AlignTeachFlowManager.Instance.InitialStep("/" + LangGet.GetMessage(RouterHelper.AlignHandler),channelList))
            {
                LogService.LogShowString("当前无选择配方，目标识别初始化失败");
            }

            AlignTeachStepItem item = AlignTeachFlowManager.Instance.GetNextItem();

            if (item != null)
            {
                RefreshDataManager.Instance.UpdateRecipeEvent -= RefreshDataManager_UpdateRecipeEvent;
                RefreshDataManager.Instance.UpdateRecipeEvent += RefreshDataManager_UpdateRecipeEvent;

                Maxwell.SemiFramework.UIComponent.UIHelper.ExtensionFuncHelper.Instance.ExFuncCommand = new DelegateCommand(Reback);
                RouterHelper.Jump(RouterHelper.SemiLowAngleAlign, item.WaferChannel);
            }
        }

        /// <summary>
        /// 光量变更（此处数据变更仅对当前片生效，根据流程流转重试逻辑）
        /// </summary>
        public void VisionConfigAction()
        {
            _uiManagerHelper.DisableRecipeView();

            //获取当前对位流程使用的相机
            HardwareDevice device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);

            if (_processTempData.OnAlignStepEvent.WaitOne(10, out string cameraId))
            {
                _cameraId = cameraId;

                if (cameraId == SDCManager.Instance.DeviceManager.Camera_Hight.Id)
                {
                    device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);
                }
            }

            Action saveDataAction = WriteVisionEvent;

            RouterHelper.Jump(RouterHelper.SemiVisionConfig, device, FocusType.Normal, saveDataAction);
        }

        /// <summary>
        /// 界面弹出时触发
        /// </summary>
        /// <param name="args">弹出界面时传入信息</param>
        public void BeforePush(params object[] args)
        {
            if (args == null || args.Length == 0)
            {
                LogService.LogDebugInfo("报警信息未传入");
                return;
            }

            AlarmVMContent alarmVMContent = args[0] as AlarmVMContent;

            if (alarmVMContent != null)
            {
                _alarmVMContent = alarmVMContent;
            }

            AlarmManager.Instance.IsAlignTrouble = true;
        }

        /// <summary>
        /// 目标识别后重新切入此界面
        /// </summary>
        /// <param name="obj">传入参数</param>
        private void Reback(object obj)
        {
            RouterHelper.Jump(RouterHelper.AlignHandler, _alarmVMContent);

            Maxwell.SemiFramework.UIComponent.UIHelper.ExtensionFuncHelper.Instance.ExFuncCommand = null;
        }

        /// <summary>
        /// 把光量调整后的值写进配方
        /// </summary>
        private void WriteVisionEvent()
        {
            try
            {
                AlignInfoRecipe alignInfoRecipe = _sdcManager.ParamterManager.Parameter.AlignInfoItem.Clone() as AlignInfoRecipe;

                if (_cameraId == SDCManager.Instance.DeviceManager.Camera_Low.Id)
                {
                    HardwareDevice device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(true);

                    alignInfoRecipe.LowAngleAlignInfoItem.Gain = (int)device.Gain;
                    alignInfoRecipe.LowAngleAlignInfoItem.Exposure = (int)device.Exposure;
                    alignInfoRecipe.LowAngleAlignInfoItem.LightConfigItemCollection[0].Value = device.Lights[0].Intensity;
                    alignInfoRecipe.LowAngleAlignInfoItem.LightConfigItemCollection[1].Value = device.Lights[1].Intensity;
                    alignInfoRecipe.LowAngleAlignInfoItem.LightConfigItemCollection[2].Value = device.Lights[2].Intensity;

                    LogService.LogInfoProcess($"LL,{alignInfoRecipe.LowAngleAlignInfoItem.Exposure},{alignInfoRecipe.LowAngleAlignInfoItem.Gain}");
                }
                else if (_cameraId == SDCManager.Instance.DeviceManager.Camera_Hight.Id)
                {
                    HardwareDevice device = _sdcManager.DeviceManager.GetLowHighDeviceGroup(false);

                    HighAngleCHInfoItem channelInfoItem = alignInfoRecipe.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == _processTempData.CurrentChannel);

                    if (channelInfoItem != null)
                    {
                        channelInfoItem.Gain = (int)device.Gain;
                        channelInfoItem.Exposure = (int)device.Exposure;
                        channelInfoItem.LightConfigItemCollection[0].Value = device.Lights[0].Intensity;
                        channelInfoItem.LightConfigItemCollection[1].Value = device.Lights[1].Intensity;
                        channelInfoItem.LightConfigItemCollection[2].Value = device.Lights[2].Intensity;

                        LogService.LogInfoProcess($"HL,{channelInfoItem.Exposure},{channelInfoItem.Gain}");
                    }
                }

                _sdcManager.ParamterManager.UpdateApplyRecipeParameter(alignInfoRecipe);
            }
            catch(Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

    }
}
