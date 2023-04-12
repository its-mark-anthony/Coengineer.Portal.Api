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

        public decimal Forecast { get; set; }

        public decimal CostRate { get; set; }

        public decimal SellRate { get; set; }

        public Guid? ParentBudgetId { get; set; }

        public Guid? TaskId { get; set; }

        public ICollection<ProjectBudgetDto> Budgets { get; set; } = new List<ProjectBudgetDto>();

        public decimal Actual => ActualValue + Budgets?.Sum(budget => budget.Actual) ?? 0M;

        public decimal SubTotalValue => Value + Budgets?.Sum(budget => budget.SubTotalValue) ?? 0M;

        public decimal TotalForeCast => Forecast + Budgets?.Sum(budget => budget.Forecast) ?? 0M;

        public decimal SubTotalForecast => Forecast + Budgets?.Sum(budget => budget.SubTotalForecast) ?? 0M;

        public decimal TotalValue => Actual + Forecast;

        public decimal TotalCostRate => TotalValue * CostRate;

        public decimal TotalSellRate => 
            Type == BudgetType.Labor ? TotalValue * SellRate :
            Type == BudgetType.Material ? SellRate : 
            0M;

        public decimal Variants => Value - TotalValue;

        public decimal ActualValue { get; set; }
    }
}
