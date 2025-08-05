using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Common
{
    /// <summary>
    /// 进行静态资源类
    /// </summary>
    public static class ProjectStaticResources
    {
        private static bool? _isDemo = null;
        /// <summary>
        /// 是否Demo模式
        /// </summary>
        public static bool IsDemo { get 
            {
                if(!_isDemo.HasValue)
                {
                    bool res = false;
                    if(bool.TryParse(System.Configuration.ConfigurationManager.AppSettings["Demo"],out res))
                    {
                        _isDemo = res;
                    }
                }
                return _isDemo.Value;
            } }
    }
}
