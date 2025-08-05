using Maxwell.SemiFramework.Models.Helper;
using Maxwell.SemiFramework.Data.Recipes;
using MaxwellFramework.Core.Attributes;
using MwFramework.Device;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using System;
using System.Windows;
using System.Linq;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using MXSDC2023.Models.Parameter;
using Maxwell.SemiFramework.Data.Interfaces;

namespace MXSDC2023.BLL.SemiFramework
{
    /// <summary>
    /// 行业平台使用
    /// </summary>
    [Singleton]
    public class SemiMotion
    {
        #region Fields

        /// <summary>
        /// 参数管理
        /// </summary>
        private ParameterManager _parameterManager;

        /// <summary>
        /// 硬件
        /// </summary>
        private DeviceManager _deviceManager;

        #endregion

        #region Porpertys

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public SemiMotion()
        {
            _parameterManager = ParameterManager.Instance;
            _deviceManager = DeviceManager.Instance;
        }
        #endregion

        #region Public Function

        /// <summary>
        /// PLC自动聚焦前检查
        /// </summary>
        /// <returns>
        /// true : 执行
        /// <br/>
        /// false: 不执行
        /// </returns>
        public bool IsCheckAutoFocusByPLC()
        {
            return true;
        }

        /// <summary>
        /// 计算产品厚度
        /// </summary>
        /// <param name="cameraName">相机名称</param>
        /// <param name="focusPos">产品焦距位置</param>
        /// <param name="thickness">厚度值</param>
        public void CalculateWaferThickness(string cameraName, double focusPos, out double thickness)
        {
            if (cameraName == _deviceManager.Camera_Low.Id)
            {
                thickness = _parameterManager.Parameter.VisionSetting.LowItem.CameraFocus - focusPos;
            }
            else
            {
                thickness = _parameterManager.Parameter.VisionSetting.HighItem.CameraFocus - focusPos;
            }
        }

        /// <summary>
        /// 获取相机工作台焦距
        /// </summary>
        /// <param name="cameraName">相机ID</param>
        /// <returns>焦距</returns>
        public double GetCameraStageFocus(string cameraName)
        {
            if (cameraName == _deviceManager.Camera_Low.Id)
            {
                return _parameterManager.Parameter.VisionSetting.LowItem.CameraFocus;
            }
            else
            {
                return _parameterManager.Parameter.VisionSetting.HighItem.CameraFocus;
            }
        }

        /// <summary>
        /// 获取设定ROI区域
        /// 不使用
        /// </summary>
        /// <param name="cameraName">相机ID</param>
        /// <param name="width">宽</param>
        /// <param name="height">高</param>
        [Obsolete]
        public void GetImageSettingRoi(string cameraName, out int width, out int height)
        {
            width = 0;
            height = 0;
        }

        /// <summary>
        /// 自动聚焦是否保存图片
        /// </summary>
        /// <returns>
        /// true : 保存
        /// <br/>
        /// false: 不保存
        /// </returns>
        public bool IsNeedSaveImageWhenAutoFocus()
        {
            return true;
            //return _parameterManager.Parameter.VisionSetting.AutoFocusSaveImg;
        }
        #endregion

        #region Private Function

        #endregion

        #region Destruct Function

        #endregion

        /// <summary>
        /// 获取边缘识别点位
        /// </summary>
        /// <param name="point_x">x</param>
        /// <param name="point_y">y</param>
        [Obsolete]
        public void GetWaferEdgePatternPoint(out double point_x, out double point_y)
        {
            point_x = 0.0;
            point_y = 0.0;
        }

        /// <summary>
        /// 识别点位置
        /// </summary>
        /// <param name="point_x">x</param>
        /// <param name="point_y">y</param>
        /// <exception cref="NotImplementedException">未实现</exception>
        [Obsolete]
        public void GetWideAnglePatternPoint(out double point_x, out double point_y)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 移动到产品焦距位置
        /// （新UI只有行业平台使用）
        /// </summary>
        /// <param name="cameraName">相机名称</param>
        /// <param name="block">是否等待移动完成</param>
        /// <param name="isInRecipe">是否在配方页面</param>
        public void MoveToCameraFocusPos(string cameraName, bool block = true, bool isInRecipe = false)
        {
            MoveToCameraFocusPos(cameraName, FocusType.Normal, isInRecipe, block);
        }

