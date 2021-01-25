using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetDbContext : DbContextBase
    {
        public DbSet<Timesheet> Timesheets { get; set; }
        public DbSet<TimesheetDaily> TimesheetDailies { get; set; }
        public DbSet<TimesheetEntry> TimesheetEntries { get; set; }
        public DbSet<TimesheetApprovalHistory> TimesheetApprovalHistories { get; set; }

        public DbSet<Timeoff> Timeoffs { get; set; }
        public DbSet<TimeoffApprovalHistory> TimeoffApprovalHistories { get; set; }

        public TimesheetDbContext(DbContextOptions<DbContextBase> options)
            : base(options)
        {
        }

        public TimesheetDbContext(IDbConfig dbConfig)
            : base(dbConfig)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Timesheet>()
                .HasMany(timesheet => timesheet.TimesheetDailies)
                .WithOne()
                .HasForeignKey(timesheetDaily => timesheetDaily.TimesheetId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Timesheet>()
                .HasMany(timesheet => timesheet.TimesheetApprovalHistories)
                .WithOne()
                .HasForeignKey(history => history.TimesheetId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TimesheetDaily>()
                .HasMany(timesheetDaily => timesheetDaily.TimesheetEntries)
                .WithOne()
                .HasForeignKey(timesheetEntry => timesheetEntry.TimesheetDailyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Timeoff>()
                .HasMany(timeoff => timeoff.TimeoffApprovalHistories)
                .WithOne()
                .HasForeignKey(history => history.TimeoffId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}
