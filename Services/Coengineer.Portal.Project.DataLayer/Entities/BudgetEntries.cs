using Coengineer.Portal.Core;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Project.DataLayer
{
    public class BudgetEntries : DbEntityBase
    {
        public Guid ProjectBudgetId { get; set; }

        public Guid? TaskId { get; set; }

        public string Name { get; set; }

        public string CostCode { get; set; }

        public decimal Hours { get; set; }

        public decimal Cost { get; set; }

        public decimal Sell { get; set; }

        //public Task Task { get; set; }

        public virtual ICollection<BudgetEntryForecast> BudgetEntryForecast { get; set; }
    }
}
