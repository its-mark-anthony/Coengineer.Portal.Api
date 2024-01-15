using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectUserFavoriteConfiguration : IEntityTypeConfiguration<ProjectUserFavorite>
    {
        public void Configure(EntityTypeBuilder<ProjectUserFavorite> builder)
        {
            builder.HasOne(entity => entity.Project)
                .WithOne()
                .HasForeignKey<ProjectUserFavorite>(entity => entity.ProjectId)
                .HasPrincipalKey<Project>(project => project.Id)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(entity => entity.User)
                .WithOne()
                .HasForeignKey<ProjectUserFavorite>(entity => entity.UserId)
                .HasPrincipalKey<User>(user => user.Id)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
