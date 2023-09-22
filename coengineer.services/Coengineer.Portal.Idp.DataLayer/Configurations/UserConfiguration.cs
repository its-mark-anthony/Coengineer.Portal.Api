using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Idp.DataLayer.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<AuthUser>
    {
        public void Configure(EntityTypeBuilder<AuthUser> builder)
        {
            builder.ToTable("asp_net_users");

            builder
                .HasOne(u => u.Tenant)
                .WithOne()
                .HasPrincipalKey<AuthTenant>(t => t.Id)
                .HasForeignKey<AuthUser>(u => u.TenantId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
