using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public class IcmdDbContextFactory : IDesignTimeDbContextFactory<IcmdDbContext>
    {
        public IcmdDbContext CreateDbContext(string[] args)
        {
            // Dummy connection string to generate the migration
            var connectionString = "Integrated Security=true;Pooling=true;";

            // Return the whole db context for configuration
            DbContextOptionsBuilder<DbContextBase> _opt = new();
            _opt.UseNpgsql(connectionString);
            return new IcmdDbContext(_opt.Options);
        }
    }
}
