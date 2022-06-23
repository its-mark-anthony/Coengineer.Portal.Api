using System;

namespace Coengineer.Portal.Models
{
    public class DeviceReferenceDocumentDto : EntityBaseDto
    {
        public Guid ReferenceDocumentId { get; set; }

        public Guid DeviceId { get; set; }
    }
}
