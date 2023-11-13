using Coengineer.Portal.Shared;
using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Models
{
    public class InvoiceVendorDto
    {
        public Guid Id { get; set; }

        public Guid? ClientId { get; set; }

        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public Address Address { get; set; }

        public ICollection<AttachmentDto> Attachments { get; set; }
    }
}