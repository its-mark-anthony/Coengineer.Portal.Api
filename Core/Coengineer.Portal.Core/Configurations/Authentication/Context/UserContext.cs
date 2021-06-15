using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore.Internal;

namespace Coengineer.Portal.Core
{
    public sealed class UserContext : IUserContext
    {
        public Guid UserId { get; set; }

        public Guid? CompanyId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string MobilePhone { get; set; }

        public IEnumerable<PermissionCode> Permissions { get; set; }

        public bool BypassSecurityQuery { get; set; }

        public string TimeZone { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        private static IUserContext _userContextInstance;

        private UserContext() { }

        /// <summary>
        /// Gets the instance of the UserContext
        /// </summary>
        /// <returns>Returns UserContext instance</returns>
        public static IUserContext GetInstance()
        {
            if (Equals(_userContextInstance, null))
            {
                _userContextInstance = new UserContext();
            }
            return _userContextInstance;
        }

        public static async Task<IUserContext> GetInstanceAsync()
        {
            return await Task.Run(() => GetInstance());
        }

        /// <summary>
        /// Updates the user by indetity claims
        /// </summary>
        /// <param name="claimsIdentity">Claims Identity</param>
        public void UpdateUserByClaims(ClaimsIdentity claimsIdentity)
        {
            FirstName = GetClaimValue(claimsIdentity, ApiConstants.ClaimGivenName);
            LastName = GetClaimValue(claimsIdentity, ApiConstants.ClaimSurname);
            Email = GetClaimValue(claimsIdentity, ApiConstants.ClaimEmail);
            MobilePhone = GetClaimValue(claimsIdentity, ApiConstants.ClaimMobilePhone);
        }

        /// <summary>
        /// Updates user permissions
        /// </summary>
        /// <param name="permissions">Permissions to be set</param>
        public void UpdatePermissions(IEnumerable<PermissionCode> permissions)
        {
            Permissions = permissions;
        }

        /// <summary>
        /// Updates the user id information
        /// </summary>
        /// <param name="userId">UserId of the user currently logged in</param>
        public void UpdateUserId(Guid userId)
        {
            UserId = userId;
        }

        /// <summary>
        /// Updates the user company id information
        /// </summary>
        /// <param name="companyId">CompanyId of the user currently logged in</param>
        public void UpdateCompanyId(Guid companyId)
        {
            CompanyId = companyId;
        }

        /// <summary>
        /// Updates the bypass security query flag
        /// </summary>
        /// <param name="bypass">Bypass flag to be set on the flag</param>
        public void UpdateBypassSecurityFlag(bool bypass)
        {
            BypassSecurityQuery = bypass;
        }

        /// <summary>
        /// Returns true when the user has the requiredpermissions
        /// </summary>
        /// <param name="requiredPermissions">Required permissions to be checked</param>
        public bool HasPermission(params PermissionCode[] requiredPermissions)
        {
            var hasPermissions = !Equals(Permissions, null) && Permissions.Any();
            if (hasPermissions)
                return Permissions.Intersect(requiredPermissions).Any();

            return false;
        }

        /// <summary>
        /// Gets the claim value from claim type
        /// </summary>
        /// <param name="claimIdentity">Claims identity instance</param>
        /// <param name="claimType">Type of the claim which will be obtained</param>
        /// <returns>Claim value</returns>
        private string GetClaimValue(ClaimsIdentity claimsIdentity, string claimType)
        {
            var successfullyObtained = claimsIdentity.TryGetClaimValue(claimType, out var claimValue);
            return successfullyObtained ? claimValue : string.Empty;
        }
    }
}
