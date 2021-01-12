using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ModuleTemplateFilterSeed : IDbSeed<ModuleTemplateFilter>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ModuleTemplateFilter>().HasData(RecordSet);
        }

        public static IEnumerable<ModuleTemplateFilter> RecordSet => CacheRecordSet;

        private static readonly ModuleTemplateFilter[] CacheRecordSet = new ModuleTemplateFilter[]
        {
            // Timesheet
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("employeeId", EntityType.User).Id,
                FieldName = "employeeId",
                DisplayOrder = 1
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("userName", EntityType.User).Id,
                FieldName = "userNames",
                DisplayOrder = 2
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("email", EntityType.User).Id,
                FieldName = "emails",
                DisplayOrder = 3
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("mobilePhone", EntityType.User).Id,
                FieldName = "mobilePhone",
                DisplayOrder = 4
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Period", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("dateEntry", EntityType.Timesheet).Id,
                FieldName = "dateEntry",
                DisplayOrder = 5
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("timeIn", EntityType.Timesheet).Id,
                FieldName = "timeIn",
                DisplayOrder = 6
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("timeOut", EntityType.Timesheet).Id,
                FieldName = "timeOut",
                DisplayOrder = 7
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("totalHours", EntityType.Timesheet).Id,
                FieldName = "totalHours",
                DisplayOrder = 8
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("projectName", EntityType.Project).Id,
                FieldName = "projectNames",
                DisplayOrder = 9
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("taskName", EntityType.Task).Id,
                FieldName = "taskNames",
                DisplayOrder = 10
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("comment", EntityType.Timesheet).Id,
                FieldName = "comment",
                DisplayOrder = 11
            },

            // Time off
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("employeeId", EntityType.User).Id,
                FieldName = "employeeId",
                DisplayOrder = 1
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("userName", EntityType.User).Id,
                FieldName = "userNames",
                DisplayOrder = 2
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("email", EntityType.User).Id,
                FieldName = "emails",
                DisplayOrder = 3
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("mobilePhone", EntityType.User).Id,
                FieldName = "mobilePhone",
                DisplayOrder = 4
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timeoff Period", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("dateEntry", EntityType.Timeoff).Id,
                FieldName = "dateEntry",
                DisplayOrder = 5
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("type", EntityType.Timeoff).Id,
                FieldName = "types",
                DisplayOrder = 6
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("range", EntityType.Timeoff).Id,
                FieldName = "ranges",
                DisplayOrder = 7
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("durationInHours", EntityType.Timeoff).Id,
                FieldName = "durationInHours",
                DisplayOrder = 8
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("comment", EntityType.Timeoff).Id,
                FieldName = "comment",
                DisplayOrder = 9
            },
        };

        private static ModuleTemplateFilterGroup GetModuleTemplateFilterGroup(string groupName, ModuleCode code)
        {
            return ModuleTemplateFilterGroupSeeds.RecordSet
                .Where(item => item.Name.Equals(groupName)
                    && item.ModuleTemplateId == GetModuleTemplateByModuleCode(code).Id)
                .FirstOrDefault();
        }

        private static ModuleTemplate GetModuleTemplateByModuleCode(ModuleCode code)
        {
            return ModuleTemplateSeeds.RecordSet
                .Where(item => item.ModuleId == GetModuleByModuleCode(code).Id)
                .FirstOrDefault();
        }

        private static Module GetModuleByModuleCode(ModuleCode moduleCode)
        {
            return ModuleSeeds.RecordSet
                .Where(item => item.Code == moduleCode)
                .FirstOrDefault();
        }

        private static Column GetColumn(string field, EntityType type)
        {
            return ColumnSeeds.RecordSet
                .Where(item => item.Field.Equals(field)
                    && item.EntityType.Equals(type))
                .FirstOrDefault();
        }

    }
}
