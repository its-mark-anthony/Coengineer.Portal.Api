using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectBudgetTemplateConfiguration : IEntityTypeConfiguration<ProjectBudgetTemplate>
    {
        public void Configure(EntityTypeBuilder<ProjectBudgetTemplate> builder)
        {
            builder.HasOne(budget => budget.ParentBudgetTemplate)
                .WithMany(budget => budget.BudgetTemplates)
                .HasForeignKey(budget => budget.ParentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}