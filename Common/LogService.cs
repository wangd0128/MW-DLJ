using MaxWellGeneralLog.Extension;
using MXSDC2023.BLL;
using MXSDC2023.Models.LoggerData;
using MXSDC2023.Models.Parameter;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MessageBox = MaxwellControl.Controls.MessageBox;
namespace MXSDC2023.Common
{
    /// <summary>
    /// 日志类
    /// </summary>
    public static class LogService
    {

        /// <summary>
        /// 禁用/启用参数变更记录
        /// </summary>
        /// <param name="enable">启用/禁用</param>
        public static void LogParameterChange(bool enable)
        {
            if (enable)
            {
                _canLogEvent.Set();
            }
            else
            {
                _canLogEvent.Reset();
            }
        }

        /// <summary>
        /// 允许记录参数变更信号
        /// </summary>
        private static ManualResetEventSlim _canLogEvent = new ManualResetEventSlim(false);

        /// <summary>
        /// 参数变更记录日志
        /// </summary>
        /// <param name="e">参数</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static void ParameterObservable_ParameterChanged(ParameterChangedEventArgs e)
        {
            if (!_canLogEvent.Wait(1))
            {
                return;
            }

            LogService.LogInfoProcess($"DMC,{e.PageName},{e.GroupName},{e.ValueName},{e.OldValue},{e.NewValue}", "DMC");
        }

        /// <summary>
        /// 参数变更记录日志
        /// </summary>
        /// <param name="e">参数</param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static void SemiParameterObservable_ParameterChanged(Maxwell.SemiFramework.Data.Common.ParameterChangedEventArgs e)
        {
            if (!_canLogEvent.Wait(1))
            {
                return;
            }

            LogService.LogInfoProcess($"DMC,{e.PageName},{e.GroupName},{e.ValueName},{e.OldValue},{e.NewValue}", "DMC");
        }

        /// <summary>
        /// 显示信息到信息栏(bool属性判断信息是否需要驻留)
        /// </summary>
        public static Action<string, bool> ShowStringToInformationBar { get; set; }


        /// <summary>
        /// 记录日志错误信息
        /// </summary>
        /// <param name="msg">信息内容</param>
        public static void LogError(string msg)
        {
            try
            {
                msg?.LogErrorWrite(LogType.Debug.ToString());
            }
            catch (Exception ex)
            {
                LogInfoException(ex);
            }
        }

        /// <summary>
        /// 记录Alarm信息
        /// </summary>
        /// <param name="msg">信息内容</param>
        public static void LogErrorAlarm(string msg)
        {
            try
            {
                msg?.LogErrorWrite(LogType.Alarm.ToString());
            }
            catch (Exception ex)
            {
                LogInfoException(ex);
            }
        }

        /// <summary>
        /// 记录Process信息
        /// </summary>
        /// <param name="msg">信息内容</param>
        /// <param name="eventId">事件ID</param>
        public static void LogInfoProcess(string msg, string eventId = "")
        {
            try
            {
                //eventId传入空值时，解析传入字符串
                if (eventId == "")
                {
                    string[] msgArray = msg.Split(',');

                    eventId = msgArray[0];
                }

                if (eventId != "")
                {
                    if (msg.Contains(eventId + ","))
                        msg = msg.Replace(eventId + ",", "");
                    else if (msg.Contains(eventId))
                        msg = msg.Replace(eventId, "");
                }

                object loggerMsg = CreateLogObject(eventId, msg);

                string logJsonInfo = JsonConvert.SerializeObject(loggerMsg);

                msg += $";{logJsonInfo}";

                msg?.LogInfoWrite(LogType.Process.ToString(), eventId);
            }
            catch (Exception ex)
            {
                LogInfoException(ex);
            }
        }

        /// <summary>
        /// 记录Operation类型信息
        /// </summary>
        /// <param name="msg">信息内容</param>
        public static void LogInfoOperation(string msg)
        {
            try
            {
                msg?.LogInfoWrite(LogType.Operation.ToString());
            }
            catch (Exception ex)
            {
                LogInfoException(ex);
            }
        }

