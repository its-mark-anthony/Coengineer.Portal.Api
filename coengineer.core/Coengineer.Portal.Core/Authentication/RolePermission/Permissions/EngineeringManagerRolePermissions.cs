using Coengineer.Portal.Shared;
using System.Collections.Generic;

namespace Coengineer.Portal.Core
{
    public class EngineeringManagerRolePermissions : IRolePermission
    {
        public ICollection<PermissionCode> GetPermissions()
        {
            return new List<PermissionCode>()
            {
                PermissionCode.EngineeringDbAssetView,
                PermissionCode.EngineeringDbAssetEdit,
                PermissionCode.EngineeringDbProjectEdit,
                PermissionCode.EngineeringDbProjectView,
                PermissionCode.EngineeringDbDeviceTypeEdit,
                PermissionCode.EngineeringDbDeviceTypeView
            };
        }
    }
}
