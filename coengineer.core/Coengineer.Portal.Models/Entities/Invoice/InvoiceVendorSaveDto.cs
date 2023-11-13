using FluentValidation;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class InvoiceVendorSaveDto
    {
        public Guid ClientId { get; set; }

        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public AddressSaveDto Address { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }

    public class InvoiceVendorSaveDtoValidator : AbstractValidator<InvoiceVendorSaveDto>
    {
        public InvoiceVendorSaveDtoValidator()
        {
            RuleFor(x => x.ClientId).NotEqual(Guid.Empty);
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.SupplierReference).NotEmpty();
            RuleFor(x => x.Address).SetValidator(x => new AddressSaveDtoValidator());
        }
    }
}