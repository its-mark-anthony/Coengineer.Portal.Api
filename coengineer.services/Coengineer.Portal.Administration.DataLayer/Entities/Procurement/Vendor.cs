using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Vendor : DbEntityIdBase
    {
        public string Name { get; set; }

        public string SupplierReference { get; set; }

        public string AddressStreet { get; set; }

        public string AddressCity { get; set; }

        public string AddressState { get; set; }

        public string AddressPostalCode { get; set; }

        public string AddressCountry { get; set; }

        public Guid EntityId { get; set; }

        public EntityType EntityType { get; set; }

        [NotMapped]
        public virtual ICollection<Attachment> Attachments { get; set; }
    }
}
