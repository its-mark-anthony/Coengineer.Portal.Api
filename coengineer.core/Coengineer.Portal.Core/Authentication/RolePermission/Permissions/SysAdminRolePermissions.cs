using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class SysAdminRolePermissions : IRolePermission
    {
        public ICollection<PermissionCode> GetPermissions()
        {
            return Enum.GetValues(typeof(PermissionCode))
                .Cast<PermissionCode>()
                .ToList();
        }
    }
}
