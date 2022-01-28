using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetCreateDto : ProjectBudgetUpdateDto
    {
        public BudgetType Type { get; set; }

        public decimal CostRate { get; set; }

        public decimal SellRate { get; set; }
    }
}
