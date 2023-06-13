using Microsoft.AspNetCore.Identity;
using System;

namespace Coengineer.Portal.Idp.DataLayer
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public Guid? TenantId { get; set; }

        public virtual Tenant Tenant { get; set; }
    }
}
