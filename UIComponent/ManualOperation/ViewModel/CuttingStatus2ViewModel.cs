using MaxwellControl.Language;
using MaxWellData;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Procedure;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Models.PublishEvent;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.UIComponent.ManualOperation.ViewModel
{
    public class CuttingStatus2ViewModel : Screen, IPage, IHandle<RefreshBladeHeightEventArgs>, IHandle<WaferCutTimeEventArgs>
    {
        /// <summary>
        /// 构造器
        /// </summary>
        /// <param name="eventAggregator">事件聚合器</param>
        public CuttingStatus2ViewModel(IEventAggregator eventAggregator)
        {
            _sdcManager = SDCManager.Instance;
            _processTempData = IoC.Get<ProcessTempData>();
            _eventAggregator = eventAggregator;
            
            SpindleControler = _sdcManager.DeviceManager.SpindleControler;

            _eventAggregator.Unsubscribe(this);
            _eventAggregator.Subscribe(this);
        }

        #region Private Fields

        private CuttingStatus2ViewModelParameter parameter = new CuttingStatus2ViewModelParameter();

        private SDCManager _sdcManager;

        /// <summary>
        /// 流程临时数据
        /// </summary>
        private ProcessTempData _processTempData = null;

        /// <summary>
        /// 事件聚合器
        /// </summary>
        private IEventAggregator _eventAggregator;
        #endregion

        #region Public Properties

        /// <summary>
        /// 界面名称
        /// </summary>
        public string Name { get; set; } = "CuttingStatus2";

        /// <summary>
        /// UI参数
        /// </summary>
        public CuttingStatus2ViewModelParameter Parameter
        {
            get => parameter;
            set { parameter = value; }
        }

        /// <summary>
        /// 主轴控制状态对象
        /// </summary>
        public SpindleControler SpindleControler { get; private set; }
        #endregion

        #region Private Methods

        private void Register()
        {
            _sdcManager.ProcessEnter.ProcessStateChanged -= ProcessStateChanged;
            _sdcManager.ProcessEnter.ProcessStateChanged += ProcessStateChanged;
        }

        private void Disregister()
        {
            _sdcManager.ProcessEnter.ProcessStateChanged -= ProcessStateChanged;
        }

        /// <summary>
        /// 流程节点通知
        /// </summary>
        private void ProcessStateChanged(ProcedureState newState, ProcedureState oldState)
        {
            if (newState == ProcedureState.Finished)
            {
                if (_processTempData.OperationType == Models.EnumType.ProcessOpType.SingleCut)
                {
                    RouterHelper.Jump(RouterHelper.AutoCut);
                }
                else
                {
                    RouterHelper.Jump(RouterHelper.SemiAutoCut);
                }
            }
        }

        private void SpindleZ1Controler_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ActPos")
            {
               Parameter.Z1Spindle = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[5].ActPos;
            }
        }

        private void SpindleZ2Controler_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ActPos")
            {
                Parameter.Z2Spindle = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[6].ActPos;
            }
        }

        private void XSpeedControler_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ActVel")
            {
                Parameter.XSpeed = OrmonDataManager.SDC_AXIS_STATUS.SDC_AXIS_STATUS_Struct_Block.ListOfAxisStatusStruct[8].ActVel;
            }
        }
        #endregion

        #region Public Methods

        /// <summary>
        /// 界面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            Parameter.Z1Spindle = _processTempData.SpindleRevZ1;
            Parameter.Z2Spindle = _processTempData.SpindleRevZ2;
            Parameter.XSpeed = _processTempData.CutSpeedValue;
            Parameter.CutStartTime = _processTempData.CutStartTime.ToString("HH:mm:ss");
            Parameter.CutEndTime = _processTempData.CutEndTime.ToString("HH:mm:ss");
            //if (_sdcManager.CutHelper.CutLineCount > 0)
            //{
            //    Parameter.CutProcedure = Math.Round(((_sdcManager.CutHelper.Z1CutLineCount + _sdcManager.CutHelper.Z2CutLineCount) / Convert.ToDouble(_sdcManager.CutHelper.CutLineCount)) * 100, 2);
            //}

            Register();

            RouterHelper.FootVM.NoShowToolBox();

            base.OnViewLoaded();
        }

        /// <summary>
        /// 界面注册
        /// </summary>
        public void ViewUnload()
        {
            Disregister();
        }

        /// <summary>
        /// 更新切割进度
        /// </summary>
        /// <param name="message">刀高显示刷新事件</param>
        public void Handle(RefreshBladeHeightEventArgs message)
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                if (message.CutCount > 0)
                {
                    var chIndex = _sdcManager.CutHelper.CutPosData.CutOrderChList.IndexOf(_processTempData.CurrentChannel);
                    var scale = 1 / (double)_sdcManager.CutHelper.CutPosData.CutOrderChList.Count();
                    var rate = scale * (chIndex + (message.Z1Index + message.Z2Index) / Convert.ToDouble(message.CutCount));
                    Parameter.CutProcedure = Math.Round(rate * 100, 2);
                }
            });
        }

        /// <summary>
        /// 更新切割时间
        /// </summary>
        /// <param name="message">切割时间数据</param>
        public void Handle(WaferCutTimeEventArgs message)
        {
            Parameter.CutStartTime = message.CutStartTime.ToString("HH:mm:ss");
            Parameter.CutEndTime = message.CutEndTime.ToString("HH:mm:ss");
        }

        /// <summary>
        /// 返回
        /// </summary>
        public void GoBack()
        {
            RouterHelper.Jump(RouterHelper.CutStatus);
        }

        #endregion

        #region

        ~CuttingStatus2ViewModel()
        {
            _eventAggregator.Unsubscribe(this);
        }

        #endregion
    }

    /// <summary>
    /// 切割参数界面2参数
    /// </summary>
    public class CuttingStatus2ViewModelParameter : PropertyChangedBase
    {
        private string cutStartTime = "00:00:00";

        /// <summary>
        /// 切割开始时间
        /// </summary>
        public string CutStartTime
        {
            get { return cutStartTime; }
            set { cutStartTime = value; NotifyOfPropertyChange(nameof(CutStartTime)); }
        }

        private string cutEndTime = "00:00:00";

        /// <summary>
        /// 切割结束时间
        /// </summary>
        public string CutEndTime
        {
            get { return cutEndTime; }
            set { cutEndTime = value; NotifyOfPropertyChange(nameof(CutEndTime)); }
        }

        private double z1Spindle = 0;

        /// <summary>
        /// Z1主轴转速
        /// </summary>
        public double Z1Spindle
        {
            get { return z1Spindle; }
            set { z1Spindle = value; NotifyOfPropertyChange(nameof(Z1Spindle)); }
        }

        private double z2Spindle = 0;

        /// <summary>
        /// Z1主轴转速
        /// </summary>
        public double Z2Spindle
        {
            get { return z2Spindle; }
            set { z2Spindle = value; NotifyOfPropertyChange(nameof(Z2Spindle)); }
        }

        private double xSpeed = 0;

        /// <summary>
        /// Z1主轴转速
        /// </summary>
        public double XSpeed
        {
            get { return xSpeed; }
            set { xSpeed = value; NotifyOfPropertyChange(nameof(XSpeed)); }
        }

        private double cutProcedure = 0;

        /// <summary>
        /// 切割进度
        /// </summary>
        public double CutProcedure
        {
            get { return cutProcedure; }
            set { cutProcedure = value; NotifyOfPropertyChange(nameof(CutProcedure)); }
        }
    }
}
