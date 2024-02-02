using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class InternalUserRolePermissions : IRolePermission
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
                PermissionCode.ProjectPatchEdit,
                PermissionCode.TimeOffEdit,
                PermissionCode.TimeOffView,
                PermissionCode.TimesheetEdit,
                PermissionCode.TimesheetView,
                PermissionCode.UserEdit,
                PermissionCode.UserView,
                PermissionCode.ClientView,
                PermissionCode.CurrencyView,
                PermissionCode.AttachmentView
            };
        }
    }
}
