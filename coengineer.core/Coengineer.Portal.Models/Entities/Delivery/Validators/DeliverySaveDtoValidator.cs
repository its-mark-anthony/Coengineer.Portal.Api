using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class DeliverySaveDtoValidator : AbstractValidator<DeliverySaveDto>
    {
        public DeliverySaveDtoValidator()
        {
            RuleFor(x => x.Address).SetValidator(x => new AddressSaveDtoValidator());
        }
    }
}