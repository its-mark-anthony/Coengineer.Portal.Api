using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class InvoiceCreateDtoValidator : AbstractValidator<InvoiceCreateDto>
    {
        public InvoiceCreateDtoValidator()
        {
            RuleFor(x => x.EntityId).NotEmpty();
            RuleFor(x => x.EntityType).NotEmpty();
            RuleFor(x => x.Title).NotEmpty();
            RuleForEach(x => x.LineItems).SetValidator(new InvoiceLineItemSaveDtoValidator());
        }
    }
}