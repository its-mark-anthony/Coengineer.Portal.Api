using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Job.DataLayer
{
    public class JobDbContext : DbContextBase
    {
        public DbSet<Job> Jobs { get; set; }

        public JobDbContext(DbContextOptions<DbContextBase> options)
             : base(options)
        {
        }

        public JobDbContext(IDbConfig dbConfig)
            : base(dbConfig)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<Job>()
                .Property(job => job.ReferenceObject)
                .HasConversion(
                    value => value.SerializeEntity(),
                    value => value.DeserializeEntity<object>());

            base.OnModelCreating(modelBuilder);
        }
    }
}
