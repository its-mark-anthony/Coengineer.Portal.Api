using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetSaveItemDto : ProjectBudgetSaveItemSummaryDto
    {
        public UnitOfValue ValueUnit { get; set; }

        public BudgetType Type { get; set; }

        public decimal CostRate { get; set; }

        public UnitOfValue CostRateUnit { get; set; }

        public decimal SellRate { get; set; }

        public UnitOfValue SellRateUnit { get; set; }
    }
}
