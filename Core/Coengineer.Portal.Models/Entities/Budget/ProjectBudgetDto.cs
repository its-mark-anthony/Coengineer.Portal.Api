using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetDto : EntityBaseDto
    {
        public Guid ProjectId { get; set; }

        public BudgetType BudgetType { get; set; }

        public string Name { get; set; }

        public ICollection<BudgetEntryDto> BudgetEntries { get; set; }

        public decimal BudgetHours { get; set; }

        public decimal BudgetCost { get; set; }

        public decimal CostValue { get; set; }

        public decimal SellValue { get; set; }

        public decimal TotalEntriesCost => BudgetEntries?.Sum(entry => entry.Cost) ?? 0M;

        public decimal TotalSell => BudgetEntries?.Sum(entry => entry.Sell) ?? 0M;

        public decimal TotalEntryForecastValue => BudgetEntries?.Sum(entry => entry.TotalForecastValue) ?? 0M;

        public decimal TotalEntryActualValue => BudgetEntries?.Sum(entry => entry.TotalActualValue) ?? 0M;

    }
}
