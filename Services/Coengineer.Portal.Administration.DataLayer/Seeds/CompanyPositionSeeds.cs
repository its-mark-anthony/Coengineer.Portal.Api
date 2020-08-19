using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CompanyPositionSeeds : IDbSeed<CompanyPosition>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CompanyPosition>().HasData(RecordSet);
        }

        public static IEnumerable<CompanyPosition> RecordSet => CacheRecordSet;

        private static readonly CompanyPosition[] CacheRecordSet = PositionSeeds.RecordSet.Select(position =>
        {
            return new CompanyPosition()
            {
                Id = Guid.NewGuid(),
                CompanyId = CompanySeeds.RecordSet.First().Id,
                PositionId = position.Id,
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            };
        }).ToArray();

    }
}
