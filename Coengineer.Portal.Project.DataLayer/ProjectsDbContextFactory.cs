using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Coengineer.Portal.Project.DataLayer
{
    public class ProjectsDbContextFactory : IDesignTimeDbContextFactory<ProjectsDbContext>
    {
        public ProjectsDbContext CreateDbContext(string[] args)
        {
            // Dummy connection string to generate the migration
            var connectionString = "Integrated Security=true;Pooling=true;";

            // Return the whole db context for configuration
            DbContextOptionsBuilder<ProjectsDbContext> _opt = new DbContextOptionsBuilder<ProjectsDbContext>();
            _opt.UseNpgsql(connectionString);
            return new ProjectsDbContext(_opt.Options);
        }
    }
}
