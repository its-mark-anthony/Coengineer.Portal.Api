using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class InvoiceCreateDtoValidator : AbstractValidator<InvoiceCreateDto>
    {
        public InvoiceCreateDtoValidator()
        {
            RuleFor(x => x.EntityId).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.EntityType).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.InvoiceDate).NotEmpty().WithMessage("Cannot be blank.");
            RuleFor(x => x.Title).NotEmpty().WithMessage("Cannot be blank.");
            RuleForEach(x => x.LineItems).SetValidator(new InvoiceLineItemSaveDtoValidator());
        }
    }
}