using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MXSDC2023.BLL;
using MXSDC2023.BLL.Process.Events;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using Stylet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MXSDC2023.UIComponent.AutoOperation.ViewModel
{
    /// <summary>
    /// 全自动状态监控界面
    /// </summary>
    public class FullAutoStatusViewModel : Screen, IPage, IHandle<RefreshBladeHeightEventArgs>
    {
        #region Fields

        private BladeInfoParameterItem _bladeInfoParam;
        private RecipeInfoItem _recipeInfoItem;
        private double _z1ToWaferDistance;
        private double _z2ToWaferDistance;
        private double _z1BladeHeight;
        private double _z2BladeHeight;
        private double _feedSpeed;
        private int _processedWaferCount;
        private ProcessTempData _processTempData;
        private RuntimeSettingItem _runtimeSettingItem;

        #endregion

        #region Porpertys

        /// <summary>
        /// 全自动状态
        /// </summary>
        public string Name { get; set; } = "FullAutoStatusView";

        /// <summary>
        /// 主轴相关状态监控
        /// </summary>
        public SpindleControler SpindleControler { get; set; }

        /// <summary>
        /// 刀片信息
        /// </summary>
        public BladeInfoParameterItem BladeInfoParam
        {
            get => this._bladeInfoParam;
            set
            {
                this._bladeInfoParam = value;
                OnPropertyChanged(nameof(BladeInfoParam));
            }
        }

        public RecipeInfoItem RecipeInfoItem
        {
            get => this._recipeInfoItem;
            set
            {
                this._recipeInfoItem = value;
                OnPropertyChanged(nameof(RecipeInfoItem));
            }
        }

        /// <summary>
        /// Z1与加工物的距离
        /// </summary>
        public double Z1ToWaferDistance
        {
            get => this._z1ToWaferDistance;
            set
            {
                this._z1ToWaferDistance = value;
                OnPropertyChanged(nameof(Z1ToWaferDistance));
            }
        }

        /// <summary>
        /// Z2与加工物的距离
        /// </summary>
        public double Z2ToWaferDistance
        {
            get => this._z2ToWaferDistance;
            set
            {
                this._z2ToWaferDistance = value;
                OnPropertyChanged(nameof(Z2ToWaferDistance));
            }
        }

        /// <summary>
        /// Z1刀高
        /// </summary>
        public double Z1BladeHeight
        {
            get => this._z1BladeHeight;
            set
            {
                if (this._z1BladeHeight != value)
                {
                    this._z1BladeHeight = value;
                    OnPropertyChanged(nameof(Z1BladeHeight));
                }
            }
        }

        /// <summary>
        /// Z2刀高
        /// </summary>
        public double Z2BladeHeight
        {
            get => this._z2BladeHeight;
            set
            {
                if (this._z2BladeHeight != value)
                {
                    this._z2BladeHeight = value;
                    OnPropertyChanged(nameof(Z2BladeHeight));
                }
            }
        }

        /// <summary>
        /// 进刀速度
        /// </summary>
        public double FeedSpeed
        {
            get { return _feedSpeed; }
            set
            {
                if (_feedSpeed != value)
                {
                    _feedSpeed = value;
                    OnPropertyChanged(nameof(FeedSpeed));
                }
            }
        }



        /// <summary>
        /// 已加工晶圆数
        /// </summary>
        public int ProcessedWaferCount
        {
            get => this._processedWaferCount;
            set
            {
                if (this._processedWaferCount != value)
                {
                    this._processedWaferCount = value;
                    OnPropertyChanged(nameof(ProcessedWaferCount));
                }
            }
        }

        private PreCutState _preCutState;

        /// <summary>
        /// 预切割参数
        /// </summary>
        public PreCutState PreCutState
        {
            get { return _preCutState; }
            set
            {
                if (_preCutState != value)
                {
                    _preCutState = value;
                    OnPropertyChanged(nameof(PreCutState));
                }
            }
        }

        /// <summary>
        /// 加工数据
        /// </summary>
        public ProcessTempData ProcessTempData { get => _processTempData; }

        private UPHStatisticsParameterItem _uphStatisticsItem;

        /// <summary>
        /// UPH加工统计数据
        /// </summary>
        public UPHStatisticsParameterItem UPHStatisticsItem
        {
            get { return _uphStatisticsItem; }
            set
            {
                if (_uphStatisticsItem != value)
                {
                    _uphStatisticsItem = value;
                    OnPropertyChanged(nameof(UPHStatisticsItem));
                }
            }
        }

        /// <summary>
        /// 实时记录
        /// </summary>
        public RuntimeSettingItem RuntimeSettingItem
        {
            get { return _runtimeSettingItem; }
            set
            {
                if (_runtimeSettingItem != value)
                {
                    _runtimeSettingItem = value;
                    OnPropertyChanged(nameof(RuntimeSettingItem));
                }
            }
        }

        #endregion

        #region Initialize Function

        /// <summary>
        /// 构造函数
        /// </summary>
        public FullAutoStatusViewModel()
        {
            SpindleControler = SDCManager.Instance.DeviceManager.SpindleControler;         
            _processTempData = SDCManager.Instance.ProcessData;
        }

        #endregion

        #region Public Function

        /// <summary>
        /// 更新刀高显示
        /// </summary>
        /// <param name="message">刀高显示刷新事件</param>
        public void Handle(RefreshBladeHeightEventArgs message)
        {
            if (message.Z1BladeHeight != double.NaN)
            {
                Z1BladeHeight = message.Z1BladeHeight;
            }

            if (message.Z2BladeHeight != double.NaN)
            {
                Z2BladeHeight = message.Z2BladeHeight;
            }
        }

        /// <summary>
        /// 弹夹停止传片
        /// </summary>
        public void PauseLoadWafer()
        {
            if (SDCManager.Instance.ProcessEnter.State != Models.EnumType.ProcessState.Stop)
            {
                SDCManager.Instance.DeviceManager.PLCControler.PauseLoadWafer();
            }
        }


        /// <summary>
        /// 传片继续
        /// </summary>
        public void ContinueLoadWafer()
        {
            if (SDCManager.Instance.ProcessEnter.State != Models.EnumType.ProcessState.Stop)
            {
                SDCManager.Instance.DeviceManager.PLCControler.ContinueLoadWafer();
            }
        }

        /// <summary>
        /// 控制预切割开关
        /// </summary>
        public void PreCutOnOFFAction()
        {
            if (string.IsNullOrEmpty(SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.BladeSelectedNameZ1)
    && SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.BladeMatchingEnabled)
            {
                LogService.LogShowString("程式中Z1未选择刀片型号");
                return;
            }

            if (string.IsNullOrEmpty(SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.BladeSelectedNameZ2)
                && SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.BladeMatchingEnabled)
            {
                LogService.LogShowString("程式中Z2未选择刀片型号");
                return;
            }

            if (string.IsNullOrEmpty(SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem.PreCutParam))
            {
                LogService.LogShowString("程式中未选择预切割程序");
                return;
            }

            if (!SDCManager.Instance.PreCutManager.IsRunning)
            {
                SDCManager.Instance.CutHelper.StartPreCut();
            }
            else
            {
                SDCManager.Instance.CutHelper.StopPreCut();
            }
        }

        #region 页面跳转

        /// <summary>
        /// 中止全自动
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void AbortFullAutoProcess(object sender, RoutedEventArgs e)
        {
            TaskHelper.TaskRunWithoutToken("StatusAbortFullAutoTask", () =>
            {
                //判断设备当前的状态 若当前PLC处于非运行模式下并且上位机处于非切割流程中
                if (!SDCManager.Instance.ProcessData.OnCutStepEvent.WaitOne(10) && !SDCManager.Instance.DeviceManager.PLCControler.IsOnAutoRunning())
                {
                    SDCManager.Instance.ProcessEnter.Stop();

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        RouterHelper.Jump(RouterHelper.FullAutoCut);
                    });

                    return;
                }

                Application.Current.Dispatcher.Invoke(() =>
                {
                    RouterHelper.Jump(RouterHelper.AbortFullAuto, RouterHelper.FullAutoStatus);
                    //IoC.Get<IRouter>().Jump("/" + LangGet.GetMessage("AbortFullAutoProcessView"), "AutoCutStartUpView");
                });
            });
        }

        /// <summary>
        /// 进入料盒信息页
        /// </summary>
        public void WaferBoxConditionCmd()
        {
            RouterHelper.Jump(RouterHelper.WaferBoxCondition);
        }

        /// <summary>
        /// 返回全自动开始页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void GoBack(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.AutoCutStart);
        }

        #endregion

        #endregion

        #region Private Function

        /// <summary>
        /// 页面加载
        /// </summary>
        protected override void OnViewLoaded()
        {
            BladeInfoParam = SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter.Item;
            RecipeInfoItem = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;

            // 刀片露出量-片厚-膜厚+刀片高度
            Z1ToWaferDistance = BladeInfoParam.Z1BladeInfoItem.BladeOutNow - RecipeInfoItem.WorkThickness - RecipeInfoItem.TapeThickness + Z1BladeHeight;
            Z2ToWaferDistance = BladeInfoParam.Z2BladeInfoItem.BladeOutNow - RecipeInfoItem.WorkThickness - RecipeInfoItem.TapeThickness + Z2BladeHeight;

            //ProcessedWaferCount = SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.ProcessedCount;
            RuntimeSettingItem = SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem;

            PreCutState = SDCManager.Instance.ParamterManager.Parameter.PreCutParameter.PreCutState;

            UPHStatisticsItem = SDCManager.Instance.ParamterManager.Parameter.UPHStatisticsParameter.Item;

            if (UPHStatisticsItem.ProcessEndTime < UPHStatisticsItem.ProcessStartTime)
            {
                UPHStatisticsItem.ProcessEndTime = UPHStatisticsItem.ProcessStartTime;
            }

            if (UPHStatisticsItem.CuttingEndTime < UPHStatisticsItem.ProcessStartTime)
            {
                UPHStatisticsItem.CuttingEndTime = UPHStatisticsItem.ProcessStartTime;
            }

            RouterHelper.FootVM.NoShowToolBox();
            FeedSpeed = _processTempData.CutSpeedValue;
            Z1BladeHeight = _processTempData.Z1Height;
            Z2BladeHeight = _processTempData.Z2Height;           
        }

        #endregion

        #region Destruct Function

        #endregion
    }
}
