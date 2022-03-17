using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ReportRowGroupConfiguration : IEntityTypeConfiguration<ReportRowGroup>
    {
        public void Configure(EntityTypeBuilder<ReportRowGroup> builder)
        {
            builder
                .HasOne(reportRowGroup => reportRowGroup.ReportColumn)
                .WithMany()
                .HasForeignKey(reportRowGroup => reportRowGroup.ReportColumnId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
