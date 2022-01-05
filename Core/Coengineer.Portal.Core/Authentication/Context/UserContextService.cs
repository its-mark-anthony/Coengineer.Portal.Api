using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public class UserContextService : IUserContextService
    {
        public bool BypassSecurity { get; private set; }
        public UserIdentityDto Identity { get; private set; }

        public UserContextService()
        {
            Identity = new UserIdentityDto();
        }

        public void AssignIdentity(ClaimsIdentity claimsIdentity)
        {
            Identity.FirstName = GetClaimValue(claimsIdentity, ApiConstants.ClaimGivenName);
            Identity.LastName = GetClaimValue(claimsIdentity, ApiConstants.ClaimSurname);
            Identity.Email = GetClaimValue(claimsIdentity, ApiConstants.ClaimEmail);
            Identity.MobilePhone = GetClaimValue(claimsIdentity, ApiConstants.ClaimMobilePhone);
            Identity.Roles = GetClaimValue(claimsIdentity, ApiConstants.ClaimRole)
                .Split(",")
                .Select(role => role.Trim())
                .ToList();
        }

        public void AssignUserId(Guid userId)
        {
            Identity.UserId = userId;
        }

        public void AssignCompanyId(Guid companyId)
        {
            Identity.CompanyId = companyId;
        }

        public void AssignBypassSecurity(bool bypassSecurity)
        {
            BypassSecurity = bypassSecurity;
        }

        public bool HasPermission(params PermissionCode[] requiredPermissions)
        {
            var permissions = new List<PermissionCode>();
            var roleFactory = RolePermissionFactory.InitializeFactories();

            Identity?.Roles.ToList().ForEach(role =>
            {
                if (string.IsNullOrWhiteSpace(role)) return;

                var rolePermissions = roleFactory
                    .GetFactory(role)
                    .GetPermissions();
                if (!rolePermissions.Any()) return;

                permissions.AddRange(rolePermissions);
            });

            return permissions.Intersect(requiredPermissions).Any();
        }

        private string GetClaimValue(ClaimsIdentity claimsIdentity, string claimType)
        {
            var successfullyObtained = claimsIdentity.TryGetClaimValue(claimType, out var claimValue);
            return successfullyObtained ? claimValue : string.Empty;
        }
    }
}
