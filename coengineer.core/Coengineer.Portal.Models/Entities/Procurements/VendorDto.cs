using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class VendorDto : EntityBaseDto
    {
        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public Address Address { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        public ICollection<AttachmentDto> Attachments { get; set; }
    }
}
