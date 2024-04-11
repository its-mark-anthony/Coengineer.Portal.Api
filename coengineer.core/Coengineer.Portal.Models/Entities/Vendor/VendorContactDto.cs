using System;

namespace Coengineer.Portal.Models
{
    public class VendorContactDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public Guid? VendorId { get; set; }
    }
}
