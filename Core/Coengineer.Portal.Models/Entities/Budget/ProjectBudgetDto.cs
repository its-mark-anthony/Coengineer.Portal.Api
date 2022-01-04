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

        public decimal TotalEntriesCost
        {
            get
            {
                var totalCost = 0M;
                if (BudgetEntries != null && BudgetEntries.Any())
                {
                    foreach (var entry in BudgetEntries)
                    {
                        totalCost += entry.Cost;
                    }
                    return totalCost;
                }
                return totalCost;
            }
        }

        public decimal TotalSell
        {
            get
            {
                var totalSell = 0M;
                if (BudgetEntries != null && BudgetEntries.Any())
                {
                    foreach (var entry in BudgetEntries)
                    {
                        totalSell += entry.Sell;
                    }
                    return totalSell;
                }
                return totalSell;
            }
        }

        public decimal TotalEntryForecastValue
        {
            get
            {
                var totalHours = 0M;
                if (BudgetEntries != null && BudgetEntries.Any())
                {
                    foreach (var entry in BudgetEntries)
                    {
                        totalHours += entry.TotalForecastValue;
                    }
                    return totalHours;
                }
                return totalHours;
            }
        }

        public decimal TotalEntryActualValue
        {
            get
            {
                var totalHours = 0M;
                if (BudgetEntries != null && BudgetEntries.Any())
                {
                    foreach (var entry in BudgetEntries)
                    {
                        totalHours += entry.TotalActualValue;
                    }
                    return totalHours;
                }
                return totalHours;
            }
        }
    }
}
