using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class EngineeringDbContextFactory : IDesignTimeDbContextFactory<EngineeringDbContext>
    {
        public EngineeringDbContext CreateDbContext(string[] args)
        {
            // Dummy connection string to generate the migration
            var connectionString = "Integrated Security=true;Pooling=true;";

            // Return the whole db context for configuration
            DbContextOptionsBuilder<DbContextBase> _opt = new();
            _opt.UseNpgsql(connectionString);
            return new EngineeringDbContext(_opt.Options);
        }
    }
}
