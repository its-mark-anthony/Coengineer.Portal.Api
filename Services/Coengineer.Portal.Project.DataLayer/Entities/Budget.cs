using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Project.DataLayer
{
    public class Budget : DbEntityBase
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public bool TimeEntryEnabled { get; set; }

        public int DisplayOrder { get; set; }

        public BudgetType Type { get; set; }

        public decimal Value { get; set; }

        public UnitOfValue ValueUnit { get; set; }

        public decimal Actual { get; set; }

        public decimal Forecast { get; set; }

        public decimal CostRate { get; set; }

        public UnitOfValue CostRateUnit { get; set; }

        public decimal SellRate { get; set; }

        public UnitOfValue SellRateUnit { get; set; }

        public Guid ProjectId { get; set; }

        public virtual Project Project { get; set; }

        public Guid? TaskId { get; set; }

        public virtual Task Task { get; set; }

        public Guid? ParentBudgetId { get; set; }

        public virtual Budget ParentBudget { get; set; }
    }
}
