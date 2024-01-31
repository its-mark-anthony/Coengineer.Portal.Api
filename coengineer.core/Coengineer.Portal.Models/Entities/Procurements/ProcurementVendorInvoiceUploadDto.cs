using FluentValidation;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class ProcurementVendorInvoiceUploadDto
    {
        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }

    public class ProcurementVendorInvoiceUploadDtoValidator : AbstractValidator<ProcurementVendorInvoiceUploadDto>
    {
        public ProcurementVendorInvoiceUploadDtoValidator()
        {
            RuleFor(x => x.Attachments).NotEmpty().NotNull();
        }
    }
}
