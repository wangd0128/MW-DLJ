using System;
using System.Collections.Generic;

namespace MXSDC2023.Models.LoggerData
{
    public interface ILoggerMsg
    {
    }

    public class PONClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string PON { get; set; } = "开机";

    }

    public class POFFClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string POFF { get; set; } = "关机";

    }

    public class EMOClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string EMO { get; set; } = "急停";

    }

    public class INIClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string INI { get; set; } = "系统初始化";

        [LoggerInfoAttribute]
        public string 结果 { get; set; }

    }

    public class FASClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string FAS { get; set; } = "全自动开始";

    }

    public class FAEClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string FAE { get; set; } = "全自动结束";

        [LoggerInfoAttribute]
        public string 结果 { get; set; }

        [LoggerInfoAttribute]
        public string 处理片数 { get; set; }

        [LoggerInfoAttribute]
        public string 未处理片数 { get; set; }

        [LoggerInfoAttribute]
        public string 总片数 { get; set; }

    }

    public class PROClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string PRO { get; set; } = "流程开始";

        [LoggerInfoAttribute]
        public string 配方路径 { get; set; }

        [LoggerInfoAttribute]
        public string 配方名称 { get; set; }

        [LoggerInfoAttribute]
        public string 加工片 { get; set; }

        [LoggerInfoAttribute]
        public string CH1步进 { get; set; }

        [LoggerInfoAttribute]
        public string CH2步进 { get; set; }

        [LoggerInfoAttribute]
        public string 加工物形状 { get; set; }

        [LoggerInfoAttribute]
        public string 加工物尺寸 { get; set; }

    }

    public class CUTClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string CUT { get; set; } = "切割";

        [LoggerInfoAttribute]
        public string 配方名称 { get; set; }

        [LoggerInfoAttribute]
        public string 切割时间 { get; set; }

        [LoggerInfoAttribute]
        public string Z1总切割长度 { get; set; }

        [LoggerInfoAttribute]
        public string Z1总切割条数 { get; set; }

        [LoggerInfoAttribute]
        public string Z2总切割长度 { get; set; }

        [LoggerInfoAttribute]
        public string Z2总切割条数 { get; set; }

        [LoggerInfoAttribute]
        public string 结果 { get; set; }

        [LoggerInfoAttribute]
        public string 最大切割速度 { get; set; }

        [LoggerInfoAttribute]
        public string Z1轴高度 { get; set; }

        [LoggerInfoAttribute]
        public string Z2轴高度 { get; set; }

        [LoggerInfoAttribute]
        public string 切割模式 { get; set; }

    }

    public class MapClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string Map { get; set; } = "料盒扫描";

        [LoggerInfoAttribute]
        public string 结果 { get; set; }

    }

    public class LoadClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string Load { get; set; } = "上料";

        [LoggerInfoAttribute]
        public string 层数 { get; set; }

    }

    public class UnloadClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string Unload { get; set; } = "下料";

        [LoggerInfoAttribute]
        public string 层数 { get; set; }

    }

    public class CUTCHClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string CUTCH { get; set; } = "开始切割道角度";

        [LoggerInfoAttribute]
        public string 通道 { get; set; }

        [LoggerInfoAttribute]
        public string 对准角度 { get; set; }

        [LoggerInfoAttribute]
        public string 切割角度 { get; set; }

        [LoggerInfoAttribute]
        public string 角度偏差 { get; set; }

    }

    public class CHTCHClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string CHTCH { get; set; } = "转面角度";

        [LoggerInfoAttribute]
        public string 模组角度 { get; set; }

        [LoggerInfoAttribute]
        public string 对准角度 { get; set; }

        [LoggerInfoAttribute]
        public string 角度偏差 { get; set; }

    }

    public class ALIClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string ALI { get; set; } = "对准";

        [LoggerInfoAttribute]
        public string 配方名称 { get; set; }

        [LoggerInfoAttribute]
        public string 对准时间 { get; set; }

        [LoggerInfoAttribute]
        public string 低倍Q值 { get; set; }

        [LoggerInfoAttribute]
        public string CH1_Q值 { get; set; }

        [LoggerInfoAttribute]
        public string CH2_Q值 { get; set; }

        [LoggerInfoAttribute]
        public string CH3_Q值 { get; set; }

        [LoggerInfoAttribute]
        public string CH4_Q值 { get; set; }

        [LoggerInfoAttribute]
        public string 结果 { get; set; }

        [LoggerInfoAttribute]
        public List<string> ImagePathList { get; set; }

    }

    public class ALMClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string ALM { get; set; } = "手动对准";

        [LoggerInfoAttribute]
        public string 配方名称 { get; set; }

        [LoggerInfoAttribute]
        public string 通道 { get; set; }

        [LoggerInfoAttribute]
        public string Y轴坐标 { get; set; }

        [LoggerInfoAttribute]
        public string 对齐角度 { get; set; }

    }

    public class CTCClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string CTC { get; set; } = "切割盘尺寸检查";

        [LoggerInfoAttribute]
        public string 结果 { get; set; }

        [LoggerInfoAttribute]
        public string 尺寸 { get; set; }

        [LoggerInfoAttribute]
        public string X轴坐标 { get; set; }

        [LoggerInfoAttribute]
        public string Y轴坐标 { get; set; }

        [LoggerInfoAttribute]
        public string Theta轴坐标 { get; set; }

        [LoggerInfoAttribute]
        public string Z轴坐标 { get; set; }

    }

    public class CLNClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string CLN { get; set; } = "清洗";

        [LoggerInfoAttribute]
        public string 配方名称 { get; set; }

        [LoggerInfoAttribute]
        public string 清洗时间1 { get; set; }

        [LoggerInfoAttribute]
        public string 清洗转速1 { get; set; }

        [LoggerInfoAttribute]
        public string 清洗时间2 { get; set; }

        [LoggerInfoAttribute]
        public string 清洗转速2 { get; set; }

        [LoggerInfoAttribute]
        public string 干燥时间 { get; set; }

        [LoggerInfoAttribute]
        public string 干燥转速 { get; set; }

    }

    public class UVLClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string UVL { get; set; } = "UV照射";

        [LoggerInfoAttribute]
        public string 强度 { get; set; }

        [LoggerInfoAttribute]
        public string 时间 { get; set; }

    }

    public class CUTL1Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string CUTL1 { get; set; } = "Z1轴切割道";

        [LoggerInfoAttribute]
        public string 行 { get; set; }

        [LoggerInfoAttribute]
        public string X轴起始位置 { get; set; }

        [LoggerInfoAttribute]
        public string X轴结束位置 { get; set; }

        [LoggerInfoAttribute]
        public string Y轴位置 { get; set; }

        [LoggerInfoAttribute]
        public string Z1轴位置 { get; set; }

        [LoggerInfoAttribute]
        public string Theta轴位置 { get; set; }

    }

    public class CUTL2Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string CUTL2 { get; set; } = "Z2轴切割道";

        [LoggerInfoAttribute]
        public string 行 { get; set; }

        [LoggerInfoAttribute]
        public string X轴起始位置 { get; set; }

        [LoggerInfoAttribute]
        public string X轴结束位置 { get; set; }

        [LoggerInfoAttribute]
        public string Y轴位置 { get; set; }

        [LoggerInfoAttribute]
        public string Z2轴位置 { get; set; }

        [LoggerInfoAttribute]
        public string Theta轴位置 { get; set; }

    }

    public class DL1Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string DL1 { get; set; } = "Z1轴切割道";

        [LoggerInfoAttribute]
        public string 行 { get; set; }

        [LoggerInfoAttribute]
        public string X轴起始位置 { get; set; }

        [LoggerInfoAttribute]
        public string X轴结束位置 { get; set; }

        [LoggerInfoAttribute]
        public string Y轴位置 { get; set; }

        [LoggerInfoAttribute]
        public string Z1轴位置 { get; set; }

        [LoggerInfoAttribute]
        public string Theta轴位置 { get; set; }

    }

    public class DL2Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string DL2 { get; set; } = "Z2轴切割道";

        [LoggerInfoAttribute]
        public string 行 { get; set; }

        [LoggerInfoAttribute]
        public string X轴起始位置 { get; set; }

        [LoggerInfoAttribute]
        public string X轴结束位置 { get; set; }

        [LoggerInfoAttribute]
        public string Y轴位置 { get; set; }

        [LoggerInfoAttribute]
        public string Z2轴位置 { get; set; }

        [LoggerInfoAttribute]
        public string Theta轴位置 { get; set; }

    }

    public class KC1Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string KC1 { get; set; } = "Z1轴刀痕检测";

        [LoggerInfoAttribute]
        public string 处理时间 { get; set; }

        [LoggerInfoAttribute]
        public string 结果检测位置 { get; set; }

        [LoggerInfoAttribute]
        public string 检测长度 { get; set; }

        [LoggerInfoAttribute]
        public string 刀片宽度 { get; set; }

        [LoggerInfoAttribute]
        public string 中心偏移 { get; set; }

        [LoggerInfoAttribute]
        public string 崩边 { get; set; }

        [LoggerInfoAttribute]
        public string 中心_崩边 { get; set; }

        [LoggerInfoAttribute]
        public string 目标位置 { get; set; }

        [LoggerInfoAttribute]
        public string 目标Q值 { get; set; }

        [LoggerInfoAttribute]
        public string 检测分数 { get; set; }

        [LoggerInfoAttribute]
        public List<string> ImagePathList { get; set; }

    }

    public class HA1KClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string HA1K { get; set; } = "Z1轴基准线自动调整";

        [LoggerInfoAttribute]
        public string 基准线补偿值 { get; set; }

        [LoggerInfoAttribute]
        public string 旧补偿值 { get; set; }

    }

    public class POSKClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string POSK { get; set; } = "Z1轴切割位置自动调整";

        [LoggerInfoAttribute]
        public string 配方 { get; set; }

        [LoggerInfoAttribute]
        public string 补偿量 { get; set; }

    }

    public class KC2Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string KC2 { get; set; } = "Z2轴刀痕检测";

        [LoggerInfoAttribute]
        public string 处理时间 { get; set; }

        [LoggerInfoAttribute]
        public string 结果检测位置 { get; set; }

        [LoggerInfoAttribute]
        public string 检测长度 { get; set; }

        [LoggerInfoAttribute]
        public string 刀片宽度 { get; set; }

        [LoggerInfoAttribute]
        public string 中心偏移 { get; set; }

        [LoggerInfoAttribute]
        public string 崩边 { get; set; }

        [LoggerInfoAttribute]
        public string 中心_崩边 { get; set; }

        [LoggerInfoAttribute]
        public string 目标位置 { get; set; }

        [LoggerInfoAttribute]
        public string 目标Q值 { get; set; }

        [LoggerInfoAttribute]
        public string 检测分数 { get; set; }

        [LoggerInfoAttribute]
        public List<string> ImagePathList { get; set; }

    }

    public class HA2KClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string HA2K { get; set; } = "Z2轴基准线自动调整";

        [LoggerInfoAttribute]
        public string 基准线补偿值 { get; set; }

        [LoggerInfoAttribute]
        public string 旧补偿值 { get; set; }

    }

    public class POS2KClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string POS2K { get; set; } = "Z2轴切割位置自动调整";

        [LoggerInfoAttribute]
        public string 配方 { get; set; }

        [LoggerInfoAttribute]
        public string 补偿量 { get; set; }

    }

    public class ERRClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string ERR { get; set; } = "错误";

        [LoggerInfoAttribute]
        public string 故障时间 { get; set; }

        [LoggerInfoAttribute]
        public string 故障ID { get; set; }

        [LoggerInfoAttribute]
        public string 报警信息 { get; set; }

    }

    public class ERRSETClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string ERRSET { get; set; } = "故障发生";

        [LoggerInfoAttribute]
        public string 故障ID { get; set; }

        [LoggerInfoAttribute]
        public string 报警信息 { get; set; }

    }

    public class ERRCLRClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string ERRCLR { get; set; } = "错误解除";

        [LoggerInfoAttribute]
        public string 故障ID { get; set; }

    }

    public class ERRRCVClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string ERRRCV { get; set; } = "错误排查";

        [LoggerInfoAttribute]
        public string 流程 { get; set; }

        [LoggerInfoAttribute]
        public string 操作 { get; set; }

    }

    public class WAITClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string WAIT { get; set; } = "暂停";

        [LoggerInfoAttribute]
        public string 暂停时间 { get; set; }

    }

    public class HEI1Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string HEI1 { get; set; } = "Z1高度校正";

        [LoggerInfoAttribute]
        public string 变更前 { get; set; }

        [LoggerInfoAttribute]
        public string 变更后 { get; set; }

    }

    public class HEI2Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string HEI2 { get; set; } = "Z2高度校正";

        [LoggerInfoAttribute]
        public string 变更前 { get; set; }

        [LoggerInfoAttribute]
        public string 变更后 { get; set; }

    }

    public class SPDClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string SPD { get; set; } = "切割速度变更";

        [LoggerInfoAttribute]
        public string 变更前 { get; set; }

        [LoggerInfoAttribute]
        public string 变更后 { get; set; }

    }

    public class POSClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string POS { get; set; } = "Z1轴切割位置校正";

        [LoggerInfoAttribute]
        public string 配方名称 { get; set; }

        [LoggerInfoAttribute]
        public string 补偿量 { get; set; }

    }

    public class POS2Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string POS2 { get; set; } = "Z2轴切割位置校正";

        [LoggerInfoAttribute]
        public string 配方名称 { get; set; }

        [LoggerInfoAttribute]
        public string 补偿量 { get; set; }

    }

    public class BL1Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string BL1 { get; set; } = "Z1轴刀片更换";

        [LoggerInfoAttribute]
        public string 刀片ID { get; set; }

        [LoggerInfoAttribute]
        public string 刀片型号 { get; set; }

        [LoggerInfoAttribute]
        public string 总切割长度 { get; set; }

        [LoggerInfoAttribute]
        public string 总切割行数 { get; set; }

        [LoggerInfoAttribute]
        public string 总磨耗量 { get; set; }

    }

    public class ST1Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string ST1 { get; set; } = "Z1轴测高";

        [LoggerInfoAttribute]
        public string 模式 { get; set; }

        [LoggerInfoAttribute]
        public string 刀片ID { get; set; }

        [LoggerInfoAttribute]
        public string 刀刃露出量 { get; set; }

        [LoggerInfoAttribute]
        public string 总切割长度 { get; set; }

        [LoggerInfoAttribute]
        public string 总切割行数 { get; set; }

        [LoggerInfoAttribute]
        public string 工作台位置 { get; set; }

        [LoggerInfoAttribute]
        public string 工作台_传感器 { get; set; }

        [LoggerInfoAttribute]
        public string 工作台_轴心 { get; set; }

        [LoggerInfoAttribute]
        public string 主轴转速 { get; set; }

        [LoggerInfoAttribute]
        public string 结果 { get; set; }

    }

    public class STC1Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string STC1 { get; set; } = "Z1轴磨刀台测高";

        [LoggerInfoAttribute]
        public string 工作台位置 { get; set; }

        [LoggerInfoAttribute]
        public string NCS位置 { get; set; }

        [LoggerInfoAttribute]
        public string 磨刀台位置 { get; set; }

        [LoggerInfoAttribute]
        public string 工作台_NCS { get; set; }

        [LoggerInfoAttribute]
        public string 工作台_磨刀台 { get; set; }

    }

    public class STD1Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string STD1 { get; set; } = "Z1轴非接触式测高";

        [LoggerInfoAttribute]
        public string 模式 { get; set; }

        [LoggerInfoAttribute]
        public string 测高位置1 { get; set; }

        [LoggerInfoAttribute]
        public string 测高位置2 { get; set; }

        [LoggerInfoAttribute]
        public string 测高位置3 { get; set; }

    }

    public class BL2Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string BL2 { get; set; } = "Z2轴刀片更换";

        [LoggerInfoAttribute]
        public string 刀片ID { get; set; }

        [LoggerInfoAttribute]
        public string 刀片型号 { get; set; }

        [LoggerInfoAttribute]
        public string 总切割长度 { get; set; }

        [LoggerInfoAttribute]
        public string 总切割行数 { get; set; }

        [LoggerInfoAttribute]
        public string 总磨耗量 { get; set; }

    }

    public class ST2Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string ST2 { get; set; } = "Z2轴测高";

        [LoggerInfoAttribute]
        public string 模式 { get; set; }

        [LoggerInfoAttribute]
        public string 刀片ID { get; set; }

        [LoggerInfoAttribute]
        public string 刀刃露出量 { get; set; }

        [LoggerInfoAttribute]
        public string 总切割长度 { get; set; }

        [LoggerInfoAttribute]
        public string 总切割行数 { get; set; }

        [LoggerInfoAttribute]
        public string 工作台位置 { get; set; }

        [LoggerInfoAttribute]
        public string 工作台_传感器 { get; set; }

        [LoggerInfoAttribute]
        public string 工作台_轴心 { get; set; }

        [LoggerInfoAttribute]
        public string 主轴转速 { get; set; }

        [LoggerInfoAttribute]
        public string 结果 { get; set; }

    }

    public class STC2Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string STC2 { get; set; } = "Z2轴磨刀台测高";

        [LoggerInfoAttribute]
        public string 工作台位置 { get; set; }

        [LoggerInfoAttribute]
        public string NCS位置 { get; set; }

        [LoggerInfoAttribute]
        public string 磨刀台位置 { get; set; }

        [LoggerInfoAttribute]
        public string 工作台_NCS { get; set; }

        [LoggerInfoAttribute]
        public string 工作台_磨刀台 { get; set; }

    }

    public class STD2Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string STD2 { get; set; } = "Z2轴非接触式测高";

        [LoggerInfoAttribute]
        public string 模式 { get; set; }

        [LoggerInfoAttribute]
        public string 测高位置1 { get; set; }

        [LoggerInfoAttribute]
        public string 测高位置2 { get; set; }

        [LoggerInfoAttribute]
        public string 测高位置3 { get; set; }

    }

    public class VOL1Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string VOL1 { get; set; } = "Z1轴电压";

        [LoggerInfoAttribute]
        public string 电压值1 { get; set; }

        [LoggerInfoAttribute]
        public string 电压值2 { get; set; }

        [LoggerInfoAttribute]
        public string 电压值3 { get; set; }

        [LoggerInfoAttribute]
        public string 电压差值 { get; set; }

    }

    public class VOL2Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string VOL2 { get; set; } = "Z2轴电压";

        [LoggerInfoAttribute]
        public string 电压值1 { get; set; }

        [LoggerInfoAttribute]
        public string 电压值2 { get; set; }

        [LoggerInfoAttribute]
        public string 电压值3 { get; set; }

        [LoggerInfoAttribute]
        public string 电压差值 { get; set; }

    }

    public class VOLERRClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string VOLERR { get; set; } = "测高电压报警";

        [LoggerInfoAttribute]
        public string 轴 { get; set; }

        [LoggerInfoAttribute]
        public string 电压值1 { get; set; }

        [LoggerInfoAttribute]
        public string 电压值2 { get; set; }

        [LoggerInfoAttribute]
        public string 电压值3 { get; set; }

        [LoggerInfoAttribute]
        public string 电压差值 { get; set; }

    }

    public class HA1Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string HA1 { get; set; } = "Z1轴基准线矫正";

        [LoggerInfoAttribute]
        public string 基准线补偿值 { get; set; }

        [LoggerInfoAttribute]
        public string 旧补偿值 { get; set; }

    }

    public class HA2Class : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string HA2 { get; set; } = "Z2轴基准线矫正";

        [LoggerInfoAttribute]
        public string 基准线补偿值 { get; set; }

        [LoggerInfoAttribute]
        public string 旧补偿值 { get; set; }

    }

    public class POSCClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string POSC { get; set; } = "切割位置矫正警告";

        [LoggerInfoAttribute]
        public string 轴 { get; set; }

        [LoggerInfoAttribute]
        public string 警告值 { get; set; }

        [LoggerInfoAttribute]
        public string 补偿量 { get; set; }

    }

    public class HACClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string HAC { get; set; } = "基准线矫正警告";

        [LoggerInfoAttribute]
        public string 轴 { get; set; }

        [LoggerInfoAttribute]
        public string 警告值 { get; set; }

        [LoggerInfoAttribute]
        public string 补偿量 { get; set; }

    }

    public class DMWClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string DMW { get; set; } = "数据写入";

        [LoggerInfoAttribute]
        public string 文件名称 { get; set; }

        [LoggerInfoAttribute]
        public string 结果 { get; set; }

    }

    public class DMCClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string DMC { get; set; } = "数据变更";

        [LoggerInfoAttribute]
        public string 文件名称 { get; set; }

        [LoggerInfoAttribute]
        public string 数据名称 { get; set; }

        [LoggerInfoAttribute]
        public string 说明 { get; set; }

        [LoggerInfoAttribute]
        public string 变更前 { get; set; }

        [LoggerInfoAttribute]
        public string 变更后 { get; set; }

    }

    public class PASClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string PAS { get; set; } = "密码";

        [LoggerInfoAttribute]
        public string 权限 { get; set; }

        [LoggerInfoAttribute]
        public string 信息 { get; set; }

    }

    public class PRECUTClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string PRECUT { get; set; } = "预切割";

        [LoggerInfoAttribute]
        public string 状态 { get; set; }

    }

    public class LLClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string LL { get; set; } = "低倍";

        [LoggerInfoAttribute]
        public string 曝光 { get; set; }

        [LoggerInfoAttribute]
        public string 增益 { get; set; }

    }

    public class HLClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string HL { get; set; } = "高倍";

        [LoggerInfoAttribute]
        public string 曝光 { get; set; }

        [LoggerInfoAttribute]
        public string 增益 { get; set; }

    }

    public class SubCTClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string SubCT { get; set; } = "自动磨刀";

        [LoggerInfoAttribute]
        public string 轴 { get; set; }

        [LoggerInfoAttribute]
        public string 磨刀条数 { get; set; }

        [LoggerInfoAttribute]
        public string 磨刀速度 { get; set; }

        [LoggerInfoAttribute]
        public string 磨刀刀高 { get; set; }

    }

    public class DressingClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string Dressing { get; set; } = "手动磨刀";

        [LoggerInfoAttribute]
        public string 轴 { get; set; }

        [LoggerInfoAttribute]
        public string 磨刀条数 { get; set; }

        [LoggerInfoAttribute]
        public string 磨刀速度 { get; set; }

        [LoggerInfoAttribute]
        public string 磨刀刀高 { get; set; }

    }

    public class FIDClass : ILoggerMsg
    {
        [LoggerInfoAttribute]
        public string FID { get; set; } = "FrameID";

        [LoggerInfoAttribute]
        public string 结果 { get; set; }

        [LoggerInfoAttribute]
        public string 层数 { get; set; }

        [LoggerInfoAttribute]
        public string 读取内容 { get; set; }

    }

}