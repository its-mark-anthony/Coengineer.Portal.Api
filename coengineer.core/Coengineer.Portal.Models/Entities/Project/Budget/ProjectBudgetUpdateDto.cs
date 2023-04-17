using System;
using System.ComponentModel;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetUpdateDto
    {
        public string Name { get; set; }

        [DefaultValue(0)]
        public int DisplayOrder { get; set; }

        [DefaultValue(false)]
        public bool AllowTimeEntry { get; set; }

        [DefaultValue(0)]
        public decimal Value { get; set; }

        [DefaultValue(0)]
        public decimal Forecast { get; set; }

        [DefaultValue(110)]
        public decimal CostRate { get; set; }

        [DefaultValue(170)]
        public decimal SellRate { get; set; }

        [DefaultValue(null)]
        public Guid? ParentBudgetId { get; set; }
    }
}
