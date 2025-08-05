using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Data.Vision;
using Maxwell.SemiFramework.Models.Events;
using Maxwell.SemiFramework.Models.Exceptions;
using Maxwell.SemiFramework.Models.Helper;
using MwFramework.Device.Model;
using MwFramework.Device;
using MwFramework.ManagerService;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MXSDC2023.Common;
using System.Windows;
using Maxwell.SemiFramework.Data.Parameters;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel;

namespace MXSDC2023.BLL.Vision
{
    public class AutoThetaAdjustAction : DelegateBase
    {
        private const int TIMEOUTSECONDS = 60 * 1000;
        private SDCManager _sdcManager = null;
        private HighAngleCHInfoItem _highAngleCHInfoItem;
        private ProcessTempData _processTempData;
        private IEventAggregator _eventAggregator;
        private double _diameter; //晶圆直径
        private double _adjustPercent;//调整振幅
        private AlignInfoRecipe _alignInfoRecipe;
        private WaferInfoRecipe _waferInfoRecipe;
        private IAxis axisX = null;
        private IAxis axisY = null;
        private IAxis axisTh = null;

        public AutoThetaAdjustAction()
        {
            _sdcManager = SDCManager.Instance;
            _processTempData = IoC.Get<ProcessTempData>();
            _eventAggregator = IoC.Get<IEventAggregator>();
        }

        public override bool Check(object state)
        {
            _alignInfoRecipe = _sdcManager.ParamterManager.Parameter.AlignInfoItem;

            if (_alignInfoRecipe == null)
            {
                LogService.LogShowString("配方获取异常");
                return false;
            }

            _adjustPercent = _alignInfoRecipe.ThetaAdjustXAmplitudePercent;

            _waferInfoRecipe = _sdcManager.ParamterManager.Parameter.WaferInfoItem;

            if (_waferInfoRecipe == null)
            {
                LogService.LogShowString("配方获取异常");
                return false;
            }

            _diameter = _waferInfoRecipe.Diameter;

            _highAngleCHInfoItem = _alignInfoRecipe.HighAngleAlignInfoItem.HighAngleCHInfoItemCollection.Find(w => w.CurrentCH == _processTempData.UIShowChannel);

            if (_highAngleCHInfoItem == null)
            {
                LogService.LogShowString("配方获取异常");
                return false;
            }

            axisX = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_X);
            axisY = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Y_1);
            axisTh = _sdcManager.DeviceManager.GetAxisByName(AxisName.Axis_Theta);

            CheckAxisStatus(axisX);
            CheckAxisStatus(axisY);
            CheckAxisStatus(axisTh);

