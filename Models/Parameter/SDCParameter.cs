using Maxwell.SemiFramework.Data.Recipes;
using MaxwellFramework.Core.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL.Cim;
using MXSDC2023.BLL.DeviceOperator;
using MXSDC2023.Models.Parameter.ManufacturerMaintenance;
using MXSDC2023.Models.Parameter.Recipe;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter.System.BladeAbout;
using MXSDC2023.Models.Parameter.System.ExtendFunction;
using MXSDC2023.Models.ProcessData;
using Stylet;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace MXSDC2023.Models.Parameter
{
    /// <summary>
    /// SDC参数对象
    /// </summary>
    public class SDCParameter : PropertyChangedBase
    {
        private IParamList _paraService;
        private IParameterManager _pm;

        public SDCParameter()
        {
            _pm = IoC.Get<IParameterManager>();
            _paraService = IoC.Get<IParameterManager>() as IParamList;
        }

        #region 配方参数

        /// <summary>
        /// 切割信息参数
        /// </summary>
        public RecipeInfoItem RecipeInfoItem
        {
            get;
            private set;
        }

        /// <summary>
        /// sub index切割参数
        /// </summary>
        public Sub_IndexItem Sub_IndexItem { get; private set; }

        /// <summary>
        /// Kerf检查参数
        /// </summary>
        public KerfCheckDataItem KerfCheckItem { get; private set; }

        /// <summary>
        /// 平台对准参数
        /// </summary>
        public AlignInfoRecipe AlignInfoItem { get; private set; }

        /// <summary>
        /// LG Kerf检测参数
        /// </summary>
        public LGKerfCheckItem LGKerfCheckItem { get; private set; }

        /// <summary>
        /// 行业平台中晶圆参数
        /// </summary>
        public WaferInfoRecipe WaferInfoItem { get; private set; }

        /// <summary>
        /// 清洗参数
        /// </summary>
        public CleaningParamItem CleaningRecipeItem { get; private set; }

        #endregion

        #region 系统参数

        private BBDSettingParamter _bbdSetting = new BBDSettingParamter();
        /// <summary>
        /// BBD参数
        /// </summary>
        public BBDSettingParamter BBDSetting { get => this._bbdSetting; private set { this._bbdSetting = value; this.NotifyOfPropertyChange(); } }

        private WashParameter _washSetting = new WashParameter();
        /// <summary>
        /// 清洗参数
        /// </summary>
        public WashParameter WashSetting { get => this._washSetting; private set { this._washSetting = value; this.NotifyOfPropertyChange(); } }

        private UserDefineParameter _userDefine = new UserDefineParameter();
        /// <summary>
        /// 用户定义
        /// </summary>
        public UserDefineParameter UserDefine { get => this._userDefine; private set { this._userDefine = value; this.NotifyOfPropertyChange(); } }

        private BladeSetupParameter _bladeSetupParameter = new BladeSetupParameter();
        /// <summary>
        /// 测高参数
        /// </summary>
        public BladeSetupParameter BladeSetupParameter { get => this._bladeSetupParameter; private set { this._bladeSetupParameter = value; this.NotifyOfPropertyChange(); } }

        private OffsetParameter _offsetParameter = new OffsetParameter();
        /// <summary>
        /// 相机和轴相对关系参数
        /// </summary>
        public OffsetParameter OffsetParameter { get => this._offsetParameter; private set { this._offsetParameter = value; this.NotifyOfPropertyChange(); } }

        private FunctionSelectParameter _functionSelectParameter = new FunctionSelectParameter();
        /// <summary>
        /// 用户功能选择控制
        /// </summary>
        public FunctionSelectParameter FunctionSelectParameter { get => _functionSelectParameter; private set { this._functionSelectParameter = value; this.NotifyOfPropertyChange(); } }

        private ProcessSettingParameter _processSettingParameter = new ProcessSettingParameter();

        /// <summary>
        /// 加工系统状态信息
        /// </summary>
        public ProcessSettingParameter ProcessSettingParameter { get => _processSettingParameter; private set { this._processSettingParameter = value; this.NotifyOfPropertyChange(); } }

        private ExtendFunctionParameter _extendFunctionParameter = new ExtendFunctionParameter();

        /// <summary>
        /// 扩展功能参数
        /// </summary>
        public ExtendFunctionParameter ExtendFunctionParameter { get => _extendFunctionParameter; private set { this._extendFunctionParameter = value; this.NotifyOfPropertyChange(); } }

        private EquipmentParameter _equipmentParameter = new EquipmentParameter();

        /// <summary>
        /// 设备参数
        /// </summary>
        public EquipmentParameter EquipmentParameter { get => _equipmentParameter; private set { _equipmentParameter = value; this.NotifyOfPropertyChange(); } }

        private SDCSizeChangeParameter _sdcSizeChangeParameter = new SDCSizeChangeParameter();

        /// <summary>
        /// 料盒尺寸更换参数
        /// </summary>
        public SDCSizeChangeParameter SDCSizeChangeParameter { get => _sdcSizeChangeParameter; private set { _sdcSizeChangeParameter = value; this.NotifyOfPropertyChange(); } }

        private VisionSetting _visionSetting = new VisionSetting();

        /// <summary>
        /// 相机视觉参数
        /// </summary>
        public VisionSetting VisionSetting { get => _visionSetting; private set { _visionSetting = value; this.NotifyOfPropertyChange(); } }

        private BladeSharpenParameter _bladeSharpenParameter = new BladeSharpenParameter();

        /// <summary>
        /// 磨刀参数
        /// </summary>
        public BladeSharpenParameter BladeSharpenParameter { get => _bladeSharpenParameter; private set { _bladeSharpenParameter = value; this.NotifyOfPropertyChange(); } }

        private PreCutParameter _preCutParameter = new PreCutParameter();

        /// <summary>
        /// 预切割参数
        /// </summary>
        public PreCutParameter PreCutParameter { get => _preCutParameter; private set { _preCutParameter = value; this.NotifyOfPropertyChange(); } }

        private ManufacturerParameter _manufacturerParameter = new ManufacturerParameter();

        public ParallelLineInfoParameter ParallelLineInfoParameter { get; set; } = new ParallelLineInfoParameter();

        /// <summary>
        /// 制造商参数
        /// </summary>
        public ManufacturerParameter ManufacturerParameter
        {
            get => _manufacturerParameter;
            private set
            {
                _manufacturerParameter = value;
                this.NotifyOfPropertyChange();
            }
        }

        private LaserInterferometerSetting _laserInterferometerSetting = new LaserInterferometerSetting();

        /// <summary>
        /// 激光干涉仪补偿参数
        /// </summary>
        public LaserInterferometerSetting LaserInterferometer
        {
            get => _laserInterferometerSetting;
            private set
            {
                _laserInterferometerSetting = value;
                this.NotifyOfPropertyChange();
            }
        }

        private MotionPositionParameter _motionPositionParameter = new MotionPositionParameter();

        /// <summary>
        /// 平台位置参数
        /// </summary>
        public MotionPositionParameter MotionPositionParameter
        {
            get => _motionPositionParameter;
            private set
            {
                _motionPositionParameter = value;
                this.NotifyOfPropertyChange();
            }
        }

        private BBDManualTestParameter bBDManualTestParameter = new BBDManualTestParameter();

        /// <summary>
        /// BBD手动测试相关
        /// </summary>
        public BBDManualTestParameter BBDManualTestParameter { get => bBDManualTestParameter; private set { bBDManualTestParameter = value; this.NotifyOfPropertyChange(); } }

        private BaselineCalibrationParameter baselineCalibrationParameter = new BaselineCalibrationParameter();

        /// <summary>
        /// 基准线调整
        /// </summary>
        public BaselineCalibrationParameter BaselineCalibrationParameter { get => baselineCalibrationParameter; private set { baselineCalibrationParameter = value; this.NotifyOfPropertyChange(); } }

        private BladeCalibParameter bladeCalibParameter = new BladeCalibParameter();

        /// <summary>
        /// 轴修正参数
        /// </summary>
        public BladeCalibParameter BladeCalibParameter { get => bladeCalibParameter; private set { bladeCalibParameter = value; this.NotifyOfPropertyChange(); } }

        private BladeInfoParameter bladeInfoParameter = new BladeInfoParameter();

        /// <summary>
        /// 刀片信息
        /// </summary>
        public BladeInfoParameter BladeInfoParameter { get => bladeInfoParameter; private set { bladeInfoParameter = value; this.NotifyOfPropertyChange(); } }

        private BladeDataBaseParameter bladeDataBaseParameter = new BladeDataBaseParameter();

        /// <summary>
        /// 刀片信息
        /// </summary>
        public BladeDataBaseParameter BladeDataBaseParameter { get => bladeDataBaseParameter; private set { bladeDataBaseParameter = value; this.NotifyOfPropertyChange(); } }

        private WarmParameter warmParameter = new WarmParameter();

        /// <summary>
        /// 暖机参数
        /// </summary>
        public WarmParameter WarmParameter { get => warmParameter; private set { warmParameter = value; this.NotifyOfPropertyChange(); } }

        private HydratingParameter hydratingParameter = new HydratingParameter();
        public HydratingParameter HydratingParameter { get => hydratingParameter; private set { hydratingParameter = value; this.NotifyOfPropertyChange(); } }


        private PressureThresholdParameter pressureThresholdParam = new PressureThresholdParameter();

        /// <summary>
        /// 传感器阈值参数
        /// </summary>
        public PressureThresholdParameter PressureThresholdParam { get => pressureThresholdParam; private set { pressureThresholdParam = value; this.NotifyOfPropertyChange(); } }

        private RepeatLocationParameter repeatLocationParameter = new RepeatLocationParameter();

        /// <summary>
        /// 重复定位参数
        /// </summary>
        public RepeatLocationParameter RepeatLocationParameter { get => repeatLocationParameter; private set { repeatLocationParameter = value; this.NotifyOfPropertyChange(); } }

        private CylinderParameter cylinderParameter = new CylinderParameter();

        /// <summary>
        /// 气缸参数
        /// </summary>
        public CylinderParameter CylinderParameter { get => cylinderParameter; private set { cylinderParameter = value; this.NotifyOfPropertyChange(); } }

        private CleaningParameter cleaningParameter = new CleaningParameter();

        /// <summary>
        /// 清洁参数
        /// </summary>
        public CleaningParameter CleaningParameter { get => cleaningParameter; private set { cleaningParameter = value; this.NotifyOfPropertyChange(); } }

        private AxisPositionParameter axisPositionParameter = new AxisPositionParameter();

        /// <summary>
        /// 轴位置参数
        /// </summary>
        public AxisPositionParameter AxisPositionParameter { get => axisPositionParameter; private set { axisPositionParameter = value; this.NotifyOfPropertyChange(); } }

        /// <summary>
        /// 部分需持久化运行时数据
        /// </summary>
        public ProcessOperationStatus ProcessOperationStatus { get => processOperationStatus; private set { processOperationStatus = value; this.NotifyOfPropertyChange(); } }

        private ProcessOperationStatus processOperationStatus = new ProcessOperationStatus();

        private EndFaceDressingParameter endFaceDressingParameter = new EndFaceDressingParameter();

        /// <summary>
        /// 端面修整参数
        /// </summary>
        public EndFaceDressingParameter EndFaceDressingParameter
        {
            get => endFaceDressingParameter;
            private set
            {
                endFaceDressingParameter = value;
                this.NotifyOfPropertyChange();
            }
        }

        private ParamThresholdSettingParameter _paramThresholdSettingParam = new ParamThresholdSettingParameter();

        /// <summary>
        /// 参数阈值设定
        /// </summary>
        public ParamThresholdSettingParameter ParamThresholdSettingParam
        {
            get => _paramThresholdSettingParam;
            private set
            {
                _paramThresholdSettingParam = value;
                this.NotifyOfPropertyChange();
            }
        }

        private UPHStatisticsParameter uphStatisticsParameter = new UPHStatisticsParameter();

        /// <summary>
        /// 加工效率统计参数
        /// </summary>
        public UPHStatisticsParameter UPHStatisticsParameter { get => uphStatisticsParameter; private set { uphStatisticsParameter = value; this.NotifyOfPropertyChange(); } }

        private StatusIndicatorParameter statusIndicatorParameter = new StatusIndicatorParameter();

        /// <summary>
        /// 信号灯参数
        /// </summary>
        public StatusIndicatorParameter StatusIndicatorParameter { get => statusIndicatorParameter; private set { statusIndicatorParameter = value; this.NotifyOfPropertyChange(); } }

        private SensorRealTimeMonitorDataParameter _sensorRealTimeMonitorDataParam = new SensorRealTimeMonitorDataParameter();

        /// <summary>
        /// 传感器曲线图设置页面保存参数
        /// </summary>
        public SensorRealTimeMonitorDataParameter SensorRealTimeMonitorDataParam
        {
            get => _sensorRealTimeMonitorDataParam;
            private set
            {
                _sensorRealTimeMonitorDataParam = value;
                this.NotifyOfPropertyChange();
            }
        }

        #endregion

        /// <summary>
        /// 加载参数
        /// </summary>
        public void Load()
        {
            ReloadpermissionsParameter();

            if (LaserInterferometer.AxisTestItemCollectionItem.AxisTestItemList.Count == 0)
            {
                AxisTestItem item1 = new AxisTestItem();
                item1.EAxisNames = AxisName.Axis_Y_1;
                AxisTestItem item2 = new AxisTestItem();
                item2.EAxisNames = AxisName.Axis_Y_2;
                AxisTestItem item3 = new AxisTestItem();
                item3.EAxisNames = AxisName.Axis_X;

                LaserInterferometer.AxisTestItemCollectionItem.AxisTestItemList.Add(item1);
                LaserInterferometer.AxisTestItemCollectionItem.AxisTestItemList.Add(item2);
                LaserInterferometer.AxisTestItemCollectionItem.AxisTestItemList.Add(item3);

                LaserInterferometer.AxisTestItemCollectionItem.SelectedAxisTestItem = LaserInterferometer.AxisTestItemCollectionItem.AxisTestItemList[0];

                LaserInterferometer.Write();
            }

            if (BladeSharpenParameter.Item.Items.Count == 0)
            {
                BladeSharpenParameterItem item = new BladeSharpenParameterItem();
                BladeSharpenParameter.Item.Items.Add(item);
                BladeSharpenParameter.Write();
            }

            if (EndFaceDressingParameter.Item.Items.Count() == 0)
            {
                EndFaceDressingParameterItem item = new EndFaceDressingParameterItem();
                EndFaceDressingParameter.Item.Items.Add(item);
                EndFaceDressingParameter.Write();
            }

            if (SDCSizeChangeParameter.FrameSizeItems.Count() == 0)
            {
                FrameSizeItem item = new FrameSizeItem();
                SDCSizeChangeParameter.FrameSizeItems.Add(item);
                SDCSizeChangeParameter.Write();
            }

            if (AxisPositionParameter.InCh8WaferItem.AxisGroupItems.Count <= 0 || AxisPositionParameter.InCh12WaferItem.AxisGroupItems.Count <= 0)
            {
                /*UI显示的分组轴为筛选的部分点位,以下函数存在问题*/
                //SetAxis("电梯-升降轴与上料Z轴", (int)AxisNames.Axis_Cassette, (int)AxisNames.Axis_Load_Z);
                //SetAxis("电梯-搬运X轴与搬运Z轴", (int)AxisNames.Axis_Transport_X, (int)AxisNames.Axis_Transport_Z);
                //SetAxis("规整", (int)AxisNames.Axis_Rail);
                //SetAxis("载台-主轴,Theta轴与X轴", (int)AxisNames.Axis_Main_1, (int)AxisNames.Axis_Main_2, (int)AxisNames.Axis_Theta, (int)AxisNames.Axis_X);
                //SetAxis("载台-Y轴与Z轴", (int)AxisNames.Axis_Y_1, (int)AxisNames.Axis_Y_2, (int)AxisNames.Axis_Z_1, (int)AxisNames.Axis_Z_2);
                //SetAxis("清洗", (int)AxisNames.Axis_CleaNing_Turn, (int)AxisNames.Axis_Cleaning_Cover);
                if (AxisPositionParameter.InCh8WaferItem.AxisGroupItems.Count <= 0)
                {
                    AxisGroupInit(AxisPositionParameter.InCh8WaferItem.AxisGroupItems);
                }

                if (AxisPositionParameter.InCh12WaferItem.AxisGroupItems.Count <= 0)
                {
                    AxisGroupInit(AxisPositionParameter.InCh12WaferItem.AxisGroupItems);
                }
                AxisPositionParameter.SelectWaferSize = SDCSizeChangeParameter.CurrentFrame.WaferSize;

                AxisPositionParameter.Write();
            }

            #region 料盒相关参数初始化

            ProcessSettingParameter.Item.ProcessLayerList.Clear();
            ProcessSettingParameter.Item.InspectLayerList.Clear();

            if (SDCSizeChangeParameter != null)
            {
                if (SDCSizeChangeParameter.CurrentFrame != null)
                {
                    for (int i = 0; i < SDCSizeChangeParameter.CurrentFrame.Floor; i++)
                    {
                        ProcessSettingParameter.Item.ProcessLayerList.Add(i + 1);
                        ProcessSettingParameter.Item.InspectLayerList.Add(i);
                    }

                    ProcessSettingParameter.Item.InspectLayerList.Add((int)SDCSizeChangeParameter.CurrentFrame.Floor);
                    ProcessSettingParameter.Write();
                }
            }

            #endregion

            //信号灯初次创建赋默认值
            if (StatusIndicatorParameter.Item.IsCreateFirstTime)
            {
                StatusIndicatorParameter.Item.IsCreateFirstTime = false;
                StatusIndicatorParameter.Item.Idle.Init(0, 0, 1, 0);
                StatusIndicatorParameter.Item.ManualCut.Init(0, 0, 1, 0);
                StatusIndicatorParameter.Item.ManualAlignment.Init(0, 0, 1, 0);
                StatusIndicatorParameter.Item.FullAuto.Init(0, 0, 0, 1);
                StatusIndicatorParameter.Item.CuttingPause.Init(0, 0, 1, 0);
                StatusIndicatorParameter.Item.CompleteOfProcess.Init(2, 0, 2, 0);
                StatusIndicatorParameter.Item.OperatorCall.Init(2, 0, 2, 0);
                StatusIndicatorParameter.Item.CuttingAlarm.Init(2, 2, 0, 0);
                StatusIndicatorParameter.Write();
            }
        }

        /// <summary>
        /// 写入参数
        /// </summary>
        public void Unload()
        {
            WarmParameter.WriteAndCimReport();
            ProcessSettingParameter.Write();
        }

        /// <summary>
        /// 选配功能项由修改xml来修改项更改为程序中默认加载，后续新的选配功能需要在程序中增加，因为测试安装包无法更新Parameter的文件夹,更新后会修改原来的值
        /// </summary>
        private void ReloadpermissionsParameter()
        {
            ReloadpermissionsParameter("8/12inch尺寸防呆");
            ReloadpermissionsParameter("C/T清洁");
            ReloadpermissionsParameter("S/T清洁");
            ReloadpermissionsParameter("边缘识别");
            ReloadpermissionsParameter("电阻率监控");
            ReloadpermissionsParameter("Frame ID reader");
            ReloadpermissionsParameter("切割水药液");
            ReloadpermissionsParameter("AI刀痕检测");
            ReloadpermissionsParameter("平台保湿帘");
            ReloadpermissionsParameter("夹爪气缸状态监控");
            ReloadpermissionsParameter("清洗区ESD侦测");
            ReloadpermissionsParameter("清洗二流体气压监测");
            ReloadpermissionsParameter("自制主轴");
            ReloadpermissionsParameter("高压清洗");
            ReloadpermissionsParameter("二氧化碳发泡机");
        }

        /// <summary>
        /// 单项选配功能的确认,仅添加缓存，后续人员修改值会通过保存按钮写入文件
        /// </summary>
        /// <param name="itemName">功能项目名</param>
        private void ReloadpermissionsParameter(string itemName)
        {
            if (ManufacturerParameter.PermissionsItem == null)
            {
                ManufacturerParameter.PermissionsItem = new PermissionsParameter();
            }

            if (ManufacturerParameter.PermissionsItem.Item.Permissions.Count(i => i.ItemName.Equals(itemName)) == 0)
            {
                ManufacturerParameter.PermissionsItem.Item.Permissions.Add(new PermissionsItem() { ItemName = itemName, Enabled = false });
            }
        }


        /// <summary>
        /// 通过类型获取平台参数
        /// </summary>
        /// <typeparam name="T">参数类型</typeparam>
        /// <returns>参数</returns>
        public T GetParameter<T>()
            where T : IParameter
        {
            return this._paraService.GetParameter<T>();
        }

        public T GetParameter<T>(T parameter)
            where T : IParameter
        {
            return this._paraService.GetParameter<T>(parameter);
        }

        /// <summary>
        /// 更新配方参数
        /// </summary>
        /// <typeparam name="T">配方参数类型</typeparam>
        /// <param name="recipeParameter">配方参数</param>
        /// <exception cref="Exception">设定的参数类型不应该是带索引类型</exception>
        public void UpdateRecipeParameter<T>(T recipeParameter)
            where T : IRecipeParameter
        {
            Type type = recipeParameter.GetType();
            var propertiesInfos = this.GetType().GetProperties();
            foreach (var propertyInfo in propertiesInfos)
            {
                if (propertyInfo.PropertyType == type)
                {
                    //非索引属性
                    if (propertyInfo.GetIndexParameters().Length == 0)
                    {
                        propertyInfo.SetValue(this, recipeParameter);
                    }
                    else
                    {
                        throw new Exception("void UpdateRecipeParameter<T>(T recipeParameter)目前未包含索引属性处理！");
                    }

                }
            }
        }

        /// <summary>
        /// 更新参数
        /// </summary>
        /// <param name="parameter">参数</param>
        /// <exception cref="Exception">设定的参数类型不应该是带索引类型</exception>
        public void UpdateParameter(IParameter parameter)
        {
            Type type = parameter.GetType();
            var propertiesInfos = this.GetType().GetProperties();
            foreach (var propertyInfo in propertiesInfos)
            {
                if (propertyInfo.PropertyType == type)
                {
                    //非索引属性
                    if (propertyInfo.GetIndexParameters().Length == 0)
                    {
                        var propertyValue = propertyInfo.GetValue(this) as IParameter;

                        propertyValue.Copy(parameter);
                        //propertyValue.Copy(GetParameter(propertyValue));
                    }
                    else
                    {
                        throw new Exception("void UpdateParameter(IParameter parameter)目前未包含索引属性处理！");
                    }

                }
            }
        }

        /// <summary>
        /// 初始化轴位置轴速度页面轴分组参数
        /// </summary>
        /// <param name="axisPositionGroups">轴分组</param>
        private void AxisGroupInit(ObservableCollection<AxisPositionGroup> axisPositionGroups)
        {
            AxisPositionGroup item1 = new AxisPositionGroup()
            {
                GroupName = "电梯-升降轴与上手臂Z轴",
                Positions = new ObservableCollection<AxisPositionItem>()
                {
                    new AxisPositionItem() { AxisId = 0, TrigId = 1, Speed = -1, Name = "料盒检料位", AxisName = "料盒升降轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 0, TrigId = 2, Speed = -1, Name = "料盒UV位", AxisName = "料盒升降轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 2, TrigId = 1, Speed = -1, Name = "上手臂待机位", AxisName = "上手臂Z", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 2, TrigId = 2, Speed = -1, Name = "上手臂规整取放料位", AxisName = "上手臂Z", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 2, TrigId = 3, Speed = -1, Name = "上手臂切割台取放料位", AxisName = "上手臂Z", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                },
            };

            AxisPositionGroup item2 = new AxisPositionGroup();
            item2.GroupName = "电梯-下手臂X轴";

#if SDC_1D

            item2.Positions = new ObservableCollection<AxisPositionItem>()
                {
                    new AxisPositionItem() { AxisId = 3, TrigId = 2, Speed = -1, Name = "下手臂X轴清洗取放料位", AxisName = "下手臂X", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 3, TrigId = 3, Speed = -1, Name = "下手臂X轴切割取放料位", AxisName = "下手臂X", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                };

#else

            item2.Positions = new ObservableCollection<AxisPositionItem>()
                {
                    new AxisPositionItem() { AxisId = 3, TrigId = 1, Speed = -1, Name = "下手臂X轴料盒取料待机位", AxisName = "下手臂X", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 3, TrigId = 2, Speed = -1, Name = "下手臂X轴清洗取放料位", AxisName = "下手臂X", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 3, TrigId = 3, Speed = -1, Name = "下手臂X轴切割取放料位", AxisName = "下手臂X", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 3, TrigId = 4, Speed = -1, Name = "下手臂X轴料盒取料位", AxisName = "下手臂X", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 3, TrigId = 5, Speed = -1, Name = "下手臂X轴UV及检查层取料位", AxisName = "下手臂X", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 3, TrigId = 6, Speed = -1, Name = "下手臂X轴拉料推送位", AxisName = "下手臂X", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                };

#endif

            AxisPositionGroup item3 = new AxisPositionGroup()
            {
                GroupName = "规整",
                Positions = new ObservableCollection<AxisPositionItem>()
                {
                    new AxisPositionItem() { AxisId = 1, TrigId = 0, Speed = -1, Name = "规整轴零点位", AxisName = "规整轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 1, TrigId = 1, Speed = -1, Name = "规整轴拉料位", AxisName = "规整轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 1, TrigId = 2, Speed = -1, Name = "规整轴回料位", AxisName = "规整轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 1, TrigId = 3, Speed = -1, Name = "规整轴夹紧位", AxisName = "规整轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                },
            };

            AxisPositionGroup item4 = new AxisPositionGroup()
            {
                GroupName = "载台-Theta轴与X轴",
                Positions = new ObservableCollection<AxisPositionItem>()
                {
                    new AxisPositionItem() { AxisId = 7, TrigId = 1, Speed = -1, Name = "Theta轴上下料位", AxisName = "Theta", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "°" },
                    new AxisPositionItem() { AxisId = 8, TrigId = 1, Speed = -1, Name = "X轴上下料位", AxisName = "X", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                },
            };

            AxisPositionGroup item5 = new AxisPositionGroup()
            {
                GroupName = "载台-Y轴与Z轴",
                Positions = new ObservableCollection<AxisPositionItem>()
                {
                    new AxisPositionItem() { AxisId = 9, TrigId = 0, Speed = -1, Name = "Y1轴原点偏移", AxisName = "Y1", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 10, TrigId = 0, Speed = -1, Name = "Y2轴原点偏移", AxisName = "Y2", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 11, TrigId = 0, Speed = -1, Name = "Z1轴原点偏移", AxisName = "Z1", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 12, TrigId = 0, Speed = -1, Name = "Z2轴原点偏移", AxisName = "Z2", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                },
            };

            AxisPositionGroup item6 = new AxisPositionGroup()
            {
                GroupName = "清洗",
                Positions = new ObservableCollection<AxisPositionItem>()
                {
                    new AxisPositionItem() { AxisId = 13, TrigId = 0, Speed = -1, Name = "清洗旋转轴原点偏移", AxisName = "清洗Theta", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 14, TrigId = 0, Speed = -1, Name = "清洗摆臂轴原点偏移", AxisName = "清洗摆臂轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                },
            };

            AxisPositionGroup item7 = new AxisPositionGroup()
            {
                GroupName = "电梯-下手臂Z轴",
                Positions = new ObservableCollection<AxisPositionItem>()
                {
                    new AxisPositionItem() { AxisId = 4, TrigId = 1, Speed = -1, Name = "下手臂Z轴载台取放料待机位", AxisName = "下手臂Z", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 4, TrigId = 2, Speed = -1, Name = "下手臂Z轴导轨夹料位", AxisName = "下手臂Z", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 4, TrigId = 3, Speed = -1, Name = "下手臂Z轴导轨取放料位", AxisName = "下手臂Z", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 4, TrigId = 4, Speed = -1, Name = "下手臂Z轴切割载台取放料位", AxisName = "下手臂Z", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 4, TrigId = 5, Speed = -1, Name = "下手臂Z轴清洗载台取放料位", AxisName = "下手臂Z", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                },
            };

            AxisPositionGroup item8 = new AxisPositionGroup()
            {
                GroupName = "电梯-取料手臂轴",
                Positions = new ObservableCollection<AxisPositionItem>()
                {
                    new AxisPositionItem() { AxisId = 15, TrigId = 0, Speed = -1, Name = "取料手臂轴原点偏移", AxisName = "取料手臂轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 15, TrigId = 1, Speed = -1, Name = "取料手臂轴取料缓存位置", AxisName = "取料手臂轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 15, TrigId = 2, Speed = -1, Name = "取料手臂轴取料位置", AxisName = "取料手臂轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 15, TrigId = 3, Speed = -1, Name = "取料手臂轴扫码位置", AxisName = "取料手臂轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 15, TrigId = 4, Speed = -1, Name = "取料手臂轴拉料推送到位", AxisName = "取料手臂轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                    new AxisPositionItem() { AxisId = 15, TrigId = 5, Speed = -1, Name = "取料手臂轴UV及检查层取料位置", AxisName = "取料手臂轴", MinPos = 0, MaxPos = 1000, MinSpeed = 1, MaxSpeed = 300, Unit = "mm" },
                },
            };

            axisPositionGroups.Add(item1);
            axisPositionGroups.Add(item2);
            axisPositionGroups.Add(item3);
            axisPositionGroups.Add(item4);
            axisPositionGroups.Add(item5);
            axisPositionGroups.Add(item6);
            axisPositionGroups.Add(item7);

#if SDC_1D
            axisPositionGroups.Add(item8);
#endif

        }

    }
}
