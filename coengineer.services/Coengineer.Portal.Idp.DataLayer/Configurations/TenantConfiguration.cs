using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Idp.DataLayer.Configurations
{
    public class TenantConfiguration : IEntityTypeConfiguration<AuthTenant>
    {
        public void Configure(EntityTypeBuilder<AuthTenant> builder)
        {
            builder.ToTable("tenants");
        }
    }
}
