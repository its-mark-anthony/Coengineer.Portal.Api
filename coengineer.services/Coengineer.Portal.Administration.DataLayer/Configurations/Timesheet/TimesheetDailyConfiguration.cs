using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class TimesheetDailyConfiguration : IEntityTypeConfiguration<TimesheetDaily>
    {
        public void Configure(EntityTypeBuilder<TimesheetDaily> builder)
        {
            builder
                .HasMany(timesheetDaily => timesheetDaily.TimesheetEntries)
                .WithOne(entry => entry.TimesheetDaily)
                .HasForeignKey(timesheetEntry => timesheetEntry.TimesheetDailyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
