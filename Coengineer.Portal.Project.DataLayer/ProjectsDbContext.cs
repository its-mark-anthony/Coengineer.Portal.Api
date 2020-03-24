using System;
using Coengineer.Portal.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NodaTime;

namespace Coengineer.Portal.Project.DataLayer
{
    public class ProjectsDbContext : DbContext
    {
        public DbSet<Project> Projects { get; set; }

        public ProjectsDbContext(DbContextOptions<ProjectsDbContext> options)
            : base(options)
        {
        }

        public ProjectsDbContext(IDbConfig dbConfig)
            : base(new DbContextOptionsBuilder<DbContext>().UseNpgsql(dbConfig.ConnectionString).Options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            var localDateConverter =
                new ValueConverter<LocalDateTime, DateTime>(v =>
                    v.ToDateTimeUnspecified(),
                    v => LocalDateTime.FromDateTime(v));

            //TODO (jedds): Initialize in base, and use attribute instead of every entity
            modelBuilder.Entity<Project>()
                .Property(e => e.EndDate)
                .HasConversion(localDateConverter);
            modelBuilder.Entity<Project>()
                .Property(e => e.StartDate)
                .HasConversion(localDateConverter);
            modelBuilder.Entity<Project>()
                .Property(e => e.CreatedOn)
                .HasConversion(localDateConverter);
            modelBuilder.Entity<Project>()
                .Property(e => e.UpdatedOn)
                .HasConversion(localDateConverter);
        }
    }
}
