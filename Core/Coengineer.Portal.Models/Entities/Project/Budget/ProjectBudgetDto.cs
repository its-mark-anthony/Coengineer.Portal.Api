using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public bool AllowTimeEntry { get; set; }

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

        public Guid? TaskId { get; set; }

        public ICollection<ProjectBudgetDto> Budgets { get; set; } = new List<ProjectBudgetDto>();
    }
}
