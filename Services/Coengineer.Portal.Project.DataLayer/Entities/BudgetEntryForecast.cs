using Coengineer.Portal.Core;
using System;

namespace Coengineer.Portal.Project.DataLayer
{
    public class BudgetEntryForecast : DbEntityBase
    {
        public Guid? BudgetEntryId { get; set; }

        public Guid? ProjectDurationMonthId { get; set; }

        public string Month { get; set; }

        public decimal ForecastValue { get; set; }

        public decimal ActualValue { get; set; }

        public virtual BudgetEntryForecast Forecast { get; set; }

        public virtual ProjectDurationMonth DurationMonth { get; set; }
    }
}