        /// <summary>
        /// 记录Debug类型信息
        /// </summary>
        /// <param name="msg">信息内容</param>
        public static void LogDebugInfo(string msg)
        {
            try
            {
                msg?.LogInfoWrite(LogType.Debug.ToString());
            }
            catch (Exception ex)
            {
                LogInfoException(ex);
            }

        }

        /// <summary>
        /// 记录程序异常
        /// </summary>
        /// <param name="ex">异常</param>
        /// <param name="isShowException">是否显示异常提示信息</param>
        public static void LogInfoException(Exception ex, bool isShowException = false)
        {

            if (isShowException)
            {
                LogService.LogShowString(ex.Message);
            }
            try
            {
                // 获取异常堆栈信息
                StackTrace trace = new StackTrace(ex, true); // true 表示获取文件名和行号
                StackFrame frame = trace.GetFrame(trace.FrameCount - 1);
                int line = frame.GetFileLineNumber(); // 获取行号
                string fileName = frame.GetFileName(); // 获取文件名
                string method = frame.GetMethod().Name; // 获取方法名
                ex.LogInfoWrite(LogType.Alarm.ToString(), ex.Source, ex.StackTrace, $"方法:{method}, 行:{line} | " + ex.Message);
            }
            catch { }

        }

        /// <summary>
        /// 显示信息到导航栏（日志类型Debug）
        /// </summary>
        /// <param name="value">信息内容</param>
        /// <param name="isNeedKeep">信息内容是否需要驻留</param>
        public static void LogShowString(string value, bool isNeedKeep = false)
        {
            try
            {
                value.LogInfoWrite(LogType.Debug.ToString());
                LogService.ShowStringToInformationBar?.Invoke(value, isNeedKeep);
            }
            catch (Exception ex)
            {
                LogInfoException(ex);
            }
        }

        private static Object CreateLogObject(string eventId, string msg)
        {
            string className = $"MXSDC2023.Models.LoggerData.{eventId}Class";
            Type type = Type.GetType(className);

            if (type != null)
            {
                object instance = Activator.CreateInstance(type);

                if (msg != string.Empty)
                {
                    string[] msgArray = msg.Split(',');

                    PropertyInfo[] properties = type.GetProperties();

                    for (int i = 1; i < properties.Length; i++)
                    {
                        try
                        {
                            var res = AttributeHelper.GetAttributeFromProperty<LoggerInfoAttribute>(instance, properties[i].Name);

                            if (properties[i].Name == "ImagePathList")
                            {
                                //针对eventID特殊处理
                                if (eventId == "ALI")
                                {
                                    if (res != null)
                                    {
                                        List<string> imagePathList = new List<string>();
                                        imagePathList.Add(SDCManager.Instance.ProcessData.CH1AlignImagePath);
                                        imagePathList.Add(SDCManager.Instance.ProcessData.CH2AlignImagePath);

                                        properties[i].SetValue(instance, imagePathList);
                                    }
                                }
                                else if (eventId == "KC1")
                                {
                                    if (res != null)
                                    {
                                        List<string> imagePathList = new List<string>();
                                        imagePathList.Add(SDCManager.Instance.ProcessData.KC1ImagePath);

                                        properties[i].SetValue(instance, imagePathList);
                                    }
                                }
                                else if (eventId == "KC2")
                                {
                                    if (res != null)
                                    {
                                        List<string> imagePathList = new List<string>();
                                        imagePathList.Add(SDCManager.Instance.ProcessData.KC2ImagePath);

                                        properties[i].SetValue(instance, imagePathList);
                                    }
                                }
                            }
                            else
                            {
                                if (res != null)
                                {
                                    properties[i].SetValue(instance, msgArray[i - 1]);
                                }
                            }

                        }
                        catch
                        {

                        }
                    }
                }

                return instance;
            }

            return null;
        }
    }

    /// <summary>
    /// Log类型
    /// </summary>
    public enum LogType:int
    {
        /// <summary>
        /// 过程信息
        /// </summary>
        Process=0,

        /// <summary>
        /// 调试信息
        /// </summary>
        Debug,

        /// <summary>
        /// 操作信息
        /// </summary>
        Operation,

        /// <summary>
        /// 报警信息
        /// </summary>
        Alarm,
    }
}
