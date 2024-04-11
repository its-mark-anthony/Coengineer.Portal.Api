using System;

using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class VendorPatchDto : IPatchable
    {
        public Guid? CompanyId { get; set; }

        public string Name { get; set; }

        public string TradingAs { get; set; }

        public string Abn { get; set; }

        public VendorType? Type { get; set; }

        public PaymentTermType? PaymentTerm { get; set; }

        public Guid? CurrencyId { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Comment { get; set; }

        public bool? IsActive { get; set; }

        public Address Address { get; set; }
    }
}
