using Maxwell.SemiFramework.Data;
using Maxwell.SemiFramework.Data.Interfaces;
using Maxwell.SemiFramework.Data.Parameters;
using Maxwell.SemiFramework.Data.Recipes;
using Maxwell.SemiFramework.Data.SemiTermDef;
using Maxwell.SemiFramework.Models.Helper;
using MaxWellData;
using MwFramework.ATFComponent.Interface;
using MwFramework.Device;
using MwFramework.Device.Model;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.SemiFramework;
using MXSDC2023.BLL.Vision;
using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.SemiFramework
{
    /// <summary>
    /// PLC自动对焦相关标签实现接口
    /// </summary>
    [Export(typeof(ITagData))]
    public class AutoFocusTagDada : ITagData
    {
        /// <summary>
        /// 控制卡硬件对象
        /// </summary>
        public IMotionController Controller { get; set; }

        /// <summary>
        /// 对焦相机对象
        /// </summary>
        public MwCamera Camera { get; set; }

        /// <summary>
        /// Z轴硬件对象
        /// </summary>
        public IAxis AxisZ { get; set; }


        private SemiMotion _semiMotion;

        /// <summary>
        /// 构造函数
        /// </summary>
        public AutoFocusTagDada()
        {
            _semiMotion = IoC.Get<SemiMotion>();

            Camera = DeviceManager.Instance.Camera_Hight.Camera;
            AxisZ = DeviceManager.Instance.GetAxisByName(AxisName.Axis_Z_1);
        }

        /// <summary>
        /// 计算焦距
        /// </summary>
        /// <param name="datas">图片集合</param>
        /// <param name="initPos">初始位置</param>
        /// <returns>焦距</returns>
        public double? CaculateZFitValue(List<CameraData> datas, double initPos)
        {
            double? zFocus = null;

            try
            {
                LogService.LogDebugInfo("CaculateZFitValue prepare start");
                AlignInfoRecipe alignInfoRecipe = ParameterManager.Instance.Parameter.AlignInfoItem;

                IParamConfig paramConfig = SemiFrameParaManager.Instance.ParamConfig;

                AutoFocusConfigItem setting = paramConfig.GetAutoFocusConfig(DeviceManager.Instance.Camera_Hight.Id, alignInfoRecipe.AutoFocusMode, paramConfig.MidPos, paramConfig.IsInRecipe, paramConfig.IsByCurrentPos, paramConfig.TotalThickness);

                bool isAllRange = false;

                double step = setting.FocusCnt * setting.AutoFocusStep / (datas.Count * 1.0);
                LogService.LogDebugInfo("CaculateZFitValue prepare end");
                if (Algorithm.Instance.CalculateFocus(datas, initPos, step / 1000, setting.Sigma,
                    out double focus, out List<double> gradients, out List<double> deviations, this._semiMotion.IsNeedSaveImageWhenAutoFocus(), isAllRange))
                {
                    zFocus = focus;

                    //Todo 临时屏蔽
                    //if (!VisionManager.Instance.IsCameraAxisViewDoAutoFocus) //相机控件自动对焦按钮不需要计算厚度
                    //{
                    //    IoC.Get<IEventAggregator>()?.Publish(new AutoFocus_ResultEvent(focus, gradients, deviations));
                    //}
                }
                else
                {
                    LogService.LogShowString("自动对焦图片处理失败!");
                    zFocus = null;
                }

                return zFocus;
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {
                foreach(var image in datas)
                {
                    image?.Dispose();
                }
            }
        }

        /// <summary>
        /// 等待开始
        /// </summary>
        public void WaitStart()
        {
            DeviceManager.Instance.PLCControler.WaitAutoFocusStart();
        }

        /// <summary>
        /// 写入参数
        /// </summary>
        /// <param name="startPos">起始位置</param>
        /// <param name="fsIntervel">间隔</param>
        /// <param name="cnt">数量</param>
        /// <param name="pulse">脉冲数</param>
        public void WriteData(double startPos, double fsIntervel, int cnt, int pulse)
        {
            DeviceManager.Instance.PLCControler.SetDataWhenAutoFocus(startPos, fsIntervel, cnt, pulse);
        }
    }
}