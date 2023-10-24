using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class RolePermissionFactory
    {
        private readonly IDictionary<string, IRolePermission> _rolePermissions;

        private RolePermissionFactory()
        {
            _rolePermissions = new Dictionary<string, IRolePermission>()
            {
                { RolePermissionConstants.RoleSystemAdministrator, new SysAdminRolePermissions() },

                { RolePermissionConstants.RoleInternalAdministrator, new InternalAdminRolePermissions() },
                { RolePermissionConstants.RoleInternalManager, new InternalManagerRolePermissions() },
                { RolePermissionConstants.RoleInternalUser, new InternalUserRolePermissions() },

                { RolePermissionConstants.RoleTimeoffApprover, new TimeoffApproverRolePermissions() },
                { RolePermissionConstants.RoleTimeoffUser, new TimeoffUserRolePermissions() },
                { RolePermissionConstants.RoleTimeoffAdministrator, new TimeoffAdminRolePermissions() },

                { RolePermissionConstants.RoleTimesheetApprover, new TimesheetApproverRolePermissions() },
                { RolePermissionConstants.RoleTimesheetUser, new TimesheetUserRolePermissions() },
                { RolePermissionConstants.RoleTimesheetAdministrator, new TimesheetAdminRolePermissions() },

                { RolePermissionConstants.RoleEngineeringManager, new EngineeringManagerRolePermissions() },
                { RolePermissionConstants.RoleEngineeringUser, new EngineeringUserRolePermissions() },

                { RolePermissionConstants.RoleTenantProjectAccess, new TenantProjectAccessRolePermissions() },
            };
        }

        public static RolePermissionFactory InitializeFactories() => new();

        public IRolePermission GetFactory(string role)
        {
            var isObtained = _rolePermissions.TryGetValue(role, out var entityFactory);
            if (!isObtained) throw new KeyNotFoundException();
            return entityFactory;
        }
    }
}
