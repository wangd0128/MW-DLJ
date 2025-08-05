using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MXSDC2023.Common
{
    /// <summary>
    /// 对象操作扩展
    /// </summary>
    public static class ObjectHelper
    {
        /// <summary>
        /// 获取静态类型属性值
        /// </summary>
        /// <param name="sender">类型</param>
        /// <param name="propertyName">属性名</param>
        /// <returns>属性值</returns>
        public static object GetProperty(Type sender,string propertyName)
        {
            var info = sender.GetProperty(propertyName);
            return info.GetValue(null);
        }

        /// <summary>
        /// 获取实例对象属性值
        /// </summary>
        /// <param name="sender">实例对象</param>
        /// <param name="propertyName">属性名</param>
        /// <returns>属性值</returns>
        public static object GetProperty(object sender, string propertyName)
        {
            var info = sender.GetType().GetProperty(propertyName);
            return info.GetValue(sender);
        }

        /// <summary>
        /// 浅表复制(从目标对象复制到原对象)
        /// </summary>
        /// <typeparam name="T">原对象类型</typeparam>
        /// <param name="sender">原对象</param>
        /// <param name="other">目标对象</param>
        public static void CopyValue<T>(this T sender, T other)
        where T : class
        {
            var propertys = sender.GetType().GetProperties();
            foreach (var item in propertys)
            {
                var value = item.GetValue(other);

                if (item.CanWrite)
                {
                    item.SetValue(sender, value);
                }
            }

        }

        /// <summary>
        /// 浅表克隆(从原对象克隆出新对象)
        /// </summary>
        /// <typeparam name="T">原类型</typeparam>
        /// <param name="sender">原对象</param>
        /// <returns>克隆值</returns>
        public static T CloneValue<T>(this T sender)
        where T : class
        {
            T newValue = default(T);
            var propertys = sender.GetType().GetProperties();
            foreach (var item in propertys)
            {
                var value = item.GetValue(sender);
                item.SetValue(newValue, value);
            }

            return newValue;
        }
    }
}
