using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Project.DataLayer
{
    public class DurationMonthConfiguration : IEntityTypeConfiguration<DurationMonth>
    {
        public void Configure(EntityTypeBuilder<DurationMonth> builder)
        {
            builder
                .HasOne(durationMonth => durationMonth.Project)
                .WithMany(project => project.DurationMonths)
                .HasForeignKey(durationMonth => durationMonth.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
