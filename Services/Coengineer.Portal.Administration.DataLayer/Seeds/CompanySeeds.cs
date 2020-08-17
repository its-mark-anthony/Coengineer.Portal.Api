using System;
using System.Collections.Generic;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using NodaTime;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class CompanySeeds : IDbSeed<Company>
    {
        public void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Company>().HasData(RecordSet);
        }

        public static IEnumerable<Company> RecordSet => CacheRecordSet;

        private static readonly Company[] CacheRecordSet = new Company[]
        {
            new Company()
            {
                Id = Guid.NewGuid(),
                Name = "Coengineer",
                Description = "A rock solid partner for engineering and electrical services, we're the team you need in your corner.",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            }
        };
    }
}
