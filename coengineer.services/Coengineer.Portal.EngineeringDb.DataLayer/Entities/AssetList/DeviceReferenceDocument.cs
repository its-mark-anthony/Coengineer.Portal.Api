using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class DeviceReferenceDocument : DbEntityBase
    {
        public Guid ReferenceDocumentId { get; set; }

        public Guid DeviceId { get; set; }

        public Guid ReferenceDocumentTypeId { get; set; }

        public virtual ReferenceDocument ReferenceDocument { get; set; }

        public virtual ReferenceDocumentType ReferenceDocumentType { get; set; }

        public virtual Device Device { get; set; }
    }
}
