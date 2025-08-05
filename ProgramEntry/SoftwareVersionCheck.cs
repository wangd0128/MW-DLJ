using MaxwellFramework.Common;
using MaxwellFramework.Core.Tools;
using MaxwellFramework.Layout;
using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.ProgramEntry
{
    /// <summary>
    /// 软件版本确认
    /// </summary>
    public class SoftwareVersionCheck
    {
        public static readonly string LayoutPath = Path.Combine(ProjectManager.baseConfigPath, @"Configuration\Layout.xml");

        public void CheckSoftwareVersion()
        {
            if (File.Exists(LayoutPath))
            {
                // 反序列化配置文件
                Layout layout = SerializerHelper.XmlDeserialize<Layout>(LayoutPath);

                if (layout != null)
                {
                    //获取当前设备配置文件ID
                    var header = layout.Header;

                    if (header != null)
                    {
                        string title = header.Title;

                        //1系列则认为为12寸设备
                        if (title.Contains("1"))
                        {
#if Inch_12
                            LogService.LogDebugInfo("软件版本一致为8/12寸系列设备");
#endif

#if Inch_8
                            LogService.LogDebugInfo($"软件版本与设备版本不一致，软件版本:6/8系列设备，设备版本：{title}");
                            throw new Exception("软件版本与设备版本不一致");
#endif
                        }
                        else if (title.Contains("2"))
                        {
#if Inch_12
                            LogService.LogDebugInfo($"软件版本与设备版本不一致，软件版本:8/12系列设备，设备版本：{title}");
                            throw new Exception("软件版本与设备版本不一致");
#endif

#if Inch_8
                            LogService.LogDebugInfo("软件版本一致为6/8寸系列设备");
#endif
                        }
                    }
                }
            }
        }
    }
}
