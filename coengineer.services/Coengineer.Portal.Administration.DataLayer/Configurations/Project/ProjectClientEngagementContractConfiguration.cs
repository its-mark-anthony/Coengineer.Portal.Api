using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectClientEngagementContractConfiguration : IEntityTypeConfiguration<ProjectClientEngagementContract>
    {
        public void Configure(EntityTypeBuilder<ProjectClientEngagementContract> builder)
        {
            builder
                .HasOne(contract => contract.ClientEngagement)
                .WithOne()
                .HasForeignKey<ProjectClientEngagementContract>(contract => contract.ClientEngagementId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
