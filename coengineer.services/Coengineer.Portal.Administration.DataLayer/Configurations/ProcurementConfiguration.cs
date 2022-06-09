using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProcurementConfiguration : IEntityTypeConfiguration<Procurement>
    {
        public void Configure(EntityTypeBuilder<Procurement> builder)
        {
            builder
                .HasMany(procurement => procurement.ProcurementLineItems)
                .WithOne(procurementDetail => procurementDetail.Procurement)
                .HasForeignKey(procurementDetail => procurementDetail.ProcurementId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(procurement => procurement.Vendor)
                .WithOne()
                .HasForeignKey<Vendor>(vendorDetail => vendorDetail.EntityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(procurement => procurement.Delivery)
                .WithOne()
                .HasForeignKey<Delivery>(deliveryDetail => deliveryDetail.EntityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(procurement => procurement.ApprovalHistories)
                .WithOne()
                .HasForeignKey(history => history.EntityId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(procurement => procurement.EntityModuleApprovalPaths)
                .WithOne()
                .HasForeignKey(path => path.EntityId)
                .HasPrincipalKey(procurement => procurement.EntityId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
