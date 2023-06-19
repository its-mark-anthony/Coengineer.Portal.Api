using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectBudgetCreateDtoValidator : AbstractValidator<ProjectBudgetCreateDto>
    {
        public ProjectBudgetCreateDtoValidator()
        {
            RuleFor(x => x.Type).NotEmpty();
            RuleFor(x => x.Name).NotEmpty();
        }
    }
}