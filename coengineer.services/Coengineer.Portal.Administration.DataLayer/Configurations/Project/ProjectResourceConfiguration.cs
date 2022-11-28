using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectResourceConfiguration : IEntityTypeConfiguration<ProjectResource>
    {
        public void Configure(EntityTypeBuilder<ProjectResource> builder)
        {
            builder
                .HasAlternateKey(projectResource => new
                { 
                    projectResource.UserId,
                    projectResource.ProjectId,
                    projectResource.ProjectTaskId
                });

            builder.HasOne(resource => resource.Project)
                .WithMany(project => project.ProjectResources)
                .HasForeignKey(resource => resource.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(resource => resource.User)
                .WithMany()
                .HasForeignKey(resource => resource.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(resource => resource.Task)
                .WithMany()
                .HasForeignKey(resource => resource.ProjectTaskId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}