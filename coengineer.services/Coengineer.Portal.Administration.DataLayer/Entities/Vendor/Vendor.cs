using System;
using System.Collections.Generic;

using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Vendor : DbEntityBase, IDbTenant, IDbCompany
    {
        public Guid TenantId { get; set; }

        public Guid CompanyId { get; set; }

        public string Name { get; set; }

        public string TradingAs { get; set; }

        public string Abn { get; set; }

        public VendorType? Type{ get; set; }

        public PaymentTermType? PaymentTerm { get; set; }

        public Guid? CurrencyId { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Comment { get; set; }

        public bool IsActive { get; set; }

        public string AddressStreet { get; set; }

        public string AddressCity { get; set; }

        public string AddressState { get; set; }

        public string AddressPostalCode { get; set; }

        public string AddressCountry { get; set; }

        public virtual Currency Currency { get; set; }

        public ICollection<VendorContact> Contacts { get; set; }

        public ICollection<VendorAttachment> Attachments { get; set; }

        public ICollection<ProcurementVendor> ProcurementVendors { get; set; }
    }
}
