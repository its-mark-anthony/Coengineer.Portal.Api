using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetUpdateDtoValidator : AbstractValidator<ProjectBudgetUpdateDto>
    {
        public ProjectBudgetUpdateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}