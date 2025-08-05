using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Parameters;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper.Interfaces;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.SemiFramework
{
    /// <summary>
    /// 行业平台参数获取类
    /// </summary>
    [Export(typeof(IParamConfig))]
    public class ParamConfig : IParamConfig
    {
        public double MidPos { get; private set; }

        public FocusType IsInRecipe { get; private set; }

        public bool IsByCurrentPos { get; private set; }

        public double TotalThickness { get; private set; }

        /// <summary>
        /// 获取自动对焦参数配置
        /// </summary>
        /// <param name="cameraId">相机ID</param>
        /// <param name="autoFocusMode">自动对焦模式</param>
        /// <param name="midPos">Short对焦模式下设置位置</param>
        /// <param name="isInRecipe">是否在配方中</param>
        /// <param name="isByCurrentPos">是否需要根据当前位置进行对焦（不依赖配方参数）</param>
        /// <param name="totalThickness">产品总厚度</param>
        /// <param name="focusInitialOffset">自动对焦初始位置偏差</param>
        /// <returns>自动对焦参数</returns>
        public AutoFocusConfigItem GetAutoFocusConfig(string cameraId, EAutoFocusMode autoFocusMode, double midPos = 0, FocusType focusType = FocusType.Normal,
            bool isByCurrentPos = false, double totalThickness = double.NaN, double focusInitialOffset = 0)
        {
            MidPos = midPos;
            IsInRecipe = focusType;
            IsByCurrentPos = isByCurrentPos;
            TotalThickness = totalThickness;

            CameraFocusItem cameraFocusItem = null;

            if (cameraId == DeviceManager.Instance.Camera_Low.Id)
            {
                cameraFocusItem = ParameterManager.Instance.Parameter.VisionSetting.LowItem;
            }
            else if (cameraId == DeviceManager.Instance.Camera_Hight.Id)
            {
                cameraFocusItem = ParameterManager.Instance.Parameter.VisionSetting.HighItem;
            }

            int focusCount = cameraFocusItem.FocusCount;
            double autoFocusStep = cameraFocusItem.AutoFocusStep;
            double initialPos = cameraFocusItem.CameraFocus;

            //在当前位置附近开始自动对焦
            if (autoFocusMode == EAutoFocusMode.SHORT)
            {
                double axisZPos = midPos;
                initialPos = axisZPos - cameraFocusItem.FocusCount / 2 * (cameraFocusItem.AutoFocusStep / 1000);
            }
            else if (autoFocusMode == EAutoFocusMode.WORK)
            {
                //获取加工物厚度
                RecipeInfoItem recipeInfoItem = ParameterManager.Instance.Parameter.RecipeInfoItem;
                double productThickness = 0;
                if (focusType == FocusType.Sharpen)
                {
                    var selectedId = ParameterManager.Instance.Parameter.BladeSharpenParameter.Item.SelectedID;
                    var param = ParameterManager.Instance.Parameter.BladeSharpenParameter.Item.Items.FirstOrDefault(s => s.ID == selectedId);

                    if (string.IsNullOrEmpty(selectedId) || param == null)
                    {
                        throw new Exception("没有创建有效磨刀参数，或未选中有效磨刀参数！");
                    }

                    productThickness = param.SharpenThickness + param.CoatThickness;
                }
                else if (focusType == FocusType.BaseLine)
                {
                    var param = (BaselineCalibrationParameterItem)ParameterManager.Instance.Parameter.BaselineCalibrationParameter.BaseLineItem;
                    productThickness = param.TapeThickness + param.Thickness;
                }
                else if (focusType == FocusType.SheetBaseLine)
                {
                    var param = (SheetBaseLineCalibParameterItem)ParameterManager.Instance.Parameter.BaselineCalibrationParameter.SheetBaseLineItem;
                    productThickness = param.TapeThickness;// + param.Thickness;
                }
                else if (focusType == FocusType.Normal)
                {
                    var paramList = IoC.Get<IParameterManager>() as IParamList;
                    recipeInfoItem = paramList.GetRecipeOpenParameter<RecipeInfoItem>()?.Parameter as RecipeInfoItem;
                    productThickness = recipeInfoItem.WorkThickness + recipeInfoItem.TapeThickness;
                }
                else if (focusType == FocusType.AutoSharpen)
                {
                    //磨刀板默认1mm
                    productThickness = 1;
                }

                //double productThickness = recipeInfoItem.WorkThickness + recipeInfoItem.TapeThickness;

                //if (!double.IsNaN(totalThickness))
                //{
                //    productThickness = totalThickness;
                //}

                double highCameraFocus = cameraFocusItem.CameraFocus - productThickness;
                if (focusType == FocusType.AutoSharpen)
                {
                    highCameraFocus += ParameterManager.Instance.Parameter.BladeSetupParameter.Z1SetupInformation.CTToSubZDistance;
                }
                if (!IsWorkTableHasWafer())
                {
                    highCameraFocus = cameraFocusItem.CameraFocus;
                }

                initialPos = highCameraFocus - ((int)(cameraFocusItem.FocusCount / 2)) * (cameraFocusItem.AutoFocusStep / 1000);
            }

            if (isByCurrentPos)
            {
                double axisZPos = midPos;
                initialPos = axisZPos - cameraFocusItem.FocusCount / 2 * (cameraFocusItem.AutoFocusStep / 1000);
            }
            
            if(focusType == FocusType.Normal)
            {
                var paramList = IoC.Get<IParameterManager>() as IParamList;
                AlignInfoRecipe alignInfoRecipe = paramList.GetRecipeParameter<AlignInfoRecipe>().Clone() as AlignInfoRecipe;
                initialPos += alignInfoRecipe.AFInitialPosOffset;
            }
            //initialPos += focusInitialOffset;

            double initialSpeed = cameraFocusItem.InitialSpeed;
            double samplingSpeed = cameraFocusItem.SamplingSpeed;
            double retSpeed = cameraFocusItem.RetSpeed;
            double sigma = cameraFocusItem.Sigma;

            return new AutoFocusConfigItem(autoFocusStep, initialPos, initialSpeed, focusCount, samplingSpeed, retSpeed, sigma, EAutoFocusMethod.ByPLC);
        }

        /// <summary>
        /// 获取相机设置ROI区域
        /// </summary>
        /// <param name="cameraName">相机名</param>
        /// <param name="width">ROI宽度</param>
        /// <param name="height">ROI高度</param>
        /// <returns>获取结果</returns>
        public bool GetImageSettingROI(string cameraName, out int width, out int height)
        {
            width = 1280;
            height = 1024;

            if (cameraName == DeviceManager.Instance.Camera_Low.Id)
            {
                width = DeviceManager.Instance.Camera_Low.Camera.PO.PixWidth;
                height = DeviceManager.Instance.Camera_Low.Camera.PO.PixHeight;
            }
            else if (cameraName == DeviceManager.Instance.Camera_Hight.Id)
            {
                width = DeviceManager.Instance.Camera_Hight.Camera.PO.PixWidth;
                height = DeviceManager.Instance.Camera_Hight.Camera.PO.PixHeight;
            }

            return true;
        }

        /// <summary>
        /// 视觉控件是否需要显示Y方向线
        /// </summary>
        /// <returns>是否显示</returns>
        public bool GetVisionControlIsNeedShowYLine()
        {
            return SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item.IsShowYLine;
        }

        /// <summary>
        /// 判断当前加工台盘上是否有晶圆
        /// </summary>
        /// <returns>true:加工台盘上有晶圆 false:加工台盘上无晶圆</returns>
        private bool IsWorkTableHasWafer()
        {
            return SDCManager.Instance.DeviceManager.PLCControler.IsStageVacuumOn();
        }


        public bool GetParallelLineWidth(out string carmeraId, out double baseLineWidth, out double cutLineWidth)
        {
            var parameter = SDCManager.Instance.ParamterManager.Parameter.ParallelLineInfoParameter;
            baseLineWidth = parameter.BaseLineWidth;
            cutLineWidth = parameter.CutLineWidth;
            carmeraId = parameter.CameraId;
            return baseLineWidth != 0 && cutLineWidth != 0;
        }

        public bool GetIsShowDoubleCutline()
        {
            return SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item.IsShowCutLine;
        }


        public void WriteParallelLineWidth(string carmeraId, double baseLineWidth, double cutLineWidth)
        {
            try
            {
                var parameter = SDCManager.Instance.ParamterManager.Parameter.ParallelLineInfoParameter;
                parameter.CameraId = carmeraId;
                parameter.BaseLineWidth = baseLineWidth;
                parameter.CutLineWidth = cutLineWidth;
                parameter.Write();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }
    }
}
