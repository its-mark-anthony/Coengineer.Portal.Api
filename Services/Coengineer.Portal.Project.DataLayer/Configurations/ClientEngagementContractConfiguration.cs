using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Project.DataLayer
{
    public class ClientEngagementContractConfiguration : IEntityTypeConfiguration<ClientEngagementContract>
    {
        public void Configure(EntityTypeBuilder<ClientEngagementContract> builder)
        {
            builder
                .HasOne(contract => contract.ClientEngagement)
                .WithOne()
                .HasForeignKey<ClientEngagementContract>(contract => contract.ClientEngagementId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
