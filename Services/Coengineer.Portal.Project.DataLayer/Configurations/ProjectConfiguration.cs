using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Project.DataLayer
{
    public class ProjectConfiguration : IEntityTypeConfiguration<Project>
    {
        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder
                .HasMany(project => project.Tasks)
                .WithOne(task => task.Project)
                .HasForeignKey(task => task.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            //builder
            //    .HasMany(project => project.Budgets)
            //    .WithOne(budget => budget.Project)
            //    .HasForeignKey(budget => budget.ProjectId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //builder
            //   .HasMany(project => project.DurationMonths)
            //   .WithOne(duration => duration.Project)
            //   .HasForeignKey(duration => duration.ProjectId)
            //   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
