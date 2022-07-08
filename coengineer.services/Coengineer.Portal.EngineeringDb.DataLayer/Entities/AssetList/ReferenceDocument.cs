using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class ReferenceDocument : DbEntityBase
    {
        public Guid ReferenceDocumentTypeId { get; set; }

        public string DocumentNumber { get; set; }

        public virtual ReferenceDocumentType ReferenceDocumentType { get; set; }
    }
}
