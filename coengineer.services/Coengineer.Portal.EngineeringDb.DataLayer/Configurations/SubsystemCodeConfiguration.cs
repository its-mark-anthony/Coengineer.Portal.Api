using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class SubsystemCodeConfiguration : IEntityTypeConfiguration<SubsystemCode>
    {
        public void Configure(EntityTypeBuilder<SubsystemCode> builder)
        {
            builder
                .HasOne(subsystem => subsystem.SystemCode)
                .WithOne()
                .HasPrincipalKey<SystemCode>(system => system.Id)
                .HasForeignKey<SubsystemCode>(subsystem => subsystem.SystemId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
