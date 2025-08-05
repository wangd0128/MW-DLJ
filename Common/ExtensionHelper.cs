using Maxwell.SemiFramework.SecsGem;
using MwFramework.ManagerService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Common
{
    public static class ExtensionHelper
    {
        /// <summary>
        /// 集合是否为空
        /// </summary>
        /// <typeparam name="T">指定类型</typeparam>
        /// <param name="collection">集合</param>
        /// <returns>
        /// true : 空
        /// <br/>
        /// false: 非空
        /// </returns>
        public static bool IsNullOrEmpty<T>(this ICollection<T> collection)
        {
            if (collection == null)
            {
                return true;
            }

            if (collection.Count == 0)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 类之间的值类型赋值操作
        /// </summary>
        /// <param name="target">赋值目标</param>
        /// <param name="source">数据源</param>
        /// <exception cref="Exception">复制失败</exception>
        public static void ExValueTypeCopy(this object target, object source)
        {
            if (target == null || source == null)
            {
                throw new Exception("ValueTypeCopy Fail,target or source is null");
            }

            var targetType = target.GetType();
            var sourceType = target.GetType();
            if (targetType.FullName != sourceType.FullName)
            {
                throw new Exception("ValueTypeCopy Fail,target type is different of source");
            }

            var properties = targetType.GetProperties().Where(i => i.PropertyType.IsValueType).ToList();
            for (int i = 0; i < properties.Count; i++)
            {
                properties[i].SetValue(target, properties[i].GetValue(source));
            }
        }

        /// <summary>
        /// 获取指定对象的CIM属性
        /// </summary>
        /// <param name="item">对象</param>
        /// <returns>CIM属性</returns>
        public static CimPorperty GetPorperties<T>(this T item) 
            //where T : IParameterItem
        {
            CimHelper cimHelper = new CimHelper();
            return new CimPorperty() { Dic = cimHelper.PorpertiesValue(item), Obj = item };
        }

        /// <summary>
        /// 比较俩个对象是否相等(浮点以1E-6精度对比)
        /// </summary>
        /// <param name="plc">当前对象</param>
        /// <param name="other">要对比的对象</param>
        /// <returns>是否相等</returns>
        public static bool EqualsEx(this object plc, object other)
        {
            if (other == null) return false;
            if (plc.GetType() == typeof(float))
            {
                float f1 = (float)plc;
                if (other.GetType() == typeof(double))
                {
                    double d1 = (double)other;
                    return Math.Abs(f1 - d1) < 1E-4;
                }
                else if (other.GetType() == typeof(float))
                {
                    double f2 = (float)other;
                    return Math.Abs(f1 - f2) < 1E-4;
                }
                else if (other.GetType() == typeof(int))
                {
                    int i1 = (int)other;
                    return f1.Equals(i1);
                }
                else if (other.GetType() == typeof(short))
                {
                    short s1 = (short)other;
                    return f1.Equals(s1);
                }
            }

            return plc.Equals(other);
        }
    }
}
