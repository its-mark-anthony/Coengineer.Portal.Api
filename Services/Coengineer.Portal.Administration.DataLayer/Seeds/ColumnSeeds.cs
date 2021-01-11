using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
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
                Field = "employeeId",
                Name = "Employee Id",
                Type = DataType.String,
                EntityType = EntityType.User
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "userName",
                Name = "User Name",
                Type = DataType.Option,
                EntityType = EntityType.User
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "email",
                Name = "Email",
                Type = DataType.Option,
                EntityType = EntityType.User
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "mobilePhone",
                Name = "Mobile Phone",
                Type = DataType.String,
                EntityType = EntityType.User
            },

            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "projectName",
                Name = "Project Name",
                Type = DataType.Option,
                EntityType = EntityType.Project
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "taskName",
                Name = "Task Name",
                Type = DataType.Option,
                EntityType = EntityType.Task
            },

            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "type",
                Name = "Type",
                Type = DataType.Option,
                EntityType = EntityType.Timeoff
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "range",
                Name = "Range",
                Type = DataType.Option,
                EntityType = EntityType.Timeoff
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "dateFrom",
                Name = "Date From",
                Type = DataType.Date,
                EntityType = EntityType.Timeoff
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "dateTo",
                Name = "Date To",
                Type = DataType.Date,
                EntityType = EntityType.Timeoff
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "durationInHours",
                Name = "Duration (Hours)",
                Type = DataType.Numeric,
                EntityType = EntityType.Timeoff
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "comment",
                Name = "Comment",
                Type = DataType.String,
                EntityType = EntityType.Timeoff
            },

            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "timeIn",
                Name = "Time In",
                Type = DataType.Time,
                EntityType = EntityType.Timesheet
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "timeOut",
                Name = "Time Out",
                Type = DataType.Time,
                EntityType = EntityType.Timesheet
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "comment",
                Name = "Comment",
                Type = DataType.String,
                EntityType = EntityType.Timesheet
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "dateFrom",
                Name = "Date From",
                Type = DataType.Date,
                EntityType = EntityType.Timesheet
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "dateTo",
                Name = "Date To",
                Type = DataType.Date,
                EntityType = EntityType.Timesheet
            },
            new Column()
            {
                Id = Guid.NewGuid(),
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow),
                Field = "totalHours",
                Name = "Total Hours",
                Type = DataType.Numeric,
                EntityType = EntityType.Timesheet
            }
        };
    }
}
