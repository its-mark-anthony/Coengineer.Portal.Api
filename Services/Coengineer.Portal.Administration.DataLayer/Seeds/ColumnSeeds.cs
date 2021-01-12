using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ColumnSeeds : IDbSeed<Column>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Column>().HasData(RecordSet);
        }

        public static IEnumerable<Column> RecordSet => CacheRecordSet;

        private static readonly Column[] CacheRecordSet = new Column[]
        {
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(UserReportResponseDto.EmployeeId).ToCamelCase(),
                Name = "Employee Id",
                Type = DataType.String,
                EntityType = EntityType.User
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimesheetReportResponseDto.UserName).ToCamelCase(),
                Name = "User Name",
                Type = DataType.Option,
                EntityType = EntityType.User
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(UserReportResponseDto.Email).ToCamelCase(),
                Name = "Email",
                Type = DataType.Option,
                EntityType = EntityType.User
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(UserReportResponseDto.MobilePhone).ToCamelCase(),
                Name = "Mobile Phone",
                Type = DataType.String,
                EntityType = EntityType.User
            },

            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimesheetReportResponseDto.ProjectName).ToCamelCase(),
                Name = "Project Name",
                Type = DataType.Option,
                EntityType = EntityType.Project
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimesheetReportResponseDto.TaskName).ToCamelCase(),
                Name = "Task Name",
                Type = DataType.Option,
                EntityType = EntityType.Task
            },

            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimeoffReportResponseDto.Type).ToCamelCase(),
                Name = "Type",
                Type = DataType.Option,
                EntityType = EntityType.Timeoff
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimeoffReportResponseDto.Range).ToCamelCase(),
                Name = "Range",
                Type = DataType.Option,
                EntityType = EntityType.Timeoff
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimeoffReportResponseDto.DateEntry).ToCamelCase(),
                Name = "Date Entry",
                Type = DataType.Date,
                EntityType = EntityType.Timeoff
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimeoffReportResponseDto.DurationInHours).ToCamelCase(),
                Name = "Duration (Hours)",
                Type = DataType.Numeric,
                EntityType = EntityType.Timeoff
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimeoffReportResponseDto.Comment).ToCamelCase(),
                Name = "Comment",
                Type = DataType.String,
                EntityType = EntityType.Timeoff
            },

            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimesheetReportResponseDto.TimeIn).ToCamelCase(),
                Name = "Time In",
                Type = DataType.Time,
                EntityType = EntityType.Timesheet
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimesheetReportResponseDto.TimeOut).ToCamelCase(),
                Name = "Time Out",
                Type = DataType.Time,
                EntityType = EntityType.Timesheet
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimesheetReportResponseDto.Comment).ToCamelCase(),
                Name = "Comment",
                Type = DataType.String,
                EntityType = EntityType.Timesheet
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimesheetReportResponseDto.DateEntry).ToCamelCase(),
                Name = "Date Entry",
                Type = DataType.Date,
                EntityType = EntityType.Timesheet
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = nameof(TimesheetReportResponseDto.TotalHours).ToCamelCase(),
                Name = "Total Hours",
                Type = DataType.Numeric,
                EntityType = EntityType.Timesheet
            }
        };
    }
}
