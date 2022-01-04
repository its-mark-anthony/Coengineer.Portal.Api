using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetCriteriaDto : EntityBaseCriteria
    {
        public Guid? ProjectBudgetId { get; set; }

        public string Name { get; set; }

        public decimal BudgetHours { get; set; }

        public decimal BudgetCost { get; set; }

        public decimal CostValue { get; set; }

        public decimal SellValue { get; set; }

    }
}