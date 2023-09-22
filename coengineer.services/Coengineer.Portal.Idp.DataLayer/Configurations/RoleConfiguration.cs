using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Idp.DataLayer.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<AuthRole>
    {
        public void Configure(EntityTypeBuilder<AuthRole> builder)
        {
            builder.ToTable("asp_net_roles");
        }
    }
}
