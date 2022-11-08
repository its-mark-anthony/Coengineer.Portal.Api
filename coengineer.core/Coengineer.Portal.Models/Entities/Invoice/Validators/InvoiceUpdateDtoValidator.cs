using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class InvoiceUpdateDtoValidator : AbstractValidator<InvoiceUpdateDto>
    {
        public InvoiceUpdateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}