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
                .HasOne(invoice => invoice.Company)
                .WithOne()
                .HasForeignKey<Invoice>(invoice => invoice.InvoiceToId)
                .OnDelete(DeleteBehavior.NoAction);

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
        }
    }
}
