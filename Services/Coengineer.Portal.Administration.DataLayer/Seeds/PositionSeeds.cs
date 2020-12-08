using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class PositionSeeds : IDbSeed<Position>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Position>().HasData(RecordSet);
        }

        public static IEnumerable<Position> RecordSet => CacheRecordSet;

        private static readonly Position[] CacheRecordSet = new Position[]
        {
            new Position()
            {
                Id = Guid.NewGuid(),
                Name = "Administrator",
                Type = PositionType.Template,
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },

            new Position()
            {
                Id = Guid.NewGuid(),
                Name = "Manager",
                Type = PositionType.Template,
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },

            new Position()
            {
                Id = Guid.NewGuid(),
                Name = "Supervisor",
                Type = PositionType.Template,
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },

            new Position()
            {
                Id = Guid.NewGuid(),
                Name = "Software Engineer",
                Type = PositionType.Template,
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },

            new Position()
            {
                Id = Guid.NewGuid(),
                Name = "Project Manager",
                Type = PositionType.Template,
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            }
        };
    }
}
