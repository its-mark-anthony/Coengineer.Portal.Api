using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathUpdateDtoValidator : AbstractValidator<ApprovalPathUpdateDto>
    {
        public ApprovalPathUpdateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.ApprovalPathItems).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}