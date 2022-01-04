using System;

namespace Coengineer.Portal.Models
{
    public class BudgetEntryForecastUpdateDto : EntityBaseDto
    {
        public decimal ForecastValue { get; set; }

        public decimal ActualValue { get; set; }
    }
}
