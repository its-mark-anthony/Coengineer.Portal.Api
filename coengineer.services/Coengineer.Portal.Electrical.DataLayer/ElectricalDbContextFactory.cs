using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Coengineer.Portal.Electrical.DataLayer
{
    public class ElectricalDbContextFactory : IDesignTimeDbContextFactory<ElectricalDbContext>
    {
        public ElectricalDbContext CreateDbContext(string[] args)
        {
            // Dummy connection string to generate the migration
            var connectionString = "Integrated Security=true;Pooling=true;";

            // Return the whole db context for configuration
            DbContextOptionsBuilder<DbContextBase> _opt = new();
            _opt.UseNpgsql(connectionString);
            return new ElectricalDbContext(_opt.Options);
        }
    }
}
