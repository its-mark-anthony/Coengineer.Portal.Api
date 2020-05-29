using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class TimeoffDbContext : DbContextBase
    {
        public DbSet<Timeoff> Timeoffs { get; set; }
        public DbSet<TimeoffApprovalHistory> TimeoffApprovalHistories { get; set; }

        public TimeoffDbContext(DbContextOptions<DbContextBase> options)
            : base(options)
        {
        }

        public TimeoffDbContext(IDbConfig dbConfig)
            : base(dbConfig)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Timeoff>()
                .HasMany(timeoff => timeoff.TimeoffApprovalHistories)
                .WithOne()
                .HasForeignKey(history => history.TimeoffId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}
