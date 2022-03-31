using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectBudgetConfiguration : IEntityTypeConfiguration<ProjectBudget>
    {
        public void Configure(EntityTypeBuilder<ProjectBudget> builder)
        {
            builder.HasOne(budget => budget.Project)
                .WithMany()
                .HasForeignKey(budget => budget.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(budget => budget.ParentBudget)
                .WithMany(budget => budget.Budgets)
                .HasForeignKey(budget => budget.ParentBudgetId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(budget => budget.Task)
                .WithOne()
                .HasForeignKey<ProjectTask>(task => task.BudgetId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(budget => budget.ProcurementItems)
                .WithOne()
                .HasForeignKey(lineItem => lineItem.BudgetId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}