using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {

            builder
                .HasOne(user => user.Company)
                .WithMany()
                .HasForeignKey(user => user.CompanyId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasOne(user => user.Department)
                .WithMany()
                .HasForeignKey(user => user.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasOne(user => user.Position)
                .WithMany()
                .HasForeignKey(user => user.PositionId)
                .OnDelete(DeleteBehavior.NoAction);

            // User Setting Category
            builder
                .HasMany(user => user.UserSettings)
                .WithOne()
                .HasForeignKey(userSettingCategory => userSettingCategory.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Entity Module Approval Paths
            builder
                .HasMany(user => user.EntityModuleApprovalPaths)
                .WithOne()
                .HasForeignKey(path => path.EntityId)
                .HasPrincipalKey(user => user.Id)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
