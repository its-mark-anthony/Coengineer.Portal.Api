using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathCloneDtoValidator : AbstractValidator<ApprovalPathCloneDto>
    {
        public ApprovalPathCloneDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Description).NotEmpty();
        }
    }
}