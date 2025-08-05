using Maxwell.SemiFramework.Data.SemiTermDef;
using MaxwellControl.Language;
using MaxwellFramework.Core.Common;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.ParameterOperator;
using MXSDC2023.Common;
using MXSDC2023.Device.PLC;
using MXSDC2023.Models.EnumType;
using MXSDC2023.Models.Parameter;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.ProcessData;
using MXSDC2023.Properties;
using MXSDC2023.UIComponent.ManualOperation.ViewModel;
using Stylet;
using System;
using System.Data.Common;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using MessageBox = MaxwellControl.Controls.MessageBox;

namespace MXSDC2023.UIComponent.AutoOperation.ViewModel
{
    /// <summary>
    /// F1全自动切割开始前界面ViewModel
    /// </summary>
    public class AutoCutStandByViewModel : Screen, IPage
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; } = "AutoCutStandByView";

        /// <summary>
        /// 料盒状态监控对象
        /// </summary>
        public CassetteControl CassetteControl { get; private set; }

        /// <summary>
        /// 加工数据
        /// </summary>
        public ProcessTempData ProcessTempData { get => _processTempData; }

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
        /// 加工运行参数
        /// </summary>
        public ProcessSettingParameterItem ProcessSettingItem
        {
            get { return _processSettingItem; }
            set
            {
                if (_processSettingItem != value)
                {
                    _processSettingItem = value;
                    OnPropertyChanged(nameof(ProcessSettingItem));
                }
            }
        }

        /// <summary>
        /// 刀片信息
        /// </summary>
        public BladeInfoParameterItem BladeInfoItem
        {
            get { return _bladeInfoItem; }
            set
            {
                if (_bladeInfoItem != value)
                {
                    _bladeInfoItem = value;
                    OnPropertyChanged(nameof(BladeInfoItem));
                }
            }
        }

        /// <summary>
        /// 刀高校正值Z1
        /// </summary>
        public double Z1HeightAdjustValue
        {
            get { return _z1HeightAdjustValue; }
            set
            {
                if (_z1HeightAdjustValue != value)
                {
                    _z1HeightAdjustValue = value;
                    OnPropertyChanged(nameof(Z1HeightAdjustValue));

                    if (CutMethod == CutMethod.Dual)
                    {
                        Z2HeightAdjustValue = _z1HeightAdjustValue;
                    }
                }
            }
        }

        /// <summary>
        /// 刀高校正值Z2
        /// </summary>
        public double Z2HeightAdjustValue
        {
            get { return _z2HeightAdjustValue; }
            set
            {
                if (_z2HeightAdjustValue != value)
                {
                    _z2HeightAdjustValue = value;
                    OnPropertyChanged(nameof(Z2HeightAdjustValue));
                }
            }
        }

        /// <summary>
        /// 进给速度更新值
        /// </summary>
        public double FeedSpeedAdjustValue
        {
            get { return _feedSpeedAdjustValue; }
            set
            {
                if (_feedSpeedAdjustValue != value)
                {
                    _feedSpeedAdjustValue = value;
                    OnPropertyChanged(nameof(FeedSpeedAdjustValue));
                }
            }
        }

        /// <summary>
        /// Z1刀高
        /// </summary>
        public double Z1BladeHeight
        {
            get { return _z1BladeHeight; }
            set
            {
                if (_z1BladeHeight != value)
                {
                    _z1BladeHeight = value;
                    OnPropertyChanged(nameof(Z1BladeHeight));
                }
            }
        }

        /// <summary>
        /// Z2刀高
        /// </summary>
        public double Z2BladeHeight
        {
            get { return _z2BladeHeight; }
            set
            {
                if (_z2BladeHeight != value)
                {
                    _z2BladeHeight = value;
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
            get { return _processedWaferCount; }
            set
            {
                if (_processedWaferCount != value)
                {
                    _processedWaferCount = value;
                    OnPropertyChanged(nameof(ProcessedWaferCount));
                }
            }
        }
   
        public CutMethod CutMethod
        {
            get => _cutMethod;
            set
            {
                if (_cutMethod != value)
                {
                    _cutMethod = value;
                    OnPropertyChanged(nameof(CutMethod));
                }
            }
        }

        private ProcessSettingParameterItem _processSettingItem;
        private BladeInfoParameterItem _bladeInfoItem;

        private double _z1HeightAdjustValue;
        private double _z2HeightAdjustValue;
        private double _z1BladeHeight;
        private double _z2BladeHeight;
        private double _feedSpeed;
        private double _feedSpeedAdjustValue;
        private int _processedWaferCount;
        private CutMethod _cutMethod = CutMethod.Dual;

        private IParamList _paramList;

        /// <summary>
        /// 全自动流程启动处理中标识
        /// </summary>
        private bool _isStartTaskHandling = false;

        private ProcessTempData _processTempData;

        private PreCutState _preCutState;

        /// <summary>
        /// initialize function
        /// </summary>
        public AutoCutStandByViewModel()
        {
            _paramList = IoC.Get<IParameterManager>() as IParamList;

            _processTempData = SDCManager.Instance.ProcessData;

            CassetteControl = SDCManager.Instance.DeviceManager.CassetteControl;
        }

        /// <summary>
        /// 界面加载函数
        /// </summary>
        protected override void OnViewLoaded()
        {
            CimService.AutoStartEvent -= CimService_AutoStartEvent;
            CimService.AutoStartEvent += CimService_AutoStartEvent;
            ProcessSettingItem = SDCManager.Instance.ParamterManager.Parameter.ProcessSettingParameter.Item.Clone() as ProcessSettingParameterItem;
            BladeInfoItem = SDCManager.Instance.ParamterManager.Parameter.BladeInfoParameter.Item;
            var item = SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem;

            if (item != null)
            {
                FeedSpeedAdjustValue = item.CutSpeed;
            }

            FeedSpeed = _processTempData.CutSpeedValue;
            Z1BladeHeight = _processTempData.Z1Height;
            Z2BladeHeight = _processTempData.Z2Height;
            SDCManager.Instance.LogProcessed();
            ProcessedWaferCount = SDCManager.Instance.ParamterManager.Parameter.ProcessOperationStatus.RuntimeSettingItem.ProcessedCount;
            PreCutState = SDCManager.Instance.ParamterManager.Parameter.PreCutParameter.PreCutState;

            CutMethod = _processTempData.CutMethod;

            RouterHelper.FootVM.NoShowToolBox();
            base.OnViewLoaded();
  
        }

        private bool CimService_AutoStartEvent()
        {
            SDCManager.Instance.ProcessEnter.IsCimStart = true;
            try
            {
                return StartProcessAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                SDCManager.Instance.ProcessEnter.IsCimStart = false;
            }
            return false;
        }

        /// <summary>
        /// 界面Unload事件
        /// </summary>
        /// <param name="sender">UI对象</param>
        /// <param name="e">路由事件</param>
        public void AutoCutStandByView_Unloaded(object sender, RoutedEventArgs e)
        {
            
        }

        public async void StartProcess()
        {
            var processEnter = SDCManager.Instance.ProcessEnter;
            if (processEnter == null)
                return;

            if (_isStartTaskHandling)
            {
                if (processEnter.WaitForSecondConfirm.IsAlive)
                {
                    if (!processEnter.WaitForSecondConfirm.WaitOne(0, out _))
                    {
                        //此时认为流程处于二次处理确认过程中
                        processEnter.WaitForSecondConfirm.Set(true);

                        return;
                    }
                }
                else
                {
                    return;
                }
            }
            await StartProcessAsync();
        }

        /// <summary>
        /// 进入全自动切割界面
        /// </summary>
        public async Task<bool> StartProcessAsync()
        {
            

            return await Task.Run(() =>
            {
                var processEnter = SDCManager.Instance.ProcessEnter;
                _isStartTaskHandling = true;

                try
                {

                    var pm = SDCManager.Instance.ParamterManager;
                    var sdcp = pm.Parameter;
                    var alignInfoItem = sdcp.AlignInfoItem;
                    var psetting = sdcp.ProcessSettingParameter;

                    processEnter.WaitForSecondConfirm.Reset();

                    if (psetting == null)
                    {
                        throw new Exception("运行参数为空");
                    }
                    
                    psetting.Item = ProcessSettingItem.Clone() as ProcessSettingParameterItem;
                    psetting.Write();

                    pm.UpdateSystemParamter(sdcp.ProcessSettingParameter);

                    //开始全自动运行
                    if (processEnter.StartAutoProcess(sdcp.RecipeInfoItem, sdcp.Sub_IndexItem,
                        alignInfoItem))
                    {
                        //启动成功后切入界面
                        RouterHelper.Jump(RouterHelper.AutoCutStart);
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
                finally
                {
                    _isStartTaskHandling = false;
                }

                return false;
            });
        }

        /// <summary>
        /// 切割高度调整（仅当前片生效）
        /// </summary>
        public void BladeHeightAdjust()
        {
            //判断当前是否开启刀片高度修改功能
            if (!SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item.CutHighChange)
            {
                LogService.LogShowString($"修改刀片高度功能关闭，无法修改刀片高度");
                return;
            }

            if (_processTempData.CutMethod == CutMethod.Dual)
            {
                if (Z1HeightAdjustValue != Z2HeightAdjustValue)
                {
                    LogService.LogShowString("修改刀片高度失败，Daul 模式下，Z1刀片高度和Z2刀片高度必须一致！");
                    return;
                }
            }

            //对当前修正值进行判定
            double z1FinalHeight = _processTempData.Z1Height + Z1HeightAdjustValue;
            double z2FinalHeight = _processTempData.Z2Height + Z2HeightAdjustValue;

            if (z1FinalHeight < 0.01 || z1FinalHeight > 12)
            {
                LogService.LogShowString("Z1修正后刀高超过限制范围（0.01~12），不进行修正补偿");
                return;
            }

            if (z2FinalHeight < 0.01 || z2FinalHeight > 12)
            {
                LogService.LogShowString("Z2修正后刀高超过限制范围（0.01~12），不进行修正补偿");
                return;
            }

            var processTempData = IoC.Get<ProcessTempData>();

            LogService.LogInfoProcess($"HEI1,{_processTempData.Z1Height:f5},{z1FinalHeight:f5}", "HEI1");
            LogService.LogInfoProcess($"HEI2,{_processTempData.Z2Height:f5},{z2FinalHeight:f5}", "HEI2");

            processTempData.SetZ1HeightAdjustValue(Z1HeightAdjustValue, true);
            processTempData.SetZ2HeightAdjustValue(Z2HeightAdjustValue, true);

            Z1BladeHeight = _processTempData.Z1Height;
            Z2BladeHeight = _processTempData.Z2Height;

            LogService.LogShowString($"【全自动切割 (1.0)】刀片高度校正，Z1调整值：{Z1HeightAdjustValue}Z2调整值：{Z2HeightAdjustValue}");
        }

        /// <summary>
        /// 切割速度调整（仅当前片生效）
        /// </summary>
        public void ChangeFeedSpeed()
        {
            //判断当前是否开启刀片切割速度修改功能
            if (!SDCManager.Instance.ParamterManager.Parameter.UserDefine.Item.CutSpeedChange)
            {
                LogService.LogShowString($"修改切割速度功能关闭，无法修改切割速度");
                return;
            }

            LogService.LogInfoProcess($"SPD,{FeedSpeed:f5},{FeedSpeedAdjustValue:f5}", "SPD");

            var processTempData = IoC.Get<ProcessTempData>();

            processTempData.SetCutSpeedAdjustValue(FeedSpeedAdjustValue, true);

            FeedSpeed = _processTempData.CutSpeedValue;
        }

        /// <summary>
        /// 料盒更新
        /// </summary>
        public void NewCasstte()
        {
            try
            {
                if (CassetteControl != null)
                {
                    SDCManager.Instance.DeviceManager.PLCControler.SetNewBoxOn();
                    SDCManager.Instance.CimService.NewCassette(Maxwell.CIM.JsonSocketData.eEqStatus.IDLE);
                    ParameterManager.Instance.Parameter.ProcessSettingParameter.Item = ProcessSettingItem.Clone() as ProcessSettingParameterItem;
                    ParameterManager.Instance.Parameter.ProcessSettingParameter.Write();
                }
            }
            catch (Exception ex)
            {
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 离开全自动切割界面
        /// </summary>
        public void ExitProcess()
        {
            SDCManager.Instance.ProcessEnter.WaitForSecondConfirm.Set(false);
            LogService.LogShowString("设备运转正常", false);
            RouterHelper.Jump(RouterHelper.Home);
        }

        /// <summary>
        /// 进入料盒信息页
        /// </summary>
        public void WaferBoxConditionCmd()
        {
            RouterHelper.Jump(RouterHelper.WaferBoxCondition);
        }

        /// <summary>
        /// 进入配方页面
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void ToRecipeInfoPage(object sender, RoutedEventArgs e)
        {
            RouterHelper.Jump(RouterHelper.RecipeList, RouterHelper.FullAutoCut);
        }

        /// <summary>
        /// 预切割ON OFF切换
        /// </summary>
        /// <param name="sender">UI</param>
        /// <param name="e">参数</param>
        public void PreCutOnOFFAction(object sender, RoutedEventArgs e)
        {

            if (PreCutState.IsRunning)
            {
                SDCManager.Instance.CutHelper.StopPreCut();
            }
            else
            {
                SDCManager.Instance.CutHelper.StartPreCut();
            }
        }

        /// <summary>
        /// 起始层选择切换
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void StartLayerChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (e.AddedItems.Count <= 0)
                {
                    return;
                }
                if ((int)e.AddedItems[0] > ProcessSettingItem.EndLayer)
                {
                    if (e.RemovedItems.Count > 0)
                    {
                        ProcessSettingItem.StartLayer = (int)e.RemovedItems[0];
                    }
                }
                e.Handled = true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                LogService.LogShowString(ex.Message);
            }
        }

        /// <summary>
        /// 结束层选择切换
        /// </summary>
        /// <param name="sender">ui对象</param>
        /// <param name="e">参数</param>
        public void EndLayerChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (e.AddedItems.Count <= 0)
                {
                    return;
                }
                if ((int)e.AddedItems[0] < ProcessSettingItem.StartLayer)
                {
                    if (e.RemovedItems.Count > 0)
                    {
                        ProcessSettingItem.EndLayer = (int)e.RemovedItems[0];
                    }
                }
                e.Handled = true;
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
                LogService.LogShowString(ex.Message);
            }
        }
    }
}
