using MXSDC2023.Common;
using MXSDC2023.UIComponent.ManualOperation.ViewModel;
using Stylet;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.WarmUp
{
    /// <summary>
    /// 暖机流程动作
    /// </summary>
    [Export(typeof(WarmUpAction))]
    public class WarmUpAction
    {
        /// <summary>
        /// 暖机界面
        /// </summary>
        [Inject]
        public WarmUpViewModel WarmUpViewModel { get; set; }

        /// <summary>
        /// 窗口管理
        /// </summary>
        private IWindowManager _windowManager;

        /// <summary>
        /// Initialize Function
        /// </summary>
        /// <param name="windowManager">窗口管理</param>
        public WarmUpAction(IWindowManager windowManager)
        {
            _windowManager = windowManager;
        }

        /// <summary>
        /// 流程执行
        /// </summary>
        public void Do()
        {
            //判断暖机开关是否启用
            if (!SDCManager.Instance.ParamterManager.Parameter.FunctionSelectParameter.Item.WarmUpIsWork)
            {
                return;
            }

            //获取暖机时间
            double waterStopSomeTime = GetCheckTimeSpan(SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.WaterStopSomeTime);
            double axisStopSomeTime = GetCheckTimeSpan(SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.AxisStopSomeTime);
            double waterStopTime = GetCheckTimeSpan(SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.WaterStopTime);
            double axisStopTime = GetCheckTimeSpan(SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.AxisStopTime);

            /*是否需要暖机信号*/
            bool needWarm = false;

            if(SDCManager.Instance.ProcessEnter.State == Models.EnumType.ProcessState.Stop)
            {
                needWarm = true;
            }
            else
            {
                /*停止时间与停止间隔时间采用设置值最小的用以判断*/
                var checkCutWaterStop_TimeSpan = Math.Min(waterStopTime, waterStopSomeTime);
                var checkAxisStop_TimeSpan = Math.Min(axisStopTime, axisStopSomeTime);

                /*1.double存在丢精度问题  2.设置时间为0则不参与判断 3.判断时应判断当前主轴切割水是否处于打开状态*/
                if (Math.Abs(checkCutWaterStop_TimeSpan - double.MaxValue) > 0.1)
                {
                    /*点击启动,开始切割,继续的时候进行判断停止时间是否超出设定时间*/
                    if (SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.StopTime_Water != default &&
                        (DateTime.Now - SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.StopTime_Water).TotalMinutes > checkCutWaterStop_TimeSpan
                        && !SDCManager.Instance.DeviceManager.PLCControler.IsCutWaterOn)
                    {
                        needWarm = true;
                        LogService.LogDebugInfo($"切割水停止时刻:{SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.StopTime_Water.ToString("yyyy/MM/dd-HH:mm:ss")}," +
                            $"现在时刻:{DateTime.Now.ToString("yyyy/MM/dd-HH:mm:ss")},暖机检测设定:{checkCutWaterStop_TimeSpan}分钟,条件满足!");
                    }
                }

                /*1.double存在丢精度问题  2.设置时间为0则不参与判断*/
                if (Math.Abs(checkAxisStop_TimeSpan - double.MaxValue) > 0.1)
                {
                    /*点击启动,开始切割,继续的时候进行判断停止时间是否超出设定时间*/
                    if (SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.StopTime_Axis != default &&
                        (DateTime.Now - SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.StopTime_Axis).TotalMinutes > checkAxisStop_TimeSpan
                        && !SDCManager.Instance.DeviceManager.SpindleControler.IsSpindleZ1Moving && !SDCManager.Instance.DeviceManager.SpindleControler.IsSpindleZ2Moving)
                    {
                        needWarm = true;
                        LogService.LogDebugInfo($"主轴停止时刻:{SDCManager.Instance.ParamterManager.Parameter.WarmParameter.Item.StopTime_Axis.ToString("yyyy/MM/dd-HH:mm:ss")}," +
                           $"现在时刻:{DateTime.Now.ToString("yyyy/MM/dd-HH:mm:ss")},暖机检测设定:{checkAxisStop_TimeSpan}分钟,条件满足!");
                    }
                }

            }


            /*因为启动,继续和开始切割都是在流程中,无需其他判断*/
            if (needWarm)
            {
                //将当前操作委托至主线程操作
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    var g_ = _windowManager.ShowDialog(WarmUpViewModel);
                });
            }
        }

        /// <summary>
        /// 获取暖机判断的时间间隔
        /// </summary>
        /// <returns>暖机时间间隔</returns>
        private double GetCheckTimeSpan(double timeSpan)
        {
            var value = timeSpan == 0 ? double.MaxValue : timeSpan;
            return value;
        }
    }
}
