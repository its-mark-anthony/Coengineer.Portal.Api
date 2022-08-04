using System;
using Coengineer.Portal.Core;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class ReferenceDocument : DbEntityBase
    {
        public string DocumentNumber { get; set; }

        public Guid? ReferenceDocumentTypeId { get; set; }

        public virtual ReferenceDocumentType ReferenceDocumentType { get; set; }
    }
}
