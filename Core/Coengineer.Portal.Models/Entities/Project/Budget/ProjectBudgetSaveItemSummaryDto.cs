using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetSaveItemSummaryDto : EntityBaseDto
    {
        public string Name { get; set; }

        public bool TimeEntryEnabled { get; set; }

        public decimal Value { get; set; }

        public decimal Actual { get; set; }

        public decimal Forecast { get; set; }

        public ICollection<ProjectBudgetSaveItemDto> Budgets { get; set; }
    }
}
