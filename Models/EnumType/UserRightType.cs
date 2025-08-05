using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MXSDC2023.Models.EnumType
{
    public enum UserRightType
    {
        ENABLE,
        UNABLE
    }

    public enum UserRoleType
    {
        Administrator = 0,
        Engineer = 1,
        Technician = 3,
        Operator = 2
    }
}
