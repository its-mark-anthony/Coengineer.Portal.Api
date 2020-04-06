using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Coengineer.Portal.User.DataLayer
{
    public class UsersDbContextFactory : IDesignTimeDbContextFactory<UsersDbContext>
    {
        public UsersDbContext CreateDbContext(string[] args)
        {
            // Dummy connection string to generate the migration
            var connectionString = "Integrated Security=true;Pooling=true;";

            // Return the whole db context for configuration
            DbContextOptionsBuilder<UsersDbContext> _opt = new DbContextOptionsBuilder<UsersDbContext>();
            _opt.UseNpgsql(connectionString);
            return new UsersDbContext(_opt.Options);
        }
    }
}
