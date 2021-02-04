using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class PermissionSeeds : IDbSeed<Permission>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Permission>().HasData(RecordSet);
        }

        public static IEnumerable<Permission> RecordSet => CacheRecordSet;

        private static readonly Permission[] CacheRecordSet = new Permission[]
        {
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.ApproverView,
                Name = PermissionCode.ApproverView.ToString(),
                Description = "Can view the approval-path list",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.ApproverEdit,
                Name = PermissionCode.ApproverEdit.ToString(),
                Description = "Can edit approval-path list",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },

            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.ApprovalPathView,
                Name = PermissionCode.ApprovalPathView.ToString(),
                Description = "Can view the approval-path list",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.ApprovalPathEdit,
                Name = PermissionCode.ApprovalPathEdit.ToString(),
                Description = "Can edit approval-path list",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },

            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.UserView,
                Name = PermissionCode.UserView.ToString(),
                Description = "Can view its own user profile",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.UserEdit,
                Name = PermissionCode.UserEdit.ToString(),
                Description = "Can edit its own user profile",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.UserManage,
                Name = PermissionCode.UserManage.ToString(),
                Description = "Can Manage Users Data and assign roles and permission to user",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },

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
            },
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.CompanyEdit,
                Name = PermissionCode.CompanyEdit.ToString(),
                Description = "Can Edit Companies",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.CompanyView,
                Name = PermissionCode.CompanyView.ToString(),
                Description = "Can View Companies",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.CompanyManage,
                Name = PermissionCode.CompanyManage.ToString(),
                Description = "Can Manage Companies",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },

            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.DepartmentEdit,
                Name = PermissionCode.DepartmentEdit.ToString(),
                Description = "Can Edit Departments",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.DepartmentView,
                Name = PermissionCode.DepartmentView.ToString(),
                Description = "Can View Departments",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.DepartmentManage,
                Name = PermissionCode.DepartmentManage.ToString(),
                Description = "Can Manage Departments",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },

            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.PositionEdit,
                Name = PermissionCode.PositionEdit.ToString(),
                Description = "Can Edit Positions",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.PositionView,
                Name = PermissionCode.PositionView.ToString(),
                Description = "Can View Positions",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.PositionManage,
                Name = PermissionCode.PositionManage.ToString(),
                Description = "Can Manage Positions",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },
            new Permission()
            {
                Id = Guid.NewGuid(),
                Code = PermissionCode.GeneralSettingManage,
                Name = PermissionCode.GeneralSettingManage.ToString(),
                Description = "Can Manage General Settings",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            }
        };
    }
}
