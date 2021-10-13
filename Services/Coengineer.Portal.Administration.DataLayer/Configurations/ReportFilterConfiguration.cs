using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ReportFilterConfiguration : IEntityTypeConfiguration<ReportFilter>
    {
        public void Configure(EntityTypeBuilder<ReportFilter> builder)
        {
            //builder
            //    .HasOne(reportFilter => reportFilter.ReportFilterGroup)
            //    .WithMany(reportFilterGroup => reportFilterGroup.ReportFilters)
            //    .HasForeignKey(reportFilter => reportFilter.ReportFilterGroupId)
            //    .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