            return base.Check(state);
        }

        public override void Do(object state)
        {
            double initialPosX = axisX.State.ActualPos;
            double initialPosY = axisY.State.ActualPos;
            double initialPosTH = axisTh.State.ActualPos;

            // 获取步进
            double index = 0;
            if (_processTempData.UIShowChannel == EChannelType.CH1)
            {
                index = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch2Index;
            }
            else
            {
                index = _sdcManager.ParamterManager.Parameter.RecipeInfoItem.Ch1Index;
            }

            try
            {
                #region 高倍角度自动拉直-小距离调整

                Point waferCenter = Algorithm.Instance.GetPlateRotateCenterRealPos();

                Point inspectRealPtA_smallRange = new Point(waferCenter.X + _highAngleCHInfoItem.PointX, waferCenter.Y + _highAngleCHInfoItem.PointY);
                Point inspectRealPtB_smallRange = new Point(inspectRealPtA_smallRange.X + index, inspectRealPtA_smallRange.Y);

                AngleAdjustInHigh(0, inspectRealPtA_smallRange, inspectRealPtB_smallRange);

                #endregion

                #region 计算小距离调整后点坐标

                double currentAngle = axisTh.GetPositionImmediate();
                double offsetAngle = currentAngle - initialPosTH;

                Point rotateCenter = Algorithm.Instance.GetPlateRotateCenterRealPos();
                Point inspectRealPtA_longRange = Algorithm.Instance.CalPtPosAfterRotate(inspectRealPtA_smallRange, offsetAngle, rotateCenter);

                Point inspectRulerPtA_longRange = Algorithm.Instance.GetRulerByReal(_sdcManager.DeviceManager.Camera_Hight.Id, inspectRealPtA_longRange);

                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, inspectRulerPtA_longRange.X, false);
                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, inspectRulerPtA_longRange.Y, false);

                axisX.WaitPosition(TIMEOUTSECONDS);
                axisY.WaitPosition(TIMEOUTSECONDS);

                #endregion

                #region 高倍角度自动拉直-长距离调整

                double interval = _diameter * _adjustPercent / 100;
                int num = (int)(interval / index);

                if (num == 0)
                {
                    num = 1;
                }

                Point inspectRealPtB_longRange = new Point(inspectRealPtA_longRange.X + num * index, inspectRealPtA_smallRange.Y);

                AngleAdjustInHigh(1, inspectRealPtA_longRange, inspectRealPtB_longRange);

                LogService.LogShowString("拉直完成！");

                #endregion

                base.Do(state);
            }
            catch (ErrorInfoException ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, initialPosX, false);
                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, initialPosY, false);

                axisX.WaitPosition(TIMEOUTSECONDS);
                axisY.WaitPosition(TIMEOUTSECONDS);
            }
        }

        public override void Finish()
        {
            base.Finish();
        }

        private bool Pattern(EHighAnglePatternStep highAnglePatternStep, out ImageIdentificationResult result)
        {
            CameraData image = null;
            result = null;

            try
            {
                image = _sdcManager.DeviceManager.Camera_Hight.Camera.SnapImage();

                if (image == null)
                {
                    //相机自动重连
                    if (!CamReConnect())
                    {
                        LogService.LogShowString(_sdcManager.DeviceManager.Camera_Hight.Name + " 重连异常");
                        return false;
                    }

                    image = _sdcManager.DeviceManager.Camera_Hight.Camera.SnapImage();
                }

                Point currentPos = new Point(axisX.GetPositionImmediate(), axisY.GetPositionImmediate());

                IRecipeService recipeService = IoC.Get<IRecipeService>();

                string modelPath = recipeService.CurApplyRecipePath + _highAngleCHInfoItem.ModelFileName;

                //调用算法接口识别图像
                if (!Algorithm.Instance.PatternModel(image, _sdcManager.DeviceManager.Camera_Hight.Id, modelPath, currentPos, out result))
                {
                    LogService.LogShowString("高倍角度模板识别异常");
                    return false;
                }

                //将图片刷新至界面
                _eventAggregator?.Publish(new RefreshAccuracyPatternResultEventArgs(result));

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
            finally
            {
                image?.Dispose();
            }
        }

        private bool CheckAxisStatus(IAxis axis)
        {
            if (axis == null)
            {
                LogService.LogShowString(axis.Name + "轴硬件异常");
                return false;
            }

            if (!axis.State.Servo)
            {
                LogService.LogShowString(axis.Name + "轴未上使能");
                return false;
            }

            if (!axis.State.AlreadyHome)
            {
                LogService.LogShowString(axis.Name + "轴未回原点");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 相机重连
        /// </summary>
        private bool CamReConnect()
        {
            try
            {
                DriverLibResult res = DriverLibResult.DriverLibNoError;
                if (_sdcManager.DeviceManager.Camera_Hight.Camera.Camera.IsOpen)
                {
                    res = _sdcManager.DeviceManager.Camera_Hight.Camera.Camera.Close();

                    if (res != DriverLibResult.DriverLibNoError)
                    {
                        LogService.LogShowString(_sdcManager.DeviceManager.Camera_Hight.Name + " Close 异常，ErrorCode:" + res.ToString());
                        return false;
                    }

                    Thread.Sleep(200);
                }
                res = _sdcManager.DeviceManager.Camera_Hight.Camera.Camera.ReOpen();

                if (res != DriverLibResult.DriverLibNoError)
                {
                    LogService.LogShowString(_sdcManager.DeviceManager.Camera_Hight.Name + " ReOpen 异常，ErrorCode:" + res.ToString());
                    return false;
                }
                else
                {
                    LogService.LogShowString(_sdcManager.DeviceManager.Camera_Hight.Name + " 初始化成功");
                }

                return true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                return false;
            }
        }

        /// <summary>
        /// 高倍角度拉直
        /// </summary>
        /// <param name="index">0：短距离拉直调整 1：长距离拉直调整</param>
        /// <param name="pointARealPos">A点真值坐标</param>
        /// <param name="pointBRealPos">B点真值坐标</param>
        private void AngleAdjustInHigh(int index, Point pointARealPos, Point pointBRealPos)
        {
            //通过HighCamera识别两点进行角度精调 先进行近点两点拟合直线精调
            int time = 10;

            while (time > 0)
            {
                CheckCancel();

                if (!InspectPoint(pointARealPos, out Point inspectRulerPt1_smallRange))
                {
                    throw new ErrorInfoException("调整点A逼近失败");
                }

                CheckCancel();

                if (!InspectPoint(pointBRealPos, out Point inspectRulerPt2_smallRange))
                {
                    throw new ErrorInfoException("调整点B逼近失败");
                }

                CheckCancel();

                //计算角度进行精调
                double angle = Algorithm.Instance.GetLineAngle(inspectRulerPt1_smallRange, inspectRulerPt2_smallRange);

                _sdcManager.DeviceManager.AxisMotion.SafeRelativeMove(axisTh, angle, false);

                if (index > 0)
                {
                    if (Math.Abs(inspectRulerPt1_smallRange.Y - inspectRulerPt2_smallRange.Y) < 0.00045)
                    {
                        break;
                    }
                }
                else
                {
                    break;
                }

                time--;
            }
            if (time <= 0)
            {
                throw new ErrorInfoException(string.Format("第{0}次精调超过十次，没有达到第一次精调标准，请检查模板", index));
            }

            CheckCancel();
        }


        /// <summary>
        /// 识别并逼近模板点中心
        /// </summary>
        /// <param name="point_in_real"></param>
        /// <param name="point"></param>
        /// <returns></returns>
        private bool InspectPoint(Point point_in_real, out Point point)
        {
            point = new Point();

            Point ruler_point = point_in_real;
            Point currentPoint = new Point(axisX.State.ActualPos, axisY.State.ActualPos);

            double dx = ruler_point.X - currentPoint.X;
            double dy = ruler_point.Y - currentPoint.Y;

            if (Math.Abs(dx) > 0.001)
            {
                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, ruler_point.X, false);
            }

            if (Math.Abs(dy) > 0.001)
            {
                _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, ruler_point.Y, false);
            }

            //等待XY轴到位
            if (Math.Abs(dx) > 0.001)
            {
                axisX.WaitPosition(60 * 1000);
            }

            if (Math.Abs(dy) > 0.001)
            {
                axisY.WaitPosition(60 * 1000);
            }

            //寻找第一个点的坐标
            int retryCount = 3;
            int time = 10;

            while (time > 0)
            {
                CheckCancel();

                Thread.Sleep(500);

                Point center = new Point();
                currentPoint = new Point(axisX.GetPositionImmediate(), axisY.GetPositionImmediate());

                if (Pattern(EHighAnglePatternStep.Default, out ImageIdentificationResult result))
                {
                    retryCount = 3;
                    center = result.RulerCenter;

                    dx = center.X - currentPoint.X;
                    dy = center.Y - currentPoint.Y;

                    if (Math.Abs(dx) > 0.001 || Math.Abs(dy) > 0.001)
                    {

                        if (Math.Abs(dx) > 0.001)
                        {
                            _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisX, center.X, false);
                        }

                        if (Math.Abs(dy) > 0.001)
                        {
                            _sdcManager.DeviceManager.AxisMotion.SafeAbsoluteMove(axisY, center.Y, false);
                        }

                        if (Math.Abs(dx) > 0.001)
                        {
                            axisX.WaitPosition(60 * 1000);
                        }

                        if (Math.Abs(dy) > 0.001)
                        {
                            axisY.WaitPosition(60 * 1000);
                        }
                    }
                    else
                    {
                        point.X = center.X;
                        point.Y = center.Y;
                        break;
                    }

                    time--;
                }
                else
                {
                    if (retryCount > 0)
                    {
                        time--;
                        retryCount--;
                    }
                    else
                    {
                        if (result == null)
                        {
                            LogService.LogShowString("识别失败");
                            return false;
                        }
                        else
                        {
                            LogService.LogShowString(result.ErrString);
                            return false;
                        }
                    }
                }
            }

            if (time <= 0)
            {
                LogService.LogShowString("寻找第一个点位置超过十次，请检查模板");
                return false;
            }

            return true;
        }
    }
}
