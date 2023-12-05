using Coengineer.Portal.Shared;
using FluentValidation;
using System;

namespace Coengineer.Portal.Models
{
    public class InvoiceLineItemSaveDto
    {
        public Guid? Id { get; set; }

        public Guid ItemId { get; set; }

        public InvoiceItemType? ItemType { get; set; }

        public string Label { get; set; }

        public string Description { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public AllocationType AccountAllocation { get; set; }
    }

    public class InvoiceLineItemSaveDtoValidator : AbstractValidator<InvoiceLineItemSaveDto>
    {
        public InvoiceLineItemSaveDtoValidator()
        {
            RuleFor(x => x.ItemId).NotEmpty();
        }
    }
}
