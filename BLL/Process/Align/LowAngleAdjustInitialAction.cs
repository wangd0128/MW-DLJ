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
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.Common;
using MXSDC2023.Models;
using MXSDC2023.Models.Alarm;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.ProcessData;
using Stylet;
using StyletIoC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.Align
{
    /// <summary>
    /// 低倍角度拉直流程初始化 1：视觉参数配置 2：终止流程
    /// </summary>
    [Inject("LowAngleAdjustInitial")]
    public class LowAngleAdjustInitialAction : SimpEnumProcedure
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

        /// <summary>
        /// 执行语句
        /// </summary>
        /// <returns>结果</returns>
        protected override IEnumerable ExecuteEnumerable()
        {
            LogService.LogDebugInfo("流程引擎-LowAngleAdjustInitialState-Start");

            yield return null;

            _tempData = IoC.Get<ProcessTempData>();
            SDCManager.Instance.CimService.AlignmentStart(0,0,0,0,0,0,0,0,0,0);

            if (LowAngleInitial())
            {
                _tempData.OnAlignStepEvent.Set(SDCManager.Instance.DeviceManager.Camera_Low.Id);

                LogService.LogDebugInfo("流程引擎-LowAngleAdjustInitialState-NextEvent-End");

                yield return null;

                PublishEvent(1, _visionPrepareItem);
                yield break;
            }
            else
            {
                _tempData.OnAlignStepEvent.Reset();

                LogService.LogDebugInfo("流程引擎-LowAngleAdjustInitialState-TerminateEvent-End");

                yield return null;

                PublishEvent(2);
                yield break;
            }
        }

        private bool LowAngleInitial()
        {
            try
            {
                AlignInfoRecipe alignInfoRecipe = GetProcessPara.GetAlignInfoRecipe();
                WaferInfoRecipe waferInfoRecipe = GetProcessPara.GetWaferInfoRecipe();
                RecipeInfoItem recipeInfoItem = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;

                AlignProcedureHelper.Instance.ResetStepData(EAlignProcessStep.LowAngle);

                if (alignInfoRecipe != null)
                {
                    LowAngleAlignInfoRecipe lowAngleAlignInfoRecipe = alignInfoRecipe.LowAngleAlignInfoItem;

                    if (lowAngleAlignInfoRecipe != null)
                    {
                        HardwareDevice device = DeviceManager.Instance.GetLowHighDeviceGroup(true);
                        double exposure = lowAngleAlignInfoRecipe.Exposure;
                        double gain = lowAngleAlignInfoRecipe.Gain;

                        ObservableCollectionExtension<LightConfigItem> lightConfig = lowAngleAlignInfoRecipe.LightConfigItemCollection;
                        int nextProcedureStep = 4;

                        _visionPrepareItem = new VisionPrepareItem(device, exposure, gain, lightConfig, nextProcedureStep);

                        //在低倍流程中对位流程标识初始化
                        _tempData.CHAlignDic.Clear();

                        if (waferInfoRecipe != null)
                        {
                            foreach (var item in waferInfoRecipe.ChannelInfoItemList)
                            {
                                bool isCurrentCHNeedAlign = true;

                                if (recipeInfoItem.CutMode == Models.EnumType.CutMode.Sub_Index)
                                {
                                    Sub_IndexItem subIndexItem = SDCManager.Instance.ParamterManager.Parameter.Sub_IndexItem;

                                    var subIndexCHItem = subIndexItem.GetSubIndexDic()[item.WaferChannel];

                                    var orderList = StringHelper.Four_digit_integer_parse(subIndexItem.ChOrder.ToString());

                                    // Fix B03608 和产品确认 设置切割顺序不影响是否需要对位的逻辑
                                    // bool skipCurrentCH = !orderList.Contains((int)subIndexCHItem.ChannelType + 1);

                                    //if (/*(!subIndexCHItem.EnableCH) ||*/ (subIndexCHItem.BindingCH != "None") /*|| skipCurrentCH*/)
                                    //{
                                    //    isCurrentCHNeedAlign = false;
                                    //}

                                    if (item.WaferChannel == EChannelType.CH3 || item.WaferChannel == EChannelType.CH4)
                                    {
                                        isCurrentCHNeedAlign = false;
                                    }
                                }

                                if ((!item.IsCHUsed) || (!isCurrentCHNeedAlign))
                                {
                                    continue;
                                }

                                //低倍流程开启时将对应CH的AngleOffset清0
                                item.AngleOffset = 0;

                                _tempData.CHAlignDic.Add(new CHAngleItem(item.WaferChannel, false));
                            }
                        }

                        //关闭高倍相机连续采集
                        DriverLibResult stopGrabResult = SDCManager.Instance.DeviceManager.Camera_Hight.Camera.StopGrabbing();

                        if (stopGrabResult != DriverLibResult.DriverLibNoError && stopGrabResult != DriverLibResult.DriverLibDeviceNotGrabbing)
                        {
                            HandleResult handleResult = AlarmManager.Instance.ShowAlarm(EAlarmType.HighCameraErrorAutoHandle, out _);

                            if (handleResult == HandleResult.Stop)
                            {
                                return false;
                            }
                        }

                        DriverLibResult startGrabResult = SDCManager.Instance.DeviceManager.Camera_Low.Camera.StartGrabbing();

                        if (startGrabResult != DriverLibResult.DriverLibNoError && startGrabResult != DriverLibResult.DriverLibDeviceAlreadyGrabbing)
                        {
                            bool isneedAlarm = true;
                            if (startGrabResult == DriverLibResult.DriverLibDeviceNotOpen)
                            {
                                isneedAlarm = false;
                                if (!DeviceExtensionHelper.Instance.CameraReconnet(SDCManager.Instance.DeviceManager.Camera_Low.Camera))
                                {
                                    isneedAlarm = true;
                                }
                                else
                                {
                                    SDCManager.Instance.DeviceManager.Camera_Low.Camera.StartGrabbing();
                                }
                            }
                            if (isneedAlarm && AlarmManager.Instance.ShowAlarm(EAlarmType.LowCameraErrorAutoHandle, out _) == HandleResult.Stop)
                            {
                                return false;
                            }
                        }

                        //更新界面连续采集结果显示
                        EventAggregator?.Publish(new RefreshContinousImageEventArgs(device.Camera.Id));

                        SDCManager.Instance.DeviceManager.PLCControler.CameraBlow(true);

                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
        }

    }
}
