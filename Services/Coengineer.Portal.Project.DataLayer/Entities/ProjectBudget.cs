using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Project.DataLayer
{
    public class ProjectBudget : DbEntityBase
    {
        public Guid ProjectId { get; set; }

        public BudgetType BudgetType { get; set; }

        public string Name { get; set; }

        public decimal BudgetHours { get; set; }

        public decimal BudgetCost { get; set; }

        public decimal CostValue { get; set; }

        public decimal SellValue { get; set; }

        public virtual ICollection<BudgetEntries> BudgetEntries { get; set; }
    }
}
