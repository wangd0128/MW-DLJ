using MaxwellFramework.Core.Attributes;
using MwFramework.Controls.UIControl.Axis;
using MwFramework.Device;
using MwFramework.Device.DFT;
using MwFramework.ManagerService;
using MXSDC2023.BLL;
using MXSDC2023.BLL.DeviceOperator;
using StyletIoC;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Device
{
    /// <summary>
    /// 框架使用类型
    /// </summary>
    [Singleton]
    public class GroupService : IGroupService
    {
        [Inject]
        public IDeviceManager DeviceManager { get; set; }

        /// <summary>
        /// 0:低倍；1高倍
        /// </summary>
        public List<HardwareDevice> Devices { get; private set; } = new List<HardwareDevice>();

        /// <summary>
        /// 不使用
        /// </summary>
        [Obsolete]
        public ILaser Laser => null;

        /// <summary>
        /// 不使用
        /// </summary>
        [Obsolete]
        public IPowerMeter PowerMeter => null;

        /// <summary>
        /// 不使用
        /// </summary>
        [Obsolete]
        public IDiastimeter Diameter => null;

        /// <summary>
        /// 不使用
        /// </summary>
        [Obsolete]
        public IDFT DFT => null;

        /// <summary>
        /// 低倍相机光源
        /// </summary>
        public List<MwLight> LowCameraLights { get; private set; } = new List<MwLight>();

        /// <summary>
        /// 高倍相机光源
        /// </summary>
        public List<MwLight> HighCameraLights { get; private set; } = new List<MwLight>();

        /// <summary>
        /// 根据轴号获取轴信息
        /// </summary>
        /// <param name="id">轴Id</param>
        /// <returns>轴</returns>
        public IAxis GetAxisId(int id)
        {
          return BLL.DeviceOperator.DeviceManager.Instance.GetAxisByName((AxisName)id);
        }

        /// <summary>
        /// Load 初始化加载
        /// </summary>
        public void Load()
        {
            IDeviceList dlist = (IDeviceList)DeviceManager;
            var lightControls = dlist.GetDevices<MwLamp>();
            MXSDC2023.BLL.DeviceOperator.DeviceManager.Instance.LightMap.Clear();
            LowCameraLights = new List<MwLight>() { };
            HighCameraLights = new List<MwLight>() { };
            foreach (var lightControl in lightControls)
            {
                foreach (var lightPara in lightControl.PO.ListLightPara)
                {
                    MwLight _light = new MwLight(lightPara.CategoryName, lightControl, lightPara.Channel);
                    MXSDC2023.BLL.DeviceOperator.DeviceManager.Instance.LightMap.Add(_light, lightControl);
                    if (new string[] { "直光L", "斜光1X", "斜光1Y" }.Contains(lightPara.CategoryName))
                    {
                        LowCameraLights.Add(_light);
                    }
                    if (new string[] { "直光H", "斜光2X", "斜光2Y" }.Contains(lightPara.CategoryName))
                    {
                        HighCameraLights.Add(_light);
                    }
                }
            }
            //var StraightControllor = dlist.GetDevice<MwLamp>("LightControllor1");
            //MXSDC2023.BLL.DeviceOperator.DeviceManager.Instance.StraightControllor = StraightControllor;
            //MwLight lightChannel_High_1 = new MwLight("直光H", StraightControllor, 2);
            //MwLight lightChannel_Low = new MwLight("直光L", StraightControllor, 1);
            //var ObliqueControllor = new MwLamp(dlist.GetDevice<IMwLamp>("LightControllor2"));
            //MXSDC2023.BLL.DeviceOperator.DeviceManager.Instance.ObliqueControllor = ObliqueControllor;
            //MwLight lightChannel_Low_RingX = new MwLight("斜光1X", ObliqueControllor, 0);
            //MwLight lightChannel_Low_RingY = new MwLight("斜光1Y", ObliqueControllor, 1);
            //MwLight lightChannel_High_RingX = new MwLight("斜光2X", ObliqueControllor, 2);
            //MwLight lightChannel_High_RingY = new MwLight("斜光2Y", ObliqueControllor, 3);
            //LowCameraLights = new List<MwLight>() { lightChannel_Low, lightChannel_Low_RingX, lightChannel_Low_RingY };
            Devices.Add(new HardwareDevice()
            {
                AxisX = BLL.DeviceOperator.DeviceManager.Instance.GetAxisByName(AxisName.Axis_X),
                AxisY = BLL.DeviceOperator.DeviceManager.Instance.GetAxisByName(AxisName.Axis_Y_1),
                AxisZ = BLL.DeviceOperator.DeviceManager.Instance.GetAxisByName(AxisName.Axis_Z_1),
                AxisTh = BLL.DeviceOperator.DeviceManager.Instance.GetAxisByName(AxisName.Axis_Theta),
                Camera = BLL.DeviceOperator.DeviceManager.Instance.Camera_Low,
                Lights = new ObservableCollection<MwLight>(LowCameraLights),
            });

           // HighCameraLights = new List<MwLight>() { lightChannel_High_1, lightChannel_High_RingX, lightChannel_High_RingY };
            Devices.Add(new HardwareDevice()
            {
                AxisX = BLL.DeviceOperator.DeviceManager.Instance.GetAxisByName(AxisName.Axis_X),
                AxisY = BLL.DeviceOperator.DeviceManager.Instance.GetAxisByName(AxisName.Axis_Y_1),
                AxisZ = BLL.DeviceOperator.DeviceManager.Instance.GetAxisByName(AxisName.Axis_Z_1),
                AxisTh = BLL.DeviceOperator.DeviceManager.Instance.GetAxisByName(AxisName.Axis_Theta),
                Camera = BLL.DeviceOperator.DeviceManager.Instance.Camera_Hight,
                Lights = new ObservableCollection<MwLight>(HighCameraLights),
            });
        }
    }
}
