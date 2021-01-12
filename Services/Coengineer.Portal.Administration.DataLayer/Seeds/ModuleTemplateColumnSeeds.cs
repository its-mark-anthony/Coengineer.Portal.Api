using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ModuleTemplateColumnSeeds : IDbSeed<ModuleTemplateColumn>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ModuleTemplateColumn>().HasData(RecordSet);
        }

        public static IEnumerable<ModuleTemplateColumn> RecordSet => CacheRecordSet;

        private static readonly ModuleTemplateColumn[] CacheRecordSet = new ModuleTemplateColumn[]
        {
            // Timesheet
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("employeeId", EntityType.User).Id,
                FieldName = "employeeId",
                Operator = DataOperator.None,
                DisplayOrder = 1
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("userName", EntityType.User).Id,
                FieldName = "userNames",
                Operator = DataOperator.None,
                DisplayOrder = 2
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("email", EntityType.User).Id,
                FieldName = "emails",
                Operator = DataOperator.None,
                DisplayOrder = 3
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("mobilePhone", EntityType.User).Id,
                FieldName = "mobilePhone",
                Operator = DataOperator.None,
                DisplayOrder = 4
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Period", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("dateEntry", EntityType.Timesheet).Id,
                FieldName = "dateEntry",
                Operator = DataOperator.None,
                DisplayOrder = 5
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("timeIn", EntityType.Timesheet).Id,
                FieldName = "timeIn",
                Operator = DataOperator.None,
                DisplayOrder = 6
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("timeOut", EntityType.Timesheet).Id,
                FieldName = "timeOut",
                Operator = DataOperator.None,
                DisplayOrder = 7
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("totalHours", EntityType.Timesheet).Id,
                FieldName = "totalHours",
                Operator = DataOperator.Sum,
                DisplayOrder = 8
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("projectName", EntityType.Project).Id,
                FieldName = "projectNames",
                Operator = DataOperator.None,
                DisplayOrder = 9
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("taskName", EntityType.Task).Id,
                FieldName = "taskNames",
                Operator = DataOperator.None,
                DisplayOrder = 10
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("comment", EntityType.Timesheet).Id,
                FieldName = "comment",
                Operator = DataOperator.None,
                DisplayOrder = 11
            },

            // Time off
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("employeeId", EntityType.User).Id,
                FieldName = "employeeId",
                Operator = DataOperator.None,
                DisplayOrder = 1
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("userName", EntityType.User).Id,
                FieldName = "userNames",
                Operator = DataOperator.None,
                DisplayOrder = 2
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("email", EntityType.User).Id,
                FieldName = "emails",
                Operator = DataOperator.None,
                DisplayOrder = 3
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("mobilePhone", EntityType.User).Id,
                FieldName = "mobilePhone",
                Operator = DataOperator.None,
                DisplayOrder = 4
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Period", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("dateEntry", EntityType.Timeoff).Id,
                FieldName = "dateEntry",
                Operator = DataOperator.None,
                DisplayOrder = 5
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("type", EntityType.Timeoff).Id,
                FieldName = "types",
                Operator = DataOperator.None,
                DisplayOrder = 6
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("range", EntityType.Timeoff).Id,
                FieldName = "ranges",
                Operator = DataOperator.None,
                DisplayOrder = 7
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("durationInHours", EntityType.Timeoff).Id,
                FieldName = "durationInHours",
                Operator = DataOperator.Sum,
                DisplayOrder = 8
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("comment", EntityType.Timeoff).Id,
                FieldName = "comment",
                Operator = DataOperator.None,
                DisplayOrder = 9
            },
        };

        private static ModuleTemplateColumnGroup GetModuleTemplateGroup(string groupName, ModuleCode code)
        {
            return ModuleTemplateColumnGroupSeeds.RecordSet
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
