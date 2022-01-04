using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class BudgetEntryCreateDto
    {
        public Guid? TaskId { get; set; }

        public string Name { get; set; }

        public string CostCode { get; set; }

        public decimal Hours { get; set; }

        public decimal Cost { get; set; }

        public decimal Sell { get; set; }

        public ICollection<BudgetEntryForecastCreateDto> BudgetEntryForecast { get; set; }
    }
}
