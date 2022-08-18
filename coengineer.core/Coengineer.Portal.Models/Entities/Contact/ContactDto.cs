using Coengineer.Portal.Shared;
using System;

namespace Coengineer.Portal.Models
{
    public class ContactDto : EntityBaseDto
    {
        public string Name { get; set; }

        public Guid CompanyId { get; set; }

        public string ContactNumber { get; set; }

        public ContactOrigin Type { get; set; }
    }
}
