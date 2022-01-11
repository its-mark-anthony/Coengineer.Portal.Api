using Coengineer.Portal.Core;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Project.DataLayer
{
    public class BudgetEntry : DbEntityBase
    {
        public string Name { get; set; }

        public string CostCode { get; set; }

        public decimal Hours { get; set; }

        public decimal Cost { get; set; }

        public decimal Sell { get; set; }

        public Guid? TaskId { get; set; }

        public virtual Task Task { get; set; }

        public Guid BudgetId { get; set; }

        public virtual Budget Budget { get; set; }

        public virtual ICollection<BudgetEntryForecast> BudgetEntryForecast { get; set; }
    }
}
