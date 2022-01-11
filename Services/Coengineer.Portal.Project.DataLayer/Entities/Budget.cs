using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Project.DataLayer
{
    public class Budget : DbEntityBase
    {
        public string Name { get; set; }

        public BudgetType BudgetType { get; set; }

        public decimal BudgetHours { get; set; }

        public decimal BudgetCost { get; set; }

        public decimal CostValue { get; set; }

        public decimal SellValue { get; set; }

        public Guid ProjectId { get; set; }

        public virtual Project Project { get; set; }

        public virtual ICollection<BudgetEntry> BudgetEntries { get; set; }
    }
}
