using System;

namespace Coengineer.Portal.Models
{
    public class DeviceReferenceDocumentDto : EntityBaseDto
    {
        public Guid ReferenceDocumentId { get; set; }

        public Guid DeviceId { get; set; }

        public Guid ReferenceDocumentTypeId { get; set; }

        public ReferenceDocumentDto ReferenceDocument { get; set; }

        public DeviceDto Device { get; set; }

        public ReferenceDocumentTypeDto ReferenceDocumentType { get; set; }

    }
}
