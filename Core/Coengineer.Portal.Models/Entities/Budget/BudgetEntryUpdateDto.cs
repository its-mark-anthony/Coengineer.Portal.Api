using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class BudgetEntryUpdateDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string CostCode { get; set; }

        public decimal Hours { get; set; }

        public decimal Cost { get; set; }

        public decimal Sell { get; set; }

        public ICollection<BudgetEntryForecastUpdateDto> BudgetEntryForecast { get; set; }
    }
}
