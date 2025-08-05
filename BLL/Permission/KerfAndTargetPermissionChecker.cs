using MaxwellFramework.Core.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.BLL.Permission
{
    [Singleton]
    public class KerfAndTargetPermissionChecker
    {

        private HashSet<KerfAndTargetPermissionType> _passMap;


        public KerfAndTargetPermissionChecker()
        {
            _passMap = new HashSet<KerfAndTargetPermissionType>();
        }

        public void Add(KerfAndTargetPermissionType permissionIndex) => _passMap.Add(permissionIndex);

        public void Clear() => _passMap.Clear();

        public bool Check()
        {
            if (!_passMap.Contains(KerfAndTargetPermissionType.KerfAndTarget))
            {
                return true;
            }
            else
            {
                return _passMap.Contains(KerfAndTargetPermissionType.AxisOperate)
                    || _passMap.Contains(KerfAndTargetPermissionType.Calibrate);
            }
        }

    }

    public enum KerfAndTargetPermissionType
    {
        KerfAndTarget,
        AxisOperate,
        Calibrate
    }

}
