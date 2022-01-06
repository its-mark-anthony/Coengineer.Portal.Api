using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Project.DataLayer
{
    public class BudgetEntryConfiguration : IEntityTypeConfiguration<BudgetEntry>
    {
        public void Configure(EntityTypeBuilder<BudgetEntry> builder)
        {
            builder
                .HasOne(budgetEntry => budgetEntry.Task)
                .WithMany()
                .HasForeignKey(budgetEntry => budgetEntry.TaskId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasOne(budgetEntry => budgetEntry.Budget)
                .WithMany(budget => budget.BudgetEntries)
                .HasForeignKey(budgetEntry => budgetEntry.BudgetId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasMany(budgetEntry => budgetEntry.BudgetEntryForecast)
                .WithOne(budgetEntryForecast => budgetEntryForecast.BudgetEntry)
                .HasForeignKey(budgetEntryForecast => budgetEntryForecast.BudgetEntryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
