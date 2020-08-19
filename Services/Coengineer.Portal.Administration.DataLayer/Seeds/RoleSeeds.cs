using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class RoleSeeds : IDbSeed<Role>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(RecordSet);
        }

        public static IEnumerable<Role> RecordSet => CacheRecordSet;

        private static readonly Role[] CacheRecordSet = new Role[]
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
}
