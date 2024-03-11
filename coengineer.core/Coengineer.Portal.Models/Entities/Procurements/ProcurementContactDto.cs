using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ProcurementContactDto
    {
        public Guid Id { get; set; }

        public Guid? DeliveryId { get; set; } // for reference

        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Instruction { get; set; }

        public Address Address { get; set; }
    }
}