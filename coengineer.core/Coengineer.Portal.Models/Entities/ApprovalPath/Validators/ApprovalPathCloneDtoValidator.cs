using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathCloneDtoValidator : AbstractValidator<ApprovalPathCloneDto>
    {
        public ApprovalPathCloneDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}