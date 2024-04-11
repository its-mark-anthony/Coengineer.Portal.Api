using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class TimesheetConfiguration : IEntityTypeConfiguration<Timesheet>
    {
        public void Configure(EntityTypeBuilder<Timesheet> builder)
        {
            builder
                .HasMany(timesheet => timesheet.TimesheetDailies)
                .WithOne(daily => daily.Timesheet)
                .HasForeignKey(timesheetDaily => timesheetDaily.TimesheetId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(timesheet => timesheet.ApprovalHistories)
                .WithOne()
                .HasForeignKey(history => history.EntityId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(timesheet => timesheet.TimeoffRanges)
                .WithOne()
                .HasForeignKey(timesheetRange => timesheetRange.UserId)
                .HasPrincipalKey(Timesheet => Timesheet.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
