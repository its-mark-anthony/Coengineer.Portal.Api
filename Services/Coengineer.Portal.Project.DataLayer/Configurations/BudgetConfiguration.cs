using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Project.DataLayer
{
    public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
    {
        public void Configure(EntityTypeBuilder<Budget> builder)
        {
            builder
                .HasOne(budget => budget.Project)
                .WithMany(project => project.Budgets)
                .HasForeignKey(budget => budget.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(budget => budget.BudgetEntries)
                .WithOne(budgetEntry => budgetEntry.Budget)
                .HasForeignKey(budgetEntry => budgetEntry.BudgetId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
