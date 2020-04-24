using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.Project.DataLayer
{
    public class ProjectDbContext : DbContext
    {
        public DbSet<Project> Projects { get; set; }
        public DbSet<Task> Tasks { get; set; }

        public ProjectDbContext(DbContextOptions<ProjectDbContext> options)
            : base(options)
        {
        }

        public ProjectDbContext(IDbConfig dbConfig)
            : base(new DbContextOptionsBuilder<DbContext>().UseNpgsql(dbConfig.ConnectionString).Options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Project>()
                .HasMany(project => project.Tasks)
                .WithOne()
                .HasForeignKey(task => task.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.ConfigureNodaTime();
            modelBuilder.UseSnakeCase();
        }
    }
}
