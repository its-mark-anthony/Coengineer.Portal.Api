using System;
using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class Contact : DbEntityBase
    {
        public string Name { get; set; }

        public string ContactNumber { get; set; }

        public ContactOrigin Type { get; set; }

        public Guid CompanyId { get; set; }

    }
}
