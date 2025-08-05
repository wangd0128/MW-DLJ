using Maxwell.SemiFramework.SecsGem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MXSDC2023.Common
{
    public static class ReflectionExtension
    {
        /// <summary>
        /// 比较俩个对象是否相等
        /// </summary>
        /// <param name="me">原对象</param>
        /// <param name="other">目标对象</param>
        /// <returns>true相等 false不等</returns>
        public static bool EqualEx(this object me, object other)
        {
            PropertyInfo[] properties = me.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            List<PropertyInfo> list = new List<PropertyInfo>();
            for (int i = 0; i < properties.Length; i++)
            {
                if (properties[i].GetCustomAttributes(typeof(XmlIgnoreAttribute), false).Length == 0 && properties[i].GetCustomAttributes(typeof(CimIgnoreAttribute), false).Length == 0)
                {
                    list.Add(properties[i]);
                }
            }

            for (int i = 0; i < list.Count; i++)
            {
                object v1 = list[i].GetValue(me, null);
                object v2 = list[i].GetValue(other, null);
                if (!v1.Equals(v2))
                {
                    LogService.LogDebugInfo($"参数对比失败,属性名:{list[i].Name},值：{v1},{v2}");
                    return false;
                }
            }

            return true;
        }
    }
}
