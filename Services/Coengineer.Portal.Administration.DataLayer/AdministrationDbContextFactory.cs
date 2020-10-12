using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class AdministrationDbContextFactory : IDesignTimeDbContextFactory<AdministrationDbContext>
    {
        public AdministrationDbContext CreateDbContext(string[] args)
        {
            // Dummy connection string to generate the migration
            var connectionString = "Integrated Security=true;Pooling=true;";

            // Return the whole db context for configuration
            DbContextOptionsBuilder<DbContextBase> _opt = new DbContextOptionsBuilder<DbContextBase>();
            _opt.UseSqlServer(connectionString);
            return new AdministrationDbContext(_opt.Options);
        }
    }
}
