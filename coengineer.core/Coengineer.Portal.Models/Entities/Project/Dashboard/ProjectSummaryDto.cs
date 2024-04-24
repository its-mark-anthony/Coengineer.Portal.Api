using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ProjectSummaryDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public Guid? ClientId { get; set; }

        public string ClientName { get; set; }

        public string Description { get; set; }

        public decimal? ContractValue { get; set; }

        public decimal? BudgetCost { get; set; }

        public decimal? CostToDate { get; set; }

        public decimal? CommittedCosts { get; set; }

        public decimal? CostToComplete { get; set; }

        public decimal? CostToCompletePercentage => CostToDate.HasValue && CostToComplete.HasValue ?
            CostToComplete.Value == 0 ? 0M :
            BudgetCost - CostToDate / CostToComplete * 100 : null;

        public ProjectStatus Status { get; set; }

        public int InvoiceProgress { get; set; }

        public DateOnly? ContractDate { get; set; }

        public DateOnly? TurnoverDate { get; set; }
    }
}
