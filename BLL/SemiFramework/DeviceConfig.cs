using Maxwell.SemiFramework.Models.Helper.Interfaces;
using MwFramework.ManagerService;
using MXSDC2023.BLL.DeviceOperator;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.SemiFramework
{
    [Export(typeof(IDeviceConfig))]
    public class DeviceConfig : IDeviceConfig
    {
        private IGroupService _gs;

        private DeviceManager _deviceManager;

        public DeviceConfig(IGroupService gs)
        {
            _gs = gs;

            _deviceManager = SDCManager.Instance.DeviceManager;
        }

        public string ConvertBackLightName(HardwareDevice device, string lightName)
        {
            if (lightName == "DirLightL")
            {
                return "直光L";
            }
            else if (lightName == "DirLightH")
            {
                return "直光H";
            }
            else if (lightName == "ObliLight1X")
            {
                return "斜光1X";
            }
            else if (lightName == "ObliLight1Y")
            {
                return "斜光1Y";
            }
            else if (lightName == "ObliLight2X")
            {
                return "斜光2X";
            }
            else if (lightName == "ObliLight2Y")
            {
                return "斜光2Y";
            }

            return "Light";
        }

        public string ConvertLightName(HardwareDevice device, string deviceName)
        {
            if (deviceName == "直光L")
            {
                return "DirLightL";
            }
            else if (deviceName == "直光H")
            {
                return "DirLightH";
            }
            else if (deviceName == "斜光1X")
            {
                return "ObliLight1X";
            }
            else if (deviceName == "斜光1Y")
            {
                return "ObliLight1Y";
            }
            else if (deviceName == "斜光2X")
            {
                return "ObliLight2X";
            }
            else if (deviceName == "斜光2Y")
            {
                return "ObliLight2Y";
            }

            return "Light";
        }

        public HardwareDevice GetEdgeInspectCCD()
        {
            return _gs.Devices.Find(w => w.Camera == DeviceManager.Instance.Camera_Low);
        }

        public HardwareDevice GetHighAngleCCD()
        {
            return _gs.Devices.Find(w => w.Camera == DeviceManager.Instance.Camera_Hight);
        }

        public HardwareDevice GetLowAngleCCD()
        {
            return _gs.Devices.Find(w => w.Camera == DeviceManager.Instance.Camera_Low);
        }
    }
}
