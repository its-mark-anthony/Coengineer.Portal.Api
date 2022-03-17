using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public int DisplayOrder { get; set; }

        public bool AllowTimeEntry { get; set; }

        public BudgetType Type { get; set; }

        public decimal Value { get; set; }

        public UnitOfValue ValueUnit { get; set; }

        public decimal Actual =>
            ActualValue + Budgets?.Sum(budget => budget.Actual) ?? 0M;

        public decimal Forecast { get; set; }

        public decimal CostRate { get; set; }

        public UnitOfValue CostRateUnit { get; set; }

        public decimal SellRate { get; set; }

        public UnitOfValue SellRateUnit { get; set; }

        public Guid? ParentBudgetId { get; set; }

        public Guid? TaskId { get; set; }

        public ICollection<ProjectBudgetDto> Budgets { get; set; } = new List<ProjectBudgetDto>();

        public decimal TotalValue => Actual + Forecast;

        public decimal TotalCostRate =>
            CostRateUnit == UnitOfValue.Amount ? TotalValue * CostRate :
            CostRateUnit == UnitOfValue.Percentage ? TotalValue + (TotalValue * CostRate) :
            CostRateUnit == UnitOfValue.Hour ? TotalValue * CostRate : 
            TotalValue;

        public decimal TotalSellRate =>
            SellRateUnit == UnitOfValue.Amount ? TotalValue + SellRate :
            SellRateUnit == UnitOfValue.Percentage ? TotalValue + (TotalValue * SellRate) :
            SellRateUnit == UnitOfValue.Hour ? TotalValue * SellRate :
            TotalValue;

        public decimal ActualValue { get; set; }
    }
}