        /// <summary>
        /// 运行过程中厚度补偿值
        /// </summary>
        private double _autoFocusThicknessOffset = 0;

        /// <summary>
        /// 设定全自动过程中自动聚焦后测量出的补偿值
        /// </summary>
        /// <param name="offset">全自动对焦识别补偿</param>
        public void SetAutoFocusThicknessOffset(double offset)
        {
            _autoFocusThicknessOffset = offset;
        }

        /// <summary>
        /// 移动到相机产品焦距位置
        /// </summary>
        /// <param name="cameraName">相机名称</param>
        /// <param name="sharpen">是否磨刀</param>
        /// <param name="inRecipe">是否在配方页面</param>
        /// <param name="block">是否等待完成</param>
        public void MoveToCameraFocusPos(string cameraName, FocusType focusType, bool inRecipe, bool block, bool isWriteLastFocusPositionY = false)
        {

            var focus = GetCameraFocusPos(cameraName, focusType, inRecipe);
            if (Math.Abs(_deviceManager.AxisMotion.GetAxisCurrentPos(_deviceManager.GetAxisByName(AxisName.Axis_Z_1)) - focus) > 0.001)
            {
                _deviceManager.AxisMotion.SafeAbsoluteMove(_deviceManager.GetAxisByName(AxisName.Axis_Z_1), focus, block);
                if (isWriteLastFocusPositionY)
                {
                    IoC.Get<AutoFocusTiming>().SetLastFocusPositionY(focus);
                }
            }
        }


        public double GetCameraFocusPos(string cameraName, FocusType focusType, bool inRecipe)
        {
            double totalThickness = 0;
            if (focusType == FocusType.Normal)
            {
                RecipeInfoItem recipeInfo = null;
                if (inRecipe)
                {
                    recipeInfo = _parameterManager.GetOpenRecipeItem<RecipeInfoItem>();
                }
                else
                {
                    //取当前应用配方厚度
                    if (_parameterManager.Parameter.RecipeInfoItem == null)
                    {
                        throw new Exception("当前Recipe为空");
                    }

                    recipeInfo = _parameterManager.Parameter.RecipeInfoItem;
                }

                totalThickness = recipeInfo.TapeThickness + recipeInfo.WorkThickness;
            }
            else if (focusType == FocusType.BaseLine)
            {
                var param = (BaselineCalibrationParameterItem)_parameterManager.Parameter.BaselineCalibrationParameter.BaseLineItem;
                totalThickness = param.TapeThickness + param.Thickness;
            }
            else if (focusType == FocusType.SheetBaseLine)
            {
                var param = (SheetBaseLineCalibParameterItem)_parameterManager.Parameter.BaselineCalibrationParameter.SheetBaseLineItem;
                totalThickness = param.TapeThickness;// + param.Thickness;
            }
            else if (focusType == FocusType.AutoSharpen)
            {
                totalThickness = 1;
            }
            else if (focusType == FocusType.Sharpen)
            {
                var selectedId = _parameterManager.Parameter.BladeSharpenParameter.Item.SelectedID;
                var param = _parameterManager.Parameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == selectedId);

                if (string.IsNullOrEmpty(selectedId) || param == null)
                {
                    throw new Exception("没有创建有效磨刀参数，或未选中有效磨刀参数！");
                }

                totalThickness = param.SharpenThickness + param.CoatThickness;
            }

