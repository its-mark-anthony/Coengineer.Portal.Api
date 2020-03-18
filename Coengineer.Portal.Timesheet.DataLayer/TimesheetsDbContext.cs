using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;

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
    }
}
