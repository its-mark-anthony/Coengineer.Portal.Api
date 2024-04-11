using System;

using Coengineer.Portal.Core;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class VendorAttachment : DbEntityBase
    {
        public Guid VendorId { get; set; }

        public string FileName { get; set; }

        public string FileUrl { get; set; }

        public string SavedFileName { get; set; }

        public virtual Vendor Vendor { get; set; }
    }
}
