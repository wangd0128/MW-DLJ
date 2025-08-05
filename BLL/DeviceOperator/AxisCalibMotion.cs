using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL.BladeOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Cutting;
using MXSDC2023.BLL.Vision;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.Vision;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.BLL.DeviceOperator
{
    /// <summary>
    /// 轴修正流程
    /// </summary>
    public class AxisCalibMotion : DelegateBase
    {
        /// <summary>
        /// 构造器
        /// </summary>
        public AxisCalibMotion()
        {
            _cutHelper = IoC.Get<CutHelper>();
            _visionManager = IoC.Get<VisionManager>();
            _deviceManager = DeviceManager.Instance;
            _sdcManager = SDCManager.Instance;
            _eventAggregator = IoC.Get<IEventAggregator>();
        }

        #region Private Fields

        /// <summary>
        /// 切割辅助
        /// </summary>
        private CutHelper _cutHelper = null;

        /// <summary>
        /// 设备管理器
        /// </summary>
        private DeviceManager _deviceManager;

        /// <summary>
        /// 算法管理器
        /// </summary>
        private VisionManager _visionManager = null;

        /// <summary>
        /// 总管理器
        /// </summary>
        private SDCManager _sdcManager = null;

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator _eventAggregator = null;

        #endregion

        public override void Do(object state)
        {
            var isError = false;
            try
            {
                MainAxis mainAxisType = (MainAxis)state;
                var channelCutlineData = _cutHelper.CutPosData.GetCHCutlineData(EChannelType.CH1).Cutlines;
                WaferInfoRecipe waferInfoRecipe = ParameterManager.Instance.Parameter.WaferInfoItem;
                ChannelInfoItem ch1InfoItem = waferInfoRecipe.ChannelInfoItemList.Find(w => w.WaferChannel == EChannelType.CH1);
                if (channelCutlineData == null)
                {
                    LogService.LogShowString("切割数据未生成");
                    return;
                }

                if (channelCutlineData.Count == 0)
                {
                    LogService.LogShowString("切割数据未生成");
                    return;
                }


                var bladeToCameraOffsetX1 = _sdcManager.ParamterManager.Parameter.OffsetParameter.BladeToCameraOffsetX1;
                for (int i = 0; i < channelCutlineData.Count; i++)
                {
                    CutLineItem cutline = channelCutlineData[i];
                    Point midRealPoint = new Point(cutline.MiddleX - bladeToCameraOffsetX1, cutline.GetVisionY(mainAxisType == MainAxis.Z1));
                    Point midRulerPointInHigh = Algorithm.Instance.GetRealByRuler(DeviceManager.Instance.Camera_Hight.Camera.DeviceName, midRealPoint);
                    _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Theta), ch1InfoItem.Angle + ch1InfoItem.AngleOffset, false);
                    _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_X), midRulerPointInHigh.X, false);
                    _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Y_1), midRulerPointInHigh.Y, false);

                    _deviceManager.GetAxisByName(AxisName.Axis_Theta).WaitPosition(60 * 1000);
                    _deviceManager.GetAxisByName(AxisName.Axis_X).WaitPosition(60 * 1000);
                    _deviceManager.GetAxisByName(AxisName.Axis_Y_1).WaitPosition(60 * 1000);
                    Thread.Sleep(1000);
                    var bladeKerfCheckParameter = _sdcManager.ParamterManager.Parameter.KerfCheckItem.GetKerfCheckParameter(mainAxisType);
                    var parameter = _sdcManager.ParamterManager.Parameter.KerfCheckItem;
                    var bladeThickness = mainAxisType == MainAxis.Z1 ? BladeManager.Instance.Z1BladeInfoItem.BladeThickness : BladeManager.Instance.Z2BladeInfoItem.BladeThickness;
                    while (true)
                    {
                        CheckCancel();

                        bool flag = true;
                        var x = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_X));
                        var y = _deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_Y_1));
                        Point currentPoint = new Point(x, y);
                        KerfCheckResult inspectResult = null;
                        CameraData resultImg = null;
                        CameraData imge = null;
                        try
                        {
                            #region 采图
                            MwCameraExtend highCCD = _deviceManager.Camera_Hight;

                            if (!highCCD.Camera.IsGrabbing)
                            {
                                highCCD.Camera.StartGrabbing();
                            }

                            Thread.Sleep(100);

                            imge = highCCD.Camera.SnapImage();

                            //相机重连
                            if (imge is null)
                            {
                                _deviceManager.HighCameraReConnect();

                                Thread.Sleep(100);

                                imge = highCCD.Camera.SnapImage();
                            }
                            #endregion
                            var sensitivity = mainAxisType == MainAxis.Z1 ? parameter.Z1Sensitivity : parameter.Z2Sensitivity;
                            if (_visionManager.KerCheck_ReturnImg(imge, highCCD.Id, mainAxisType, currentPoint.X, currentPoint.Y, bladeKerfCheckParameter, parameter.Yoffset, sensitivity, bladeThickness,
                                                        null, null, null, null, null, out inspectResult, out resultImg))
                            {
                                if (inspectResult == null)
                                {
                                    flag = false;
                                }
                                else
                                {
                                    _eventAggregator?.Publish(new BladeCalibResultEventArgs(i, currentPoint.Y, inspectResult.Center));
                                    break;
                                }
                            }
                            else
                            {
                                inspectResult = null;
                                flag = false;
                            }
                        }
                        catch (Exception ex)
                        {
                            LogService.LogShowString(ex.Message);
                            flag = false;
                        }
                        finally
                        {
                            imge?.Dispose();
                        }

                        if (!flag)
                        {
                            if (MaxwellControl.Controls.MessageBox.Show("是否重试", null, "确认", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Cancel) != MessageBoxResult.Yes)
                            {
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex, true);
                isError = true;
            }

            var tip = isError ? "识别异常结束" : "识别完成";
            LogService.LogShowString(tip);
        }

        #region Private Methods

        #endregion
    }

    /// <summary>
    /// 刀痕检测结果
    /// </summary>
    public class BladeCalibResultEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 构造器
        /// </summary>
        /// <param name="index">切割道Id</param>
        /// <param name="position">当前相机位置Y</param>
        /// <param name="offset">中心偏移</param>
        public BladeCalibResultEventArgs(int index, double position, double offset)
        {
            Index = index;
            Position = position;
            Offset = offset;
        }

        /// <summary>
        /// 切割道Id
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 当前相机位置Y
        /// </summary>
        public double Position { get; set; }

        /// <summary>
        /// 中心偏移
        /// </summary>
        public double Offset { get; set; }
    }
}
