using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Vendor : DbEntityIdBase
    {
        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public string AddressStreet { get; set; }

        public string AddressCity { get; set; }

        public string AddressState { get; set; }

        public string AddressPostalCode { get; set; }

        public string AddressCountry { get; set; }
    }
}
