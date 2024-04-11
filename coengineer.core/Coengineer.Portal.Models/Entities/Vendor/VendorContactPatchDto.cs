using System;

using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class VendorContactPatchDto : IPatchable
    {
        public string Name { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }
    }
}
