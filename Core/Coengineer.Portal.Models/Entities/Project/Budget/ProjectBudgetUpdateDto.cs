using System;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetUpdateDto
    {
        public string Name { get; set; }

        public int DisplayOrder { get; set; }

        public bool TimeEntryEnabled { get; set; }

        public decimal Value { get; set; }

        public decimal Actual { get; set; }

        public decimal Forecast { get; set; }

        public Guid? ParentBudgetId { get; set; }
    }
}
