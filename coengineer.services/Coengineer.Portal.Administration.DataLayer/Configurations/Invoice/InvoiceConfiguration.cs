using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder
                .HasMany(invoice => invoice.InvoiceLineItems)
                .WithOne(invoiceItem => invoiceItem.Invoice)
                .HasForeignKey(invoiceItem => invoiceItem.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(invoice => invoice.Company)
                .WithOne()
                .HasForeignKey<Invoice>(invoice => invoice.InvoiceToId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
