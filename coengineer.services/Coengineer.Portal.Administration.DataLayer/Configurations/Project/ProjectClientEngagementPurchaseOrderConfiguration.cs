using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectClientEngagementPurchaseOrderConfiguration : IEntityTypeConfiguration<ProjectClientEngagementPurchaseOrder>
    {
        public void Configure(EntityTypeBuilder<ProjectClientEngagementPurchaseOrder> builder)
        {
            builder
                .HasOne(purchaseOrder => purchaseOrder.ClientEngagement)
                .WithOne()
                .HasForeignKey<ProjectClientEngagementPurchaseOrder>(contract => contract.ClientEngagementId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(purchaseOrder => purchaseOrder.Attachments)
                .WithOne()
                .HasForeignKey(attachments => attachments.EntityId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
