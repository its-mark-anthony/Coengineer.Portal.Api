using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ModuteTemplateColumnSeeds : IDbSeed<ModuleTemplateColumn>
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
                Operator = DataOperator.None,
                DisplayOrder = 1
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("userName", EntityType.User).Id,
                Operator = DataOperator.None,
                DisplayOrder = 2
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("email", EntityType.User).Id,
                Operator = DataOperator.None,
                DisplayOrder = 3
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("mobilePhone", EntityType.User).Id,
                Operator = DataOperator.None,
                DisplayOrder = 4
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Period", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("dateFrom", EntityType.Timesheet).Id,
                Operator = DataOperator.None,
                DisplayOrder = 5
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Period", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("dateTo", EntityType.Timesheet).Id,
                Operator = DataOperator.None,
                DisplayOrder = 6
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("timeIn", EntityType.Timesheet).Id,
                Operator = DataOperator.None,
                DisplayOrder = 7
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("timeOut", EntityType.Timesheet).Id,
                Operator = DataOperator.None,
                DisplayOrder = 8
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("totalHours", EntityType.Timesheet).Id,
                Operator = DataOperator.Sum,
                DisplayOrder = 9
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("projectName", EntityType.Project).Id,
                Operator = DataOperator.None,
                DisplayOrder = 10
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("taskName", EntityType.Task).Id,
                Operator = DataOperator.None,
                DisplayOrder = 11
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn("comment", EntityType.Timesheet).Id,
                Operator = DataOperator.None,
                DisplayOrder = 12
            },

            // Time off
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("employeeId", EntityType.User).Id,
                Operator = DataOperator.None,
                DisplayOrder = 1
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("userName", EntityType.User).Id,
                Operator = DataOperator.None,
                DisplayOrder = 2
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("email", EntityType.User).Id,
                Operator = DataOperator.None,
                DisplayOrder = 3
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("mobilePhone", EntityType.User).Id,
                Operator = DataOperator.None,
                DisplayOrder = 4
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Period", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("dateFrom", EntityType.Timeoff).Id,
                Operator = DataOperator.None,
                DisplayOrder = 5
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Period", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("dateTo", EntityType.Timeoff).Id,
                Operator = DataOperator.None,
                DisplayOrder = 6
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("type", EntityType.Timeoff).Id,
                Operator = DataOperator.None,
                DisplayOrder = 7
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("range", EntityType.Timeoff).Id,
                Operator = DataOperator.None,
                DisplayOrder = 8
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("durationInHours", EntityType.Timeoff).Id,
                Operator = DataOperator.Sum,
                DisplayOrder = 9
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn("comment", EntityType.Timeoff).Id,
                Operator = DataOperator.None,
                DisplayOrder = 10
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
