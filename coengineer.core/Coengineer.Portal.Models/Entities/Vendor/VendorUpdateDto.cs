using System;
using System.Collections.Generic;

using FluentValidation;

using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class VendorUpdateDto
    {
        public Guid? CompanyId { get; set; }

        public string Name { get; set; }

        public string TradingAs { get; set; }

        public string Abn { get; set; }

        public VendorType Type { get; set; }

        public PaymentTermType PaymentTerm { get; set; }

        public Guid? CurrencyId { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Comment { get; set; }

        public bool IsActive { get; set; }

        public IEnumerable<VendorContactUpdateDto> VendorContacts { get; set; }

        public AddressSaveDto Address { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }

    public class VendorUpdateDtoValidator : AbstractValidator<VendorUpdateDto>
    {
        public VendorUpdateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Address).SetValidator(x => new AddressSaveDtoValidator());
            RuleForEach(x => x.VendorContacts).SetValidator(new VendorContactUpdateDtoValidator());
        }
    }
}
