using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timeoff.DataLayer
{
    public class TimeoffDbContext : DbContext
    {
        public DbSet<Timeoff> Timeoffs { get; set; }
        public DbSet<TimeoffApprovalHistory> TimeoffApprovalHistories { get; set; }

        public TimeoffDbContext(DbContextOptions<TimeoffDbContext> options)
            : base(options)
        {
        }

        public TimeoffDbContext(IDbConfig dbConfig)
            : base(new DbContextOptionsBuilder<DbContext>().UseNpgsql(dbConfig.ConnectionString).Options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Timeoff>()
                .HasMany(timeoff => timeoff.TimeoffApprovalHistories)
                .WithOne()
                .HasForeignKey(history => history.TimeoffId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.ConfigureNodaTime();
            modelBuilder.UseSnakeCase();
        }
    }
}
