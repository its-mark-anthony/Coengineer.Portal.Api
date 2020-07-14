using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class RolePermissionSeeds
    {
        private readonly List<Role> _roles;
        private readonly List<Permission> _permissions;
        private readonly List<RolePermission> _rolePermissions;

        public RolePermissionSeeds()
        {
            // Create Roles and Permissions Data
            _roles = CreateRoles();
            _permissions = CreatePermissions();
            _rolePermissions = CreateRolePermissions();
        }

        private Permission GetPermissionByCode(PermissionCode permissionCode)
        {
            return _permissions.Find(item => item.Code == permissionCode);
        }

        private Role GetRoleByName(string roleName)
        {
            return _roles.Find(item => item.Name == roleName);
        }

        private List<Role> CreateRoles()
        {
            return new List<Role>()
            {
                new Role()
                {
                    Id = Guid.NewGuid(),
                    Name = RolePermissionConstants.RoleSystemAdministrator,
                    Description = "Can view and manage all resources including development resources",
                    IsSystemAdmin = true,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },

                new Role()
                {
                    Id = Guid.NewGuid(),
                    Name = RolePermissionConstants.RoleInternalAdministrator,
                    Description = "Can view and manage all resources",
                    IsSystemAdmin = false,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Role()
                {
                    Id = Guid.NewGuid(),
                    Name = RolePermissionConstants.RoleInternalSupervisor,
                    Description = "Can view and manage all resources for supervisors",
                    IsSystemAdmin = false,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Role()
                {
                    Id = Guid.NewGuid(),
                    Name = RolePermissionConstants.RoleInternalManager,
                    Description = "Can view and manage all resources for managers",
                    IsSystemAdmin = false,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Role()
                {
                    Id = Guid.NewGuid(),
                    Name = RolePermissionConstants.RoleInternalUser,
                    Description = "Can view and manage all resources for users",
                    IsSystemAdmin = false,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },

                new Role()
                {
                    Id = Guid.NewGuid(),
                    Name = RolePermissionConstants.RoleTimesheetAdministrator,
                    Description = "Can view and manage all resources for timesheets and modify other timesheets",
                    IsSystemAdmin = false,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Role()
                {
                    Id = Guid.NewGuid(),
                    Name = RolePermissionConstants.RoleTimesheetApprover,
                    Description = "Can approve approve other timesheets",
                    IsSystemAdmin = false,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Role()
                {
                    Id = Guid.NewGuid(),
                    Name = RolePermissionConstants.RoleTimesheetUser,
                    Description = "Can view and manage own timesheets",
                    IsSystemAdmin = false,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Role()
                {
                    Id = Guid.NewGuid(),
                    Name = RolePermissionConstants.RoleTimeoffAdministrator,
                    Description = "Can view and manage all resources for timeoffs and modify other timeoffs",
                    IsSystemAdmin = false,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Role()
                {
                    Id = Guid.NewGuid(),
                    Name = RolePermissionConstants.RoleTimeoffApprover,
                    Description = "Can approve approve other timeoffs",
                    IsSystemAdmin = false,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Role()
                {
                    Id = Guid.NewGuid(),
                    Name = RolePermissionConstants.RoleTimeoffUser,
                    Description = "Can view and manage own timeoffs",
                    IsSystemAdmin = false,
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                }
            };
        }

        private List<Permission> CreatePermissions()
        {
            return new List<Permission>()
            {
                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.RoleView,
                    Name = PermissionCode.RoleView.ToString(),
                    Description = "Can View Roles",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },

                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.RoleEdit,
                    Name = PermissionCode.RoleEdit.ToString(),
                    Description = "Can Edit Roles",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.RoleManage,
                    Name = PermissionCode.RoleManage.ToString(),
                    Description = "Can Assign Roles",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },

                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.TimeOffEdit,
                    Name = PermissionCode.TimeOffEdit.ToString(),
                    Description = "Can Edit Timeoff",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.TimeOffView,
                    Name = PermissionCode.TimeOffView.ToString(),
                    Description = "Can View Timeoff",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.TimeOffManage,
                    Name = PermissionCode.TimeOffManage.ToString(),
                    Description = "Can Manage Timeoff",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },

                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.TimesheetEdit,
                    Name = PermissionCode.TimesheetEdit.ToString(),
                    Description = "Can Edit Timesheet",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.TimesheetView,
                    Name = PermissionCode.TimesheetView.ToString(),
                    Description = "Can View Timesheet",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.TimesheetManage,
                    Name = PermissionCode.TimesheetManage.ToString(),
                    Description = "Can Manage Timesheet",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },

                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.ProjectEdit,
                    Name = PermissionCode.ProjectEdit.ToString(),
                    Description = "Can Edit Project",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.ProjectView,
                    Name = PermissionCode.ProjectView.ToString(),
                    Description = "Can View Project",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.ProjectManage,
                    Name = PermissionCode.ProjectManage.ToString(),
                    Description = "Can Manage Project",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },

                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.ReportEdit,
                    Name = PermissionCode.ReportEdit.ToString(),
                    Description = "Can Edit Reports",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.ReportView,
                    Name = PermissionCode.ReportView.ToString(),
                    Description = "Can View Reports",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                },
                new Permission()
                {
                    Id = Guid.NewGuid(),
                    Code = PermissionCode.ReportManage,
                    Name = PermissionCode.ReportManage.ToString(),
                    Description = "Can Manage Reports",
                    CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                }
            };
        }

        private List<RolePermission> CreateRolePermissions()
        {
            var allPermissions = Enum.GetNames(typeof(PermissionCode))
                .Select(item => GetPermissionByCode((PermissionCode)Enum.Parse(typeof(PermissionCode), item)));

            var rolePermissionsMap = new Dictionary<Guid, List<Permission>>()
            {
                {
                    GetRoleByName(RolePermissionConstants.RoleSystemAdministrator).Id,
                    allPermissions.ToList()
                },
                {
                    GetRoleByName(RolePermissionConstants.RoleInternalAdministrator).Id,
                    allPermissions.ToList()
                },
                {
                    GetRoleByName(RolePermissionConstants.RoleInternalManager).Id,
                    allPermissions.ToList()
                },
                {
                    GetRoleByName(RolePermissionConstants.RoleInternalUser).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.TimesheetView),
                        GetPermissionByCode(PermissionCode.TimesheetEdit),
                        GetPermissionByCode(PermissionCode.ProjectView),
                        GetPermissionByCode(PermissionCode.ProjectEdit),
                        GetPermissionByCode(PermissionCode.ReportView),
                        GetPermissionByCode(PermissionCode.ReportEdit),
                        GetPermissionByCode(PermissionCode.TimeOffView),
                        GetPermissionByCode(PermissionCode.TimeOffEdit)
                    }
                },

                // Timesheets
                {
                    GetRoleByName(RolePermissionConstants.RoleTimesheetAdministrator).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.TimesheetView),
                        GetPermissionByCode(PermissionCode.TimesheetEdit),
                        GetPermissionByCode(PermissionCode.TimesheetManage),
                        GetPermissionByCode(PermissionCode.ReportView),
                        GetPermissionByCode(PermissionCode.ReportEdit),
                        GetPermissionByCode(PermissionCode.ReportManage)
                    }
                },
                {
                    GetRoleByName(RolePermissionConstants.RoleTimesheetUser).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.TimesheetView),
                        GetPermissionByCode(PermissionCode.TimesheetEdit)
                    }
                },
                {
                    GetRoleByName(RolePermissionConstants.RoleTimesheetApprover).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.TimesheetView),
                        GetPermissionByCode(PermissionCode.TimesheetEdit),
                        GetPermissionByCode(PermissionCode.TimesheetManage),
                        GetPermissionByCode(PermissionCode.ReportView),
                        GetPermissionByCode(PermissionCode.ReportEdit),
                        GetPermissionByCode(PermissionCode.ReportManage)
                    }
                },

                // Timeoffs
                {
                    GetRoleByName(RolePermissionConstants.RoleTimeoffApprover).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.ReportView),
                        GetPermissionByCode(PermissionCode.ReportEdit),
                        GetPermissionByCode(PermissionCode.ReportManage),
                        GetPermissionByCode(PermissionCode.TimeOffView),
                        GetPermissionByCode(PermissionCode.TimeOffEdit),
                        GetPermissionByCode(PermissionCode.TimeOffManage)
                    }
                },
                {
                    GetRoleByName(RolePermissionConstants.RoleTimeoffUser).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.TimeOffView),
                        GetPermissionByCode(PermissionCode.TimeOffEdit)
                    }
                },
                {
                    GetRoleByName(RolePermissionConstants.RoleTimeoffAdministrator).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.ReportView),
                        GetPermissionByCode(PermissionCode.ReportEdit),
                        GetPermissionByCode(PermissionCode.ReportManage),
                        GetPermissionByCode(PermissionCode.TimeOffView),
                        GetPermissionByCode(PermissionCode.TimeOffEdit),
                        GetPermissionByCode(PermissionCode.TimeOffManage)
                    }
                }
            };

            var rolePermissions = new List<RolePermission>();
            foreach (var rolePermissionItem in rolePermissionsMap)
            {
                var rolePermissionGroup = new List<RolePermission>();
                rolePermissionItem.Value?.ForEach(permission =>
                {
                    // Ignore undefined permissions suchs as None
                    if (Equals(permission, null)) return;

                    rolePermissionGroup.Add(new RolePermission()
                    {
                        Id = Guid.NewGuid(),
                        RoleId = rolePermissionItem.Key,
                        PermissionId = permission.Id,
                        CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
                    });
                });
                rolePermissions.AddRange(rolePermissionGroup);
            }
            return rolePermissions;
        }

        public RolePermissionSeeds SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(_roles);
            modelBuilder.Entity<Permission>().HasData(_permissions);
            modelBuilder.Entity<RolePermission>().HasData(_rolePermissions);
            return this;
        }
    }
}
