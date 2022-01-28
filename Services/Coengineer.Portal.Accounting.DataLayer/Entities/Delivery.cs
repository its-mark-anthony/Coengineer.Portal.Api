using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using NodaTime;

namespace Coengineer.Portal.Accounting.DataLayer
{
    public class Delivery : DbEntityIdBase
    {
        public string ContactUserName { get; set; }

        public Guid? ContactUserId { get; set; }

        public string ContactPhone{ get; set; }

        public string Instructions { get; set; }

        public string AddressStreet { get; set; }

        public string AddressCity { get; set; }

        public string AddressState { get; set; }

        public string AddressPostalCode { get; set; }

        public string AddressCountry { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }
    }
}
