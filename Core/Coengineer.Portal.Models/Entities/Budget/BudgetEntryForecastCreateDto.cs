using System;

namespace Coengineer.Portal.Models
{
    public class BudgetEntryForecastCreateDto
    {
        public string Month { get; set; }

        public decimal ForecastValue { get; set; }

        public decimal ActualValue { get; set; }
    }
}
