using System;
using System.Collections.Generic;

using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class VendorDto : EntityBaseDto
    {
        public Guid? CompanyId { get; set; }

        public string Name { get; set; }

        public string TradingAs { get; set; }

        public string Abn { get; set; }

        public VendorType? Type { get; set; }

        public PaymentTermType? PaymentTerm { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Comment { get; set; }

        public bool? IsActive { get; set; }

        public Guid? CurrencyId { get; set; }
        public CurrencyDto Currency { get; set; }

        public Address Address { get; set; }

        public IEnumerable<VendorContactDto> Contacts { get; set; }

        public IEnumerable<AttachmentDto> Attachments { get; set; }

        public IEnumerable<ProcurementDto> Procurements { get; set; }
    }
}
