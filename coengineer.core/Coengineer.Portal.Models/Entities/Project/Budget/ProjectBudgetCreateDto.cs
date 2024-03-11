using Coengineer.Portal.Shared;

using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetCreateDto : ProjectBudgetUpdateDto
    {
        public BudgetType Type { get; set; }
    }
}
