using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class TimeoffRangeConfiguration : IEntityTypeConfiguration<TimeoffRange>
    {
        public void Configure(EntityTypeBuilder<TimeoffRange> builder)
        {
            builder
                .HasMany(timeoffRange => timeoffRange.Timeoffs)
                .WithOne(timeoff => timeoff.TimeoffRange)
                .HasForeignKey(timeoff => timeoff.TimeoffRangeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasMany(timeoffRange => timeoffRange.ApprovalHistories)
                .WithOne()
                .HasForeignKey(history => history.EntityId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasOne(timeoffRange => timeoffRange.User)
                .WithMany()
                .HasForeignKey(user => user.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(timeoffRange => timeoffRange.Attachments)
                .WithOne()
                .HasForeignKey(attachments => attachments.EntityId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
