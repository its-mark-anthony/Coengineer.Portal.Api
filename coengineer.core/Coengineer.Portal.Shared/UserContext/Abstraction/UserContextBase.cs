using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Shared
{
    public abstract class UserContextBase : IUserContext
    {
        public Guid UserId { get; set; }
        public Guid TenantId { get; set; }
        public Guid CompanyId { get; set; }
        public bool BypassSecurity { get; set; }
        public string DepartmentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string MobilePhone { get; set; }
        public string TimeZone { get; set; }
        public IEnumerable<string> Roles { get; set; }
        public IEnumerable<PermissionCode> Permissions { get; set; }

        public bool HasPermission(params PermissionCode[] requiredPermissions)
            => Permissions?.Intersect(requiredPermissions).Any() ?? false;

        public void Assign(IUserContext userContext)
        {
            if (userContext.UserId == Guid.Empty) return;

            UserId = userContext.UserId;
            TenantId = userContext.TenantId;
            CompanyId = userContext.CompanyId;
            BypassSecurity = userContext.BypassSecurity;
            DepartmentId = userContext.DepartmentId;
            FirstName = userContext.FirstName;
            LastName = userContext.LastName;
            Email = userContext.Email;
            MobilePhone = userContext.MobilePhone;
            TimeZone = userContext.TimeZone;
            Roles = userContext.Roles;
            Permissions = userContext.Permissions;
        }

        public bool IsManager()
        {
            var managerRoles = new List<string>()
            {
                RolePermissionConstants.RoleSystemAdministrator,
                RolePermissionConstants.RoleInternalAdministrator,
                RolePermissionConstants.RoleInternalManager
            };
            return Roles?.Any(role => managerRoles.Contains(role)) ?? false;
        }

        public bool IsApprover()
        {
            var approverRoles = new List<string>()
            {
                RolePermissionConstants.RoleTimesheetApprover,
                RolePermissionConstants.RoleTimeoffApprover
            };
            return Roles?.Any(role => approverRoles.Contains(role)) ?? false;
        }

        public bool HasAccessOnAllProjects()
        {
            var projectManagerRole = new List<PermissionCode>()
            {
                PermissionCode.ProjectTenantView,
                PermissionCode.ProjectTenantManage
            };
            return Permissions?.Any(role => projectManagerRole.Contains(role)) ?? false;
        }
    }
}
