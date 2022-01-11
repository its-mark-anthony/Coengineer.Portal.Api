using Coengineer.Portal.Core;
using System;

namespace Coengineer.Portal.Project.DataLayer
{
    public class BudgetEntryForecast : DbEntityBase
    {
        public string Month { get; set; }

        public decimal ForecastValue { get; set; }

        public decimal ActualValue { get; set; }

        public Guid BudgetEntryId { get; set; }

        public virtual BudgetEntry BudgetEntry { get; set; }

        public Guid DurationMonthId { get; set; }

        public virtual DurationMonth DurationMonth { get; set; }
    }
}
