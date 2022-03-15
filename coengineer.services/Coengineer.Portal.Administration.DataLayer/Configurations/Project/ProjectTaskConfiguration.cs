using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectTaskConfiguration : IEntityTypeConfiguration<ProjectTask>
    {
        public void Configure(EntityTypeBuilder<ProjectTask> builder)
        {
            builder
                .HasMany(task => task.Tasks)
                .WithOne(task => task.ParentTask)
                .HasForeignKey(task => task.ParentTaskId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(task => task.TimesheetEntries)
                .WithOne()
                .HasForeignKey(entry => entry.TaskId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
