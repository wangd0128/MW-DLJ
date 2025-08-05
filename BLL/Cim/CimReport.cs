using Maxwell.CIM.JsonSocketData;
using Maxwell.CIM.SocketDriver;
using MaxwellControl.Tools.Extension;
using MwFramework.ManagerService;
using MwFramework.ManagerService.Communication;
using MXSDC2023.Common;
using MXSDC2023.Models.Parameter.System;
using MXSDC2023.Models.Parameter.System.BladeAbout;
using MXSDC2023.Models.Parameter.System.ExtendFunction;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace MXSDC2023.BLL.Cim
{
    public class CimReport
    {
        private static Lazy<CimReport> lazy = new Lazy<CimReport>();
        public static CimReport Instance = lazy.Value;
        private CimSVIDReportCollection cimSvidCollection = new CimSVIDReportCollection();
        private ConcurrentQueue<(string Key, string Value)> propertQueue = new ConcurrentQueue<(string, string)>();
        private ManualResetEvent propertyTaskEvent = new ManualResetEvent(false);
        private IAsyncSocket _driver;


        public CimReport() {
            InitTask();
        }

        private void InitTask()
        {
            Task.Run(() =>
            {
                while (true)
                {
                    try
                    {
                        propertyTaskEvent.WaitOne();
                        if (propertQueue.Any())
                        {
                            ECIDReport_C2S data = new ECIDReport_C2S();
                            while (propertQueue.TryDequeue(out (string Key, string Value) item))
                            {
                                if (data.ECIDDic.ContainsKey(item.Key))
                                {
                                    data.ECIDDic[item.Key] = item.Value;
                                }
                                else
                                {
                                    data.ECIDDic.Add(item.Key, item.Value);
                                }
                            }
                            //data.ECIDDic = propertQueue.ToDictionary(kv => kv.Key, kv => kv.Value);
                            data.ECIDChangeType = eECIDChange.Modify;
                            var reply = _driver.AsyncSendWithTimeOut(data, 1000, "");
                        }
                        Thread.Sleep(1000 * 2);
                    }
                    catch (Exception ex)
                    {
                        LogService.LogInfoException(ex);
                    }
                }
            });

        }

        public void Init(IAsyncSocket _driver)
        {
            this._driver = _driver;
        }

        public void SVIDPropertyReport(object target, string targetProperty)
        {
            if (_driver == null || !_driver.IsInited)
            {
                return;
            }
            try
            {
                cimSvidCollection.InitCollection();
                var dic_result = new Dictionary<string, string>();
                cimSvidCollection.AttachResult(dic_result, target, targetProperty);
                foreach (var item in dic_result)
                {
                    propertQueue.Enqueue((item.Key, item.Value));
                }
                //cimSvidCollection.InitCollection();
                //var dic_result = cimSvidCollection.InitResult()
                //    .AttachResult(target, targetProperty)
                //    .GetResult();
                //Report(dic_result, eECIDChange.Modify);
                //var propertys = target.GetPorperties().Dic;
                //if (propertys.Keys.Contains(targetProperty))
                //{
                //    var propertyValue = propertys[targetProperty];
                //    if (!propertDic.TryAdd(targetProperty, propertyValue))
                //    {
                //        propertDic[targetProperty] = propertyValue;
                //        //propertDic.TryUpdate(targetProperty, propertyValue, propertDic[targetProperty]);
                //    }
                //}
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
            finally
            {
                propertyTaskEvent.Set();
            }
        }

        public void SVIDRecipeReport()
        {
            if (_driver == null || !_driver.IsInited)
            {
                return;
            }
            try
            {
                cimSvidCollection.InitCollection();
                var dic_result = new Dictionary<string, string>();
                cimSvidCollection
                    .AttachResult(dic_result, SDCManager.Instance.ParamterManager.Parameter.RecipeInfoItem)
                    .AttachResult(dic_result, SDCManager.Instance.ParamterManager.Parameter.KerfCheckItem)
                    .AttachResult(dic_result, SDCManager.Instance.ParamterManager.Parameter.CleaningRecipeItem.CutWaterRecipeItem);
                Report(dic_result, eECIDChange.Modify);
            }
            catch(Exception ex)
            {
                LogService.LogInfoException(ex);
            }

        }

        public void ECIDParameterReport(params object[] parameters)
        {
            if (_driver == null || !_driver.IsInited)
            {
                return;
            }
            try
            {
                Dictionary<string, string> prameter_dic = new Dictionary<string, string>();
                foreach (var param in parameters)
                {
                    prameter_dic = prameter_dic.Concat(param.GetPorperties().Dic).ToDictionary(k => k.Key, v => v.Value);
                }
                Report(prameter_dic, eECIDChange.Modify);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }


        private void Report(Dictionary<string, string> dic_result, eECIDChange eCIDChangeType)
        {
            if (!dic_result.Any())
            {
                return;
            }
            Task.Run(() =>
            {
                try
                {
                    ECIDReport_C2S data = new ECIDReport_C2S();
                    data.ECIDDic = dic_result;
                    data.ECIDChangeType = eECIDChange.Modify;
                    var reply = _driver.AsyncSendWithTimeOut(data, 1000, "");
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                    //LogService.LogErrorAlarm(ex.ToString());
                }
            });
        }

    }

    public static class ParameterBaseExtension
    {
        public static void WriteAndCimReport(this ParameterBase parameter)
        {
            parameter.Write();
            if (parameter is FunctionSelectParameter _f_parameter)
            {
                CimReport.Instance.ECIDParameterReport(_f_parameter.Item);
            }
            else if (parameter is UserDefineParameter _u_parameter)
            {
                CimReport.Instance.ECIDParameterReport(_u_parameter.Item);
            }
            else if (parameter is BladeSetupParameter _b_parameter)
            {
                CimReport.Instance.ECIDParameterReport(_b_parameter.SetupParameter);
            }
            else if (parameter is PressureThresholdParameter _p_parameter)
            {
                CimReport.Instance.ECIDParameterReport(_p_parameter.Item);
            }
            else if (parameter is ExtendFunctionParameter _e_parameter)
            {
                CimReport.Instance.ECIDParameterReport(_e_parameter.AdhesiveFilmItem);
                CimReport.Instance.ECIDParameterReport(_e_parameter.IndexCheckItem);
                CimReport.Instance.ECIDParameterReport(_e_parameter.IonizerWindParameter);
                CimReport.Instance.ECIDParameterReport(_e_parameter.ScannerItem);
                CimReport.Instance.ECIDParameterReport(_e_parameter.SubCTExItem);
                CimReport.Instance.ECIDParameterReport(_e_parameter.SubCTSetupItem);
                CimReport.Instance.ECIDParameterReport(_e_parameter.SetupSafeItem);
            }
            else if (parameter is WashParameter _w_parameter)
            {
                CimReport.Instance.ECIDParameterReport(_w_parameter.Item.WaterProcessParameters);
                CimReport.Instance.ECIDParameterReport(_w_parameter.Item.CutWaterSetUpItem);
                CimReport.Instance.ECIDParameterReport(_w_parameter.Item.WashSetUpItem);
            }
            else if (parameter is CleaningParameter _c_parameter)
            {
                CimReport.Instance.ECIDParameterReport(_c_parameter.Item);
            }
            else if (parameter is WarmParameter _warm_parameter)
            {
                CimReport.Instance.ECIDParameterReport(_warm_parameter.Item);
            }

        }


    }
}
