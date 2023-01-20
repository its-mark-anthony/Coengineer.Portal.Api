using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectResourceAssignDtoValidator : AbstractValidator<ProjectResourceAssignDto>
    {
        public ProjectResourceAssignDtoValidator()
        {
            RuleFor(x => x.TaskId).NotEmpty().WithMessage("Task is Required.");
            RuleFor(x => x.UserIds).NotEmpty().WithMessage("User is Required.");
        }
    }
}