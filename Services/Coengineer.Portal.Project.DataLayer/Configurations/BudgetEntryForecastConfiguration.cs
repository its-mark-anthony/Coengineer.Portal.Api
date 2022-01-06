using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Project.DataLayer
{
    public class BudgetEntryForecastConfiguration : IEntityTypeConfiguration<BudgetEntryForecast>
    {
        public void Configure(EntityTypeBuilder<BudgetEntryForecast> builder)
        {
            builder
                .HasOne(budgetEntryForecast => budgetEntryForecast.BudgetEntry)
                .WithMany(budgetEntry => budgetEntry.BudgetEntryForecast)
                .HasForeignKey(budgetEntryForecast => budgetEntryForecast.BudgetEntryId)
                .OnDelete(DeleteBehavior.NoAction);

            builder
                .HasOne(budgetEntryForecast => budgetEntryForecast.DurationMonth)
                .WithMany()
                .HasForeignKey(budgetEntryForecast => budgetEntryForecast.DurationMonthId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
