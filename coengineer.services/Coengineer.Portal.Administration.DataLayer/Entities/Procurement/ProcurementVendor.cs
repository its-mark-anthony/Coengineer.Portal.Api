using Coengineer.Portal.Core;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProcurementVendor : DbEntityBase
    {
        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public string AddressStreet { get; set; }

        public string AddressCity { get; set; }

        public string AddressState { get; set; }

        public string AddressPostalCode { get; set; }

        public string AddressCountry { get; set; }

        public Guid? VendorId { get; set; }

        public virtual Procurement Procurement { get; set; }
    }
}
