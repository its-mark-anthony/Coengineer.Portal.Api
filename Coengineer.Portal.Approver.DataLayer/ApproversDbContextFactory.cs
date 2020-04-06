using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Coengineer.Portal.Approver.DataLayer
{
    public class ApproversDbContextFactory : IDesignTimeDbContextFactory<ApproversDbContext>
    {
        public ApproversDbContext CreateDbContext(string[] args)
        {
            // Dummy connection string to generate the migration
            var connectionString = "Integrated Security=true;Pooling=true;";

            // Return the whole db context for configuration
            DbContextOptionsBuilder<ApproversDbContext> _opt = new DbContextOptionsBuilder<ApproversDbContext>();
            _opt.UseNpgsql(connectionString);
            return new ApproversDbContext(_opt.Options);
        }
    }
}
