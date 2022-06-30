using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.Icmd.DataLayer
{
    public class DeviceReferenceDocument : DbEntityBase
    {
        public Guid ReferenceDocumentId { get; set; }

        public Guid DeviceId { get; set; }

        public virtual ReferenceDocument ReferenceDocument { get; set; }

    }
}
