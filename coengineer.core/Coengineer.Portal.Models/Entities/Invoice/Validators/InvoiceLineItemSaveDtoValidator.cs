using FluentValidation;

namespace Coengineer.Portal.Models
{
    public class InvoiceLineItemSaveDtoValidator : AbstractValidator<InvoiceLineItemSaveDto>
    {
        public InvoiceLineItemSaveDtoValidator()
        {
            RuleFor(x => x.ItemId).NotEmpty().WithMessage("Cannot be blank.");
        }
    }
}