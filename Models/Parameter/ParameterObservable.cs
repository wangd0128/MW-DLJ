using MXSDC2023.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.Parameter
{
    /// <summary>
    /// 参数变更
    /// </summary>
    public class ParameterObservable : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public static event Action<ParameterChangedEventArgs> ParameterChanged;

        /// <summary>
        /// 属性变更通知
        /// </summary>
        /// <param name="propertyName">属性名称</param>
        protected void OnPropertyChanged([CallerMemberName]string propertyName="")
        {
            PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// 参数设定+通知
        /// </summary>
        /// <param name="oldValue">旧值</param>
        /// <param name="newValue">新值</param>
        /// <param name="getDescription">获取描述</param>
        /// <param name="propertyName">属性名</param>
        protected void SetParameterValue<T>(ref T oldValue,T newValue,Func<T,string> getDescription=null, [CallerMemberName] string propertyName = "")
        {
            if(!oldValue.Equals(newValue))
            {
                var parameterInfo = AttributeHelper.GetAttributeFromProperty<ParameterInfoAttribute>(this, propertyName);
                if (parameterInfo != null)
                {
                    if (getDescription is null)
                    {
                         ParameterChanged?.Invoke(new ParameterChangedEventArgs(parameterInfo.PageName, parameterInfo.GroupName, parameterInfo.ValueName, oldValue, newValue));
                    }
                    else
                    {
                        ParameterChanged?.Invoke(new ParameterChangedEventArgs(parameterInfo.PageName, parameterInfo.GroupName, parameterInfo.ValueName, getDescription(oldValue), getDescription(newValue)));
                    }
                }
            }           
            oldValue = newValue;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


    }

    /// <summary>
    /// 参数变更通知
    /// </summary>
    public class ParameterChangedEventArgs : HandleEventArgs
    {
        /// <summary>
        /// 对应页参数名
        /// </summary>
        public string PageName { get; }

        /// <summary>
        /// 组名称
        /// </summary>
        public string GroupName { get; }

        /// <summary>
        /// 参数名称
        /// </summary>
        public string ValueName { get; }

        /// <summary>
        /// 旧值
        /// </summary>
        public object OldValue { get; }

        /// <summary>
        /// 新值
        /// </summary>
        public object NewValue { get; }


        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="pageName">分页名称</param>
        /// <param name="groupName">组名</param>
        /// <param name="valueName">参数名称</param>
        /// <param name="oldValue">改变之前的值</param>
        /// <param name="newValue">改变之后的值</param>
        public ParameterChangedEventArgs( string pageName, string groupName, string valueName, object oldValue, object newValue)
        {
            PageName = pageName;
            GroupName = groupName;
            ValueName = valueName;
            OldValue = oldValue;
            NewValue = newValue;
        }
    }

    /// <summary>
    /// 参数信息
    /// </summary>
    public class ParameterInfoAttribute : Attribute
    {
        /// <summary>
        /// 对应页参数名
        /// </summary>
        public string PageName { get; }

        /// <summary>
        /// 组名称
        /// </summary>
        public string GroupName { get; }

        /// <summary>
        /// 参数名称
        /// </summary>
        public string ValueName { get; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="pageName">分页名称</param>
        /// <param name="groupName">组名</param>
        /// <param name="valueName">参数名称</param>
        /// <param name="description">描述</param>
        public ParameterInfoAttribute(string pageName, string groupName, string valueName,string description="")
        {
            PageName = pageName;
            GroupName = groupName;
            ValueName = valueName;
            Description = description;
        }
    }

    /// <summary>
    /// 寄存器信息
    /// </summary>
    public class PLCRegisterAddressAttribute : Attribute
    {
        /// <summary>
        /// 分组名称
        /// </summary>
        public string GroupName { get; }

        /// <summary>
        /// block名称
        /// </summary>
        public string StructBlock { get; }

        /// <summary>
        /// 寄存器地址
        /// </summary>
        public string Address { get; }

        /// <summary>
        /// 寄存器数值类型(当源数值类型与目标寄存器数值类型不一致时需声明此映射类型)
        /// </summary>
        public ERegisterType ValueType { get; }

        /// <summary>
        /// 跳过Check阶段
        /// </summary>
        public bool IsSkipCheck { get; }

        public PLCRegisterAddressAttribute(string groupName, string structBlock, string address, ERegisterType type = ERegisterType.Default, bool skipCheck = false)
        {
            GroupName = groupName;
            StructBlock = structBlock;
            Address = address;
            ValueType = type;
            IsSkipCheck = skipCheck;
        }
    }

    /// <summary>
    /// 参数同步时寻找该特性属性的子属性
    /// </summary>
    public class NeedFindSubPropertysAttribute : Attribute
    {

    }

    /// <summary>
    /// 当源数值类型与目标寄存器数值类型不一致时需声明此映射类型
    /// </summary>
    public enum ERegisterType
    {
        /// <summary>
        /// 默认类型无转换
        /// </summary>
        Default,

        /// <summary>
        /// Int转换为Bool
        /// </summary>
        IntToBool,

        /// <summary>
        /// 枚举转换为Int
        /// </summary>
        EnumToInt,
    }
}
