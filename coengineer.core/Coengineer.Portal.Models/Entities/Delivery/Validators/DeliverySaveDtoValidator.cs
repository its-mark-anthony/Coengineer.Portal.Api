using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class DeliverySaveDtoValidator : AbstractValidator<DeliverySaveDto>
    {
        public DeliverySaveDtoValidator()
        {
            RuleFor(x => x.Address).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}