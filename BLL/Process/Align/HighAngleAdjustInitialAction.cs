using Maxwell.SemiFramework.Data.Common;
using Maxwell.SemiFramework.Data.ProcessData;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.FullAutoMotion.Interfaces;
using Maxwell.SemiFramework.Models.Helper;
using MwFramework.Device;
using MwFramework.ManagerService;
using MwFramework.Procedure;
using MXSDC2023.BLL.Alarm;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.ProcessData;
using Stylet;
using StyletIoC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.Align
{
    /// <summary>
    /// 高倍角度拉直流程初始化 1：视觉参数配置 2：终止流程
    /// </summary>
    [Inject("HighAngleAdjustInitial")]
    public class HighAngleAdjustInitialAction : SimpEnumProcedure
    {
        [Inject]
        public IGetProcessPara GetProcessPara { get; set; }

        [Inject]
        public IGroupService GroupService { get; set; }

        /// <summary>
        /// 流程中使用数据
        /// </summary>
        private ProcessTempData _tempData;

        /// <summary>
        /// 视觉配置参数
        /// </summary>
        private VisionPrepareItem _visionPrepareItem;

        protected override IEnumerable ExecuteEnumerable()
        {
            LogService.LogDebugInfo("流程引擎-HighAngleAdjustInitialState-Start");

            yield return null;

            _tempData = IoC.Get<ProcessTempData>();

            AlignInfoRecipe alignInfoRecipe = GetProcessPara.GetAlignInfoRecipe();

            AlignProcedureHelper.Instance.ResetStepData(EAlignProcessStep.HighAngle);

            if (alignInfoRecipe != null)
            {
                HighAngleAlignInfoRecipe highAngleAlignInfoRecipe = alignInfoRecipe.HighAngleAlignInfoItem;

                if (highAngleAlignInfoRecipe != null)
                {
                    CHAngleItem chAngleItem = _tempData.CHAlignDic.Find(w => !w.IsAligned);

                    if (chAngleItem == null)
                    {
                        _tempData.OnAlignStepEvent.Reset();

                        LogService.LogDebugInfo("流程引擎-HighAngleAdjustInitialState-TerminateEvent-End");

                        yield return null;

                        PublishEvent(2);
                        yield break;
                    }
                    
                    _tempData.SetProcessChannel(chAngleItem.ChannelType);

                    HighAngleCHInfoItem highAngleCHInfoItem = highAngleAlignInfoRecipe.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == chAngleItem.ChannelType);

                    HardwareDevice device = DeviceManager.Instance.GetLowHighDeviceGroup(false);
                    double exposure = highAngleCHInfoItem.Exposure;
                    double gain = highAngleCHInfoItem.Gain;

                    ObservableCollectionExtension<LightConfigItem> lightConfig = highAngleCHInfoItem.LightConfigItemCollection;
                    int nextProcedureStep = 5;

                    _visionPrepareItem = new VisionPrepareItem(device, exposure, gain, lightConfig, nextProcedureStep, highAngleCHInfoItem.CurrentCH);

                    DriverLibResult stopGrabbingResult = SDCManager.Instance.DeviceManager.Camera_Low.Camera.StopGrabbing();

                    if (stopGrabbingResult != DriverLibResult.DriverLibNoError && stopGrabbingResult != DriverLibResult.DriverLibDeviceNotGrabbing)
                    {
                        HandleResult handleResult = AlarmManager.Instance.ShowAlarm(EAlarmType.LowCameraErrorAutoHandle, out _);

                        if (handleResult == HandleResult.Stop)
                        {
                            yield return null;

                            PublishEvent(2);
                            yield break;
                        }
                    }

                    DriverLibResult startGrabbingResult = SDCManager.Instance.DeviceManager.Camera_Hight.Camera.StartGrabbing();

                    if (startGrabbingResult != DriverLibResult.DriverLibNoError && startGrabbingResult != DriverLibResult.DriverLibDeviceAlreadyGrabbing)
                    {
                        HandleResult handleResult = AlarmManager.Instance.ShowAlarm(EAlarmType.HighCameraErrorAutoHandle, out _);

                        if (handleResult == HandleResult.Stop)
                        {
                            yield return null;

                            PublishEvent(2);
                            yield break;
                        }
                    }

                    //更新界面连续采集结果显示
                    EventAggregator?.Publish(new RefreshContinousImageEventArgs(device.Camera.Id));

                    _tempData.OnAlignStepEvent.Set(SDCManager.Instance.DeviceManager.Camera_Hight.Id);

                    LogService.LogDebugInfo("流程引擎-HighAngleAdjustInitialState-NextEvent-End");

                    yield return null;

                    PublishEvent(1, _visionPrepareItem);

                    yield break;
                }
            }

            _tempData.OnAlignStepEvent.Reset();

            LogService.LogDebugInfo("流程引擎-HighAngleAdjustInitialState-TerminateEvent-End");

            yield return null;

            PublishEvent(2);
            yield break;
        }
    }
}
