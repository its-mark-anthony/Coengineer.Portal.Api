using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GeneralSettingUserConfiguration : IEntityTypeConfiguration<SettingUser>
    {
        public void Configure(EntityTypeBuilder<SettingUser> builder)
        {
            builder
                .HasOne(setting => setting.User)
                .WithOne()
                .HasForeignKey<SettingUser>(setting => setting.UserId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}