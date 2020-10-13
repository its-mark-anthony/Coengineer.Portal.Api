using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Coengineer.Portal.Timesheet.DataLayer
{
    public class TimesheetDbContextFactory : IDesignTimeDbContextFactory<TimesheetDbContext>
    {
        public TimesheetDbContext CreateDbContext(string[] args)
        {
            var connectionString = "Integrated Security=true;Pooling=true;";

            // Return the whole db context for configuration
            DbContextOptionsBuilder<DbContextBase> _opt = new DbContextOptionsBuilder<DbContextBase>();
            _opt.UseSqlServer(connectionString);
            return new TimesheetDbContext(_opt.Options);
        }
    }
}
