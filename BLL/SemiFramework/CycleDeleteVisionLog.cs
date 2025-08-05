using Maxwell.SemiFramework.Models.Helper.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.SemiFramework
{
    [Export(typeof(ICycleBackMaintanceItem))]
    public class CycleDeleteVisionLog : ICycleBackMaintanceItem
    {
        private TimeSpan _limitTime;

        private List<string> _needDeleteDirs;

        private string[] _imageFilePathArray_long = new string[]
        {
            "HighImage", "HighResult", "LowErrorImage", "KerfCheckErrorImage", "KerfCheckImage", "ErrorImage",
            "EdgeErrorImage","LowErrorImage","HighErrorImage","KefCheckImage","KefCheckErrorImage" ,"LGKefCheckImage","LGKefCheckErrorImage",
            "AlignLogImage","KerfLogImage", "StepConfirmImage",
        };

        private string[] _imageFilePathArray_short = new string[]
        {
            "AutoFocusImage"
        };

        public CycleDeleteVisionLog()
        {
            _needDeleteDirs = new List<string>();

            //30天
            //_limitTime = new TimeSpan(30, 0, 0, 0);
        }

        public bool CheckTimeLimit()
        {
            DateTime currentDate = DateTime.Now;

            _needDeleteDirs.Clear();

            foreach (string filePath in _imageFilePathArray_long.Union(_imageFilePathArray_short))
            {
                string visionLogDir = "D:\\" + filePath;

                if (Directory.Exists(visionLogDir))
                {
                    string[] dirs = Directory.GetDirectories(visionLogDir);

                    foreach (string dir in dirs)
                    {
                        string dirName = dir.Replace(visionLogDir + "\\", "");

                        if (DateTime.TryParseExact(dirName, new string[] { "yyyy-MM-dd", "yyyy-MM-dd-HH-mm-ss" }, System.Globalization.CultureInfo.CurrentCulture, System.Globalization.DateTimeStyles.None, out DateTime date))
                        {
                            if (date != null)
                            {
                                var _limitTime = _imageFilePathArray_long.Contains(filePath) ? new TimeSpan(30, 0, 0, 0) : new TimeSpan(1, 0, 0, 0);
                                if ((currentDate - date) > _limitTime)
                                {
                                    _needDeleteDirs.Add(dir);
                                }
                            }
                        }
                    }
                }
            }

            if (_needDeleteDirs.Count > 0)
                return true;
            else
                return false;
        }

        public Task RunTimeLimitAction()
        {
            Task task = new Task(() =>
            {
                foreach (string dir in _needDeleteDirs)
                {
                    DeleteDir(dir);
                }
            });

            return task;
        }

        /// <summary>
        /// 递归删除文件夹，避免只读文件导致删除不了的情况
        /// </summary>
        /// <param name="dir">文件夹全路径</param>

        private void DeleteDir(string dir)

        {
            if (Directory.Exists(dir)) //判断是否存在   
            {
                foreach (string childName in Directory.GetFileSystemEntries(dir))//获取子文件和子文件夹
                {
                    if (File.Exists(childName)) //如果是文件
                    {
                        FileInfo fi = new FileInfo(childName);

                        if (fi.IsReadOnly)
                        {
                            fi.IsReadOnly = false; //更改文件的只读属性
                        }

                        File.Delete(childName); //直接删除其中的文件    
                    }

                    else
                        DeleteDir(childName); //递归删除子文件夹   
                }

                Directory.Delete(dir, true); //删除空文件夹                    
            }
        }
    }
}
