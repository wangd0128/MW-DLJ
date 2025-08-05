using MwFramework.ManagerService;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Common
{
    /// <summary>
    /// 拷贝扩展类
    /// </summary>
    public static class CommonReflectionExtension
    {
        /// <summary>
        /// IParamterItem的深拷贝
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="me">对象</param>
        /// <returns>深拷贝对象</returns>
        public static object DeepCloneParamItem<T>(this T me) 
            where T : IParameterItem
        {
            object clone = Activator.CreateInstance(me.GetType());

            FieldInfo[] fileds = me.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance);

            for (int i = 0; i < fileds.Length; ++i)
            {
                FieldInfo fld = fileds[i];
                object value = fld.GetValue(me);

                if (value == null)
                    continue;

                if (IsGenericList(value))
                {
                    Type t = fld.GetValue(me).GetType();
                    int listCount = (int)t.GetProperty("Count").GetValue(fld.GetValue(me), null);

                    for (int index = 0; index < listCount; index++)
                    {
                        object obj = t.GetMethod("get_Item").Invoke(fld.GetValue(me), new object[] { index });

                        if (IsIParameterItem(obj))
                        {
                            obj = DeepCloneParamItem(obj as IParameterItem);
                        }

                        fld.GetValue(clone).GetType().GetMethod("Add").Invoke(fld.GetValue(clone), new object[] { obj });
                    }
                }
                else if (IsIParameterItem(value))
                {
                    Type t = clone.GetType();
                    fld.SetValue(clone, DeepCloneParamItem(value as IParameterItem));
                }
                else
                {
                    fld.SetValue(clone, value);
                }
            }
            return clone;
        }

        /// <summary>
        /// Recipe的深拷贝
        /// </summary>
        /// <typeparam name="T">类型</typeparam>
        /// <param name="me">对象</param>
        /// <returns>深拷贝对象</returns>
        public static object DeepCloneRecipe<T>(this T me) 
            where T : IRecipeParameter
        {
            object clone = Activator.CreateInstance(me.GetType());

            FieldInfo[] fileds = me.GetType().GetFields(BindingFlags.NonPublic | BindingFlags.Instance);

            for (int i = 0; i < fileds.Length; ++i)
            {
                FieldInfo fld = fileds[i];
                object value = fld.GetValue(me);

                if (value == null)
                    continue;

                if (IsGenericList(value))
                {
                    Type t = fld.GetValue(me).GetType();
                    int listCount = (int)t.GetProperty("Count").GetValue(fld.GetValue(me), null);

                    for (int index = 0; index < listCount; index++)
                    {
                        object obj = t.GetMethod("get_Item").Invoke(fld.GetValue(me), new object[] { index });

                        if (IsIRecipeParameter(obj))
                        {
                            obj = DeepCloneRecipe(obj as IRecipeParameter);
                        }

                        fld.GetValue(clone).GetType().GetMethod("Add").Invoke(fld.GetValue(clone), new object[] { obj });
                    }
                }
                else if (IsIRecipeParameter(value))
                {
                    Type t = clone.GetType();
                    fld.SetValue(clone, DeepCloneRecipe(value as IRecipeParameter));
                }
                else
                {
                    fld.SetValue(clone, value);
                }
            }
            return clone;
        }

        /// <summary>
        /// 判断对象是否为集合类型对象
        /// </summary>
        /// <param name="o">对象</param>
        /// <returns>true:是 false:否</returns>
        private static bool IsGenericList(object o)
        {
            Type t = o.GetType();
            return t.IsGenericType && (o is IList);
        }

        /// <summary>
        /// 判断对象是否为IParameterItem类型对象
        /// </summary>
        /// <param name="o">对象</param>
        /// <returns>true:是 false:否</returns>
        private static bool IsIParameterItem(object o)
        {
            Type t = o.GetType();
            Type[] types = t.GetInterfaces();

            for (int i = 0; i < types.Length; i++)
            {
                if (types[i] == typeof(IParameterItem))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 判断对象是否为IRecipeParameter类型对象
        /// </summary>
        /// <param name="o">对象</param>
        /// <returns>true:是 false:否</returns>
        private static bool IsIRecipeParameter(object o)
        {
            Type t = o.GetType();
            Type[] types = t.GetInterfaces();

            for (int i = 0; i < types.Length; i++)
            {
                if (types[i] == typeof(IRecipeParameter))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
