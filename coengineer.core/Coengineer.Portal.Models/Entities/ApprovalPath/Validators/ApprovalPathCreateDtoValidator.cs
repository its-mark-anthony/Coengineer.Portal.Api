using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathCreateDtoValidator : AbstractValidator<ApprovalPathCreateDto>
    {
        public ApprovalPathCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.ApprovalPathItems).NotEmpty().WithMessage("Cannot be blank.");
            RuleForEach(x => x.ApprovalPathItems).SetValidator(new ApprovalPathItemCreateDtoValidator());
        }
    }
}