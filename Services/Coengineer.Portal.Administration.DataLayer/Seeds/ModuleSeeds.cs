using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ModuleSeeds : IDbSeed<Module>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Module>().HasData(RecordSet);
        }

        public static IEnumerable<Module> RecordSet => CacheRecordSet;

        private static readonly Module[] CacheRecordSet = new Module[]
        {
            new Module()
            {
                Id = new Guid("e2218e7d-230b-43b6-b742-55c271c7b493"),
                Name = "Administration",
                Description = "This is the module for administrative related functions and services",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Code = ModuleCode.Administration
            },
            new Module()
            {
                Id = new Guid("635fccb7-ceaa-4073-be44-fabf4f34be4b"),
                Name = "Project",
                Description = "This is the module for project related functions and services",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Code = ModuleCode.Project
            },
            new Module()
            {
                Id = new Guid("13bab239-8de0-4485-80ae-81b1c3e14eb0"),
                Name = "Timesheet",
                Description = "This is the module for timesheet related functions and services",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Code = ModuleCode.Timesheet
            },
            new Module()
            {
                Id = new Guid("e126df6f-ff3c-4487-bd75-84b9112a9cf3"),
                Name = "Timeoff",
                Description = "This is the module for timeoff related functions and services",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Code = ModuleCode.Timeoff
            },
            new Module()
            {
                Id = new Guid("bdbfa1b0-8df7-41b4-803b-980f854bad71"),
                Name = "User",
                Description = "This is the module for user related functions and services",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Code = ModuleCode.User
            },
            new Module()
            {
                Id = new Guid("191ff355-66b4-452c-9c7e-75e4960e7b9e"),
                Name = "Company",
                Description = "This is the module for company related functions and services",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Code = ModuleCode.Company
            },
            new Module()
            {
                Id = new Guid("2b1218b0-a24d-4fc4-b8d8-79d79fcdac1b"),
                Name = "Department",
                Description = "This is the module for department related functions and services",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Code = ModuleCode.Department
            },
            new Module()
            {
                Id = new Guid("30ce7479-5d6f-42e9-a25b-e62d1c140a0d"),
                Name = "Task",
                Description = "This is the module for task related functions and services",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Code = ModuleCode.Task
            }
        };
    }
}
