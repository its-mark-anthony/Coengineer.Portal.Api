using System;

namespace Coengineer.Portal.Models
{
    public class BudgetEntryCriteria : EntityBaseCriteria
    {
        public Guid ProjectBudgetId { get; set; }

        public Guid TaskId { get; set; }

        public string Name { get; set; }

        public string CostCode { get; set; }

        public decimal Hours { get; set; }

        public decimal Cost { get; set; }

        public decimal Sell { get; set; }
        
    }
}