using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Models
{
    public class BudgetEntryDto : ProjectBudgetDto
    {
        public Guid ProjectBudgetId { get; set; }

        public Guid? TaskId { get; set; }

        public string CostCode { get; set; }

        public decimal Cost { get; set; }

        public decimal Sell { get; set; }

        public decimal Hours { get; set; }

        public ICollection<BudgetEntryForecastDto> BudgetEntryForecast { get; set; }

        public decimal TotalValue
        {
            get
            {
                return TotalForecastValue + TotalActualValue;
            }
        }

        public decimal TotalForecastValue
        {
            get
            {
                var totalHours = 0M;
                if (BudgetEntryForecast != null && BudgetEntryForecast.Any())
                {
                    foreach (var forecast in BudgetEntryForecast)
                    {
                        totalHours += forecast.ForecastValue;
                    }
                    return totalHours;
                }
                return totalHours;
            }
        }

        public decimal TotalActualValue
        {
            get
            {
                var totalHours = 0M;
                if (BudgetEntryForecast != null && BudgetEntryForecast.Any())
                {
                    foreach (var forecast in BudgetEntryForecast)
                    {
                        totalHours += forecast.ActualValue;
                    }
                    return totalHours;
                }
                return totalHours;
            }
        }
    }
}
