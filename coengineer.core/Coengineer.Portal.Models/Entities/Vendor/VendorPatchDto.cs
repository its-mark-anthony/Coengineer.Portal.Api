using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class VendorPatchDto : IPatchable
    {
        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public Address Address { get; set; }
    }
}
