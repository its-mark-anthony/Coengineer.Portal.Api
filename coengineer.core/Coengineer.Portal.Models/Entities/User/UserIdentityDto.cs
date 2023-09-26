using System;
using System.Collections.Generic;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Models
{
    public class UserIdentityDto
    {
        public Guid UserId { get; set; }

        public Guid TenantId { get; set; }

        public Guid CompanyId { get; set; }

        public Guid DepartmentId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public string TimeZone { get; set; }

        public bool IsActive { get; set; }

        // From Authentication response
        public IEnumerable<string> Features { get; set; }
        public IEnumerable<string> Roles { get; set; }
        public bool IsManager { get; set; }
        public bool IsApprover { get; set; }

        // Determined on Roles
        public IEnumerable<PermissionCode> Permissions { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}
