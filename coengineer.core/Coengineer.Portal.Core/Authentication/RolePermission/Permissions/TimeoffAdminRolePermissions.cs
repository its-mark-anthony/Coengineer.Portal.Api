using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class TimeoffAdminRolePermissions : IRolePermission
    {
        public ICollection<PermissionCode> GetPermissions()
        {
            return new List<PermissionCode>()
            {
                PermissionCode.CompanyView,
                PermissionCode.CompanyEdit,
                PermissionCode.CompanyManage,

                PermissionCode.DepartmentView,
                PermissionCode.JobView,
                PermissionCode.PositionView,
                PermissionCode.ProjectView,
                PermissionCode.ReportEdit,
                PermissionCode.ReportManage,
                PermissionCode.ReportView,
                PermissionCode.AttachmentView,
                PermissionCode.TimeOffEdit,
                PermissionCode.TimeOffManage,
                PermissionCode.TimeOffView,
                PermissionCode.UserEdit,
                PermissionCode.UserView,
                PermissionCode.ProjectResourceView,
                PermissionCode.ProjectResourceEdit,
                PermissionCode.ProjectTenantView,
                PermissionCode.ProjectTenantManage,
                PermissionCode.ClientView,
                PermissionCode.ClientEdit,
                PermissionCode.ClientManage,
                PermissionCode.CurrencyView
            };
        }
    }
}
