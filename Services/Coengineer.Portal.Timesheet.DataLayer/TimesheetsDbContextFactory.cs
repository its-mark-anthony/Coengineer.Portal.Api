using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetsDbContextFactory : IDesignTimeDbContextFactory<TimesheetsDbContext>
    {
        public TimesheetsDbContext CreateDbContext(string[] args)
        {
            // Dummy connection string to generate the migration
            var connectionString = "Integrated Security=true;Pooling=true;";

            // Return the whole db context for configuration
            DbContextOptionsBuilder<DbContextBase> _opt = new DbContextOptionsBuilder<DbContextBase>();
            _opt.UseNpgsql(connectionString);
            return new TimesheetsDbContext(_opt.Options);
        }
    }
}
