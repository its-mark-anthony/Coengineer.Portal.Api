using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetCreateDto : ProjectBudgetUpdateDto
    {
        public BudgetType Type { get; set; }
    }
}
