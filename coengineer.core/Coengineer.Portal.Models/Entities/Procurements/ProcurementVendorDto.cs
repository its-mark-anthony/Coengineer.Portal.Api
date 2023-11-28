using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementVendorDto
    {
        public Guid Id { get; set; }

        public Guid? VendorId { get; set; } // for reference

        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public Address Address { get; set; }
    }
}