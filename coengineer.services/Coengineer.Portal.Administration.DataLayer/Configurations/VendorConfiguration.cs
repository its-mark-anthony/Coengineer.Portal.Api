using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class VendorConfiguration : IEntityTypeConfiguration<Vendor>
    {
        public void Configure(EntityTypeBuilder<Vendor> builder)
        {
            builder
                .HasMany(vendor => vendor.Attachments)
                .WithOne()
                .HasForeignKey(attachments => attachments.EntityId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
