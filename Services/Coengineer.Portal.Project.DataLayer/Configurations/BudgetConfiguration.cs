using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Project.DataLayer
{
    public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
    {
        public void Configure(EntityTypeBuilder<Budget> builder)
        {
            builder.HasOne(budget => budget.Project)
                .WithMany()
                .HasForeignKey(budget => budget.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(budget => budget.Task)
                .WithMany()
                .HasForeignKey(budget => budget.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(budget => budget.ParentBudget)
                .WithMany()
                .HasForeignKey(budget => budget.ParentBudgetId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
