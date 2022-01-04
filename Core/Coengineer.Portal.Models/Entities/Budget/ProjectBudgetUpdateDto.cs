using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetUpdateDto
    {
        public string Name { get; set; }

        public decimal BudgetHours { get; set; }

        public decimal BudgetCost { get; set; }

        public decimal CostValue { get; set; }

        public decimal SellValue { get; set; }

        public ICollection<BudgetEntryUpdateDto> BudgetEntries { get; set; }
    }
}
