using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Models
{
    public class BudgetEntryDto : ProjectBudgetDto
    {
        public Guid BudgetId { get; set; }

        public Guid? TaskId { get; set; }

        public string CostCode { get; set; }

        public decimal Cost { get; set; }

        public decimal Sell { get; set; }

        public decimal Hours { get; set; }

        public ICollection<BudgetEntryForecastDto> BudgetEntryForecast { get; set; }

        public decimal TotalValue => TotalForecastValue + TotalActualValue;

        public decimal TotalForecastValue => BudgetEntryForecast?.Sum(entry => entry.ForecastValue) ?? 0M;

        public decimal TotalActualValue => BudgetEntryForecast?.Sum(entry => entry.ActualValue) ?? 0M;
    }
}
