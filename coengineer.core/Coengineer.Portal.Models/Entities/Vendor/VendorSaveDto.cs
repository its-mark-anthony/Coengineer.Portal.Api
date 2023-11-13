using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class VendorSaveDto
    {
        public Guid? Id { get; set; }

        public Guid? ClientId { get; set; }

        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public AddressSaveDto Address { get; set; }

        public IEnumerable<AttachmentRequestDto> Attachments { get; set; }
    }
}
