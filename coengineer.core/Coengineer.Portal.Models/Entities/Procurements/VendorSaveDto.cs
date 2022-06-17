using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class VendorSaveDto
    {
        public Guid? Id { get; set; }

        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public Address Address { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }
}
