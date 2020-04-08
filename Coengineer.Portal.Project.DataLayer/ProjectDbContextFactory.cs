using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Coengineer.Portal.Project.DataLayer
{
    public class ProjectDbContextFactory : IDesignTimeDbContextFactory<ProjectDbContext>
    {
        public ProjectDbContext CreateDbContext(string[] args)
        {
            // Dummy connection string to generate the migration
            var connectionString = "Integrated Security=true;Pooling=true;";

            // Return the whole db context for configuration
            DbContextOptionsBuilder<ProjectDbContext> _opt = new DbContextOptionsBuilder<ProjectDbContext>();
            _opt.UseNpgsql(connectionString);
            return new ProjectDbContext(_opt.Options);
        }
    }
}
