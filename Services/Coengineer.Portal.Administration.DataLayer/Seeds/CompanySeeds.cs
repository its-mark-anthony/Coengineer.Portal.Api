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
                Id = new Guid("02c340bb-2498-4714-a065-9a0a381aaeb0"),
                Name = "Coengineer",
                Description = "A rock solid partner for engineering and electrical services, we're the team you need in your corner.",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            },
            new Company()
            {
                Id = new Guid("e6913fd1-2e6b-42d8-a601-3561fac9b3d5"),
                Name = "Lend Lease",
                Description = "Lend Lease",
                CreatedOn = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow)
            }
        };
    }
}
