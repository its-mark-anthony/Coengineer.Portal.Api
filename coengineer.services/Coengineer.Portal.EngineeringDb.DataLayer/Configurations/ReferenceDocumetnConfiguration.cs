using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class ReferenceDocumetnConfiguration : IEntityTypeConfiguration<ReferenceDocument>
    {
        public void Configure(EntityTypeBuilder<ReferenceDocument> builder)
        {
            builder
                .HasOne(referenceDocument => referenceDocument.ReferenceDocumentType)
                .WithOne()
                .HasPrincipalKey<ReferenceDocumentType>(type => type.Id)
                .HasForeignKey<ReferenceDocument>(referenceDocument => referenceDocument.ReferenceDocumentTypeId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
