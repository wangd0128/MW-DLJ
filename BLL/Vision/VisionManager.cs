using Maxwell.SemiFramework.Models.Helper;
using MaxwellFramework.Core.Attributes;
using MwFramework.Device.Model;
using MXSDC2023.Common;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Vision;
using SemiconductorVisionAlgorithm.SemiCalib;
using SemiconductorVisionAlgorithm.SemiconductorSDC;
using SemiconductorVisionAlgorithm.SemiParams;
using System;
using System.Runtime.InteropServices;

namespace MXSDC2023.BLL.Vision
{
    /// <summary>
    /// 视觉算法
    /// </summary>
    [Singleton]
    public class VisionManager
    {

        #region Fields
        /// <summary>
        /// 算法对象
        /// </summary>
        private SemiSDCAlgorithm _seminWheelCut=null;
        private CalibManager _calibManager;
        #endregion

        #region Porpertys

        #endregion

        #region Initialize Function
        public VisionManager() 
        {
            _seminWheelCut=new SemiSDCAlgorithm();
            this._calibManager = new CalibManager();
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 获取像素缩放比例
        /// </summary>
        /// <param name="serial_number">相机名称</param>
        /// <param name="xscale">x方向缩放</param>
        /// <param name="yscale">y方向缩放</param>
        /// <returns>
        /// true : 获取成功
        /// </returns>
        public bool GetCamScale(string serial_number, out double xscale, out double yscale)
        {
            return this._calibManager.get_pixel_scale(serial_number, 0, out xscale, out yscale);
        }

        /// <summary>
        /// Kerf检查
        /// </summary>
        /// <param name="image">原图</param>
        /// <param name="cameraName">相机名称</param>
        /// <param name="mainAxis">轴类型</param>
        /// <param name="x">检查位置x</param>
        /// <param name="y">检查位置y</param>
        /// <param name="parameter">kerf参数</param>
        /// <param name="targetYOffset">target偏移阈值</param>
        /// <param name="grayThreshold">灰度阈值</param>
        /// <param name="bladeThickness">刀片厚度</param>
        /// <param name="target_Y">targetY偏移</param>
        /// <param name="target_X">targetX偏移</param>
        /// <param name="target_Q">target得分</param>
        /// <param name="lg_Score">LG 得分</param>
        /// <param name="lg_Center">Lg 中心偏移</param>
        /// <param name="inspectResult">结果</param>
        /// <param name="outImg">结果图片</param>
        /// <returns>检查结果</returns>
        public bool KerCheck_ReturnImg(
            CameraData image,
            string cameraName,
            MainAxis mainAxis,
            double x,
            double y, 
            BladeKerfCheckParameter parameter,
            double targetYOffset,
            int sensitivity,
            double bladeThickness,
            double? target_Y,
            double? target_X,
            double? target_Q,
            double? lg_Score,
            double? lg_Center,
            out KerfCheckResult inspectResult,
            out CameraData outImg)
        {
            Camera camera = new Camera();
            inspectResult = new KerfCheckResult();
            outImg = null;
            SDCKerfCheckImage resultImg = null;
            try
            {

                SDCCheckMask mask1 = new SDCCheckMask(parameter.OutsideArea, parameter.InsideArea, parameter.InsideArea, parameter.OutsideArea);

                SDCKerfCheckParams params1 = new SDCKerfCheckParams();
                params1.Sigma = 2.0;
                params1.Prjwidth = 10;
                params1.Expthreshold = 200;
                //params1.Qthreshold = grayThreshold;
                params1.Sensitivity = sensitivity;
                params1.Upoffsetthreshold = 3;
                params1.Dwonoffsetthreshold = 10;
                params1.KerfWidth = bladeThickness;
                params1.ChippingCheckFlag = true; 
                params1.RCCCheckFunction = true; // RCC功能开启
                params1.AspectRatio = 9; // default RCC功能长宽比

                camera = image.ConverteToVisionImage();
                //camera.Ptr = image.ConverteToVisionImage();
                //camera.Height = (int)image.Height;
                //camera.Width = (int)image.Width;
                //camera.Type = "byte";

                SDCKerfCheckResultParams wheelCutParams = null;
                SDCKerfCheckStandard sDCCheck;
                //TODO:对应关系？
                SDCKerfCheckShowDate wheelCutShowDate = new SDCKerfCheckShowDate(mainAxis.ToString(), lg_Score, lg_Center, target_Y, target_X, target_Y, target_Q);
                sDCCheck = new SDCKerfCheckStandard(parameter.ScoreThreshold.Threshold , parameter.CenterErrorThreshold,parameter.MaxWidthThreshold.Threshold, parameter.MinWidthThreshold.Threshold, parameter.WidthChippingThreshold.Threshold,
                parameter.CenterChippingThreshold.Threshold, parameter.SizeChippingThreshold.Threshold, parameter.AreaChippingThreshold.Threshold, targetYOffset);


                SDCKerfCheckShowDate wheelCutShow = new SDCKerfCheckShowDate(mainAxis.ToString(), lg_Score, lg_Center, target_Y, target_X, target_Y, target_Q);
                if (!_seminWheelCut.SeminSDC_KerfCheck_With_Check(
                    camera,
                    cameraName,
                    mask1,
                    params1,
                    new Point(x,y),
                    wheelCutShow,
                    sDCCheck,
                    out resultImg,
                    out wheelCutParams))
                {
                    if (wheelCutParams is null)
                    {
                        LogService.LogDebugInfo("Kerf 检查失败,wheelCutParams 结果为空！");
                        inspectResult.Score = 0;
                
                    }
                    else
                    {
                        LogService.LogDebugInfo($"Kerf 检查失败,Point={wheelCutParams.Point:f5},CenterOffSet={wheelCutParams.CenterOffSet:f5},AverageWidth={wheelCutParams.AverageWidth:f5},MaxWidthWithChipping={wheelCutParams.MaxWidthWithChipping:f5},CentreToChippingWidth={wheelCutParams.CentreToChippingWidth:f5},MaxChippingHeight={wheelCutParams.MaxChippingHeight:f5},Area={wheelCutParams.Area:f5},Target={wheelCutParams.target},X={wheelCutParams.X},Y={wheelCutParams.Y},Q={wheelCutParams.Q}");

                        inspectResult.Score = (double)wheelCutParams.Point;
                    }
                    return false;
                }

                if (wheelCutParams == null)
                {
                    throw new Exception("识别失败，返回结果为空");
                }
                inspectResult.Score = (double)wheelCutParams.Point;
                LogService.LogDebugInfo($"Kerf 检测结果记录,Point={wheelCutParams.Point:f5},CenterOffSet={wheelCutParams.CenterOffSet:f5},AverageWidth={wheelCutParams.AverageWidth:f5},MaxWidthWithChipping={wheelCutParams.MaxWidthWithChipping:f5},CentreToChippingWidth={wheelCutParams.CentreToChippingWidth:f5},MaxChippingHeight={wheelCutParams.MaxChippingHeight:f5},Area={wheelCutParams.Area:f5},Target={wheelCutParams.target},X={wheelCutParams.X},Y={wheelCutParams.Y},Q={wheelCutParams.Q}");

                outImg = new CameraData(resultImg.ResultImage, image.Width, image.Height, MwFramework.Device.CustomPixelFormat.Rgb8Packed, 3, DateTime.Now);
                outImg.Bit = 3;
                inspectResult.Center = wheelCutParams.CenterOffSet;
                inspectResult.MinWidthWithoutChipp = wheelCutParams.Max_Width;
                inspectResult.MaxWidthWithChipp = wheelCutParams.MaxWidthWithChipping;
                inspectResult.CenterChippMaxDistance = wheelCutParams.CentreToChippingWidth;
                inspectResult.ChippSizeMaxWidth = wheelCutParams.MaxChippingLength;
                inspectResult.ChippSizeHeight = wheelCutParams.MaxChippingHeight;
                inspectResult.ChippMaxArea = wheelCutParams.Area;
                return true;
            }
            catch (Exception ex)
            {
                inspectResult.Score = 0;
                LogService.LogInfoException(ex);
                return false;
            }
            finally
            {
                if (camera.Ptr != null)
                {
                    Marshal.FreeHGlobal(camera.Ptr);
                }
            }

        }

        /// <summary>
        /// 镭痕识别
        /// </summary>
        /// <param name="image">图像</param>
        /// <param name="cameraName">相机名称</param>
        /// <param name="x">当前位置X</param>
        /// <param name="y">当前位置Y</param>
        /// <param name="mainAxis">主轴类型</param>
        /// <param name="grayThreshold">灰度阈值</param>
        /// <param name="offsetThreshold">中心偏移阈值</param>
        /// <param name="targetYOffset">Target检测阈值</param>
        /// <param name="lgKerfParameter">镭痕检测参数</param>
        /// <param name="target_Y">target检测Y偏移</param>
        /// <param name="target_X">target检测X偏移</param>
        /// <param name="target_Q">target检测得分</param>
        /// <param name="inspectResult">识别结果</param>
        /// <param name="score">识别得分</param>
        /// <param name="outImg">识别后图片</param>
        /// <returns>检查结果</returns>
        public bool LGKerCheckReturnImg(
            CameraData image,
            string cameraName,
            double x,
            double y,
            MainAxis mainAxis,
            int sensitivity,
            double offsetThreshold,
            double targetYOffset,
            BladeKerfCheckParameter lgKerfParameter,
            double? target_Y,
            double? target_X,
            double? target_Q,
            out KerfCheckResult inspectResult,
            out double score,
            out CameraData outImg)
        {
            Camera camera = new Camera();
            inspectResult = new KerfCheckResult();
            score = 0;
            outImg = null;
            SDCKerfCheckImage resultImg = null;
            try
            {
                SDCCheckMask mask1 = new SDCCheckMask(lgKerfParameter.OutsideArea, lgKerfParameter.InsideArea, lgKerfParameter.InsideArea, lgKerfParameter.OutsideArea);

                SDCKerfCheckParams params1 = new SDCKerfCheckParams();
                params1.Sigma = 2.0;
                params1.Prjwidth = 10;
                params1.Expthreshold = 200;
                params1.Sensitivity = sensitivity;
                params1.Upoffsetthreshold = 3;
                params1.Dwonoffsetthreshold = 10;
                params1.ChippingCheckFlag = true;

                camera = image.ConverteToVisionImage();

                //camera.Ptr = ImageHelper.GetImageHandle(image);
                //camera.Height = (int)image.Height;
                //camera.Width = (int)image.Width;
                //camera.Type = "byte";

                SDCKerfCheckResultParams wheelCutParams = null;
      
                SDCKerfCheckShowDate wheelCutShowDate = new SDCKerfCheckShowDate(mainAxis.ToString(), null, null, target_Y, target_X, target_Y, target_Q);
                SDCKerfCheckStandard sDCCheck;
                sDCCheck = new SDCKerfCheckStandard(lgKerfParameter.ScoreThreshold.Threshold, offsetThreshold, lgKerfParameter.MaxWidthThreshold.Threshold, lgKerfParameter.MinWidthThreshold.Threshold, lgKerfParameter.WidthChippingThreshold.Threshold,
                 lgKerfParameter.CenterChippingThreshold.Threshold, lgKerfParameter.SizeChippingThreshold.Threshold, lgKerfParameter.AreaChippingThreshold.Threshold, targetYOffset);

                if (!this._seminWheelCut.SeminSDC_LaserCheck_With_Check(
                    camera,
                    cameraName,
                    mask1,
                    params1,
                    new Point(x, y),
                    wheelCutShowDate,
                    sDCCheck,
                    out resultImg,
                    out wheelCutParams))
                {
                    score = wheelCutParams.Point == null ? 0 : (double)wheelCutParams.Point;
                    return false;
                }
                score = wheelCutParams.Point == null ? 0 : (double)wheelCutParams.Point;
                if (wheelCutParams == null)
                {
                    throw new Exception("识别失败，返回结果为空");
                }
                LogService.LogDebugInfo($"LGKerf 检测结果记录,Z1_Point={wheelCutParams.Point?.ToString("0.00000")},CenterOffSet={wheelCutParams.CenterOffSet},AverageWidth={wheelCutParams.AverageWidth.ToString("0.00000")},Max_W={wheelCutParams.MaxWidthWithChipping},Half_W={wheelCutParams.CentreToChippingWidth.ToString("0.00000")},MaxChippingHeight={wheelCutParams.MaxChippingHeight},Area={wheelCutParams.Area.ToString("0.00000")},Target={wheelCutParams.target},X={wheelCutParams.X?.ToString("0.00000")},Y={wheelCutParams.Y?.ToString("0.00000")},Q={wheelCutParams.Q?.ToString("0.00000")}");
                outImg = new CameraData(resultImg.ResultImage, image.Width, image.Height, MwFramework.Device.CustomPixelFormat.Rgb8Packed, 3, DateTime.Now);
                outImg.Bit = 3;
                inspectResult.Center = wheelCutParams.CenterOffSet;
                inspectResult.MinWidthWithoutChipp = wheelCutParams.Max_Width;
                inspectResult.MaxWidthWithChipp = wheelCutParams.MaxWidthWithChipping;
                inspectResult.CenterChippMaxDistance = wheelCutParams.CentreToChippingWidth;
                inspectResult.ChippSizeMaxWidth = wheelCutParams.MaxChippingLength;
                inspectResult.ChippSizeHeight = wheelCutParams.MaxChippingHeight;
                inspectResult.ChippMaxArea = wheelCutParams.Area;
                inspectResult.Score = wheelCutParams.Point.HasValue ? wheelCutParams.Point.Value : 0;

                return true;
            }
            catch (Exception ex)
            {
                score = 0;
                LogService.LogInfoException(ex);
                return false;
            }
            finally
            {
                if (camera.Ptr != null)
                {
                    Marshal.FreeHGlobal(camera.Ptr);
                }
            }

        }

        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion

    }
}
