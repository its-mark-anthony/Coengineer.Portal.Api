using System;
using System.Collections.Generic;

namespace Coengineer.Portal.Shared
{
    public interface IUserContext
    {
        public Guid UserId { get; set; }

        public Guid TenantId { get; set; }

        public Guid CompanyId { get; set; }

        bool BypassSecurity { get; set; }

        public string DepartmentId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public string TimeZone { get; set; }

        public IEnumerable<string> Roles { get; set; }

        public IEnumerable<PermissionCode> Permissions { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        bool HasPermission(params PermissionCode[] requiredPermissions);

        void Assign(IUserContext userContext);

        bool IsManager();

        bool IsApprover();

        bool HasAccessOnAllProjects();
    }
}
