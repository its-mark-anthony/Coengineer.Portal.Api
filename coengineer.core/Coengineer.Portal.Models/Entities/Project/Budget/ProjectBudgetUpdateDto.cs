using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetUpdateDto
    {
        [Required(ErrorMessage = "Cannot be blank.")]
        public string Name { get; set; }

        [DefaultValue(0)]
        public int DisplayOrder { get; set; }

        [DefaultValue(false)]
        public bool AllowTimeEntry { get; set; }

        [DefaultValue(0)]
        public decimal Value { get; set; }

        [DefaultValue(0)]
        public decimal Forecast { get; set; }

        [DefaultValue(0)]
        public decimal CostRate { get; set; }

        [DefaultValue(0)]
        public decimal SellRate { get; set; }

        [DefaultValue(null)]
        public Guid? ParentBudgetId { get; set; }
    }
}
