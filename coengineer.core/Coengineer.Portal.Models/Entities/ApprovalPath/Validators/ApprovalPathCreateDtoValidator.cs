using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathCreateDtoValidator : AbstractValidator<ApprovalPathCreateDto>
    {
        public ApprovalPathCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Description).NotEmpty();
            RuleFor(x => x.ApprovalPathItems).NotEmpty();
            RuleForEach(x => x.ApprovalPathItems).SetValidator(new ApprovalPathItemCreateDtoValidator());
        }
    }
}