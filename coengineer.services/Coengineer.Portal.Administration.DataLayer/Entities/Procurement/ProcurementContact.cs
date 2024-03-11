using Coengineer.Portal.Core;
using System;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class ProcurementContact : DbEntityBase
    {
        public Guid? DeliveryId { get; set; }

        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Instruction { get; set; }

        public string AddressStreet { get; set; }

        public string AddressCity { get; set; }

        public string AddressState { get; set; }

        public string AddressPostalCode { get; set; }

        public string AddressCountry { get; set; }
    }
}
