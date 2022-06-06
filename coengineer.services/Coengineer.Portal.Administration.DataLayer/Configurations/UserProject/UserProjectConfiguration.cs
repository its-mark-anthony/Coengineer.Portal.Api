using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class UserProjectConfiguration : IEntityTypeConfiguration<UserProject>
    {
        public void Configure(EntityTypeBuilder<UserProject> builder)
        {
            builder
                .HasAlternateKey(userProject => new { userProject.UserId, userProject.ProjectId });

            builder
                .HasOne(userProject => userProject.User)
                .WithMany(user => user.UserProjects)
                .HasForeignKey(userProject => userProject.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasOne(userProject => userProject.Project)
                .WithMany(user => user.UserProjects)
                .HasForeignKey(userProject => userProject.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
