using System;

namespace Coengineer.Portal.Models
{
    public class BudgetEntryForecastCriteria : EntityBaseCriteria
    {
        public Guid? BudgetEntryId { get; set; }

        public Guid? ProjectDurationMonthId { get; set; }

        public string Month { get; set; }
        
        public decimal ForecastValue { get; set; }

        public decimal ActualValue { get; set; }
    }
}