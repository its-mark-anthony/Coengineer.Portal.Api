using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetCriteriaDto : EntityBaseCriteria
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public BudgetType? Type { get; set; }
    }
}