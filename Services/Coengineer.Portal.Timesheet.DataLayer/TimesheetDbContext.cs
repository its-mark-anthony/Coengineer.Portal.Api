using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetDbContext : DbContextBase
    {
        public DbSet<Timesheet> Timesheets { get; set; }
        public DbSet<TimesheetDaily> TimesheetDailies { get; set; }
        public DbSet<TimesheetEntry> TimesheetEntries { get; set; }
        public DbSet<Timeoff> Timeoffs { get; set; }
        public DbSet<TimeoffRange> TimeoffRanges { get; set; }

        public TimesheetDbContext(DbContextOptions<DbContextBase> options)
            : base(options)
        {
        }

        public TimesheetDbContext(IDbConfig dbConfig, IUserContext userContext)
            : base(dbConfig, userContext)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Timesheet>()
                .HasMany(timesheet => timesheet.TimesheetDailies)
                .WithOne()
                .HasForeignKey(timesheetDaily => timesheetDaily.TimesheetId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TimesheetDaily>()
                .HasMany(timesheetDaily => timesheetDaily.TimesheetEntries)
                .WithOne()
                .HasForeignKey(timesheetEntry => timesheetEntry.TimesheetDailyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TimeoffRange>()
                .HasMany(timeoffRange => timeoffRange.Timeoffs)
                .WithOne()
                .HasForeignKey(timeoff => timeoff.TimeoffRangeId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}
