using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class TimeoffUserRolePermissions : IRolePermission
    {
        public ICollection<PermissionCode> GetPermissions()
        {
            return new List<PermissionCode>()
            {
                PermissionCode.CompanyView,
                PermissionCode.DepartmentView,
                PermissionCode.JobView,
                PermissionCode.PositionView,
                PermissionCode.ProjectView,
                PermissionCode.TimeOffEdit,
                PermissionCode.TimeOffView,
                PermissionCode.UserEdit,
                PermissionCode.UserView,
                PermissionCode.ClientView,
                PermissionCode.AttachmentView
            };
        }
    }
}
