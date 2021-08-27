using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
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
                ColumnId = GetColumn(nameof(UserReportResponseDto.EmployeeId).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(UserReportDto.EmployeeId).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 1
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.UserName).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(TimesheetReportResponseDto.UserName).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 2
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(UserReportResponseDto.Email).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(UserReportDto.Emails).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 3
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(UserReportResponseDto.MobilePhone).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(UserReportResponseDto.MobilePhone).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 4
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Period", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.DateEntry).ToCamelCase(), EntityType.Timesheet).Id,
                FieldName = nameof(TimesheetReportDto.DateEntry).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 5
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.TimeIn).ToCamelCase(), EntityType.Timesheet).Id,
                FieldName = nameof(TimesheetReportDto.TimeIn).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 6
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.TimeOut).ToCamelCase(), EntityType.Timesheet).Id,
                FieldName = nameof(TimesheetReportDto.TimeOut).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 7
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.TotalHours).ToCamelCase(), EntityType.Timesheet).Id,
                FieldName = nameof(TimesheetReportDto.TotalHours).ToCamelCase(),
                Operator = DataOperator.Sum,
                DisplayOrder = 8
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.ProjectName).ToCamelCase(), EntityType.Project).Id,
                FieldName = nameof(TimesheetReportResponseDto.ProjectName).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 9
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.TaskName).ToCamelCase(), EntityType.Task).Id,
                FieldName = nameof(TimesheetReportResponseDto.TaskName).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 10
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.Comment).ToCamelCase(), EntityType.Timesheet).Id,
                FieldName = nameof(TimesheetReportDto.Comment).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 11
            },

            // Time off
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(UserReportResponseDto.EmployeeId).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(UserReportDto.EmployeeId).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 1
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(TimeoffReportResponseDto.UserName).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(TimeoffReportResponseDto.UserName).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 2
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(UserReportResponseDto.Email).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(UserReportDto.Emails).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 3
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(UserReportResponseDto.MobilePhone).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(UserReportResponseDto.MobilePhone).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 4
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Period", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(TimeoffReportResponseDto.DateEntry).ToCamelCase(), EntityType.Timeoff).Id,
                FieldName = nameof(TimeoffReportDto.DateEntry).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 5
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(TimeoffReportResponseDto.Type).ToCamelCase(), EntityType.Timeoff).Id,
                FieldName = nameof(TimeoffReportDto.Types).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 6
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(TimeoffReportResponseDto.Range).ToCamelCase(), EntityType.Timeoff).Id,
                FieldName = nameof(TimeoffReportDto.Ranges).ToCamelCase(),
                Operator = DataOperator.None,
                DisplayOrder = 7
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(TimeoffReportResponseDto.DurationInHours).ToCamelCase(), EntityType.Timeoff).Id,
                FieldName = nameof(TimeoffReportDto.DurationInHours).ToCamelCase(),
                Operator = DataOperator.Sum,
                DisplayOrder = 8
            },
            new ModuleTemplateColumn()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateGroupId = GetModuleTemplateGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(TimeoffReportResponseDto.Comment).ToCamelCase(), EntityType.Timeoff).Id,
                FieldName = nameof(TimeoffReportDto.Comment).ToCamelCase(),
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
