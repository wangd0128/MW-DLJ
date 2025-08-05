using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Common
{
    /// <summary>
    /// 特性辅助操作
    /// </summary>
    public static class AttributeHelper
    {
        /// <summary>
        /// 从头实例对象中获取特性对象
        /// </summary>
        /// <typeparam name="T">指定特性类型</typeparam>
        /// <param name="sender">实例对象</param>
        /// <returns>特性对象</returns>
        public static T GetAttributeFromObj<T>(object sender) 
            where T : Attribute
        {
            return sender.GetType().GetField(sender.ToString())
           .GetCustomAttributes(typeof(T), false)
           .Cast<T>()
           .FirstOrDefault();
        }

        /// <summary>
        /// 从对象的指定属性中获取特性
        /// </summary>
        /// <typeparam name="T">指定特性类型</typeparam>
        /// <param name="sender">实例对象</param>
        /// <param name="name">指定属性名</param>
        /// <returns>特性对象</returns>
        public static T GetAttributeFromProperty<T>(object sender,string name) 
            where T : Attribute
        {
            return sender.GetType().GetProperty(name)
           .GetCustomAttributes(typeof(T), false)
           .Cast<T>()
           .FirstOrDefault();
        }
    }
}
