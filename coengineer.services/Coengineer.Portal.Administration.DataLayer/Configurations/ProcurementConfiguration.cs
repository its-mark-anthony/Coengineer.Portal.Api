using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProcurementConfiguration : IEntityTypeConfiguration<Procurement>
    {
        public void Configure(EntityTypeBuilder<Procurement> builder)
        {
            builder
                .HasMany(procurement => procurement.LineItems)
                .WithOne(procurementDetail => procurementDetail.Procurement)
                .HasForeignKey(procurementDetail => procurementDetail.ProcurementId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(procurement => procurement.Vendor)
                .WithOne(procurementVendor => procurementVendor.Procurement)
                .HasPrincipalKey<ProcurementVendor>(vendorDetail => vendorDetail.Id)
                .HasForeignKey<Procurement>(procurement => procurement.VendorId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasOne(procurement => procurement.Contact)
                .WithOne()
                .HasPrincipalKey<ProcurementContact>(contact => contact.Id)
                .HasForeignKey<Procurement>(procurement => procurement.ContactId)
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

            builder
                .HasOne(procurement => procurement.Project)
                .WithOne()
                .HasForeignKey<Procurement>(procurement => procurement.EntityId)
                .HasPrincipalKey<Project>(project => project.Id)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(procurement => procurement.Attachments)
                .WithOne()
                .HasForeignKey(attachments => attachments.EntityId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasOne(procurement => procurement.Currency)
                .WithOne()
                .HasForeignKey<Procurement>(procurement => procurement.CurrencyId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(procurement => procurement.VendorInvoices)
                .WithOne(vendorInvoice => vendorInvoice.Procurement)
                .HasForeignKey(vendorInvoice => vendorInvoice.ProcurementId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(procurement => procurement.StatusHistories)
                .WithOne(statusHistory => statusHistory.Procurement)
                .HasForeignKey(statusHistory => statusHistory.ProcurementId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(procurement => procurement.Dockets)
                .WithOne(vendorInvoice => vendorInvoice.Procurement)
                .HasForeignKey(vendorInvoice => vendorInvoice.ProcurementId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(procurement => procurement.Invoices)
                .WithOne(vendorInvoice => vendorInvoice.Procurement)
                .HasForeignKey(vendorInvoice => vendorInvoice.ProcurementId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
