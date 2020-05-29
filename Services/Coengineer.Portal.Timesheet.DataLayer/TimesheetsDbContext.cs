using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetsDbContext : DbContextBase
    {
        public DbSet<Timesheet> Timesheets { get; set; }
        public DbSet<TimesheetDaily> TimesheetDailies { get; set; }
        public DbSet<TimesheetEntry> TimesheetEntries { get; set; }
        public DbSet<TimesheetApprovalHistory> TimesheetApprovalHistories { get; set; }

        public TimesheetsDbContext(DbContextOptions<DbContextBase> options)
            : base(options)
        {
        }

        public TimesheetsDbContext(IDbConfig dbConfig)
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

            base.OnModelCreating(modelBuilder);
        }
    }
}
