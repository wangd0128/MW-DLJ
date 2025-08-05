using Maxwell.CIM.JsonSocketData;
using MaxWellData;
using MaxwellFramework.Core.Attributes;
using MwFramework.Device;
using MXSDC2023.Common;
using MXSDC2023.Models.Alarm;
using StyletIoC;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace MXSDC2023.BLL.Process.Load
{
    /// <summary>
    /// 扫码动作流程
    /// </summary>
    [Singleton]
    public class BarCodeScanAction : ActionBase<bool, string>
    {
        /// <summary>
        /// 扫码超时时间
        /// </summary>
        private const int SCANTIMEOUT = 6000;

        /// <summary>
        /// 人工操作重试次数
        /// </summary>
        private int _manualRetryCount = 0;

        /// <summary>
        /// 扫码结果
        /// </summary>
        private ScanResult _scanResult;

        /// <summary>
        /// 动作名称
        /// </summary>
        public override string Name => "BarcodeScan";

        /// <summary>
        /// 执行扫码流程
        /// </summary>
        protected override void Run()
        {
            while (true)
            {
                try
                {
                    if (DeviceManager.PLCControler.IsOnAutoMode() && Parameter.ExtendFunctionParameter.ScannerItem.BarcodeIsUsed)
                    {
                        if (DeviceManager.PLCControler.IsBarcodeScanOn())
                        {
                            int autoRetryCounter = 0;
                            string code = "";
                            int loadIndex = DeviceManager.CassetteControl.LoadIndex;
                            _scanResult = ScanResult.NG;
                            // 扫码自动重试
                            while (autoRetryCounter++ < Parameter.ExtendFunctionParameter.ScannerItem.RetryTime)
                            {
                                _scanResult = ScanResult.NG;
                                var result = DeviceManager.BarcodeScannerAuto?.TryScan(out code, SCANTIMEOUT);
                                LogService.LogDebugInfo($"扫码执行:{result},Code:{code};");
                                if (!string.IsNullOrEmpty(code) && !code.Contains("ERR") && result != null && result.Value)
                                {
                                    code = code.Replace("\r", string.Empty).Replace("\n", string.Empty);
                                    var tips = _manualRetryCount == 0 ? ";" : $",重试次数:{_manualRetryCount};";
                                    LogService.LogInfoProcess($"FID,OK,{loadIndex},{code}");
                                    _scanResult = ScanResult.OK;
                                    break;
                                }

                                if (DeviceManager.BarcodeScannerAuto == null)
                                {
                                    LogService.LogDebugInfo("扫码枪连接失败");
                                }
                            }
                            // 异常处理
                            if (_scanResult != ScanResult.OK)
                            {                              
                                LogService.LogInfoProcess($"FID,NG,{loadIndex},NG");
                                DeviceManager.PLCControler.SetScanAlarm();
                                HandleResult handleResult = AlarmManager.ShowAlarm(Models.EAlarmType.BarcodeScannerAlarm, out long spanTime, "", true, false);
                                if (handleResult == HandleResult.Manual)
                                {
                                    _scanResult = ScanResult.OK;
                                    code = SDCManager.Instance.ProcessData.BarcodeString;
                                    LogService.LogInfoProcess($"FID,OK,{loadIndex},{code}");
                                }
                                else if (handleResult == HandleResult.Retry)
                                {
                                    DeviceManager.PLCControler.SetBarcodeResult(1);
                                    _manualRetryCount++;
                                }
                                else
                                {
                                    DeviceManager.PLCControler.SetBarcodeResult(2);
                                    _manualRetryCount = 0;
                                }
                            }

                            // CIM校验
                            if (_scanResult == ScanResult.OK)
                            {
                                LogService.LogDebugInfo("扫码功能完成");
                                _manualRetryCount = 0;

                                SDCManager.Instance.CutHelper.CutPosData.BarcodeString = code;

                                if (CimService.IsCimConnected)
                                {
                                    CimService.ScanWaferReport(code);
                                    CimService.WaitScanWaferReport();
                                    if (CimService.GetScanWaferReportResult() == eReturnCode.NG)
                                    {
                                        LogService.LogInfoProcess($"5s内CIM验证结果失败，退回料盒");
                                        _scanResult = ScanResult.Error;
                                        DeviceManager.PLCControler.SetBarcodeResult(2);
                                        code = "";
                                    }
                                    else
                                    {
                                        LogService.LogDebugInfo(string.Format("扫码上报结果-ScanWaferReportResult-OK"));
                                        LogService.LogDebugInfo(string.Format("扫码上报结果: {0}", code));
                                    }
                                }
                            }

                            // 设置扫码成功
                            if (_scanResult == ScanResult.OK)
                            {
                                DeviceManager.PLCControler.SetBarcodeResult(0);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogDebugInfo($"扫码异常:{ex.Message}");
                }

                Thread.Sleep(1000);
            }
        }
    }

    /// <summary>
    /// 扫码
    /// </summary>
    [Inject("BarcodeScan")]
    public class BarcodeScanAction : ProcedureBase
    {
        /// <summary>
        /// 扫码超时时间
        /// </summary>
        private const int SCANTIMEOUT = 6000;

        /// <summary>
        /// 人工操作重试次数
        /// </summary>
        private int _manualRetryCount = 0;

        /// <summary>
        /// 扫码结果
        /// </summary>
        private ScanResult _scanResult = ScanResult.NG;

        /// <summary>
        /// 执行体
        /// </summary>
        /// <returns>返回节点</returns>
        protected override IEnumerable ExecuteEnumerable()
        {
            foreach (HandleResult processHandle in BarcodeScan())
            {
                if (processHandle == HandleResult.Retry)
                {
                    PublishEvent(2);
                    yield break;
                }
                else if (processHandle == HandleResult.Stop)
                {
                    PublishEvent(3);
                    yield break;
                }
                else if (processHandle == HandleResult.Continue)
                {
                    PublishEvent(1);
                    yield break;
                }
                else
                {
                    yield return null;
                }
            }
        }

        /// <summary>
        /// 扫码枪扫码
        /// </summary>
        /// <returns>扫码执行结果</returns>
        private IEnumerable<HandleResult> BarcodeScan()
        {
            //扫码功能未启用时继续下一流程
            if (!Parameter.ExtendFunctionParameter.ScannerItem.BarcodeIsUsed)
            {
                yield return HandleResult.Continue;
            }

            _manualRetryCount = 0;

            while (true)
            {
                if (DeviceManager.PLCControler.IsOnAutoMode())
                {
                    //扫码结果
                    string code = string.Empty;

                    IBarcodeScanner barcodeScanner = DeviceManager.BarcodeScannerAuto;

                    //自动重试计数器
                    int autoRetryCounter = 0;

                    //扫码
                    while (true)
                    {
                        if (barcodeScanner != null)
                        {
                            bool scanResult = barcodeScanner.TryScan(out code, SCANTIMEOUT);

                            LogService.LogDebugInfo($"扫码执行:{scanResult},Code:{code};");

                            //获取当前上料的料盒层号
                            int loadIndex = DeviceManager.CassetteControl.LoadIndex;

                            if (!string.IsNullOrEmpty(code) && !code.Contains("ERR") && scanResult)
                            {
                                code = code.Replace("\r", string.Empty).Replace("\n", string.Empty);
                                var tips = _manualRetryCount == 0 ? ";" : $",重试次数:{_manualRetryCount};";
                                LogService.LogInfoProcess($"FID,OK,{loadIndex},{code}");

                                _scanResult = ScanResult.OK;

                                break;
                            }
                            else
                            {
                                if (autoRetryCounter < Parameter.ExtendFunctionParameter.ScannerItem.RetryTime)
                                {
                                    autoRetryCounter++;
                                    continue;
                                }
                                else
                                {
                                    LogService.LogInfoProcess($"FID,NG,{loadIndex},NG");

                                    HandleResult handleResult = AlarmManager.ShowAlarm(Models.EAlarmType.BarcodeScannerAlarm, out long spanTime, "", true, false);

                                    if (handleResult == HandleResult.Manual)
                                    {
                                        LogService.LogInfoProcess($"FID,OK,{loadIndex},{code}");
                                        _scanResult = ScanResult.OK;
                                        break;
                                    }
                                    else if (handleResult == HandleResult.Retry)
                                    {
                                        WriteTPFun(BarcodePLCFun.ScanRetry);
                                        _scanResult = ScanResult.Error;
                                        _manualRetryCount++;

                                        //等待PLC那边的触发信号复位掉,用时间卡控不太严格
                                        Thread.Sleep(1500);

                                        code = null;
                                        autoRetryCounter = 0;
                                        break;
                                    }
                                    else
                                    {
                                        WriteTPFun(BarcodePLCFun.ScanReload);
                                        _scanResult = ScanResult.Error;

                                        //等待PLC那边的触发信号复位掉,用时间卡控不太严格
                                        Thread.Sleep(1500); 

                                        code = null;
                                        autoRetryCounter = 0;
                                        break;
                                    }
                                }
                            }
                        }

                        yield return HandleResult.Default;
                    }

                    //对扫码结果进行处理
                    if (_scanResult == ScanResult.OK)
                    {
                        LogService.LogDebugInfo("扫码完成");

                        _manualRetryCount = 0;

                        #region EAP

                        //if (CimService.IsCimConnected)
                        //{
                        //    CimService.ScanWaferReport(code);
                        //    CimService.BarcodeAutoResetEvent.WaitOne(5000);
                        //    if (CimService.scanWaferReportResult == eReturnCode.NG)
                        //    {
                        //        LogService.LogInfoProcess($"5s内CIM验证结果失败，退回料盒");
                        //        WriteTPFun(BarcodePLCFun.ScanReload); //扫码失败，退回料盒
                        //        _scanResult = ScanResult.Error;
                        //        Thread.Sleep(1500);//等待PLC那边的触发信号复位掉,用时间卡控不太严格
                        //        code = null;
                        //        autoRetryCounter = 0;
                        //    }
                        //    else
                        //    {
                        //        WriteTPFun(BarcodePLCFun.ScanOK);
                        //        LogService.LogDebugInfo(string.Format("扫码上报结果-scanWaferReportResult-OK"));
                        //        LogService.LogDebugInfo(string.Format("扫码上报结果: {0}", code));
                        //        _scanResult = ScanResult.OK;
                        //    }
                        //}
                        //else
                        //{
                        //    WriteTPFun(BarcodePLCFun.ScanOK);
                        //}

                        #endregion

                        continue;
                    }
                }
                else
                {
                    Thread.Sleep(2000);
                }

                yield return HandleResult.Default;
            }
        }

        /// <summary>
        /// 扫码结果PLC行为处理
        /// </summary>
        /// <param name="fun">自动扫码PLC功能定义</param>
        private void WriteTPFun(BarcodePLCFun fun)
        {
            string tp = string.Empty;
            switch (fun)
            {
                case BarcodePLCFun.ScanOK:
                    tp = "TP_126";
                    break;
                case BarcodePLCFun.ScanRetry:
                    tp = "TP_133";
                    break;
                case BarcodePLCFun.ScanReload:
                    tp = "TP_127";
                    break;
                default:
                    throw new Exception("未定义的扫码功能");
            }

            // 告知PLC扫码处理结果
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName(tp, true);

            Thread.Sleep(500);

            int time = 0;

            while (OrmonDataManager.SDC_DATA.SDC_DATA_Struct_Block.TL_126)
            {
                Thread.Sleep(100);

                if (time++ > 1000)
                {
                    LogService.LogDebugInfo($"扫码异常:等待 TL_126超时");
                    break;
                }
            }

            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_126", false);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_127", false);
            OrmonDataManager.SDC_PARA.SDC_PARA_Struct_Block.WritePropertyByName("TP_133", false);
        }
    }

    /// <summary>
    /// 扫码结果
    /// </summary>
    public enum ScanResult
    {
        /// <summary>
        /// OK
        /// </summary>
        OK,

        /// <summary>
        /// 异常（非错误）
        /// </summary>
        NG,

        /// <summary>
        /// 错误
        /// </summary>
        Error,
    }

    /// <summary>
    /// 自动扫码PLC功能定义
    /// </summary>
    public enum BarcodePLCFun
    {
        /// <summary>
        /// 扫码成功
        /// </summary>
        ScanOK,

        /// <summary>
        /// 重试
        /// </summary>
        ScanRetry,

        /// <summary>
        /// 退回料盒
        /// </summary>
        ScanReload,
    }
}
