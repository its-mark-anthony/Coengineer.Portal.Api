using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Idp.DataLayer.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("asp_net_users");

            builder
                .HasOne(u => u.Tenant)
                .WithOne()
                .HasPrincipalKey<Tenant>(t => t.Id)
                .HasForeignKey<ApplicationUser>(u => u.TenantId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
