using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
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

            builder
                .HasMany(project => project.Budgets)
                .WithOne(task => task.Project)
                .HasForeignKey(task => task.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(project => project.EntityModuleApprovalPaths)
                .WithOne()
                .HasForeignKey(path => path.EntityId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(project => project.ProjectContacts)
                .WithOne(contact => contact.Project)
                .HasForeignKey(contact => contact.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
