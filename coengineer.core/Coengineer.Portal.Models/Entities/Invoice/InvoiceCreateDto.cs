using Coengineer.Portal.Shared;
using FluentValidation;
using System;

namespace Coengineer.Portal.Models
{
    public class InvoiceCreateDto : InvoiceUpdateDto
    {
        public string InvoiceNo { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public string OrderReference { get; set; }

        public DateOnly? InvoiceDate { get; set; }
    }

    public class InvoiceCreateDtoValidator : AbstractValidator<InvoiceCreateDto>
    {
        public InvoiceCreateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty();
            RuleFor(x => x.InvoiceNo).NotEmpty();
            RuleFor(x => x.EntityId).NotEmpty();
            RuleFor(x => x.EntityType).NotEmpty();
            RuleForEach(x => x.LineItems).SetValidator(new InvoiceLineItemSaveDtoValidator());
            RuleFor(x => x.InvoiceVendorDetails).SetValidator(x => new InvoiceVendorSaveDtoValidator());
        }
    }
}
