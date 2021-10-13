using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ReportConfiguration : IEntityTypeConfiguration<Report>
    {
        public void Configure(EntityTypeBuilder<Report> builder)
        {
            builder
                .HasMany(report => report.ReportFilters)
                .WithOne()
                .HasForeignKey(reportFilter => reportFilter.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(report => report.ReportColumns)
                .WithOne()
                .HasForeignKey(reportColumn => reportColumn.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(report => report.ReportRowGroups)
                .WithOne()
                .HasForeignKey(reportRowGroup => reportRowGroup.ReportId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
