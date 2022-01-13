using System;

namespace Coengineer.Portal.Models
{
    public class BudgetEntryCriteria : EntityBaseCriteria
    {
        public Guid? ProjectBudgetId { get; set; }
    }
}