using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class VendorConfiguration : IEntityTypeConfiguration<Vendor>
    {
        public void Configure(EntityTypeBuilder<Vendor> builder)
        {
            builder
                .HasOne(vendor => vendor.Currency)
                .WithOne()
                .HasForeignKey<Vendor>(vendor => vendor.CurrencyId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(vendor => vendor.Attachments)
                .WithOne(attachment => attachment.Vendor)
                .HasForeignKey(attachment => attachment.VendorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(vendor => vendor.Contacts)
                .WithOne(contact => contact.Vendor)
                .HasForeignKey(contact => contact.VendorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(vendor => vendor.ProcurementVendors)
                .WithOne()
                .HasForeignKey(pv => pv.VendorId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
