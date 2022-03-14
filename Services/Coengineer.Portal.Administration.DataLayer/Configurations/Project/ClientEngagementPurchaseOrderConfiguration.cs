using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ClientEngagementPurchaseOrderConfiguration : IEntityTypeConfiguration<ClientEngagementPurchaseOrder>
    {
        public void Configure(EntityTypeBuilder<ClientEngagementPurchaseOrder> builder)
        {
            builder
                .HasOne(purchaseOrder => purchaseOrder.ClientEngagement)
                .WithOne()
                .HasForeignKey<ClientEngagementPurchaseOrder>(contract => contract.ClientEngagementId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
