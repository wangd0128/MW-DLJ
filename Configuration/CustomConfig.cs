using MaxwellFramework.Core.Attributes;
using MXSDC2023.Common;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Configuration
{
    [Singleton]
    public class CustomConfig
    {
        private JObject _configData;
        private string _filePath;
        private FileSystemWatcher watcher;

        private object safefileLock = new object();

        private Guid ID;

        public CustomConfig()
        {
            ID = Guid.NewGuid();    
        }

        public void Init(string filePath)
        {
            _filePath = filePath;
            StartWatching();
            LoadConfig();
        }


        private void LoadConfig()
        {
            lock (safefileLock)
            {
                try
                {
                    // 设置共享模式为允许其他进程读取
                    using (var fileStream = new FileStream(
                        path: _filePath,
                        mode: FileMode.Open,
                        access: FileAccess.Read,
                        share: FileShare.ReadWrite // 关键：允许其他进程读取
                    ))
                    using (var streamReader = new StreamReader(fileStream))
                    {
                        try
                        {
                            var str = streamReader.ReadToEnd();
                            _configData = JObject.Parse(File.ReadAllText(_filePath));
                        }
                        catch (Exception ex)
                        {
                            LogService.LogInfoException(ex);
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogService.LogInfoException(ex);
                }
            }
        }

        private void StartWatching()
        {
            if (watcher == null)
            {
                var watcher = new FileSystemWatcher(Path.GetDirectoryName(_filePath))
                {
                    Filter = Path.GetFileName(_filePath),
                    NotifyFilter = NotifyFilters.LastWrite
                };
                watcher.Changed -= Watcher_Changed;
                watcher.Changed += Watcher_Changed;

                watcher.EnableRaisingEvents = true;
            }
        }

        private void Watcher_Changed(object sender, FileSystemEventArgs e)
        {
            try
            {
                LogService.LogDebugInfo($"CustomConfig {ID}");
                LoadConfig();
                OnConfigUpdated?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                LogService.LogInfoException(ex);
            }

        }

        public event EventHandler OnConfigUpdated;

        public string GetValue(string key)
        {
            return _configData[key]?.ToString();
        }
    }
}
