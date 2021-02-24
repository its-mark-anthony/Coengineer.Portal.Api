using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Coengineer.Portal.Job.DataLayer
{
    public class JobDbContextFactory : IDesignTimeDbContextFactory<JobDbContext>
    {
        public JobDbContext CreateDbContext(string[] args)
        {
            // Dummy connection string to generate the migration
            var connectionString = "Integrated Security=true;Pooling=true;";

            // Return the whole db context for configuration
            DbContextOptionsBuilder<DbContextBase> _opt = new DbContextOptionsBuilder<DbContextBase>();
            _opt.UseSqlServer(connectionString);
            return new JobDbContext(_opt.Options);
        }
    }
}
