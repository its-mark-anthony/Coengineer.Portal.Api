using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemUpdateDtoValidator : AbstractValidator<ApprovalPathItemUpdateDto>
    {
        public ApprovalPathItemUpdateDtoValidator()
        {
            RuleFor(x => x.ApproverId).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}