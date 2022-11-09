using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathItemCreateDtoValidator : AbstractValidator<ApprovalPathItemCreateDto>
    {
        public ApprovalPathItemCreateDtoValidator()
        {
            RuleFor(x => x.ApproverId).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}