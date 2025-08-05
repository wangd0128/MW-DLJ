#region 《 版 本 注 释 》
/*----------------------------------------------------------------
 * CLR版本：4.0.30319.42000
 * 命名空间：MXSDC2023.UIComponent.UIHelper
 * 唯一标识：094d4891-51cf-4207-8dfb-a5c745e2b71b
 * 文件名：MultiBoolIsFalseConverter
 * 当前用户域：MW-NB-04709
 * 
 * 创建者：xieleilei
 * 创建时间：2025/6/18 15:04:33
 * 版本：V1.0.0
 * 描述：
 *
 * ----------------------------------------------------------------
 * 修改人：
 * 时间：
 * 修改说明：
 *
 * 版本：V1.0.1
 *----------------------------------------------------------------*/
#endregion
using System;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace MXSDC2023.UIComponent.UIHelper
{
    /// <summary>
    /// 类 名 称 : MultiBoolIsFalseConverter
    /// 描    述 : 多路Bool转换
    /// </summary>
    public class MultiBoolConverter : IMultiValueConverter
    {
        /// <summary>
        /// 与或(True与 False或)
        /// </summary>
        public bool IsAndOr { get; set; } = true;

        /// <summary>
        /// 条件
        /// </summary>
        public bool Condition { get; set; } = true;

        /// <summary>
        /// 结果反制 (True反转 False不变)
        /// </summary>
        public bool ResponseResults { get; set; } = false;

        /// <inheritdoc/>
        public object Convert(object[] values , Type targetType , object parameter , CultureInfo culture)
        {
            var result = IsAndOr ? values.All(v => v is bool v1 && v1 == Condition) : values.Any(v => v is bool v1 && v1 == Condition);
            return ResponseResults ? !result : result;
        }

        /// <inheritdoc/>
        public object[] ConvertBack(object value , Type[] targetTypes , object parameter , CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
