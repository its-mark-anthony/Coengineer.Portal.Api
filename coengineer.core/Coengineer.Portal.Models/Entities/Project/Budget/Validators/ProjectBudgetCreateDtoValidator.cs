using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetCreateDtoValidator : AbstractValidator<ProjectBudgetCreateDto>
    {
        public ProjectBudgetCreateDtoValidator()
        {
            RuleFor(x => x.Type).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}