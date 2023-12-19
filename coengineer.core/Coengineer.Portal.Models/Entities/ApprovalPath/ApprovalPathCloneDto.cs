using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathCloneDto
    {
        public string Name { get; set; }

        public string Description { get; set; }
    }

    public class ApprovalPathCloneDtoValidator : AbstractValidator<ApprovalPathCloneDto>
    {
        public ApprovalPathCloneDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Description).NotEmpty();
        }
    }
}
