using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using Coengineer.Portal.Shared;
using Microsoft.AspNetCore.Http;

namespace Coengineer.Portal.Core
{
    public class UserContextService : UserContextBase, IUserContext
    {
        public UserContextService(IHttpContextAccessor httpContextAccessor)
        {
            SetUserIdentity(httpContextAccessor);
            SetUserId(httpContextAccessor);
            SetCompanyId(httpContextAccessor);
            SetBypassSecurityFlag(httpContextAccessor);
        }

        private void SetUserIdentity(IHttpContextAccessor httpContextAccessor)
        {
            if (httpContextAccessor.HttpContext == null) return;

            var claimsIdentity = (ClaimsIdentity)httpContextAccessor.HttpContext.User.Identity;

            FirstName = GetClaimValue(claimsIdentity, ApiConstants.ClaimGivenName);
            LastName = GetClaimValue(claimsIdentity, ApiConstants.ClaimSurname);
            Email = GetClaimValue(claimsIdentity, ApiConstants.ClaimEmail);
            MobilePhone = GetClaimValue(claimsIdentity, ApiConstants.ClaimMobilePhone);

            Roles = GetClaimValue(claimsIdentity, ApiConstants.ClaimRole)
                .Split(",")
                .Select(role => role.Trim())
                .ToList() ?? new List<string>();

            Permissions = Roles
                .Where(role => !string.IsNullOrWhiteSpace(role))
                .SelectMany(role => RolePermissionFactory
                    .InitializeFactories()
                    .GetFactory(role)
                    .GetPermissions())
                .Distinct();
        }

        private void SetUserId(IHttpContextAccessor httpContextAccessor)
        {
            if (httpContextAccessor.HttpContext == null) return;

            bool userIdPresent = httpContextAccessor.HttpContext.Request.Headers
                .ContainsKey(ApiConstants.HttpHeaderUserId);
            if (!userIdPresent) return;

            httpContextAccessor.HttpContext.Request.Headers
                .TryGetValue(ApiConstants.HttpHeaderUserId, out var userIdStr);
            if (Guid.TryParse(userIdStr, out var userId) && userId != Guid.Empty)
                UserId = userId;
        }

        private void SetCompanyId(IHttpContextAccessor httpContextAccessor)
        {
            if (httpContextAccessor.HttpContext == null) return;

            bool companyIdPrsent = httpContextAccessor.HttpContext.Request.Headers
                .ContainsKey(ApiConstants.HttpHeaderCompanyId);
            if (!companyIdPrsent) return;

            httpContextAccessor.HttpContext.Request.Headers
                .TryGetValue(ApiConstants.HttpHeaderCompanyId, out var companyIdStr);
            if (Guid.TryParse(companyIdStr, out var companyId) && companyId != Guid.Empty)
                CompanyId = companyId;
        }

        private void SetBypassSecurityFlag(IHttpContextAccessor httpContextAccessor)
        {
            if (httpContextAccessor.HttpContext == null) return;

            bool bypassSecurity = httpContextAccessor.HttpContext.Request.Headers
                .ContainsKey(ApiConstants.HttpHeaderBypassSecurity);
            BypassSecurity = bypassSecurity;
        }

        private string GetClaimValue(ClaimsIdentity claimsIdentity, string claimType)
        {
            var successfullyObtained = claimsIdentity.TryGetClaimValue(claimType, out var claimValue);
            return successfullyObtained ? claimValue : string.Empty;
        }
    }
}
