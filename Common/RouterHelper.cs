using MaxwellControl.Language;
using MaxwellFramework.Common;
using MaxwellFramework.Core.Common;
using MXSDC2023.UIComponent.HomePage.ViewModel;
using Stylet;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Common
{
    /// <summary>
    /// 静态路由跳转类
    /// </summary>
    public static class RouterHelper
    {
        private static IRouter _router = IoC.Get<IRouter>();

        /// <summary>
        /// 脚部显示
        /// </summary>
        public static FootViewModel FootVM;

        /// <summary>
        /// 主菜单
        /// </summary>
        public static string Home { get; private set; } = "Home";

        #region 全自动操作

        /// <summary>
        /// 全自动切割 (1.0)
        /// </summary>
        public static string FullAutoCut { get; private set; } = "AutoCutStandByView";

        /// <summary>
        /// 晶片盒状况
        /// </summary>
        public static string WaferBoxCondition { get; private set; } = "WaferBoxCondition";

        /// <summary>
        /// 全自动切割 (1.1)
        /// </summary>
        public static string AutoCutStart { get; private set; } = "AutoCutStartUpView";

        /// <summary>
        /// 料片检测
        /// </summary>
        public static string InspectWafer { get; private set; } = "InspectWaferView";

        /// <summary>
        /// 全自动状态 (1.2)
        /// </summary>
        public static string FullAutoStatus { get; private set; } = "FullAutoStatusView";

        /// <summary>
        /// 退出全自动
        /// </summary>
        public static string AbortFullAuto { get; private set; } = "AbortFullAutoProcessView";

        /// <summary>
        /// BBD离线报警处理界面
        /// </summary>
        public static string BBDOfflineHandleView { get; private set; } = "BBDOfflineHandlerView";

        /// <summary>
        /// BBD采集卡掉线报警处理界面
        /// </summary>
        public static string SamplingCardOfflineHandlerView { get; private set; } = "SamplingCardOfflineHandlerView";

        #endregion

        #region 手动操作

        /// <summary>
        /// 手动操作
        /// </summary>
        public static string ManualOperationHome { get; private set; } = "ManualOperationHome";

        /// <summary>
        /// 手动对准
        /// </summary>
        public static string ManualAlignment { get; private set; } = "ManualAlignment";

        /// <summary>
        /// 自动切割 (2.4)
        /// </summary>
        public static string AutoCut { get; private set; } = "AutoCutting";

        /// <summary>
        /// 切割状态
        /// </summary>
        public static string CutStatus { get; private set; } = "CuttingStatus";

        /// <summary>
        /// 切割状态2
        /// </summary>
        public static string CutStatus2 { get; private set; } = "CuttingStatus2";

        /// <summary>
        /// 暂停校正
        /// </summary>
        public static string PauseCalib { get; private set; } = "PauseCalibration";

        /// <summary>
        /// 暂停校正2
        /// </summary>
        public static string PauseCalib2 { get; private set; } = "PauseCalibration2";

        /// <summary>
        /// 半自动切割 (2.5)
        /// </summary>
        public static string SemiAutoCut { get; private set; } = "SemiAutoCutting";

        /// <summary>
        /// 单向对准 (2.5.4)
        /// </summary>
        public static string UnidirectAlign { get; private set; } = "UnidirectionalAlignment";

        /// <summary>
        /// 自动对准显示界面
        /// </summary>
        public static string AutoAlignVision { get; private set; } = "AutoAlignVisionView";

        /// <summary>
        /// 目标识别验证界面
        /// </summary>
        public static string AlignVertifyVision { get; private set; } = "AlignVertifyVision";

        #endregion

        #region 切割参数

        /// <summary>
        /// 配方列表
        /// </summary>
        public static string RecipeList { get; private set; } = "PageRecipe";

        /// <summary>
        /// 配方删除
        /// </summary>
        public static string RecipeDelete { get; private set; } = "RecipeDelete";

        /// <summary>
        /// 切割参数
        /// </summary>
        public static string RecipeInfo { get; private set; } = "RecipeInfo";

        /// <summary>
        /// 切割参数2
        /// </summary>
        public static string RecipeInfo2 { get; private set; } = "RecipeInfo2";

        /// <summary>
        /// 对准参数
        /// </summary>
        public static string SemiAlignPara { get; private set; } = "SemiAlignParaRecipe";

        /// <summary>
        /// 清洗参数
        /// </summary>
        public static string CleaningParam { get; private set; } = "CleaningParameter";

        /// <summary>
        /// 辅助步进参数
        /// </summary>
        public static string Sub_Index { get; private set; } = "Sub_Index";

        /// <summary>
        /// 预切割
        /// </summary>
        public static string PreCutParam { get; private set; } = "PreCutParam";

        /// <summary>
        /// 刀痕检测参数
        /// </summary>
        public static string KerfCheck { get; private set; } = "KerfCheck";

        /// <summary>
        /// 刀痕检测参数2
        /// </summary>
        public static string KerfCheck2 { get; private set; } = "KerfCheck2";

        /// <summary>
        /// 镭痕检测
        /// </summary>
        public static string LGKerfCheck { get; private set; } = "LGKerfCheck";

        #endregion

        #region 刀片维护

        /// <summary>
        /// 刀片维护
        /// </summary>
        public static string BladeMaintHome { get; private set; } = "BladeMaintenanceHome";

        /// <summary>
        /// 刀片更换
        /// </summary>
        public static string BladeReplace { get; private set; } = "SDCPageBladeReplacementMaintance";

        /// <summary>
        /// BBD调整
        /// </summary>
        public static string BBDMaint { get; private set; } = "BladeBBDMaintance";

        /// <summary>
        /// 刀片信息库
        /// </summary>
        public static string BladeDataBase { get; private set; } = "SDCPageBladeSelectionMaintance";

        /// <summary>
        /// 测高选择页
        /// </summary>
        public static string AltimetryHome { get; private set; } = "SDCPageBladeAltimetryMaintance";

        /// <summary>
        /// 非接触测高
        /// </summary>
        public static string NonContactAltimetry { get; private set; } = "SDCPageBladeNonContactAltimetryMaintance";

        /// <summary>
        /// 工作台测高
        /// </summary>
        public static string ContactAltimetry { get; private set; } = "SDCPageBladeContactAltimetryMaintance";

        /// <summary>
        /// 传感器位置校准测高
        /// </summary>
        public static string SensorAltimetry { get; private set; } = "SDCPageBladeSensorAltimetryMaintance";

        /// <summary>
        /// 磨刀台测高
        /// </summary>
        public static string SharpenAltimetry { get; private set; } = "SDCPageBladeSharpeningAltimetryMaintance";

        /// <summary>
        /// 磨刀程式列表
        /// </summary>
        public static string SharpenFormulaList { get; private set; } = "SDCPageBladeSharpeningProgramListMaintance";

        /// <summary>
        /// 磨刀程式
        /// </summary>
        public static string SharpenFormula { get; private set; } = "SDCPageBladeSharpeningProgramMaintance";

        /// <summary>
        /// 磨刀状态
        /// </summary>
        public static string SharpenStart { get; private set; } = "SDCPageBladeSharpeningProgramStart";

        /// <summary>
        /// 磨刀暂停校准
        /// </summary>
        public static string SharpenPause { get; private set; } = "SDCPageBladeSharpeningProgramPauseAlign";

        /// <summary>
        /// 基准线校准 (4.5)
        /// </summary>
        public static string BaselineCalib { get; private set; } = "SDCBaselineCalibration";

        /// <summary>
        /// 基准线校准 (4.5.1)
        /// </summary>
        public static string BaselineCalibStart { get; private set; } = "BaselineCalibrationStart";

        /// <summary>
        /// 胶膜基准线校准 (4.5.6)
        /// </summary>
        public static string SheetBaselineCalib { get; private set; } = "SDCSheetBaselineCalibration";

        /// <summary>
        /// 胶膜基准线校准 (4.5.6.1)
        /// </summary>
        public static string SheetBaselineCalibStart { get; private set; } = "SheetBaselineCalibrationStart";

        /// <summary>
        /// 刀片信息
        /// </summary>
        public static string BladeInfo { get; private set; } = "SDCBladeInfo";

        /// <summary>
        /// NCS清洁
        /// </summary>
        public static string NCSClean { get; private set; } = "SDCNCSCleaning";

        #endregion

        #region 参数维护

        /// <summary>
        /// 参数维护
        /// </summary>
        public static string ParamMaintHome { get; private set; } = "ParameterSettingHome";

        /// <summary>
        /// 功能选择
        /// </summary>
        public static string FunctionSelect { get; private set; } = "FunctionSelection";

        /// <summary>
        /// 动作角度参数维护
        /// </summary>
        public static string ActionAngleParam { get; private set; } = "ActionAngleParam";

        /// <summary>
        /// 信号灯参数维护
        /// </summary>
        public static string LampParam { get; private set; } = "SignalLampParam";

        /// <summary>
        /// 水工艺参数
        /// </summary>
        public static string WaterParam { get; private set; } = "WaterTechniqueParam";

        /// <summary>
        /// 通用清洗参数
        /// </summary>
        public static string GeneralCleanParam { get; private set; } = "GeneralCleaningParam";

        /// <summary>
        /// 选配功能
        /// </summary>
        public static string OptionalFunction { get; private set; } = "OptionalFunction";

        /// <summary>
        /// 用户权限设置
        /// </summary>
        public static string UserRight { get; private set; } = "UserRight";

        /// <summary>
        /// 用户权限设置 - 目录界面
        /// </summary>
        public static string UserRightDirectory { get; private set; } = "UserRightDirectory";

        /// <summary>
        /// 用户权限设置 - 功能界面
        /// </summary>
        public static string UserRightFunction { get; private set; } = "UserRightFunction";

        /// <summary>
        /// 用户设定参数1
        /// </summary>
        public static string UserSetting { get; private set; } = "UserSetting";

        /// <summary>
        /// 用户设定参数2
        /// </summary>
        public static string UserSetting2 { get; private set; } = "UserSetting2";

        /// <summary>
        /// 用户设定参数3
        /// </summary>
        public static string UserSetting3 { get; private set; } = "UserSetting3";

        /// <summary>
        /// 预切割列表
        /// </summary>
        public static string PreCutList { get; private set; } = "PreCutList";

        /// <summary>
        /// 测高参数
        /// </summary>
        public static string AltimetryParam { get; private set; } = "HeightMeasureParam";

        #endregion

        #region 设备维护

        /// <summary>
        /// 设备维护
        /// </summary>
        public static string EQPMaintHome { get; private set; } = "EquipmentMaintenanceHome";

        /// <summary>
        /// 料盒设置
        /// </summary>
        public static string CassetteParam { get; private set; } = "CassetteParam";

        /// <summary>
        /// 尺寸切换
        /// </summary>
        public static string SizeSwitch { get; private set; } = "SizeSwitch";

        /// <summary>
        /// 焦距维护
        /// </summary>
        public static string FocusMaint { get; private set; } = "FocusMaintenance";

        /// <summary>
        /// 轴位置
        /// </summary>
        public static string AxisPos { get; private set; } = "AxisPosition";

        /// <summary>
        /// 轴速度
        /// </summary>
        public static string AxisVel { get; private set; } = "AxisVelocity";

        /// <summary>
        /// 气压阈值
        /// </summary>
        public static string PressureThreshold { get; private set; } = "PressureThreshold";

        /// <summary>
        /// 温度阈值
        /// </summary>
        public static string TEMPThreshold { get; private set; } = "TemperatureThreshold";

        /// <summary>
        /// 水流量
        /// </summary>
        public static string WaterDischarge { get; private set; } = "WaterDischarge";

        /// <summary>
        /// 相机标定
        /// </summary>
        public static string CameraCalib { get; private set; } = "SDCCameraCalib";

        /// <summary>
        /// 相机标定
        /// </summary>
        public static string LightController { get; private set; } = "LightController";

        /// <summary>
        /// 磨刀台更换
        /// </summary>
        public static string SharpenTableReplace { get; private set; } = "SharpeningTableReplace";

        #endregion

        #region 工程维护

        /// <summary>
        /// 工程维护
        /// </summary>
        public static string ProjectMaintHome { get; private set; } = "ProjectMaintenanceHome";

        /// <summary>
        /// IO维护
        /// </summary>
        public static string IOMaint { get; private set; } = "IOMaintance";

        /// <summary>
        /// 轴操作
        /// </summary>
        public static string AxisOperation { get; private set; } = "AxisOperation";

        /// <summary>
        /// 端面修整列表
        /// </summary>
        public static string EndFaceList { get; private set; } = "EndFaceRepairList";

        /// <summary>
        /// 端面修整
        /// </summary>
        public static string EndFace { get; private set; } = "EndFaceRepair";

        /// <summary>
        /// 修整状态
        /// </summary>
        public static string EndFaceStatus { get; private set; } = "RepairStatus";

        /// <summary>
        /// CIM
        /// </summary>
        public static string CimTest { get; private set; } = "CimTest";

        /// <summary>
        /// IO状态
        /// </summary>
        public static string IOStatus { get; private set; } = "IOStatus";

        /// <summary>
        /// 设备参数1
        /// </summary>
        public static string EQPParam { get; private set; } = "EquipmentParam";

        /// <summary>
        /// 设备参数2
        /// </summary>
        public static string EQPParam2 { get; private set; } = "EquipmentParam2";

        /// <summary>
        /// 设备参数3
        /// </summary>
        public static string EQPParam3 { get; private set; } = "EquipmentParam3";

        /// <summary>
        /// 参数阈值设定
        /// </summary>
        public static string ParamThresholdSet { get; private set; } = "ParamThresholdSetting";

        #endregion

        #region 制造商维护

        /// <summary>
        /// 制造商维护
        /// </summary>
        public static string MFRMaintHome { get; private set; } = "ManufacturerMaintenanceHome";

        /// <summary>
        /// 轴参数设定
        /// </summary>
        public static string AxisParamSet { get; private set; } = "AxisParamSetting";

        /// <summary>
        /// 激光干涉仪
        /// </summary>
        public static string LaserInterferometer { get; private set; } = "LaserInterferometer";

        /// <summary>
        /// 轴位置修正
        /// </summary>
        public static string AxisPosCorrect { get; private set; } = "AxisPositionCorrection";

        /// <summary>
        /// 扭力设定
        /// </summary>
        public static string TorqueSet { get; private set; } = "TorqueSetting";

        /// <summary>
        /// BBD测试
        /// </summary>
        public static string BBDTest { get; private set; } = "BBDTest";

        /// <summary>
        /// 选配功能
        /// </summary>
        public static string MFRMaintOptionalFunction { get; private set; } = "ManufacturerMaintenanceOptionalFunction";

        /// <summary>
        /// Z轴重复定位
        /// </summary>
        public static string ZAxisRepeatPos { get; private set; } = "ZAxisRepeatedPosition";

        /// <summary>
        /// 气缸示教
        /// </summary>
        public static string CylinderTeach { get; private set; } = "CylinderTeaching";

        /// <summary>
        /// 切割精度验证
        /// </summary>
        public static string AccuracyVerify { get; private set; } = "AccuracyVerify";

        /// <summary>
        /// 多段自动磨刀
        /// </summary>
        public static string MuliSegAutoDressView { get; private set; } = "MuliSegAutoDressView";

        #endregion

        #region 报警处理

        /// <summary>
        /// 故障排除 (对准)
        /// </summary>
        public static string AlignHandler { get; private set; } = "AlignAlarmHandler";

        /// <summary>
        /// 固定扫码枪扫描失败
        /// </summary>
        public static string BarcodeScanHandler { get; private set; } = "BarcodeScanAlarmHandler";

        /// <summary>
        /// 故障排除 (料盒不在位)
        /// </summary>
        public static string CassetteHandler { get; private set; } = "CassetteAlarmHandler";

        /// <summary>
        /// 故障排除 (洗净)
        /// </summary>
        public static string CleanHandler { get; private set; } = "CleanAlarmHandler";

        /// <summary>
        /// 故障排除 (自动测高)
        /// </summary>
        public static string AutoAltimetryHandler { get; private set; } = "HeightGaugeAlarmHandler";

        /// <summary>
        /// 故障排除 (刀痕检测)
        /// </summary>
        public static string KerfCheckHandler { get; private set; } = "KerfCheckAlarmHandler";

        /// <summary>
        /// 故障排除 (上料吸片异常)
        /// </summary>
        public static string LoadBeforeHandler { get; private set; } = "LoadBeforeAlarmHandler";

        /// <summary>
        /// 故障排除 (搬运)
        /// </summary>
        public static string TransportHander { get; private set; } = "TransportAlarmHander";

        /// <summary>
        /// 故障排除 (紫外线照射)
        /// </summary>
        public static string UVHandler { get; private set; } = "UVAlarmHandler";

        /// <summary>
        /// 故障排除 (刀片破损)
        /// </summary>
        public static string BladeBreakHandle { get; private set; } = "BladeBreakageHandle";

        /// <summary>
        /// 故障排除 (自动磨刀报警)
        /// </summary>
        public static string SharpenHandle { get; private set; } = "SharpenAlarmHandle";

        /// <summary>
        /// 故障排除（刀片寿命）
        /// </summary>
        public static string BladeExpiredHandle { get; private set; } = "BladeExpiredHandle";

        /// <summary>
        /// 故障排除 (拉送料异常)
        /// </summary>
        public static string PushHandler { get; private set; } = "PushAlarmHandler";

        /// <summary>
        /// 料片检查
        /// </summary>
        public static string WaferInspectHandle { get; private set; } = "WaferInspectionAlarmHandle";

        /// <summary>
        /// 相机连接异常
        /// </summary>
        public static string CameraError { get; private set; } = "CameraErrorHandle";

        /// <summary>
        /// 测高异常
        /// </summary>
        public static string HeightGaugeError { get; private set; } = "HeightGaugeAlarmHandler";

        #endregion

        #region 暂停界面

        /// <summary>
        /// 暂停校准
        /// </summary>
        public static string CutPause { get; private set; } = "CutPauseView";

        /// <summary>
        /// 暂停校准2
        /// </summary>
        public static string CutPause2 { get; private set; } = "CutPause2View";

        /// <summary>
        /// 刀痕检测参数1
        /// </summary>
        public static string PauseKerfParam1 { get; private set; } = "PauseKerfParameter1View";

        /// <summary>
        /// 刀痕检测参数2
        /// </summary>
        public static string PauseKerfParam2 { get; private set; } = "PauseKerfParameter2View";

        /// <summary>
        /// 刀痕检测参数3
        /// </summary>
        public static string PauseKerfParam3 { get; private set; } = "PauseKerfParameter3View";

        /// <summary>
        /// 自动磨刀暂停
        /// </summary>
        public static string AutoSharpenPause { get; private set; } = "AutoSharpenPauseView";

        /// <summary>
        /// 刀痕检测参数4
        /// </summary>
        public static string PauseKerfParam4 { get; private set; } = "PauseKerfParameter4View";

        /// <summary>
        /// 镭痕检测参数1
        /// </summary>
        public static string LaserGrovingParam1 { get; private set; } = "LaserGrovingParam1View";

        /// <summary>
        /// 镭痕检测参数2
        /// </summary>
        public static string LaserGrovingParam2 { get; private set; } = "LaserGrovingParam2View";

        #endregion

        #region 行业平台

        /// <summary>
        /// 低倍目标确定
        /// </summary>
        public static string SemiLowAngleAlign { get; private set; } = "SemiFrameLowAngleAlignTeachView";

        /// <summary>
        /// 高倍目标确定
        /// </summary>
        public static string SemiHighAngleAlign { get; private set; } = "SemiFrameHighAngleAlignTeachView";

        /// <summary>
        /// 高倍切割道调整
        /// </summary>
        public static string SemiStreetAlign { get; private set; } = "SemiFrameStreetAlignTeachView";

        /// <summary>
        /// 对焦
        /// </summary>
        public static string SemiAutoFocus { get; private set; } = "SemiFrameAutoFocus";

        /// <summary>
        /// 尺寸测量(5.4)
        /// </summary>
        public static string SemiStepMeasure { get; private set; } = "SemiFrameStepMeasureView";

        /// <summary>
        /// 视窗调整
        /// </summary>
        public static string SemiWindowAdjust { get; private set; } = "SemiFrameTargetWindowAdjust";

        /// <summary>
        /// 光量调整
        /// </summary>
        public static string SemiVisionConfig { get; private set; } = "SemiFrameVisionConfig";

        /// <summary>
        /// 对准参数
        /// </summary>
        public static string SemiAlignParaRecipe { get; private set; } = "SemiAlignParaRecipe";

        /// <summary>
        /// 厚度测量
        /// </summary>
        public static string SemiThicknessMeasure { get; private set; } = "SemiThicknessMeasure";

        #endregion

        #region 报警日志

        /// <summary>
        /// 日志
        /// </summary>
        public static string Logger { get; private set; } = "LoggerTitle";

        /// <summary>
        /// 报警分析界面
        /// </summary>
        public static string Alarm { get; private set; } = "AlarmAnalysis";

        /// <summary>
        /// 当前底面菜单栏显示View
        /// </summary>
        public static DirectViewType CurrentDirectView { get; private set; } = DirectViewType.None;

        #endregion

        #region Fields

        private static string _currentPushPageName = string.Empty;

        private static ConcurrentQueue<string> _pushPageNameQueue = new ConcurrentQueue<string>();

        #endregion

        /// <summary>
        /// 刷新底面菜单栏显示View
        /// </summary>
        public static void InitialCurrentDirectView()
        {
            if (CurrentDirectView != DirectViewType.None)
            {
                CurrentDirectView = DirectViewType.None;
                IoC.Get<IEventAggregator>().Publish(new InitialDirectViewEventArgs());
            }
        }

        /// <summary>
        /// 更改底面菜单栏显示View
        /// </summary>
        /// <param name="view"></param>
        public static void ChangeCurrentDirectView(DirectViewType view)
        {
            CurrentDirectView = view;
        }

        /// <summary>
        /// 页面跳转Jump方法
        /// </summary>
        /// <param name="toPage">目标页面</param>
        /// <param name="args">参数</param>
        public static void Jump(string toPage, params object[] args)
        {
            IoC.Get<CommonInfo>().PageName = toPage;

            _router.Jump("/" + LangGet.GetMessage(toPage), args);
        }

        private static ConcurrentStack<string> _pageNames = new ConcurrentStack<string>();

        /// <summary>
        /// 页面跳转Push方法
        /// </summary>
        /// <param name="toPage">目标页面</param>
        /// <param name="args">参数</param>
        public static void Push(string toPage, params object[] args)
        {
            Jump(toPage, args);
        }

        /// <summary>
        /// 无法判定源界面的跳转方法
        /// </summary>
        /// <param name="toPage">目标页面</param>
        /// <param name="args">参数</param>
        public static void JumpNoneSource(string toPage, params object[] args)
        {
            IoC.Get<IRouter>().Push(toPage, args);
        }

        /// <summary>
        /// Push进入的返回方法
        /// </summary>
        public static void GoBack()
        {
            _router.JumpGoBack();
        }

        /// <summary>
        /// 无法确认原页面的跳转方法
        /// </summary>
        /// <param name="toPage">目标页面</param>
        /// <param name="args">参数</param>
        public static void GoTo(string toPage, params object[] args)
        {
            IoC.Get<CommonInfo>().PageName = toPage;

            _router.Jump("/" + LangGet.GetMessage(toPage), args);
        }

        /// <summary>
        /// 无法确认原页面的返回方法
        /// </summary>
        public static void GoToPre()
        {
            _router.JumpGoBack();
        }

        /// <summary>
        /// 是否是从配方界面进入
        /// </summary>
        public static string PageNameJumpInRecipe = "";

        /// <summary>
        /// 跳转报警页面的页面
        /// </summary>
        public static string PageNameJumpInAlarm = "";

        public static string GetSelectedPageName()
        {
            Router router = _router as Router;
            return router.Main.SelectedPage.LangName;
        }

        /// <summary>
        /// 流程开始前的界面
        /// </summary>
        public static string PageNameBeforeStart = "";

    }

}
