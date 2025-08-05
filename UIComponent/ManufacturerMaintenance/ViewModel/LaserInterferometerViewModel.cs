using Maxwell.SemiFramework.Data.DirectView;
using MaxwellControl.Language;
using MaxwellControl.Tools;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.Device;
using MwFramework.Device.Model;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.BLL.MotionHelper;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.ManufacturerMaintenance;
using Stylet;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace MXSDC2023.UIComponent.ManufacturerMaintenance.ViewModel
{
    /// <summary>
    /// 激光干涉仪VM
    /// </summary>
    public class LaserInterferometerViewModel : Screen, IPage, IHandle<MotionStatusEvent>
    {
        #region Fields

        private DelegateBase _motionTask;

        private Dispatcher _currentDispatcher;

        private SDCManager _sdcManager;

        private IEventAggregator _eventAggregator;
        #endregion

        #region Porpertys

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; } = "LaserInterferometer";

        /// <summary>
        /// 参数
        /// </summary>
        public SDCParameter SDCParameter { get => SDCManager.Instance.ParamterManager.Parameter; }

        private bool _isStillness = true;

        /// <summary>
        /// 是否空闲
        /// </summary>
        public bool IsStillness
        {
            get => _isStillness;
            set
            {
                _isStillness = value;
                OnPropertyChanged(nameof(IsStillness));
            }
        }

        private ParameterHelper _parameterHelper = new ParameterHelper();

        /// <summary>
        /// 参数辅助
        /// </summary>
        public ParameterHelper ParameterHelper
        {
            get => _parameterHelper;
            set
            {
                _parameterHelper = value;
                OnPropertyChanged(nameof(ParameterHelper));
            }
        }

        private LaserInterferometerSetting _laserInterferometer;

        /// <summary>
        /// 激光干涉仪参数
        /// </summary>
        public LaserInterferometerSetting LaserInterferometer
        {
            get
            {
                return _laserInterferometer;
            }

            set
            {
                _laserInterferometer = value;
                OnPropertyChanged(nameof(LaserInterferometer));
            }
        }

        private AxisMoveParamItem _axisMoveParam;

        /// <summary>
        /// 轴移动参数
        /// </summary>
        public AxisMoveParamItem AxisMoveParam
        {
            get => _axisMoveParam;
            set
            {
                _axisMoveParam = value;
                OnPropertyChanged(nameof(AxisMoveParam));
            }
        }
        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public LaserInterferometerViewModel(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;

            _sdcManager = SDCManager.Instance;
            _motionTask = (DelegateBase)TaskManager.Instance.GetIntance(typeof(LaserInterfermeterMeasureMotion));
        }
        #endregion

        #region Public Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            try
            {
                var laserInterferometer = new LaserInterferometerSetting();
                laserInterferometer.DeepClone(SDCParameter.LaserInterferometer);

                LaserInterferometer = laserInterferometer;

                //LaserInterferometer = SDCParameter.LaserInterferometer.Copy() as LaserInterferometerSetting;
                AxisName selectedName = _laserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem.EAxisNames;
                var item = LaserInterferometer.AxisTestItemCollectionItem.AxisTestItemList.ToList().Find(w => w.EAxisNames == selectedName);
                if (item != null)
                {
                    LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem = item;
                }
                else
                {
                    LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem = LaserInterferometer.AxisTestItemCollectionItem.AxisTestItemList[0];
                }
                GetAxisMoveParam();

                ParameterHelper.RaiseValueAccept();

                RouterHelper.FootVM.NoShowToolBox();

                _eventAggregator.Subscribe(this);

                base.OnViewLoaded();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        public void ViewUnloaded()
        {
            _eventAggregator.Unsubscribe(this);
        }

        /// <summary>
        /// 轴选择变更
        /// </summary>
        public void AxisSelectedChanged()
        {
            GetAxisMoveParam();
        }

        /// <summary>
        /// 开始
        /// </summary>
        public async void BtnStart()
        {
            try
            {
                if (!IsStillness)
                {
                    LogService.LogShowString("程序运行中，请勿重复启动！");
                    return;
                }
                IsStillness = false;
                if (LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem == null)
                {
                    LogService.LogShowString("未选中轴");
                    return;
                }

                if (LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem.StartPosition
                    == LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem.EndPosition ||
                    LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem.StartPosition + LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem.StartOffset
                    == LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem.EndPosition + LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem.EndOffset)
                {
                    LogService.LogShowString("起始点等于结束点，不做操作");
                    return;
                }
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(true));
                LaserInterferometerMeasureMotionState state = new LaserInterferometerMeasureMotionState();
                state.SelectedAxisTestItem = LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem;

                await TaskManager.Instance.AsyncStart(_motionTask, state);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                IsStillness = true;
                IoC.Get<IEventAggregator>().Publish(new ForbidDirectViewEventArgs(false));
            }
        }

        /// <summary>
        /// 停止
        /// </summary>
        public void BtnStop()
        {
            try
            {
                _motionTask.Cancel();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 保存参数
        /// </summary>
        public void BtnWrite()
        {
            try
            {
                _sdcManager.ParamterManager.Parameter.LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem.UpdatePartParameter(LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem);

                //LaserInterferometer.AxisTestItemCollectionItem.AxisTestItemList = new ObservableCollection<AxisTestItem>(this.SDCParameter.LaserInterferometer.AxisTestItemCollectionItem.AxisTestItemList.Select(r => r.Clone() as AxisTestItem));
                LaserInterferometer.Write();

                _sdcManager.ParamterManager.Parameter.UpdateParameter(LaserInterferometer);
                //_sdcManager.

                LogService.LogInfoProcess("DMW,激光干涉仪,OK");

                ParameterHelper.RaiseValueAccept();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }

        /// <summary>
        /// 执行状态结束回调
        /// </summary>
        /// <param name="message">参数</param>
        public void Handle(MotionStatusEvent message)
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                IsStillness = !message.IsStart;
            });
        }

        #region 页面跳转

        /// <summary>
        /// 返回
        /// </summary>
        public void Goback()
        {
            RouterHelper.Jump(RouterHelper.MFRMaintHome);
        }

        #endregion

        #endregion

        #region Private Function

        /// <summary>
        /// 获取轴移动参数
        /// </summary>
        private void GetAxisMoveParam()
        {
            MotionMoveParameter parameter = (IoC.Get<IParameterManager>() as IParamList).GetParameter<MotionMoveParameter>();
            IAxis axis = _sdcManager.DeviceManager.GetAxisByName(LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem.EAxisNames);
            AxisMoveParam = axis?.GetAxisMoveParamItem(parameter);
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
