using System;
using System.Security.Claims;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public interface IUserContextService
    {
        bool BypassSecurity { get; }

        UserIdentityDto Identity { get; }

        void AssignIdentity(ClaimsIdentity claimsIdentity);

        void AssignUserId(Guid userId);

        void AssignCompanyId(Guid companyId);

        void AssignBypassSecurity(bool bypassSecurity);

        bool HasPermission(params PermissionCode[] requiredPermissions);
    }
}
