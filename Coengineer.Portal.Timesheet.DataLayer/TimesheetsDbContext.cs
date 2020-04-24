using System;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetsDbContext : DbContext
    {
        public DbSet<Timesheet> Timesheets { get; set; }
        public DbSet<TimesheetDaily> TimesheetDailies { get; set; }
        public DbSet<TimesheetEntry> TimesheetEntries { get; set; }
        public DbSet<TimesheetApprovalHistory> TimesheetApprovalHistories { get; set; }

        public TimesheetsDbContext(DbContextOptions<TimesheetsDbContext> options)
            : base(options)
        {
        }

        public TimesheetsDbContext(IDbConfig dbConfig)
            : base(new DbContextOptionsBuilder<DbContext>().UseNpgsql(dbConfig.ConnectionString).Options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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

            modelBuilder.ConfigureNodaTime();
            modelBuilder.UseSnakeCase();
        }
    }
}
