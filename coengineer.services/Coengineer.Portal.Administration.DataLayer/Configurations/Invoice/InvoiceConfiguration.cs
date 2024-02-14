using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder
                .HasMany(invoice => invoice.LineItems)
                .WithOne(invoiceItem => invoiceItem.Invoice)
                .HasForeignKey(invoiceItem => invoiceItem.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(invoice => invoice.ApprovalHistories)
                .WithOne()
                .HasForeignKey(history => history.EntityId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(invoice => invoice.EntityModuleApprovalPaths)
                .WithOne()
                .HasForeignKey(path => path.EntityId)
                .HasPrincipalKey(invoice => invoice.EntityId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasOne(invoice => invoice.Contact)
                .WithOne()
                .HasPrincipalKey<Contact>(contact => contact.Id)
                .HasForeignKey<Invoice>(invoice => invoice.InvoiceToContactId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasOne(invoice => invoice.Project)
                .WithOne()
                .HasPrincipalKey<Project>(project => project.Id)
                .HasForeignKey<Invoice>(invoice => invoice.EntityId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasOne(invoice => invoice.Vendor)
                .WithOne()
                .HasPrincipalKey<InvoiceVendor>(vendorDetail => vendorDetail.Id)
                .HasForeignKey<Invoice>(invoice => invoice.VendorId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(invoice => invoice.Attachments)
                .WithOne()
                .HasForeignKey(attachments => attachments.EntityId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(invoice => invoice.StatusHistories)
                .WithOne(statusHistory => statusHistory.Invoice)
                .HasForeignKey(statusHistory => statusHistory.InvoiceId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
