using MXSDC2023.Models.Parameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace MXSDC2023.Common
{
    /// <summary>
    /// 字符串辅助
    /// </summary>
    public static class StringHelper
    {

        /// <summary>
        /// 是否是1~4的4位整数
        /// </summary>
        /// <param name="msg">源字符串</param>
        /// <returns>
        /// true : 是
        /// <br/>
        /// false: 否
        /// </returns>
        public static bool IsFour_digit_integer(string msg)
        {
            if (msg.Length > 4)
            {
                return false;
            }

            Regex regex = new Regex("[1-4]{4}");
            List<int> list = StringHelper.Four_digit_integer_parse(msg);
            bool isRepeat = list.Distinct().Count () == list.Count;
            bool isFour = Regex.IsMatch(msg, "[1-4]");
            return (isRepeat && isFour);
        }

        /// <summary>
        /// 获取四位整数各位值
        /// </summary>
        /// <param name="msg">源字符串</param>
        /// <returns>整数各位值</returns>
        public static List<int> Four_digit_integer_parse(string msg)
        {
            List<int> integerList = new List<int>();

            string pattern = @"(\d?)(\d?)(\d?)(\d?)";

            Match match = Regex.Match(msg, pattern);

            for (int i = 1; i < msg.Length+1 ; i++)
            {
                if (match.Groups[i].Success)
                {
                    integerList.Add(int.Parse(match.Groups[i].Value));
                }
            }

            return integerList;
        }


        public static int AddTest(int a,int b)
        {
            return a + b;
        }
    }
}
