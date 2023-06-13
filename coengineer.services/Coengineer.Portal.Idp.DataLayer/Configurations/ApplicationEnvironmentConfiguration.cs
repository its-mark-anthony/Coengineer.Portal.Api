using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Idp.DataLayer.Configurations
{
    public class ApplicationEnvironmentConfiguration : IEntityTypeConfiguration<ApplicationEnvironment>
    {
        public void Configure(EntityTypeBuilder<ApplicationEnvironment> builder)
        {
            builder.ToTable("application_environments");
        }
    }
}
