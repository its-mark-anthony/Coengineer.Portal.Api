using Coengineer.Portal.Core;
using System;

namespace Coengineer.Portal.Administration
{
    public class Client : DbEntityBase, IDbTenant, IDbCompany
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string AddressStreet { get; set; }

        public string AddressCity { get; set; }

        public string AddressState { get; set; }

        public string AddressPostalCode { get; set; }

        public string AddressCountry { get; set; }

        /* Multi-Tenancy */
        public Guid TenantId { get; set; }
        public Guid CompanyId { get; set; }
    }
}
