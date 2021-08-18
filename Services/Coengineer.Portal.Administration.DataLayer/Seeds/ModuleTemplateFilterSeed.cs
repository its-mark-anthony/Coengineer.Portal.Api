using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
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
                ColumnId = GetColumn(nameof(UserReportResponseDto.EmployeeId).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(UserReportDto.EmployeeId).ToCamelCase(),
                DisplayOrder = 1
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.UserName).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(TimesheetReportDto.UserIds).ToCamelCase(),
                DisplayOrder = 2
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(UserReportResponseDto.Email).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(UserReportDto.Emails).ToCamelCase(),
                DisplayOrder = 3
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(UserReportResponseDto.MobilePhone).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(UserReportResponseDto.MobilePhone).ToCamelCase(),
                DisplayOrder = 4
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Period", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.DateEntry).ToCamelCase(), EntityType.Timesheet).Id,
                FieldName = nameof(TimesheetReportDto.DateEntry).ToCamelCase(),
                DisplayOrder = 5
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.TimeIn).ToCamelCase(), EntityType.Timesheet).Id,
                FieldName = nameof(TimesheetReportDto.TimeIn).ToCamelCase(),
                DisplayOrder = 6
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.TimeOut).ToCamelCase(), EntityType.Timesheet).Id,
                FieldName = nameof(TimesheetReportDto.TimeOut).ToCamelCase(),
                DisplayOrder = 7
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.TotalHours).ToCamelCase(), EntityType.Timesheet).Id,
                FieldName = nameof(TimesheetReportDto.TotalHours).ToCamelCase(),
                DisplayOrder = 8
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.ProjectName).ToCamelCase(), EntityType.Project).Id,
                FieldName = nameof(TimesheetReportDto.ProjectNames).ToCamelCase(),
                DisplayOrder = 9
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.TaskName).ToCamelCase(), EntityType.Task).Id,
                FieldName = nameof(TimesheetReportDto.TaskNames).ToCamelCase(),
                DisplayOrder = 10
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timesheet Details", ModuleCode.Timesheet).Id,
                ColumnId = GetColumn(nameof(TimesheetReportResponseDto.Comment).ToCamelCase(), EntityType.Timesheet).Id,
                FieldName = nameof(TimesheetReportDto.Comment).ToCamelCase(),
                DisplayOrder = 11
            },

            // Time off
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(UserReportResponseDto.EmployeeId).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(UserReportDto.EmployeeId).ToCamelCase(),
                DisplayOrder = 1
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(TimeoffReportResponseDto.UserName).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(TimeoffReportDto.UserIds).ToCamelCase(),
                DisplayOrder = 2
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(UserReportResponseDto.Email).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(UserReportDto.Emails).ToCamelCase(),
                DisplayOrder = 3
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("User Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(UserReportResponseDto.MobilePhone).ToCamelCase(), EntityType.User).Id,
                FieldName = nameof(UserReportResponseDto.MobilePhone).ToCamelCase(),
                DisplayOrder = 4
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timeoff Period", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(TimeoffReportResponseDto.DateEntry).ToCamelCase(), EntityType.Timeoff).Id,
                FieldName = nameof(TimeoffReportDto.DateEntry).ToCamelCase(),
                DisplayOrder = 5
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(TimeoffReportResponseDto.Type).ToCamelCase(), EntityType.Timeoff).Id,
                FieldName = nameof(TimeoffReportDto.Types).ToCamelCase(),
                DisplayOrder = 6
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(TimeoffReportResponseDto.Range).ToCamelCase(), EntityType.Timeoff).Id,
                FieldName = nameof(TimeoffReportDto.Ranges).ToCamelCase(),
                DisplayOrder = 7
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(TimeoffReportResponseDto.DurationInHours).ToCamelCase(), EntityType.Timeoff).Id,
                FieldName = nameof(TimeoffReportDto.DurationInHours).ToCamelCase(),
                DisplayOrder = 8
            },
            new ModuleTemplateFilter()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                ModuleTemplateFilterGroupId = GetModuleTemplateFilterGroup("Timeoff Details", ModuleCode.Timeoff).Id,
                ColumnId = GetColumn(nameof(TimeoffReportResponseDto.Comment).ToCamelCase(), EntityType.Timeoff).Id,
                FieldName = nameof(TimeoffReportDto.Comment).ToCamelCase(),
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
