using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class RolePermissionSeeds : IDbSeed<RolePermission>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RolePermission>().HasData(RecordSet);
        }

        public static IEnumerable<RolePermission> RecordSet => CacheRecordSet;

        private static RolePermission[] CacheRecordSet => GetRecordSet();

        private static RolePermission[] GetRecordSet()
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
                        GetPermissionByCode(PermissionCode.UserView),
                        GetPermissionByCode(PermissionCode.UserEdit),
                        GetPermissionByCode(PermissionCode.TimesheetView),
                        GetPermissionByCode(PermissionCode.TimesheetEdit),
                        GetPermissionByCode(PermissionCode.ProjectView),
                        GetPermissionByCode(PermissionCode.ProjectEdit),
                        GetPermissionByCode(PermissionCode.ReportView),
                        GetPermissionByCode(PermissionCode.ReportEdit),
                        GetPermissionByCode(PermissionCode.TimeOffView),
                        GetPermissionByCode(PermissionCode.TimeOffEdit),
                        GetPermissionByCode(PermissionCode.CompanyView),
                        GetPermissionByCode(PermissionCode.DepartmentView),
                        GetPermissionByCode(PermissionCode.PositionView)
                    }
                },

                // Timesheets
                {
                    GetRoleByName(RolePermissionConstants.RoleTimesheetAdministrator).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.UserView),
                        GetPermissionByCode(PermissionCode.UserEdit),
                        GetPermissionByCode(PermissionCode.TimesheetView),
                        GetPermissionByCode(PermissionCode.TimesheetEdit),
                        GetPermissionByCode(PermissionCode.TimesheetManage),
                        GetPermissionByCode(PermissionCode.ReportView),
                        GetPermissionByCode(PermissionCode.ReportEdit),
                        GetPermissionByCode(PermissionCode.ReportManage),
                        GetPermissionByCode(PermissionCode.ProjectView),
                        GetPermissionByCode(PermissionCode.CompanyView),
                        GetPermissionByCode(PermissionCode.DepartmentView),
                        GetPermissionByCode(PermissionCode.PositionView)
                    }
                },
                {
                    GetRoleByName(RolePermissionConstants.RoleTimesheetUser).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.UserView),
                        GetPermissionByCode(PermissionCode.TimesheetView),
                        GetPermissionByCode(PermissionCode.TimesheetEdit),
                        GetPermissionByCode(PermissionCode.ProjectView),
                        GetPermissionByCode(PermissionCode.CompanyView),
                        GetPermissionByCode(PermissionCode.DepartmentView),
                        GetPermissionByCode(PermissionCode.PositionView)
                    }
                },
                {
                    GetRoleByName(RolePermissionConstants.RoleTimesheetApprover).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.UserView),
                        GetPermissionByCode(PermissionCode.UserEdit),
                        GetPermissionByCode(PermissionCode.TimesheetView),
                        GetPermissionByCode(PermissionCode.TimesheetEdit),
                        GetPermissionByCode(PermissionCode.TimesheetManage),
                        GetPermissionByCode(PermissionCode.ReportView),
                        GetPermissionByCode(PermissionCode.ReportEdit),
                        GetPermissionByCode(PermissionCode.ReportManage),
                        GetPermissionByCode(PermissionCode.ProjectView),
                        GetPermissionByCode(PermissionCode.CompanyView),
                        GetPermissionByCode(PermissionCode.DepartmentView),
                        GetPermissionByCode(PermissionCode.PositionView)
                    }
                },

                // Timeoffs
                {
                    GetRoleByName(RolePermissionConstants.RoleTimeoffApprover).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.UserView),
                        GetPermissionByCode(PermissionCode.UserEdit),
                        GetPermissionByCode(PermissionCode.ReportView),
                        GetPermissionByCode(PermissionCode.ReportEdit),
                        GetPermissionByCode(PermissionCode.ReportManage),
                        GetPermissionByCode(PermissionCode.TimeOffView),
                        GetPermissionByCode(PermissionCode.TimeOffEdit),
                        GetPermissionByCode(PermissionCode.TimeOffManage),
                        GetPermissionByCode(PermissionCode.ProjectView),
                        GetPermissionByCode(PermissionCode.CompanyView),
                        GetPermissionByCode(PermissionCode.DepartmentView),
                        GetPermissionByCode(PermissionCode.PositionView)
                    }
                },
                {
                    GetRoleByName(RolePermissionConstants.RoleTimeoffUser).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.UserView),
                        GetPermissionByCode(PermissionCode.TimeOffView),
                        GetPermissionByCode(PermissionCode.TimeOffEdit),
                        GetPermissionByCode(PermissionCode.ProjectView),
                        GetPermissionByCode(PermissionCode.CompanyView),
                        GetPermissionByCode(PermissionCode.DepartmentView),
                        GetPermissionByCode(PermissionCode.PositionView)
                    }
                },
                {
                    GetRoleByName(RolePermissionConstants.RoleTimeoffAdministrator).Id,
                    new List<Permission> ()
                    {
                        GetPermissionByCode(PermissionCode.UserView),
                        GetPermissionByCode(PermissionCode.UserEdit),
                        GetPermissionByCode(PermissionCode.ReportView),
                        GetPermissionByCode(PermissionCode.ReportEdit),
                        GetPermissionByCode(PermissionCode.ReportManage),
                        GetPermissionByCode(PermissionCode.TimeOffView),
                        GetPermissionByCode(PermissionCode.TimeOffEdit),
                        GetPermissionByCode(PermissionCode.TimeOffManage),
                        GetPermissionByCode(PermissionCode.ProjectView),
                        GetPermissionByCode(PermissionCode.CompanyView),
                        GetPermissionByCode(PermissionCode.DepartmentView),
                        GetPermissionByCode(PermissionCode.PositionView)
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
            return rolePermissions.ToArray();
        }

        private static Permission GetPermissionByCode(PermissionCode permissionCode)
        {
            return PermissionSeeds.RecordSet
                .Where(item => item.Code == permissionCode)
                .FirstOrDefault();
        }

        private static Role GetRoleByName(string roleName)
        {
            return RoleSeeds.RecordSet
                .Where(item => item.Name == roleName)
                .FirstOrDefault();
        }
    }
}
