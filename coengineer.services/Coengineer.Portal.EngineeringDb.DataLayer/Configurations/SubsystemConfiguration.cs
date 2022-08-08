using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class SubsystemConfiguration : IEntityTypeConfiguration<SubsystemCode>
    {
        public void Configure(EntityTypeBuilder<SubsystemCode> builder)
        {
            builder
                .HasOne(sub => sub.SystemCode)
                .WithOne()
                .HasPrincipalKey<SystemCode>(sys => sys.Id)
                .HasForeignKey<SubsystemCode>(sub => sub.SystemId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
