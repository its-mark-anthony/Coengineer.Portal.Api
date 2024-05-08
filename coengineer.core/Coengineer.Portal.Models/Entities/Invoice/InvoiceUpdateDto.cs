using FluentValidation;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class InvoiceUpdateDto
    {
        public string Title { get; set; }

        public string OrderReference { get; set; }

        public DateOnly? PaymentDate { get; set; }

        public DateOnly? InvoiceDate { get; set; }

        public decimal? Retention { get; set; }

        public decimal? Forecast { get; set; }

        public IEnumerable<InvoiceLineItemSaveDto> LineItems { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }

        public InvoiceVendorSaveDto InvoiceVendorDetails { get; set; }
    }

    public class InvoiceUpdateDtoValidator : AbstractValidator<InvoiceUpdateDto>
    {
        public InvoiceUpdateDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty();
            RuleForEach(x => x.LineItems).SetValidator(new InvoiceLineItemSaveDtoValidator());
            RuleFor(x => x.InvoiceVendorDetails).SetValidator(x => new InvoiceVendorSaveDtoValidator());
        }
    }
}