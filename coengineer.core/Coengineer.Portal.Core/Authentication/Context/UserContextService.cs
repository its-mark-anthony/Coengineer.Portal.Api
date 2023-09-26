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
            //SetCompanyId(httpContextAccessor);
            SetBypassSecurityFlag(httpContextAccessor);
        }

        private void SetUserIdentity(IHttpContextAccessor httpContextAccessor)
        {
            if (httpContextAccessor.HttpContext == null) return;

            var claimsIdentity = (ClaimsIdentity)httpContextAccessor.HttpContext.User.Identity;

            // Note: User Id of Auth is different to user id on portal. As of current overwritten on identity
            var userIdString = GetClaimValue(claimsIdentity, AuthClaims.UserId);
            if (!string.IsNullOrEmpty(userIdString))
            {
                Guid.TryParse(userIdString, out var userId);
                UserId = userId;
            }

            var tenantIdString = GetClaimValue(claimsIdentity, AuthClaims.TenantId);
            if (!string.IsNullOrEmpty(tenantIdString))
            {
                Guid.TryParse(tenantIdString, out var tenantId);
                TenantId = tenantId;
            }

            var companyIdString = GetClaimValue(claimsIdentity, AuthClaims.CompanyId);
            if (!string.IsNullOrEmpty(companyIdString))
            {
                Guid.TryParse(companyIdString, out var companyId);
                CompanyId = companyId;
            }

            FirstName = GetClaimValue(claimsIdentity, AuthClaims.GivenName);
            LastName = GetClaimValue(claimsIdentity, AuthClaims.Surname);
            Email = GetClaimValue(claimsIdentity, AuthClaims.Email);
            MobilePhone = GetClaimValue(claimsIdentity, AuthClaims.MobilePhone);

            claimsIdentity.TryGetClaimsValue(AuthClaims.Role, out var roleClaims);
            Roles = roleClaims ?? new List<string>();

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
