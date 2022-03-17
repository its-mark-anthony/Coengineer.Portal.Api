using System;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetUpdateDto
    {
        [PropertyRequired]
        public string Name { get; set; }

        [PropertyRequired]
        public int DisplayOrder { get; set; }

        [PropertyRequired]
        public bool AllowTimeEntry { get; set; }

        [PropertyRequired]
        public decimal Value { get; set; }

        [PropertyRequired]
        public decimal Forecast { get; set; }

        public Guid? ParentBudgetId { get; set; }
    }
}
