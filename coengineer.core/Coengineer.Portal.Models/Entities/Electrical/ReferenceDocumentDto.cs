using System;

namespace Coengineer.Portal.Models
{
    public class ReferenceDocumentDto : EntityBaseDto
    {
        public Guid ReferenceDocumentTypeId { get; set; }

        public string DocumentNumber { get; set; }

        public ReferenceDocumentTypeDto ReferenceDocumentType { get; set; }
    }
}
