using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class DeviceReferenceDocumentConfiguration : IEntityTypeConfiguration<DeviceReferenceDocument>
    {
        public void Configure(EntityTypeBuilder<DeviceReferenceDocument> builder)
        {
            builder
                .HasOne(refDoc => refDoc.ReferenceDocument)
                .WithOne()
                .HasPrincipalKey<ReferenceDocument>(referenceDocument => referenceDocument.Id)
                .HasForeignKey<DeviceReferenceDocument>(devRef => devRef.ReferenceDocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasOne(refDocType => refDocType.ReferenceDocumentType)
                .WithOne()
                .HasPrincipalKey<ReferenceDocumentType>(docType => docType.Id)
                .HasForeignKey<DeviceReferenceDocument>(devRef => devRef.ReferenceDocumentTypeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
