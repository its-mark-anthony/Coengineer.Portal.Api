using System;
using System.Collections.Generic;
using System.Security.Claims;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public interface IUserContext
    {
        Guid UserId { get; }

        Guid? CompanyId { get; }

        string FirstName { get; }

        string LastName { get; }

        string Email { get; }

        string MobilePhone { get; }

        string TimeZone { get; }

        string FullName { get; }

        IEnumerable<PermissionCode> Permissions { get; }

        bool BypassSecurityQuery { get; }

        bool HasPermission(params PermissionCode[] requiredPermissions);

        void UpdateUserByClaims(ClaimsIdentity claimsIdentity);

        void UpdatePermissions(IEnumerable<PermissionCode> permissions);

        void UpdateUserId(Guid userId);

        void UpdateCompanyId(Guid companyId);

        void UpdateBypassSecurityFlag(bool bypass);
    }
}
