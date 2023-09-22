using Microsoft.AspNetCore.Identity;
using System;

namespace Coengineer.Portal.Idp.DataLayer
{
    public class AuthUser : IdentityUser
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public Guid TenantId { get; set; }

        public Guid CompanyId { get; set; }

        public virtual AuthTenant Tenant { get; set; }
    }
}
