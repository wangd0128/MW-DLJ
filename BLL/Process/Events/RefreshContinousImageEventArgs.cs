using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Process.Events
{
    /// <summary>
    /// 刷新界面连续采集
    /// </summary>
    public class RefreshContinousImageEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 相机ID
        /// </summary>
        public string CameraId { get; private set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="cameraId">相机ID</param>
        public RefreshContinousImageEventArgs(string cameraId)
        {
            CameraId = cameraId;
        }
    }
}
