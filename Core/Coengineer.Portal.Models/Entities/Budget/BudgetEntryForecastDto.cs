using System;

namespace Coengineer.Portal.Models
{
    public class BudgetEntryForecastDto : EntityBaseDto
    {
        public Guid BudgetEntryId { get; set; }

        public Guid DurationMonthId { get; set; }

        public string Month { get; set; }

        public decimal ForecastValue { get; set; }

        public decimal ActualValue { get; set; }
    }
}
