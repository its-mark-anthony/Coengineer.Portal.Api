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
            var localDateConverter =
                new ValueConverter<LocalDateTime, DateTime>(v =>
                    v.ToDateTimeUnspecified(),
                    v => LocalDateTime.FromDateTime(v));

            //TODO (jedds): Initialize in base, and use attribute instead of every entity

            // Timesheet
            modelBuilder.Entity<Timesheet>()
                .Property(e => e.DateFrom)
                .HasConversion(localDateConverter);
            modelBuilder.Entity<Timesheet>()
                .Property(e => e.DateTo)
                .HasConversion(localDateConverter);
            modelBuilder.Entity<Timesheet>()
                .Property(e => e.CreatedOn)
                .HasConversion(localDateConverter);
            modelBuilder.Entity<Timesheet>()
                .Property(e => e.UpdatedOn)
                .HasConversion(localDateConverter);

            // Timesheet Daily
            modelBuilder.Entity<TimesheetDaily>()
                .Property(e => e.DateEntry)
                .HasConversion(localDateConverter);
            modelBuilder.Entity<TimesheetDaily>()
                .Property(e => e.CreatedOn)
                .HasConversion(localDateConverter);
            modelBuilder.Entity<TimesheetDaily>()
                .Property(e => e.UpdatedOn)
                .HasConversion(localDateConverter);

            // Timesheet Entry
            modelBuilder.Entity<TimesheetEntry>()
                .Property(e => e.CreatedOn)
                .HasConversion(localDateConverter);
            modelBuilder.Entity<TimesheetEntry>()
                .Property(e => e.UpdatedOn)
                .HasConversion(localDateConverter);
        }
    }
}
