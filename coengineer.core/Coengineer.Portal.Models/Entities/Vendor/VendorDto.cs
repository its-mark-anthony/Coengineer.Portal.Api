using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class VendorDto : EntityBaseDto
    {
        public string Name { get; set; }

        public Address Address { get; set; }
    }
}
