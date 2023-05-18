using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProjectBudget : DbEntityBase
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public bool AllowTimeEntry { get; set; }

        public int DisplayOrder { get; set; }

        public BudgetType Type { get; set; }

        public decimal Value { get; set; }

        public decimal Forecast { get; set; }

        public decimal CostRate { get; set; }

        public decimal SellRate { get; set; }

        public Guid ProjectId { get; set; }

        public virtual Project Project { get; set; }

        public virtual ProjectTask Task { get; set; }

        public Guid? ParentBudgetId { get; set; }

        public virtual ProjectBudget ParentBudget { get; set; }

        public virtual ICollection<ProjectBudget> Budgets { get; set; }

        public virtual ICollection<ProcurementLineItem> ProcurementItems { get; set; }

        [NotMapped]
        public decimal ActualValue =>
            Type == BudgetType.Labor ? Task?.TimesheetEntries?.Sum(entry => NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut)) ?? 0M :
            Type == BudgetType.Material ? ProcurementItems?.Sum(items => items.IsCommitted && items.IsPartialOrReceived ? 
                (items.Quantity * items.UnitPrice) : 0) ?? 0M :
            0M;

        public decimal CommittedValue =>
            Type == BudgetType.Labor ? Task?.TimesheetEntries?.Sum(entry => entry.IsCommitted ? NodatimeUtility.GetHoursDuration(entry.TimeIn, entry.TimeOut) : 0M) ?? 0M :
            Type == BudgetType.Material ? ProcurementItems?.Sum(items => items.IsCommitted && !items.IsPartialOrReceived ?
                (items.Quantity * items.UnitPrice) : 0) ?? 0M :
            0M;
    }
}
