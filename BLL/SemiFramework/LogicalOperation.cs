using Maxwell.SemiFramework.Models.Helper.Interfaces;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.SemiFramework
{
    /// <summary>
    /// 行业平台需要项目实现的逻辑运算
    /// </summary>
    [Export(typeof(ILogicalOperation))]
    public class LogicalOperation : ILogicalOperation
    {
        /// <summary>
        /// 计算产品厚度
        /// </summary>
        /// <param name="cameraId">相机名称</param>
        /// <param name="focus">产品焦距位置</param>
        /// <param name="thickness">厚度值</param>
        /// /// <param name="pieceThicknessThreshold">工件厚度阈值</param>
        public void CalculateWaferThickness(string cameraId, double focus, out double thickness, out double pieceThicknessThreshold)
        {
            if (cameraId == DeviceManager.Instance.Camera_Low.Id)
            {
                thickness = ParameterManager.Instance.Parameter.VisionSetting.LowItem.CameraFocus - focus;
            }
            else
            {
                thickness = ParameterManager.Instance.Parameter.VisionSetting.HighItem.CameraFocus - focus;
            }

            pieceThicknessThreshold = ParameterManager.Instance.Parameter.UserDefine.Item.ThicknessLimit;


        }


        //public void CalculateParamThickness(out double parameterTotalthickness)
        //{
        //    if (RouterHelper.pa)
        //    {
        //        parameterTotalthickness = ParameterManager.Instance.Parameter.WaferInfoItem.TotalThickness;
        //    }
        //    else
        //    {
        //        var index = ParameterManager.Instance.Parameter.BladeSharpenParameter;
        //        parameterTotalthickness = ParameterManager.Instance.Parameter.BladeSharpenParameter.Item[];
        //    }
        //}
    }
}
