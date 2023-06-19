using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ProjectResourceAssignDtoValidator : AbstractValidator<ProjectResourceAssignDto>
    {
        public ProjectResourceAssignDtoValidator()
        {
            RuleFor(x => x.TaskId).NotEmpty();
            RuleFor(x => x.UserIds).NotEmpty();
        }
    }
}