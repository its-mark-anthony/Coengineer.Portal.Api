using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetCreateDto : ProjectBudgetUpdateDto
    {
        [PropertyRequired]
        public BudgetType Type { get; set; }

        [PropertyRequired]
        public decimal CostRate { get; set; }

        [PropertyRequired]
        public decimal SellRate { get; set; }
    }
}