            //设定Z速度
            _deviceManager.AxisMotion.SetSpeed(_deviceManager.GetAxisByName(AxisName.Axis_Z_1), 10);
            double focus = 0;
            var alignInfoRecipe = _parameterManager.GetOpenRecipeItem<AlignInfoRecipe>();
            if (cameraName == _deviceManager.Camera_Low.Id)
            {
                if (!_deviceManager.PLCControler.IsStageVacuumOn())
                {
                    focus = _parameterManager.Parameter.VisionSetting.LowItem.CameraFocus;
                }
                else
                {
                    if (focusType == FocusType.Normal)
                    {
                        focus = _parameterManager.Parameter.VisionSetting.LowItem.CameraFocus - totalThickness - _autoFocusThicknessOffset + alignInfoRecipe.AFInitialPosOffset;
                    }
                    else if (focusType == FocusType.AutoSharpen)
                    {
                        focus = _parameterManager.Parameter.VisionSetting.LowItem.CameraFocus - totalThickness - _autoFocusThicknessOffset + ParameterManager.Instance.Parameter.BladeSetupParameter.Z1SetupInformation.CTToSubZDistance;
                    }
                    else
                    {
                        focus = _parameterManager.Parameter.VisionSetting.LowItem.CameraFocus - totalThickness - _autoFocusThicknessOffset;
                    }
                }
            }
            else
            {
                if (!_deviceManager.PLCControler.IsStageVacuumOn())
                {
                    focus = _parameterManager.Parameter.VisionSetting.HighItem.CameraFocus;
                }
                else
                {
                    if (focusType == FocusType.Normal)
                    {
                        focus = _parameterManager.Parameter.VisionSetting.HighItem.CameraFocus - totalThickness - _autoFocusThicknessOffset + alignInfoRecipe.AFInitialPosOffset;
                    }
                    else if (focusType == FocusType.AutoSharpen)
                    {
                        focus = _parameterManager.Parameter.VisionSetting.HighItem.CameraFocus - totalThickness - _autoFocusThicknessOffset + ParameterManager.Instance.Parameter.BladeSetupParameter.Z1SetupInformation.CTToSubZDistance;
                    }
                    else
                    {
                        focus = _parameterManager.Parameter.VisionSetting.HighItem.CameraFocus - totalThickness - _autoFocusThicknessOffset;
                    }
                }
            }
            return focus;
        }


        /// <summary>
        /// 移动到旋转中心位置
        /// </summary>
        /// <param name="camID">相机ID</param>
        /// <param name="block">是否阻塞</param>
        public void MoveToStageCenter(string camID, bool block = true)
        {
            HardwareDevice sourceDevice = SDCManager.Instance.DeviceManager.GroupService.Devices.Find(w => w.Camera.Id == camID);

            IAxis axisX = sourceDevice.AxisX;
            IAxis axisY = sourceDevice.AxisY;
            IAxis axisZ = sourceDevice.AxisZ;

            if (axisX.State.Moving)
                return;

            if (axisY.State.Moving)
                return;

            if (axisZ.State.Moving)
                return;

            Point centerPoint_Real = Algorithm.Instance.GetPlateRotateCenterRealPos();
            Point centerPoint_Ruler = Algorithm.Instance.GetRulerByReal(camID, centerPoint_Real);
            Point centerPoint_Ruler_Move = centerPoint_Ruler;

            //if (camID != DeviceManager.Instance.Camera_Hight.Id)
            //{
            //    centerPoint_Ruler_Move = Algorithm.Instance.ConvertCamPoint(DeviceManager.Instance.Camera_Hight.Id, camID, centerPoint_Ruler, false);
            //}
            //else
            //{
            //    centerPoint_Ruler_Move = centerPoint_Ruler;
            //}

            if (Math.Abs(axisX.State.ActualPos - centerPoint_Ruler_Move.X) > 0.005)
            {
                SemiFrameManager.Instance.SafeMotorMotion.SafeAbsoluteMove(axisX, centerPoint_Ruler_Move.X, false);
            }

            if (Math.Abs(axisY.State.ActualPos - centerPoint_Ruler_Move.Y) > 0.005)
            {
                SemiFrameManager.Instance.SafeMotorMotion.SafeAbsoluteMove(axisY, centerPoint_Ruler_Move.Y, false);
            }

            SemiFrameManager.Instance.SafeMotorMotion.SafeMoveToCameraFocus(camID, FocusType.Normal, false, false);

            if (block)
            {
                if (Math.Abs(axisX.State.ActualPos - centerPoint_Ruler_Move.X) > 0.005)
                {
                    axisX.WaitPosition(2 * 1000);
                }

                if (Math.Abs(axisY.State.ActualPos - centerPoint_Ruler_Move.Y) > 0.005)
                {
                    axisY.WaitPosition(2 * 1000);
                }

                axisZ.WaitPosition(2 * 1000);
            }
        }

    }
}

   
