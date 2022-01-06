using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Project.DataLayer
{
    public class TaskConfiguration : IEntityTypeConfiguration<Task>
    {
        public void Configure(EntityTypeBuilder<Task> builder)
        {
            builder
                .HasMany(task => task.Tasks)
                .WithOne(task => task.ParentTask)
                .HasForeignKey(task => task.ParentTaskId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
