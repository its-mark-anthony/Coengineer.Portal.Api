using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class ApprovalPathUpdateDtoValidator : AbstractValidator<ApprovalPathUpdateDto>
    {
        public ApprovalPathUpdateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Description).NotEmpty();
            RuleFor(x => x.ApprovalPathItems).NotEmpty();
        }
    }
}