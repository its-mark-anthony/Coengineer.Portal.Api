using Coengineer.Portal.Shared;
using System.Collections.Generic;

namespace Coengineer.Portal.Core
{
    public class EngineeringUserRolePermissions : IRolePermission
    {
        public ICollection<PermissionCode> GetPermissions()
        {
            return new List<PermissionCode>()
            {
                PermissionCode.EngineeringDbAssetView,
                PermissionCode.EngineeringDbProjectView,
                PermissionCode.EngineeringDbDeviceTypeView
            };
        }
    }
}
