using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models
{
    /// <summary>
    /// 报警路由特性
    /// </summary>
    [AttributeUsage( AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
    public class AlarmRouterAttribute: Attribute
    {
        /// <summary>
        /// 目标页面
        /// </summary>
        public string RoutePath { get; private set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="viewName">页面名称</param>
        public AlarmRouterAttribute(string viewName)
        {
            this.RoutePath = viewName;
        }
    }

    /// <summary>
    /// 报警类型
    /// </summary>
    public enum EAlarmType : int
    {
        /// <summary>
        /// 载台移动到上料位失败
        /// </summary>
        [AlarmRouter("TransportAlarmHander")]
        MoveToLoadPosition = 0,

        /// <summary>
        /// 载台移动到下料位失败
        /// </summary>
        [AlarmRouter("AlarmCommon1")]
        MoveToUnloadPosition,

        /// <summary>
        /// 平台未锁定
        /// </summary>
        StageUnlock = 4,

        /// <summary>
        /// 平台真空检测失败
        /// </summary>
        StageNotHasWaferWhenUnloadStart,

        /// <summary>
        /// Z1切痕识别失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        KerfCheckFail,

        /// <summary>
        /// 晶圆厚度偏差值过大
        /// </summary>
        WaferThicknessError,

        /// <summary>
        /// Target检测失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        TargetCheckFail,

        /// <summary>
        /// 请求上料信号设置失败
        /// </summary>
        SetOrResetSignal,

        /// <summary>
        /// 发送触发位置失败，请检查驱动器连接
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        AutoFocusSendTriggerPosFail,

        /// <summary>
        /// 切痕自动对焦失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        KerfAutoFocusRunFail,

        /// <summary>
        /// 自动聚焦图片数量错误，未使用
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        AutoFocusIamgeNumError,

        /// <summary>
        /// 自动对焦图像处理失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        AutoFocusVisionFail,

        /// <summary>
        /// 相机曝光参数设置失败对位过程中
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AlignSetExposureFail,

        /// <summary>
        /// 相机增益参数设置失败对位过程中
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AlignSetGainFail,

        /// <summary>
        /// 相机光源打开失败
        /// </summary>
        //[AlarmRouter("AlignAlarmHandler")]
        SetLightFail,

        /// <summary>
        /// 移动到对焦位置失败
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        MoveToFocusPosition,

        /// <summary>
        /// 计算晶圆中心误差过大！请重新矫正
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        WaferCenterDataError,

        /// <summary>
        /// 粗相机移动到拍照点失败
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        MoveToLowPointPosition,

        /// <summary>
        /// 粗相机Mark识别失败
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AngleLowPatternFail,

        /// <summary>
        /// 取消手动重试，未使用
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AfterManualRetryCancel,

        /// <summary>
        /// 低倍角度调整失败
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AngleLowAdjustFail,

        /// <summary>
        /// 低倍角度调整超时
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AngleLowAdjustCountTimeout,

        /// <summary>
        /// 精相机识别失败
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AngleHighPatternFail,

        /// <summary>
        /// 精相机移动到拍照点失败
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        MoveToHighPointPosition,

        /// <summary>
        /// 载台转动到CH对应角度失败
        /// </summary>
        [AlarmRouter("CutPauseView")]
        TurnToChannelFail,

        /// <summary>
        /// 到位失败
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        ApproachPointFail,

        /// <summary>
        /// 到位超时
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        ApproachPointCountTimeout,

        /// <summary>
        /// 高倍角度调整失败
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AngleHighAdjustFail,

        /// <summary>
        /// 高倍角度调整超时
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AngleHighAdjustCountTimeout,

        /// <summary>
        /// 步进确认失败
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        StepConfirmError,

        /// <summary>
        /// 首刀确认失败
        /// </summary>
        FirstCutlineConfirmFail,

        /// <summary>
        /// Z1移动到切痕检测点失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        MoveToKerfCheckPositionFail,

        /// <summary>
        /// 流程停止报警
        /// </summary>
        ProcessStopAlarm,

        /// <summary>
        /// 紧急通知触发
        /// </summary>
        [AlarmRouter("CutPauseView")]
        EMOClick,

        /// <summary>
        /// 切割错误
        /// </summary>
        CutError,

        /// <summary>
        /// 中心偏移报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("中心偏移报警")]
        CenterOffsetLimit,

        /// <summary>
        /// 无崩边最大宽度报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("无崩边最大宽度报警")]
        MaxKerfWidthWithoutChippingLimit,

        /// <summary>
        /// 无崩边最小宽度报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("无崩边最小宽度报警")]
        MinKerfWidthWithoutChippingLimit,

        /// <summary>
        /// 带崩边刀痕宽度报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("带崩边刀痕宽度报警")]
        MaxKerfWidthWithChippingLimit,

        /// <summary>
        /// 中心线报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("中心线报警")]
        MaxKerfCenterChippDistanceLimit,

        /// <summary>
        /// chipping尺寸报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("chipping尺寸报警")]
        MaxChippSizeLimit,

        /// <summary>
        /// chipping面积报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("chipping面积报警")]
        CheckMaxChippAreaLimit,

        /// <summary>
        /// 料盒不在位报警
        /// </summary>
        [AlarmRouter("CassetteAlarmHandler")]
        NullMaterialBox,

        /// <summary>
        /// 切痕识别前自动对焦失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        AutoFocusCheckFailBeforeKerfCheck,

        /// <summary>
        /// Target识别前自动对焦失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        AutoFocusCheckFailBeforeTargetCheck,

        /// <summary>
        /// 切割停止
        /// </summary>
        CutStopAlarm,

        /// <summary>
        /// 刀片错误报警
        /// </summary>
        CutErrorAlarm,

        /// <summary>
        /// 刀片寿命报警
        /// </summary>
        [AlarmRouter("BladeExpiredHandle")]
        BladerScrapAlarm,

        /// <summary>
        /// Z1子磨刀台已用完
        /// </summary>
        [AlarmRouter("SharpenAlarmHandle")]
        SubCTBladerSharpenAlarm,

        /// <summary>
        /// 镭射痕检查失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        LGKerfCheckFail,

        /// <summary>
        /// 切痕检测自动聚焦结果校验异常失败，厚度偏移超过允许值
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        KerfAutoFocusCheckFail,

        /// <summary>
        /// 高倍角度模板未制作
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        HighAngleModelNotFind,

        /// <summary>
        /// 低倍角度模板未制作
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        LowAngleModelNotFind,

        /// <summary>
        /// 非接触式测高失败
        /// </summary>
        [AlarmRouter("HeightGaugeAlarmHandler")]
        NoTorchSetUpAlarm,

        /// <summary>
        /// Index检测
        /// </summary>
        [AlarmRouter("CutPauseView")]
        FirstThreeCheck,

        /// <summary>
        /// 转面角度超出阈值
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AngleConfimAlarm,

        /// <summary>
        /// 切割过程刀片状态异常报警
        /// </summary>
        [AlarmRouter("BladeBreakageHandle")]
        CuttingBladeBrokenAlarm,

        /// <summary>
        /// 磨刀过程刀片状态异常报警
        /// </summary>
        [AlarmRouter("BladeBreakageHandle")]
        SharpenBladeBrokenAlarm,

        /// <summary>
        /// Kerf检测得分报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        CheckKerfScoreFail,

        /// <summary>
        /// 磨耗量报警
        /// </summary>
        AbrasionCount,

        /// <summary>
        /// 清理切割数据异常
        /// </summary>
        ClearCutDataError,

        /// <summary>
        /// 角度调整异常
        /// </summary>
        AngleAdjustError,

        /// <summary>
        /// 切割暂停失败
        /// </summary>
        CutPauseError,

        /// <summary>
        /// Target偏移过大
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        TargetOffsetFail,

        /// <summary>
        /// 边缘识别移动到位失败
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        MoveToEdgePosition,

        /// <summary>
        /// 边缘识别重试次数过多异常
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        EdgePatternTimeout,

        /// <summary>
        /// WaferCSP直线拟合异常
        /// </summary>
        WaferLineFitError,

        /// <summary>
        /// BBD离线报警
        /// </summary>
        BBDOffLineError,

        /// <summary>
        /// 相机抓图异常
        /// </summary>
        [AlarmRouter("CameraErrorHandle")]
        SnapImageError,

        /// <summary>
        /// Kerf检查手动操作
        /// </summary>
        [AlarmRouter("CutPauseView")]
        KerfManualOperation,

        /// <summary>
        /// 子磨刀台吸真空异常
        /// </summary>
        [AlarmRouter("SharpenAlarmHandle")]
        SubCTVacuumAlarm,

        /// <summary>
        /// 首刀角度检查异常
        /// </summary>
        [AlarmRouter("CutPauseView")]
        FirstLineAngleAlarm,

        /// <summary>
        /// 主轴移动到安全位置异常
        /// </summary>
        MoveMainAxisSafePosAlarm,

        /// <summary>
        /// 对位流程中非预期异常
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        UnexpectedError,

        /// <summary>
        /// 搬运流程异常报警
        /// </summary>
        [AlarmRouter("TransportAlarmHander")]
        TransportAlarmCommon,

        /// <summary>
        /// 料盒不在位报警
        /// </summary>
        [AlarmRouter("CassetteAlarmHandler")]
        CassetteAlarm,

        /// <summary>
        /// 清洗报警
        /// </summary>
        [AlarmRouter("CleanAlarmHandler")]
        CleanAlarm,

        /// <summary>
        /// 自动测高报警
        /// </summary>
        [AlarmRouter("HeightGaugeAlarmHandler")]
        HeightGaugeAlarm,

        /// <summary>
        /// 上料手臂搬运报警
        /// </summary>
        [AlarmRouter("LoadBeforeAlarmHandler")]
        LoadBeforeAlarm,

        /// <summary>
        /// UV照射报警
        /// </summary>
        [AlarmRouter("UVAlarmHandler")]
        UVAlarm,

        /// <summary>
        /// 扫码枪扫码异常报警
        /// </summary>
        [AlarmRouter("BarcodeScanAlarmHandler")]
        BarcodeScannerAlarm,

        /// <summary>
        /// 首刀检测
        /// </summary>
        [AlarmRouter("CutPauseView")]
        FirstCutLineCheck,

        /// <summary>
        /// 对位时间超过限制值
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AlignTimeOverAlarm,

        /// <summary>
        /// 对位自动对焦失败
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AlignAutoFocusRunFail,

        /// <summary>
        /// 自动聚焦结果校验异常失败，厚度偏移超过允许值
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AlignAutoFocusCheckFail,

        /// <summary>
        /// 切割数据转换异常
        /// </summary>
        CutDataConverterError,

        /// <summary>
        /// Z2Target检测失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        Z2TargetCheckFail,

        /// <summary>
        /// Z2Target偏移过大
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        Z2TargetOffsetFail,

        /// <summary>
        /// Z2切痕识别失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        Z2KerfCheckFail,

        /// <summary>
        /// Z2移动到切痕检测点失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        Z2MoveToKerfCheckPositionFail,

        /// <summary>
        /// Z2中心偏移报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("中心偏移报警")]
        Z2CenterOffsetLimit,

        /// <summary>
        /// Z2无崩边最大宽度报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("无崩边最大宽度报警")]
        Z2MaxKerfWidthWithoutChippingLimit,

        /// <summary>
        /// Z2无崩边最小宽度报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("无崩边最小宽度报警")]
        Z2MinKerfWidthWithoutChippingLimit,

        /// <summary>
        /// Z2带崩边刀痕宽度报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("带崩边刀痕宽度报警")]
        Z2MaxKerfWidthWithChippingLimit,

        /// <summary>
        /// Z2中心线报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("中心线报警")]
        Z2MaxKerfCenterChippDistanceLimit,

        /// <summary>
        /// Z2chipping尺寸报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("chipping尺寸报警")]
        Z2MaxChippSizeLimit,

        /// <summary>
        /// Z2chipping面积报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("chipping面积报警")]
        Z2CheckMaxChippAreaLimit,

        /// <summary>
        /// Z2Kerf检测得分报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        Z2CheckKerfScoreFail,

        /// <summary>
        /// Z2短切中心偏移报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("Z2短切中心偏移报警")]
        Z2ShortCutCenterOffsetLimit,

        /// <summary>
        /// Z2短切无崩边最大宽度报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("Z2短切无崩边最大宽度报警")]
        Z2ShortCutMaxKerfWidthWithoutChippingLimit,

        /// <summary>
        /// Z2短切无崩边最小宽度报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("无崩边最小宽度报警")]
        Z2ShortCutMinKerfWidthWithoutChippingLimit,

        /// <summary>
        /// Z2短切带崩边刀痕宽度报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("带崩边刀痕宽度报警")]
        Z2ShortCutMaxKerfWidthWithChippingLimit,

        /// <summary>
        /// Z2短切中心线报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("中心线报警")]
        Z2ShortCutMaxKerfCenterChippDistanceLimit,

        /// <summary>
        /// Z2短切chipping尺寸报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("chipping尺寸报警")]
        Z2ShortCutMaxChippSizeLimit,

        /// <summary>
        /// Z2短切chipping面积报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("chipping面积报警")]
        Z2ShortCutCheckMaxChippAreaLimit,

        /// <summary>
        /// Z2短切Kerf检测得分报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        Z2ShortCutCheckKerfScoreFail,

        /// <summary>
        /// Z2短切切痕识别失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        Z2ShortCutKerfCheckFail,

        /// <summary>
        /// Z2短切移动到切痕检测点失败
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        Z2ShortCutMoveToKerfCheckPositionFail,

        /// <summary>
        /// 当前片切割过程中发生过漏切时
        /// </summary>
        [AlarmRouter("CutPauseView")]
        UnloadCheckCall,

        /// <summary>
        /// 料检提示
        /// </summary>
        [AlarmRouter("InspectWaferView")] 
        WaferInspectionCall,

        /// <summary>
        /// Z2子磨刀台已用完
        /// </summary>
        [AlarmRouter("SharpenAlarmHandle")]
        Z2SubCTBladerSharpenAlarm,

        /// <summary>
        /// Z1 Z2子磨刀台均已用完
        /// </summary>
        [AlarmRouter("SharpenAlarmHandle")]
        AllSubCTBladerSharpenAlarm,

        /// <summary>
        /// 拉料流程异常报警
        /// </summary>
        [AlarmRouter("PushAlarmHandler")]
        PushAlarmCommon,
        
        /// <summary>
        /// 磨刀后首刀检测
        /// </summary>
        [AlarmRouter("CutPauseView")]
        FirstCutLineCheckAfterSharpen,

        /// <summary>
        /// Z1换刀后未进行基准线补偿报警
        /// </summary>
        [AlarmRouter("CutPauseView")]
        ChangeZ1BladeBaseLineCheck,

        /// <summary>
        /// 手动非接触式测高失败
        /// </summary>
        ManualNoTorchSetUpAlarm,

        /// <summary>
        /// 高倍单点拉直调整超时
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AngleHighSinglePtAdjustCountTimeout,

        /// <summary>
        /// 手动磨刀换刀后未进行基准线补偿报警
        /// </summary>
        [AlarmRouter("SDCPageBladeSharpeningProgramPauseAlign")]
        ChangeBladeBaseLineCheckSharpen,

        /// <summary>
        /// 对位中相机抓图异常
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AlignSnapImageError,

        /// <summary>
        /// 手动接触式测高失败
        /// </summary>
        ManualTorchSetUpAlarm,

        /// <summary>
        /// Z2换刀后未进行基准线补偿报警
        /// </summary>
        [AlarmRouter("CutPauseView")]
        ChangeZ2BladeBaseLineCheck,

        /// <summary>
        /// Z1Z2换刀后未进行基准线补偿报警
        /// </summary>
        [AlarmRouter("CutPauseView")]
        ChangeZ1Z2BladeBaseLineCheck,

        /// <summary>
        /// 对位中相机光源打开失败
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AlignSetLightFail,

        /// <summary>
        /// BBD离线报警(流程中)
        /// </summary>
        [AlarmRouter("BBDOfflineHandlerView")]
        BBDOffLineAutoAlarm,

        /// <summary>
        /// Z1直径允许误差值超出上限 
        /// </summary>
        Z1BladeDiameterOverPermission,

        /// <summary>
        /// Z2直径允许误差值超出上限 
        /// </summary>
        Z2BladeDiameterOverPermission,

        /// <summary>
        /// 对位旋转至指定CH异常
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        AlignTurnToChannelFail,

        /// <summary>
        /// 粗相机异常（手动）
        /// </summary>
        LowCamErrorManualHandle,

        /// <summary>
        /// 粗相机异常（自动）
        /// </summary>
        [AlarmRouter("CameraErrorHandle")]
        LowCameraErrorAutoHandle,

        /// <summary>
        /// 精相机异常（手动）
        /// </summary>
        HighCamErrorManualHandle,

        /// <summary>
        /// 精相机异常（自动）
        /// </summary>
        [AlarmRouter("CameraErrorHandle")]
        HighCameraErrorAutoHandle,
        
        /// <summary>
        /// 厚度测量差值超过工件厚度阈值 
        /// </summary>
        ThicknessOverRange,
        
        /// <summary>
        /// PLC断开，连接PLC超时
        /// </summary>
        PlcConnectOverTime,

        /// <summary>
        /// 中心偏移报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("镭痕中心偏移报警")]
        LGCenterOffsetLimit,

        /// <summary>
        /// 镭痕无崩边最大宽度报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("镭痕无崩边最大宽度报警")]
        LGMaxKerfWidthWithoutChippingLimit,

        /// <summary>
        /// 镭痕无崩边最小宽度报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("镭痕无崩边最小宽度报警")]
        LGMinKerfWidthWithoutChippingLimit,

        /// <summary>
        /// 镭痕带崩边刀痕宽度报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("镭痕带崩边刀痕宽度报警")]
        LGMaxKerfWidthWithChippingLimit,

        /// <summary>
        /// 镭痕中心线报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("镭痕中心线报警")]
        LGMaxKerfCenterChippDistanceLimit,

        /// <summary>
        /// 镭痕chipping尺寸报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("镭痕chipping尺寸报警")]
        LGMaxChippSizeLimit,

        /// <summary>
        /// 镭痕chipping面积报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("镭痕chipping面积报警")]
        LGCheckMaxChippAreaLimit,

        /// <summary>
        /// 镭痕Kerf检测得分报警
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("镭痕Kerf检测得分报警")]
        LGCheckKerfScoreFail,

        /// <summary>
        /// 刀痕/镭痕设置相机曝光异常
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("刀痕/镭痕设置曝光异常")]
        KerfSetExposureFail,

        /// <summary>
        /// 刀痕/镭痕设置相机增益异常
        /// </summary>
        [AlarmRouter("KerfCheckAlarmHandler")]
        [Description("刀痕/镭痕设置增益异常")]
        KerfSetGainFail,

        /// <summary>
        /// 对位过程中触发EMO
        /// </summary>
        [AlarmRouter("AlignAlarmHandler")]
        [Description("对位过程中触发EMO")]
        AlignEMO,

        /// <summary>
        /// 手动磨刀过程中触发EMO
        /// </summary>
        [AlarmRouter("SDCPageBladeSharpeningProgramPauseAlign")]
        [Description("手动磨刀过程中触发EMO")]
        SharpenEMO,

        /// <summary>
        /// SECSGEM Online作业时下发停机指令
        /// </summary>
        [Description("SECSGEM下发停机指令")]
        SecsGemPause,

        /// <summary>
        /// 目标识别验证失败
        /// </summary>
        [Description("目标识别验证失败")]
        AlignVertifyError,

        /// <summary>
        /// BBD采集卡掉线（自动流程中）
        /// </summary>
        [AlarmRouter("SamplingCardOfflineHandlerView")]
        [Description("BBD采集卡掉线")]
        SamplingCardAutoOffline,

        /// <summary>
        /// BBD采集卡掉线
        /// </summary>
        [Description("BBD采集卡掉线")]
        SamplingCardOffline,
    }
}
