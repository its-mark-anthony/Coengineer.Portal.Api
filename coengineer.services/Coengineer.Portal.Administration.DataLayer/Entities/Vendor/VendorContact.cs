using System;

using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class VendorContact : DbEntityBase
    {
        public Guid VendorId{ get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public virtual Vendor Vendor { get; set; }
    }
}
