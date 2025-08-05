using MaxwellFramework.Core.Attributes;
using MXSDC2023.Common;
using MXSDC2023.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sodron_BBD;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Markup;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace MXSDC2023.Device.BBD
{
    [Singleton]
    public class BBDConfigWatcher
    {

        private readonly string _BBDConfigFile = "BBDConfig.json";

        private CustomConfig customConfig;

        private object safeLock = new object();

        private static readonly Lazy<BBDConfigWatcher> instance = new Lazy<BBDConfigWatcher>();

        private Guid ID;

        public BBDConfigWatcher() {
            ID = Guid.NewGuid();
            customConfig = IoC.Get<CustomConfig>();
            customConfig.OnConfigUpdated -= CustomConfig_OnConfigUpdated;
            customConfig.OnConfigUpdated += CustomConfig_OnConfigUpdated;
        }

        public void Init()
        {
            lock (safeLock)
            {
                try
                {
                    var _path = Path.Combine(Environment.CurrentDirectory, _BBDConfigFile);
                    if (!File.Exists(_path))
                    {
                        string json = JsonConvert.SerializeObject(new
                        {
                            Desciption = "参数：int类型 1：调用低敏感模型  2：调用高敏感模型",
                            DetectionMode = 0
                        }, Formatting.Indented); // 格式化缩进

                        // 写入文件（显式UTF-8）
                        File.WriteAllText(_path, json, Encoding.UTF8);
                    }
                    customConfig.Init(_path);
                    DetectionMode_Set();
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            }
        }

        private void CustomConfig_OnConfigUpdated(object sender, EventArgs e)
        {
            LogService.LogDebugInfo($"BBDConfigWatcher {ID}");
            DetectionMode_Set();
        }

        private void DetectionMode_Set()
        {
            try
            {
                var value = customConfig?.GetValue("DetectionMode");
                if (int.TryParse(value, out int _value))
                {
                    if (_value == 1 || _value == 2)
                    {
                        if (BoardManager.GetInstance().connected)
                        {
                            BoardManager.GetInstance().DetectionMode_Set(_value);
                           // Thread.Sleep(1000);
                          //  BoardManager.GetInstance().Disconnect();
                            //参数：int类型 1：调用低敏感模型  2：调用高敏感模型
                            LogService.LogDebugInfo($"切换模型成功 {_value}");
                            return;
                        }
                    }
                }
                LogService.LogDebugInfo($"切换模型失败 {value}, 连接: {BoardManager.GetInstance().connected}");
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }
        }
    }
}
